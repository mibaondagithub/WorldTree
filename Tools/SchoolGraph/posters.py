"""A3 landscape maps, projections, relationship matrix, paths and complete course directory."""
from __future__ import annotations
import argparse, hashlib, json, math, pathlib, re, subprocess
from collections import defaultdict
from pathlib import Path
from fontTools.ttLib import TTFont as RawFont
from fontTools.varLib.instancer import instantiateVariableFont
from reportlab.lib import colors
from reportlab.lib.pagesizes import A3, landscape
from reportlab.pdfgen.canvas import Canvas
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from pypdf import PdfReader

ROOT=Path(__file__).resolve().parents[2]
source='https://raw.githubusercontent.com/google/fonts/main/ofl/notosans'
hashes={'JP':'c2f3b4d463500a2ddcd3849cded1fceeb9fd6d1c32e6cbecd568453ba50fc68f',
        'KR':'194018e6b2b293a7964f037b25c0249ce1418bc9ab3c971060a03aa57861e252'}
W,H=landscape(A3)
x0=36; right=W-36
ink='#122f40'; mid='#425F6E'; rule='#CFDCD9'; soft='#E6EFEC'; bg='#FBFAF5'; accent='#007369'; amber='#A65414'
palette=['#096B9D','#AE5817','#287746','#B92F53','#7046A2','#007E73','#526A7B']
schools=['#0B7C73','#245F9E','#825296']
mext='https://www.mext.go.jp/a_menu/other/data_00001.htm'; lod='https://jp-cos.github.io/'
linkCC='https://creativecommons.org/licenses/by/4.0/'
css=colors.HexColor
def blend(a,b,k):
    a,b=css(a).rgb(),css(b).rgb()
    return '#'+''.join(f'{round((x*(1-k)+y*k)*255):02x}' for x,y in zip(a,b))
def install_fonts(folder,download):
    for lang in ['JP','KR']:
        family='NotoSans'+lang
        f=folder/(family+'.ttf')
        if not f.exists() and download:
            url=source+lang.lower()+'/'+family+'%5Bwght%5D.ttf'
            subprocess.run(['curl','-fsSL','--max-time','120','--retry','2',url,'-o',str(f)],check=True)
        if not f.exists() or hashlib.sha256(f.read_bytes()).hexdigest()!=hashes[lang]:
            raise SystemExit(f'Check {f}. Supply the pinned Noto font or run --download.')
        for weight in [440,700]:
            file=folder/(family+str(weight)+'.ttf')
            if not file.exists():
                face=RawFont(str(f));instantiateVariableFont(face,{'wght':weight},inplace=True);face.save(str(file))
            name=lang+str(weight)
            font=TTFont(name,str(file))
            font.face.name=name.encode('ascii')
            pdfmetrics.registerFont(font)
def face(b=False,lang=None):return ('KR' if (K if lang is None else lang) else 'JP')+('700' if b else '440')
def L(j,k):return k if K else j
def width(t,s=10,b=False,lang=None):return pdfmetrics.stringWidth(str(t),face(b,lang),s)
def rect(x,t,w,h,c):
    pdf.setFillColor(css(c));pdf.rect(x,H-t-h,w,h,stroke=0,fill=1)
def line(x,t,u,v,c=rule,w=.6):
    pdf.setStrokeColor(css(c));pdf.setLineWidth(w);pdf.line(x,H-t,u,H-v)
def dot(x,t,r,c):
    pdf.setFillColor(css(c));pdf.circle(x,H-t,r,stroke=0,fill=1)
def txt(x,y,t,s=10,c=ink,b=False,align='l',box=0,lang=None,link=None):
    global smallest
    t=str(t); f=face(b,lang)
    if box and width(t,s,b,lang)>box:s*=box/width(t,s,b,lang)
    smallest=min(s,smallest)
    if s<6.8:small.append((page,round(s,1),t[:39]))
    fw=width(t,s,b,lang)
    xx=x-({'l':0,'r':fw,'c':fw/2}[align])
    if xx<6 or xx+fw>W-6 or not 6<y<H-4:raise ValueError((t,x,y,fw))
    chars=pdfmetrics.getFont(f).face.charWidths
    missing.update((f,v) for v in t if ord(v) not in chars and not v.isspace())
    pdf.setFont(f,s);pdf.setFillColor(css(c));pdf.drawString(xx,H-y,t)
    if link:pdf.linkURL(link,(xx,H-y-2,xx+fw,H-y+s),relative=0,thickness=0)
    return fw
