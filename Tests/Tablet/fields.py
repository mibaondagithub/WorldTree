"""Independent tablet touch plan for the 42 saved inquiry routes."""
from pathlib import Path
import json
import re

BASE=Path(__file__).resolve().parents[2]
def itinerary(mode):
    if not re.fullmatch('group[1-6]',mode):
        raise ValueError('Expected group1 to group6')
    book=json.loads((BASE/'Assets/Resources/Canopy.json').read_text())
    profiles=json.loads((BASE/'Assets/Resources/Inquiry.json').read_text())['profiles']
    solutions={}
    for n in range(1,8):
        for review in json.loads((BASE/f'Tests/QA/Inquiry/fq{n}.json').read_text()):
            key=review['case']
            assert review['code'] not in solutions and len(key)==1 and key[0] in range(3)
            solutions[review['code']]=key[0]
    assert len(profiles)==len(solutions)==len(book['fields'])==42
    rows=[]
    for i,(lesson,profile) in enumerate(zip(book['fields'],profiles)):
        code=lesson['code']
        assert code==profile['fieldCode']
        if lesson['group']!=int(mode[-1])-1: continue
        field,level=profile['anchorLeaf'].split('/')
        assert field==code and int(level) in range(8)
        rows.append((code,i,int(level),solutions[code]))
    assert len(rows)==[7,11,5,5,9,5][int(mode[-1])-1]
    return rows

def source(mode):
    template=Path(__file__).with_name("InquiryFields.swift").read_text()
    cells=[row[1:] for row in itinerary(mode)]
    return template.replace('/* active branch */0',str(int(mode[-1])-1)).replace(
        '[/* expedition */]',json.dumps(cells))

def verify_group(records,mode,require):
    rows=itinerary(mode)
    groups=[]
    for item in records:
        if not groups or groups[-1][0]['page']!=item['page']:groups.append([])
        groups[-1].append(item)
    require([g[0]['page'] for g in groups]==['Title','Courses']+['Inquiry','Courses']*len(rows),
            'Complete return for each chapter')
    require(any(t['playing']=='True' and t['score']=='0' for t in groups[0]),'Home music on start')
    for pos,(code,field,height,choice) in enumerate(rows):
        before,active,after=groups[1+2*pos:4+2*pos]
        require(all(r['code']==code and r['experimentAI']=='False' for r in active),code+' saved route')
        require(all(r['desk']=='Lesson' and int(r['pick'])==field*8+height for r in (before[-1],after[0])),code+' source lesson')
        path=[]
        for state in active:
            if not path or path[-1]!=state['inquiry']:path.append(state['inquiry'])
        require(path=='Hub Observe Query Results Preview Results Lab Teach'.split(),code+' path '+str(path))
        require(any(t['inquiry']=='Observe' and t['studied']=='True' for t in active),code+' registered')
        require(any(t['inquiry']=='Lab' and t['opened']==t['measured']=='True' for t in active),code+' compared results')
        require(any(t['inquiry']=='Teach' and t['retry']=='True' and t['completed']=='False' for t in active),code+' transfer retry')
        require(active[-1]['completed']=='True',code+' completed')
        require(any(t['touch']=='True' for t in active),code+' real simulator touch')
        require(any(t['playing']==t['playlist']=='True' and 1<=int(t['score'])<=6 for t in active),code+' game soundtrack')
        require(all(before[-1][k]==after[0][k] for k in
            'p pick leaf z region yaw gates gate rights pending solved notes pass stage crest'.split()),code+' original progress')
    require(groups[-1][-1]['desk']=='Routes','Back at chapter list')
    print('Saved inquiry touch routes',len(rows),'x4',mode)
