"""Run with python3 -B -m unittest discover -s Services/Inquiry -p test_encoders.py."""

import importlib.util
import sys
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import MagicMock, call, patch

try:
    import numpy as np
except ImportError:
    np = None

try:
    from PIL import Image
except ImportError:
    Image = None


def load_module(numpy):
    spec = importlib.util.spec_from_file_location("encoders", Path(__file__).with_name("encoders.py"))
    module = importlib.util.module_from_spec(spec)
    with patch.dict(sys.modules, numpy=numpy):
        spec.loader.exec_module(module)
    return module


class EncoderTests(unittest.TestCase):
    def setUp(self):
        self.rt = MagicMock()
        self.tokenizer = MagicMock()
        self.tokenizer.token_to_id.side_effect = {"<pad>": 1, "<|endoftext|>": 49407}.get
        self.tokenizer.encode_batch.side_effect = lambda batch: [
            SimpleNamespace(ids=[2, 3, 1], attention_mask=[1, 1, 0]) for _ in batch]
        factory = MagicMock(return_value=self.tokenizer)
        self.enterContext(patch.dict(sys.modules, onnxruntime=self.rt,
                                     tokenizers=SimpleNamespace(Tokenizer=SimpleNamespace(from_file=factory))))
        self.factory = factory
        self.session = self.rt.InferenceSession.return_value
        self.session.run.return_value = [object()]
        self.numpy = MagicMock()
        self.numpy.ndarray = MagicMock
        self.module = load_module(self.numpy)
        self.encoder = self.module.Encoders("models")
        self.unit = self.enterContext(patch.object(self.module, "_unit", wraps=self.module._unit))

    def test_empty_batches_do_not_load_models(self):
        self.encoder.e5([], True)
        self.encoder.clip_text([])
        self.assertEqual(self.numpy.empty.call_args_list, [
            call((0, 384), dtype=self.numpy.float32), call((0, 512), dtype=self.numpy.float32)])
        self.factory.assert_not_called()
        self.rt.InferenceSession.assert_not_called()

    def test_e5_batches_and_session_reuse(self):
        self.unit.return_value = object()
        pool = self.enterContext(patch.object(self.module, "_pool"))
        texts = [str(i) for i in range(9)]
        self.encoder.e5(texts, False)
        self.encoder.e5(["星"], True)
        self.factory.assert_called_once_with("models/e5/tokenizer.json")
        self.tokenizer.enable_truncation.assert_called_once_with(max_length=512)
        self.tokenizer.enable_padding.assert_called_once_with(pad_id=1, pad_token="<pad>")
        self.assertEqual(self.tokenizer.encode_batch.call_args_list, [
            call(["passage: " + t for t in texts[:8]]), call(["passage: 8"]), call(["query: 星"])])
        self.rt.disable_telemetry_events.assert_called_once_with()
        options = self.rt.SessionOptions.return_value
        self.assertEqual((options.intra_op_num_threads, options.inter_op_num_threads), (4, 1))
        self.rt.InferenceSession.assert_called_once_with(
            "models/e5/onnx/model_quantized.onnx", sess_options=options,
            providers=["CPUExecutionProvider"])
        self.assertEqual(self.unit.call_args_list, [call(pool.return_value, n, 384) for n in (8, 1, 1)])
        output, inputs = self.session.run.call_args.args
        self.assertEqual(output, ["last_hidden_state"])
        self.assertEqual(set(inputs), {"input_ids", "attention_mask", "token_type_ids"})
        self.numpy.zeros_like.assert_called_with(inputs["input_ids"])
        self.numpy.asarray.assert_called_with([[1, 1, 0]], dtype=self.numpy.int64)

    def test_clip_loads_independent_models(self):
        self.unit.return_value = object()
        pixels = self.enterContext(patch.object(self.module, "_pixels"))
        frame = object()
        self.encoder.clip_image(frame)
        self.factory.assert_not_called()
        pixels.assert_called_once_with(frame)
        self.session.run.assert_called_once_with(["image_embeds"], {"pixel_values": pixels.return_value})
        self.encoder.clip_text(["a"] * 9)
        self.factory.assert_called_once_with("models/clip/tokenizer.json")
        self.tokenizer.enable_truncation.assert_called_once_with(max_length=77)
        self.tokenizer.enable_padding.assert_called_once_with(
            length=77, pad_id=49407, pad_token="<|endoftext|>")
        self.assertEqual(self.tokenizer.encode_batch.call_args_list, [call(["a"] * 8), call(["a"])])
        self.assertEqual([c.args[0] for c in self.rt.InferenceSession.call_args_list], [
            "models/clip/onnx/vision_model_quantized.onnx", "models/clip/onnx/text_model_quantized.onnx"])
        self.session.run.assert_called_with(["text_embeds"], {"input_ids": self.numpy.asarray.return_value})
        self.assertEqual([c.args[1:] for c in self.unit.call_args_list], [(1, 512), (8, 512), (1, 512)])

    def test_resize_short_edge_and_center_crop(self):
        frame = MagicMock()
        rgb = frame.convert.return_value
        rgb.size = (480, 320)
        pil = MagicMock()
        with patch.dict(sys.modules, PIL=pil):
            self.module._pixels(frame)
        frame.convert.assert_called_once_with("RGB")
        rgb.resize.assert_called_once_with((336, 224), pil.Image.Resampling.BICUBIC)
        rgb.resize.return_value.crop.assert_called_once_with((56, 0, 280, 224))

    def test_bad_output_stops_batch(self):
        self.session.run.return_value = [None]
        with self.assertRaises(ValueError):
            self.encoder.clip_text(["a"] * 9)
        self.session.run.assert_called_once()