def wrap(t,w,s,b=False):
    out=[]; buf=''
    for token in (re.findall(r'\S+\s*',t) if K else list(t)):
        if width(buf+token,s,b)>w and buf:out.append(buf.strip());buf=''
        buf+=token
    if buf:out.append(buf.strip())
    return out
def para(x,y,t,w,s=10,c=mid,b=False,h=16):
    for v in wrap(t,w,s,b):txt(x,y,v,s,c,b);y+=h
    return y
def header(num,title,sub):
    global page
    page=num;rect(0,0,W,H,bg);rect(0,0,W,4,accent)
    pdf.bookmarkPage('p'+str(page));pdf.addOutlineEntry(title,'p'+str(page),level=0)
    txt(x0,27,L('日本の学び','일본의 배움')+'    /    '+L('小学校から高校まで','초등학교에서 고등학교까지'),9,accent,True)
    txt(W/2,27,D['title'],9,mid,False,'c',lang=0)
    txt(right,27,'JP    /    '+('KO' if K else 'JA')+'       '+str(num).zfill(2)+'    /    05',9,mid,True,'r')
    txt(x0,65,title,25,ink,True)
    txt(x0,88,sub,11,mid,False,box=right-x0)
    line(x0,102,right,102,ink,.9)
def footer(what):
    line(x0,780,right,780,rule,.85)
    txt(x0,800,what,9,mid,False,box=right-x0)
    txt(x0,820,L('出典・加工','원자료·가공'),8.5,mid,True)
    x=x0+71
    for name,link in [('文部科学省  82V12  /  83V11  /  84V10',mext),
                      ('教育データプラス研究会  学習指導要領LOD 3.0',lod),('CC BY 4.0',linkCC)]:
        x+=txt(x,820,name,8.5,accent,True,lang=0,link=link)+21
    txt(right,820,L('公開データを再構成した独自の地図  ·  2026.12.15','공개 데이터를 재구성한 독자 제작 지도  ·  2026.12.15'),8.5,mid,False,'r')
    pdf.showPage()
def school(i):
    return L(['小学校','中学校','高等学校'][i],['초등학교','중학교','고등학교'][i])
def name(a):return a[4+K][0]
def schoolAbbr(i):
    return L(['小','中','高'][i],['초','중','고'][i])


