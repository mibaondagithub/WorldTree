async page=>{
 // Use browser decoders on every file. Mute only this isolated test tab's players.
 if(!/^(?:file:|http:\/\/127\.0\.0\.1:\d+\/)/.test(page.url()))throw Error("Use a local album");
 await page.reload();
 await page.setViewportSize({width:1194,height:834});
 const el=q=>page.locator(q);
 const ensure=(v,k)=>{if(!v)throw Error("Playback "+k)};
 const data=await page.evaluate(()=>{
  for(const player of document.querySelectorAll("video,audio"))player.muted=true;
  return JSON.parse(document.getElementById("records").textContent)
 });
 await page.waitForFunction(()=>{
  const track=document.getElementById("track"),art=document.querySelector("#musicView img");
  return track.readyState>=1&&track.duration>10&&track.paused&&art.complete&&art.naturalWidth>600;
 },undefined,{timeout:12000});
 const images=await page.evaluate(async()=>{
  const data=JSON.parse(document.getElementById("records").textContent);
  const urls=new Set([data.cover,data.hero,data.map,data.festival,...data.views,...data.gallery,
   ...data.book.fields.map(f=>f.routeView),...data.films.map(f=>f.poster)]);
  for(const src of urls){
   const img=new Image();img.src=src;await img.decode();if(img.naturalWidth<600)throw Error(src)
  }
  return urls.size
 });
 const preview=await page.evaluate(async()=>{
  const a=document.getElementById("tourFilm");
  if(!a||a.getAttribute("href")!=="Introduction.mp4")throw Error("Missing short preview");
  const v=document.createElement("video");v.muted=true;
  await new Promise((resolve,reject)=>{
   v.onloadeddata=resolve;v.onerror=()=>reject(Error("Preview cannot open"));v.src=a.href;
  });
  const size=[v.videoWidth,v.videoHeight,Math.round(v.duration)];
  await new Promise((resolve,reject)=>{
   v.onseeked=resolve;v.onerror=()=>reject(Error("Preview cannot seek"));v.currentTime=45;
  });
  v.removeAttribute("src");v.load();return size
 });
 ensure(preview.join(",")==="1600,900,90","preview");
 const tour=await page.evaluate(async()=>{
    for(const [id,hash] of [["walk","#field-1"],["walkJa","#field-1-ja"]]){
      if(document.getElementById(id).getAttribute("href")!=="WorldTree-0.2-Touch.html"+hash)throw Error("touch link")
    }
    const a=document.getElementById("repeat");
    if(!a)return null;
    const v=document.createElement("video");v.muted=true;
    await new Promise((ok,fail)=>{v.onloadeddata=ok;v.onerror=()=>fail(Error("additional clip"));v.src=a.href});
    const shape=[v.videoWidth,v.videoHeight,v.duration];v.removeAttribute("src");v.load();
    return shape
 });
 if(data.repeat)ensure(tour&&tour[0]===data.repeat.width&&tour[1]===data.repeat.height&&Math.abs(tour[2]-data.repeat.seconds)<.5,"restart video");
 const clips=[],songs=[];
 for(let i=0;i<data.films.length;i++){
  const f=data.films[i];
  await el("#films button").nth(i).click();
  await page.waitForFunction(src=>{const v=document.getElementById("movie");
   if(v.error)throw Error("video "+v.error.code);
   return v.getAttribute("src")===src&&v.readyState>=2&&!v.paused&&v.currentTime>0&&document.getElementById("track").paused
  },f.file,{timeout:8000});
  const target=Math.floor(f.points.length/2);
  ensure((await el("#timeline button").count())===f.points.length,f.file+" chapters");
  await el("#timeline button").nth(target).click();
  const delta=await el("#movie").evaluate((v,t)=>Math.abs(v.currentTime-t),f.points[target][0]);
  ensure(delta<3,f.file+" seek");clips.push(f.file)
 }
 for(let i=0;i<data.tracks.length;i++){
  const song=data.tracks[i][0];
  await el("#songs button").nth(i).click();
  await page.waitForFunction(key=>{const a=document.getElementById("track");
   if(a.error)throw Error("audio "+a.error.code);
   return a.getAttribute("src")==="Music/"+key+".wav"&&a.currentTime>0&&a.readyState>=2&&!a.paused&&document.getElementById("movie").paused
  },song,{timeout:6000});
  await el("#musicView img").evaluate(img=>img.decode());
  ensure((await el("#track").evaluate(t=>Number.isFinite(t.duration)&&t.duration>10)),song+" duration");
  songs.push(song)
 }
 await el("#track").evaluate(a=>a.pause());
 await page.reload();
 return {images,clips,songs,preview,tour}
}
