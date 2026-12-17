"""Compare independent solutions without disclosing evaluation strings to builders."""
import sys,json,hashlib,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
def read(i,stem,ref):
    file='Tests/QA/Inquiry/'+stem+str(i)+'.json'
    raw=(ROOT/file).read_bytes() if not ref else subprocess.check_output(['git','show',ref+':'+file],cwd=ROOT)
    print(stem,hashlib.sha256(raw).hexdigest())
    return json.loads(raw)
def review(i,ref=''):
    blind=read(i,'blind',ref)
    held=read(i,'frozen',ref)
    base=ROOT/'Curriculum/Inquiry'
    routes=[p for p in json.loads((base/'routes.json').read_text()) if p['batch']==i]
    assert len(routes)==len(blind)==len(held)==6
    expected={p['fieldCode'] for p in routes}
    assert {p['code'] for p in blind}=={p['code'] for p in held}==expected
    errors=[]
    for r in sorted(blind,key=lambda p:p['code']):
        code=r['code']
        a=json.loads((base/code/'answer.json').read_text())
        x=json.loads((base/code/'episode.json').read_text())
        print(code,r['chosen'],a['accepted'],r.get('measure'),r['issues'])
        if r['chosen'] not in a['accepted']:errors.append(code)
        g=next(row for row in held if row['code']==code)
        assert set(g)==set("code search operation both missing_a missing_b contradiction abstain".split()),code
        for k,t in g.items():
            assert isinstance(t,str) and t and len(t.encode('utf-16-le'))<=148,(code,k)
            if k!='code' and (t in x['rubric'] or t==x['misconceptionJa'] or t==x['experimentJa'] or t==next(p['promptJa'] for p in routes if p['fieldCode']==code)):
                print('review duplicate',code,k)
        assert len(set(g.values()))==8
    if errors:raise ValueError('Review C '+','.join(errors))
if __name__=='__main__':review(int(sys.argv[1]),sys.argv[2] if len(sys.argv)>2 else '')
