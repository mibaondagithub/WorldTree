"""Isolated local decoder. Inputs stay in memory, no prompt cache or listening socket."""
import ctypes as c
import codecs
from pathlib import Path
from time import perf_counter
import os
from dataclasses import dataclass
@dataclass(frozen=True)
class Generation:
    text: str
    scores: tuple
    tokens_in: int
    tokens_out: int
    elapsed: int

def complete_text(output):
    # A token limit can leave the first bytes of a final Japanese character.
    # Decode the complete prefix only. Malformed interior bytes still fail.
    return codecs.getincrementaldecoder("utf-8")(errors="strict").decode(output,final=False).strip()

class Generator:
    name = 'Qwen3-VL-2B-Instruct-Q8_0'
    revision = 'ea6a11058182570be6436b9a2e4ee7f7b49f908d'
    def __init__(self,home,gpu=True):
        home=Path(home).resolve()
        self.engine=None
        dll=self.lib=c.CDLL(str(home/'libInquiryModel.dylib'))
        dll.iq_open.argtypes=[c.c_char_p,c.c_char_p,c.c_int]
        dll.iq_open.restype=c.c_void_p
        dll.iq_close.argtypes=[c.c_void_p]
        dll.iq_close.restype=None
        dll.iq_generate.argtypes=[c.c_void_p]+[c.c_char_p]*4+[c.c_int,c.c_int,c.c_char_p,c.c_int,c.c_char_p,c.c_int,c.POINTER(c.c_int),c.POINTER(c.c_float)]
        dll.iq_generate.restype=c.c_int
        path=home/'models'/'gguf'
        self.engine=dll.iq_open(os.fsencode(path/(self.name+'.gguf')),os.fsencode(path/('mmproj-'+self.name+'.gguf')),int(gpu))
        if not self.engine:raise RuntimeError("local_weights_unavailable")
    def close(self):
        if self.engine:
            self.lib.iq_close(self.engine)
            self.engine=None
    def generate(self,system,question,*,prefix='',image=None,letters='',limit=64):
        t=perf_counter()
        output=c.create_string_buffer(4096)
        usage=(c.c_int*2)()
        scores=(c.c_float*26)()
        if not self.engine or not all(ch in 'ABCDEFGHIJKLMNOPQRSTUVWXYZ' for ch in letters) or len(letters)>26:
            raise ValueError('alphabet')
        if any(w in q for q in [system,question,prefix] for w in ('<|','|>','\0','<__media__>')):
            raise ValueError('control')
        if image is not None:
            w,h=image.size
            if not 24<=min(w,h)<=max(w,h)<=512:raise ValueError('shape')
            rgb=image.convert('RGB').tobytes()
        else:w=h=0;rgb=None
        status=self.lib.iq_generate(self.engine,system.encode(),question.encode(),prefix.encode(),
            rgb,w,h,letters.encode(),limit,output,len(output),usage,scores)
        if status:raise ValueError('generation_'+str(status))
        return Generation(complete_text(output.value),tuple(scores[:len(letters)]),*usage,round((perf_counter()-t)*1000))
