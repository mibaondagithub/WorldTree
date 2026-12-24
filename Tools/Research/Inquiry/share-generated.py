"""Keep all Unity files and folders independent, share identical C/C++ extents.
Scope fixed to this run's two sets of generated IL2CPP projects.
"""
from pathlib import Path
import hashlib, os, subprocess, uuid, stat, sys, json
root = Path.cwd()
beta = root/'Builds/Beta'
master = beta/'iq-all42-05/iOS/Il2CppOutputProject'
assert master == master.resolve() and master.is_dir()
assert (beta/'iq-all42-05/revision').read_text().strip()=='1412f6b6b3653ddac02f124e688a6e5be69109b2'
assert (beta/'iq-all42-04/revision').read_text().strip().startswith('3327db4')
report=root/'Builds/Dev/Inquiry/setup/identical-generated.json'
assert not report.exists()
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
n=0;amount=0;results={}
for sub in ('iq-all42-05/Simulator','iq-all42-04/Simulator','iq-all42-04/iOS'):
    d=beta/sub/'Il2CppOutputProject'
    assert d.resolve()==d and d.is_dir()
    for source in sorted(master.rglob('*')):
        if source.suffix not in ('.c','.cpp','.h') or source.stat().st_size<262144:continue
        local=d/source.relative_to(master)
        if not local.is_file() or local.stat().st_size!=source.stat().st_size:continue
        sha=share(source,local)
        if sha:
            results[str(local.relative_to(beta))]=sha
            amount+=local.stat().st_size
            n+=1
        if n==1 and '--first' in sys.argv:
            print('Identical bytes, independent file, attributes confirmed',source.name);sys.exit()
    print(sub,n,amount//(1<<20),'MiB checked in total',flush=True)
with report.open('x') as f:json.dump(results,f,indent=2)
