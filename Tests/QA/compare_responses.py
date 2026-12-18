"""Validate the shipped thresholds on synthetic requests. This offline probe is separate from player QA."""
import argparse
from pathlib import Path
import hashlib
import json
import re
import subprocess
import tempfile
import time

ROOT=Path(__file__).resolve().parents[2]
PRODUCT="TreeTutor"
DRAFTS=(
    (39,7,"二つの条件をどう整理するの？"),
    (29,1,"別の仕事をしたらどうなるの？"),
    (36,1,"同じ動きでも意味が違うの？"),
    (0,2,"石の数とすき間が合わないのはなぜ？"),
    (40,3,"平行な線はどこへ続くの？"),
    (5,2,"草を食べる動物が減ったら？"))
HELD=(
    (1,7,"回転音を省いてもいいのはなぜ？"),
    (8,3,"別の音でも同じ標本になるの？"),
    (24,6,"乳と肉を両方入れるのはなぜ？"),
    (28,0,"しろいとりもいるよね？"),
    (34,5,"島の人口はどこで使うの？"),
    (37,2,"空白なら何も出ていないのでは？"))


def between(source,lo,hi):
    assert source.count(lo)==1 and source.count(hi)==1,(lo,hi)
    return source[source.index(lo):source.index(hi)]


