#!/usr/bin/env python3
"""Make a searchable Korean table of contents with direct links to the original Japanese editions."""
import argparse
from pathlib import Path

from atlas_album import guide_titles, read_json
from publish_trails import (
    B, BOUNDS, COLORS, DEPTHS, GOLD, H, KO_NAMES, KOREAN, M, R, RELEASE, ROOT,
    SUB, TEXT, TINTS, TITLE, W, Publisher, digest, field, field_page, fields, full, play,
    unit, raw
)

OUTPUT="WorldTree_0.2_한국어색인_일본어학습서.pdf"
PREFACE=15
PAGES=391


def index(i):
    return 'kr'+str(i//3)


def chapter(number):
    return PREFACE+number


class Bilingual(Publisher):
    def __init__(self,file):
        super().__init__(file,'한국어 색인과 일본어 학습서',PREFACE+PAGES)
        self.c.addPageLabel(0,style="ARABIC",start=1,prefix="K")
        self.c.addPageLabel(PREFACE,style="ARABIC",start=1)

    def transition(self):
        # Keep the game's original handbook references stable on every sheet.
        if self.i!=PREFACE:
            raise ValueError(self.i)
        self.c.showPage()
        self.i=0
        self.total=PAGES

    def footer(self,link,caption='',font='J'):
        super().footer(link,caption,font)
        part=(self.i-6)//9 if 6<=self.i<=383 else None
        target='ko' if part is None else index(part)
        self.put("한국어 색인",R-96,H-22,8.6,'K',COLORS[0],65,1)
        self.go(target,R-162,H-39,73,31)

    def end(self):
        if self.i!=PAGES:
            raise ValueError(self.i)
        self.i+=PREFACE
        self.total+=PREFACE
        super().end()

    def bottom(self,first=False):
        self.line(H-42)
        self.put(TITLE,M,H-22,8.5,'J',SUB)
        anchors=[("서장","valley"),("일곱 이야기",play(0)),("표지","cover")] if first else [
            ("분야 선택","ko"),("서장","valley"),("일본어 목차","toc1")]
        for x,(label,dest) in zip((M+204,M+266,M+336),anchors):
            self.put(label,x,H-22,8.9,'B',GOLD,60,.5)
            self.go(dest,x-30,H-39,60,31)
        self.put(f"v{RELEASE}     /     K{self.i}   ·   K{PREFACE}",R,H-22,9,'J',SUB,99,1)


def first(p):
    p.page('ko','한국어 색인 · 분야 선택')
    p.image("Dawn",0,0,W,113,focus=(.5,.55))
    p.put("한국어로 찾고 일본어로 읽기",M,154,21.8,'B',TEXT,B-128)
    p.put("336단원   /   1,020문항",R,152,10.8,'K',COLORS[0],128,1)
    p.put("분야 이름을 누르면 여덟 단계의 한일 제목이 나옵니다. 단원 제목을 누르면 문제와 풀이가 열립니다.",M,182,10.65,'K',TEXT,B)
    p.put("‘기회비용’으로 경제학과 농학을, ‘다수결’로 정치학과 철학을 찾아 비교해 보세요.",M,201,10.45,'K',SUB,B)
    for g in range(6):
        lo,hi=BOUNDS[g:g+2]
        top=[224,440,581][g//2]
        w=(B-23)/2
        x=M+(w+23)*(g%2)
        ink=COLORS[g]
        p.line(top,x,x+w,ink,1.4)
        p.put(KO_NAMES[g],x,top+24,14,'B',ink)
        p.put(f'{hi-lo}개 분야',x+w,top+23,9.2,'K',SUB,99,1)
        for k in range(lo,hi):
            b=top+46+(k-lo)*14.6
            p.put(fields[k]['code'],x,b,9.45,'J',ink)
            p.put(KOREAN[k],x+30,b,10.25,'K',TEXT,175)
            p.put(f'K{2+k//3}',x+w,b,9.2,'J',SUB,41,1)
            p.go(index(k),x,b-11.8,w,14.5)
    p.line(750)
    p.put("K1–K15는 이 파일의 한국어 색인입니다. 그 뒤 본문 1–391쪽은 일본어 학습서의 쪽수를 따릅니다.",M,768,9.45,'K',SUB,B)
    p.put("본문 아래의 ‘한국어 색인’을 누르면 원래 분야로 돌아옵니다. 본편 1,008문항과 서장 12문항을 담았습니다.",M,785,9.45,'K',SUB,B)
    p.bottom(True)


def paired(p,start):
    a,b=fields[start]['code'],fields[start+2]['code']
    p.page(index(start),f'{a}–{b}  ·  '+', '.join(KOREAN[start:start+3]),1)
    p.put('단원 제목 대조표',M,48,18.6,'B',TEXT,206)
    p.put("제목은 해당 단원으로, 맨 오른쪽 번호는 같은 높이의 연결 단원으로 이동합니다.",R,46,9.5,'K',SUB,B-171,1)
    p.put('단계',M+2,78,9.3,'B',SUB)
    p.put('한국어 제목',M+54,78,9.3,'B',SUB)
    p.put('게임의 일본어 제목',M+267,78,9.3,'B',SUB)
    p.put('본문',R-43,78,9.3,'B',SUB,30,1)
    p.put('연결',R-6,78,9.3,'B',SUB,30,1)
    for rank,i in enumerate(range(start,start+3)):
        f=fields[i]
        tone=f['group']
        ink=COLORS[tone]
        y=90+rank*230
        p.fill(M,y,B,31,TINTS[tone])
        p.put(f['code'],M+7,y+21,11.2,'J',ink,30)
        p.put(KOREAN[i],M+41,y+21,12.2,'B',ink,198)
        p.put(f['name'],M+267,y+21,11.5,'S',ink,169)
        p.put(f"{field_page(i)}쪽 안내",R-6,y+21,9.4,'K',ink,71,1)
        p.go(field(i),M,y,B,31)
        for h,l in enumerate(f['lessons']):
            base=y+50+h*22
            d=l['destination']
            p.put(DEPTHS[h],M+2,base,9.25,'K',SUB,49)
            p.put(l['ko'],M+54,base,10.05,'K',TEXT,207)
            p.put(l['title'],M+267,base,10.2,'J',TEXT,B-349)
            p.put(str(l['page']),R-43,base,9.85,'J',SUB,30,1)
            p.put(fields[d]['code'],R-6,base,10.0,'J',ink,30,1)
            p.go(unit(i,h),M,base-14.8,B-38,21.9)
            p.go(unit(d,h),R-37,base-14.8,37,21.9)
            p.line(base+7.2,M,R,weight=.37)
    p.put("각 분야에서 초등부터 연구까지 대표 단원을 하나씩 선정했습니다. 연구 단계의 읽을거리는 분야별 안내에 있습니다.",M,786,9.4,'K',SUB,B)
    p.bottom()


def render(path):
    if path.exists():
        raise FileExistsError(path)
    path.parent.mkdir(parents=True,exist_ok=True)
    guide_titles(raw,read_json(ROOT/'docs/beta/titles_02.json'),local_only=False)
    p=Bilingual(path)
    first(p)
    for i in range(0,42,3):
        paired(p,i)
    p.transition()
    full(p)


def verify(path):
    from check_handbook import Check, need, keys, valley, workshops, tales
    guide_titles(raw,read_json(ROOT/'docs/beta/titles_02.json'),local_only=False)
    report=Check(path,PREFACE+PAGES)
    need(report.doc[0].get_label()=='K1' and report.doc[14].get_label()=='K15','index numbering')
    need(report.doc[PREFACE].get_label()=='1' and report.doc[-1].get_label()=='391','numbering')
    report.goes(1,chapter(1),chapter(4),chapter(384))
    for q,(k,_,_,prompt,hint,*opts) in enumerate(valley):
        report.has(chapter(4+q//6),prompt,hint,*opts,keys[k][1],'答 '+str(opts.index(keys[k][0])+1))
    cnt=0
    for i,f in enumerate(fields):
        p=2+i//3
        head=chapter(field_page(i))
        need(report.internal[0][i]==p,'entry',i)
        report.has(1,KOREAN[i])
        report.has(p,KOREAN[i],f['name'])
        report.goes(p,1,head,chapter(2),chapter(4))
        report.has(head,f['name'],f['place'],f['mystery'],*workshops[i][:3],f['reading']['credit'],f['reading']['why'])
        need(report.external[head-1]==[f['reading']['url']],head,'reading')
        report.goes(head,p)
        for h,l in enumerate(f['lessons']):
            n=head+1+h
            target=chapter(field_page(l['destination'])+1+h)
            report.has(p,l['title'],l['ko'])
            pair=(i%3)*17+1+h*2
            need(report.internal[p-1][pair:pair+2]==[n,target],i,h,'index destinations')
            report.goes(head,n)
            report.goes(chapter(2+i//21),head,n)
            report.has(n,l['title'],l['idea'],l['example'],l['link'],'한국어 색인')
            report.goes(n,head,p,target)
            for k,q in enumerate(l['quiz']):
                report.has(n,q['prompt'],q['hint'],q['answer'],*q['choices'],str(k+1)+' / '+str(q['key']+1))
                cnt+=1
    for k,(title,ids) in enumerate(tales):
        report.has(chapter(384+k),*title)
        report.goes(chapter(384+k),*(chapter(field_page(i)) for i in ids))
    for n in range(1,PAGES+1):
        if n<6 or n>383:
            report.goes(chapter(n),1)
    report.has(chapter(391),digest)
    need(cnt==1008 and sum(map(len,report.external))==42,'counts')
    print('Validated 336 Korean-Japanese pairs, 336 links across fields, 391 backlinks, 1,020 prompts with keys and 42 references.')


if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument("directory",type=Path)
    ap.add_argument("--check",action="store_true")
    args=ap.parse_args()
    file=args.directory/OUTPUT
    if not args.check:
        render(file)
    verify(file)
