async page=>{
 if(!/^(?:file:|http:\/\/127\.0\.0\.1:\d+\/)/.test(page.url()))throw Error("Use a local album");
 await page.setViewportSize({width:1194,height:834});
 await page.reload();
 const entry=page.locator("#letterMap");
 if(!await entry.count())throw Error("Run against the presentation guide");
 await entry.locator("summary").click();
 await page.waitForFunction(()=>document.querySelectorAll(".letterCard").length===6);
 await entry.screenshot({path:"study-letters.png"});
 const failures=[];
 page.on("pageerror",e=>failures.push(String(e).slice(0,70)));
 const counts=await page.evaluate(async()=>{
  const $=s=>document.querySelector(s),all=s=>[...document.querySelectorAll(s)];
  const check=(condition,why)=>{if(!condition)throw Error("Story "+why)};
  const set=(id,i)=>{const element=$(id);element.value=String(i);element.dispatchEvent(new Event("change"))};
  const data=JSON.parse($("#records").textContent),{letters,book}=data;
  const seen=new Set();
  check(letters.length===7&&$("#letterName").options.length===7&&$("#letterHeight").options.length===8,"selectors");
  let solutions=0,outcomes=0;
  for(let k=0;k<letters.length;k++){
   const story=letters[k];
   set("#letterName",k);
   check($("#letterTitle").textContent===story.title[0]&&$("#letterPlot").textContent===story.lines[0][0],"Korean");
   check(!$(".letterOptions"),"locked");
   for(let h=0;h<8;h++){
    set("#letterHeight",h);
    for(let j=0;j<6;j++){
     const field=story.fields[j],f=book.fields[field],l=f.lessons[h];
     const button=all(".letterCard")[j],n=Number(button.dataset.chapter);
     check(n===field*8+h&&!seen.has(n)&&button.querySelector("b").textContent===l.ko,"chapter "+n);
     seen.add(n);
     if(h>j){
      const reached=$("#letterHeight").options[j].text;
      check(button.lastElementChild.textContent==="이 단원 0 / 3　◆ "+reached+"에서 정답","credit from another height");
     }
     if(h!==j)continue;
     button.click();
     check(!entryOpen()&&$("#read h3").textContent===l.title,"lesson "+n);
     const back=$("#read #letterBack");check(back&&!back.hidden,"return");
     $("#read .questions").open=true;
     const q=l.quiz[0],opts=all("#read .exercise:first-of-type .options button");
     check(opts.length===4&&$(".letterCard"),"choices");
     if(solutions===0){
      opts[(q.key+1)%4].click();back.click();
      check($("#letterDone").textContent.endsWith("0 / 6"),"wrong answer");all(".letterCard")[j].click();
      $("#read .questions").open=true
     }
     all("#read .exercise:first-of-type .options button")[q.key].click();
     $("#letterBack").click();solutions++;
     check(entryOpen()&&$("#letterDone").textContent.endsWith((j+1)+" / 6"),"lights "+n);
     check(all(".letterCard")[j].classList.contains("lit"),"mark");
     check(all(".letterCard")[j].lastElementChild.textContent==="이 단원 1 / 3　◆ 이 단계에서 밝힘","this chapter");
     if(j<5)check(!$(".letterOptions"),"early response")
    }
    check(document.documentElement.scrollWidth<=innerWidth+1,"chapter overflow "+h);
    await new Promise(r=>requestAnimationFrame(r))
   }
   check(all(".letterOptions button").length===2,"reply");
   for(let option=0;option<2;option++){
    const b=all(".letterOptions button")[option];
    check(b.textContent===story.lines[2+2*option][0],"choice");
    b.click();outcomes++;
    check($(".letterEnding").textContent===story.lines[3+2*option][0],"aftermath");
    $("#language").click();
    check($("#letterPlot").textContent===story.lines[0][1]&&$(".letterEnding").textContent===story.lines[3+2*option][1],"Japanese");
    check(all(".letterOptions button")[option].getAttribute("aria-pressed")==="true","choice retained");
    $("#language").click()
   }
  }
  function entryOpen(){return $("#letterMap").open}
  check(seen.size===336&&solutions===42&&outcomes===14&&$("#letterTotal").textContent.includes("42 / 42"),"coverage");
  return {units:seen.size,lights:solutions,branches:outcomes}
 });
 await page.locator("#letterName").selectOption("0");
 await page.locator("#letterHeight").selectOption("1");
 await entry.screenshot({path:"study-replies.png"});
 await page.locator("#language").click();
 await page.setViewportSize({width:390,height:844});
 await entry.screenshot({path:"study-letter-jp.png"});
 for(const width of [320,390,580,581,740,741,950,951,1194,1600]){
  await page.setViewportSize({width,height:850});
  await page.evaluate(()=>{
   for(let i=0;i<7;i++){
    const step=document.querySelector("#letterName");
    step.value=String(i);
    step.dispatchEvent(new Event("change"));
    if(document.documentElement.scrollWidth>innerWidth+1)throw Error("Overflow "+i+" "+innerWidth);
    for(const button of document.querySelectorAll(".letterCard,.letterOptions button")){
     if(button.scrollWidth>button.clientWidth+1||button.offsetHeight<44)throw Error("Size "+innerWidth)
    }
   }
  })
 }
 await page.reload();
 await page.locator("#letterMap summary").click();
 await page.waitForFunction(()=>document.querySelector("#letterTotal")?.textContent.includes("0 / 42"));
 if(failures.length)throw Error(failures[0]);
 return {...counts,widths:10,reset:true}
}
