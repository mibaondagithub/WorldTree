// One vertex per MEXT code. Keep distinct section and association edges.
async function readPack(root) {
  const base=root.querySelector('[data-packed]').textContent.trim();
  const str=atob(base), bytes=new Uint8Array(str.length);
  for(let i=0;i<str.length;i++) bytes[i]=str.charCodeAt(i);
  const raw=new Blob([bytes]).stream().pipeThrough(new DecompressionStream('gzip'));
  return JSON.parse(await new Response(raw).text());
}
function network(D) {
  const N=D.codes.length, ids=Array.from({length:N},(_,i)=>i), C=D.codes, U=D.units, P=D.parent;
  const stage=ids.map(i=>+C[i][1]-2), areas=C.map(c=>c.slice(0,3)), typ=Array.from(D.types,Number);
  const idOf=new Map(C.map((c,i)=>[c,i])), edited=new Set(D.edits);
  const hub={}, areasJA={}, isMain=k=>!('0no'.includes(k[2]));
  for(const [k,i,n] of D.meta){hub[k]=i;areasJA[k]=n}
  const rt=areas.map(k=>hub[k]);
  const areaKO={'1':'국어','2':'사회','3':'지리역사','4':'공민','5':'수학','6':'과학','7':'생활','8':'음악','9':'도화공작',A:'미술',B:'예술',C:'기술·가정',F:'가정',G:'보건체육',H:'외국어',I:'정보',J:'수학·과학 탐구',K:'도덕',L:'외국어 활동',M:'종합학습',N:'특별활동',P:'농업',Q:'공업',R:'상업',T:'수산',U:'가정(전문)',W:'간호',X:'정보(전문)',Y:'복지',Z:'수학·과학(전문)',a:'체육(전문)',b:'음악(전문)',c:'미술(전문)',d:'영어(전문)','0':'총칙',n:'교과 총람',o:'전문 교과 총람'};
  const shortJA={K:'道徳',M:'総合学習',L:'外国語活動',N:'特別活動',C:'技術・家庭',U:'家庭専',X:'情報専',Z:'理数専',a:'体育専',b:'音楽専',c:'美術専',d:'英語専',n:'共通教科',o:'専門教科'};
  const extraKO={'825':'산수','82G':'체육','84M':'종합탐구'};
  let lang=0;
  const L=(j,k)=>lang?k:j,choose=pair=>pair[lang];
  const colors=['56JZ','CPQITX','1HLd','234KR','89ABbc','7FGUWYa','MN0no'];
  const family=areas.map(k=>colors.findIndex(g=>g.includes(k[2])));
  const families=[['数理・自然','수리·자연'],['技術・産業','기술·산업'],['ことば','언어'],['社会・倫理','사회·윤리'],['芸術','예술'],['生活・健康','생활·건강'],['総合・活動等','종합·활동 등']];
  const st=s=>L(['小学校','中学校','高等学校'][s],['초등학교','중학교','고등학교'][s]);
  const abbr=s=>L(['小','中','高'][s],['초','중','고'][s]);
  const level=i=>st(stage[i]);
  const gradeKey=i=>C[i][5], band=i=>({A:'1–2',B:'2–3',C:'3–4',D:'5–6',L:'3–6','0':''})[gradeKey(i)]??gradeKey(i);
  const grade=i=>abbr(stage[i])+band(i);
  const gradeLong=i=>level(i)+(band(i)?' '+band(i)+L('年','학년'):(stage[i]===2?L(' · 学年指定なし',' · 학년 지정 없음'):L(' · 共通',' · 공통')));
  const area=(i,brief=false)=>{
    const k=areas[i],x=k[2];
    if(lang){
      if(brief&&x==='J')return '수리탐구';
      if(brief&&x==='Z')return '수리과학(전문)';
      return extraKO[k]||areaKO[x];
    }
    return brief? k==='84M'?'総合探究':shortJA[x]||areasJA[k]:areasJA[k].replace('　',' ');
  };
  const short=(s,n=24)=>s.length>n?s.slice(0,n-1)+'…':s;
  function cleanText(s) {
    const v=s.trim().split(/\r?\n/)[0]
      .replace(/^\s*(?:第\s*[0-9０-９]+\s*[章節款]?|[Ａ-Ｚア-ン㋐-㋾ｱ-ﾝ]|[０-９0-9]+|[\(（][^)）]{1,4}[\)）])[\u3000 \t]+/u,'')
      .replace(/^[［〔]|[〕］]$/g,'').replace(/\s+/g,'').replace(/。$/,'');
    return v||s.slice(0,12);
  }
  const raw=D.texts.map(cleanText);
  const names=D.names;
  const title=i=>i===rt[i]?area(i):names[i]?choose(names[i]):raw[i];
  const sub=i=>U[i]===rt[i]?area(i):title(U[i]);
  const place=i=>grade(i)+' · '+sub(i);
  const no=i=>i+1-[0,3747,5937][stage[i]];
  function cat(i) {
    return L(['総則・章','見出し','科目','内容','目標','指導・取扱い','漢字配当表'][typ[i]],
      ['총칙·장','표제','과목','내용','목표','지도·취급','한자 배당표'][typ[i]]);
  }
  const children=ids.map(()=>[]),subs=ids.map(()=>[]),adj=ids.map(()=>[]), inTerms=ids.map(()=>[]);
  const groups=Object.fromEntries(D.meta.map(([k])=>[k,[]]));
  const all=[];
  const edgeKind={tree:0,mention:1,cite:1,order:1,parallel:1,analogy:1,develop:1,developText:1,topic:2,trail:2,word:3};
  const relNames={tree:['目次','목차'],cite:['参照','참조'],develop:['基礎から発展','기초에서 발전'],developText:['分野の展開','분야 전개'],order:['履修順の原則','원칙적 이수 순서'],parallel:['並行履修可','병행 이수 가능'],mention:['関連の記述','관련 언급'],analogy:['準拠する科目','준거 과목'],trail:['問いでつなぐ','탐구 경로'],topic:['関連テーマ','연결 주제'],word:['共通語の候補','공통어 후보']};
  const kind=k=>choose(relNames[k]);
  const scopeNames=[['すべて','전체'],['科目内','과목 안'],['同教科の別科目等','같은 교과 내 다른 과목 등'],['他教科','타 교과'],['校種間','학교급 간'],['総則・章','총칙·장']];
  function scope(a,b){
    if(!isMain(areas[a])||!isMain(areas[b]))return 5;
    if(stage[a]!==stage[b])return 4;
    if(areas[a]!==areas[b])return 3;
    if(U[a]!==U[b])return 2;
    return 1;
  }
  function add(a,b,k,n) {
    const e={a,b,k,n,g:edgeKind[k],s:scope(a,b)};
    adj[a].push(e);adj[b].push(e);all.push(e);
  }
  const other=(e,i)=>i===e.a?e.b:e.a;
  for(const i of ids){
    groups[areas[i]].push(i);
    if(P[i]!==-1){children[P[i]].push(i);add(P[i],i,'tree',edited.has(i)?1:0)}
    if(i===U[i]&&i!==rt[i])subs[rt[i]].push(i);
  }
  for(const [a,b,k,n] of D.edges)add(a,b,k,n);
  const baseLength=all.length;
  // Retain original parent-child chains for every content and course section.
  const academic=new Uint8Array(N);
  for(let i=N-1;i>=0;i--){
    if(typ[i]===3||typ[i]===2||U[i]===i&&i!==rt[i])academic[i]=1;
    if(academic[i]&&P[i]>=0)academic[P[i]]=1;
  }
  D.terms.forEach(([j,k,list],q)=>{for(const i of list)inTerms[i].push(q)});
  const ordered=e=>e.g<2;
  const walkTerm=i=>D.terms[i][lang]||D.terms[i][0];
  let loaded=false;
  function buildWords(){
    if(loaded)return;
    const pairs=new Map();
    D.terms.forEach((t,q)=>{
      const v=t[2];
      for(let x=0;x<v.length;x++)for(let y=x+1;y<v.length;y++){
        const a=v[x],b=v[y],key=a*N+b;
        if(!pairs.has(key)){const keys=[q];pairs.set(key,keys);add(a,b,'word',keys)}
        else pairs.get(key).push(q);
      }
    });
    loaded=true;
    if(all.length!==D.info.withLex)throw Error('Index count mismatch');
  }
  function explanation(e) {
    if(e.k==='topic')return e.n.map(t=>choose(D.topics[t])).join(' · ');
    if(e.k==='trail')return e.n.map(t=>choose(D.paths[t])).join(' · ');
    if(e.k==='word')return e.n.map(walkTerm).join(' · ');
    if(e.k==='order'||e.k==='parallel'||e.k==='developText')return kind(e.k)+' · '+C[e.n];
    if(e.k==='develop')return L('解説を基にした接続','해설에 따른 연결')+' · JP-COS';
    if(e.k==='tree')return (e.n?L('目次の補正','목차 보정'):L('項目の包含','항목 포함'));
    return kind(e.k)+' · '+C[e.a];
  }
  function matches(e,cfg) {
    return cfg.sets[e.g] && (!cfg.scope || e.s===cfg.scope) && (cfg.full!==false || (academic[e.a]&&academic[e.b]));
  }
  const rank={order:0,parallel:1,developText:2,develop:3,trail:4,topic:5,mention:6,analogy:7,cite:8,tree:9,word:10};
  function direct(i,cfg){
    if(cfg.sets[3])buildWords();
    return adj[i].filter(e=>matches(e,cfg)).sort((e,f)=>rank[e.k]-rank[f.k]||other(e,i)-other(f,i));
  }
  function relation(a,b,via) {
    const es=adj[a].filter(e=>other(e,a)===b);
    return es.find(e=>e.k==='trail'&&e.n.includes(via))||es.find(e=>e.g===1)||es[0];
  }
  function path(a,b,cfg) {
    if(cfg.sets[3])buildWords();
    if(a===b)return {list:[a],edges:[]};
    const prev=new Array(N), seen=new Uint8Array(N),q=[a];seen[a]=1;
    for(let h=0;h<q.length;h++){
      const i=q[h];
      for(const e of adj[i]){
        if(!matches(e,cfg))continue;
        const v=other(e,i);
        if(seen[v]||(!isMain(areas[v])&&v!==b))continue;
        prev[v]=e;seen[v]=1;
        if(v===b){
          const list=[b], edges=[];
          for(let z=b;z!==a;){const r=prev[z];edges.unshift(r);z=other(r,z);list.unshift(z)}
          return {list,edges};
        }
        q.push(v);
      }
    }
    return null;
  }
  const trail=i=>{const list=D.paths[i][4];return {list,edges:list.slice(1).map((v,p)=>relation(list[p],v,i)),index:i}};
  const descendants=i=>{const a=[i];for(let k=0;k<a.length;k++)a.push(...children[a[k]]);return a};
  const parents=i=>{const a=[];while(P[i]>=0){i=P[i];a.unshift(i)}return a};
  const asText=s=>String(s??'').normalize('NFKC').toLowerCase().replace(/[\s・．.･·、,「」‐–−−ー()（）]/g,'');
  const searchIndex=ids.map(i=>asText(D.texts[i]+' '+(names[i]||[]).join(' ')));
  const aliases={'도형':'図形','과제':'課題','통계':'統計','함수':'関数','벡터':'ベクトル','수열':'数列','연립방정식':'連立方程式','방정식':'方程式','미분':'微分','적분':'積分','물리':'物理','화학':'化学','확률':'確率','빛의반사':'光の反射','센서':'センサ','인공지능':'人工知能','경제학':'経済','간호':'看護','화음':'和音','속도':'速度','빠르기':'速さ','속력':'速さ','sec':'秒','속력과운동':'速さ','속력의의미':'単位量当たり','과학':'理科','빛':'光','전기':'電気','에너지':'エネルギー','계산':'計算','교통':'交通','지리':'地理','미적분':'微分','문학':'文学','역사':'歴史','지구':'地球','자연':'自然','문화':'文化','미술':'美術','경제':'経済','경영':'経営','환경':'環境','생물':'生物','삼각형':'三角形','소리':'音','행렬':'行列','가족':'家族','한자':'漢字','이차함수':'二次関数','평면':'平面','music':'音楽','ai':'人工知能','상관':'相関','영어':'英語','물리학':'物理','과학탐구':'理数探究','기하':'図形','윤리':'倫理','컴퓨터':'コンピュータ','지도':'地図','생명':'生命','데이터':'データ','코딩':'プログラミング','프로그래밍':'プログラミング','기후':'気候','건강':'健康','정보':'情報','수학':'数学','영양':'栄養','속도와가속도':'加速度'};
  const dict=new Map();
  for(const [ja,ko] of D.terms)if(ko){const s=asText(ko);if(!dict.has(s))dict.set(s,[]);dict.get(s).push(asText(ja))}
  for(const [ko,ja] of Object.entries(aliases))dict.set(ko,[...(dict.get(ko)||[]),asText(ja)]);
  const hJa={},hKo={};
  for(const [k,i] of D.meta){lang=0;hJa[k]=asText(area(i));lang=1;hKo[k]=asText(area(i))}
  lang=0;
  function search(q,filter={}) {
    const q0=q.trim(), exact=idOf.get(q0);
    if(exact!==undefined&&!Object.values(filter).some(v=>v!==-1&&v!==''))return [exact];
    const words=q0.split(/\s+/).filter(Boolean).map(w=>[asText(w),...(dict.get(asText(w))||[])]);
    const results=[], whole=asText(q0);
    for(const i of ids){
      if(filter.stage!==undefined&&filter.stage!==-1&&stage[i]!==filter.stage)continue;
      if(filter.area&&areas[i]!==filter.area)continue;
      if(filter.unit!==undefined&&filter.unit>=0&&U[i]!==filter.unit)continue;
      if(filter.type!==undefined&&filter.type!==-1&&typ[i]!==filter.type)continue;
      if(filter.grade&&!band(i).includes(filter.grade)&&!(band(i)==='3–6'&&'3456'.includes(filter.grade)))continue;
      if(exact!==undefined){if(i===exact)results.push([i,1000]);continue}
      if(!words.length){results.push([i,0]);continue}
      if(names[i]&&names[i].some(t=>asText(t)===whole)){results.push([i,1000]);continue}
      let score=0;
      for(const keys of words){
        let v=0;
        for(const key of keys){
          const s=searchIndex[i];
          if(s===key)v=Math.max(v,95);
          if(C[i].startsWith(q0))v=Math.max(v,85);
          if(names[i]&&names[i].some(t=>asText(t)===key))v=Math.max(v,100);
          if(hJa[areas[i]]===key||hKo[areas[i]]===key)v=Math.max(v,i===rt[i]?102:5);
          if(s.includes(key))v=Math.max(v,(s.startsWith(key)?56:42)+(typ[i]===3?16:0)+(names[i]?11:0));
          if(i!==U[i]&&searchIndex[U[i]].includes(key))v=Math.max(v,9);
          if((hJa[areas[i]].includes(key)||hKo[areas[i]].includes(key))&&i===rt[i])v=Math.max(v,68);
        }
        if(!v){score=-1;break}
        score+=v;
      }
      if(score>=0)results.push([i,score]);
    }
    results.sort((a,b)=>b[1]-a[1]||a[0]-b[0]);
    return results.map(r=>r[0]);
  }
  const mains=Object.keys(hub).filter(isMain).map(k=>hub[k]);
  const disp=i=>i===rt[i]?area(i,true):title(i);
  return {D,N,ids,C,U,P,typ,raw,academic,stage,areas,idOf,hub,rt,family,families,children,subs,adj,groups,all,baseLength,scope,scopeNames,inTerms,st,abbr,level,grade,gradeLong,band,area,short,title,sub,place,no,cat,kind,L,choose,other,ordered,walkTerm,buildWords,explanation,matches,direct,relation,path,trail,descendants,parents,search,mains,disp,isMain, get lang(){return lang},set lang(v){lang=v}};
}
if(typeof module!=="undefined" && module.exports) module.exports=network;