@unittest.skipUnless(np is not None, "requires NumPy")
class NumericTests(unittest.TestCase):
    def setUp(self):
        self.module = load_module(np)

    def test_masked_mean_and_normalization(self):
        hidden = np.zeros((2, 3, 384), dtype=np.float32)
        hidden[0, 0, 0], hidden[0, 1, 1] = 6, 8
        hidden[0, 2] = 100
        hidden[1, :, 2] = -1
        pooled = self.module._pool(hidden, np.array([[1, 1, 0], [1, 1, 1]]))
        np.testing.assert_equal(pooled[:, :3], [[3, 4, 0], [0, 0, -1]])
        result = self.module._unit(pooled, 2, 384)
        self.assertEqual(result.dtype, np.float32)
        np.testing.assert_allclose(result[:, :3], [[.6, .8, 0], [0, 0, -1]])
        np.testing.assert_allclose(np.linalg.norm(result, axis=1), 1)
        with self.assertRaises(ValueError):
            self.module._pool(hidden, np.zeros((2, 3)))

    def test_invalid_vectors(self):
        for value in (0, np.nan, np.inf, -np.inf, 1e-30):
            vectors = np.ones((2, 512), dtype=np.float32)
            vectors[1] = value
            with self.subTest(value=value), self.assertRaises(ValueError):
                self.module._unit(vectors, 2, 512)
        for shape in [(512,), (2, 512), (1, 384), (1, 1, 512)]:
            with self.subTest(shape=shape), self.assertRaises(ValueError):
                self.module._unit(np.ones(shape), 1, 512)

    @unittest.skipUnless(Image is not None, "requires Pillow")
    def test_clip_center_crop_and_rgb_channels(self):
        for size in [(448, 224), (224, 448)]:
            image = Image.new("RGBA", size, "blue")
            x, y = [(side - 224) // 2 for side in size]
            image.paste("red", (x, y, x + 224, y + 224))
            pixels = self.module._pixels(image)
            self.assertEqual(pixels.shape, (1, 3, 224, 224))
            self.assertEqual(pixels.dtype, np.float32)
            expected = (np.array([1, 0, 0]) - [.48145466, .4578275, .40821073]) / [
                .26862954, .26130258, .27577711]
            np.testing.assert_allclose(pixels, np.broadcast_to(expected[:, None, None], pixels.shape),
                                       rtol=1e-6)
