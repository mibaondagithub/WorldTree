#!/usr/bin/env python3
"""Four guide pages leading into the intact Korean index and full Japanese book."""
import argparse
import hashlib
import json
import os
import re
from pathlib import Path
from tempfile import TemporaryDirectory

import fitz
from reportlab.lib.colors import HexColor
from reportlab.lib.utils import ImageReader
from atlas_album import guide_titles
from atlas_proof import need, verify_build, check
from bilingual_book import OUTPUT as HANDBOOK, PREFACE, PAGES
from publish_trails import (B, W, H, M, R, Publisher, TITLE, ROOT, RELEASE, TEXT, SUB,
                            GOLD, KOREAN, DEPTHS, COLORS, TINTS, raw, fields)

NAME='WorldTree_0.2_플레이가이드와학습서.pdf'
EXTRA=4
INK='#15344A'
GREEN='#08695E'
HAZE='#E9F4EF'
GILT='#F6E5BE'
NAV=('첫걸음','수호령','철학 공방','여덟 길','전체 색인')
HEADINGS=('경제학에서 출발하기','틀린 뒤에 생기는 길','철학 공방에서 표를 세는 법','여덟 높이에서 고른 질문들')


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


def linked(d,which,extra=False):
    base=d/'Evidence'
    choice=base/(which+'.accepted')
    key=choice.read_text().strip() if choice.exists() else which
    if extra:
        key='live-screen'
    p=base/key
    need(p.parent==base and p.resolve()==p and (key==which or key.startswith(which+'-')),"Unexpected capture path")
    review=check(p,which,RELEASE)
    if which=='live':
        need(review['hint']['mode']=='live',"Must be a real response")
    elif which=='film':
        need(review['hint']['mode']=='saved',"Must be a stored response")
    return p,review


def bookpage(n):
    return EXTRA+PREFACE+n