def compile_rules(folder):
    """Exercise the exact game's Japanese, SafeHint, OnTopic and SafeClue bodies via Unity's own compiler."""
    engine=(ROOT/"ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[-1]
    base=Path("/Applications/Unity/Hub/Editor")/engine/"Unity.app/Contents/Resources/Scripting"
    mono=base/"MonoBleedingEdge/bin/mono"
    csc=base/"MonoBleedingEdge/lib/mono/4.5/csc.exe"
    refs=base/"UnityReferenceAssemblies/unity-4.8-api"
    guide=(ROOT/"Assets/Tutor/Guide.cs").read_text()
    leaf=(ROOT/"Assets/Canopy/LeafTutor.cs").read_text()
    code="""using System;
using System.Text;
using System.Text.RegularExpressions;
class Canopy {
    public class Problem { public string[] choices; public string prompt, hint; }
    public class Leaf { public string idea, title; }
}
class Guide {
    int source=0;
    string lesson="v01";
"""
    code+=between(guide,"static readonly string[] Concepts","// Original review passages")
    code+=between(guide,"internal static bool Japanese(","static int Validate(")
    code+=between(leaf,"internal static bool SafeClue(","void PollLeaf(")
    code+="""
    static void Main(){
        string mode;
        while((mode=Console.ReadLine())!=null) {
            string s=Console.ReadLine(),id=Console.ReadLine();
            string result;
            if(mode=="valley") result=SafeHint(s,"60")&&new Guide().OnTopic(s,id)?"accepted":"filtered";
            else {
                var q = new Canopy.Problem { prompt=Console.ReadLine(),hint=Console.ReadLine(),choices=new string[4] };
                for(int i=0;i<4;i++) q.choices[i]=Console.ReadLine();
                var l = new Canopy.Leaf { title=Console.ReadLine(),idea=Console.ReadLine() };
                result=SafeClue(q,l,s)?"accepted":(SafeHint(s,"")?"clue-filter":"general-filter");
            }
            Console.WriteLine(result);
        }
    }
}
"""
    file=folder/"Test.cs"
    file.write_text(code)
    program=folder/"Test.exe"
    subprocess.run([mono,csc,"-nologo","-noconfig","-nostdlib+","-langversion:latest",
                    *["-r:"+str(refs/x) for x in ("mscorlib.dll","System.dll","System.Core.dll")],
                    "-out:"+str(program),file],check=True)
    return [mono,program]


def samples(kind):
    book=json.loads((ROOT/"Assets/Resources/Canopy.json").read_bytes())
    if kind=="valley":
        for n,question in enumerate(("分で割ったのに、どうして違うの？","60じゃだめなの？ どこで間違えたの？")):
            obj=dict(prompt="120 mを2分で進んだ。平均の速さは何 m/s？",choices=["1","2","60","240"],
                     wrong="60",question=question,prior="",evidence="1分は60秒。分を秒に直すときは60を掛ける。",
                     candidates=["time.seconds","length.meters","speed.average","motion.distance"])
            yield "v01-"+str(n),obj,[]
        return
    for i,h,question in (DRAFTS if kind=="main" else HELD):
        lesson=book["fields"][i]["lessons"][h]
        q=lesson["quiz"][0]
        wrong=(q["key"]+1)%4
        payload=dict(question=question,prompt=lesson["title"]+"　"+q["prompt"],prior=q["choices"][wrong],
                     choices=list("甲乙丙丁"),wrong="甲乙丙丁"[wrong],evidence=q["hint"]+"　"+lesson["idea"],
                     candidates=["leaf.clue","leaf.lesson","leaf.example"])
        yield q["id"],payload,[q["prompt"],q["hint"],*q["choices"],lesson["title"],lesson["idea"]]


def validate(checker,rows):
    if not rows:
        return []
    lines=[]
    for mode,phrase,candidate,prior in rows:
        lines.extend([mode,phrase,candidate,*prior])
    assert not any("\n" in s or "\r" in s for s in lines)
    out=subprocess.run(checker,input="\n".join(lines)+"\n",capture_output=True,text=True,check=True,timeout=25)
    values=out.stdout.splitlines()
    assert len(rows)==len(values)
    return values


def probe(helper,kind,where,checker,items,summary_only=False):
    assert helper==helper.resolve(strict=True) and helper.name==PRODUCT
    assert where.resolve()==where and not where.exists()
    digest=hashlib.sha256(helper.read_bytes()).hexdigest()
    print("Synthetic only",kind,digest,flush=True)
    subset=list(samples(kind))
    assert all(0<=i<len(subset) for i in items)
    reports=[]
    with where.open("x") as log:
        for idx,(qid,query,prior) in enumerate(subset):
            if items and idx not in items:continue
            cmd=["/usr/bin/sandbox-exec","-p","(version 1) (allow default) (deny network*)",helper]
            payload=json.dumps(query,ensure_ascii=False).encode()
            begin=time.monotonic()
            try:
                result=subprocess.run(cmd,input=payload,capture_output=True,timeout=80,
                                      env={"PATH":"/usr/bin:/bin","LANG":"ja_JP.UTF-8"})
                code=result.returncode
            except subprocess.TimeoutExpired:
                code=124
            elapsed=round(time.monotonic()-begin,3)
            generated=""
            if code==0:
                reply=json.loads(result.stdout)
                generated=reply["hintJa"]
                assert reply["suggestedId"] in query["candidates"]
                state=validate(checker,[(kind,generated,reply["suggestedId"],prior)])[0]
            else:
                state="worker-"+str(code)
            row=dict(helper=digest,group=kind,id=qid,seconds=elapsed,check=state,
                     eligible=elapsed<32 and state=="accepted")
            if summary_only:
                # Two known collision patterns in the original guardian check.
                # These tags explain what was present, not which rule ran first.
                markers=[]
                if state=="general-filter":
                    if re.search("[零一二三四五六七八九十百千万]",generated):
                        markers.append("kanji-number")
                    if "移動" in generated:
                        markers.append("movement-word")
                row["markers"]=markers
                print(qid,elapsed,state,markers,flush=True)
            else:
                row["model"]=generated
                print(qid,elapsed,state,generated,flush=True)
            print(json.dumps(row,ensure_ascii=False),file=log,flush=True)
            reports.append(row)
    print("Under 32s with original checks",sum(r["eligible"] for r in reports),"/",len(reports))


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("action",choices=("selftest","main","valley","held"))
    p.add_argument("--helper",type=Path)
    p.add_argument("--out",type=Path)
    p.add_argument("--item",type=int,action="append",default=[])
    p.add_argument("--summary-only",action="store_true",help="Omit model wording from the log and console")
    args=p.parse_args()
    with tempfile.TemporaryDirectory(prefix="wt-synthetic-") as f:
        checker=compile_rules(Path(f))
        _,_,prior=list(samples("main"))[2]
        rows=[("main","音を聞いた後の動きと、言葉の違いを確かめるのはどうかな？","leaf.clue",prior),
              ("main",prior[1],"leaf.clue",prior),("main","答えはどれですか？","leaf.clue",prior),
              ("valley","分で考えるのに、なぜ秒を使うのかな？","time.seconds",[]),
              ("valley","分で考えるのに、なぜ秒を使うのかな？","length.meters",[])]
        _,_,supply=list(samples("held"))[2]
        rows.extend(("held",phrase,"leaf.clue",supply) for phrase in (
            "合計が足りない側をどう作る？","肉が足りない側の合計はどうなるかな？","何が足りない側の合計を調べるかな？"))
        decisions=validate(checker,rows)
        assert validate(checker,rows[-3:])==["clue-filter","accepted","accepted"],decisions
        assert [d=="accepted" for d in decisions]==[True,False,False,True,False,False,True,True]
        if args.action=="selftest":
            print("Original C# eligibility checks passed",decisions)
            return
        probe(args.helper.absolute(),args.action,args.out.absolute(),checker,args.item,args.summary_only)


if __name__=="__main__":main()
