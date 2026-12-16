async page=>{
 if(!/^http:\/\/127\.0\.0\.1:\d+\//.test(page.url())||!page.url().includes("WorldTree-0.2-Touch.html"))throw Error("Open the local picture guide");
 const errors=[],photos=[];
 page.on("pageerror",err=>errors.push(err.message.slice(0,90)));
 page.on("request",req=>{
  const u=new URL(req.url());
  if(!["data:","blob:"].includes(u.protocol)&&u.hostname!=="127.0.0.1")errors.push("External request")
 });
 const expect=(result,reason)=>{if(!result)throw Error("Picture guide "+reason)};
 const el=s=>page.locator(s),displayed=()=>el("#picture").getAttribute("data-photo");
 async function settled(){
   await page.evaluate(async()=>{await document.fonts.ready;await document.querySelector("#picture").decode();await new Promise(ok=>requestAnimationFrame(()=>requestAnimationFrame(ok)))});
 }
 async function capture(name,w,h){
   await page.setViewportSize({width:w,height:h});
   await page.evaluate(()=>scrollTo(0,0));await settled();
   await page.screenshot({path:"study-"+name+".png",animations:"disabled",fullPage:true});photos.push(name);
 }
 await page.goto(page.url().split("#")[0]+"#field-1");
 await page.reload();await settled();
 await capture("field",1280,834);
 await capture("field-phone",390,844);
 expect(await displayed()==="journey/01-title","first photo");
 await el("#hot").click();expect(await displayed()==="journey/02-saved-only","mark");
 await el("#prev").click();await el("#toggle").click();
 expect(!await el("#hot").isVisible(),"hide location");
 await el("#toggle").click();expect(await el("#hot").isVisible(),"show location");
 await el("#zoom").click();await el("#enlarged").evaluate(e=>e.decode());
 expect(await el("#viewer").isVisible(),"enlarge");
 await capture("reading",390,844);
 await page.keyboard.press("Escape");await page.keyboard.press("ArrowRight");
 expect(await displayed()==="journey/02-saved-only","next key");
 await page.keyboard.press("ArrowLeft");
 expect(await displayed()==="journey/01-title","last key");
 await el("nav button").nth(1).click();await el("#jump").selectOption("3");
 await capture("market",1194,834);
 await el("#language").click();
 expect(await displayed()==="search/04-economics","keep photo on language change");
 await capture("market-ja",768,1024);
 await el("nav button").nth(2).click();await el("#jump").selectOption("16");
 await capture("save-ja",375,667);
 await el("#language").click();await el("nav button").nth(3).click();await el("#jump").selectOption("2");
 await capture("whale",1440,900);
 await el("nav button").nth(4).click();await el("#jump").selectOption("6");
 await capture("mac",1120,735);
 await page.reload();await settled();
 expect(await displayed()==="live/19-advice","open by fragment");
 await el("#next").click();expect(await displayed()==="journey/01-title","wrap");
 const walked=await page.evaluate(async()=>{
   const $=id=>document.getElementById(id);
   const routes=JSON.parse($("records").textContent).routes;
   let count=0,marks=0;
   for(const trail of routes){
     for(const [i,step] of trail.steps.entries()){
       const img=$("picture"), hot=$("hot");
       await img.decode();
       if(img.naturalWidth*10<img.naturalHeight*13||img.naturalWidth<880)throw Error("Orientation or size "+step.photo+" "+img.naturalWidth+" × "+img.naturalHeight);
       if(img.dataset.photo!==step.photo||$("heading").textContent!==step.label[0]||$("detail").textContent!==step.body[0]||
          Number($("jump").value)!==i||Number($("range").value)!==i+1)throw Error("Incorrect step "+step.photo);
       if(hot.hidden===Boolean(step.point))throw Error("Incorrect mark "+step.photo);
       if(step.point){
         const imgBox=img.getBoundingClientRect(), h=hot.getBoundingClientRect();
         if(Math.abs((h.x+h.width/2-imgBox.x)/imgBox.width*100-step.point[0])>.2||
            Math.abs((h.y+h.height/2-imgBox.y)/imgBox.height*100-step.point[1])>.2)throw Error("Button offset "+step.photo);
         hot.click();marks++
       }else $("next").click();
       count++
     }
   }
   return {count,marks}
 });
 expect(walked.count===71,"routes");
 let layouts=0;
 for(const [width,height] of [[320,568],[365,667],[390,844],[430,932],[570,732],[620,800],[621,801],[768,1024],[834,1194],[870,758],[871,753],[960,540],[1024,768],[1194,834],[1440,900],[1600,980]]){
  await page.setViewportSize({width,height});
  const n=await page.evaluate(async()=>{
   const entries=Array.from(document.querySelectorAll("nav button"));
   const click=id=>document.getElementById(id).click();
   let checked=0;
   for(let l=0;l<2;l++){
    for(let i=0;i<entries.length;i++){
      entries[i].click();
      const jump=document.getElementById("jump");
      const k=jump.options.length;
      for(const index of [...new Set([0,k-1,Math.floor(k/2)])]){
        jump.value=String(index);jump.dispatchEvent(new Event("change"));
        const wide=Array.from(document.querySelectorAll("#detail,#heading,#notice,nav button,.controls button,.source,.instructions,.bar:not(dialog .bar),#name"))
             .filter(n=>n.scrollWidth>n.clientWidth+2);
        if(document.documentElement.scrollWidth>innerWidth+2||wide.length)throw Error("Layout "+innerWidth+" "+i+" "+index+" "+l+" "+wide.map(n=>n.id||n.className));
        checked++
      }
    }
    click("language");
   }
   return checked
  });
  layouts+=n
 }
 expect(!errors.length,errors.join(","));
 return {...walked,layouts,photos}
}
