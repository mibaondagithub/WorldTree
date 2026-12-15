async page=>{
 if(!/^(?:file:|http:\/\/127\.0\.0\.1:\d+\/)/.test(page.url()))throw Error("Open local guide");
 const el=s=>page.locator(s),fail=[];
 const demand=(tested,why)=>{if(!tested)throw Error("Council "+why)};
 page.on("pageerror",e=>fail.push(e.message.slice(0,100)));
 await page.setViewportSize({width:1194,height:834});
 await page.reload();
 const box=el("#council");
 await box.locator("summary").first().click();
 await page.waitForFunction(()=>document.querySelectorAll("#council select").length===6);
 const outcome=()=>el(".bellResult>span").evaluateAll(a=>a.map(x=>x.dataset.yes).join("/"));
 demand(await outcome()==="yes/no","opening verdicts");
 demand(await el("#bellMath1").textContent()==="2 + 2 − 6 = −2","externality");
 const stats=await page.evaluate(()=>{
 const list=Array.from({length:36},(_,i)=>[Math.floor(i/9),i%9]);
  let count=0,divided=0,cases=[0,0,0,0];
  for(const a of list)for(const b of list)for(const c of list){
   const rows=[a,b,c];
   const v=councilVote(rows);
   const positive=rows.filter(([x])=>x>0).length;
   const covered=rows.filter(([x,n])=>n<=2+x).length;
   const pass=rows.filter(([x,n])=>x!==0&&n<=2+x).length;
   if(v.a!==positive||v.b!==covered||v.joint!==pass||v.proposal!==(pass>1)||v.conditions!==(positive>1&&covered>1))throw Error('Count');
   for(let i=0;i<3;i++)if(v.ballots[i].total!==rows[i][0]-rows[i][1]+2)throw Error('Sum');
   if(v.proposal&&!v.conditions)throw Error('Impossible reversal');
   count++;cases[Number(v.conditions)*2+Number(v.proposal)]++;
   if(v.conditions!==v.proposal)divided++
  }
  return {count,divided,cases}
 });
 demand(stats.count===46656&&stats.divided===3240,"full table");
 await box.screenshot({path:"study-council.png"});
 await el("#bellLoss1").selectOption("4");
 demand(await outcome()==="yes/yes"&&await el("#bellMath1").textContent()==="2 + 2 − 4 = 0","weak inequality");
 await el("#bellGain0").selectOption("0");
 demand(await outcome()==="no/no"&&await el("#bellA0").getAttribute("data-yes")==="no","strict gain");
 await el("#bellProof summary").click();
 await el("#language").click();
 await page.waitForFunction(()=>document.querySelector("#bellVote0").textContent==="反対");
 demand(await outcome()==="no/no"&&await el("#bellLoss1").inputValue()==="4","retained on language switch");
 await el("#bellReset").click();
 demand(await outcome()==="yes/no"&&await el("#bellLoss1").inputValue()==="6","reset");
 await page.setViewportSize({width:390,height:844});
 await box.screenshot({path:"study-council-jp.png"});
 const widths=[320,375,390,460,625,626,740,815,816,960,990,1194,1600];
 for(const pass of [0,1]){
  if(pass)await el("#language").click();
  for(const width of widths){
   await page.setViewportSize({width,height:840});
   const gaps=await page.evaluate(()=>{
    const issues=[];
    for(const p of document.querySelectorAll("#council,#bellSky,#bellTry,.bellPerson,.bellResult,#council button,#council select,#council summary")){
     if(p.scrollWidth>p.clientWidth+2||p.getBoundingClientRect().right>innerWidth+1)issues.push("width "+(p.id||p.className||p.tagName));
     if(p.matches("button,select")&&p.offsetHeight<44)issues.push("height "+p.id)
    }
    if(document.documentElement.scrollWidth>innerWidth+1)issues.push("overflow");
    return issues
   });
   demand(!gaps.length,"width "+width+" "+gaps.join(" / "));
  }
 }
 await page.setViewportSize({width:1194,height:834});
 const titles=[];
 for(const id of [239,319]){
  await el('#bellLinks button[data-seq="'+id+'"]').click();
  demand(await el('#results [aria-current="true"]').getAttribute("data-key")===String(id),"dest "+id);
  titles.push(await el("#read h3").textContent());
  demand(await el("#bellBack").isVisible()&&!await el("#letterBack").isVisible(),"single return link");
  const before=await el("#bellLoss1").inputValue();
  await el("#bellBack").click();
  demand(await el("#bellLoss1").isVisible()&&before===await el("#bellLoss1").inputValue(),"return to same votes")
 }
 demand(titles.join("/")==="隣店への外部性と安定性/集団認識論と判断の集約","chapter");
 await box.locator("summary").first().click();
 await page.evaluate(()=>{location.hash="council"});
 await page.waitForFunction(()=>document.getElementById("council").open);
 await el("#bellGain0").selectOption("0");
 await page.reload();
 await page.waitForFunction(()=>document.querySelector("#council").open&&document.querySelector("#bellGain0")?.value==="2");
 demand(await el("#journal").isHidden(),"practice changed");
 await page.evaluate(()=>{location.hash=""});await page.reload();
 const links=el('.actions a[href="#letterMap"]');
 if(await links.count()){
  await page.setViewportSize({width:360,height:780});
  for(const [target,content] of [["letterMap",".letterCard"],["council","#bellLoss1"]]){
   const link=el('.actions a[href="#'+target+'"]');
   const panel=el("#"+target);
   for(let visit=0;visit<2;visit++){
    await link.click();
    await el(content).first().waitFor({state:"visible"});
    await panel.locator("summary").first().click();
    demand(!await el(content).first().isVisible(),"close "+target);
   }
   await page.reload();
   await el(content).first().waitFor({state:"visible"});
  }
  await page.evaluate(()=>{location.hash=""});await page.reload();
 }
 demand(!fail.length,fail.join(" / "));
 return {...stats,widthChecks:widths.length*2,titles}
}
