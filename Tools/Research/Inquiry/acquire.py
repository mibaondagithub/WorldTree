import json,hashlib,subprocess as sp
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
d=Path(__file__).resolve().parent
selected={'e5':['tokenizer.json','onnx/model_quantized.onnx'],'clip':['tokenizer.json','onnx/vision_model_quantized.onnx','onnx/text_model_quantized.onnx'],'gguf':['Qwen3-VL-2B-Instruct-Q8_0.gguf','mmproj-Qwen3-VL-2B-Instruct-Q8_0.gguf']}
def get(pack):
 m=json.loads((d/(pack+'.json')).read_text())
 for file in selected[pack]:
    f=next(z for z in m['siblings'] if z['rfilename']==file)
    path=d.parent/'models'/pack/file
    path.parent.mkdir(exist_ok=True,parents=True)
    url="https://huggingface.co/"+m['id']+"/resolve/"+m['sha']+"/"+file
    if not path.exists() or path.stat().st_size<f['size']:
        sp.run(['curl','--proto','=https','--retry','3','--connect-timeout','20','--speed-limit','500','--speed-time','70','-fsSL','-C','-','-o',path,url],check=True)
    with path.open('rb') as stream: dig=hashlib.file_digest(stream,'sha256').hexdigest()
    assert path.stat().st_size==f['size'] and ('lfs' not in f or f['lfs']['sha256']==dig)
    if 'lfs' not in f:assert hashlib.sha1(f"blob {f['size']}\0".encode()+path.read_bytes()).hexdigest()==f['blobId']
    print(pack,m['id'],m['sha'],file,path.stat().st_size,dig,flush=True)
with ThreadPoolExecutor(max_workers=3) as pool: list(pool.map(get,selected))