class Navigator(Publisher):
    def __init__(self,file,d):
        super().__init__(file,'플레이 가이드와 학습서',EXTRA)
        self.links=[]
        self.directories={}
        self.results={}
        for key in ['index','film','live']:
            self.directories[key],self.results[key]=linked(d,key,key=='live' and (d/'Evidence/live-screen/pass.txt').exists())
        guide_titles(raw,json.loads((ROOT/'docs/beta/titles_02.json').read_text()),local_only=False)
        self.routes=json.loads((ROOT/'docs/beta/tours_02.json').read_text())
        need(len(self.routes)==8,'Difficulty levels')

    def link(self,left,top,width,height,target):
        rect=fitz.Rect(left,top,left+width,top+height)
        need(fitz.Rect(0,0,W,H).contains(rect) and rect.get_area()>0,'Link must fit')
        for page,r,_ in self.links:
            if page==self.i:
                need(not rect.intersects(r),"Overlapping buttons")
        self.links.append((self.i,rect,target))

    def begin(self,band=False):
        self.page('guide'+str(self.i+1),HEADINGS[self.i])
        if band:
            self.image('Dawn',0,0,W,116,focus=(.61,.53))
            self.fill(0,116,W,29,INK)
            y=135
        else:
            self.fill(0,0,W,38,INK)
            y=24
        self.put(TITLE,M,y,11,'S','#FFFFFF')
        self.put('플레이 가이드    /    '+RELEASE,R,y,9.6,'B',GILT,139,1)
        self.line(778)
        for j,name in enumerate(NAV):
            w=(B-16)/5
            x=M+(w+4)*j
            self.fill(x,790,w,25,INK if j+1==self.i else HAZE)
            self.put(('G'+str(j+1) if j<4 else 'K1')+'   '+name,x+w/2,806.9,
                     9.6,'B','#FFFFFF' if j+1==self.i else GREEN,w-6,.5)
            self.link(x,790,w,25,j+1)
        self.put('위의 메뉴와 색이 있는 단원명을 누르면 해당 쪽이 열립니다.',M,830,8.8,'K',SUB,B)
        self.put('G'+str(self.i),R,830,9,'B',GOLD,26,1)

    def shot(self,key,frame,x,y,width):
        src=self.directories[key]/(frame+'.png')
        need(src.is_file() and src.resolve()==src,'Missing game capture')
        pic=ImageReader(str(src))
        w,h=pic.getSize()
        ratio=width*h/w
        need(0<ratio<260 and width>160 and y+ratio<=775,'Full height capture')
        self.c.drawImage(pic,x,H-y-ratio,width,ratio)
        return y+ratio

    def button(self,x,y,w,label,number):
        self.fill(x,y,w,30,HAZE)
        self.put(label,x+10,y+19.6,10.5,'B',GREEN,w-59,0,9.3)
        self.put(str(number)+'쪽',x+w-10,y+19.6,9.6,'B',GREEN,39,1)
        self.link(x,y,w,30,bookpage(number))

    def first(self):
        self.begin(True)
        self.put('경제학에서 첫걸음 떼기',M,188,23,'B')
        self.put('社会科学   /   中学校',R,185,11,'S',GREEN,170,1)
        self.put('노래, 독서, 그림 중 하나만 고를 수 있다면 무엇을 포기하는 셈일까요?',M,217,12.1,'K')
        self.put('01   학문의 가지를 고르기',M,254,11.8,'B',GREEN)
        self.put('学びの枝を選ぶ    /    さがす',M+178,254,12.2,'J')
        self.put('02   검색하고 출발하기',M,280,11.8,'B',GREEN)
        self.put('５．２   機会費用    /    店番の機会費用    /    ここから出発',M+178,280,11.6,'J',TEXT,B-178)
        w=(B-12)/2
        stop=self.shot('index','04-search',M,301,w)
        self.shot('index','05-harbour',M+w+12,301,w)
        need(stop<484,'Search image')
        self.put('번호와 검색어를 함께 넣은 결과',M,498,10.3,'K',SUB)
        self.put('여우 앞에 보이는 비석이 출발점입니다.',M+w+12,498,10.3,'K',SUB)
        self.line(517)
        self.put('산길을 오르면 깊이가, 다리를 건너면 분야가 바뀝니다.',M,549,15,'B',TEXT,B)
        self.put('이동',M,580,11.4,'B',GREEN)
        self.put('Mac은 W A S D나 방향키로 걷고 드래그로 시선을 돌립니다.',M+61,580,11.2,'K')
        self.put('터치할 때는 왼쪽 원으로 걷고 오른쪽을 쓸어 시선을 바꿉니다.',M+61,599,11.2,'K')
        self.put('비석',M,628,11.4,'B',GREEN)
        self.put('石碑を読む',M+61,628,11.6,'J')
        self.put('단원 읽기',M+142,628,11.1,'K',SUB)
        self.put('木霊に挑む',M+238,628,11.6,'J')
        self.put('문제 풀기',M+319,628,11.1,'K',SUB)
        self.put('지도',M,657,11.4,'B',GREEN)
        self.put('世界樹    /    知の星図',M+61,657,11.6,'J')
        self.put('별 하나를 고르면 그 단원으로 시선이 옮겨 갑니다.',M+200,657,10.7,'K',TEXT,B-200)
        self.button(M,684,w,'출발   가게를 지키는 기회비용',269)
        self.button(M+w+12,684,w,'연결   심리학에서 느끼는 1분',260)
        self.put('다른 곳에서 시작해도 됩니다. 전 분야 42개에 초등부터 연구까지 대표 단원 8개씩이 있습니다.',M,741,10.1,'K',SUB,B)
        self.put('앞의 네 쪽은 G, 한국어 찾아보기는 K로 표시했습니다. 일본어 본문 쪽수는 원래 번호 그대로입니다.',M,758,10.1,'K',SUB,B)

    def help(self):
        self.begin()
        self.put('틀린 뒤에 생기는 길',M,82,23,'B')
        self.put('風の谷ではじめる',R,80,13.4,'S',GREEN,178,1)
        self.put('타이틀에서 서장을 고릅니다. 물레까지 다녀온 뒤 초원의 부엉이를 만나 보세요.',M,110,11.8,'K')
        x=M+284
        stop=self.shot('live','19-advice',M,142,266)
        need(stop<=345,'Tutor picture')
        ms=self.results['live']['hint']['milliseconds']
        self.put('오답을 바탕으로 묻기',x,159,14.4,'B',GREEN)
        self.put('まちがいノート    /    精霊に聞く',x,189,12,'J')
        self.put('120 m를 2분에 갔다면 초당 몇 m일까요?',x,216,10.8,'K',TEXT,R-x)
        self.put('60을 골랐다가 틀린 뒤 이렇게 물었습니다.',x,234,10.8,'K',TEXT,R-x)
        self.put('「分で割ったのに、どうして違うの？」',x-6,262,12.4,'S',GREEN,R-x+6)
        self.put('초록색 줄 아래 질문은 기기에서 생성됐고',x,291,10.6,'K',TEXT,R-x)
        self.put('아래 보충 설명은 미리 작성한 글입니다.',x,309,10.6,'K',TEXT,R-x)
        self.put('Mac의 별도 시험에서 생성까지 '+format(ms/1000,'.2f')+'초',M,stop+18,9.6,'K',SUB,266)
        self.fill(M,372,B,85,HAZE)
        self.put('保存済みヒント',M+13,396,12.2,'J',GREEN)
        self.put('모델의 답변은 틀리거나 늦을 수 있습니다. 저장 단서는 인터넷 없이도 읽을 수 있습니다.',M+13,417,11,'K',TEXT,B-26)
        self.put('서장에서는',M+13,440,10.4,'K',SUB)
        self.put('待たずにヒントを見る',M+78,440,11.4,'J')
        self.put('본편에서는',M+239,440,10.4,'K',SUB)
        self.put('待たずに手帳を開く',M+307,440,11.4,'J')
        self.put('같은 체급으로 달라지는 모습',M,494,15.6,'B')
        stop=self.shot('film','30-twins',M,517,266)
        self.put('再挑戦    /    脱皮する    /    転移門',x,541,12,'J',GREEN,R-x)
        for i,line in enumerate(['분을 초로 바꿔 다시 도전하세요.', '승리하면 물레까지 지름길이 열립니다.', '바로 전이할지 걸어갈지는 직접 정합니다.']):
            self.put(line,x,571+i*18,10.6,'K',TEXT,R-x)
        self.put('그림의 두 여우는 체급이 모두 8,000입니다.',x,645,10.5,'K',SUB,R-x)
        self.put('수학 이력은 뿔로, 물리 이력은 지느러미로',x,663,10.5,'K',SUB,R-x)
        self.put('남았습니다. 서장과 본편의 성장은 별개입니다.',x,681,10.5,'K',SUB,R-x)
        need(stop<717,'Twins image')
        w=(B-12)/2
        self.button(M,726,w,'복습   시간과 길이의 단위',4)
        self.button(M+w+12,726,w,'다시 풀기   평균 속력과 거리',5)

    def vote(self):
        self.begin()
        self.put('둘 다 과반이면 함께 통과할까?',M,82,22.4,'B',TEXT,B)
        self.put('哲学・倫理学・宗教学　 /　研究の最前線　 /　集団認識論と判断の集約',M,112,11.6,'J',GREEN,B)
        self.put('세 사람이 문서의 연대와 서명을 심사합니다. 각자 두 조건을 모두 인정해야 채택에 찬성합니다.',M,147,11.5,'K',TEXT,B)
        self.put('먼저 조건별로 찬성표를 세어 보세요. 다음에는 사람별로 채택에 찬성할지 확인하세요.',M,168,11.5,'K',TEXT,B)
        cols=[M+58,M+187,M+325,M+452]
        self.fill(M,197,B,37,INK)
        for j,label in enumerate(('심사자','오래된 문서','진짜 서명','둘 다 인정')):
            self.put(label,cols[j],221,11.2,'B','#FFFFFF',105,.5)
        votes=[(1,1),(1,0),(0,1)]
        for i,(a,b) in enumerate(votes):
            y=234+i*40
            self.fill(M,y,B,40,'#F5F0E6' if i%2==0 else '#FBF8F0')
            self.put(['가','나','다'][i],cols[0],y+24,11.6,'B',TEXT,36,.5)
            for k,v in enumerate((a,b,a*b),1):
                l=cols[k]-26
                self.fill(l,y+9,52,22,GREEN if v else '#E4D7C5')
                self.put('찬성' if v else '반대',cols[k],y+24,10.2,'B','#FFFFFF' if v else TEXT,42,.5)
        self.fill(M,354,B,37,HAZE)
        sums=[sum(a for a,b in votes),sum(b for a,b in votes),sum(a*b for a,b in votes)]
        for j,num in enumerate(['찬성표']+[str(v)+'표' for v in sums]):
            self.put(num,cols[j],378,11.8,'B',GREEN if j<3 else GOLD,94,.5)
        self.put('두 조건이 각각 2표를 받았지만, 둘 다 인정한 사람은 ‘가’뿐입니다.',M,421,12,'B',TEXT,B)
        self.put('각 조건의 다수결을 결합하면 채택됩니다. 세 사람의 최종 판단을 모으면 부결됩니다.',M,443,11.1,'K',SUB,B)
        self.put('게임에서는',M,473,10.9,'K',TEXT)
        self.put('6.3    /    研究の最前線    /    体験',M+76,473,11.2,'J',GREEN)
        self.put('을 골라 찬성자 수를 바꿔 보세요.',M+260,473,10.8,'K',TEXT,B-260)
        self.line(494)
        self.put('철학에서 컴퓨터과학으로',M,529,15.6,'B')
        self.put('한 문제를 맞히면 같은 높이의 연결 단원으로 전이할 수 있습니다. 다음 질문에서는 서로 다른',M,554,11.1,'K',TEXT,B)
        self.put('출발 상태가 같은 곳에 모이도록 하는 입력을 찾습니다. 두 문제에서 순서의 역할을 비교하세요.',M,572,11.1,'K',TEXT,B)
        w=(B-12)/2
        self.button(M,593,w,'출발   집단 인식론과 판단 집계',365)
        self.button(M+w+12,593,w,'연결   동기화 단어와 체르니 추측',23)
        self.fill(M,649,B,107,'#F5EBD8')
        self.put('이어서 하려면 본편에서 직접 저장하세요.',M+14,674,12.1,'B',INK)
        self.put('記録    /    この端末にしおりを保存    /    保存する',M+14,697,11.5,'J',GREEN)
        self.put('しおりから再開',R-12,697,11.5,'J',GREEN,145,1)
        self.put('책갈피는 하나입니다. 덮어쓰기 전에 정답 수를 확인하세요. 서장의 진척과 자유 입력,',M+14,722,10.5,'K',TEXT,B-28)
        self.put('시험 도중의 답은 저장하지 않습니다. PDF를 넘겨도 게임 기록은 달라지지 않습니다.',M+14,739,10.5,'K',TEXT,B-28)

    def roads(self):
        self.begin()
        self.put('여덟 높이에서 고른 질문들',M,82,21.6,'B')
        self.put('학년을 건너뛰어도 됩니다. 색이 있는 단원명을 누르면 해당 교재가 바로 열립니다.',M,109,11.2,'K',TEXT,B)
        x1=M+82
        width=(B-94)/2
        x2=x1+width+12
        self.put('높이',M,139,10,'B',SUB)
        self.put('출발 단원',x1,139,10,'B',SUB)
        self.put('같은 높이에서 연결되는 단원',x2,139,10,'B',SUB)
        self.line(149)
        for h,row in enumerate(self.routes):
            y=156+72*h
            i,level=divmod(row['seq'],8)
            j=fields[i]['lessons'][level]['destination']
            need(level==h and 0<=j<len(fields),'Route')
            self.put(DEPTHS[h],M+1,y+17,10.7,'B',GOLD,x1-M-7)
            self.put(str(h+1).zfill(2),M+1,y+42,15,'S',SUB)
            for f,x,key,title,page in ((i,x1,'code','src','p'),(j,x2,'dest','goal','other')):
                lesson=fields[f]['lessons'][h]
                need((fields[f]['code'],lesson['title'],lesson['page'])==(row[key],row[title],row[page]),'Route changed')
                group=fields[f]['group']
                self.put(fields[f]['code']+'    '+KOREAN[f],x+1,y+13,9,'B',COLORS[group],width-38)
                self.put(str(row[page])+'쪽',x+width-3,y+13,9,'K',SUB,34,1)
                self.fill(x,y+20,width,37,TINTS[group])
                self.put(lesson['ko'],x+6,y+34.5,10.7,'B',COLORS[group],width-11,0,8.7)
                self.put(lesson['title'],x+6,y+49.5,10.3,'J',TEXT,width-11,0,8.6)
                self.link(x,y+2,width,56,bookpage(row[page]))
        self.line(731)
        self.put('제시한 길은 두 질문을 연결해 보는 예입니다. 산길과 양옆 다리는 정답을 맞히기 전에도 열려 있습니다.',M,754,10.2,'K',SUB,B)


