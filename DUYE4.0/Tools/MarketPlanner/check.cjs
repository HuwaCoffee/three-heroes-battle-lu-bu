const {chromium}=require("playwright"),fs=require('fs'),{pathToFileURL}=require('url'),path=require('path'),assert=require('node:assert/strict');
const url=pathToFileURL(path.resolve(process.argv[2]||path.join(__dirname,'../../Builds/Tools/渡夜4.2.4-三人配装簿.html'))).href;
(async()=>{const br=await chromium.launch({executablePath:process.env.PLANNER_CHROME||undefined,headless:true,args:['--disable-background-networking','--disable-component-update','--no-first-run']});
try{
const page=await br.newPage({viewport:{width:1300,height:860},deviceScaleFactor:1,locale:'zh-CN'});page.setDefaultTimeout(8000);
let errs=[];
page.on('pageerror',e=>errs.push(e.stack));
page.on('console',m=>{if(m.type()==='error')errs.push(m.text())});
await page.route('**/*',route=>{const u=route.request().url();if(u.startsWith('file:')||u.startsWith('data:'))return route.continue();errs.push('remote '+u);route.abort()});
const style=async(w,h)=>{await page.setViewportSize({width:w,height:h})};
const b=(a,v='')=>page.locator('button[data-act="'+a+'"]'+(v!==''?'[data-v="'+v+'"]':'')+':visible');
const hit=async(a,v='')=>b(a,v).click();
const shot=async(n,full=true)=>{
  if(!process.env.PLANNER_SHOTS)return;
  fs.mkdirSync(process.env.PLANNER_SHOTS,{recursive:true});
  await page.screenshot({path:path.join(process.env.PLANNER_SHOTS,'pl'+n+'.png'),fullPage:full,animations:'disabled'});
};
const overflow=async(n)=>{const q=await page.evaluate(()=>[document.documentElement.scrollWidth-window.innerWidth,...[...document.querySelectorAll('button,.panel,.goods,.ic,.plan,.unit,.split,.account,.mini')].filter(x=>x.clientWidth>0&&x.scrollWidth>x.clientWidth+3).map(x=>x.innerText?.slice(0,15))]);if(q.length!==1||q[0]>0)assert.fail('overflow at '+n+'px '+JSON.stringify(q))};
const body=async(selector)=>page.locator(selector).innerText();
await page.goto(url);
if(errs.length)throw Error(errs.join('/'));
const code=async()=>page.evaluate(()=>JSON.parse(localStorage.getItem('duye423.port.budget.v1')));
const read=async(selector,expect)=>assert.ok((await body(selector)).includes(expect),[selector,expect,await body(selector)].join('/'));
const person=p=>hit("person",p);
const slot=(r,j)=>hit("slot",r+'-'+j);
const a=()=>hit('put');
const have=(n)=>read('#team .active .unit strong',n);
const mode=async i=>page.locator('#play').selectOption(String(i));
const route=async()=>page.locator('#route').click();
await read('#work','自己开第二孔');await have('余 5 C');
await read('.kicker','4.2.4');await shot('start');
const illustration=await page.evaluate(()=>Array.from(document.querySelectorAll('#work .ic>i,#work .ic.Relics')).map(e=>getComputedStyle(e).backgroundImage.length));
assert(illustration.length>=8&&illustration.every(x=>x>1000));
await hit('rank',3);await read('.inspect','直接购买 · 130 C');await read('.inspect','寒月 ＋ 1 锤 · 115 C');await read('.inspect','雾白 ＋ 2 锤 · 140 C');
await hit('path',2);await read('.inspect','P2 买寒月宝石');await shot('gold');await a();
await have('差 45 C');assert.deepEqual((await code()).teams[0][0][1],['n_3',1,2]);
await hit('list');await read('#dlg','余烬锤 ×1');await read('#dlg','寒月·弹道');await hit('export');
assert((await page.locator('#text').inputValue()).includes('P1 用 1 锤升至烬金·弹道'));await page.keyboard.press('Escape');
await hit('undo');await have('余 5 C');await slot(0,1);
await hit('route');await hit('progress',0);await hit('applyRoute');await have('差 25 C');await read('#team','已用 40 / 100');
await hit('route');await hit('progress',1);await hit('applyRoute');await have('余 5 C');await hit('undo');await have('差 25 C');await hit('undo');await have('余 5 C');
await hit('scene',0);await slot(1,1);await hit('cat',0);await hit('offer','n');await read('.inspect','未生效');await read('.inspect','没有可并排');await hit('payer',1);await a();await read('#work','1 颗宝石未生效');let g=await code();assert.deepEqual(g.teams[0][1][1],['n',1]);
await slot(1,1);await hit('remove');assert.equal((await code()).teams[0][1][1],null);
await slot(0,0);await hit('offer','q0');await a();await read('#work','未生效');await have('余 95 C');g=await code();assert.deepEqual(g.teams[0][0][2],['q11',2]);await slot(0,2);await read('.inspect','仅「剑气」生效');await hit('undo');await have('余 5 C');
await hit('scene',2);await read('#work','280 C');await have('余 0 C');g=await code();await hit('list');await read('#dlg','预算可行，仍需找到对应货物');await hit('code');
const share=await page.locator('#code').inputValue();await page.locator('#code').fill('DY42.e30=');await hit('import');await read('#msg','没有改变');await page.keyboard.press('Escape');
await hit('scene',0);await hit('list');await hit('code');await page.locator('#code').fill(share);await hit('import');assert.deepEqual((await code()).teams,g.teams);
await page.reload();assert.deepEqual((await code()).teams,g.teams);
await hit('scene',3);await read('#work','锻具自付 420 C');await read('#work','生效 16 颗');await hit('route');await hit('seat',0);await hit('progress',0);await hit('applyRoute');await hit('auto');await read('#toast','锻具超过批次');
await hit('scene',0);await hit('list');await page.locator('select[data-pay="0-0-1"]').selectOption('0');await read('#dlg','1 人超支');await page.keyboard.press('Escape');await have('差 35 C');await hit('auto');await have('余 5 C');
await hit('scene',0);await hit('route');await page.locator('input[data-mold="2"]').check();await hit('applyRoute');await read('#team','余 110 C');
await hit('list');await hit('export');const txt=await page.locator('#text').inputValue();assert(txt.includes('代买给 P1 主宰')&&txt.includes('撕裂 20 C'));await page.keyboard.press('Escape');
await hit('scene',1);await person(1);await hit('reset');await have('余 420 C');await slot(0,1);await hit('cat',0);await hit('offer','n');await a();await slot(0,2);await hit('cat',0);await hit('rank',2);await hit('offer','n_2');await a();await slot(0,3);await hit('cat',0);await hit('rank',3);await hit('offer','n_3');await a();await read('#work','生效 3 颗');await slot(0,4);await hit('cat',0);await hit('rank',1);await hit('offer','n');await a();await read('#work','生效 4 颗');
for(let k=0;k<3;k++){await person(k);for(let j=0;j<4;j++){
  await page.locator('#plan').selectOption(String(j));
  for(let z=0;z<3;z++){await hit('apply',z);assert.equal((await code()).styles[k],j);
   const txt=await body('#work');assert(!txt.includes('灰 · '));}
}}
await hit('scene',2);await hit('apply',2);await have('差 280 C');await hit('auto');await have('余 0 C');
console.log('OK 36 layouts, planner, inactive sockets, mold, per-seat adjustment, undo, sharing, autoassign, export');


await hit('scene',0);
const saved=await code();const oldShare='DY42.'+Buffer.from(JSON.stringify(saved)).toString('base64');
await have('余 5 C');await mode(2);await have('差 25 C');
for(const [i,money] of [100,130,170,220,280,360,460].entries()){
 await hit('step',i);await read('#route',money+' C');await have((money>=125?'余 ':'差 ')+Math.abs(money-125)+' C');
 assert.equal((await code()).wave,i)
}
await hit('step',1);await have('余 5 C');
await shot('team');await route();await read('#dlg','460 C');await shot('bounty');
await hit('wave',5);await b('close').last().click();assert.equal((await code()).wave,1);
await route();await hit('wave',6);await hit('applyRoute');await have('余 335 C');
await hit('list');await hit('code');const teamCode=await page.locator('#code').inputValue();await page.keyboard.press('Escape');
await mode(1);await have('余 180 C');assert.equal((await code()).wave,4);
for(const [i,money] of [100,135,195,275,375].entries()){
 await hit('step',i);await read('#route',money+' C');
 await have((money>=195?'余 ':'差 ')+Math.abs(money-195)+' C')
}
assert.equal(await b('payer').count(),0);assert.equal(await b('auto').count(),0);
await hit('list');await read('#dlg','单人试炼');assert.equal(await page.locator('select[data-pay]:enabled').count(),0);
await hit('export');assert((await page.locator('#text').inputValue()).includes('钟王前'));await page.keyboard.press('Escape');
await page.reload();assert.equal(await page.locator('#play').inputValue(),'1');await have('余 180 C');
await hit('list');await hit('code');const singleCode=await page.locator('#code').inputValue();
const invalid=JSON.parse(Buffer.from(singleCode.slice(5),'base64'));invalid.wave=6;
await page.locator('#code').fill('DY42.'+Buffer.from(JSON.stringify(invalid)).toString('base64'));await hit('import');await read('#msg','不完整');
const soloHelp=JSON.parse(Buffer.from(singleCode.slice(5),'base64'));soloHelp.i=0;
soloHelp.teams[0][2]=[['r1',0],['r14',0],null,null,null];
soloHelp.teams[2][3]=[['hd2',2],['hd21',2],null,null,null];
await page.locator('#code').fill('DY42.'+Buffer.from(JSON.stringify(soloHelp)).toString('base64'));await hit('import');
await read('#work','包含协作专属');await hit('list');await read('#dlg','仅组队');
await hit('export');assert.equal((await page.locator('#text').inputValue()).split('（仅组队）').length,3);
await page.keyboard.press('Escape');await hit('list');await hit('code');
await page.locator('#code').fill(teamCode);await hit('import');await have('余 335 C');
await mode(1);await have('余 180 C');await hit('undo');await have('余 335 C');assert.equal((await code()).teams[0][0][1][1],1);
await hit('list');await hit('code');await page.locator('#code').fill(oldShare);await hit('import');await have('余 5 C');
await route();await page.locator('input[data-mold="2"]').check();await hit('applyRoute');
await read('#team','余 110 C');await mode(2);await hit('step',1);await read('#team','余 100 C');
await mode(0);await read('#team','余 110 C');await mode(2);
for(const w of [1560,1180,1024,900,840,695,540,390,360,320]){
  await style(w,860);await overflow(w);
  if([390,1024].includes(w))await shot('court'+w);
  await route();await overflow('dialog'+w);
  if(w===390)await shot('dialog390',false);
  await b('close').last().click();
}
await style(1300,830);await mode(1);await hit('step',2);await shot('solo');await have('余 0 C');
const legacy=await code();
legacy.teams[0][0]=[['q3',0],['q32',0],null,null,null];
legacy.teams[0][3]=[['d1',0],['d14',0],null,null,null];
await hit('list');await hit('code');
await page.locator('#code').fill('DY42.'+Buffer.from(JSON.stringify(legacy)).toString('base64'));await hit('import');
const updated=await code();
assert.deepEqual(updated.teams[0][0],[['q0',0],null,null,null,null]);
assert.deepEqual(updated.teams[0][3],[['d0',0],null,null,null,null]);
console.log('PASS wave budgets, carryover, payment resets, undo, old and new save codes, disabled mold, gate, 10 widths');
if(errs.length)throw Error(errs.join('/')); console.log('OK');
}finally{await br.close()}
})().catch(x=>{console.error(x);process.exitCode=1});