def map_page():
    header(1,L('学習内容の立体地図','학습 내용의 입체 지도'),
        L('52の教科・活動を3つの高さに配置しました。下から上へ学校段階をたどり、同じ高さでは教科どうしのつながりを読めます。',
          '아래에서 위로 초등학교, 중학교, 고등학교입니다. 같은 높이에서는 교과 사이의 연결을, 층 사이에서는 학교급을 넘는 연결을 볼 수 있습니다.'))
    xsplit=853
    line(xsplit,120,xsplit,757,rule)
    for x,v,label in [(38,'16,887',L('指導要領のコード','지도요령 코드')),(245,'9,336',L('内容の項目','내용 항목')),(448,'18,310',L('基本の辺','기본 연결')),(641,'285',L('高校の科目見出し','고교 과목 표제'))]:
        w=txt(x,138,v,17,ink,True)
        txt(x+w+9,137,label,10,mid)
    sn=math.sin(.435); cs=math.cos(.435)
    def proj(x,y,z):
        depth=z*cs+y*sn; zoom=2400/(2400-depth)
        return 463+x*zoom*.76,427+(z*sn-y*cs)*zoom*.79
    loc=[proj(*n[:3]) for n in D['nodes']]
    for pl in D['planes']:
        s=pl['s']
        for k in [1,.82]:
            path=pdf.beginPath()
            for v in range(145):
                a=math.tau*v/144
                x,y=proj(pl['rx']*k*math.cos(a),pl['y'],pl['extent']*k*math.sin(a))
                (path.moveTo if v==0 else path.lineTo)(x,H-y)
            path.close()
            pdf.setFillColor(css(blend(bg,schools[s],.034)))
            pdf.setStrokeColor(css(blend(bg,schools[s],.3 if k==1 else .19)))
            pdf.setDash([] if k==1 else [1,3]);pdf.setLineWidth(.58);pdf.drawPath(path,stroke=1,fill=int(k==1));pdf.setDash([])
    # Same typed edges as the screen, bundled by unordered pair of subjects.
    for a,b,src,linked in D['bundles']:
        x,y=loc[a];u,v=loc[b]
        col=palette[D['nodes'][b][3]]
        path=pdf.beginPath();path.moveTo(x,H-y)
        alt=D['nodes'][a][4]!=D['nodes'][b][4]
        if alt:
            m=(y+v)*.5;dx=(u-x)*.075
            path.curveTo(x+dx,H-m,u-dx,H-m,u,H-v)
        else:
            bend=min(53,max(abs(u-x)*.073,8))*(1 if (a*5+b)%2 else -1)
            path.curveTo((x*2+u)/3,H-y-bend,(u*2+x)/3,H-v-bend,u,H-v)
        pdf.setStrokeColor(css(blend(bg,col,.37 if alt else .29)))
        pdf.setLineWidth(.36+.18*math.log(1+src+linked));pdf.setDash([3,2] if not src else [])
        pdf.drawPath(path,stroke=1,fill=0)
    pdf.setDash([])
    # Use vector points instead of a raster capture, so the poster stays sharp at any scale.
    thin=pdf.beginPath()
    for i,n in enumerate(D['nodes']):
        if n[7]>=0:
            x,y=loc[i];u,v=loc[n[7]];thin.moveTo(x,H-y);thin.lineTo(u,H-v)
    pdf.setStrokeColor(css('#CFDAD9'));pdf.setLineWidth(.19);pdf.drawPath(thin,stroke=1,fill=0)
    bins=defaultdict(list)
    for i,n in enumerate(D['nodes']):
        if n[6]>=3:continue
        bins[(n[3],n[6],n[5] in [2,3])].append(i)
    for (f,k,full),items in bins.items():
        a=1.9 if k==1 else 3.5 if k==2 else .96
        p=pdf.beginPath()
        for i in items:
            x,y=loc[i];p.rect(x-a/2,H-y-a/2,a,a)
        pdf.setFillColor(css(blend(bg,palette[f],.75 if full or k else .33)))
        pdf.drawPath(p,stroke=0,fill=1)
    for pl in D['planes']:
        s=pl['s'];x,y=proj(0,pl['y'],0)
        rect(35,y-19,70,39,bg);rect(36,y-16,2,30,schools[s])
        txt(44,y-3,school(s),11,ink,True)
        txt(44,y+10,str([14,12,26][s])+L(' 領域','개 영역'),8.6,mid)
    labels=[]
    for a in D['areas']:
        x,y=loc[a[0]];f=a[3];col=palette[f]
        dot(x,y,5.4,bg);dot(x,y,4.25,col);dot(x-1,y-1,1.25,bg)
        t=name(a);w=width(t,9.5,True)+7;ly=y-9.5
        if any(x-w/2<r and x+w/2>l and ly-10<tt and ly+3>top for l,top,r,tt in labels):ly=y+16
        labels.append((x-w/2,ly-10,x+w/2,ly+2.9))
        rect(x-w/2,ly-10,w,13,bg)
        txt(x,ly,t,9.5,ink,True,'c')
    for k,el in enumerate(D['families']):
        x=45+k*113
        dot(x,675,3.45,palette[k])
        txt(x+8,678,el[K],9.6,ink,True)
    line(36,696,832,696)
    txt(37,716,L('図の読み方','지도를 읽는 법'),10.5,accent,True)
    para(37,736,L('大きな点は教科・活動、小さな点は内容、目標、指導上の注意などです。領域間の線は束ねてあります。横の位置や距離は難易度を示しません。','큰 점은 교과·활동, 작은 점은 세부 내용과 목표, 지도 유의점 등입니다. 영역 사이의 선은 묶어서 표시했습니다. 가로 위치와 거리는 난이도를 뜻하지 않습니다.'),785,10,mid,h=15)
    x=875;sw=right-x
    p=D['paths'][0]
    txt(x,137,L('一つの問いを追う','한 질문을 따라가기'),10,accent,True)
    txt(x,166,p[K],18.5,ink,True)
    para(x,191,p[2+K],sw,11.3,mid,h=17)
    for j,(code,s,jp,kr) in enumerate(p[4]):
        y=247+j*70
        if j<5:line(x+10,y,x+10,y+70,blend(bg,schools[s],.6),1)
        dot(x+10,y,11,bg);dot(x+10,y,9,schools[s])
        txt(x+10,y+3,str(j+1),8.6,bg,True,'c')
        vals=kr if K else jp
        txt(x+30,y-1,vals[2],9.2,schools[s],True,box=sw-30)
        txt(x+30,y+17,vals[3],12.5,ink,True,box=sw-30)
        txt(x+30,y+32,code,8.5,mid,False,link='https://w3id.org/jp-cos/'+code)
    rect(x,667,sw,91,blend(bg,accent,.062))
    txt(x+12,688,L('編集した探究例','편집한 탐구 예시'),10,accent,True)
    para(x+12,707,L('番号はこの問いを考えるための順序です。コードから各項目を開けます。学ぶ順番を一律に指定するものではありません。','번호는 이 질문을 살펴보는 순서입니다. 코드를 누르면 해당 항목이 열립니다. 실제 이수 조건은 과목별로 다릅니다.'),sw-24,9.9,mid,h=14.8)
    footer(L('対象は通常の小・中・高。本文コードを見出し単位でも数えています。学校設定科目や各教科書に独自の単元は対象外です。','일반 초·중·고의 국가 교육과정이 대상입니다. 표제도 코드 단위로 세었습니다. 학교 자체 편성 과목과 교과서별 고유 단원은 범위 밖입니다.'))


