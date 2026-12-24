'use strict';
// Run after build.py. No browser, external package or live connection is needed.
const fs=require('node:fs'), path=require('node:path'), zlib=require('node:zlib'), assert=require('node:assert/strict');
const network=require('./network.js'), layout=require('./space.js');
const arg=k=>process.argv.includes(k)?path.resolve(process.argv[process.argv.indexOf(k)+1]):null;
const out=arg('--out')||path.resolve(__dirname,'../../output/SchoolGraph');
const data=f=>{
  const text=fs.readFileSync(f,'utf8');
  assert.ok(!/%%[\w.]+%%/.test(text));
  const pack=text.match(/<span hidden data-packed>([\w+/=]+)<\/span>/)[1];
  return JSON.parse(zlib.gunzipSync(Buffer.from(pack,'base64')));
};
const D=data(path.join(out,'index.html')), G=network(D), N=G.N;
const write=(name,json)=>fs.writeFileSync(path.join(out,name),JSON.stringify(json,null,2)+'\n');
const csv=(name,rows)=>fs.writeFileSync(path.join(out,name),'\ufeff'+rows.map(r=>r.map(x=>'"'+String(x).replaceAll('"','""')+'"').join(',')).join('\r\n')+'\r\n');
if(arg('--inline')){
  const f=arg('--inline');assert(fs.statSync(f).size<1000000);
  assert.deepEqual(data(f),D);
}
assert.equal(N,16887);
assert.equal(G.idOf.size,N);assert.equal(G.mains.length,52);
assert.equal(D.info.sourceRows.reduce((a,b)=>a+b),N);
assert.equal(G.baseLength,D.info.withoutLex);
assert.equal(G.typ.filter(t=>t===2).length,285);
assert.equal(G.typ.filter(t=>t===3).length,9336);
assert(G.ids.every(i=>!!G.title(i)&&G.title(i)!=='undefined'&&G.family[i]>=0&&G.family[i]<=6));
const seen=new Uint8Array(N);
function dfs(i){
  assert.equal(seen[i],0);seen[i]=1;
  for(const j of G.children[i]){assert(j>i&&G.stage[i]===G.stage[j]);dfs(j)}
}
const roots=G.ids.filter(i=>G.P[i]===-1);
roots.forEach(dfs);assert(seen.every(Boolean));assert.equal(roots.length,N-D.info.types.tree);
const detailed=G.ids.filter(i=>G.academic[i]);
assert(G.ids.every(i=>G.typ[i]!==3&&G.typ[i]!==2||G.academic[i]));
assert.equal(detailed.length,9788);
for(const lang of [0,1]){
  G.lang=lang;
  for(const i of G.ids){
    assert(G.title(i)&&G.area(i)&&G.sub(i)&&G.gradeLong(i)&&G.cat(i)&&G.disp(i));
    if(G.typ[i]===2)assert(D.names[i]&&D.names[i][lang]);
    if(G.U[i]!==G.rt[i])assert(G.subs[G.rt[i]].includes(G.U[i]));
  }
}
function placement(stage,all){
  const xyz=new Array(N), marks=new Uint8Array(N);
  const q=layout(G,stage,all,(i,...pt)=>{assert(pt.length===3&&pt.every(Number.isFinite));xyz[i]=pt},marks);
  const expected=G.ids.filter(i=>(stage===-1||G.stage[i]===stage)&&(all||G.academic[i]));
  assert.deepEqual([...q.nodes].sort((a,b)=>a-b),expected);
  assert(q.nodes.every(i=>xyz[i]));assert.equal(new Set(q.nodes.map(i=>xyz[i].join('|'))).size,q.nodes.length);
  return {xyz,marks,q}
}
for(const stage of [-1,0,1,2])for(const all of [true,false])placement(stage,all);
const {xyz,marks,q}=placement(-1,true);
const memberships=(list,excludeGeneral=false)=>{
  const p=Int32Array.from(G.ids), top=k=>p[k]===k?k:(p[k]=top(p[k]));
  for(const {a,b} of list){if(!excludeGeneral||G.isMain(G.areas[a])&&G.isMain(G.areas[b]))p[top(a)]=top(b)}
  const m=new Map();
  for(const i of G.ids){if(excludeGeneral&&!G.isMain(G.areas[i]))continue;const j=top(i);m.set(j,(m.get(j)||0)+1)}
  const lens=Array.from(m.values()).sort((a,b)=>b-a);
  return {nodes:lens.reduce((a,b)=>a+b,0),count:lens.length,largest:lens[0],isolated:lens.filter(x=>x===1).length};
};
const base=G.all.slice();
const cfg={scope:0,full:true,sets:[true,true,true,false]};
const typed=new Set(),scopeCounts=[0,0,0,0,0,0];
for(const e of base){
  assert(e.a!==e.b&&G.C[e.a]&&G.C[e.b]&&G.explanation(e));
  scopeCounts[e.s]++;
  const key=[e.k,e.a,e.b].join('|');assert(!typed.has(key));typed.add(key);
  assert(G.adj[e.a].includes(e)&&G.adj[e.b].includes(e));
}
assert.deepEqual(scopeCounts,[0,16733,400,536,259,382]);
assert.equal(G.ids.reduce((n,i)=>n+G.adj[i].length,0),2*G.baseLength);
const citations=base.filter(e=>e.k==='cite');
assert(citations.every(e=>G.typ[e.a]===5&&G.typ[e.b]===3&&G.rt[e.a]===G.rt[e.b]));
assert.equal(citations.filter(e=>G.areas[e.a]==='822').length,497);
assert.equal(citations.filter(e=>G.areas[e.a]==='826').length,13);
const covered=new Set();
for(let i=0;i<D.paths.length;i++){
  const w=G.trail(i);
  assert.equal(w.list.length,w.edges.length+1);
  assert.deepEqual(new Set(w.list.map(n=>G.stage[n])),new Set([0,1,2]));
  w.list.forEach(n=>covered.add(G.areas[n]));
  w.edges.forEach((e,k)=>assert(e&&e.k==='trail'&&e.n.includes(i)&&G.other(e,w.list[k])===w.list[k+1]));
  const path=G.path(w.list[0],w.list.at(-1),cfg);
  assert(path&&path.edges.length<=w.edges.length);
  path.edges.forEach((e,j)=>assert.equal(G.other(e,path.list[j]),path.list[j+1]));
  assert.equal(G.path(w.list[0],w.list.at(-1),{...cfg,scope:1}),null);
  assert.equal(G.path(w.list[0],w.list.at(-1),{...cfg,sets:[false,false,false,false]}),null)
}
assert.equal(covered.size,52);
for(const [w,area] of [['산수','825'],['物理基礎','846'],['수학Ⅲ','845'],['수학Ⅰ','845'],['数学Ｃ','845'],['물리 기초','846'],['정보Ⅰ','84I'],['간호','84W']]){
  assert.equal(G.areas[G.search(w)[0]],area,w)
}
for(const w of ['속력','速さ','방정식','전기','음악','情報','계약','기후','데이터','일본사 탐구']){
  const count=G.search(w).length;
  assert(count,w)
}
assert.deepEqual(G.search('8250253321100000'),[G.idOf.get('8250253321100000')]);
assert.equal(G.search('8250253321100000',{stage:1}).length,0);
G.buildWords();G.buildWords();assert.equal(G.all.length,D.info.withLex);
const lexical=G.all.slice(G.baseLength);
assert.equal(lexical.length,144184);assert.equal(new Set(lexical.map(e=>e.a*N+e.b)).size,lexical.length);
assert(lexical.every(e=>e.a<e.b&&e.k==='word'&&e.n.length>0&&e.n.every(t=>D.terms[t][2].includes(e.a)&&D.terms[t][2].includes(e.b))));
assert.equal(G.all.filter(e=>G.matches(e,cfg)).length,G.baseLength);
const academicEdges=base.filter(e=>G.matches(e,{...cfg,full:false})).length;
assert.equal(academicEdges,10556);
const stats={
  weakComponents:{hierarchy:memberships(base.filter(e=>!e.g)),allBase:memberships(base),withoutGeneral:memberships(base,true),
    allIncludingSharedTerms:memberships(G.all),excludingHierarchy:memberships(base.filter(e=>e.g))},
  base:base.length,academicNodes:detailed.length,academicEdges,optional:lexical.length,
  basePairsIgnoringDirectionAndType:new Set(base.map(e=>Math.min(e.a,e.b)*N+Math.max(e.a,e.b))).size,
  contentsWithSharedTerms:G.ids.filter(i=>G.typ[i]===3&&G.adj[i].some(e=>e.g===3)).length,
  paths:D.paths.length,pathsSpanningAllStages:D.paths.length,pathAreas:covered.size,coordinates:xyz.length
};
assert.equal(stats.weakComponents.hierarchy.count,roots.length);
const number=(i,lang)=>{G.lang=lang;return [G.disp(i),G.area(i),G.place(i),G.title(i),G.grade(i)]};
const unitRow=i=>[i,G.C[i],G.stage[i],G.family[i],number(i,0),number(i,1),G.groups[G.areas[i]].length,G.groups[G.areas[i]].filter(k=>G.typ[k]===3).length];
const areas=G.mains.slice().sort((a,b)=>a-b);
const matrix=areas.map(()=>areas.map(()=>0)),idx=new Map(areas.map((a,i)=>[a,i]));
let other=0;
for(const e of base){
  if(e.g===0)continue;
  const x=idx.get(G.rt[e.a]),y=idx.get(G.rt[e.b]);assert(x!==undefined&&y!==undefined);
  matrix[x][y]++;if(x!==y){matrix[y][x]++;other++}
}
const directCount=matrix.reduce((n,r,i)=>n+r.slice(i).reduce((a,b)=>a+b),0);
assert.equal(directCount,D.info.withoutLex-D.info.types.tree);
stats.areaMatrix={edges:directCount,between:other,within:directCount-other,pairs:matrix.reduce((n,r,i)=>n+r.slice(i+1).filter(Boolean).length,0)};
if(process.argv.includes('--export')){
  write('graph-statistics.json',stats);
  csv('coordinates.csv',[['Id','x','y','z','marker','areaId','degree','degree_with_shared_terms'],...G.ids.map(i=>[G.C[i],...xyz[i].map(q=>q.toFixed(6)),marks[i],G.C[G.rt[i]],G.adj[i].filter(e=>e.g<3).length,G.adj[i].length])]);
  const captions=areas.map(i=>G.areas[i]+' '+number(i,0)[2]);
  csv('area-matrix.csv',[['教科領域',...captions],...matrix.map((r,i)=>[captions[i],...r])]);
}
if(arg('--print-data')){
  const knots=new Map();
  for(const e of base.filter(e=>e.g)){
    const a=Math.min(G.rt[e.a],G.rt[e.b]),b=Math.max(G.rt[e.a],G.rt[e.b]);
    if(a===b)continue;
    const k=a*N+b;
    if(!knots.has(k))knots.set(k,[a,b,0,0]);
    knots.get(k)[e.g===1?2:3]++;
  }
  const custom={title:D.title,info:D.info,stats,areas:areas.map(unitRow),matrix,
    nodes:G.ids.map(i=>[...xyz[i].map(x=>+x.toFixed(4)),G.family[i],G.stage[i],G.typ[i],marks[i],G.P[i]]),
    planes:q.planes,bundles:[...knots.values()],families:G.families,
    paths:D.paths.map(w=>[...w.slice(0,4),w[4].map(i=>[G.C[i],G.stage[i],number(i,0),number(i,1)])]),
    courses:G.ids.filter(i=>G.typ[i]===2).map(i=>[G.C[i],...D.names[i]])};
  fs.writeFileSync(arg('--print-data'),JSON.stringify(custom));
}
console.log(JSON.stringify(stats,null,2));

