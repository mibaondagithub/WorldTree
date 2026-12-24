import subprocess as sp, json
from pathlib import Path
d=Path(__file__).parent
o='/opt/worldtree-orca/bin/orca-ide'
run='atlas-20261215T125207Z'
import os
rid=os.environ["WORLDTREE_ORCA_RUN_ID"]
def cli(*args): return json.loads(sp.check_output([o,"orchestration",*args,"--environment","local","--json"]))['result']
def git(w,*args): return sp.check_output(['git','-C',str(w),*args],text=True).strip()
tasks=cli("task-list","--run",rid)['tasks']
msgs=[m for f in sorted(d.glob('check*.json')) for m in json.loads(f.read_text())['result']['messages'] if m['type']=='worker_done']
for role in ["forest","ballot","studio"]:
    a=json.loads((d/(role+'-start.json')).read_text())['result']
    x=a['dispatchId']
    w=cli('worker-show','--dispatch',x)
    assert w['runId']==rid==a['runId'] and w['state']=='succeeded' and w['stage']=='settled'
    t=next(t for t in tasks if t['id']==a['taskId'])
    assert t['status']=='completed' and t['title']==run+' '+role
    msg=next(m for m in msgs if m['payload'].get('dispatchId')==x)
    p=Path(a['workspace'].split('::')[-1])
    assert p.name=='wt125207-'+role
    sha=git(p,'rev-parse','HEAD')
    assert git(p,'status','--short')==''
    assert git(p,'--git-dir='+str(Path.home()/'worldtree.git'),'rev-parse','refs/heads/task/'+run+'/'+role)==sha
    print(role,t['id'],x,sha,msg['id'],msg['payload']['outcome'],flush=True)
    (d/(role+'-release.json')).write_text(json.dumps(cli('worker-release','--dispatch',x)))