def matrix_page():
    header(2,L('教科どうしのつながり','교과 사이의 연결'),
      L('教科を行と列の番号で選びます。交点の数字は、目次と共通語の候補を除いた直接の辺の数です。','행과 열에서 교과 번호를 고르세요. 두 번호가 만나는 칸의 숫자는 목차와 공통어 후보를 뺀 직접 연결 수입니다.'))
    a=D['areas']; matrix=D['matrix']
    sz=11.55; xg=182; yg=142
    shades=['#E4F1EC','#BFDFD5','#76B9A9','#307F73','#08544D']
    def rank(n):return 0 if n==1 else 1 if n<=3 else 2 if n<=7 else 3 if n<=15 else 4
    def cell(x,y,n,b=False):
        r=rank(n)
        rect(x+.2,y+.2,sz-.4,sz-.4,shades[r])
        txt(x+sz*.5,y+sz*.745,n,7.4,bg if r>=3 else ink,b,'c',box=sz-.15)
    for i,z in enumerate(a):
        stage=z[2];x=xg+i*sz;y=yg+i*sz
        if i%2==0:rect(x0,y,xg-x0+sz*52,sz,'#F2F4EF')
        rect(36,y,3.4,sz,schools[stage])
        txt(43,y+8.8,str(i+1).zfill(2),8.15,schools[stage],True)
        txt(60,y+8.8,name(z),8.45,ink,True,box=83)
        txt(xg-7,y+8.8,f'{z[7]:,}',8.2,mid,False,'r')
        txt(x+sz*.5,138,str(i+1).zfill(2),7.1,schools[stage],True,'c',box=sz-.55)
        for j,n in enumerate(matrix[i]):
            if n:cell(xg+sz*j,y,n,i==j)
            elif i==j:rect(xg+sz*j+.3,y+.3,sz-.6,sz-.6,'#D9DFDD')
    for grp,l,r in [(0,0,14),(1,14,26),(2,26,52)]:
        c=schools[grp]
        txt(xg+sz*(l+r)/2,122,school(grp),9.5,c,True,'c')
        line(xg+sz*l+.6,126,xg+sz*r-.6,126,c,1.3)
    for i in range(53):
        clr,w=('#8AA29F',.77) if i in (0,14,26,52) else ('#DBE5E0',.20)
        line(xg+sz*i,yg,xg+sz*i,yg+sz*52,clr,w)
        line(xg if i not in (0,14,26,52) else 36,yg+sz*i,xg+sz*52,yg+sz*i,clr,w)
    txt(42,136,L('番号   領域','번호    영역'),8.8,mid,True)
    txt(xg-7,136,L('内容数','내용 수'),8.8,mid,True,'r')
    tot=D['stats']['areaMatrix']
    txt(38,763,L('内容項目の計','내용 항목 합계'),9,mid,True)
    txt(xg-7,763,'9,336',9,ink,True,'r')
    txt(xg+4,763,L('同じ番号の交点は領域内の辺です。空白は収録した直接の辺が0件の組です。','같은 번호가 만나는 대각선은 영역 내부의 연결입니다. 빈칸은 수록한 직접 연결이 0개인 조합입니다.'),9,mid,box=588)
    x=810;w=right-x;line(792,120,792,759)
    txt(x,139,L('52領域の隣接行列','52개 영역의 인접 행렬'),15,ink,True)
    txt(x,171,f"{tot['edges']:,}",22,accent,True)
    txt(x+79,169,L('直接の辺','직접 연결'),10,mid,True)
    for j,(label,n) in enumerate([(L('同じ領域の中','같은 영역 안'),tot['within']),(L('異なる領域の間','서로 다른 영역 사이'),tot['between']),(L('辺のある異なる領域の組','직접 연결이 있는 영역 쌍'),tot['pairs'])]):
        y=199+22*j
        txt(x,y,label,10,mid);txt(right,y,f'{n:,}',10,ink,True,'r');line(x,y+6,right,y+6,rule,.45)
    for j,label in enumerate(['1','2–3','4–7','8–15','16+']):
        v=x+69*j;rect(v,268,12,12,shades[j]);txt(v+17,278,label,9,mid,True)
    para(x,305,L('方向をいったん外し、同じ組でも関係の種類が異なれば別々に数えました。表は対称です。対角線上とその片側の合計が1,439になります。','방향을 구분하지 않고, 같은 두 항목도 관계 유형이 다르면 따로 세었습니다. 표가 대칭이므로 대각선과 위쪽 절반만 더하면 1,439개가 됩니다.'),w,10,mid,h=15.5)
    line(x,362,right,362)
    txt(x,387,L('例  ·  つながりをたどる','예시  ·  연결 따라가기'),13,ink,True)
    pairs=[('825','836'),('826','836'),('846','84Q'),('84W','84Y')]
    lookup={row[1][:3]:i for i,row in enumerate(a)}
    for k,(u,v) in enumerate(pairs):
        i=lookup[u];j=lookup[v];n=matrix[i][j];assert n
        y=415+k*24
        txt(x,y,f'{i+1:02}    {schoolAbbr(a[i][2])} · '+name(a[i]),10,schools[a[i][2]],True,box=121)
        txt(x+129,y,'×',10,mid)
        txt(x+149,y,f'{j+1:02}    {schoolAbbr(a[j][2])} · '+name(a[j]),10,schools[a[j][2]],True,box=130)
        txt(right,y,n,11,accent,True,'r')
    para(x,518,L('地図の「接続」で領域を2つ選ぶと、交点の辺を両端の本文とともに確認できます。同じ教科を2回選ぶとその内部だけを表示します。','지도에서 ‘연결’을 열고 영역 두 개를 선택하면 교차 칸의 항목을 하나씩 대조할 수 있습니다. 같은 영역을 두 번 고르면 내부 연결만 표시합니다.'),w,10,mid,h=15.4)
    rect(x,586,w,164,blend(bg,accent,.05))
    txt(x+13,610,L('線の根拠','연결의 근거'),12,ink,True)
    txt(x+13,634,L('指導要領・LODで確認できる関係','지도요령·LOD로 확인한 관계'),10,mid,True)
    txt(right-13,634,'733',10,ink,True,'r')
    txt(x+13,655,L('テーマや問いから編集した関係','주제와 질문에 따라 편집한 관계'),10,mid,True)
    txt(right-13,655,'706',10,ink,True,'r')
    para(x+13,682,L('小学校社会の499辺のうち497辺は、指導上の注意から内容への参照です。資料の詳しさは教科ごとに異なり、数の多さは重要度を示しません。','초등 사회 499개 중 497개는 지도 유의점에서 내용 항목을 참조한 선입니다. 교과별로 참조 자료의 상세도가 달라 숫자만으로 중요도를 판단하기 어렵습니다.'),w-26,10,mid,h=15.3)
    footer(L('領域は校種別に数えています。内容数は見出しを含みます。空白の組にも、この資料で確認できない関係がある可能性があります。','영역을 학교급별로 구분했고 내용 수에는 표제를 포함했습니다. 빈칸에도 이 자료에서 확인하지 못한 연관성이 있을 수 있습니다.'))


