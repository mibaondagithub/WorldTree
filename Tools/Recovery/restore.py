"""Restore public release files in place. No GitHub sign-in is needed."""
import argparse, hashlib, json, os, re, shutil, subprocess, sys, tarfile, tempfile, time
from pathlib import Path

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
PROJECT="mibaondagithub/WorldTree"
VERSION="recovery-iq-nomusic-01"
GROUPS=("core","models","ios","extra")
BUFFER=1024*1024

def require(ok, message):
    if not ok: raise RuntimeError(message)

def digest(path):
    h=hashlib.sha256()
    with path.open('rb') as f:
        for b in iter(lambda:f.read(BUFFER),b''):h.update(b)
    return h.hexdigest()

def target(name):
    path=ROOT/name
    require(not Path(name).is_absolute() and '..' not in Path(name).parts,'Invalid archive path')
    require(path.parent.resolve()==path.parent,'Unexpected linked directory at '+name)
    return path

def same(p,entry):
    if entry[0]=='link':return p.is_symlink() and os.readlink(p)==entry[1]
    if p.is_symlink():return False
    if entry[0]=='dir':return p.is_dir()
    return (p.is_file() and p.stat().st_size==entry[1] and
            p.stat().st_mode&0o111==entry[3] and digest(p)==entry[2])

def validate(entries, partial=False):
    missing=set()
    for name,entry in entries.items():
        p=target(name)
        if partial and not os.path.lexists(p):
            missing.add(name)
            continue
        require(same(p,entry),'Missing or changed file. No overwrite allowed. '+name)
    return missing

class Volumes:
    """Read only verified bytes. A download uses at most one temporary part."""
    def __init__(self,parts,folder,tmp):
        self.parts=iter(parts)
        self.folder=folder
        self.tmp=tmp
        self.f=None
    def read(self,n):
        while True:
            if self.f:
                data=self.f.read(n)
                if data:return data
                self.close()
            row=next(self.parts,None)
            if not row:return b''
            name,size,sha=row
            require(re.fullmatch(r'WorldTree-[a-z]+\.part[0-9]{3}',name),'Bad part name')
            path=(self.folder or self.tmp)/name
            print('Checking',name,flush=True)
            if self.folder is None:
                url=f"https://github.com/{PROJECT}/releases/download/{VERSION}/{name}"
                for attempt in range(4):
                    try:
                        # macOS ships curl. Resume interrupted transfers inside this run.
                        subprocess.run(['/usr/bin/curl','-q','--fail','--location',
                            '--proto','=https','--connect-timeout','30','--speed-time','90',
                            '--speed-limit','1','--silent','--show-error','--continue-at','-',
                            '--output',str(path),url],check=True)
                        require(path.is_file() and path.stat().st_size==size and digest(path)==sha,'Incomplete part '+name)
                        break
                    except (subprocess.CalledProcessError,RuntimeError) as failure:
                        if attempt==3:raise
                        if path.exists() and (path.stat().st_size>=size or isinstance(failure,RuntimeError)
                                             or getattr(failure,'returncode',0) in (22,33,36)):
                            path.unlink()
                        time.sleep(3*(attempt+1))
            require(path.is_file() and path.stat().st_size==size and digest(path)==sha,'Corrupt part '+name)
            self.f=path.open('rb')
            if self.folder is None:path.unlink()  # only this process's temporary download
    def close(self):
        if self.f:self.f.close()
        self.f=None

def restore(archive,folder,verify):
    entries=archive['files']
    if verify or not validate(entries,True):
        validate(entries)
        return
    seen=set()
    with tempfile.TemporaryDirectory(prefix='WT-restore-') as work:
        src=Volumes(archive['parts'],folder,Path(work))
        try:
            with tarfile.open(fileobj=src,mode='r|gz',bufsize=BUFFER) as t:
                for item in t:
                    name=item.name
                    require(name in entries and name not in seen,'Unexpected archive member '+name)
                    seen.add(name)
                    row=entries[name]
                    p=target(name)
                    if os.path.lexists(p):
                        require(same(p,row),'File changed during restore '+name)
                        continue
                    p.parent.mkdir(parents=True,exist_ok=True)
                    if row[0]=='dir' and item.isdir():p.mkdir(exist_ok=True)
                    elif row[0]=='link' and item.issym():
                        require(item.linkname==row[1] and not Path(row[1]).is_absolute() and
                            ROOT in (p.parent/row[1]).resolve().parents,'External link')
                        p.symlink_to(row[1])
                    else:
                        require(item.isfile() and row[0]=='file' and item.size==row[1],'Invalid member '+name)
                        with tempfile.NamedTemporaryFile(dir=p.parent,delete=False) as f:
                            temp=Path(f.name)
                            try:
                                shutil.copyfileobj(t.extractfile(item),f,BUFFER)
                                f.flush()
                                temp.chmod(0o644|row[3])
                                require(same(temp,row),'Incorrect data '+name)
                                os.link(temp,p)
                            finally:
                                temp.unlink()
            require(seen==set(entries),'Incomplete archive')
        finally:src.close()
    validate(entries)

def main():
    ap=argparse.ArgumentParser()
    ap.add_argument('--groups',nargs='+',choices=GROUPS,default=GROUPS)
    ap.add_argument('--from-dir',type=Path,help='Read the downloaded release parts from this directory')
    ap.add_argument('--verify',action='store_true',help='Verify restored files without downloading')
    args=ap.parse_args()
    if not args.from_dir and (ROOT/'RecoveryParts').is_dir():
        args.from_dir=ROOT/'RecoveryParts'
    os.umask(0o022)
    for name in args.groups:
        a=json.loads((HERE/(name+'.json')).read_text(encoding='utf8'))
        restore(a,args.from_dir,args.verify)
        print('Verified',name,len(a['files']),flush=True)
    print('WorldTree verification complete')

if __name__=='__main__':
    try:main()
    except Exception as e:
        print(str(e),file=sys.stderr)
        sys.exit(1)
