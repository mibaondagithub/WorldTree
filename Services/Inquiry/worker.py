"""A single private anonymous pipe. Framing failures close the link."""
import json, sys, struct, os
from pathlib import Path
HERE=Path(__file__).resolve().parent
sys.path.insert(0,str(HERE))
from solver import Solver,FIELDS

def read_exact(src,n):
    b=bytearray()
    try:
        while len(b)<n:
            part=src.read(n-len(b))
            if not part:raise EOFError()
            b.extend(part)
    except (EOFError,OSError):
        b[:]=b'\0'*len(b)
        raise
    return b
def reject_number(_):
    raise ValueError("non-finite JSON")
def unique_pairs(entries):
    d=dict(entries)
    if len(d)!=len(entries):raise ValueError('duplicate')
    return d
def transaction(src,dst,solver):
    n,=struct.unpack('<I',read_exact(src,4))
    if not 0<n<65536:raise ValueError('length')
    data=read_exact(src,n)
    try:
        q=json.loads(data,object_pairs_hook=unique_pairs,parse_constant=reject_number)
        if not isinstance(q,dict):raise ValueError("request object")
    finally:
        data[:]=b'\0'*n
    w,h=q.get("width",0),q.get("height",0)
    expected=384 if q.get('feature')=="04" and q.get('step') in ('specimen','see') else 0
    if type(w)!=int or type(h)!=int or (w,h)!=(expected,expected):raise ValueError("shape")
    raw=read_exact(src,w*h*3)
    try:
        result=solver.handle(q,raw)
    except Exception:
        result={**{k:q.get(k,'') for k in FIELDS},'status':'failed','source':'unavailable'}
    finally:
        raw[:]=b'\0'*len(raw)
    reply=json.dumps(result,ensure_ascii=False,allow_nan=False,separators=(',',':')).encode()
    if len(reply)>=65536:raise ValueError("reply length")
    dst.write(struct.pack('<I',len(reply))+reply)
    dst.flush()
def main():
    solver=Solver(Path.cwd(),HERE)
    try:
        while True: transaction(sys.stdin.buffer,sys.stdout.buffer,solver)
    except (EOFError,ValueError,TypeError,AttributeError,OSError):pass
    finally:solver.close()
if __name__=="__main__":main()
