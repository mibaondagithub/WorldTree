async page=>{
 // Browser-side regression of all 1,020 items. Answer selections are discarded on reload.
 if(!/^(?:file:|http:\/\/127\.0\.0\.1:\d+\/)/.test(page.url()))throw Error("Use a local album");
 await page.setViewportSize({width:390,height:844});
 await page.reload();
 const report=await page.evaluate(async()=>{
  const read=q=>document.querySelector(q),all=q=>Array.from(document.querySelectorAll(q));
  const ensure=(v,k)=>{if(!v)throw Error("Review "+k)};
  const data=JSON.parse(read("#records").textContent);
  let count=0,answers=0;
  const fields=data.book.fields,seen=new Set(),ids=new Set();
  const verify=(group,quiz)=>{
   const tests=Array.from(group.querySelectorAll(".exercise"));
   ensure(tests.length===quiz.length,"count");
   tests.forEach((t,i)=>{
    const q=quiz[i],buttons=Array.from(t.querySelectorAll(".options button"));
    ensure(!ids.has(q.id)&&t.querySelector("b").textContent.endsWith(q.prompt),q.id);
    ids.add(q.id);
    ensure(t.querySelector("details p").textContent===q.hint,q.id+" hint");
    ensure(buttons.length===q.choices.length,q.id+" choices");
    const miss=(q.key+1)%buttons.length;
    buttons[miss].click();
    ensure(t.querySelector(".response").textContent==="もう一度　"+q.hint,q.id+" missed");
    t.querySelector(".retry").click();
    ensure(t.querySelector(".response").textContent===""&&!t.querySelector(".wrong"),q.id+" retry");
    buttons.forEach((b,j)=>{
     ensure(b.textContent===(j+1)+"　"+q.choices[j],q.id+" wording");
     b.click();
     ensure(b.getAttribute("aria-pressed")==="true"&&b.className===(q.key===j?"right":"wrong"),q.id+" evaluate");
     answers++
    });
    buttons[q.key].click();ensure(t.querySelector(".response").textContent==="正解　"+q.answer,q.id+" solution");
    count++
   })
  };
  read("#valley").open=true;
  all("#valleyUnits>details").forEach((group,i)=>{group.open=true;verify(group,data.valley[i].quiz);group.open=false});
  read("#valley").open=false;
  const topics=all("#results button");
  ensure(topics.length===336,"chapter count");
  for(let i=0;i<topics.length;i++){
   const f=fields[Math.floor(i/8)],l=f.lessons[i%8];
   topics[i].click();
   const group=read("#read .questions");group.open=true;
   ensure(read("#read h3").textContent===l.title&&read("#read .translation").textContent===l.ko,"caption "+i);
   if(data.workbook)ensure(!read("#read .route a"),"offline page "+i);
   else ensure(read("#read .route a").getAttribute("href")==="Study/3.pdf#page="+l.page,"handbook "+i);
   const picture=read("#read .still img");seen.add(picture.getAttribute("src"));
   ensure(read("#read .destination").textContent.endsWith(fields[l.destination].lessons[i%8].title),"destination "+i);
   verify(group,l.quiz);
   ensure(document.documentElement.scrollWidth<=innerWidth+1,"choices overflow "+i);
   if(i%8===7){
    read("#read .references").open=true;
    ensure(read("#read .references p").textContent===f.reading.prompt,"discussion "+i);
    ensure(document.documentElement.scrollWidth<=innerWidth+1,"overflow "+i);
    await new Promise(done=>requestAnimationFrame(()=>done()))
   }
  }
  ensure(ids.size===1020&&count===1020&&seen.size===42,"full coverage");
  ensure(read("#reviewNext").hidden&&read("#journalText").textContent.includes("정답 1020"),"journal");
  if(read("#letterMap")){
   read("#letterMap").open=true;
   await new Promise(done=>requestAnimationFrame(()=>requestAnimationFrame(done)));
   ensure(read("#letterTotal").textContent.includes("336 / 336"),"all chapters complete")
  }
  return {lessons:topics.length+4,count,answers,views:seen.size,reviewMistakes:0}
 });
 await page.reload();
 return report
}
