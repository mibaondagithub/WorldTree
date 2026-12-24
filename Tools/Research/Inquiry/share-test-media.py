"""Share identical Unity resource storage across disposable QA copies built in this run.
Only the assigned generated build numbers and non-executable Unity resource segments.
Preserve separate writable files, SHA256, owner, flags, permissions, mtime, provenance and signatures.
"""
from pathlib import Path
import hashlib,json,os,subprocess,uuid
def perms(st):
    return st.st_uid,st.st_gid,st.st_mode,st.st_flags,st.st_nlink,st.st_dev
def plain(p):
    if p!=p.resolve() or not p.is_file():return False
    st=p.lstat()
    if st.st_nlink!=1 or st.st_flags or st.st_uid!=os.getuid() or st.st_mode!=0o100644:return False
    # The three files must have the same system provenance, no ACL or other metadata.
    info=subprocess.check_output(['/bin/ls','-dle@',str(p)]).splitlines()
    return len(info)==2 and info[0].split()[0]==b'-rw-r--r--@' and info[1].split()==[b'com.apple.provenance',b'11']
def origin(p):
    a=subprocess.check_output(['/usr/bin/xattr','-px','com.apple.provenance',str(p)])
    assert len(bytes.fromhex(a.decode()))==11
    return a
def digest(p):
    return hashlib.sha256(p.read_bytes()).digest()
def identity(p):
    st=p.lstat()
    return st.st_ino, st.st_mtime_ns, st.st_ctime_ns,st.st_size,perms(st)
def share(src,p):
    target=p.stat()
    if not (perms(src.stat())==perms(target) and plain(src) and plain(p)):return
    old=identity(p)
    attr=origin(p)
    if attr!=origin(src):return
    data=digest(p)
    if data!=digest(src):return
    tmp=p.parent/('.wt-clone-'+uuid.uuid4().hex)
    assert not tmp.exists()
    subprocess.run(['/bin/cp','-cp',str(src),str(tmp)],check=True)
    assert plain(tmp) and perms(tmp.stat())==perms(target)
    assert origin(tmp)==attr
    assert tmp.stat().st_ino not in (target.st_ino,src.stat().st_ino)
    assert tmp.read_bytes()==p.read_bytes() and digest(tmp)==data
    os.utime(tmp,ns=(target.st_atime_ns,target.st_mtime_ns))
    assert tmp.stat().st_mtime_ns==target.st_mtime_ns and identity(p)==old
    os.replace(tmp,p)
    assert p.stat().st_mtime_ns==target.st_mtime_ns and digest(p)==data and origin(p)==attr
    assert perms(p.stat())==perms(target) and p.stat().st_ino!=src.stat().st_ino
    return data.hex()

beta=Path.cwd()/'Builds/Beta'
roots=[]
ids='029ec04 029ec04 7ba91e6 7ba91e6 7a30c97 7a30c97 8804c18 8804c18 1243e57 513985f d3174c0 d3174c0'.split()
def verified(app):
    subprocess.run(['/usr/bin/codesign','--verify','--strict','--deep',str(app)],check=True)
def folder(app):
    return app/'Contents/Resources/Data'
for no,short in enumerate(ids,6):
    d=beta/('iq-dev%02d'%no)
    assert (d/'revision').read_text().strip().startswith(short)
    app=d/'Mac/WorldTree.app'
    assert folder(app).resolve()==folder(app)
    verified(app)
    roots.append(app)
report=Path('Builds/Dev/Inquiry/setup/generated-qa-space.json')
assert not report.exists()
total=0
proof={}
for target in roots[1:]:
    for name in ('resources.assets.resS','resources.resource','globalgamemanagers.assets.resS'):
        src=folder(roots[0])/name
        new=folder(target)/name
        if not src.is_file() or not new.is_file() or src.stat().st_size!=new.stat().st_size:continue
        sha=share(src,new)
        if sha:
            proof[str(new.relative_to(beta))]=sha
            total+=new.stat().st_size
            assert src.stat().st_ino!=new.stat().st_ino
    verified(target)
with report.open('x') as f:json.dump(proof,f,indent=2)
print(len(roots),'dev signatures verified;',len(proof),'identical segments,',total//(1<<20),'MiB')
