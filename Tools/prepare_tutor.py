"""Optional one-shot model startup for the private Mac presentation. Never a quiz result."""
from pathlib import Path
import argparse
import json
import subprocess
import time

from atlas_proof import ROOT, need, verify_build


def sample(book):
    lesson=next(f for f in book["fields"] if f["code"]=="6.1")["lessons"][2]
    entry=lesson["quiz"][1]
    slots=list("甲乙丙丁")
    m=(entry["key"]+1)%4
    return dict(prompt=lesson["title"]+"　"+entry["prompt"],choices=slots,wrong=slots[m],
                question="手紙を書いた人の立場も関係あるの？",prior=entry["choices"][m],
                evidence=entry["hint"]+"　"+lesson["idea"],candidates=["leaf.clue","leaf.lesson","leaf.example"])


def prepare(folder):
    app=folder/"Mac/WorldTree.app"
    helper=app/"Contents/Helpers/TreeTutor"
    need(app.resolve()==app and helper.resolve()==helper and helper.is_file(),"Missing local helper")
    subprocess.run(["/usr/bin/codesign","--verify","--deep","--strict",app],check=True)
    request=sample(json.loads((ROOT/"Assets/Resources/Canopy.json").read_bytes()))
    started=time.monotonic()
    try:
        response=subprocess.run(["/usr/bin/sandbox-exec","-p","(version 1) (allow default) (deny network*)",helper],
                                input=json.dumps(request,ensure_ascii=False),capture_output=True,
                                encoding="utf-8",timeout=145,env={"PATH":"/usr/bin:/bin","LANG":"ja_JP.UTF-8"})
    except subprocess.TimeoutExpired:
        print("역사 질문을 이용한 준비 시간 초과. 저장 힌트로 시연할 수 있습니다.")
        return False
    elapsed=time.monotonic()-started
    print(f"게임 외부 합성 역사 사례  {elapsed:.2f}초")
    try:
        d=json.loads(response.stdout)
        ok=(response.returncode==0 and isinstance(d,dict) and d.get("suggestedId") in request["candidates"]
            and isinstance(d.get("hintJa"),str) and 0<len(d["hintJa"])<=54)
    except ValueError:
        ok=False
    if ok:
        print("기기 내 도우미가 응답했습니다. 게임의 오답 판정과 힌트 검사에는 포함하지 않습니다.")
    else:
        print("도우미에서 사용할 수 있는 형식의 응답을 받지 못했습니다. 저장 힌트를 사용할 수 있습니다.")
    return ok


if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("build")
    directory,_,_=verify_build(parser.parse_args().build)
    raise SystemExit(0 if prepare(directory) else 1)