def annotate(source,nav,steps,destination):
    with fitz.open(source) as book,fitz.open(nav) as first:
        need(len(book)==PREFACE+PAGES and len(first)==EXTRA,'Book shape')
        outlines=book.get_toc()
        labels=book.get_page_labels()
        book.insert_pdf(first,start_at=0)
        book.set_page_labels([dict(startpage=0,prefix='G',firstpagenum=1,style='D')]+
                             [dict(item,startpage=item['startpage']+EXTRA) for item in labels])
        book.set_toc([[1,title,i+1] for i,title in enumerate(HEADINGS)]+
                     [[n,t,k+EXTRA] for n,t,k in outlines],collapse=1)
        for i,r,num in steps.links:
            book[i-1].insert_link({'kind':fitz.LINK_GOTO,'from':r,'page':num-1,'to':fitz.Point(0,0)})
        meta=book.metadata
        meta['title']=TITLE+'　｜　플레이 가이드와 학습서　'+RELEASE
        book.set_metadata(meta)
        book.save(destination,garbage=3,deflate=True)


def signatures(page,offset=0):
    links=[]
    for link in page.get_links():
        need(page.rect.contains(link['from']),'Link outside the page')
        if link['kind']==fitz.LINK_NAMED and link.get('view')=='Fit' and str(link.get('page')).isdigit():
            target=int(link['page'])-1
            doc=page.parent
            ref=int(re.search(r'/Dest\s*\[\s*(\d+)\s+0\s+R',doc.xref_object(link['xref']))[1])
            need(0<=target<len(doc) and ref==doc.page_xref(target),'Unresolved Fit destination')
            links.append(('G',target-offset))
        elif link['kind']==fitz.LINK_GOTO:
            links.append(('G',link['page']-offset))
        elif link['kind']==fitz.LINK_URI:
            links.append(('U',link['uri']))
        else:
            raise ValueError('Unexpected link type '+str(link['kind']))
    return sorted(links)