def trail_page():
    header(3,L('教科を横断する25の問い','교과를 가로지르는 질문 25개'),
        L('各行は一つの探究例です。小・中・高の教材を学校段階ごとに並べました。地図の「探究ルート」では、項目ごとの本文も確認できます。',
          '각 행은 하나의 탐구 예시입니다. 관련 항목을 학교급별로 나눴습니다. 지도에서 같은 번호의 ‘탐구 경로’를 열면 항목별 원문을 읽을 수 있습니다.'))
    points=[36,357,613,871,right]
    txt(40,125,L('問いとテーマ','질문과 주제'),10.5,ink,True)
    for i in range(3):
        txt(points[i+1]+9,125,school(i),10.7,schools[i],True)
        line(points[i+1]+.6,133,points[i+2]-.6,133,schools[i],1.3)
    line(x0,133,points[1],133,ink,1.3)
    for j,p in enumerate(D['paths']):
        y=135+j*25.05
        if not j%2:rect(x0,y,right-x0,25.05,'#EDF2EF')
        txt(41,y+15.3,str(j+1).zfill(2),9,accent,True)
        txt(61,y+10.2,p[K],9.5,ink,True,box=281)
        txt(61,y+20.4,p[2+K],8.6,mid,box=287)
        for i in range(3):
            group=[t[2+K] for t in p[4] if t[1]==i]
            x=points[i+1]+9;w=points[i+2]-x-9
            def label(t):
                v=t[4]
                return (v+'  ' if len(v)>1 else '')+t[3]
            names=list(map(label,group))
            def merge(parts):return '  →  '.join(parts)
            v=merge(names)
            if width(v,9.3)<=w or len(names)==1:
                txt(x,y+15.8,v,9.3,ink,False,box=w)
            else:
                which=min(range(1,len(names)),key=lambda h:max(width(merge(names[:h])),width(merge(names[h:]))))
                txt(x,y+10.1,merge(names[:which]),9.0,ink,False,box=w)
                txt(x,y+20.6,'→  '+merge(names[which:]),9.0,ink,False,box=w)
    for xx in points[1:-1]:line(xx,139,xx,760,rule)
    footer(L('学年指定がある項目だけに数字を添えました。矢印は問いを考えるために設定した順序です。分野別のイメージをつかむ例として使えます。','학년이 명시된 항목에만 숫자를 붙였습니다. 화살표는 질문을 탐구하기 위해 구성한 예시 순서입니다. 실제 수업 편성과 이수 순서는 학교별로 다릅니다.'))


