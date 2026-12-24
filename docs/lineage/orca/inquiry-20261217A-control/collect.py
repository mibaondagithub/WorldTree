from dispatch import run_cli,d,run,rid,git
import json,sys
from pathlib import Path
names=sys.argv[1:]
tasks=run_cli('task-list','--run',rid)['tasks']
msgs=run_cli('inbox','--run',rid,'--limit','100')['messages']
for name in names:
    item=json.loads((d/(name+'-start.json')).read_text())
    tid=item['taskId'];x=item['dispatchId']
    t=next(t for t in tasks if t['id']==tid)
    state=run_cli('worker-show','--dispatch',x)
    print(name,tid,x,t['status'],state['state'],state['stage'],state['terminalState'],flush=True)
    if state['stage']!='settled' or state['state']!='succeeded' or t['status']!='completed':continue
    msg=next((m for m in msgs if m['type']=='worker_done' and m['payload'].get('dispatchId')==x),None)
    if not msg: print("missing worker_done");continue
    w=Path(item['workspace'].split('::')[-1])
    assert w.name=='wt1217-'+name
    h=git('-C',str(w),'rev-parse','HEAD')
    branch=git('-C',str(w),'branch','--show-current')
    base=(d/(name+'.txt')).read_text().split('exact base ')[1][:40]
    ref='task/'+run+'/'+name
    if git('-C',str(w),'status','--short') or git('ls-remote','origin','refs/heads/'+ref).split('\t')[0]!=h:
        print('check unpublished',name,branch,h,msg['subject']);continue
    assert git('merge-base','--is-ancestor',base,h)==''
    result=dict(name=name,task=tid,dispatch=x,worker_done=msg['id'],base=base,head=h,branch=branch,ref=ref,outcome=state['state'])
    if state['terminalState']!='released':
        run_cli('worker-release','--dispatch',x)
    after=run_cli('worker-show','--dispatch',x)['terminalState']
    result['terminal']=after
    (d/(name+'-result.json')).write_text(json.dumps(result))
    print('RESULT',json.dumps(result),flush=True)

