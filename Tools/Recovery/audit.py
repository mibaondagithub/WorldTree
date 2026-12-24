"""Check the development tree and the effect-only release without printing local identities."""
from pathlib import Path
import json, subprocess, csv

ROOT=Path(__file__).resolve().parents[2]
HERE=Path(__file__).resolve().parent

def check(ok, reason):
    if not ok:raise RuntimeError(reason)

def git(*args):
    return subprocess.check_output(['git','-C',str(ROOT),*args],text=True).strip()

def rows(table):
    with (ROOT/'docs/lineage'/table).open(encoding='utf8') as stream:
        return list(csv.DictReader(stream,delimiter='\t'))

def main():
    assets=ROOT/'Assets'
    effects={'Effects/Click.wav','Effects/Step.wav'}
    actual=set()
    for p in assets.rglob('*'):
        if p.name.startswith('.') or p.is_symlink():continue
        if p.suffix=='.meta':
            check(p.with_suffix('').exists(),'Orphaned metadata '+str(p.relative_to(ROOT)))
            continue
        check(Path(str(p)+'.meta').is_file(),'Missing metadata '+str(p.relative_to(ROOT)))
        if p.suffix.lower() in {'.flac','.wav','.aif','.mp3','.ogg','.mid','.m4a','.aiff','.aac','.mp4','.mov'}:
            actual.add(p.relative_to(assets/'Resources').as_posix())
    check(actual==effects,'Unexpected audio or video assets')
    print('Unity resources OK. Click and footstep only.')
    parts={}
    targets=set()
    for group in ('core','models','ios','extra'):
        index=json.loads((HERE/(group+'.json')).read_text(encoding='utf8'))
        for name,_,sha in index['parts']:
            check(name not in parts,'Duplicate volume')
            parts[name]=sha
        for name in index['files']:
            check(name not in targets,'Duplicate target')
            check('PrivateScore' not in name and Path(name).suffix.lower() not in {'.wav','.mp3','.mp4','.mov','.m4a','.mid','.ogg','.flac'},'Unexpected media in release')
            targets.add(name)
    checks={row.split()[1]:row.split()[0] for row in (HERE/'SHA256SUMS').read_text().splitlines()}
    check(checks==parts,'Checksum list mismatch')
    print('Release manifest OK.',len(parts),'parts,',len(targets),'paths.')
    commits=rows('commits.tsv')
    refs=rows('orca-branches.tsv')
    graph={row['mac_commit']:row['github_commit'] for row in commits}
    check(len(graph)==len(commits)==345,'Missing imported history')
    check(len(refs)==len({r['vm_branch'] for r in refs})==138,'Missing VM references')
    check(all(graph.get(r['vm_commit'])==r['github_commit'] for r in refs),'Missing VM commit')
    check(len({r['vm_branch'] for r in refs if r['vm_branch'].startswith('task/')})==106,'Incomplete task list')
    if (ROOT/'.git').exists() and git('rev-parse','--is-shallow-repository')=='false':
        actual=set(git('rev-list','HEAD').splitlines())
        check(set(graph.values())<=actual,'History incomplete in this clone')
        check(git('rev-list','--count',commits[-1]['github_commit'])=='345','Incorrect imported root')
        print('History OK. All 345 commits and 138 VM references resolve.')
    else:
        print('ZIP or shallow checkout. Only the mapping tables were checked.')
    for label,expected in [('clean-live',['04','01','01','18','18','18','11']),('clean-saved',[])]:
        summary=json.loads((ROOT/'docs/verification/iq-nomusic-01'/(label+'.json')).read_text())
        check(summary['network_denied'] and summary['effects_only'] and summary['status']=='PASS','Unexpected test result')
        check([s['feature'] for s in summary['stages']]==expected,'Unexpected model trace')
    print('Archived automated checks OK. To repeat gameplay, see docs/lineage/README.md.')

if __name__=='__main__':main()