def directory_page(pg):
    high=defaultdict(list)
    for c in D['courses']:high[c[0][2]].append(c)
    meta={a[1][2]:a for a in D['areas'] if a[2]==2}
    which=([list('13456G'),list('BHFIJ'),['P'],['Q']] if pg==4 else [list('QR'),list('TU'),list('WXYZ'),list('abcd')])
    def names(k):
        return high[k] if k!='Q' else high[k][:40] if pg==4 else high[k][40:]
    header(pg,L('高校の科目索引','고등학교 과목 색인')+'    '+('1 / 2' if pg==4 else '2 / 2'),
        L('共通教科56・専門教科229の見出しを収録。左の短い番号は文科省コードの先頭5桁です。科目名を押すと参照先が開きます。',
          '공통 교과 56개와 전문 교과 229개 과목 표제를 담았습니다. 왼쪽은 문부과학성 코드의 첫 5자리입니다. 과목명을 누르면 원문 페이지가 열립니다.'))
    for k,col in enumerate(which):
        step=(right-x0+16)/4;w=step-16;x=x0+step*k
        yy=120
        rows=sum(len(names(f)) for f in col)
        heads=len(col)
        lh=min(18.7,(638-heads*25)/rows)
        ss=min(lh*.7,10)
        if k:line(x-8,120,x-8,760,rule,.5)
        for group in col:
            part=names(group);p=meta[group]
            j=p[4][1];t=p[5][1];color=palette[p[3]]
            rect(x,yy,w,18.3,blend(bg,color,.096))
            rect(x,yy,2.5,18.3,color)
            first,second=(t,j) if K else (j,t)
            length=txt(x+8,yy+13,first,10,color,True,box=109,lang=K)
            txt(x+length+14,yy+13,'/   '+second,9.6,color,True,box=w-56-length,lang=1-K)
            count=str(len(part)) if group!='Q' else ('1–40' if pg==4 else '41–59')
            txt(x+w-6,yy+13,count,9.5,color,True,'r')
            yy+=20.5
            for num,(code,ja,ko) in enumerate(part):
                anchor=yy+lh*.75
                link='https://w3id.org/jp-cos/'+code
                if num%2:rect(x,yy,w,lh,'#EFF3F1')
                txt(x+3,anchor,code[:5],min(8.3,ss),mid,False,box=31,link=link)
                lang=1 if K else 0
                txt(x+37,anchor,[ja,ko][lang],ss,ink,False,box=109,lang=lang,link=link)
                txt(x+150,anchor,[ja,ko][1-lang],ss-.3,mid,False,box=w-153,lang=1-lang,link=link)
                yy+=lh
            yy+=4.5
        assert yy<769,yy
    footer(L('見出しに「その他の外国語に関する科目」を含みます。設置や開講は学校ごとに異なります。工業59科目は2ページに分けています。',
             '기타 외국어 관련 과목 표제를 포함합니다. 실제 개설 과목은 학교마다 다릅니다. 공업 59개 과목은 두 쪽에 나누어 실었습니다.'))


