async page=>{
 const shots=[];
 async function photograph(s,width,height,sel){
   await page.setViewportSize({width,height});
   if(sel==="top") await page.evaluate(()=>scrollTo(0,0));
   else if(sel)await page.locator(sel).first().evaluate(el=>el.scrollIntoView({block:"start",behavior:"instant"}));
   await page.evaluate(async()=>{await document.fonts.ready;await new Promise(done=>requestAnimationFrame(()=>requestAnimationFrame(done)))});
   if(s==="score"){
     await page.locator("#musicView img").evaluate(img=>img.decode());
     await page.waitForFunction(()=>{
       const t=document.querySelector("#track");
       if(t.error)throw Error("Initial track failed to load");
       return t.readyState>=1&&Number.isFinite(t.duration)&&t.duration>10&&t.paused
     },undefined,{timeout:12000})
   }
   const file="study-"+s;
   await page.screenshot({path:file+".png",animations:"disabled"});shots.push(file)
 }
 await page.reload();
 await page.locator("#results button").first().waitFor();
 await photograph("hero",1360,875,"top");
 await photograph("economy",1280,854,"#catalog");
 await page.locator("#directions summary").click();
 await page.locator("#goalField").selectOption("39");
 await page.locator("#goalHeight").selectOption("7");
 await photograph("route",1060,840,"#directions");
 await photograph("mobile",390,844,"top");
 await page.locator("#suggest button").nth(1).click();
 await photograph("philosophy",390,844,"#read");
 await page.locator("#read .questions summary").first().click();
 await page.locator("#read .options button").first().click();
 await photograph("quiz",390,844,"#read .questions");
 await page.locator("#language").click();await photograph("jp",1194,834,"#read");
 if(await page.locator("#show").count()){await photograph("film",1220,840,"#show");await photograph("score",880,804,"#sound")}
 return shots
}
