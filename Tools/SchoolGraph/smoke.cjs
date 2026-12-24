'use strict';
// Exercise the actual offline files. Usage: node smoke.cjs [path-to-output] [optional-playwright-package]
const path=require('node:path'),fs=require('node:fs'),assert=require('node:assert/strict');
const {pathToFileURL}=require('node:url');
const {chromium}=require(process.argv[3]||'playwright');
const dir=path.resolve(process.argv[2]||path.join(__dirname,'../../output/SchoolGraph'));
const local=file=>pathToFileURL(path.join(dir,file)).href;
const allCode=fs.readFileSync(path.join(dir,'nodes.csv'),'utf8').trim().split(/\r?\n/).slice(1);
const act=(key,id)=>'button[data-do="'+key+'"]'+(id===undefined?'':'[data-id="'+id+'"]');
const view=(width,height)=>({viewport:{width,height},deviceScaleFactor:1});
const frames=(p,n=2)=>p.evaluate(async n=>{for(let i=0;i<n;i++)await new Promise(resolve=>requestAnimationFrame(resolve))},n);
const errors=[];
async function browse(app,opts={}){
  const p=await app.newPage({...view(1440,916),offline:true,...opts});
  p.setDefaultTimeout(6500);
  p.on('pageerror',e=>{console.error(e.message);errors.push(e.message)});
  p.on('request',r=>{if(!r.url().startsWith('file:')&&!r.url().startsWith('data:'))errors.push('Unexpected request '+r.url())});
  return p
}
async function open(p,suffix='index.ko.html'){
  await p.goto(local(suffix));await p.locator('#status b').first().waitFor();await frames(p)
}
const hit=async(p,key,id)=>{await p.locator(act(key,id)).first().click();await frames(p)};
const lookup=async(p,q)=>{
  await p.locator('#search').fill(q);await p.locator('#search').press('Enter')
};
const stats=async p=>p.locator('#status b').allTextContents();
const axis=p=>p.locator('#compass').innerHTML();
const hash=async p=>p.locator('#sky').evaluate(c=>{
   let acc=17,d=c.getContext('2d').getImageData(0,0,c.width,c.height).data;
   for(let i=1;i<d.length;i+=37)acc=Math.imul(acc,31)+d[i]|0;return acc
});
async function main(){
  const browser=await chromium.launch({headless:true,...(process.env.PW_CHANNEL?{channel:process.env.PW_CHANNEL}:{})});
  try{
    const p=await browse(browser);await open(p,'index.html');
    assert.equal(await p.locator('html').getAttribute('lang'),'ja');
    assert.deepEqual(await stats(p),['16,887','18,310']);
    await hit(p,'lang');assert.equal(await p.locator('html').getAttribute('lang'),'ko');
    const rect=await p.locator('#sky').boundingBox(),base=await hash(p),home=await axis(p);
    await hit(p,'left');assert.notEqual(await hash(p),base);assert.notEqual(await axis(p),home);
    await hit(p,'reset');assert.equal(await axis(p),home);assert.equal(await p.locator('#zoom').innerText(),'100%');
    await p.mouse.move(rect.x+rect.width/2,rect.y+rect.height/2);await p.mouse.down();
    await p.mouse.move(rect.x+rect.width*.68,rect.y+rect.height*.63,{steps:7});await p.mouse.up();
    await p.mouse.move(2,2);await frames(p);assert.notEqual(await hash(p),base);assert.notEqual(await axis(p),home);
    await hit(p,'reset');assert.equal(await axis(p),home);assert.equal(await p.locator('#zoom').innerText(),'100%');
    await hit(p,'zoomIn');assert.equal(await p.locator('#zoom').innerText(),'137%');
    await hit(p,'pan');assert.equal(await p.locator(act('pan')).getAttribute('aria-pressed'),'true');
    await p.keyboard.press('0');await frames(p);assert.equal(await p.locator('#zoom').innerText(),'100%');
    await hit(p,'pan');
    const download=p.waitForEvent('download');
    await hit(p,'print');const image=await download;
    assert.equal(image.suggestedFilename(),'japan-curriculum-3d.png');
    const raw=fs.readFileSync(await image.path());
    assert.equal(raw.subarray(1,4).toString(),'PNG');assert(raw.length>8000);
    console.log('Camera controls, drag, reset, keyboard and PNG download OK.');
    for(const [s,n] of ['3,747','2,190','10,950'].entries()){
      await hit(p,'map',s);assert.equal((await stats(p))[0],n)
    }
    await hit(p,'scope',4);assert.deepEqual(await stats(p),['16,887','259']);
    await hit(p,'scope',0);
    await lookup(p,'8250253321100000');assert.match(await p.locator('#sidebar h2').first().innerText(),/단위 시간과 속력/);
    await hit(p,'scope',1);await hit(p,'start');
    await lookup(p,'8361233512100000');assert.equal(await p.locator(act('end')).count(),1);
    await hit(p,'end');assert.match(await p.locator('#fluct').innerText(),/이어지지/);
    await hit(p,'scope',0);await hit(p,'end');
    assert.match(await p.locator('#sidebar h2').first().innerText(),/최단 경로.*1개/);
    assert.equal(await p.locator('.walk .entry').count(),2);
    await hit(p,'step',1);
    assert.equal(await p.locator('#sidebar code').first().innerText(),'8361233512100000');
    await hit(p,'home');
    await lookup(p,'8250253321100000');await hit(p,'start');await lookup(p,'8463503111100000');await hit(p,'end');
    assert.match(await p.locator('#sidebar h2').first().innerText(),/최단 경로/);
    assert((await p.locator('.walk .entry').count())>2);
    console.log('One-edge and multi-edge BFS, unreachable endpoints, scope filters and step navigation OK.');
    await hit(p,'home');await hit(p,'tab','explore');
    await p.locator('[data-filter=stage]').selectOption('0');
    await p.locator('[data-filter=grade]').selectOption('5');
    await p.locator('[data-filter=type]').selectOption('3');
    await p.locator('[data-filter=area]').selectOption('825');
    const count=await p.locator('#sidebar .row h3').first().textContent();
    const goal=allCode.filter(v=>v.startsWith('825')&&['5','D','L'].includes(v[5])&&v.includes(',content,')).length;
    assert.equal(count,goal+'건');
    await hit(p,'selection');assert.equal((await stats(p))[0],String(goal));
    await hit(p,'home');await hit(p,'tab','explore');
    await p.locator('#search').fill('zzzzzzzzz');await p.getByText('검색 결과 없음',{exact:true}).waitFor();
    await hit(p,'clearAll');
    await p.locator('#search').fill('전기');await p.getByText('182건',{exact:true}).waitFor();await hit(p,'selection');
    assert.deepEqual(await stats(p),['182','129']);
    await p.locator('[data-set="3"]').check();assert.deepEqual(await stats(p),['182','380']);
    console.log('Grade and subject intersection, search subset, optional term layer and empty result OK.');
    await hit(p,'home');await hit(p,'tab','routes');
    const trails=await p.locator('#sidebar '+act('trail')).count();assert.equal(trails,25);
    for(let i=0;i<trails;i++){
      await hit(p,'trail',i);assert((await p.locator('.walk .entry').count())>=5);
      await hit(p,'back')
    }
    console.log('25 paths in the browser OK.');
    const targets=allCode.filter(s=>s.includes(',course,')||s.slice(3,16)==='0000000000000').map(s=>s.slice(0,16));
    const plate=JSON.parse(require('node:zlib').gunzipSync(Buffer.from(fs.readFileSync(path.join(dir,'index.html'),'utf8').match(/<span hidden data-packed>([^<]+)/)[1],'base64')));
    const hubs=plate.meta.filter(([k])=>!'0no'.includes(k[2])).map(([k,i])=>plate.codes[i]);
    const checked=new Set([...targets,...hubs]);assert(hubs.length===52&&checked.size>=337);
    for(const code of checked){
      await lookup(p,code);const found=await p.locator('#sidebar code').first().innerText();assert.equal(found,code)
    }
    console.log('Opened all',hubs.length,'subject areas and 285 course headings. Total codes including overviews:',checked.size);
    await p.close();
    const q=await browse(browser,{...view(1194,834),isMobile:true,hasTouch:true});
    await open(q);assert.equal(await q.locator('html').getAttribute('lang'),'ko');
    const b=await q.locator('#sky').boundingBox();
    const p0=await hash(q);
    await q.locator(act('right')).tap();await frames(q);assert.notEqual(p0,await hash(q));
    await q.locator(act('reset')).tap();await frames(q);
    const pointer=(action,id,x,y)=>q.locator('#sky').dispatchEvent(action,{pointerId:id,pointerType:'touch',clientX:b.x+x, clientY:b.y+y,bubbles:true});
    await pointer('pointerdown',51,220,215);await pointer('pointerdown',52,350,215);
    await pointer('pointermove',52,415,215);await pointer('pointerup',52,415,215);await pointer('pointerup',51,220,215);
    await frames(q);assert.equal(await q.locator('#zoom').innerText(),'150%');
    await q.locator(act('reset')).tap();await frames(q);
    const c=fs.readFileSync(path.join(dir,'coordinates.csv'),'utf-8').split(/\r?\n/).find(r=>r.startsWith('"8250000000000000"'));
    const [cx,cy,cz]=c.replaceAll('"','').split(',').slice(1,4).map(Number);
    const yaw=.435,den=2400/(2400-cz*Math.cos(yaw)-cy*Math.sin(yaw));
    const x=b.x+b.width*.528+cx*den*Math.min(b.width/1070,b.height/705*1.46);
    const y=b.y+b.height*.535+(cz*Math.sin(yaw)-cy*Math.cos(yaw))*den*Math.min(b.height/705,b.width/1070*1.68);
    await q.touchscreen.tap(x,y);await frames(q);
    assert.equal(await q.locator('#sidebar code').first().textContent(),'8250000000000000');
    console.log('Touch emulation, pinch handler, canvas arithmetic node pick and Korean launch OK.');
    await q.close();assert.deepEqual(errors,[])
  }finally{await browser.close()}
}
main().catch(e=>{console.error(e);process.exitCode=1});