def make(d,folder):
    global pdf,K,small,smallest,missing,page
    folder.mkdir(parents=True,exist_ok=True)
    for K in [1,0]:
        tag='ko' if K else 'ja'
        file=folder/('japan-3d-curriculum-'+tag+'.pdf')
        pdf=Canvas(str(file),pagesize=(W,H),pageCompression=1,invariant=1,lang=tag)
        pdf.setTitle(L('学問地図 · 小学校から高校まで','일본 학문 지도 · 초등학교에서 고등학교까지'))
        pdf.setAuthor(d['title'])
        pdf.setSubject(L('学習指導要領を再構成した立体地図と索引','일본 학습지도요령 기반 입체 지도와 색인'))
        small=[];missing=set();smallest=1e5;page=0
        map_page()
        matrix_page()
        trail_page()
        directory_page(4)
        directory_page(5)
        pdf.save()
        read=PdfReader(str(file))
        assert len(read.pages)==page
        for n,p in enumerate(read.pages):
            text=p.extract_text()
            assert '82V12' in text and '84V10' in text, (n,text[-260:])
        print(tag,'glyphs missing',missing,'min pt',round(smallest,2),'small',small[:6],file.stat().st_size)
        assert not missing
if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--folder',type=Path,required=True)
    ap.add_argument('--out',type=Path,default=ROOT/'output'/'pdf')
    ap.add_argument('--download',action='store_true')
    opts=ap.parse_args()
    install_fonts(opts.folder,opts.download)
    D=json.loads((opts.folder/'plate.json').read_text('utf8'))
    make(D,opts.out)

