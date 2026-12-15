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
  songs.push(song)
 }
 await el("#track").evaluate(a=>a.pause());
 await page.reload();
 return {images,clips,songs,preview}
}
