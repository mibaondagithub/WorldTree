"""One explicit wave; only for the existing private WorldTree Orca workspace."""
from pathlib import Path
import json,sys,subprocess as sp,concurrent.futures as pool,re
d=Path(__file__).resolve().parent
run='inquiry-20261217A'
rid=json.loads((d/'run.json').read_text())['result']['runId']
term=json.loads((d/'terminal.json').read_text())['result']['terminal']['handle']
def run_cli(verb,*args):
    a=sp.run(['/opt/worldtree-orca/bin/orca-ide','orchestration',verb,'--environment','local',*args,'--json'],capture_output=True,text=True)
    if a.returncode:
        raise RuntimeError((verb,a.stderr[:320],a.stdout[:400]))
    return json.loads(a.stdout)['result']
def launch(item):
    name,spec=item
    assert re.fullmatch('[a-z0-9-]{2,30}',name)
    p=d/(name+'.txt')
    body=f"""WorldTree {run}, {name}. Existing Hostinger, Orca individual worktree. Required exact base {sha}. Confirm with git rev-parse HEAD and require a clean git status --short at start. If not, report the discrepancy and stop. Read AGENTS.md, README.md, docs/01..07, docs/beta/INQUIRY_CONTRACT.md, Assets/Core/InquiryContracts.cs. The lead owns all integration. DO NOT delegate, install dependencies, start services, alter authentication or permissions, change project settings, touch main, erase files, use paid tools, or publish anything. No personal data, logs, generated binaries, Unity scene changes or classroom texts. Use existing local tools only. No extra scope.
{spec}
No cross-folder edits. Include .meta per new asset (python3 -B Tools/metas.py Assets/.../File.cs on files only, parent metadata already exists). Run targeted tests, git diff --check, stage only owned files, commit, git push origin HEAD:refs/heads/task/{run}/{name} WITHOUT force. If a permission step fails, retain your work and report details. Report via Orca worker_done the task and dispatch IDs, changes, local branch, return ref task/{run}/{name}, commit SHA, tests and limits. Do not wait for user approval, no security overrides.
Placement: this machine (local), the user named Hostinger.
"""
    with p.open('x') as f:f.write(body)
    a=run_cli('worker-start','--from',term,'--run',rid,'--task-title',run+' '+name,'--spec-file',str(p),'--worktree','new-child','--name','wt1217-'+name,'--base-branch','origin/'+ref,'--setup','skip','--agent','codex','--model','gpt-6.3-astra','--timeout-ms','120000')
    (d/(name+'-start.json')).write_text(json.dumps(a))
    print(name,a.get('taskId'),a.get('dispatchId'),a.get('state'),flush=True)
def git(*args):return sp.check_output(['git',*args],text=True).strip()
if __name__=='__main__':
    data=json.loads(sys.stdin.read());tasks=data['tasks']
    ref='base/'+run+'-'+data['base']
    assert re.fullmatch('base/inquiry-20261217A-[a-z0-9-]+',ref)
    git('fetch','-q','origin','refs/heads/'+ref+':refs/remotes/origin/'+ref)
    sha=git('rev-parse','origin/'+ref)
    assert sha==data['sha']
    assert 1<=len(tasks)<=3
    for state in ('reclaimable','retained','release_pending','release_unknown'):
        assert not run_cli('worker-list','--run',rid,'--terminal-state',state)['workers'],state
    active=run_cli('worker-list','--terminal-state','active')['workers']
    assert not active,'There are active tasks'
    print(ref,sha,flush=True)
    with pool.ThreadPoolExecutor(max_workers=3) as workers:
        for f in [workers.submit(launch,t) for t in tasks.items()]:
            try:f.result()
            except Exception as e:print('needs review',e,flush=True)

