// Optional reading route in the guide and the single-file travel edition. It never changes the game bookmark.
const envelope=$("letterMap"),backToLetter=$("letterBack");
let letterId=0,letterHeight=1,letterStarted=false;
const replies=new Map();
let votingLesson=-1;
const returnToPoll=$("bellBack");
function visitVoteLesson(n){
 votingLesson=n;
 focusLesson(n)
}
returnToPoll.onclick=()=>{
 const council=$("council");
 council.open=true;
 council.scrollIntoView({block:"start"});
 council.querySelector("summary").focus({preventScroll:true})
};
const chapterScore=n=>lessons[n].l.quiz.reduce((s,q)=>s+Number(solved.has(q.id)),0);
const lit=f=>fields[f].lessons.some((_,h)=>chapterScore(f*8+h)>0);
function openLetterUnit(n){
 votingLesson=-1;
 letterStarted=true;
 envelope.open=false;
 focusLesson(n);
}
function reopenLetter(){
 envelope.open=true;
 showLetters();
 envelope.scrollIntoView({block:"start"});
 envelope.querySelector("summary").focus({preventScroll:true})
}
function syncLetter(){
 if(votingLesson!==chosen)votingLesson=-1;
 const questions=read.querySelector(".questions");
 const voting=votingLesson>=0&&questions;
 returnToPoll.hidden=!voting;
 if(voting){
  if(!read.contains(returnToPoll))questions.after(returnToPoll);
  returnToPoll.lang=document.documentElement.lang;
  returnToPoll.textContent="↖ "+lang("방울시장 투표로 돌아가기","鈴の市の投票に戻る")
 }
 backToLetter.hidden=!!voting||!letterStarted;
 // This button only appears after deliberately entering from the story.
 if(letterStarted&&!voting){
  if(!read.contains(backToLetter)&&read.querySelector(".questions")){
   read.querySelector(".questions").after(backToLetter)
  }
  backToLetter.textContent="↖ "+lang("편지로 돌아가기","手紙に戻る")+"　·　"+lang(...data.letters[letterId].title);
  backToLetter.lang=document.documentElement.lang;
  backToLetter.hidden=false
 }
 if(envelope.open)showLetters()
}
function showLetters(){
 const current=data.letters[letterId],title=lang(...current.title),lines=current.lines.map(pair=>lang(...pair));
 const fieldsDone=row=>row.fields.filter(lit).length;
 const chosenFields=fieldsDone(current);
 const counted=fields.filter((_,i)=>lit(i)).length;
 const completed=lessons.reduce((v,r)=>v+Number(chapterScore(r.seq)===3),0);
 $("letterTotal").textContent=lang("표시한 분야 ","灯った分野 ")+counted+" / 42"+
  lang("　세 문제를 모두 맞힌 단원 ","　三問正解した章 ")+completed+" / 336";
 // Keep focus on the chooser while the six chapter buttons change.
 function populate(id,labels,value){
  const select=$(id);
  if(select.options.length!==labels.length)select.replaceChildren(...labels.map((_,i)=>new Option("",String(i))));
  labels.forEach((t,i)=>select.options[i].text=t);
  select.value=String(value)
 }
 populate("letterName",data.letters.map((v,i)=>pad(i+1)+"　"+lang(...v.title)),letterId);
 populate("letterHeight",heights.map((s,h)=>lang(levels[h],s)),letterHeight);
 $("letterTitle").textContent=title;
 $("letterPlot").textContent=lines[0];
 $("letterDone").textContent=lang("이 편지에서 밝힌 분야　","この手紙の灯　")+chosenFields+" / 6";
 $("letterCards").replaceChildren(...current.fields.map(i=>{
  const n=i*8+letterHeight,{l,f}=lessons[n],score=chapterScore(n);
  const card=action(null,()=>openLetterUnit(n),"letterCard");
  card.dataset.chapter=String(n);
  const label=text("span",f.code+"　"+lang(f.ko,f.name));
  card.append(label,text("b",lang(l.ko,l.title)));
  const solvedAt=f.lessons.findIndex((_,h)=>chapterScore(i*8+h)>0);
  let status=lang("이 단원 ","この章 ")+score+" / 3";
  if(score)status+=lang("　◆ 이 단계에서 밝힘","　◆ この段階で点灯");
  else if(solvedAt>=0)status+=lang("　◆ "+levels[solvedAt]+"에서 정답","　◆ "+heights[solvedAt]+"で正解");
  card.append(text("span",status));card.classList.toggle("lit",solvedAt>=0);
  return card
 }));
 const response=$("letterResponse");
 response.replaceChildren();
 if(chosenFields!==6){
  response.append(text("p",lang("각 분야에서 한 문제씩 맞히면 두 가지 답장을 읽을 수 있습니다. 높이는 달라도 됩니다.",
   "六つの分野で一問ずつ正解すると、二つの返事を読めます。高さはそろえなくてもかまいません。")));
  return
 }
 const options=text("div",null,"letterOptions");
 const ending=text("p",null,"letterEnding");
 ending.setAttribute("aria-live","polite");
 function reply(value){
  ending.textContent=value===undefined?lang("답장을 고르고 그 뒤에 벌어진 일을 읽어 보세요. 두 답장 모두 볼 수 있습니다.","返事を選んで続きを読みましょう。二つとも試せます。"):lines[3+2*value];
  [...options.children].forEach((b,j)=>b.setAttribute("aria-pressed",String(value===j)))
 }
 for(const i of [0,1])options.append(action(lines[2+2*i],()=>{replies.set(letterId,i);reply(i)}));
 response.append(text("p",lines[1]),options,ending);
 reply(replies.get(letterId))
}
$("letterName").onchange=e=>{letterId=Number(e.target.value);syncLetter()};
$("letterHeight").onchange=e=>{letterHeight=Number(e.target.value);syncLetter()};
backToLetter.onclick=reopenLetter;
envelope.addEventListener("toggle",()=>{if(envelope.open)showLetters()});
function arriveAtLetter(){
 if(location.hash==="#letterMap")reopenLetter()
}
addEventListener("hashchange",arriveAtLetter);
addEventListener("load",arriveAtLetter,{once:true});
// A second click on the same hash fires no hashchange event.
for(const link of document.querySelectorAll('.actions a[href="#letterMap"],.actions a[href="#council"]')){
 link.addEventListener("click",()=>{
  const panel=$(link.hash.slice(1));
  panel.open=true;
  if(location.hash===link.hash)panel.scrollIntoView({block:"start"})
 })
}
