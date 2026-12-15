#!/usr/bin/env python3
"""Offline indexes and a printable Japanese companion drawn from the actual release."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
from urllib.parse import urlparse

from reportlab.pdfgen import canvas
from reportlab.lib.colors import HexColor
from reportlab.lib.pagesizes import A4
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics as fm
from reportlab.pdfbase.ttfonts import TTFont
from bind_trails import BOOK, ROOT, encoded

W,H=A4
M=36
R=W-M
B=R-M
ART=ROOT/'Assets/Resources/Ink'
JP=ROOT/'Assets/Resources/Fonts'
KR=Path(os.getenv('WT_KR_FONTS','/Applications/Microsoft Word.app/Contents/Resources/DFonts'))
FONTS={'J':JP/'ZenMaruGothic-Medium.ttf','S':JP/'ShipporiMincho-SemiBold.ttf',
       'K':KR/'malgun.ttf','B':KR/'malgunbd.ttf'}
for name,path in FONTS.items():
    fm.registerFont(TTFont(name,str(path)))

beta=(ROOT/'Assets/Core/Beta.cs').read_text()
TITLE=re.search(r'const string Title = "([^"]+)"',beta).group(1)
RELEASE=re.search(r'const string Version = "([^"]+)"',beta).group(1)
JP_NAMES=re.findall('"([^"]+)"',re.search(r'string\[\] Fields = \{(.*?)\}',beta).group(1))
KO_NAMES=['자연과학','공학·기술','의학·보건학','농학·수의학','사회과학','인문학·예술']
KOREAN=(
    '수학|정보·컴퓨터과학|물리과학|화학|지구·환경과학|생물과학|기타 자연과학|'
    '토목공학|전기·전자·정보공학|기계공학|화학공학|재료공학|의공학|환경공학|환경생명공학|산업생명공학|나노기술|기타 공학·기술|'
    '기초의학|임상의학|건강과학|의료생명공학|기타 의학|'
    '농학·임학·수산학|축산·낙농과학|수의학|농업생명공학|기타 농학|'
    '심리·인지과학|경제·경영학|교육학|사회학|법학|정치학|사회·경제지리학|미디어·커뮤니케이션|기타 사회과학|'
    '역사·고고학|언어·문학|철학·윤리·종교학|예술|기타 인문학').split('|')
DEPTHS=['초등','중등','고등','학부 기초','학부 심화','석사','박사','연구 최전선']
COLORS=['#1A6659','#91401E','#305889','#5F6224','#943B42','#634477']
TINTS=['#EDF6F1','#FCF0E2','#ECF2FA','#F5F4E4','#FCF0EB','#F5EEF8']
TEXT='#182E41'
SUB='#4C6270'
GOLD='#98601D'
PAPER='#FDFBF6'
LINE='#D3D9D8'
WHITE='#FFFFFF'
GROUPS=[(0,4),(4,7),(7,11),(11,15),(15,18),(18,23),(23,28),(28,33),(33,37),(37,42)]
BOUNDS=[0,7,18,23,28,37,42]
CODES=['idx'+str(i) for i in range(10)]
PAGES=[next(2+k for k,(lo,hi) in enumerate(GROUPS) if lo<=i<hi) for i in range(42)]
def field_page(i):return 6+9*i
def field(i):return 'trail'+str(i)
def unit(i,k):return field(i)+'h'+str(k)
def play(k):return 'tale'+str(k)
VALLEY='valley'
BOOKLET='WorldTree_0.2_일본어학습서.pdf'
SHORT='WorldTree_0.2_학습내용_한장목록.pdf'
CATALOG='WorldTree_0.2_전체단원_한일목록.pdf'
digest=hashlib.sha256(BOOK.read_bytes()).hexdigest()[:12]
raw=json.loads(BOOK.read_bytes())
fields=raw['fields']
heights=raw['heights']
assert len(KOREAN)==len(fields)==42 and len(JP_NAMES)==6 and BOOK.read_bytes()==encoded()
def textfile(file):return (ROOT/file).read_text(encoding='utf-8')
def quoted(text):return re.findall(r'"([^"]*)"',text)
trials=textfile('Assets/Battle/Trials.cs')
valley=[quoted(block) for block in re.findall(r'\bMake\((".*?")\),',trials,re.S)]
keys={k:(v,e) for k,v,e in re.findall(r'\{ "([ulvd]\d+)", \("([^"]*)", "([^"]*)"\) \}',trials)}
assert len(valley)==len(keys)==12 and all(keys[x[0]][0] in x[5:] for x in valley)
workshops=[quoted(z) for z in re.findall(r'new Exhibit\((.*?)\);',textfile('Assets/Canopy/Exhibit.cs'),re.S)]
assert len(workshops)==42 and all(len(z)>=7 for z in workshops)
tales=[]
for z in textfile('Assets/Canopy/Tale.cs').split('new Tale("')[1:]:
    s='"'+z.split('")',1)[0]+'"'
    roles=[int(x) for x in re.search(r'new\[\]\{([0-9,]+)\}',s).group(1).split(',')]
    tales.append((quoted(s),roles))
assert len(tales)==7 and all(len(x)==7 and len(t)==6 for x,t in tales)
assert sorted(i for _,t in tales for i in t)==list(range(42))

def span(s,font,size):return fm.stringWidth(s,font,size)
def rows(s,font,size,width):
    # Kinsoku, with ASCII numbers, percentages and short Latin words kept intact.
    left='「『（【〔〈《(［'
    right='、。！？・：」』】）〕〉》〜,.)%％？っゃゅょァィゥェォー'
    result=[]
    for para in s.split('\n'):
        r=''
        for word in re.findall(r'[0-9]+(?:[.][0-9]+)*[%％]?|[a-zA-Z]{2,}|.',para):
            if not r and word.isspace():continue
            if span(r+word,font,size)<=width:r+=word;continue
            lead=''
            if word in right and len(r)>1:lead=r[-1];r=r[:-1]
            while r and (r[-1] in left or (lead and lead[0] in right)):
                lead=r[-1]+lead;r=r[:-1]
            result.append(r.strip());r=(lead+word).lstrip()
        if r:result.append(r.rstrip())
    return result

class Publisher:
    def __init__(self,path,kind,total):
        self.path=path
        self.c=canvas.Canvas(str(path),pagesize=A4,pageCompression=1,invariant=1,lang='ja-JP' if kind=='手帳' else 'ko-KR')
        self.i=0;self.total=total;self.kind=kind;self.arts={}
        self.c.setTitle(TITLE+'　｜　'+kind+'　'+RELEASE)
        self.c.setAuthor(TITLE)
        self.c.setSubject(f'42 fields / 336 units / 1,008 questions + 12 / {digest}')
        self.missing=set()
        self.minprint=100
    def page(self,name,heading,level=0):
        if self.i:self.c.showPage()
        self.i+=1
        self.c.bookmarkPage(name)
        if heading:self.c.addOutlineEntry(heading,name,level,closed=level==1)
        self.fill(0,0,W,H,PAPER)
    def go(self,name,x,y,w,h):
        self.c.linkRect('',name,(x,H-y-h,x+w,H-y),relative=0,thickness=0)
    def put(self,s,x,y,size=11,font='J',c=TEXT,w=None,align=0,small=7.8):
        s=str(s)
        width=span(s,font,size)
        if w is not None and width>w:size*=w/width;width=w
        if size+.001<small:raise ValueError((self.i,s,round(size,2),w))
        self.minprint=min(size,self.minprint)
        if x-align*width<-.01 or x+(1-align)*width>W+.1 or y>H-5 or y<5:
            raise ValueError((self.i,s,x,y,width))
        glyphs=fm.getFont(font).face.charToGlyph
        self.missing.update((font,ch) for ch in set(s) if not glyphs.get(ord(ch)) and not ch.isspace())
        self.c.setFont(font,size)
        self.c.setFillColor(HexColor(c))
        self.c.drawString(x-align*width,H-y,s)
    def body(self,s,x,y,w,size=11.1,leading=15,font='J',c=TEXT):
        for r in rows(s,font,size,w):
            self.put(r,x,y,size,font,c,w);y+=leading
        return y
    def fill(self,x,top,w,h,color):
        self.c.setFillColor(HexColor(color));self.c.rect(x,H-top-h,w,h,fill=1,stroke=0)
    def line(self,y,l=M,r=R,color=LINE,weight=.55):
        self.c.setLineWidth(weight);self.c.setStrokeColor(HexColor(color))
        self.c.line(l,H-y,r,H-y)
    def image(self,name,x,y,w,h,tile=None,focus=(.5,.5)):
        # Use PDF clipping paths on the original in-game assets.
        if name not in self.arts:self.arts[name]=ImageReader(str(ART/(name+'.png')))
        resource=self.arts[name];rw,rh=resource.getSize()
        k,cols,nrows=tile if tile else (0,1,1)
        cw=rw/cols;ch=rh/nrows
        sc=max(w/cw,h/ch)*(1.025 if tile else 1)
        x0=x-sc*cw*(k%cols)-(sc*cw-w)*focus[0]
        top=y-sc*ch*(k//cols)-(sc*ch-h)*focus[1]
        self.c.saveState()
        p=self.c.beginPath();p.rect(x,H-y-h,w,h)
        self.c.clipPath(p,stroke=0)
        self.c.drawImage(resource,x0,H-top-rh*sc,rw*sc,rh*sc,mask='auto')
        self.c.restoreState()
    def footer(self,link,caption='',font='J'):
        self.line(H-42)
        self.put(TITLE,M,H-22,8.5,'J',SUB)
        if caption:
            self.put(caption,W/2,H-22,8.7,font,GOLD,185,.5)
            self.go(link,W/2-91,H-39,182,31)
        self.put(f'v{RELEASE}     /     {self.i:02}  ·  {self.total:02}',R,H-22,8.7,'J',SUB,123,1)
    def end(self):
        assert self.i==self.total,(self.kind,self.i,self.total)
        if self.missing:raise ValueError(sorted(self.missing))
        self.c.save()
        print(self.kind,self.i,'pages, minimum',round(self.minprint,2),'pt,',self.path.stat().st_size,'bytes',flush=True)


def overview(p,linked):
    p.page("intro","전 분야 학습 목록")
    p.fill(0,0,W,129,TEXT)
    p.image("Dawn",0,0,W,129,focus=(.5,.55))
    p.put("전 분야 학습 목록",M,170,23,'B')
    p.put(TITLE,R,167,10.6,'S',SUB,306,1)
    p.put("42개 분야에 초등부터 연구 최전선까지 8단계씩, 총 336단원이 있습니다.",M,199,12,'K')
    p.put("본편 1,008문항과 서장 12문항은 별도입니다. 분야별 체험 42개와 이야기 7편도 만날 수 있습니다.",M,219,10.35,'K',SUB,B)
    for g in range(6):
        lo,hi=BOUNDS[g:g+2]
        col=g%2;top=[246,457,593][g//2]
        w=(B-23)/2;x=M+(w+23)*col;ink=COLORS[g]
        p.line(top,x,x+w,ink,1.4)
        p.put(KO_NAMES[g],x,top+24,14,'B',ink)
        p.put(f'{hi-lo}개 분야',x+w,top+23,9,'K',SUB,100,1)
        for k in range(lo,hi):
            b=top+46+(k-lo)*14.1
            p.put(fields[k]['code'],x,b,9,'J',ink)
            p.put(KOREAN[k],x+30,b,10.15,'K',TEXT,171)
            p.put((f'{PAGES[k]:02}쪽' if linked else f'{field_page(k)}쪽'),x+w,b,8.5,'K',SUB,41,1)
            if linked:p.go(CODES[PAGES[k]-2],x,b-11.8,w,14)
    p.line(774)
    p.put("분야 이름을 누르면 단원 목록으로 이동합니다. 마지막 12쪽에 서장 문제 목록이 있습니다." if linked else
          "오른쪽 쪽수는 별도 일본어 학습서의 분야별 첫 쪽입니다. 서장 4~5쪽, 일곱 이야기 384~390쪽.",M,791,9.3,'K',SUB,B)
    p.put(TITLE+'    /    '+RELEASE,M,H-22,8.45,'J',SUB)
    p.put("01   /   12" if linked else "01   /   01",R,H-22,8.8,'J',SUB,77,1)

def catalog(p):
    overview(p,True)
    for k,(lo,hi) in enumerate(GROUPS):
        g=fields[lo]['group']
        tone=COLORS[g]
        p.page(CODES[k],f"{KO_NAMES[g]}   {fields[lo]['code']} – {fields[hi-1]['code']}")
        p.image("Keepers",M,30,67,67,(g,3,2))
        p.put(JP_NAMES[g],119,47,12.4,'S',tone)
        p.put(KO_NAMES[g],119,76,21,'B')
        p.put("전 분야   /   "+fields[lo]['code']+" – "+fields[hi-1]['code'],R,52,10.3,'K',tone,191,1)
        p.put("쪽수는 별도 일본어 학습서 기준",R,77,9.7,'K',SUB,200,1)
        n=hi-lo;step=min(155,664/n)
        for i in range(lo,hi):
            assert fields[i]['group']==g
            f=fields[i]
            y=116+(i-lo)*step
            p.line(y,M,R,tone,.92)
            p.put(f['code'],M,y+21,11.1,'J',tone)
            p.put(KOREAN[i],M+39,y+21,13.4,'B',TEXT,181)
            p.put(f['name'],M+224,y+21,11.1,'S',tone,198)
            p.put(f'{field_page(i)}–{field_page(i)+8}쪽',R,y+21,9.25,'K',SUB,81,1)
            for j,unitdata in enumerate(f['lessons']):
                l=M+(j//4)*267
                b=y+44+(j%4)*(17.5 if n==5 else 21)
                p.put(DEPTHS[j],l,b,9.2,'K',SUB,54)
                p.put(unitdata['title'],l+55,b,10.55,'J',TEXT,197)
            t=y+step-30
            p.fill(M,t,B,21,TINTS[g])
            p.put('체험',M+7,t+14.8,9.15,'B',tone)
            p.put(workshops[i][0],M+38,t+14.8,9.55,'J',tone,245)
            p.put('지역',M+281,t+14.8,9.15,'B',tone)
            p.put(f['place'],M+314,t+14.8,9.55,'J',TEXT,195)
        if n==3:
            y=117+n*step
            p.image("Realm"+str(g//3),M,y+3,B,170,(g%3,1,3))
            p.put("게임에서 분야와 함께 만나는 수채화 원경",M,y+194,9.5,'K',SUB)
        elif n==4:
            p.put("게임의 색인에서 ‘"+fields[lo]['code']+"’처럼 분야 번호를 입력하면 해당 분야의 여덟 단원을 볼 수 있습니다.",M,773,9.2,'K',SUB,B)
        p.footer('intro','분야 목록으로','K')
    p.page(VALLEY,'서장 12문항')
    p.put('서장   /   바람의 골짜기',M,65,21,'B')
    p.put('風の谷',R,63,16,'S',COLORS[0],108,1)
    p.put('초원과 수로를 걸으며 시간, 거리, 속력, 단위 환산을 익힙니다. 일본어 학습서 4~5쪽에서 풀이를 볼 수 있습니다.',M,94,10.1,'K',SUB,B)
    for j,(label,ident) in enumerate([("시간의 단위","u"),("길이의 단위","l"),("평균 속력","v"),("거리와 시간","d")]):
        subset=[q for q in valley if q[0][0]==ident]
        y=[125,290,455,647][j]
        p.line(y,M,R,COLORS[0],1.12)
        p.put(label,M,y+24,13.9,'B',COLORS[0])
        for a,v in enumerate(subset):
            t=y+54+a*30
            p.put(v[0],M,t,10.9,'J',GOLD)
            p.put(v[3],M+45,t,11.5,'J',TEXT,392)
            p.put('초원' if v[1]=='math' else '수로',R,t,10.1,'K',SUB,59,1)
    p.put('서장의 5문항 시험은 기존 문제를 조합합니다. 본편에서도 시험에 다시 쓰는 문항은 한 번만 셌습니다.',M,775,9.5,'K',SUB,B)
    p.footer('intro','분야 목록으로','K')
    p.end()


def front(p):
    p.page("cover","学びの手帳")
    p.image('Crown',0,0,W,321)
    p.put(TITLE,M,366,14.2,'S',GOLD)
    p.put("学びの手帳",M,423,36,'S')
    p.put("第四十二の枝まで",R,419,13.1,'S',SUB,213,1)
    p.line(449,M,R,GOLD,1.08)
    p.put('42 分野　　336 章　　1,008 問　　序章の 12 問',M,482,15,'J')
    p.body('世界樹のどの枝から始めてもかまいません。たとえば町の祭り。店を開く時刻を決めるとき、経済学は見送ることになった選択に、倫理学は決め方に目を向けます。気になる問いから、別の枝へ渡ってみましょう。',M,522,B,12.4,20)
    for k,(label,sub,link,page) in enumerate([
        ("分野から探す","分野名を押すと案内へ。数字を押すとその高さの章へ。","toc1","02 – 03"),
        ("風の谷","単位と速さの小さな練習帳。","valley","04 – 05"),
        ("八つの高さ","章ごとに考え方、例題、三つの問いと解説があります。","trail0","06 – 383"),
        ("七つの物語","旅の依頼を開き、六つの分野を結びます。結末の記載あり。",play(0),"384 – 391")]):
        y=608+k*45
        p.line(y)
        p.put(label,M,y+26,12.4,'S',COLORS[0])
        p.put(sub,M+109,y+26,10.15,'J',SUB,B-191)
        p.put(page,R,y+26,10.3,'J',TEXT,77,1)
        p.go(link,M,y,B,45)
    p.footer("toc1","分野もくじ")
    for side in range(2):
        start=side*21
        p.page('toc'+str(side+1),'分野もくじ　'+('前半' if not side else '後半'))
        p.put("分野もくじ",M,55,21.6,'S')
        p.put("前半　01 – 21" if not side else "後半　22 – 42",R,52,11.8,'J',SUB,165,1)
        p.put("1 小学校　 2 中学校　 3 高校　 4 学部基礎　 5 学部応用　 6 修士　 7 博士　 8 研究の最前線",M,86,11.1,'J',SUB,B)
        p.put("分野名は案内ページへ、各番号は章のページへ移動します。",M,106,10,'J',GOLD)
        for a in range(21):
            i=a+start;f=fields[i];g=f['group'];tone=COLORS[g]
            y=124+30*a
            p.line(y)
            p.put(f['code'],M,y+19.1,10.65,'J',tone)
            p.put(f['name'],M+35,y+19.1,11.25,'S',TEXT,189)
            p.put(field_page(i),M+252,y+19.1,10.25,'J',SUB,30,1)
            p.go(field(i),M,y,261,29)
            for j in range(8):
                x=M+280+j*32.6
                p.fill(x-12.5,y+4,25,21,TINTS[g])
                p.put(j+1,x,y+18.5,10.5,'J',tone,24,.5)
                p.go(unit(i,j),x-13,y+2,26,26)
        p.line(754)
        p.put("表紙",M,781,10.3,'J',GOLD);p.go('cover',M,756,77,38)
        p.put("序章　風の谷",M+121,781,10.3,'J',GOLD);p.go('valley',M+114,756,94,38)
        p.put("七つの物語",M+256,781,10.3,'J',GOLD);p.go(play(0),M+252,756,91,38)
        p.put("もくじ前半へ" if side else "もくじ後半へ",R,781,10.3,'J',GOLD,114,1)
        p.go('toc1' if side else 'toc2',R-110,756,110,38)
        p.footer("cover","表紙")
    for k in range(2):
        label="時間と長さ" if k==0 else "速さと道のり"
        p.page('valley' if not k else 'speed','風の谷　'+label)
        p.put("序章　／　風の谷",M,48,11,'J',COLORS[0])
        p.put(label,M,84,24,'S')
        p.image('Owl' if k==0 else 'Carp',R-74,21,72,69)
        for i,q in enumerate(valley[6*k:6*k+6]):
            y=108+112.5*i
            p.line(y)
            p.put(q[0],M,y+23,11.4,'J',GOLD)
            p.put(q[3],M+41,y+23,13.45,'S',TEXT,B-41)
            p.put('　　 '.join(str(j+1)+'   '+s for j,s in enumerate(q[5:])),M+41,y+48,11.5,'J',TEXT,B-44)
            p.put("手掛かり",M,y+72,9.25,'J',SUB)
            p.put(q[4],M+47,y+72,10.7,'J',SUB,B-47)
            choice,exp=keys[q[0]]
            p.put('答 '+str(q[5:].index(choice)+1),M,y+93,10.1,'S',COLORS[0])
            p.put(exp,M+47,y+93,10.65,'J',COLORS[0],B-47)
        p.footer('toc1','分野もくじ')


def guide(p,i):
    f=fields[i];g=f['group'];ink=COLORS[g];r=f['reading']
    p.page(field(i),f['code']+'　'+f['name'])
    assert p.i==field_page(i)
    p.image('Realm'+str(g//3),0,0,W,125,(g%3,1,3))
    p.put(f['code']+'　／　'+JP_NAMES[g],M,155,11.45,'J',ink)
    p.put(f['name'],M,195,25.2,'S',TEXT,390)
    p.put(f['place'],R,194,13.2,'S',ink,142,1)
    p.body(f['mystery'],M,224,B,12.45,18)
    p.line(261,M,R,ink,1.2)
    for j,l in enumerate(f['lessons']):
        y=261+j*29
        p.put(str(j+1),M+3,y+19,11.1,'J',ink)
        p.put(heights[j],M+24,y+19,10.55,'J',SUB,86)
        p.put(l['title'],M+121,y+19,11.95,'S',TEXT,305)
        p.put(str(p.i+1+j),R-4,y+19,11,'J',ink,46,1)
        p.go(unit(i,j),M,y,B,28.4)
        p.line(y+29)
    e=workshops[i]
    p.fill(M,511,B,139,TINTS[g])
    p.put('体験工房　／　'+e[0],M+13,536,12.7,'S',ink,B-26)
    end=p.body(e[1],M+13,562,B-26,10.8,14.8)
    end=p.body(e[2],M+13,end+5,B-26,10.7,14.8,'J',ink)
    if end>658:raise ValueError(('workshop',i,end))
    p.put('研究の窓　／　関連する読み物',M,683,12.6,'S',ink)
    y=p.body(r['credit'],M,706,B,10.1,12.3,'J',TEXT)
    y=p.body(r['why'],M,y+4,B,10.1,12.5,'J',SUB)
    if y>789:raise ValueError(('reading',i,y))
    p.put('外部資料を開く　　'+urlparse(r['url']).netloc,M,788,9.3,'J',GOLD,B-140)
    p.c.linkURL(r['url'],(M,H-796,R-140,H-775),relative=0,thickness=0)
    p.put('章の一覧へ',R,788,9.55,'J',ink,100,1)
    toc='toc1' if i<21 else 'toc2'
    p.go(toc,R-118,769,118,27);p.footer(toc,'分野もくじ')

def lesson(p,i,h):
    f=fields[i];g=f['group'];ink=COLORS[g]
    l=f['lessons'][h];d=l['destination'];qs=l['quiz']
    name=unit(i,h)
    p.page(name,str(h+1)+'　'+l['title'],1)
    assert p.i==field_page(i)+1+h
    p.put(f['code']+'　'+f['name'],M,41,10.95,'J',ink,B-204)
    p.put(f"{h+1}  /  8      "+heights[h],R,41,11.1,'J',ink,192,1)
    p.go(field(i),M,23,300,25)
    p.put(l['title'],M,80,23.6,'S',TEXT,B)
    p.line(96,M,R,ink,1)
    width=(B-24)/2
    below=[]
    for a,(head,k) in enumerate([("考え方","idea"),("例をたどる","example")]):
        x=M+a*(width+24)
        p.put(head,x,118,11.4,'S',ink)
        below.append(p.body(l[k],x,139,width,10.7,14.7))
    start=max(below)+7
    # Measure every alternative pair in display order and keep all options with the question.
    width2=(B-30)/2
    def size_for(u):
        prompt=11.8*u;choice=10.65*u;note=10.23*u
        boxes=[];clues=[]
        for q in qs:
            a=len(rows(q['prompt'],'J',prompt,B-37))*15.6*u
            bs=[max(len(rows(s,'J',choice,width2-24)) for s in q['choices'][2*k:2*k+2]) for k in range(2)]
            boxes.append(a+sum(bs)*14.1*u+18)
            clue=q['hint']+'　'+q['answer']
            hints=max(1,len(rows(clue,'J',note,B-55)))
            clues.append(hints*13.2*u+7.6)
        return boxes,clues
    for u in (1,.98,.96,.94,.92,.9,.88,.86):
        boxes,clues=size_for(u)
        if start+sum(boxes)+sum(clues)+38<=714:break
    else:raise ValueError(('length',i,h,start,boxes,clues))
    y=start
    for a,q in enumerate(qs):
        p.line(y)
        p.put('問'+str(a+1),M,y+18,11.4,'S',ink)
        y1=p.body(q['prompt'],M+37,y+18,B-37,11.8*u,15.6*u)+.75
        for k in (0,1):
            high=y1
            for j in (0,1):
                c=k*2+j;x=M+15+j*(width2+10)
                p.put(str(c+1),x,y1,10.3*u,'S',ink)
                high=max(high,p.body(q['choices'][c],x+19,y1,width2-24,10.65*u,14.1*u,'J',SUB))
            y1=high+2
        y+=boxes[a]
        if y < y1-7:raise ValueError(('crowd',i,h,a))
    y0=max(y+3,709-sum(clues)-31)
    p.fill(M,y0,B,sum(clues)+31,TINTS[g])
    p.put('手掛かりと解説',M+10,y0+18,11.3,'S',ink)
    p.put('右の数字は正しい選択肢の位置',R-10,y0+18,8.75,'J',SUB,204,1)
    yy=y0+37
    for j,q in enumerate(qs):
        p.put(str(j+1)+'  /  '+str(q['key']+1),M+10,yy,10.15,'S',ink,37)
        p.body(q['hint']+'　'+q['answer'],M+47,yy,B-55,10.23*u,13.2*u)
        yy+=clues[j]
    if yy-6>724:raise ValueError(('bottom',p.i,yy))
    p.line(731,M,R,ink,.89)
    p.put('つながる枝　　'+fields[d]['name'],M,752,11.4,'S',ink,B-90)
    p.put(str(field_page(d)+1+h)+' 頁へ',R,752,10.6,'J',GOLD,80,1)
    end=p.body(l['link'],M,771,B,10.47,13.95)
    if end>801:raise ValueError(('bridge',i,h))
    p.go(unit(d,h),M,734,B,62)
    p.footer(field(i),'この分野の案内')


def story(p,k):
    t,ids=tales[k]
    p.page(play(k),'物語 '+str(k+1)+'　'+t[0])
    assert p.i==384+k
    p.image("Tales",0,0,W,215,(k,2,4))
    p.put('七つの物語　／　'+str(k+1),M,242,11.3,'J',GOLD)
    p.put(t[0],M,278,23,'S')
    p.body(t[1],M,306,B,11.7,17)
    p.line(360)
    p.put('六つの分野',M,384,12.5,'S',COLORS[0])
    p.put('分野の名前から案内のページへ',R,384,9.6,'J',SUB,234,1)
    for a,i in enumerate(ids):
        f=fields[i];g=f['group'];x=M+271*(a//3);y=413+(a%3)*26
        p.put(f['code'],x,y,11,'J',COLORS[g])
        p.put(f['name'],x+33,y,11.1,'J',TEXT,167)
        p.put(field_page(i),x+239,y,10.4,'J',SUB,36,1)
        p.go(field(i),x,y-18,243,25)
    p.line(485)
    p.body(t[2],M,511,B,11.7,16.4)
    p.put("二つの結末",M,584,14.3,'S')
    p.put("どちらを選んでも、学びの点は変わりません。",R,583,10.1,'J',SUB,282,1)
    for a in range(2):
        x=M+a*270;ink=COLORS[a+4]
        p.fill(x,607,B-270,133,TINTS[a+4])
        p.put(t[3+a*2],x+12,633,12.2,'S',ink,B-294)
        stop=p.body(t[4+a*2],x+12,658,B-294,10.95,15.2)
        if stop>750:raise ValueError(('ending',k,a))
    for a in range(7):
        x=M+25+a*76.7
        p.put("物語 "+str(a+1),x,779,10.85,'J',GOLD if a==k else SUB,65,.5)
        p.go(play(a),x-24,751,55,43)
    p.footer("last","星祭りへ")

def full(p):
    front(p)
    for i in range(42):
        guide(p,i)
        for h in range(8):lesson(p,i,h)
        if i%7==6:print('checked chapters',8*(i+1),flush=True)
    for k in range(7):story(p,k)
    p.page("last","星祭りの夜")
    p.image("Tales",0,0,W,305,(7,2,4))
    p.put("星祭りの夜",M,360,26,'S')
    p.body("七通の手紙に返事を書いたら、別の立場からもう一度読んでみましょう。結末を変えたくなったのは、どの問いを読んだときですか。",M,395,B,12.6,20)
    p.line(459)
    p.put("この本について",M,493,14,'S',COLORS[0])
    y=522
    for para in [
        "八つの高さは、問いの深さを表す目安です。研究の最前線では現代の論点に触れ、条件を絞った例から検討します。四択の結果だけで研究課題の解決や資格を認定することはできません。",
        "架空の村、制度や観測値は考え方を試すための例です。実在する人の判断や医療・法的な助言には使えません。「研究の窓」は関連する読み物の案内です。各設問の個別の根拠を示すものではありません。",
        "ゲームから問題、選択肢、手掛かりと解説を収録しました。試験で再び使う問いは一度だけ数えています。手帳の内容と、プレイ中に端末のモデルが作る問いは区別しています。",
        "必要な本文はすべてこのファイルに入っています。ウェブの読み物を別途開く場合だけ通信が必要です。"
    ]:y=p.body(para,M,y,B,11.25,16.6)+12
    assert y<759,y
    p.put("収録版 "+RELEASE+"     /     "+digest,M,779,9.4,'J',SUB,B-170)
    p.put("表紙へ",R,779,10.5,'J',GOLD,99,1)
    p.go("cover",R-120,750,120,45)
    p.footer('toc1','分野もくじ')
    p.end()

if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('out',type=Path)
    ap.add_argument('--only',choices=['jp','ko'])
    a=ap.parse_args()
    a.out.mkdir(parents=True,exist_ok=True)
    if a.only!='jp':
        p=Publisher(a.out/SHORT,'한 장 목록',1)
        overview(p,False);p.end()
        catalog(Publisher(a.out/CATALOG,'한일 학습 목록',12))
    if a.only!='ko':
        full(Publisher(a.out/BOOKLET,'手帳',391))
