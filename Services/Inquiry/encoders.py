"""Local CPU inference for the inquiry helper. Only model resources are retained."""

from __future__ import annotations

from pathlib import Path
from typing import TYPE_CHECKING

import numpy as np

if TYPE_CHECKING:
    from PIL import Image


def _unit(vectors, rows, width):
    if (not isinstance(vectors, np.ndarray) or vectors.shape != (rows, width) or vectors.dtype.kind != "f"
            or not np.isfinite(vectors).all()):
        raise ValueError("Invalid embedding matrix")
    # Accumulate in double precision even for very large float32 components.
    values = vectors.astype(np.float64, copy=False)
    norms = np.linalg.norm(values, axis=1, keepdims=True)
    if not np.isfinite(norms).all() or (norms <= 1e-12).any():
        raise ValueError("Invalid embedding norm")
    return (values / norms).astype(np.float32)


def _pool(hidden, mask):
    if (not isinstance(hidden, np.ndarray) or hidden.shape != (*mask.shape, 384) or hidden.dtype.kind != "f"
            or not np.isfinite(hidden).all()):
        raise ValueError("Invalid E5 hidden states")
    counts = mask.sum(axis=1, keepdims=True)
    if (counts == 0).any():
        raise ValueError("Empty E5 attention mask")
    return (hidden * mask[..., None]).sum(axis=1, dtype=np.float64) / counts


def _pixels(image):
    from PIL import Image

    rgb = image.convert("RGB")
    w, h = rgb.size
    short = min(w, h)
    if short == 0:
        raise ValueError("Empty image")
    size = (224 * w // short, 224 * h // short)
    resized = rgb.resize(size, Image.Resampling.BICUBIC)
    x, y = ((side - 224) // 2 for side in size)
    crop = resized.crop((x, y, x + 224, y + 224))
    pixels = np.asarray(crop, dtype=np.float32) / 255.0
    pixels -= (0.48145466, 0.4578275, 0.40821073)
    pixels /= (0.26862954, 0.26130258, 0.27577711)
    return np.ascontiguousarray(pixels.transpose(2, 0, 1)[None], dtype=np.float32)


class Encoders:
    def __init__(self, models: str | Path):
        self._models = Path(models)
        self._sessions = {}
        self._tokenizers = {}

    def _session(self, path):
        if path not in self._sessions:
            import onnxruntime as rt

            rt.disable_telemetry_events()
            options = rt.SessionOptions()
            options.intra_op_num_threads = 4
            options.inter_op_num_threads = 1
            options.log_severity_level = 4
            self._sessions[path] = rt.InferenceSession(
                str(self._models / path), sess_options=options,
                providers=["CPUExecutionProvider"])
        return self._sessions[path]

    def _tokenizer(self, name):
        if name not in self._tokenizers:
            from tokenizers import Tokenizer

            tokenizer = Tokenizer.from_file(str(self._models / name / "tokenizer.json"))
            if name == "clip":
                tokenizer.enable_truncation(max_length=77)
                pad = "<|endoftext|>"
                tokenizer.enable_padding(length=77, pad_id=tokenizer.token_to_id(pad),
                                         pad_token=pad)
            else:
                tokenizer.enable_truncation(max_length=512)
                tokenizer.enable_padding(pad_id=tokenizer.token_to_id("<pad>"),
                                         pad_token="<pad>")
            self._tokenizers[name] = tokenizer
        return self._tokenizers[name]

    def _text(self, texts, name, prefix=""):
        width = 384 if name == "e5" else 512
        result = np.empty((len(texts), width), dtype=np.float32)
        for start in range(0, len(texts), 8):
            batch = texts[start:start + 8]
            tokens = self._tokenizer(name).encode_batch([prefix + text for text in batch])
            ids = np.asarray([t.ids for t in tokens], dtype=np.int64)
            if name == "e5":
                mask = np.asarray([t.attention_mask for t in tokens], dtype=np.int64)
                session = self._session("e5/onnx/model_quantized.onnx")
                hidden, = session.run(["last_hidden_state"], {
                    "input_ids": ids, "attention_mask": mask,
                    "token_type_ids": np.zeros_like(ids)})
                vectors = _pool(hidden, mask)
            else:
                session = self._session("clip/onnx/text_model_quantized.onnx")
                vectors, = session.run(["text_embeds"], {"input_ids": ids})
            result[start:start + len(batch)] = _unit(vectors, len(batch), width)
        return result

    def e5(self, texts: list[str], query: bool) -> np.ndarray:
        return self._text(texts, "e5", "query: " if query else "passage: ")

    def clip_text(self, texts: list[str]) -> np.ndarray:
        return self._text(texts, "clip")

    def clip_image(self, image: Image.Image) -> np.ndarray:
        pixels = _pixels(image)
        session = self._session("clip/onnx/vision_model_quantized.onnx")
        vectors, = session.run(["image_embeds"], {"pixel_values": pixels})
        return _unit(vectors, 1, 512)
