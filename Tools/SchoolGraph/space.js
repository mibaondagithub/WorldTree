// Shared world coordinates for the interactive map, print projection and exported vertices.
function schoolLayout(G,level,including,p,tags){
  const {hub,areas,groups,typ,stage}=G;
  const TAU=2*Math.PI,clamp=(x,a,b)=>Math.max(a,Math.min(b,x));
  const hg=k=>hub['8'+k];
  const layers=[
    ['HL8N','1956F2','M7GK'],
    ['H8N','1A56C2','MGK'],
    ['dbZTP','1HB5J6Q','3cIXWYF','4aMGNRU']
  ];
  // Interleave technical and general areas. Avoid duplicating an item if a row is edited.
  const vertical=[-226,-12,248], rings=[122,111,234];
  const areasByStage=[0,1,2].map(s=>Object.keys(hub).filter(k=>Number(k[1])===s+2));
  for(let s=0;s<3;s++){
    const chars=layers[s].join('');
    if(new Set(chars).size!==chars.length||areasByStage[s].some(k=>G.isMain(k)&&!chars.includes(k[2])))throw Error('Area layout '+s);
  }
  const visible=[], planes=[],stamps=[], spans=[];
  const solo=level>=0;
  for(let s=0;s<3;s++){
    if(solo&&level!==s)continue;
    const y=solo?0:vertical[s],layout=layers[s],extent=rings[s]*(solo?(s===2?1.78:2.45):1);
    const viewR=s===2?475:446;
    planes.push({s,y,extent:extent*1.31,rx:viewR,solo});
    for(let r=0;r<layout.length;r++){
      const col=layout[r], nz=(r/(layout.length-1)-.5)*2;
      const ex=(s===2?[265,368,389,340][r]:[228,357,227][r])*(solo?1.055:1);
      for(let j=0;j<col.length;j++){
        const i=hg((s+2)+col[j]),f=2*j/(col.length-1)-1;
        const x=ex*f+(r%2?-3:3), z=extent*nz*(1-.12*f*f)+(s===2&&r===2?8:0);
        stamps.push([i,x,y,z]);
      }
    }
    const misc=areasByStage[s].filter(k=>!G.isMain(k));
    if(!including){for(const k of misc)if(G.academic[hub[k]])stamps.push([hub[k],s===2?414:398,y,extent*(k[2]==='n'?-.43:.46)]);continue}
    misc.forEach((k,j)=>stamps.push([hub[k],(j===0?-1:1)*(s===2?414:398),y,extent*(j===0?-.42:j===1?-.43:.46)]));
  }
  for(const [i,x,y,z] of stamps){
    p(i,x,y,z);tags[i]=G.isMain(areas[i])?3:2;
    const members=groups[areas[i]];
    const scale=clamp(10+Math.sqrt(members.length)*.86,14,34)*(solo?1.5:1);
    const spin=i*.781;
    const li=members.filter(v=>including||G.academic[v]);
    if(!li.length)continue;
    for(let j=0;j<li.length;j++){
      const v=li[j];visible.push(v);
      if(v===i)continue;
      const k=(j+.25)/li.length,theta=TAU*k+spin;
      const r=scale*(.30+.74*Math.sqrt(((j*97)%223)/223));
      const h=(stage[i]===2?0.83:1)*Math.sin(2*theta+.22)*r*.50;
      const slope=Math.sin(j*2.399963)*r*.34;
      const dist=typ[v]===2?1.12:1;
      p(v,x+dist*r*Math.cos(theta),y+h+slope,z+r*Math.sin(theta)*1.25);
      if(typ[v]===2){tags[v]=1}
    }
    spans.push([i,scale]);
  }
  return {nodes:visible,planes,spans,top:stamps.map(n=>n[0]),center:-1,solo};
}
// Real 3D world coordinates, pinhole camera, CPU projection and depth-aware picking.
// Geometry is generated from the hierarchy and is independent of screen rotation.
function graphSpace(canvas,G,opts={}){
  const ctx=canvas.getContext('2d',{alpha:true});
  const {N,C,U,P,ids,D,groups,hub,areas,rt,stage,family,children,typ,short,title,area,L,st,abbr}=G;
  const small=!!opts.mini, PI=Math.PI, TAU=2*PI, clamp=(x,a,b)=>Math.max(a,Math.min(b,x));
  let width=0,height=0,dpr=1,pal,lights,queued=0,scene,hover=-1,drag=false,moving=false;
  let hit=[],boxes=[],mainMarks=[],lastStats={},highlight=-1;
  const points=new Float32Array(N*3),proj=new Float32Array(N*3),tags=new Uint8Array(N),spaceBody=new Uint8Array(N);
  const view={yaw:0,pitch:.335,zoom:1,px:0,py:0};
  const worldRadius=2400;
  const p=(id,x,y,z)=>{let k=id*3;points[k]=x;points[k+1]=y;points[k+2]=z};
  function createColors(){
    // Resolve host tokens (including OKLCH and color-mix) inside the live theme.
    const test=document.createElement('span');
    test.hidden=true;canvas.parentElement.append(test);
    function resolve(token,opacity=1,blend='--background'){
      test.style.color=opacity===1?'var('+token+')':'color-mix(in srgb,var('+token+') '+(opacity*100)+'%,var('+blend+'))';
      return getComputedStyle(test).color;
    }
    pal=Array.from({length:6},(_,i)=>resolve('--viz-series-'+(i+1)));
    pal.push(resolve('--foreground',.72));
    lights={fg:resolve('--foreground'),bg:resolve('--background'),muted:resolve('--muted-foreground'),
      line:resolve('--foreground',.24),halo:resolve('--foreground',.07),focus:resolve(small?'--primary':'--path'),arrow:resolve('--viz-series-1')};
    test.remove();
  }
  function edgesWithin(allowed,cfg){
    if(cfg.sets[3])G.buildWords();
    const list=[];
    const end=cfg.sets[3]?G.all.length:G.baseLength;
    for(let j=0;j<end;j++){
      const e=G.all[j];
      if(G.matches(e,cfg)&&allowed[e.a]&&allowed[e.b])list.push(e);
    }
    return list;
  }
  function layoutFocus(center,cfg,include){
    const body=G.descendants(center).filter(i=>include||i===center||G.academic[i]),members=new Set(body);
    for(const i of body)spaceBody[i]=1;
    const affected=new Map();
    const anchored=new Set([center]);
    for(const i of body){
      for(const e of G.adj[i]){
        if(!G.matches(e,cfg))continue;
        const j=G.other(e,i);
        if(!spaceBody[j]&&(e.g!==3||i===center||body.length<72)){
          members.add(j);
          if(!affected.has(j))affected.set(j,0);
          affected.set(j,affected.get(j)+(i===center?100:1));
          if(i===center)anchored.add(j);
        }
      }
    }
    const focus=[];
    const stack=[center];
    const sizes=new Map();
    // Assign polar sectors in preorder. Height also distinguishes depth in the document.
    for(let k=body.length-1;k>=0;k--){
      const i=body[k];sizes.set(i,Math.max(1,children[i].reduce((s,b)=>s+(sizes.get(b)||0),0)));
    }
    const hCourse=rt[center]===center&&G.subs[center].length>0;
    function sector(i,a,b,d,semantic){
      const kids=children[i].filter(k=>spaceBody[k]);if(!kids.length)return;
      const w=kids.map(k=>Math.pow(sizes.get(k),.64)+1.4),total=w.reduce((a,b)=>a+b,0);
      let x=a;
      for(let j=0;j<kids.length;j++){
        const v=kids[j],span=(b-a)*w[j]/total,ang=x+span*.5;
        const major=v===U[v]&&v!==rt[v],heading=/^(?:目標|内容|各科目|指導計画|各学年|各分野|各活動)/.test(G.raw[v]);
        const header=heading&&(d<3||span>.14);
        let radius=52+Math.min(d,7)*30;
        if(kids.length===1&&d===1)radius=93;
        if(hCourse&&major)radius=150+15*Math.sin(j*.71);
        if(hCourse&&d>2)radius+=38;
        const rescale=affected.size>4?.92:1.22;
        radius*=rescale;
        p(v,Math.cos(ang)*radius*1.22,Math.sin(ang)*radius*.87,(d-2.4)*36+Math.sin(ang*2)*44);
        if(major||d===1||d===2&&(!hCourse||children[i].length<18)||d===3&&semantic<2||kids.length<10&&d<4&&!heading)tags[v]=major?3:2;
        else if(header||d<5)tags[v]=1;
        if(d===1||major)focus.push(v);
        sector(v,x,x+span,d+1,semantic+(heading?0:1));x+=span;
      }
    }
    sector(center,-PI*.23,TAU-PI*.23,1,0);
    p(center,0,0,10);tags[center]=5;
    const ext=[...affected.keys()].sort((a,b)=>Number(anchored.has(b))-Number(anchored.has(a))||rt[a]-rt[b]||a-b);
    const single=body.length<2;
    ext.forEach((j,h)=>{
      const ring=ext.length>45?Math.ceil(ext.length/50):1;
      const angle=(h%Math.ceil(ext.length/ring)+.34)*TAU/Math.ceil(ext.length/ring)+.39*Math.floor(h/Math.ceil(ext.length/ring));
      const size=single?Math.min(285,175+ext.length*3.3):319;
      const f=(single?1:.94)+(ring===1?0:.13*Math.sin(1.67*h));
      p(j,size*f*Math.cos(angle)*1.21,size*f*Math.sin(angle)*.86,80*(stage[j]-stage[center])+68*Math.sin(h*2.399));
      tags[j]=anchored.has(j)||single?3:2;
    });
    const nodes=[...members];
    return {nodes,center,top:[center,...focus,...ext],external:ext.length,planes:[],spans:[],solo:false};
  }
  // Project the induced subgraph of the current index result without creating
  // extra relationships. Its vertices retain the curriculum's school levels.
  function layoutSelection(list,cfg){
    const nodes=list.filter(i=>cfg.full||G.academic[i]).sort((a,b)=>a-b);
    const planes=[], levels=[0,1,2].filter(s=>nodes.some(i=>stage[i]===s));
    const solo=levels.length===1;
    const top=[];
    for(const s of levels){
      const ids=nodes.filter(i=>stage[i]===s), n=ids.length;
      const y=solo?0:levels.length===3?(s-1)*232:levels[0]===s?-160:160;
      const radius=solo?302:levels.length===2?228:175;
      planes.push({s,y,extent:radius,rx:433,solo,n});
      const rowCount=Math.max(1,Math.floor(Math.sqrt(n/(solo?2:3)))), group=Math.ceil(n/rowCount);
      for(let k=0;k<n;k++){
        const i=ids[k], row=Math.floor(k/group), ix=k%group;
        const columns=Math.min(group,n-row*group);
        const a=(ix-(columns-1)/2)*Math.min(2/Math.max(1,columns-1),.83);
        const b=(row-(rowCount-1)/2)*Math.min(2/Math.max(1,rowCount-1),1.32);
        const x=a*378*(1-.18*b*b), z=radius*(b*.76+.06*Math.cos(k*1.8));
        p(i,x,y+Math.sin(k*1.618)*Math.min(n,25),z);
        tags[i]=n<90||G.rt[i]===i||U[i]===i?3:(n<=275||k%Math.ceil(n/135)===0?2:1);
        if(tags[i]===3)top.push(i);
      }
    }
    return {nodes,top,center:-1,planes,spans:[],solo,selection:true}
  }
  function layoutWalk(w,cfg){
    const nodes=[],core=new Set(w.list), rels=[], seen=new Set(w.list);
    const n=w.list.length;
    const mobile=width<550;
    w.list.forEach((i,k)=>{
      const u=n===1?.5:k/(n-1);
      const x=mobile?Math.sin(u*PI*2+.1)*86:372*(2*u-1);
      const y=mobile?(u-.5)*478:187*(2*u-1)+51*Math.sin(u*PI*1.9);
      const z=mobile?74*Math.cos(k*1.2):-187*Math.sin(u*2*PI+.66);
      p(i,x,y,z);nodes.push(i);tags[i]=5;spaceBody[i]=1;
      const v=G.direct(i,cfg).filter(e=>e.g!==3);
      for(let t=0;t<v.length;t++){
        const e=v[t],b=G.other(e,i);
        if(seen.has(b))continue;
        seen.add(b);nodes.push(b);
        const theta=t*2.399+.38*k;
        const r=37+17*Math.sqrt(t%11);
        p(b,x+r*Math.cos(theta),y+.8*r*Math.sin(theta),z+44*Math.sin(2.3*theta));tags[b]=1;
        rels.push(e);
      }
    });
    return {nodes,top:w.list,center:-1,planes:[],spans:[],walk:w,related:rels};
  }
  function setup(mode,cfg,reset=true){
    if(cfg.sets[3])G.buildWords();
    tags.fill(0);spaceBody.fill(0);hover=-1;
    let q=mode.type==='selection'?layoutSelection(mode.results,cfg):mode.type==='map'?schoolLayout(G,mode.level??-1,cfg.full,p,tags):mode.type==='walk'?layoutWalk(mode.walk,cfg):layoutFocus(mode.id,cfg,cfg.full);
    const allowed=new Uint8Array(N);
    for(const i of q.nodes)allowed[i]=1;
    const edges=q.walk?[...q.walk.edges,...q.related]:edgesWithin(allowed,cfg);
    const bins=[[],[],[],[],[]],links=[],groups=new Map(),touched=new Uint8Array(N);
    for(const e of edges){
      touched[e.a]=touched[e.b]=1;
      if(q.walk&&spaceBody[e.a]&&spaceBody[e.b])continue;
      if(mode.type==='map'&&rt[e.a]!==rt[e.b]){
        if(e.g===0){bins[0].push(e);continue}
        const a=Math.min(rt[e.a],rt[e.b]),b=Math.max(rt[e.a],rt[e.b]);
        const key=a*N+b;
        if(!groups.has(key))groups.set(key,{a,b,count:0,g:e.g,order:0});
        const x=groups.get(key);
        x.count++;if(e.g===1||x.g===3)x.g=e.g;
        if(G.ordered(e))x.order+=(e.a===a||rt[e.a]===a)?1:-1;
      }else if(q.center>=0&&(e.a===q.center||e.b===q.center)){links.push(e)}
      else bins[e.g].push(e);
    }
    if(q.center>=0&&(cfg.scope||!cfg.sets[0])){
      q.nodes=q.nodes.filter(i=>i===q.center||touched[i]);
      for(const i of q.nodes)if(i!==q.center&&touched[i]&&tags[i]<2)tags[i]=2;
    }
    q.nodes.sort((a,b)=>tags[b]-tags[a]||a-b);
    const paint=Array.from({length:7},()=>[]);
    q.nodes.forEach(i=>paint[family[i]].push(i));
    scene={...q,mode,cfg,edges,bins,links,groups:[...groups.values()],paint,allowed,touched};
    if(reset)home(false);
    request();
    return {nodes:q.nodes.length,edges:edges.length,groups:groups.size,external:q.external||0,walk:!!q.walk};
  }
  function home(draw=true){
    Object.assign(view,{yaw:0,pitch:scene?.walk ? .17 : scene?.center>=0 ? .13 : scene?.solo ? .63 : .435,zoom:1,px:0,py:0});
    if(draw)request();
  }

  function render(){
    queued=0;
    if(!scene||!width||!height)return;
    const Q=scene,{yaw,pitch,zoom,px,py}=view, local=Q.center>=0, walk=!!Q.walk;
    const map=!local&&!walk;
    const minside=Math.min(width,height);
    const smallW=width<550;
    const ca=Math.cos(yaw),sa=Math.sin(yaw),cp=Math.cos(pitch),sp=Math.sin(pitch);
    const W=map?1070:walk&&smallW?420:1020,H=map?(Q.solo?636:705):walk&&smallW?710:local?714:625;
    const sy=Math.min(height/H,width/W*(smallW?2.63:1.68))*zoom;
    const sx=Math.min(width/W,height/H*1.46)*zoom;
    const baseX=width*(map&&!smallW?.528:.5)+px,baseY=height*(map&&!Q.solo?.535:.5)+py;
    function project(x,y,z){
      const a=x*ca+z*sa,b=z*ca-x*sa,depth=b*cp+y*sp,f=worldRadius/(worldRadius-depth);
      return [baseX+a*f*sx,baseY+(b*sp-y*cp)*f*sy,depth];
    }
    const v=proj;
    for(const i of Q.nodes){
      let k=i*3, x=points[k],y=points[k+1],z=points[k+2];
      const a=x*ca+z*sa,b=z*ca-x*sa,depth=b*cp+y*sp,f=worldRadius/(worldRadius-depth);
      v[k]=baseX+a*f*sx;v[k+1]=baseY+(b*sp-y*cp)*f*sy;v[k+2]=depth;
    }
    ctx.setTransform(dpr,0,0,dpr,0,0);ctx.clearRect(0,0,width,height);
    ctx.lineCap='round';ctx.lineJoin='round';ctx.textAlign='center';ctx.textBaseline='middle';
    const stroke=(color,w,a,dash=[])=>{ctx.strokeStyle=color;ctx.lineWidth=w;ctx.globalAlpha=a;ctx.setLineDash(dash);ctx.stroke();ctx.setLineDash([]);ctx.globalAlpha=1};
    function dot(x,y,r,c,alpha=1){
      ctx.beginPath();ctx.arc(x,y,r,0,TAU);ctx.fillStyle=c;ctx.globalAlpha=alpha;ctx.fill();ctx.globalAlpha=1;
    }
    function ring(x,y,r,c,w,a=1){
      ctx.beginPath();ctx.arc(x,y,r,0,TAU);stroke(c,w,a);
    }
    function rect(x,y,w,h,r){
      ctx.beginPath();
      if(ctx.roundRect)ctx.roundRect(x,y,w,h,r);
      else ctx.rect(x,y,w,h);
    }
    function ring3(rx,ry,z,y,plane,soft,alpha,weight,dots=[]){
      ctx.beginPath();
      for(let k=0;k<=100;k++){
        const t=k*TAU/100;
        const b=plane?project(rx*Math.cos(t),y,z+ry*Math.sin(t)):project(rx*Math.cos(t),y+ry*Math.sin(t),z);
        if(k===0)ctx.moveTo(b[0],b[1]);else ctx.lineTo(b[0],b[1]);
      }
      ctx.closePath();
      if(soft){ctx.globalAlpha=small?.042:.032;ctx.fillStyle=soft;ctx.fill();ctx.globalAlpha=1}
      stroke(lights.fg,weight,alpha,dots);
    }
    function line(x,y,x2,y2,color,w,alpha,dash=[]){
      ctx.beginPath();ctx.moveTo(x,y);ctx.lineTo(x2,y2);stroke(color,w,alpha,dash);
    }
    function out(i,margin=20){return v[3*i]<-margin||v[3*i]>width+margin||v[3*i+1]<-margin||v[3*i+1]>height+margin}
    const centered=hover>=0?hover:highlight>=0?highlight:local?Q.center:-1;
    const activeArea=map&&!Q.selection&&centered>=0?rt[centered]:-1;
    const near=new Set([centered,activeArea]);
    if(centered>=0){
      if(map)for(const a of Q.groups){if(a.a===activeArea||a.b===activeArea){near.add(a.a);near.add(a.b)}}
      for(const e of G.adj[centered])if(G.matches(e,Q.cfg))near.add(G.other(e,centered))
    }
    hit=[];boxes=[];mainMarks=[];
    if(map){
      for(const pl of Q.planes){
        ring3(pl.rx,pl.extent,0,pl.y,true,pal[pl.s],small?.26:.18,.82);
        ring3(pl.rx*.84,pl.extent*.79,0,pl.y,true,null,.105,.63,[2,5]);
        for(let k=0;k<3;k++){
          const z=(k-1)*pl.extent*.5;
          const a=project(-pl.rx*.75,pl.y,z),b=project(pl.rx*.75,pl.y,z);
          line(a[0],a[1],b[0],b[1],lights.fg,.55,.065,[2,4]);
        }
      }
    }else if(local){
      ring3(402,282,0,0,false,null,.18,.7,[3,6]);
      ring3(204,142,6,0,false,pal[family[Q.center]],.11,.6);
    }
    // A bundled edge is a projection of all of its matched row-level edges.
    function bundle(n,em){
      const {a,b,g,count}=n;
      const x=v[a*3],y=v[a*3+1],x1=v[b*3],y1=v[b*3+1];
      const alt=stage[a]!==stage[b], color=em?pal[family[a===activeArea?b:a]]:g===3?lights.muted:g===1?lights.arrow:pal[family[b]];
      let alpha=em?.74:activeArea>=0?.028:g===3?.047:(small?.30:.23);
      ctx.beginPath();ctx.moveTo(x,y);
      if(alt){
        const mid=(y+y1)*.5,dx=(x1-x)*.075;
        ctx.bezierCurveTo(x+dx,mid,x1-dx,mid,x1,y1);
      }else{
        const bend=clamp(Math.abs(x1-x)*.115,10,64)*((a*5+b)%2?1:-1);
        ctx.quadraticCurveTo((x+x1)/2,(y+y1)/2+bend,x1,y1);
      }
      stroke(color,(em?1.25:.69)+Math.min(em?1.6:.85,Math.log(1+count)*.14),alpha,g===3?[1,4]:g===2&&!alt?[4,3]:[]);
    }
    if(map)for(const n of Q.groups)if(n.a!==activeArea&&n.b!==activeArea)bundle(n,false);
    for(let g=0;g<Q.bins.length;g++){
      const bucket=Q.bins[g];
      if(bucket.length===0)continue;
      if(g===3&&moving&&bucket.length>20000)continue;
      ctx.beginPath();
      for(let j=0;j<bucket.length;j++){
        const a=bucket[j].a*3,b=bucket[j].b*3;
        ctx.moveTo(v[a],v[a+1]);ctx.lineTo(v[b],v[b+1]);
      }
      const dense=bucket.length>1100;
      const ink=g===0?lights.fg:g===1?pal[0]:g===2?(small?pal[1]:lights.focus):lights.muted;
      let alpha=map?(g===0?.089:.135):dense?.104:walk?.30:g===0?.24:g===3?.145:.39;
      if(activeArea>=0)alpha*=.65;
      stroke(ink,map?.44:g===0?.83:.95,alpha,g===2&&bucket.length<360?[4,3]:[]);
    }
    function arrow(e,em=false,walkEdge=false){
      const a=3*e.a,b=3*e.b;
      const x=v[a],y=v[a+1],x1=v[b],y1=v[b+1];
      const color=walkEdge?lights.focus:em?pal[family[e.a===centered?e.b:e.a]]:e.g===1?pal[0]:e.g===2?pal[1]:lights.muted;
      const len=Math.hypot(x1-x,y1-y);
      const use=walkEdge?(!Q.walk.edgeOnly||G.ordered(e)):e.g<2;
      line(x,y,x1,y1,color,walkEdge?2.9:em?1.5:1,walkEdge?1:em?.85:.52,e.g===3?[1,4]:e.g===2&&!walkEdge?[5,4]:[]);
      if(use&&len>=25){
        const dx=(x1-x)/len,dy=(y1-y)/len,d=walkEdge?Math.max(18,len*.39):Math.max(10,len*.22),r=walkEdge?7:5;
        const ax=x1-dx*d,ay=y1-dy*d;
        ctx.beginPath();ctx.moveTo(ax-r*dx-r*.56*dy,ay-r*dy+r*.56*dx);
        ctx.lineTo(ax,ay);ctx.lineTo(ax-r*dx+r*.56*dy,ay-r*dy-r*.56*dx);stroke(color,walkEdge?2:1.1,walkEdge?1:.68);
      }
    }
    for(const e of Q.links)arrow(e,centered!==Q.center&&(e.a===centered||e.b===centered));
    if(map&&activeArea>=0)for(const n of Q.groups)if(n.a===activeArea||n.b===activeArea)bundle(n,true);
    if(walk)Q.walk.edges.forEach((e,t)=>arrow({...e,a:Q.walk.list[t],b:Q.walk.list[t+1]},true,true));
    if((!map||Q.selection)&&centered>=0&&centered!==Q.center)for(const e of G.adj[centered]){
      if(G.matches(e,Q.cfg)&&Q.allowed[e.a]&&Q.allowed[e.b]&&!walk)arrow(e,true);
    }
    for(let f=0;f<7;f++){
      ctx.fillStyle=pal[f];
      for(const i of Q.paint[f]){
        if(tags[i]>1||i===centered||out(i,5))continue;
        let k=i*3, dim=activeArea>=0&&!near.has(rt[i]);
        let depth=worldRadius/(worldRadius-v[k+2]);
        const size=clamp((map?(tags[i]?2.8:1.35):tags[i]?3.4:2)*Math.sqrt(zoom)*depth,.8,6.3);
        const mute=map&&[0,4,5,6].includes(typ[i]);
        ctx.globalAlpha=dim?.1:!Q.touched[i]&&Q.cfg.scope?.13:mute?.31:tags[i]?.82:.56;
        ctx.fillRect(v[k]-size/2,v[k+1]-size/2,size,size);
      }
    }
    ctx.globalAlpha=1;
    const list=Q.nodes.filter(i=>!out(i)&&(tags[i]>=2||i===centered||zoom>1.9&&tags[i]===1||zoom>3.8));
    const titleSize=small?12:smallW?12:width>1020?13:12, labelH=titleSize+8;
    const font=(size,b=500)=>b+' '+size+'px '+(opts.font||'system-ui, sans-serif');
    const dotRad=i=>i===Q.center?9:tags[i]===5?10:tags[i]===3?map?clamp((small?3.8:4.3)*Math.sqrt(zoom),3.6,8.2):5.2:tags[i]===2?3.25:2;
    const block=(x,y,w,h,i,pad=2)=>boxes.push([x-pad,y-pad,x+w+pad,y+h+pad,i]);
    const ok=(x,y,w,h,i)=>x>=3&&x+w<width-3&&y>=2&&y+h<height-3&&!boxes.some(q=>q[4]!==i&&x<q[2]&&x+w>q[0]&&y<q[3]&&y+h>q[1]);
    if(map&&zoom<1.48){
      const labelX=smallW?5:10;
      for(const pl of Q.planes){
        const py=project(0,pl.y,0)[1]-(pl.s===2&&!Q.solo?4:0);
        if(py<12||py>height-12)continue;
        const str=smallW?abbr(pl.s):st(pl.s);
        const y=py-(smallW?0:5);
        ctx.textAlign='left';ctx.font=font(smallW?12:13,650);
        const w=ctx.measureText(str).width+10;
        rect(labelX-3,y-13,w,smallW?25:39,5);ctx.fillStyle=lights.bg;ctx.globalAlpha=.80;ctx.fill();ctx.globalAlpha=1;
        ctx.fillStyle=lights.fg;ctx.fillText(str,labelX,y);
        if(!smallW){
          ctx.font=font(11,500);ctx.fillStyle=lights.muted;
          ctx.fillText(Q.selection?pl.n.toLocaleString()+L(' 件','건'):[14,12,26][pl.s]+L(' 領域','개 영역'),labelX,y+17)
        }
        block(labelX-3,y-12,w,smallW?24:38,-4);
      }
      ctx.textAlign='center';
    }
    list.sort((a,b)=>v[a*3+2]-v[b*3+2]);
    for(const i of list){
      const x=v[i*3],y=v[i*3+1],r=dotRad(i),hot=i===hover||i===highlight||i===Q.center, hi=!!(activeArea===i&&map)||hot;
      const color=(walk&&tags[i]===5)||hot?lights.focus:pal[family[i]];
      const muted=activeArea>=0&&!near.has(rt[i]);
      if(tags[i]>=3||hi){
        dot(x,y,r*2.6,color,muted?.035:hi?.22:.105);
        ring(x,y,r+2.7,color,.82,muted?.18:hi?.9:.45);
      }
      dot(x,y,r+1,lights.bg);
      dot(x,y,r,color,muted?.43:.98);
      if(hi)ring(x,y,r+6,color,1.3,.73);
      if(walk&&tags[i]===5){ctx.fillStyle=lights.bg;ctx.font=font(11,750);ctx.fillText(String(Q.walk.list.indexOf(i)+1),x,y+.4)}
      else if(tags[i]>=3&&r>=3.8)dot(x-r*.26,y-r*.32,r*.32,lights.bg,.66);
      if(tags[i]>=2||hi)block(x-r-1,y-r-1,r*2+2,r*2+2,i,1.2);
      hit.push([i,x,y,r,v[i*3+2]]);
    }
    let total=0;
    function priority(i){
      if(i===hover)return 103;if(i===Q.center)return 102;if(i===highlight)return 101;
      return tags[i]*11+(map&&near.has(i)?5:0)+(map&&G.isMain(areas[i])?1:0)+(typ[i]===3?.85:0)+(i%29)/38;
    }
    list.sort((a,b)=>priority(b)-priority(a));
    const budget=map?Math.max(20,(width*height/(small?4380:5500))):Math.max(13,width*height/11100);
    for(const i of list){
      const active=i===hover||i===Q.center||i===highlight;
      if(!active&&((tags[i]<2&&zoom<2)||total>budget||walk&&tags[i]!==5))continue;
      if(map&&!Q.selection&&tags[i]===2&&zoom<1.24&&!active)continue;
      if(smallW&&map&&!Q.selection&&!active&&zoom<1.1&&!Q.solo&&!['1','5','6','H','I','2','3','4','F','Q','M','7','C','8','G','B'].includes(areas[i][2]))continue;
      if(!active&&map&&smallW&&zoom<1.1&&tags[i]<3)continue;
      const x=v[i*3],y=v[i*3+1],r=dotRad(i), hot=active||walk&&tags[i]===5;
      const fs=hot?(small?12:smallW?13:14):titleSize;
      const text=Q.selection?G.grade(i)+' '+short(G.disp(i),smallW?7:hot?18:11):map&&i===rt[i]?area(i,true):short(G.disp(i),hot?(smallW?13:20):smallW?7:11);
      ctx.font=font(fs,hot?700:map?610:520);
      const tw=ctx.measureText(text).width,w=tw+(small?7:10),h=fs+7;
      const gap=r+(hot?6:3);
      const tries=[[x-w/2,y-gap-h],[x-w/2,y+gap],[x+gap,y-h/2],[x-gap-w,y-h/2],
        [x+gap,y-h-gap*.7],[x-w-gap,y-h-gap*.7],[x+gap,y+gap],[x-w-gap,y+gap]];
      if(hot||map)for(const j of [1.5,2.45,3.45])tries.push([x-w/2,y-gap-h*j],[x-w/2,y+gap+h*(j-1)]);
      let pos=tries.find(z=>ok(z[0],z[1],w,h,i));
      if(!pos&&active)pos=[clamp(x-w/2,3,width-w-4),clamp(y-gap-h,3,height-h-4)];
      if(!pos)continue;
      const [lx,ly]=pos;
      if(Math.hypot(x-lx-w*.5,y-ly-h*.5)>Math.max(24,w*.54)){
        line(x,y,lx+w*.5,ly+h*.5,pal[family[i]],.75,.62);
      }
      rect(lx,ly,w,h,small?3:4);
      ctx.fillStyle=lights.bg;ctx.globalAlpha=hot?.97:map?.84:.89;ctx.fill();
      ctx.fillStyle=hot&&!small?lights.focus:lights.fg;ctx.globalAlpha=map&&activeArea>=0&&!near.has(rt[i])?.58:1;
      ctx.fillText(text,lx+w/2,ly+h/2+.3);ctx.globalAlpha=1;
      block(lx,ly,w,h,i,1.3);mainMarks.push([i,lx,ly,w,h]);total++;
    }
    lastStats={labels:total,visible:Q.nodes.length,screen:Q.nodes.reduce((a,i)=>a+(!out(i,0)?1:0),0),edges:Q.edges.length,zoom,marks:mainMarks};
    if(opts.onDraw)opts.onDraw(lastStats);
  }

  function request(){if(!queued)queued=requestAnimationFrame(render)}
  function resize(){
    const r=canvas.getBoundingClientRect(),change=(width<550)!==(r.width<550);width=r.width;height=r.height;
    if(!width||!height)return;
    dpr=Math.min(2.5,window.devicePixelRatio||1);
    canvas.width=Math.round(width*dpr);canvas.height=Math.round(height*dpr);
    createColors();if(change&&scene?.walk){setup(scene.mode,scene.cfg,true)}request();
  }
  function locate(x,y,pad=0){
    for(let j=mainMarks.length-1;j>=0;j--){
      const [i,l,t,w,h]=mainMarks[j];
      if(x>=l-2&&x<=l+w+2&&y>=t-2&&y<=t+h+2)return i;
    }
    let best=-1,score=Infinity;
    for(const [i,xx,yy,r,d] of hit){
      const mag=Math.hypot(x-xx,y-yy);
      if(mag<=r+6+pad&&mag-r*.5-d*.0001<score){score=mag-r*.5-d*.0001;best=i}
    }
    if(best<0&&view.zoom>=1.55){
      for(const i of scene.nodes){
        const dist=(x-proj[3*i])**2+(y-proj[3*i+1])**2;
        if(dist<(5+pad)**2&&dist<score){score=dist;best=i}
      }
    }
    return best;
  }
  function rotate(da,db){
    view.yaw+=da;view.pitch=clamp(view.pitch+db,-1.39,1.42);request();
  }
  function zoomBy(f,x=width/2,y=height/2){
    const z=clamp(view.zoom*f,.45,24),a=z/view.zoom;
    const cx=width*(['map','selection'].includes(scene.mode.type)&&width>=550?.528:.5),cy=height*(['map','selection'].includes(scene.mode.type)&&!scene.solo?.535:.5);
    view.px=(x-cx)*(1-a)+view.px*a;view.py=(y-cy)*(1-a)+view.py*a;view.zoom=z;
    request();
  }
  const cursors=new Map();
  function xy(e){const rect=canvas.getBoundingClientRect();return [e.clientX-rect.left,e.clientY-rect.top]}
  function zoomPair(){
    if(cursors.size!==2)return null;
    const [[a,b],[x,y]]=[...cursors.values()];
    return [(a+x)/2,(b+y)/2,Math.max(1,Math.hypot(a-x,b-y))];
  }
  let down=null,previous=null,start=0,slide=false;
  canvas.addEventListener('pointerdown',e=>{
    if(!scene)return;
    e.preventDefault();
    try{canvas.setPointerCapture(e.pointerId)}catch(_){}
    const v=xy(e);cursors.set(e.pointerId,v);
    if(cursors.size===1){down=v;drag=false;start=performance.now();slide=e.shiftKey||e.button!==0||!!opts.pan?.()}
    if(cursors.size>1)drag=true;
    previous=zoomPair();hover=-1;
  });
  canvas.addEventListener('pointermove',e=>{
    if(!scene)return;
    const pos=xy(e),old=cursors.get(e.pointerId);
    if(!old){
      if(e.pointerType==='touch'||cursors.size)return;
      const next=locate(...pos);
      if(next!==hover){hover=next;request();opts.hover?.(hover,pos)}
      return;
    }
    cursors.set(e.pointerId,pos);
    if(!drag&&Math.hypot(pos[0]-down[0],pos[1]-down[1])<4)return;
    drag=moving=true;opts.hover?.(-1,pos);
    if(cursors.size===1){
      const a=pos[0]-old[0],b=pos[1]-old[1];
      if(slide){view.px+=a;view.py+=b;request()}
      else rotate(a*.0065,b*.005);
    }else{
      const nw=zoomPair();
      if(previous&&nw){zoomBy(nw[2]/previous[2],previous[0],previous[1]);view.px+=nw[0]-previous[0];view.py+=nw[1]-previous[1]}
      previous=nw;
    }
  });
  function finish(e,cancel){
    if(!cursors.has(e.pointerId))return;
    const pos=xy(e);cursors.delete(e.pointerId);previous=zoomPair();
    if(cursors.size===0){
      moving=false;
      if(!cancel&&!drag&&down&&Math.hypot(pos[0]-down[0],pos[1]-down[1])<7){
        const i=locate(...pos,e.pointerType==='touch'?10:1);
        hover=-1;
        if(i>=0)opts.pick?.(i);
      }
      drag=false;down=null;request();
    }
  }
  canvas.addEventListener('pointerup',e=>finish(e,false));
  canvas.addEventListener('pointercancel',e=>finish(e,true));
  canvas.addEventListener('lostpointercapture',e=>finish(e,true));
  canvas.addEventListener('pointerleave',()=>{hover=-1;opts.hover?.(-1,[]);request()});
  canvas.addEventListener('contextmenu',e=>e.preventDefault());
  canvas.addEventListener('wheel',e=>{
    if(!scene||small&&!e.ctrlKey&&!e.metaKey)return;
    e.preventDefault();zoomBy(Math.exp(-clamp(e.deltaY*(e.deltaMode===1?.024:.0014),-.54,.54)),...xy(e));
  },{passive:false});
  new ResizeObserver(resize).observe(canvas);
  resize();
  new MutationObserver(()=>{createColors();request()}).observe(document.documentElement,{attributes:true,attributeFilter:['class','data-theme','style']});
  return {setup,resize,home,rotate,zoomBy,request,stats:()=>lastStats,point:i=>Array.from(proj.slice(3*i,3*i+3)),world:i=>Array.from(points.slice(3*i,3*i+3)),mark(i){highlight=i;request()},get view(){return {...view}},restore(v){Object.assign(view,v);request()}};
}
if(typeof module!=="undefined" && module.exports) module.exports=schoolLayout;