def validate(source,nav,steps,destination):
    need(destination.is_file() and destination.resolve()==destination,'Missing regular guide')
    internal=external=0
    with fitz.open(source) as original,fitz.open(destination) as book,fitz.open(nav) as first:
        need(len(book)==EXTRA+PREFACE+PAGES,'Page count')
        need(len(book.get_toc())==len(book),'Contents')
        need([book[i].get_label() for i in [0,3,4,18,19,-1]]==['G1','G4','K1','K15','1','391'],'Labels')
        need(book.get_toc()[4:]==[[l,s,k+EXTRA] for l,s,k in original.get_toc()],'Handbook outline')
        for n in range(EXTRA):
            p=book[n]
            q=first[n]
            need(p.get_text()==q.get_text() and p.get_text().strip(),'Play guide text '+str(n))
            need(p.get_pixmap(annots=False).digest==q.get_pixmap(annots=False).digest,'Image mismatch '+str(n))
            targets=sorted([('G',num-1) for k,_,num in steps.links if k==n+1])
            need(signatures(p)==targets,'Guide chapter links '+str(n))
            for word in p.get_text('words'):
                need(fitz.Rect(p.rect).contains(fitz.Rect(*word[:4])),'Overflow '+str(word[4]))
            actual=p.get_links()
            for k,rect,t in steps.links:
                if k==n+1:
                    need(any(a.get('page')==t-1 and max(abs(x-y) for x,y in zip(rect,a['from']))<.02 for a in actual),'Guide hit area')
        for i,page in enumerate(original):
            p=book[i+EXTRA]
            need(p.get_label()==page.get_label() and p.get_text()==page.get_text(),'Page mismatch '+str(i))
            before=signatures(page)
            need(before==signatures(p,EXTRA),'Changed handbook link '+str(i))
            internal+=sum(t[0]=='G' for t in before)
            external+=sum(t[0]=='U' for t in before)
        need(internal==3115 and external==42,'Unexpected number of links')
        need(len(steps.links)==42,'Links in new pages')
        for n,part in [(4,'時間'),(5,'速さ'),(23,'同期語'),(365,'集団認識論'),(269,'機会費用'),(260,'心で測る')]:
            need(part in ''.join(book[bookpage(n)-1].get_text().split()),'Wrong chapter '+str(n))
        print('Verified',len(book),'pages,',len(steps.links),'new links,',internal,'original jumps and',external,'references')
        print(destination.name,destination.stat().st_size,sha(destination))


def build(folder,source,destination,read):
    need(source.is_file() and source.resolve()==source,'Source PDF')
    need(destination.resolve()==destination and destination.name==NAME,'Output guide')
    need(destination.exists()==read,'Use --check to verify an existing guide')
    with TemporaryDirectory(prefix='WorldTree-guide-',dir=destination.parent) as tmp:
        nav=Path(tmp)/'guide.pdf'
        steps=Navigator(nav,folder)
        steps.first()
        steps.help()
        steps.vote()
        steps.roads()
        steps.end()
        out=destination if read else Path(tmp)/NAME
        if not read:
            annotate(source,nav,steps,out)
        validate(source,nav,steps,out)
        if not read:
            os.link(out,destination)


if __name__=='__main__':
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument('id')
    ap.add_argument('--check',action='store_true')
    args=ap.parse_args()
    directory,_,version=verify_build(args.id)
    need(version==RELEASE,'Game version')
    data=hashlib.sha256((ROOT/'Assets/Resources/Canopy.json').read_bytes()).hexdigest()
    original=directory.parent/('Study-'+RELEASE+'-'+data[:7])/HANDBOOK
    build(directory,original,directory/NAME,args.check)
