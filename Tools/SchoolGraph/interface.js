const $=id=>document.getElementById(id),root=$('school-app');
const data=await readPack(root),G=network(data),{ids,C,D,N,groups,rt,areas,st,abbr,stage,title,short,area,P,U,typ,kind,L,subs,parents,children,descendants,place,grade,gradeLong,cat}=G;
const isKo=location.hash==='#ko'||location.hash.startsWith('#ko/')||(!location.hash.startsWith('#ja')&&location.pathname.endsWith('/index.ko.html'));
G.lang=+isKo;
const strings={
  title:['学問地図','일본 학문 지도'],source:['凡例と出典','범례와 출처'],
  relations:['接続','연결'],area:['教科・科目','교과·과목'],routes:['探究ルート','탐구 경로'],explore:['索引','색인'],read:['項目','항목'],all:['全体','전체'],
  sourceSmall:['資料と収録範囲','자료와 수록 범위'],back:['戻る','뒤로'],home:['全景','전경'],up:['一つ上へ','상위 항목'],
  check:['この項目を開く','이 항목 열기'],join:['最短経路','최단 경로'],word:['共通語','공통어'],
  left:['左に回転','왼쪽 회전'],right:['右に回転','오른쪽 회전'],reset:['視点を戻す','시점 초기화'],zoomIn:['拡大','확대'],zoomOut:['縮小','축소'],
  theme:['配色を切り替える','색상 변경'],dark:['夜の配色','어두운 테마'],day:['昼の配色','밝은 테마'],clear:['検索語を消す','검색어 지우기'],
  allWalk:['全ルート','모든 경로'],start:['ここを始点にする','출발점 지정'],end:['ここまでの最短経路','여기까지 최단 경로'],stop:['始点を解除','출발점 해제'],
  stopPath:['選択を解除','선택 해제'],pan:['移動モード','이동 모드'],close:['閉じる','닫기'],canvas:['学習指導要領の三次元グラフ','학습지도요령 3차원 그래프'],
  print:['表示を画像で保存','현재 그래프 PNG 저장'],child:['下位の項目','하위 항목'],openArea:['範囲を開く','범위 열기']
};
const T=k=>G.choose(strings[k]);
const svg=(path)=>'<svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round">'+path+'</svg>';
const icons={
 left:'<path d="M6 5 2 9l4 4M3 9h12a6 6 0 0 1 0 12h-4"/>',
 right:'<path d="m18 5 4 4-4 4M21 9H9a6 6 0 0 0 0 12h4"/>',
 reset:'<path d="M8 3H3v5m13-5h5v5M8 21H3v-5m13 5h5v-5"/><circle cx="12" cy="12" r="4"/>',
 zoomIn:'<path d="M5 12h14M12 5v14"/>',zoomOut:'<path d="M5 12h14"/>',
 pan:'<path d="M12 2v20M2 12h20M9 5l3-3 3 3M5 9l-3 3 3 3m14-6 3 3-3 3M9 19l3 3 3-3"/>',
 day:'<circle cx="12" cy="12" r="4"/><path d="M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1.5 1.5M17.5 17.5 19 19M5 19l1.5-1.5M17.5 6.5 19 5"/>',
 dark:'<path d="M20.5 14.8A9 9 0 0 1 9.2 3.5a8.5 8.5 0 0 0 11.3 11.3Z"/>',
 print:'<path d="M4 14v6h16v-6M12 3v12M7 10l5 5 5-5"/>'
};
const safe=text=>String(text??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const nb=n=>Number(n).toLocaleString('ja-JP'),sTag=(t,lang='ja')=>'<span lang="'+lang+'">'+safe(t)+'</span>';
const paint=f=>f===6?'var(--muted-foreground)':'var(--viz-series-'+(f+1)+')';
const dot=f=>'<i class="dot" aria-hidden="true" style="--d:'+paint(f)+'"></i>';
function btn(action,text,id='',cl='',pressed=null,attr=''){
  return '<button type="button" data-do="'+action+'" data-id="'+id+'" class="'+cl+'"'+(pressed===null?'':' aria-pressed="'+pressed+'"')+' '+attr+'>'+safe(text)+'</button>'
}
const ico=k=>'<button type="button" data-do="'+k+'" aria-label="'+T(k)+'" title="'+T(k)+'"'+(k==='pan'?' aria-pressed="'+pan+'"':'')+'>'+svg(icons[k])+'</button>';
const detail=$('sidebar'), search=$('search'), chart=$('sky');
const cfg={full:true,scope:0,sets:[true,true,true,false]};
const blankFilter=()=>({stage:-1,type:-1,area:'',unit:-1,grade:''});
let filters=blankFilter(),mode={type:'map',level:-1},tab='area',walkStep=0,historyStack=[],starting=-1,pan=false,page=0,delay,statusTimer,stats,searchBefore='area';
const blankJoin=()=>({first:-1,second:-1,kind:'exceptTree'});
let pair=blankJoin();
const store=(t)=>{const b=$('fluct');b.textContent=t;b.hidden=!t;clearTimeout(statusTimer);if(t)statusTimer=setTimeout(()=>b.hidden=true,4500)};
const lookupNames=['tree','cite','order','parallel','develop','developText','mention','analogy','trail','topic','word'];
function hover(i,pos){
  const box=$('tooltip');
  chart.classList.toggle('hot',i>=0);
  if(i<0){box.hidden=true;return}
  box.hidden=false;
  box.innerHTML='<small>'+safe(gradeLong(i)+' · '+area(i,true))+'</small>'+safe(i===rt[i]?nb(groups[areas[i]].length)+L(' 行','행'):short(title(i),62));
  const w=box.offsetWidth,h=box.offsetHeight,r=chart.getBoundingClientRect();
  box.style.left=Math.max(2,Math.min(pos[0]+13,r.width-w-5))+'px';
  box.style.top=Math.max(3,pos[1]>h+22?pos[1]-h-14:Math.min(r.height-h-4,pos[1]+16))+'px';
}
function onDraw(s){
  const n=$('zoom');
  if(n)n.textContent=Math.round(100*s.zoom)+'%';
  const board=$('compass');
  const {yaw:a,pitch:b}=atlas.view;
  let k='';
  for(const [i,label,x,y,z] of [[0,'x',1,0,0],[1,'y',0,1,0],[5,'z',0,0,1]]){
    const xx=x*Math.cos(a)+z*Math.sin(a),yy=(z*Math.cos(a)-x*Math.sin(a))*Math.sin(b)-y*Math.cos(b);
    k+='<line x1="36" y1="36" x2="'+(36+xx*22)+'" y2="'+(36+yy*22)+'" stroke="'+paint(i)+'" stroke-width="1.35"/><text x="'+(36+xx*30)+'" y="'+(40+yy*30)+'" fill="'+paint(i)+'" font-size="11" text-anchor="middle">'+label+'</text>';
  }
  board.innerHTML='<svg viewBox="0 0 74 77" aria-hidden="true">'+k+'<circle cx="36" cy="36" r="2.4" fill="var(--foreground)"/></svg>';
}
const atlas=graphSpace(chart,G,{pick:i=>{
  if(mode.type==='walk'&&mode.walk.list.includes(i)){setStep(mode.walk.list.indexOf(i));return}
  visit(i,true)
},hover,onDraw,pan:()=>pan});
function snapshot(){
  historyStack.push({mode,tab,walkStep,cam:atlas.view,scroll:detail.scrollTop,filters:{...filters},query:search.value,page,scope:cfg.scope,full:cfg.full,pair:{...pair},sets:cfg.sets.slice()});
  if(historyStack.length>60)historyStack.shift()
}
function rerender(reset=false,anchor=null){
  hover(-1);$('fluct').hidden=true;clearTimeout(statusTimer);
  atlas.mark(mode.type==='walk'?mode.walk.list[walkStep]:-1);
  stats=atlas.setup(mode,cfg,reset);
  renderHead();panel();
  if(anchor!==null)detail.scrollTop=anchor;
}
function back(){
  if(!historyStack.length)return;
  const old=historyStack.pop();
  mode=old.mode;tab=old.tab;walkStep=old.walkStep;filters=old.filters;page=old.page;search.value=old.query;
  cfg.scope=old.scope;cfg.sets=old.sets;cfg.full=old.full;pair=old.pair;
  rerender(true,old.scroll);atlas.restore(old.cam);
}
function visit(i,save=true,scroll=false) {
  if(!Number.isInteger(i)||i<0||i>=N)return;
  if(save)snapshot();
  if(!G.academic[i])cfg.full=true;
  mode={type:'focus',id:i};tab='read';search.value='';walkStep=0;page=0;
  rerender(true,0);
  if(scroll)seeMap();
}
function goMap(level=-1,save=true,restore=false){
  if(save)snapshot();
  if(restore){cfg.scope=0;cfg.sets=[true,true,true,false];cfg.full=true;pan=false}
  if(level>=0&&cfg.scope===4)cfg.scope=0;
  mode={type:'map',level};tab='area';search.value='';filters=blankFilter();page=0;
  rerender(true,0)
}
function seeMap(){if(window.innerWidth<=880)document.querySelector('.world').scrollIntoView({block:'start'})}
function setStep(i){
  if(mode.type!=='walk')return;
  walkStep=i;
  atlas.mark(mode.walk.list[i]);const a=detail.scrollTop;panel();
  if(window.innerWidth>880){detail.scrollTop=a;detail.querySelector('.walk .active')?.scrollIntoView({block:'nearest'})}
}
function showPath(w,showcase=false){
  snapshot();
  if(showcase){cfg.scope=0;cfg.sets[2]=true;cfg.full=true}
  walkStep=0;mode={type:'walk',walk:w};tab='read';search.value='';page=0;
  rerender(true,0);seeMap();
}
function directPath(b){
  if(starting<0)return;
  const r=G.path(starting,b,cfg);
  if(!r){store(L('この条件ではつながりません。表示する関係の種類を増やしてください。','현재 조건으로는 이어지지 않습니다. 연결 범위를 넓혀 보세요.'));return}
  showPath(r);starting=-1;panel()
}
function labelScope(i){return G.choose(G.scopeNames[i])}
function navigatorTabs(){
  const a=(mode.type==='map'||mode.type==='selection'?[]:['read']).concat(['area','routes','relations','explore']);
  $('tabs').classList.toggle('tight',a.length===5);
  $('tabs').innerHTML=a.map(x=>btn('tab',x==='read'&&mode.type==='walk'?(mode.walk.edgeOnly?L('比較','비교'):L('経路','경로')):x==='area'&&a.length===5?L('教科','교과'):x==='routes'&&a.length===5?L('探究','탐구'):T(x),x,'',tab===x)).join('');
}
function renderHead(){
  document.documentElement.lang=G.lang?'ko':'ja';
  document.title=T('title')+' · 3D | '+D.title;
  root.querySelectorAll('[data-msg]').forEach(node=>node.textContent=T(node.dataset.msg));
  $('lang').textContent=L('한국어','日本語');
  $('theme').innerHTML=svg(icons[document.documentElement.dataset.theme==='night'?'day':'dark']);
  $('theme').setAttribute('aria-label',T('theme'));$('theme').title=T('theme');
  $('clear').setAttribute('aria-label',T('clear'));
  chart.setAttribute('aria-label',T('canvas')+' · '+nb(stats.nodes));
  search.placeholder=L('教科・キーワード・16桁コード','교과·핵심어·16자리 코드');
  search.setAttribute('aria-label',search.placeholder);
  $('save').title=T('print');$('save').setAttribute('aria-label',T('print'));$('save').innerHTML=svg(icons.print);
  const ct=(v,t)=>'<span><b>'+nb(v)+'</b> '+t+'</span>';
  $('banner').innerHTML=ct(52,L('教科・領域','교과·영역'))+ct(285,L('高校科目の見出し','고교 과목 표제'))+ct(9336,L('内容項目','내용 항목'));
  const label=mode.type==='selection'?mode.caption:mode.type==='map'?L('三次元の全体図','전체 3D 지도'):mode.type==='focus'?short(title(mode.id),17):mode.walk.index!==undefined?G.choose(D.paths[mode.walk.index]):mode.walk.edgeOnly?T('relations'):T('join');
  $('stages').innerHTML='<div>'+[-1,0,1,2].map(s=>btn('map',s===-1?T('all'):st(s),s,'',mode.type==='map'&&mode.level===s)).join('')+'</div><div class="crumbs">'+
    btn('back','← '+T('back'),'','',null,historyStack.length?'':'disabled')+'<span>'+safe(label)+'</span>'+
    (mode.type==='map'?'':btn('home',T('home')) )+'</div>';
  $('camera').innerHTML=ico('left')+ico('right')+ico('pan')+ico('zoomOut')+'<span id="zoom">100%</span>'+ico('zoomIn')+ico('reset');
  const map=mode.type==='map',walk=mode.type==='walk';
  $('status').innerHTML=ct(stats.nodes,L('頂点','노드'))+' &nbsp;·&nbsp; '+ct(stats.edges,L('辺','연결'))+
    (map?' &nbsp;·&nbsp; '+L('領域間は束ねて表示','영역 간 연결은 묶어서 표시'):walk?' &nbsp;·&nbsp; '+L('経路と周辺','경로와 주변'):'');
  $('guide').textContent=stats.edges===0?L('この条件に該当する辺はありません','현재 조건에 해당하는 연결이 없습니다'):L('ドラッグで回転 · ホイール／ピンチで拡大','드래그로 회전 · 휠 또는 두 손가락으로 확대');
  $('legend').innerHTML=G.families.map((x,k)=>'<span>'+dot(k)+G.choose(x)+'</span>').join('');
  if(!walk&&mode.type!=='selection')$('legend').innerHTML+='<label class="focusMode"><input type="checkbox" id="academic" '+(!cfg.full?'checked':'')+'>'+L('内容・科目と上位項目','내용·과목과 상위 항목')+'</label>';
  if(walk){
    $('scopes').innerHTML='<span class="small">'+mode.walk.edgeOnly?G.kind(mode.walk.edges[0].k):L('金色の線はたどる順番','금색 선은 탐색 순서')+'</span>';
    $('edgeOpts').innerHTML=(mode.walk.edgeOnly?'':btn('listWalks',T('allWalk')))+btn('back','← '+T('back'),'','action');
  }else{
    const labels=L(['全ての辺','科目内','科目間等','教科間','校種間'],['모든 연결','과목 안','과목 간 등','교과 간','학교급 간']);
    $('scopes').innerHTML=labels.map((t,i)=>btn('scope',t,i,'',cfg.scope===i,'title="'+labelScope(i)+'"')).join('');
    const sets=L(['目次','指導要領・LOD','編集リンク','共通語候補'],['목차','지도요령·LOD','편집 연결','공통어 후보']);
    $('edgeOpts').innerHTML=sets.map((text,i)=>'<label><input type="checkbox" data-set="'+i+'" '+(cfg.sets[i]?'checked':'')+'>'+text+'</label>').join('');
  }
  $('footer').innerHTML='<div class="row"><span>MEXT · JP-COS 3.0</span>'+btn('info',T('sourceSmall')+' ↗')+'</div>';
  navigatorTabs();
}
function entry(i,pre='',label='',post='',opt={}){
  const d=opt.dir?' data-edge="'+opt.dir+'"':'';
  const arrow=opt.chev===false?'':'<span class="chev" aria-hidden="true">›</span>';
  return '<button class="entry '+(opt.cls||'')+'" type="button" data-do="'+(opt.action||'visit')+'" data-id="'+(opt.val??i)+'"'+d+'>'+
    (opt.prefix!==undefined?opt.prefix:dot(G.family[i]))+'<span class="copy">'+(pre?'<small>'+safe(pre)+'</small>':'')+
    '<b>'+safe(label||short(title(i),55))+'</b>'+(post?'<small>'+safe(post)+'</small>':'')+'</span>'+
    (opt.count!==undefined?'<span class="count">'+safe(opt.count)+'</span>':'')+arrow+'</button>'
}
const section=(s)=>'<div class="track"><h3>'+safe(s)+'</h3></div>';
const mini=(title,sub)=>'<div><h2>'+safe(title)+'</h2><p class="note">'+safe(sub)+'</p></div>';
const kicker=t=>'<div class="over">'+safe(t)+'</div>';
function pendingPath(){
  if(starting<0)return '';
  return '<div class="notice"><span class="small">'+L('始点','출발점')+' · '+safe(place(starting))+'</span><h3>'+safe(short(title(starting),42))+'</h3><div class="row">'+
    btn('stop',T('stop'))+(mode.type==='focus'&&tab==='read'&&starting!==mode.id?btn('end',T('end'),mode.id,'action primary'):btn('tab',L('終点を探す','도착점 찾기'),'explore','action'))+'</div></div>'
}
function areaPanel(){
  const s=mode.type==='map'?mode.level:-1;
  let html=mini(s===-1?L('小学校から高校まで','초등학교에서 고등학교까지'):st(s),
    L('点を選ぶと、学習内容とつながりを読めます。','점을 선택하면 학습 내용과 연결 근거를 볼 수 있습니다.'));
  html+='<div class="notice"><p>'+safe(G.choose(D.paths[0].slice(2,4)))+'</p>'+btn('trail',L('速さの道をたどる →','속력 경로 따라가기 →'),0,'action')+'</div>';
  for(let z=0;z<3;z++){
    if(s!==-1&&s!==z)continue;
    const a=G.mains.filter(j=>stage[j]===z);
    html+='<div class="track"><div class="row"><h3>'+st(z)+'</h3><span class="small sub">'+a.length+L(' 領域 · 数字は内容項目数','개 영역 · 숫자는 내용 항목 수')+'</span></div><div class="list">';
    for(const j of a){
      const v=groups[areas[j]].filter(i=>typ[i]===3).length;
      html+=entry(j,'',area(j),G.lang?D.meta.find(x=>x[1]===j)[2]:'',{count:nb(v)});
    }
    html+='</div></div>';
  }
  html+='<details class="track"><summary>'+L('総則・各章の見出し','총칙·장별 표제')+'</summary>'+D.meta.filter(([k,i])=>!G.isMain(k)&&(s===-1||stage[i]===s)).map(([k,i,name])=>entry(i,st(stage[i]),area(i))).join('')+'</details>';
  html+='<p class="note">'+L('この地図は登録資料の閲覧用です。ゲーム内の探索・学習は未検証です。','이 지도는 등록 자료 열람용입니다. 게임 내 탐험·학습은 미검증입니다.')+'</p>';
  return html;
}
function routePanel(){
  let h=mini(L('問いからたどる25の道','질문으로 살펴보는 25가지 경로'),L('教科を横断する学び方の一例です。順番は自由に変えられます。','교과를 넘나드는 탐구 예시입니다. 필수 이수 순서를 뜻하지 않습니다.'));
  h+='<div class="list">'+D.paths.map((item,i)=>entry(item[4][0],'',G.choose(item),item[2+G.lang],{action:'trail',val:i,prefix:'<span class="n">'+String(i+1).padStart(2,'0')+'</span>',count:item[4].length})).join('')+'</div>';
  return h
}

function selectFilter(k,title,values,full=false){
  return '<label class="'+(full?'long':'')+'">'+safe(title)+'<select data-filter="'+k+'">'+values.map(([v,label])=>'<option value="'+v+'"'+(String(filters[k])===String(v)?' selected':'')+'>'+safe(label)+'</option>').join('')+'</select></label>'
}
function searchPanel(){
  const a=[['',T('all')],...D.meta.filter(([k,i])=>filters.stage===-1||stage[i]===filters.stage).map(([k,i])=>[k,abbr(stage[i])+' · '+area(i)])];
  const courses=filters.area?subs[G.hub[filters.area]]:[];
  let h='<div class="selectors">'+selectFilter('stage',L('校種','학교급'),[[-1,T('all')],...[0,1,2].map(z=>[z,st(z)])])+
    selectFilter('type',L('項目の種類','항목 유형'),[[-1,T('all')],...[3,2,4,5,6,1,0].map(s=>[s,cat(typ.indexOf(s))])])+
    selectFilter('area',L('教科・領域','교과·영역'),a,true);
  if(courses.length)h+=selectFilter('unit',L('科目・分野','과목·분야'),[[-1,T('all')],...courses.map(i=>[i,title(i)])],true);
  if([0,1].includes(filters.stage))h+=selectFilter('grade',L('指定学年','지정 학년'),[['',T('all')],...Array.from({length:filters.stage?3:6},(_,i)=>[i+1,(i+1)+L('年を含む','학년 포함')])],true);
  h+='</div>';
  const result=G.search(search.value,filters), size=28;
  const max=Math.ceil(result.length/size);page=Math.min(page,Math.max(0,max-1));
  h+='<div class="row"><h3>'+nb(result.length)+L(' 件','건')+'</h3>'+btn('clearAll',L('条件をクリア','조건 초기화'),'','action')+'</div>';
  if(result.length){
    h+=btn('selection',L('この結果を3Dで見る','이 결과를 3D로 보기'),'','action wide');
    if(mode.type==='selection')h+='<p class="note">'+L('表示中の点どうしの辺だけを描きます。検索条件の変更後はもう一度ボタンを押してください。','검색 결과에 함께 포함된 항목 간의 연결만 그립니다. 조건을 바꾼 뒤 위 버튼으로 갱신하세요.')+'</p>';
  }
  if(!result.length){
    h+=mini(L('該当項目なし','검색 결과 없음'),L('日本語の単語、科目名、または英字の大文字・小文字を区別したコードで検索できます。','일본어 원문, 한국어 교과명·주요 키워드, 대소문자를 구분한 코드로 검색할 수 있어요.'));
  }else{
    const nav=max<=1?'':'<div class="row">'+btn('page','←',page-1,'jump',null,'aria-label="'+L('前のページ','이전 페이지')+'" '+(!page?'disabled':''))+'<span class="mono">'+(page+1)+' / '+max+'</span>'+btn('page','→',page+1,'jump',null,'aria-label="'+L('次のページ','다음 페이지')+'" '+(page+1===max?'disabled':''))+'</div>';
    h+=nav+'<div class="list">'+result.slice(page*size,(page+1)*size).map(i=>entry(i,place(i)+' · '+cat(i),short(title(i),48),C[i])).join('')+'</div>'+nav;
  }
  return h
}
function itemInfo(i){
  const info=G.lang&&D.names[i]?'<div class="vers">'+sTag(D.names[i][0])+'</div>':'';
  const intro=G.gradeLong(i)+' · '+area(i)+(U[i]===rt[i]||U[i]===i?'':' / '+title(U[i]));
  let h='<div>'+kicker(intro)+'<h2>'+safe(short(title(i),50))+'</h2>'+info+'</div>';
  h+='<section class="article"><h4><span>'+cat(i)+' · '+L('文科省','문부과학성')+' № '+G.no(i)+'</span><code>'+C[i]+'</code></h4><p lang="ja">'+safe(D.texts[i])+'</p></section>';
  return h;
}
function evidence(e,i) {
  if(['order','parallel','developText'].includes(e.k)){
    return '<details class="sub small"><summary>'+L('根拠を見る','근거 보기')+' · '+C[e.n]+'</summary><p lang="ja">'+safe(D.texts[e.n])+'</p>'+btn('visit',T('check'),e.n,'action')+'</details>'
  }
  if(e.k==='develop')return '<div class="smallbar">'+e.n.split(' ').map(k=>'<a target="_blank" rel="noopener noreferrer" href="https://w3id.org/jp-cos/commentary/'+k+'">'+L('解説','해설')+' '+k+' ↗</a>').join(' ')+'</div>';
  if(e.k==='mention'&&e.a!==i)return '<details class="sub small"><summary>'+L('記述を読む','언급 원문')+'</summary><p lang="ja">'+safe(D.texts[e.a])+'</p></details>';
  return '';
}
function details(i){
  const edges=G.direct(i,cfg),v=descendants(i);
  let h=itemInfo(i);
  const cids=v.filter(j=>typ[j]===3);
  const visible=edges.filter(e=>e.g>0);
  h+='<div class="smallbar">'+L('直接つながる項目','직접 연결된 항목')+' '+nb(new Set(edges.map(e=>G.other(e,i))).size)+' · '+L('次数','차수')+' '+nb(edges.length)+(v.length>1?' · '+L('範囲内の内容','범위 내 내용')+' '+nb(cids.length):'')+'</div>';
  if(i===rt[i]&&G.isMain(areas[i])){
    h+='<p class="note">'+L('地図登録済み · ゲームでの探索・学習は未検証','지도 등록 완료 · 게임 내 탐험·학습 미검증')+'</p>';
  }
  h+='<div class="row left">'+(P[i]<0?'':btn('visit','↑ '+T('up'),P[i],'jump'))+
   (starting<0?btn('start',T('start'),i,'action'):'')+'</div>';
  if(i!==rt[i]&&P[i]!==rt[i])h+='<div class="tags">'+[...new Set([rt[i],U[i],P[i]])].filter(j=>j!==i&&j>=0).map(j=>btn('visit','↖ '+short(title(j),21),j)).join('')+'</div>';
  const relPaths=D.paths.map((r,k)=>r[4].includes(i)?k:-1).filter(k=>k>=0);
  if(relPaths.length)h+='<div class="tags">'+relPaths.map(v=>btn('trail','↗ '+G.choose(D.paths[v]),v)).join('')+'</div>';
  function relatedRows(list,header,opened){
    if(!list.length)return '';
    const chunk=list.map(e=>{
      const j=G.other(e,i),dir=e.g>1?'↔':e.a===i?'→':'←';
      const reason=e.g===2||e.g===3?G.explanation(e):'';
      return entry(j,dir+' '+kind(e.k)+' · '+place(j),short(title(j),42),reason)+evidence(e,i)
    }).join('');
    return '<details class="track" '+(opened?'open':'')+'><summary>'+header+' · '+nb(list.length)+'</summary><div class="list">'+chunk+'</div></details>'
  }
  const links=visible.filter(e=>e.g===1),extra=visible.filter(e=>e.g===2),similar=visible.filter(e=>e.g===3);
  h+=relatedRows(links,L('指導要領・LODの接続','지도요령·LOD 연결'),links.length<=7);
  h+=relatedRows(extra,L('テーマ・探究の接続案','주제·탐구 연결 제안'),extra.length<=8);
  h+=relatedRows(similar,L('共通語からの候補','공통어로 찾은 후보'),similar.length<=6);
  const units=subs[i],kids=children[i].filter(j=>!units.includes(j));
  const hereUnits=units.length?units:kids;
  if(hereUnits.length){
    if(units.length)h+=section((stage[i]===2&&areas[i][2]!=='N'?L('科目','과목'):L('分野・活動','분야·활동'))+' · '+nb(units.length));
    else h+=section(T('child')+' · '+kids.length);
    h+='<div class="list">'+hereUnits.map(j=>entry(j,typ[j]===2&&G.lang?D.names[j]?.[0]:grade(j)+' · '+cat(j),short(title(j),48),'',{count:children[j].length?children[j].length:undefined})).join('')+'</div>';
  }
  if(units.length&&kids.length)h+='<details class="track"><summary>'+L('指導要領の見出し','지도요령 표제')+'</summary>'+kids.map(j=>entry(j)).join('')+'</details>';
  if(cids.length>1&&cids.length<=140)h+='<details class="track"><summary>'+L('この範囲の内容一覧','이 범위의 내용 전체')+' · '+cids.length+'</summary>'+cids.filter(j=>j!==i).map(j=>entry(j,grade(j),short(title(j),42))).join('')+'</details>';
  if(i===rt[i]&&G.isMain(areas[i]))h+=btn('linksHere',L('この教科の接続を調べる','이 교과의 연결 모아 보기'),i,'action wide');
  if(cids.length>0&&G.isMain(areas[i]))h+=btn('indexArea',L('教科の内容から検索','교과 내용 검색'),i,'action wide');
  // Show exact underlying connections for an area or course, not just the compressed visual bundles.
  if(v.length>1){
    const contains=new Set(v), outside=[];
    for(const j of v){
      for(const e of G.adj[j]){
        if(e.g===0||e.g===3||!G.matches(e,cfg)||contains.has(G.other(e,j)))continue;
        outside.push([j,G.other(e,j),e])
      }
    }
    if(outside.length)h+='<details class="track"><summary>'+L('範囲の外への接続','범위 밖으로 이어지는 연결')+' · '+nb(outside.length)+'</summary>'+outside.map(([j,k,e])=>entry(k,short(title(j),20)+(e.g===2?' ↔ ':e.a===j?' → ':' ← ')+place(k),short(title(k),38),G.explanation(e))+'<div class="smallbar">'+btn('visit',L('起点側を確認','이쪽 항목 보기'),j,'action')+'</div>').join('')+'</details>';
  }
  h+='<div class="smallbar"><a href="https://w3id.org/jp-cos/'+C[i]+'" target="_blank" rel="noopener noreferrer">JP-COS ↗</a>'+btn('copy',L('コードをコピー','코드 복사'),i,'action')+'</div>';
  return h
}
function routeRead(){
  const w=mode.walk,p=w.index===undefined?null:D.paths[w.index],v=w.list[walkStep];
  if(w.edgeOnly)return edgeRead(w);
  let h=p?'<div>'+kicker(L('探究例','탐구 예시')+' '+String(w.index+1).padStart(2,'0'))+'<h2>'+safe(G.choose(p))+'</h2><p class="note">'+safe(p[2+G.lang])+'</p></div>':
   mini(L('無向最短経路','무방향 최단 경로')+' · '+w.edges.length+L(' 辺','개 연결'),L('選択した種類の辺を両方向にたどります。履修の順番を示すものではありません。','선택한 종류의 연결을 양방향으로 탐색합니다. 이수 순서를 뜻하지 않습니다.'));
  h+='<div class="walk">'+w.list.map((i,j)=>{
    const k=j?w.edges[j-1]:null;
    const note=k&&!p?'<div class="via">'+safe(G.explanation(k))+'</div>':'';
    return note+entry(i,place(i),short(title(i),38),'',{prefix:'<span class="n">'+(j+1)+'</span>',cls:'hot '+(j===walkStep?'active':''),action:'step',val:j,chev:false});
  }).join('')+'</div>';
  h+='<div class="row left">'+btn('step','←',Math.max(0,walkStep-1),'jump',null,'aria-label="'+L('前','이전')+'" '+(!walkStep?'disabled':''))+btn('step','→',Math.min(w.list.length-1,walkStep+1),'jump',null,'aria-label="'+L('次','다음')+'" '+(walkStep+1===w.list.length?'disabled':''))+btn('visit',L('周囲の項目を見る','주변 항목 보기'),v,'action')+'</div>';
  return h+itemInfo(v)+(p?'<p class="note">'+L('順番はこの問いを考えるための編集例です。','순서는 이 질문을 살펴보는 탐구 예시입니다.')+'</p>':'')
}
function panel(){
  navigatorTabs();
  const h=tab==='relations'?relationPanel():tab==='explore'?searchPanel():tab==='area'?areaPanel():tab==='routes'?routePanel():mode.type==='focus'?details(mode.id):mode.type==='walk'?routeRead():areaPanel();
  detail.innerHTML=pendingPath()+h;$('clear').hidden=!search.value;
}
function currentTab(v){
  tab=v;page=0;
  if(tab!=='explore'){search.value='';filters=blankFilter()}
  panel();detail.scrollTop=0;
}
// Inspect the same graph at the level of individual edges, including the
// source and target of every connection in a bundled line.
function relationPanel(){
  if(cfg.sets[3])G.buildWords();
  const end=cfg.sets[3]?G.all.length:G.baseLength;
  const labels=i=>abbr(stage[i])+' · '+area(i);
  const areasInOrder=D.meta.map(([k,i])=>i).filter(i=>G.isMain(areas[i])||cfg.full||G.academic[i]);
  const et=lookupNames.filter(k=>k!=='word'||cfg.sets[3]);
  if(!areasInOrder.includes(pair.first))pair.first=-1;
  if(!areasInOrder.includes(pair.second))pair.second=-1;
  if(!et.includes(pair.kind)&&!['all','exceptTree'].includes(pair.kind))pair.kind='exceptTree';
  const ids=[],nextAreas=new Map();
  for(let j=0;j<end;j++){
    const e=G.all[j];
    if(!G.matches(e,cfg))continue;
    if(pair.kind==='exceptTree'?e.g===0:pair.kind!=='all'&&e.k!==pair.kind)continue;
    const x=rt[e.a],y=rt[e.b], f=pair.first, s=pair.second;
    if(f!==-1&&x!==f&&y!==f)continue;
    const aa=f===x?[y]:f===y?[x]:x===y?[x]:[x,y];
    for(const z of aa)nextAreas.set(z,(nextAreas.get(z)||0)+1);
    if(s!==-1&&!aa.includes(s))continue;
    ids.push(j);
  }
  const pick=(k,t,arr)=>'<label class="long">'+safe(t)+'<select data-pair="'+k+'">'+arr.map(([value,name])=>'<option value="'+value+'"'+(value===pair[k]?' selected':'')+'>'+safe(name)+'</option>').join('')+'</select></label>';
  let h=mini(L('二つの領域を結ぶ辺','두 영역을 잇는 연결'),L('小・中・高の全域を対象に、現在の辺の条件で抽出します。同じ領域を二度選ぶと内部だけを調べられます。','세 학교급 전체에서 현재 연결 조건에 맞는 항목을 찾습니다. 같은 영역을 두 번 선택하면 그 안의 연결만 보입니다.'));
  h+='<div class="selectors">'+
    pick('first',L('領域 1','영역 1'),[[-1,T('all')],...areasInOrder.map(i=>[i,labels(i)])])+
    pick('second',L('領域 2 · 接続数','영역 2 · 연결 수'),[[-1,T('all')],...areasInOrder.map(i=>[i,labels(i)+'  ('+nb(nextAreas.get(i)||0)+')'])])+
    pick('kind',L('関係の種類','관계 유형'),[['exceptTree',L('目次以外のすべて','목차 외 모든 관계')],['all',L('目次を含むすべて','목차 포함 전체')],...et.map(k=>[k,kind(k)])])+'</div>';
  h+='<div class="row"><h3>'+nb(ids.length)+L(' 辺','개 연결')+'</h3>'+btn('clearPair',L('2領域をリセット','두 영역 초기화'),'','action')+'</div>';
  if(!ids.length)return h+'<p class="note">'+L('この条件で直接の接続は見つかりません。領域、関係の種類、地図の辺の設定を確認してください。','이 조건에서 직접 연결을 찾지 못했습니다. 두 영역이나 관계 유형, 지도 아래의 연결 설정을 바꿔 보세요.')+'</p>';
  const size=16, max=Math.ceil(ids.length/size);page=Math.min(page,max-1);
  const nav=max<=1?'':'<div class="row">'+btn('page','←',page-1,'jump',null,'aria-label="'+L('前のページ','이전 페이지')+'" '+(!page?'disabled':''))+'<span class="mono">'+(page+1)+' / '+max+'</span>'+btn('page','→',page+1,'jump',null,'aria-label="'+L('次のページ','다음 페이지')+'" '+(page+1===max?'disabled':''))+'</div>';
  const side=i=>'<small class="link-end">'+dot(G.family[i])+safe(place(i))+'</small><b class="link-text">'+safe(short(title(i),35))+'</b>';
  return h+nav+'<div class="list">'+ids.slice(page*size,(page+1)*size).map(r=>{
    const e=G.all[r],dir=G.ordered(e)?'↓':'↕';
    const note=e.g>=2?G.explanation(e):'';
    return '<button class="entry" type="button" data-do="edgeOpen" data-id="'+r+'"><span class="copy">'+side(e.a)+'<small class="link-type">'+dir+' '+safe(kind(e.k))+(note?' · '+safe(short(note,60)):'')+'</small>'+side(e.b)+'</span><span class="chev" aria-hidden="true">›</span></button>'
  }).join('')+'</div>'+nav;
}
function edgeRead(w){
  const e=w.edges[0];
  let h=mini(kind(e.k)+' · '+labelScope(e.s),G.explanation(e));
  h+='<div class="row">'+btn('back','← '+T('relations'),'','jump')+'<span class="small sub">'+(G.ordered(e)?L('1 → 2　有向','1 → 2　방향 있음'):L('1 ↔ 2　無向','1 ↔ 2　방향 없음'))+'</span></div>';
  for(let j=0;j<2;j++){
    const i=w.list[j];
    h+='<div class="pair-card">'+entry(i,place(i),short(title(i),55),'',{prefix:'<span class="n">'+(j+1)+'</span>',cls:'hot '+(j===walkStep?'active':''),action:'step',val:j,chev:false})+
      '<section class="article"><h4><code>'+C[i]+'</code></h4><p lang="ja">'+safe(D.texts[i])+'</p></section>'+btn('visit',T('check'),i,'action')+'</div>';
  }
  h+=evidence(e,e.a);
  if(e.k==='trail')h+='<div class="tags">'+e.n.map(j=>btn('trail',G.choose(D.paths[j]),j)).join('')+'</div>';
  return h
}

function method(){
 const a=D.info,src=(url,t)=>'<a href="'+safe(url)+'" rel="noopener noreferrer" target="_blank">'+safe(t)+' ↗</a>';
 const link=(n,t)=>src(a.sourceFiles[n].url,t);
 const sub=(t)=>'<h3>'+t+'</h3>';
 const txt=(ja,ko)=>'<p>'+L(ja,ko)+'</p>';
 $('doc').innerHTML='<div class="row"><h2>'+T('sourceSmall')+'</h2>'+btn('close',T('close'),'','jump')+'</div>'+
 sub(L('高さは学校段階、色は教科群','높이는 학교급, 색은 교과군'))+
 txt('上から高校・中学校・小学校です。横の位置と奥行きは区別しやすいように配置しました。距離は習熟度や類似度を表しません。全景では領域間の線を束ねます。点を開くと下位項目とその周辺の接続を表示します。','위에서부터 고등학교, 중학교, 초등학교입니다. 가로 위치와 깊이는 구분하기 쉽게 배치했습니다. 거리는 숙련도나 유사도를 뜻하지 않습니다. 전체 지도에서는 영역 사이의 선을 묶습니다. 점을 열면 하위 항목과 인접 연결이 나타납니다.')+
 txt('横にドラッグして回転、縦にドラッグして傾きを変更。ピンチまたはホイールで拡大、2本指または移動モードで平行移動します。視点を戻すボタンで中央に戻ります。','좌우로 끌면 회전하고 위아래로 끌면 기울어집니다. 두 손가락을 벌리거나 휠로 확대할 수 있습니다. 두 손가락 또는 이동 모드로 화면을 끌고 시점 초기화로 복귀하세요.')+
 sub(L('何が1頂点か','노드 하나가 뜻하는 것'))+
 txt('文部科学省の16桁コード1件を1頂点としました。小学校3,747件、中学校2,190件、高校10,950件の計16,887件です。内容9,336件は第7桁が3または第5桁が4の行です。見出しを含み、独立した概念の数とは異なります。','문부과학성 16자리 코드 한 건이 노드 하나입니다. 초등 3,747행, 중등 2,190행, 고등 10,950행입니다. 내용 9,336행은 코드 7번째 자리가 3이거나 5번째가 4인 행이며 표제도 들어 있습니다. 서로 다른 개념의 개수와는 차이가 있습니다.')+
 txt('教科・活動等は小14、中12、高26の延べ52領域。高校は共通教科の科目見出し56（その他の外国語を含む）と専門教科229。小学校の配当漢字1,026字も検索できます。学年を固定していない項目に架空の履修学年は付けていません。','교과·활동은 초등 14, 중등 12, 고교 26으로 학교급별 합계 52개입니다. 고교는 기타 외국어를 포함한 공통 교과 과목 표제 56개와 전문 교과 229개입니다. 초등 배당 한자 1,026자도 찾을 수 있습니다. 학년이 정해지지 않은 항목은 학년을 임의 배정하지 않았습니다.')+
 txt('対象は通常の小・中・高の下記3版です。学校設定科目、各校で定める総合学習の具体例、教科書固有の単元、特別支援学校の別表は範囲外です。ゲーム内の探索・学習は未検証です。','일반 초·중·고의 아래 세 판본을 기준으로 합니다. 학교 자체 편성 과목, 학교별 종합학습 세부 수업, 교과서별 단원, 특별지원학교 별도 교육과정은 범위 밖입니다. 게임 내 탐험·학습은 미검증입니다.')+
 sub(L('線の根拠 · 基本 '+nb(a.withoutLex)+' 辺','선의 근거 · 기본 연결 '+nb(a.withoutLex)+'개'))+
 '<ul>'+
 '<li>'+L('目次','목차')+' · '+nb(a.types.tree)+'<br>'+L('上位から下位への包含です。LODの章や項目の親を文科省の掲載順に沿って31件補正しました。','상위에서 하위로의 포함 관계입니다. 문부과학성 본문 순서에 맞춰 LOD의 장·항목 31개의 부모를 조정했습니다.')+'</li>'+
 '<li>'+L('指導要領・LOD','학습지도요령·LOD')+' · '+nb(a.withoutLex-a.types.tree-a.types.trail-a.types.topic)+'<br>'+L('参照510、関連記述133、準拠8、基礎・発展37、分野の展開2、履修順の原則42、並行可1。参照510辺の内訳は小学校社会497、理科13です。基礎・発展も一部の教科に限られます。履修の条件や「又は」は根拠の原文で確認できます。','참조 510, 관련 언급 133, 준거 8, 기초·발전 37, 분야 전개 2, 원칙적 이수 순서 42, 병행 가능 1개입니다. 참조는 초등 사회 497개와 초등 과학 13개입니다. 기초·발전 관계도 일부 교과에 한정됩니다. 이수 조건과 선택 관계는 근거 원문에서 확인할 수 있습니다.')+'</li>'+
 '<li>'+L('編集リンク','편집 연결')+' · '+nb(a.types.trail+a.types.topic)+'<br>'+L('100のテーマと25の探究例に沿って編集した関係です。学習の必須条件ではありません。','100개 주제와 25개 탐구 예시로 묶은 관계입니다. 필수 선수 조건을 뜻하지 않습니다.')+'</li>'+
 '<li>'+L('共通語候補','공통어 후보')+' · '+nb(a.lexicalPairs)+'<br>'+L('語彙表や繰り返し現れる複合語を共有する内容項目等の組です。同音・多義・文脈の違いを含むため初期状態ではオフにしています。','어휘표와 반복 복합어를 공유하는 내용 항목 등의 쌍입니다. 문맥이나 의미가 다른 경우가 있어 기본 화면에서는 끕니다.')+'</li></ul>'+
 txt('同じ2頂点でも関係の種類が異なると別の辺です。科目内は同一校種・教科・科目または分野内。科目間等は同一教科の異なる科目や教科全体との接続、教科間は同一校種の別教科、校種間は異なる学校段階を表します。総則・章との目次接続382辺は全体のみに含めます。','두 노드가 같아도 관계 유형이 다르면 별개의 선입니다. 과목 안은 같은 학교급·교과·과목 또는 분야 안입니다. 과목 간 등은 같은 교과의 서로 다른 과목이나 교과 공통 항목과의 연결입니다. 교과 간은 같은 학교급의 다른 교과, 학교급 간은 다른 학교 단계입니다. 총칙·장에 연결되는 목차 382개는 모든 연결을 볼 때만 표시합니다.')+
 txt('最短経路は始点と終点を選び、有効な辺を無向として幅優先探索します。総則と総括の章は中継しません。経路の矢印はたどる向きです。検索は日本語原文、コード、韓国語の科目名と主要語に対応します。','두 항목을 고르면 활성화된 선을 양방향으로 따라 너비 우선 탐색으로 최소 연결 수를 구합니다. 총칙과 총괄 장은 경유하지 않습니다. 경로의 화살표는 탐색 방향입니다. 일본어 원문과 코드, 한국어 과목명·주요어로 검색할 수 있습니다.')+
 txt('「内容・科目と上位項目」で内容と科目・分野の見出し、その上位の項目だけを残します。「接続」では領域の組を選び、辺ごとに両端の原文を確認できます。','‘내용·과목과 상위 항목’을 선택하면 내용과 과목·분야 및 그 상위 목차만 남습니다. ‘연결’에서 두 영역을 선택하면 연결 하나씩 양쪽 원문을 비교할 수 있습니다.')+
 sub(L('出典・加工','출처·가공'))+
 '<p>'+src('https://www.mext.go.jp/a_menu/other/data_00001.htm','文部科学省 教育データ標準')+'<br>'+link(0,'小学校 82V12')+' · '+link(1,'中学校 83V11')+' · '+link(2,'高等学校 84V10')+'<br>'+src('https://www.mext.go.jp/a_menu/shotou/new-cs/1384661.htm','学習指導要領 本文・解説')+' · '+src('https://www.mext.go.jp/b_menu/1351168.htm','利用規約')+'</p>'+
 '<p>'+src('https://jp-cos.github.io/','教育データプラス研究会 · 学習指導要領LOD 3.0')+'<br>'+link(3,'階層')+' · '+link(4,'基礎・発展')+' · '+link(5,'参照')+' · '+src('https://creativecommons.org/licenses/by/4.0/','CC BY 4.0')+'</p>'+
 txt('JP-COSのリンク先では、同一コードでも別の版が出典として示されることがあります。本文は上記の文科省3版を使用しています。2026年12月15日利用。上記の公開データを抽出・再構成し、韓国語の案内、短縮名、編集上の関連、3D配置を加えた独自の教材です。文部科学省の公式地図ではありません。','JP-COS 링크에는 같은 코드의 다른 판본이 출처로 표시될 수 있습니다. 지도 본문은 위 문부과학성 세 판본을 사용합니다. 2026년 12월 15일 이용. 공개 데이터를 추출·재구성하고 한국어 안내와 약칭, 주제 관계, 3D 배치를 추가한 독자 제작물입니다. 문부과학성이 발행한 공식 지도가 아닙니다.');
 if(!$('method').open)$('method').showModal();
 $('method').scrollTop=0;
}
function savePicture(){
 const out=document.createElement('canvas');
 out.width=chart.width;out.height=chart.height;
 const cx=out.getContext('2d');cx.fillStyle=getComputedStyle(chart).getPropertyValue('--background');cx.fillRect(0,0,out.width,out.height);
 cx.drawImage(chart,0,0);
 const a=document.createElement('a');a.download='japan-curriculum-3d.png';a.href=out.toDataURL('image/png');a.click()
}
function searchNow(){
  if(tab!=='explore'){searchBefore=tab;filters=blankFilter()}
  tab='explore';page=0;panel();detail.scrollTop=0
}
search.addEventListener('input',()=>{clearTimeout(delay);delay=setTimeout(searchNow,115)});
$('search-form').onsubmit=e=>{
  e.preventDefault();clearTimeout(delay);searchNow();
  const items=G.search(search.value,filters);
  if(items.length&&search.value.trim()){visit(items[0]);search.blur();seeMap()}
};
root.addEventListener('change',e=>{
  const t=e.target;
  if(t.dataset.filter){
    const k=t.dataset.filter;
    filters[k]=['grade','area'].includes(k)?t.value:Number(t.value);
    if(k==='stage'){filters.grade='';filters.area='';filters.unit=-1}
    if(k==='area'){filters.unit=-1;if(filters.area)filters.stage=+filters.area[1]-2}
    page=0;panel();detail.querySelector('[data-filter="'+k+'"]')?.focus();
  }else if(t.dataset.pair){
    const k=t.dataset.pair;pair[k]=k==='kind'?t.value:Number(t.value);
    if(k==='first')pair.second=-1;
    page=0;panel();detail.querySelector('[data-pair="'+k+'"]')?.focus();
  }else if(t.id==='academic'){
    cfg.full=!t.checked;rerender(false,detail.scrollTop)
  }else if(t.dataset.set!==undefined){
    const g=Number(t.dataset.set);cfg.sets[g]=t.checked;
    rerender(false,detail.scrollTop);
  }
});
root.addEventListener('click',async ev=>{
  const b=ev.target.closest('button[data-do]');
  if(!b||b.disabled)return;
  clearTimeout(delay);
  const act=b.dataset.do,raw=b.dataset.id,j=+raw;
  switch(act){
    case 'lang':
      G.lang=1-G.lang;rerender(false,detail.scrollTop);break;
    case 'theme':
      document.documentElement.dataset.theme=document.documentElement.dataset.theme==='night'?'day':'night';
      renderHead();atlas.resize();break;
    case 'info':method();break;
    case 'close':$('method').close();break;
    case 'home':goMap(-1,true,true);seeMap();break;
    case 'back':back();break;
    case 'map':goMap(j);seeMap();break;
    case 'left':atlas.rotate(-.37,0);break;
    case 'right':atlas.rotate(.37,0);break;
    case 'zoomIn':atlas.zoomBy(1.37);break;
    case 'zoomOut':atlas.zoomBy(1/1.37);break;
    case 'reset':atlas.home();break;
    case 'pan':pan=!pan;b.setAttribute('aria-pressed',String(pan));b.classList.toggle('on',pan);break;
    case 'print':savePicture();break;
    case 'clear':search.value='';currentTab(searchBefore==='read'&&(mode.type==='map'||mode.type==='selection')?'area':searchBefore);break;
    case 'clearAll':search.value='';filters=blankFilter();currentTab('explore');break;
    case 'tab':currentTab(raw);break;
    case 'selection':{
      const results=G.search(search.value,filters);
      if(!results.length)break;
      snapshot();cfg.full=true;
      const caption=L('検索結果','검색 결과')+' · '+(search.value.trim()?short(search.value.trim(),14):nb(results.length));
      mode={type:'selection',results,caption};rerender(true,0);seeMap();break;
    }
    case 'scope':
      cfg.scope=j;
      if(j===4&&mode.type==='map'&&mode.level!==-1){mode={type:'map',level:-1};rerender(true,0)}
      else rerender(false,detail.scrollTop);
      break;
    case 'linksHere':pair={...blankJoin(),first:j};currentTab('relations');break;
    case 'edgeOpen':{
      const e=G.all[j];showPath({list:[e.a,e.b],edges:[e],edgeOnly:true});break;
    }
    case 'clearPair':pair=blankJoin();page=0;panel();break;
    case 'trail':showPath(G.trail(j),true);break;
    case 'step':setStep(j);break;
    case 'visit':visit(j,true,true);break;
    case 'listWalks':currentTab('routes');break;
    case 'page':page=j;panel();detail.scrollTop=0;if(window.innerWidth<=880)detail.scrollIntoView();break;
    case 'indexArea':filters={stage:stage[j],area:areas[j],unit:U[j]!==rt[j]?U[j]:-1,type:3,grade:''};search.value='';currentTab('explore');break;
    case 'start':
      starting=j;search.value='';filters=blankFilter();currentTab('explore');search.focus();break;
    case 'stop':starting=-1;panel();break;
    case 'end':directPath(j);break;
    case 'copy':
      try{await navigator.clipboard.writeText(C[j]);b.textContent=L('コピーしました','복사됨')}
      catch(_){const r=document.createRange(),sel=window.getSelection();r.selectNodeContents(detail.querySelector('code'));sel.removeAllRanges();sel.addRange(r);b.textContent=L('コードを選択しました','코드 선택됨')}
      break;
  }
});
function handleKey(e){
  if($('method').open||/INPUT|TEXTAREA|SELECT/.test(e.target.tagName)||e.metaKey||e.ctrlKey||e.altKey)return;
  const key=e.key;
  const shortcuts={ArrowLeft:()=>atlas.rotate(-.21,0),ArrowRight:()=>atlas.rotate(.21,0),ArrowUp:()=>atlas.rotate(0,.15),ArrowDown:()=>atlas.rotate(0,-.15),'+':()=>atlas.zoomBy(1.25),'=':()=>atlas.zoomBy(1.25),'-':()=>atlas.zoomBy(.8),'0':()=>atlas.home(),Escape:()=>back(),'/':()=>search.focus()};
  if(Object.hasOwn(shortcuts,key)){e.preventDefault();shortcuts[key]()}
}
window.addEventListener('keydown',handleKey);
const jump=location.hash.match(/(?:\/|#)([a-zA-Z0-9]{16}|walk-\d+)$/);
if(jump&&G.idOf.has(jump[1]))visit(G.idOf.get(jump[1]),false);
else if(jump&&jump[1].startsWith('walk-')&&+jump[1].slice(5)>0&&+jump[1].slice(5)<=D.paths.length)showPath(G.trail(+jump[1].slice(5)-1),true);
else goMap(-1,false);
