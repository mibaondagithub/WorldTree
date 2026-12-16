"""Browser tests on one guide. No downloads, directories, writes or external binding in the HTTP service."""
import argparse
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import mimetypes
import os
from pathlib import Path
import re
import secrets
import shutil
import subprocess
import tempfile
import threading

TESTS=Path(__file__).resolve().parent
BOOK="WorldTree-0.2-Workbook.html"
TOUCH="WorldTree-0.2-Touch.html"
MEDIA=r"WorldTree-0\.2-Touch\.html|(?:Journey|Tutor|TutorAfterRestart|Highlands|Whale|Introduction)\.mp4|Music/[A-Za-z]+\.wav|Study/[1-4]\.pdf|(?:trek|film|philosophy|live|spirit|landmarks|stories|wind)(?:-r[1-9]\d*)?/[a-zA-Z0-9-]+\.png"


def resolve(page,tail):
    if tail==page.name:
        return page
    if page.name!="index.html" or not re.fullmatch(MEDIA,tail):
        return None
    candidate=page.parent/tail
    if candidate.resolve()!=candidate or not candidate.is_file():
        return None
    return candidate


def byte_range(spec,size):
    if not spec:
        return 0,size-1
    match=re.fullmatch(r"bytes=(\d*)-(\d*)",spec)
    if not match or not any(match.groups()):
        raise ValueError()
    a,z=match.groups()
    start=int(a) if a else max(0,size-int(z))
    end=min(int(z),size-1) if z and a else size-1
    if not 0<=start<=end<size:
        raise ValueError()
    return start,end


def handler_for(page,path):
    class Local(BaseHTTPRequestHandler):
        def do_HEAD(self):
            self.serve(False)
        def do_GET(self):
            self.serve(True)
        def log_message(self,*args):
            pass
        def serve(self,copy):
            host="127.0.0.1:"+str(self.server.server_port)
            if self.headers.get("Host")!=host or not self.path.startswith(path):
                self.send_error(404)
                return
            source=resolve(page,self.path[len(path):])
            if source is None:
                self.send_error(404)
                return
            size=source.stat().st_size
            spec=self.headers.get("Range")
            try:
                begin,end=byte_range(spec,size)
            except ValueError:
                self.send_error(416)
                return
            self.send_response(206 if spec else 200)
            self.send_header("Cache-Control","no-store")
            self.send_header("Referrer-Policy","no-referrer")
            self.send_header("Cross-Origin-Resource-Policy","same-origin")
            self.send_header("Content-Type",mimetypes.guess_type(source.name)[0] or "application/octet-stream")
            self.send_header("Accept-Ranges","bytes")
            if spec:
                self.send_header("Content-Range",f"bytes {begin}-{end}/{size}")
            self.send_header("Content-Length",str(end-begin+1))
            self.end_headers()
            if copy:
                with source.open("rb") as f:
                    f.seek(begin)
                    try:
                        while f.tell()<=end:
                            chunk=f.read(min(131072,end+1-f.tell()))
                            if not chunk:
                                break
                            self.wfile.write(chunk)
                    except (BrokenPipeError,ConnectionResetError):
                        pass
    return Local


def play(page,tests):
    if (("touch" in tests and (tests != ["touch"] or page.name != TOUCH)) or
            (page.name == TOUCH and tests != ["touch"]) or
            page.name not in ("index.html",TOUCH,BOOK,"WorldTree-0.2-Journeys.html") or page!=page.resolve() or not page.is_file()
            or b'id="records"' not in page.read_bytes()):
        raise ValueError("Use a generated local study page")
    token=secrets.token_hex(14)
    prefix="/"+token+"/"
    session="wt-guide-"+secrets.token_hex(4)
    env={**os.environ,"npm_config_offline":"true","PLAYWRIGHT_CLI_SESSION":session}
    with ThreadingHTTPServer(("127.0.0.1",0),handler_for(page,prefix)) as server, tempfile.TemporaryDirectory(dir=".") as work:
        def call(*args):
            res=subprocess.run([env.get("PWCLI","playwright-cli"),*args],env=env,capture_output=True,
                               text=True,timeout=480 if args[0]=='run-code' else 180)
            raw=res.stdout+"\n"+res.stderr
            if res.returncode or "### Error" in raw or (args[0]=="run-code" and "### Result" not in raw):
                print(args[0],raw.replace(token,"(test)")[:860],flush=True)
                return False
            if args[0]=="run-code":
                print(args[-1].split("/")[-1],raw.split("### Result",1)[1].split("###",1)[0].strip()[:610],flush=True)
            return True
        th=threading.Thread(target=server.serve_forever,daemon=True)
        th.start()
        try:
            url=f"http://127.0.0.1:{server.server_port}{prefix}{page.name}"
            if not call("open",url,"--browser","chrome"):
                raise SystemExit(2)
            ok=True
            for name in tests:
                src=TESTS/("album-"+name+".js")
                file=Path(work)/src.name
                shutil.copyfile(src,file)
                print("Testing",name,flush=True)
                ok=call("run-code","--filename",str(file)) and ok
            if not ok:
                raise SystemExit(1)
        finally:
            server.shutdown()
            th.join()
            call("close")


if __name__=="__main__":
    cli=argparse.ArgumentParser(description=__doc__)
    cli.add_argument("page",type=Path)
    cli.add_argument("tests",nargs="+",choices=("viewer","exercise","letters","council","media","shots","touch"))
    opts=cli.parse_args()
    play(opts.page.absolute(),opts.tests)
