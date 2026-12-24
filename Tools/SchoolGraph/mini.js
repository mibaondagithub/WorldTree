const root=document.getElementById('school-space-jp');
const el=s=>root.querySelector(s);
const data=await readPack(root), G=network(data);
G.lang=1;
const menu=el('#jp-origin'), scope=el('#jp-kind'), terms=el('#jp-terms'), next=el('#jp-next');
const board=graphSpace(el('canvas'),G,{mini:true,pick:i=>show('n'+i)});
function group(parent,title){
  const a=document.createElement('optgroup');a.label=title;parent.append(a);return a
}
function option(p,t,id){
  const a=document.createElement('option');a.value=id;a.textContent=t;p.append(a)
}
menu.replaceChildren();option(menu,'초·중·고 전체','all');
for(let i=0;i<3;i++)option(menu,G.st(i)+' 전체','s'+i);
const routes=group(menu,'탐구 경로 · 편집 예시');
data.paths.forEach((r,i)=>option(routes,r[1],'w'+i));
for(let s=0;s<3;s++){
  const section=group(menu,G.st(s));
  for(const i of G.mains.filter(i=>G.stage[i]===s))option(section,G.abbr(s)+' · '+G.area(i)+'  /  '+data.meta.find(t=>t[1]===i)[2],'n'+i);
}
const sections=group(menu,'총칙과 장별 표제');
for(const [key,i] of data.meta)if(!G.isMain(key))option(sections,G.st(G.stage[i])+' · '+G.area(i),'n'+i);
for(let f=0;f<G.families.length;f++){
  const line=document.createElement('span'),dot=document.createElement('b');
  dot.style.background=f===6?'var(--muted-foreground)':'var(--viz-series-'+(f+1)+')';
  line.append(dot,G.families[f][1]);el('#jp-palette').append(line);
}
let selected='all';
const int=k=>k.toLocaleString('ko-KR');
function show(key,save=true){
  if(!/^(all|[nsw]\d+)$/.test(key))key='all';
  const i=Number(key.slice(1)), c=key[0];
  if((c==='n'&&i>=G.N)||(c==='w'&&i>=data.paths.length)||(c==='s'&&i>2))return show('all',false);
  selected=key;
  const cfg={full:true,scope:+scope.value,sets:[true,true,true,terms.checked]};
  if(c==='s'&&cfg.scope===4){scope.value='0';cfg.scope=0}
  let scene={type:'map',level:c==='s'?i:-1},head=key==='all'?'일본 초·중·고':G.st(i),detail='문부과학성 · JP-COS 3.0 기반 재구성 · 교과·활동 52개';
  next.replaceChildren();option(next,'항목 선택','');
  const seen=new Set();
  function choices(name,items){
    const vals=items.filter(r=>!seen.has(r[0]));
    if(!vals.length)return;
    const box=group(next,name);
    for(const [j,label] of vals){
      seen.add(j);
      option(box,(label?label+' · ':'')+G.place(j)+' / '+G.short(G.title(j),44),'n'+j)
    }
  }
  if(c==='w'){
    const w=G.trail(i);
    scene={type:'walk',walk:w};
    head=data.paths[i][1];detail=w.list.map(z=>G.grade(z)+' '+G.title(z)).join(' → ');
    scope.value='0';cfg.scope=0;
    choices('탐구 순서',w.list.map((j,k)=>[j,String(k+1)]))
  }else if(c==='n'){
    scene={type:'focus',id:i};
    head=G.grade(i)+' · '+(i===G.rt[i]?G.area(i):G.short(G.title(i),36));
    detail=G.C[i]+'　'+data.texts[i];
    if(G.P[i]>=0)choices('상위 항목',G.P[i]!==G.rt[i]&&i!==G.rt[i]?[[G.P[i]],[G.rt[i]]]:[[G.P[i]]]);
    choices('과목·분야',G.subs[i].map(j=>[j]));
    choices('하위 항목',G.children[i].map(j=>[j]));
    choices('교과 내외 연결',G.direct(i,cfg).filter(e=>e.g).map(e=>[G.other(e,i),G.kind(e.k)]));

  }
  scope.disabled=c==='w';terms.disabled=c==='w';
  menu.value=c==='n'?'n'+G.rt[i]:key;
  el('#jp-choices').hidden=next.options.length<=1;
  el('#jp-choices').style.display=next.options.length>1?'grid':'none';
  el('#jp-now').textContent=head;
  el('#jp-note').textContent=detail;el('#jp-note').lang=c==='n'?'ja':'ko';
  const count=board.setup(scene,cfg);
  el('#jp-total').textContent='노드 '+int(count.nodes)+' · 연결 '+int(count.edges);
  if(save&&window.openai?.setWidgetState){
    const state={key,scope:cfg.scope,word:terms.checked};
    window.openai.setWidgetState({privateContent:state,modelContent:{selection:head}}).catch(()=>{})
  }
}
function restore(w){
  const s=w?.privateContent??{};
  scope.value=[0,1,2,3,4].includes(s.scope)?String(s.scope):'0';
  terms.checked=s.word===true;
  show(typeof s.key==='string'?s.key:'all',false)
}
menu.onchange=()=>show(menu.value);
scope.onchange=terms.onchange=()=>show(selected[0]==='s'&&scope.value==='4'?'all':selected);
next.onchange=()=>{if(next.value)show(next.value)};
root.querySelectorAll('[data-move]').forEach(btn=>btn.onclick=()=>{
  const action=btn.dataset.move;
  if(action==='home'){scope.value='0';terms.checked=false;show('all')}
  else if(action==='left'||action==='right')board.rotate(action==='left'?-.34:.34,0);
  else board.zoomBy(action==='in'?1.36:1/1.36);
});
restore(window.openai?.widgetState);
window.addEventListener('openai:set_globals',ev=>{if(ev.detail?.globals&&'widgetState'in ev.detail.globals)restore(ev.detail.globals.widgetState)});
