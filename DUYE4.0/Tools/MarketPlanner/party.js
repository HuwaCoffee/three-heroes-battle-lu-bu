(() => {
'use strict';
const $=s=>document.querySelector(s), el=id=>document.getElementById(id);
const {c:db,p:plans}=JSON.parse(el('cfg').textContent), all=db.items;
const item=Object.fromEntries(all.map(a=>[a.id,a])), people=[0,1,2], faces=['主宰','卓尔游侠','破晓辰星'], poses=['普攻','技能','大招','冲刺'], keycaps=['Q','E','R','空格'], levels=['起步','成形','满配'];
const scenarios=['渡口赠宝','三人成形','合养绯雨','全开十六格'];
const zones=['落地','铸坊','过夜','终战','全收'];
const income=[['精英营地',db.elite,4],['铸坊',db.forge,3],['黑铁要塞',db.commander,1],['熔岩祭坛',db.priest,1],['巨兽巢',db.beast,1],['次日反攻',db.raid,2],['第一夜',db.night1,1],['第二夜',db.night2,1],['另看几批货',0,9]];
const journeys=[[0,0,0,0,0,0,0,0,0],[0,1,0,0,0,0,0,0,1],[0,1,1,0,1,2,1,0,4],[3,1,1,1,1,2,1,1,6],[4,3,1,1,1,2,1,1,9]];
const defaultHero=h=>poses.map((_,i)=>all.find(a=>a.price===0&&a.hero===h&&a.slot===i).id).join('/');
const parseKit=(text,h)=>text.split('/').map(row=>{const v=row.split(' ');return Array.from({length:5},(_,j)=>v[j]?[v[j],h]:null)});
const defaultKits=people.map(h=>parseKit(defaultHero(h),h));
const copy=v=>JSON.parse(JSON.stringify(v));
const sum=list=>list.reduce((x,y)=>x+y,0);
const numeral=(v)=>v+' C', who=h=>'P'+(h+1), price=a=>a.price?numeral(a.price):'初始';
const modeOf=s=>s.trial||0, single=s=>s.trial===1, prize=s=>single(s)?db.courtSolo:db.courtTeam;
const waveName=(s,i)=>i===0?'出门':i===prize(s).length?'钟王前':'第 '+i+' 波后';
const balance=(s,i=s.wave)=>db.start+sum(prize(s).slice(0,i));
const trialName=s=>['雾钟远征','单人四波','三人六波'][modeOf(s)];
const lineCost=(s,z)=>s.trial?balance(s):bank(s.route[z]);
const bank=r=>db.start+sum(r.map((n,i)=>income[i][1]*n));
// A budget can rule out an impossible order. It cannot promise a random offer.
const family=a=>a.kind===0?a.id[0]:a.id;
const groupRequired=a=>a?.id==='r14'||a?.id==='hd21';
const rankName=['','雾白','寒月','烬金'];
const grade=(a,n)=>item[family(a)+(n===1?'':'_'+n)];
const studs=row=>open(row)-1;
function unitCaps(g,p){
 const units=db.stock.chiselCount;
 if(g.trial)return Array.from({length:g.wave+1},(_,i)=>units[i===0?0:i===1?1:i>=(single(g)?3:5)?3:2]);
 const a=g.route[p],n=a[8];
 return Array.from({length:n+1},(_,i)=>i===0?units[0]:i===n&&a[7]?units[3]:units[2]);
}
function chiselLots(g,p,n){
 let slots=0;
 for(const cap of unitCaps(g,p).sort((a,b)=>b-a)){
    if(n<=0)break;
    slots++;n-=cap;
 }
 return slots;
}
const hammers=pair=>pair?.length===3?item[pair[0]].rank-pair[2]:0;
const fromGem=pair=>pair.length===3?grade(item[pair[0]],pair[2]):item[pair[0]];
const stalls=r=>r[8]+1;
const asEntry=(id,p,from)=>from&&from<item[id].rank?[id,p,from]:[id,p];
const equippedCost=v=>fromGem(v).price+hammers(v)*item.mallet.price;
const lineTools=row=>row.reduce((s,v)=>s+hammers(v),0);
function limits(a){
 const keys=[family(a)];
 if(a.kind===1)keys.push('cores');
 if(a.kind===2)keys.push('charms');
 keys.push('space');
 return keys;
}
const capacity=(key,n)=>key==='space'?n.visits*6-n.chiselLots-n.hammers:key==='cores'?n.visits*2-1:key==='charms'?n.visits*2:n.visits;
function fits(counts,n,a){
 return limits(a).every(k=>(counts[k]||0)<capacity(k,n));
}
function record(counts,a,delta=1){for(const k of limits(a))counts[k]=(counts[k]||0)+delta}
function reason(row,j,k) {
 if(!k||!j)return '';
 const a=item[k],c=item[row[0][0]];
 if(a.kind===2&&a.parent!==c.id)return `仅「${item[a.parent].name}」生效`;
 if(a.kind===0&&!c.valid.includes(family(a)))return a.grey;
 const count=row.slice(1,j).filter(x=>x&&family(item[x[0]])===family(a)).length;
 if(a.kind===2&&count>0)return '一行只能生效一颗同名专属宝石。';
 if(a.kind===0&&count>1)return '一行最多生效两颗同类通用宝石。';
 if(k==='q14'&&!row.some(x=>x&&family(item[x[0]])==='n'))return '本行还要装弹道宝石，才有侧边剑气可以合拢。';
 return '';
}
function open(row){let last=4;while(last>1&&!row[last])last--;return last}
function locks(row){return studs(row)*item.awl.price}
const gearvalue=g=>sum(g.map(row=>sum(row.filter(Boolean).map(equippedCost))+locks(row)));
function bills(g) {
 const notes=people.map(h=>({money:lineCost(g,h),maxAwls:sum(unitCaps(g,h)),chiselLots:chiselLots(g,h,sum(g.teams[h].map(studs))),holes:sum(g.teams[h].map(studs)),hammers:sum(g.teams[h].map(lineTools)),self:0,gift:0,received:0,save:0,pending:0,grey:0,lit:0,visits:g.trial?g.wave+1:stalls(g.route[h]),bought:[],supply:{}})), lines=[];
 for(const n of notes){
    n.fee=n.holes*item.awl.price+n.hammers*item.mallet.price;
    n.pending=Math.max(0,n.holes-n.maxAwls)+Math.max(0,n.hammers-n.visits);
 }
 for(const owner of people)g.teams[owner].forEach((row,r)=>row.forEach((entry,j)=>{
    if(!entry)return;
    const [id,pay]=entry,a=fromGem(entry),n=notes[pay],to=notes[owner],why=reason(row,j,id);
    if(j)to[why?'grey':'lit']++;
    if(!a.price)return;
    const discount=!g.trial&&g.mold[pay]&&a.kind===2&&n.save===0?10:0;
    const lack=(single(g)&&groupRequired(a))||!fits(n.supply,n,a);
    record(n.supply,a);
    const cost=a.price-discount;
    const line={owner,r,j,pay,a,why,cost,discount,lack,final:item[id],steps:hammers(entry)};
    n.bought.push(line);lines.push(line);
    n.save+=discount;
    if(lack)n.pending++;
    if(owner===pay)n.self+=cost;
    else{n.gift+=cost;to.received+=cost;}
 }));
 for(const n of notes){n.spent=n.fee+n.self+n.gift;n.remain=n.money-n.spent}
 return {notes,lines};
}
// Preserve the other two loadouts. A seat can only pay for its own sockets.
function assign(g,h) {
 if(single(g))return '单人试炼只能本人购买。';
 const {notes,lines}=bills(g);
 const pay=notes.map((n,i)=>({free:n.money-n.fee,disc:!g.trial&&g.mold[i],limits:{}}));
 if(notes.some(n=>n.holes>n.maxAwls||n.hammers>n.visits))return '本人需要的锻具超过批次数，代购无法补足。';
 if(pay[h].free<0)return `买锻具就差 ${numeral(-pay[h].free)}。这笔钱只能本人出。`;
 const target=lines.filter(l=>l.owner===h);
 if(!target.length)return '这套装备没有需要购买的货品。';
 for(const l of lines)if(l.owner!==h){
    const b=pay[l.pay],a=l.a;
    if(!fits(b.limits,notes[l.pay],a))return '其他配装已超过批次上限，先调整采购清单。';
    record(b.limits,a);
    b.free-=a.price;
    if(a.kind===2&&b.disc){b.free+=10;b.disc=false;}
 }
 if(pay.some(b=>b.free<0))return '其他配装已超出预算，先调整其他两人的目标或代购。';
 const basis=sum(target.map(l=>l.a.price))-Math.min(target.filter(l=>l.a.kind===2).length,pay.filter(b=>b.disc).length)*10;
 if(sum(pay.map(b=>b.free))<basis)return '全队余款不够，至少还缺 '+numeral(basis-sum(pay.map(b=>b.free)))+'。';
 const dup=id=>target.filter(l=>l.a.id===id).length;
 // Ask the owner to cover expensive pieces first. Prioritising duplicates
 // left 20 C stranded when the next cheapest gemstone cost 25 C.
 target.sort((u,v)=>v.a.price-u.a.price||dup(v.a.id)-dup(u.a.id));
 const result=[]; let cycle=0;
 function explore(i){
    if(i===target.length)return true;
    if(++cycle>85000)return false;
    const a=target[i].a;
    const order=[h,...people.filter(x=>x!==h).sort((x,y)=>pay[y].free-pay[x].free)];
    for(const p of order){
      const b=pay[p],disc=b.disc&&a.kind===2,amount=a.price-(disc?10:0);
      if(!fits(b.limits,notes[p],a)||amount>b.free)continue;
      b.free-=amount;if(disc)b.disc=false;record(b.limits,a);result[i]=p;
      if(explore(i+1))return true;
      record(b.limits,a,-1);b.free+=amount;if(disc)b.disc=true;
    }
    return false;
 }
 if(!explore(0))return '暂未找到分法。调整预算、计划的补货批次或购买目标。';
 target.forEach((l,i)=>{g.teams[h][l.r][l.j][1]=result[i]});
 return '';
}
function scene(i) {
 const g={v:1,i,teams:copy(defaultKits),route:people.map(()=>copy(journeys[i+1])),mold:[false,false,false],show:0,styles:[0,0,0]};
 if(i===0){
   g.teams[0]=parseKit('q1 n q11/e1/r1/d0',0);
   g.teams[0][0][1][1]=1;g.teams[0][0][2][1]=2;
 }else{
   for(const h of people)g.teams[h]=parseKit(plans[4*h+(i===3&&h===0?1:0)][h===0&&i>1?3:2],h);
   if(i===3)g.styles[0]=1;
   // A cost change may make a showcase unaffordable. Show any shortfall.
   assign(g,0);
 }
 return g;
}
function valid(g){
 if(!g||g.v!==1||![-1,0,1,2,3].includes(g.i)||![0,1,2,3].includes(g.show))return false;
 if(g.trial!==undefined&&![0,1,2].includes(g.trial))return false;
 if((g.trial||g.wave!==undefined)&&(!Number.isInteger(g.wave)||g.wave<0||g.wave>(g.trial?prize(g).length:0)))return false;
 const size=(a,n)=>Array.isArray(a)&&a.length===n;
 if(!['teams','route','styles','mold'].every(k=>size(g[k],3)))return false;
 return people.every(h=>{
   const r=g.route[h],team=g.teams[h];
   return size(r,9)&&r.every((x,i)=>Number.isInteger(x)&&x>=0&&x<=income[i][2])&&
     (r[6]||!r[5]&&!r[7])&&[0,1,2,3].includes(g.styles[h])&&typeof g.mold[h]==='boolean'&&size(team,4)&&team.every((row,idx)=>size(row,5)&&row.every((pair,j)=>{
       if(!pair)return j>0&&pair===null;
       if(!(size(pair,2)||size(pair,3))||typeof pair[0]!=='string'||!Object.hasOwn(item,pair[0])||!people.includes(pair[1]))return false;
       if(single(g)&&pair[1]!==h)return false;
       const a=item[pair[0]];
       if(a.kind===3||pair.length===3&&(a.kind!==0||!Number.isInteger(pair[2])||pair[2]<1||pair[2]>=a.rank))return false;
       return j===0?a.kind===1&&a.hero===h&&a.slot===idx&&(a.price>0||pair[1]===h):a.kind!==1;
     }));
 });
}
const storageKey='duye423.port.budget.v1';
// Convert a decoded copy, never the other version's saved parties.
function convertOldPlan(plan) {
 let converted=false;
 if(!plan||!Array.isArray(plan.teams))return false;
 for(const team of plan.teams){
   if(!Array.isArray(team))continue;
   for(const row of team){
     if(!Array.isArray(row))continue;
     row.forEach((pair,i)=>{
       if(!Array.isArray(pair)||pair.length!==2||typeof pair[0]!=='string')return;
       if(i===0&&(pair[0]==='q3'||pair[0]==='d1')){
          pair[0]=pair[0]==='q3'?'q0':'d0';converted=true;
       }else if(i>0&&/^(?:(?:q3|d1)[1-4]|[sgkvxh])$/.test(pair[0])&&people.includes(pair[1])){
          row[i]=null;converted=true;
       }
     });
   }
 }
 return converted;
}
let pathRank=0;
let g=scene(0),h=0,r=0,j=1,cat=0,pick='n',payer=1,history=[],timer=null,draft=null,editSeat=3;
try{const saved=JSON.parse(localStorage.getItem(storageKey)||localStorage.getItem('duye422.port.budget.v1')||localStorage.getItem('duye42.port.budget.v1'));convertOldPlan(saved);if(valid(saved))g=saved;}catch{}
function save(){
 try{localStorage.setItem(storageKey,JSON.stringify(g));el('savehere').textContent='已保存在本机浏览器 · 与游戏存档分开';}
 catch{el('savehere').textContent='仅本次保留 · 清单中可复制配装码';}
}
function change(f,custom=true) {
 const last=copy(g);f();
 if(custom)g.i=-1;
 if(!valid(g)){g=last;throw Error('配装数据无效');}
 if(JSON.stringify(last)!==JSON.stringify(g)){history.push(last);if(history.length>64)history.shift();save()}
}
function tell(text){
 clearTimeout(timer);el('toast').textContent=text;timer=setTimeout(()=>el('toast').textContent='',3900);
}
function selectSlot(rr,jj){
 r=rr;j=jj;
 const row=g.teams[h][r],v=row[j];
 cat=j===0?1:v?item[v[0]].kind:2;
 pick=v?v[0]:all.find(a=>a.kind===2&&a.parent===row[0][0]).id;
 payer=v?v[1]:h;pathRank=v?.[2]||0;
}
function icon(a,size=34){
 if(typeof a==='string')a=item[a];
 const idx=a.kind===0?a.rank-1:a.kind===3?a.icon-185:a.kind===2?6:-1;
 const base=idx<0?'move':'Relics';
 const tag=a.art||'',art=tag.startsWith('art')?tag:tag?+tag<12?'Blades':'Hammers':'';
 const x=+tag%4,y=Math.floor((+tag%12)/4);
 const mark=tag.startsWith('art')?'center / contain':(x*100/3)+'% '+[.4,51.2,98.7][y]+'% / 407% 305%';
 return '<i class="ic '+base+'" aria-hidden="true" style="--z:'+size+'px;--xx:'+((idx%3)*50)+'%;--yy:'+(Math.floor(idx/3)*50)+'%">'+(tag?'<i class="'+art+'" style="background-position:'+mark.split(' / ')[0]+';background-size:'+mark.split(' / ')[1]+';background-repeat:no-repeat"></i>':'')+'</i>';
}
function svg(id){return `<svg aria-hidden="true"><use href="#${id}"/></svg>`}
function btn(action,val,body,cls='',attr=''){return `<button type="button" data-act="${action}" data-v="${val}" class="${cls}" ${attr}>${body}</button>`}
const active=x=>x?'active':'';
const player=p=>who(p)+' '+faces[p];
function snap(hx){return g.teams[hx].map(row=>row.filter(Boolean).map(v=>v[0]).join(' ')).join('/')}
function shareId(){
 return 'DY42.'+btoa(JSON.stringify({v:1,i:g.i,trial:modeOf(g),wave:g.wave||0,teams:g.teams,route:g.route,mold:g.mold,show:g.show,styles:g.styles}));
}
function render(){
 const {notes,lines}=bills(g),n=notes[h],kits=g.teams[h];
 const historyOk=history.length>0;
 el('undo').disabled=!historyOk;
 el('play').value=modeOf(g);
 el('situations').classList.toggle('waveSteps',!!g.trial);
 el('situations').innerHTML=g.trial?[0,...prize(g)].map((prizeValue,i)=>btn('step',i,i===0?'出门':i===prize(g).length?'钟王前':i+' 波后',active(g.wave===i),`aria-pressed="${g.wave===i}" title="${waveName(g,i)} · 预算 ${balance(g,i)} C"`)).join(''):scenarios.map((s,i)=>btn('scene',i,s,active(g.i===i))).join('');
 const same=notes.every(x=>x.money===n.money);
 const stage=journeys.findIndex(v=>String(v)===String(g.route[h]));
 el('route').innerHTML=g.trial?svg('coin')+`${single(g)?'单人':'每人'} <b>${numeral(n.money)}</b> · 赏金明细 ›`:svg('coin')+`${same?'每人':who(h)} <b>${numeral(n.money)}</b> · ${stage<0?'自定赏金':zones[stage]}　调整 ›`;
 el('team').innerHTML=notes.map((a,t)=>{
    const proportion=x=>(x/Math.max(a.money,a.spent))*100;
    const deficit=a.remain<0;
    return btn('person',t,`<span class="unit">${icon(defaultKits[t][0][0][0],32)}${who(t)} <b>${faces[t]}</b><strong class="${deficit?'bad':''}">${deficit?'差':'余'} ${numeral(Math.abs(a.remain))}</strong></span>
    <span class="track" aria-hidden="true">${[a.fee,a.self,a.gift].map(v=>`<i style="width:${proportion(v)}%"></i>`).join('')}</span>
    <span class="account"><em>锻具 ${a.fee}</em><span>自购 ${a.self}</span>${single(g)?'':'<span>代买 '+a.gift+'</span>'}<span>${single(g)&&a.bought.some(l=>groupRequired(l.a))?'<b class="bad">含组队专属</b>':a.pending?`<b class="bad">缺批次 ${a.pending}</b>`:a.grey?`<b class="bad">灰槽 ${a.grey}</b>`:`已用 ${a.spent} / ${a.money}`}</span></span>`,active(t===h),`aria-pressed="${t===h}"`);
 }).join('');
 const style=g.styles[h],rec=plans[h*4+style],actual=snap(h);
 const plan=`<div class="plan"><div class="role"><h2>${faces[h]}</h2></div><select aria-label="推荐搭配" id="plan">${plans.slice(4*h,4*h+4).map((p,i)=>`<option value="${i}" ${i===style?'selected':''}>${p[0]}</option>`).join('')}</select>
 <div class="choices">${levels.map((s,i)=>btn('apply',i,s,active(rec[i+1]===actual),`title="应用${s}方案，总价 ${numeral(gearvalue(parseKit(rec[i+1],h)))}"`)).join('')}</div></div>`;
 const board=kits.map((row,i)=>`<div class="lane ${i===r?'focus':''}"><div class="num">${poses[i]}<kbd>${keycaps[i]}</kbd></div>${row.map((v,l)=>{
    const a=v&&item[v[0]],why=v&&reason(row,l,v[0]),on=i===r&&l===j,free=l<=open(row);
    const text=a?a.name:free?'空槽':'刻印凿';
    const label=(hammers(v)?fromGem(v).name+" 加 "+hammers(v)+" 柄余烬锤 · ":"")+poses[i]+(l?'第 '+l+' 格':'核心')+' · '+text+(why?' · 未生效 · '+why:'')+(v&&a.price?' · '+player(v[1])+' 购买':'');
    const gift=v&&v[1]!==h?`<span class="donor">${who(v[1])}</span>`:'';
    const content=l===0?`${icon(a,44)}<span><b>${text}</b><small>${price(a)}</small></span>`:`${a?icon(a,39):svg(free?'plus':'lock')}<span>${why?'灰 · ':''}${text}</span>`;
    return btn('slot',i+'-'+l,gift+content,`${on?'selected':''} ${l===0?'core':!a?free?'empty plus':'empty':why?'dormant':''}`,`title="${label}" aria-label="${label}" aria-pressed="${on}"`)
 }).join('')}</div>`).join('');
 let focus='';let note='';
 if(single(g)&&n.bought.some(l=>groupRequired(l.a))){
   focus='包含协作专属';note='「救急」和「并肩」仅在组队时出售，单人请换一颗。';
 }else if(n.fee>n.money){
   focus=`锻具还缺 ${numeral(n.fee-n.money)}`;note=single(g)?'减少最右边的宝石，或等下一波赏金。':'物品可以代买。减少最右边的宝石，或为这名队员增加赏金。';
 }else if(n.grey){
   focus=`${n.grey} 颗宝石未生效`;note='点灰色格子看原因，换掉它或更换本行核心。';
 }else if(n.remain<0){
   focus=`${single(g)?faces[h]:'这位队员'}还缺 ${numeral(-n.remain)}`;note=single(g)?'单人只能花自己的钱。减少一颗宝石，或查看后续波次的预算。':'请队友分担购物。自己的代购任务也可以在采购清单里转给别人。';
 }else if(n.pending||lines.some(l=>l.owner===h&&l.lack)){
   focus='本次计划超出货物批次上限';note=n.holes>n.maxAwls?'还缺至少 '+(n.holes-n.maxAwls)+' 枚刻印凿。可放弃远端孔位，或增加整备批次。':g.trial?'每次整备随机换六种，最早要等下一批。':'查看清单。即使摊摊出货，当前批次也无法凑齐这些物品。';
 }else if(!g.trial&&g.i===0&&h===0){
   focus='自己开第二孔，队友分头找宝石';note=`若遇到剑气，花 ${item.q1.price} C 买下。P2 代买弹道，P3 代买撕裂。另留 ${item.awl.price} C 找刻印凿，余 ${n.remain} C。`;
 }else if(n.received){
   focus=`队友帮买 ${numeral(n.received)}，锻具自付 ${numeral(n.fee)}`;
   note=`${people.filter(z=>z!==h).map(z=>who(z)+' 代买 '+numeral(sum(lines.filter(l=>l.owner===h&&l.pay===z).map(l=>l.cost)))).join('，')}。按采购清单交接。`;
 }else{
   focus=n.gift?`已替队友买了 ${numeral(n.gift)}`:`${n.lit} 颗生效，余 ${numeral(n.remain)}`;
   note=n.gift?'代买的物品先到你的背包，按 P 选中后放到地上。':levels.some((_,i)=>rec[i+1]===actual)?rec[4]:'点核心换招式，点小槽选宝石。切换核心会保留本行宝石。';
 }
 el('work').innerHTML=plan+`<div class="spells">${board}</div><div class="rowcost"><span>货品原价 <b>${numeral(gearvalue(kits)-n.holes*item.awl.price-n.hammers*item.mallet.price)}</b></span><span title="刻印凿与余烬锤均由本人购入">凿 ×${n.holes}　锤 ×${n.hammers}　<b>${numeral(n.fee)}</b></span><span>生效 <b>${n.lit} 颗</b></span>${btn('reset',0,'还原初始','link')}</div>
 <div class="advice"><div><b class="${n.fee>n.money||n.pending||n.grey||n.remain<0?'bad':''}">${focus}</b><p>${note}</p></div>${single(g)?btn('route',0,'查看赏金'):btn('auto',0,'分配代购','',`title="只重新分配本角色的装备采购，保留另外两人的配装"`)}</div>`;
 renderMarket(notes);
}
function choices(t,row){
 const core=row[0][0];
 if(t===0)return all.filter(a=>a.kind===0).sort((a,b)=>a.rank-b.rank||a.icon-b.icon);
 if(t===1)return all.filter(a=>a.kind===1&&a.hero===h&&a.slot===r);
 let list=all.filter(a=>a.kind===2&&a.parent===core);
 const v=row[j]&&item[row[j][0]];
 if(v&&v.kind===2&&v.parent!==core)list.unshift(v);
 return list;
}
function renderMarket(notes=bills(g).notes){
 if(single(g))payer=h;
 const row=g.teams[h][r],existing=row[j],core=item[row[0][0]];
 if(!choices(cat,row).some(a=>a.id===pick)){pick=choices(cat,row)[0].id;pathRank=0;}
 const a=item[pick],coreFocus=cat===1,focus=coreFocus?0:j,was=row[focus],unchanged=was&&was[0]===pick;
 if(a.kind!==0||!pathRank||pathRank>=a.rank)pathRank=0;
 const draftPair=asEntry(pick,a.price?payer:h,pathRank);
 const routeChanged=unchanged&&pathRank!==(was[2]||0);
 const gap=reason(row,focus,pick);
 const items=choices(cat,row).filter(opt=>cat!==0||opt.rank===a.rank).map(opt=>{
    const conflict=reason(row,focus,opt.id);
    const label=opt.name+(conflict?' · '+conflict:'');
    const badge=opt.price?opt.price+' C':'初始';
    const current=was&&was[0]===opt.id;
    const second=conflict?'灰槽':current?'已选入':cat===2?'专属宝石':opt.price?'替换核心':'随身';
    return btn('offer',opt.id,`${icon(opt,cat===0?27:34)}<span><b>${opt.name}</b>${cat===0?conflict?'<sup>灰</sup>':'':`<small>${second}</small>`}</span><em>${badge}</em>`,`${conflict?'unfit':''} ${opt.id===pick?'selected':''}`,`aria-label="${label} ${badge}" aria-pressed="${opt.id===pick}" title="${label}"`)
 }).join('');
 const testing=copy(g);
 testing.teams[h][r][focus]=draftPair;
 const bill=bills(testing);
 const purchase=bill.lines.find(l=>l.r===r&&l.j===focus&&l.owner===h);
 const inc=bill.notes[h].fee-notes[h].fee;
 const previewUnlit=bill.notes[h].grey;
 let warnings=[];
 if(gap)warnings.push('未生效 · '+gap);
 if(coreFocus&&previewUnlit>notes[h].grey)warnings.push('切换后新增 '+(previewUnlit-notes[h].grey)+' 个灰槽');
 if(groupRequired(a))warnings.push('只有组队时行商才会出售');
 else if(purchase?.lack)warnings.push(single(g)?'超出批次上限，请等下一批':'超出批次上限，请换人代购或增加补货批次');
 if(bill.notes[h].holes>bill.notes[h].maxAwls||bill.notes[h].hammers>bill.notes[h].visits)warnings.push('当前批次的锻具不足');
 if(inc>0)warnings.push(`${who(h)} 另需 ${numeral(inc)} 购买锻具`);
 if(bill.notes[h].remain<0)warnings.push(`${who(h)} 差 ${numeral(-bill.notes[h].remain)}`);
 if(payer!==h&&bill.notes[payer].remain<0)warnings.push(`${who(payer)} 差 ${numeral(-bill.notes[payer].remain)}`);
 if(!warnings.length)warnings.push(coreFocus?'更换核心会保留本行的宝石。':unchanged?'已生效 · '+(payer===h?'本人购买':player(payer)+' 代购'):'可以生效 · 只强化本行'+core.name);
 const caption=gap||purchase?.lack||bill.notes[h].remain<0||bill.notes[payer].remain<0||previewUnlit>notes[h].grey;
 let label=coreFocus?'换入核心':'放入第 '+focus+' 格';
 if(gap)label='仍然放入';
 if(unchanged)label=routeChanged?'更新淬炼计划':was[1]===payer?'已在方案中':'调整付款人';
 if(!unchanged&&inc>0)label+=' · 锻具 '+inc+' C';
 const tabs=[[1,'核心'],[2,'专属'],[0,'通用']].map(([index,title])=>btn('cat',index,title,active(cat===index),`aria-pressed="${cat===index}"`)).join('');
 const payUI=`<div class="payments"><em>付款人</em>${people.map(p=>btn('payer',p,`${who(p)} ${p===h?'自己':faces[p]}`,payer===p?'chosen':'',`aria-pressed="${payer===p}"`)).join('')}</div>`;
 const gradeUI=cat===0?`<div class="grades">${[1,2,3].map(n=>btn('rank',n,rankName[n],active(a.rank===n),'aria-pressed="'+(a.rank===n)+'"')).join('')}</div>`:'';
 const pathUI=cat===0&&a.rank>1?`<div class="paths">${Array.from({length:a.rank},(_,i)=>a.rank-i).map(z=>{
    const from=grade(a,z),cost=from.price+(a.rank-z)*item.mallet.price;
    const s=z===a.rank?'直接购买':rankName[z]+' ＋ '+(a.rank-z)+' 锤';
    return btn('path',z,s+' · '+cost+' C',active((pathRank||a.rank)===z),'aria-pressed="'+((pathRank||a.rank)===z)+'"')
 }).join('')}</div><small class="estimate">${pathRank?who(payer)+' 买'+rankName[pathRank]+'宝石，'+who(h)+' 自备 '+(a.rank-pathRank)+' 柄余烬锤，装入后淬炼。':'总价含锤。换成淬炼路线时，锤由装配者自己购买。'}</small>`:'';
 const detail=`<div class="inspect">${pathUI}<div class="detailhead">${icon(a,45)}<div><h3>${a.name}</h3><em>${a.tag}</em></div><b>${purchase?numeral(purchase.cost+item.mallet.price*hammers(draftPair)):'初始'}</b></div>
   <p>${a.desc}</p><div class="status ${caption?'bad':''}">${warnings.join('　·　')}${purchase?.discount?'　·　铸模省 10 C':''}</div>
   ${a.price&&!single(g)?payUI:''}<div class="split">${focus&&existing?btn('remove',focus,'清空此格','outline'):''}
   ${btn('put',focus,label,gap?'gold':'primary',unchanged&&!routeChanged&&was[1]===payer?'disabled':'')}</div></div>`;
 el('market').innerHTML=`<div class="target"><h2>${poses[r]}　·　${core.name}</h2><span>${focus?'第 '+focus+' 格　/　4':'核心槽'}</span></div><div class="tabs">${tabs}</div>${gradeUI}
 <div class="goods ${cat===0?'compact':''}">${items}</div>${detail}`;
}
const dlg=el('dlg');
function modal(title,main,tail,keep=false){
 const prev=keep?dlg.scrollTop:0;
 dlg.innerHTML=`<div class="dhead"><h2 id="dt">${title}</h2>${btn('close',0,svg('cross'),'close','aria-label="关闭"')}</div><div class="dcontent">${main}</div>${tail?`<div class="dbottom">${tail}</div>`:''}`;
 if(!dlg.open)dlg.showModal();
 dlg.scrollTop=prev;
}
const pickedSeats=()=>editSeat===3?people:[editSeat];
function routeDialog(keep=true) {
 if(draft.trial){
    const bounties=prize(draft);
    const steps=[db.start,...bounties].map((pay,w)=>btn('wave',w,`<span>${waveName(draft,w)}</span><b>${w?'+':''}${pay} C</b><strong>${balance(draft,w)} C</strong><span>${'累计 '+(w+1)+' 批'}</span>`,active(draft.wave===w),'aria-pressed="'+(draft.wave===w)+'"')).join('');
    return modal(trialName(draft)+' · 赏金明细',`<p>${single(draft)?'三份方案分别试算，每位英雄只花自己的钱。':'每人独立领赏，队友能代买商品。锤和凿只能自己购买。'} 试炼不带入白帆渡信物。</p>
      <div class="ledger"><div><span>整备</span><span>本次</span><span>累计</span><span>补货</span></div>${steps}</div>
      <p>整备时更换一批随机货物。每批六种，开场只有一个可买核心。个人锻具要等刷到再买。这里按最有利的库存上限核算。</p>`,`<span>${waveName(draft,draft.wave)}　${numeral(balance(draft))}</span>${btn('close',0,'取消')}${btn('applyRoute',0,'使用此预算','primary')}`,keep);
 }

 const base=editSeat===3?h:editSeat,values=draft.route[base],money=bank(values),stage=journeys.findIndex(row=>String(values)===String(row));
 const selector=[3,0,1,2].map(z=>btn('seat',z,z===3?'三人同行':player(z),active(z===editSeat))).join('');
 const levels=journeys.map((s,i)=>btn('progress',i,zones[i]+' '+numeral(bank(s)),active(stage===i))).join('');
 const fields=income.map(([name,value,max],idx)=>`<div class="showline"><span>${name}　<small>${value?'+'+value+' C':'不含初始渡口'}</small></span>${btn('decr',idx,'−','','aria-label="减少'+name+'" '+(values[idx]===0?'disabled':''))}<b>${values[idx]}</b>${btn('incr',idx,'＋','','aria-label="增加'+name+'" '+(values[idx]===max?'disabled':''))}</div>`).join('');
 modal('行程与赏金',`<div class="choices">${selector}</div><p>${editSeat===3?'当前以 '+who(base)+' 为参照，同行调整会统一三人的路线。':'只改这一人。离头领太远漏领了钱，可以在这里减去。'} 起始每人 ${db.start} C。</p>
 <h3>行程预设</h3><div class="choices">${levels}</div><div class="countergrid">${fields}</div>
 <div class="totalrow"><span>目前预算　<b>${numeral(money)}</b></span><span>含渡口共 ${stalls(values)} 批货</span></div>
 <p>预计额外见到几批货，请用上面的「另看几批货」调整。八处候选地点每局开两至三家。次日回访、夜战结束各有新货，重复开关同一摊位不刷新。</p>
 <h3>双面铸模</h3><p>勾选携带信物的买家。首次购买专属省 10 C，替别人下单也会用掉折扣。</p>
 <div class="choices">${people.map(p=>`<label><input type="checkbox" data-mold="${p}" ${draft.mold[p]?'checked':''}>${player(p)}　</label>`).join('')}</div>`,
 `<span>${people.map(p=>who(p)+' '+numeral(bank(draft.route[p]))).join('　')}</span>${btn('close',0,'取消')}${btn('applyRoute',0,'确认行程','primary')}`,keep);
}
function txtList(){
 const {notes}=bills(g);
 let txt=['《渡夜》@VERSION@　'+trialName(g)+(g.trial?'　'+waveName(g,g.wave):'　组队采购'),single(g)?'三份独立方案，只能本人购买。':'刻印凿和余烬锤本人买。宝石可代购，按 P 放到地上，队友靠近按 F。'];
 for(const p of people){
  const n=notes[p];
  txt.push('','【'+player(p)+'】 预算 '+numeral(n.money)+'，刻印凿 ×'+n.holes+'，余烬锤 ×'+n.hammers+'（共 '+numeral(n.fee)+'）'+'，买货 '+numeral(n.self+n.gift)+'，'+(n.remain<0?'还差 ':'余 ')+numeral(Math.abs(n.remain)));
  if(n.save>0)txt.push('双面铸模已计入，首颗专属省 10 C。');
  for(const target of [p,...people.filter(z=>z!==p)]){
    const list=n.bought.filter(a=>a.owner===target);
    if(list.length)txt.push((target===p?'买给自己':'代买给 '+player(target))+'　'+list.map(l=>l.a.name+' '+l.cost+' C'+(l.steps?' → '+who(l.owner)+' 用 '+l.steps+' 锤升至'+l.final.name:'')+(l.lack?groupRequired(l.a)&&single(g)?'（仅组队）':'（批次不足）':'')).join('、'));
  }
  for(const [ix,row] of g.teams[p].entries()){
     txt.push(poses[ix]+'　'+row.slice(0,open(row)+1).map((v,j)=>v?item[v[0]].name+(v[1]!==p?'〔'+who(v[1])+' 买〕':'')+(reason(row,j,v[0])?'〔未生效〕':''):'空').join(' / ')+'　开 '+open(row)+' 格');
  }
 }
 return txt.join('\n');
}
function listDialog(keep=false){
 const {notes}=bills(g);
 let overall=sum(notes.map(x=>x.remain));
 const missing=sum(notes.map(x=>x.pending)),off=sum(notes.map(x=>x.grey)),low=notes.filter(x=>x.remain<0).length;
 const panels=people.map(p=>{
    const n=notes[p];
    let rows=n.bought.map(l=>`<div class="mini"><span>${icon(l.a,28)}${l.a.name}${l.steps?`<small> → ${rankName[l.final.rank]} · 锤 ×${l.steps}</small>`:''}${l.lack?'<small class="bad"> · '+(groupRequired(l.a)&&single(g)?'仅组队':'批次不足')+'</small>':''}${l.why?'<small class="bad"> · 灰槽</small>':''}</span><em>${who(l.owner)} · ${poses[l.r]}</em><b>${numeral(l.cost)}</b><select aria-label="${who(l.owner)} ${l.a.name} 付款人" ${single(g)?"disabled":""} data-pay="${l.owner}-${l.r}-${l.j}">${people.map(a=>`<option value="${a}" ${a===p?'selected':''}>${who(a)} 付</option>`).join('')}</select></div>`).join('');
    return `<h3>${player(p)}　<span class="${n.remain<0?'bad':''}">${n.remain<0?'还差':'余'} ${numeral(Math.abs(n.remain))}</span></h3><p>刻印凿 ×${n.holes}　余烬锤 ×${n.hammers}　共 ${numeral(n.fee)}　自购 ${numeral(n.self)}${single(g)?"":"　代买 "+numeral(n.gift)}${n.save?'　铸模已省 10 C':''}</p>${rows||'<p>没有采购任务。</p>'}`;
 }).join('');
 if(single(g))return modal('单人试炼 · 三份方案',`<div class="totalrow"><b>${waveName(g,g.wave)}</b><span>每人独立试算 ${numeral(balance(g))}</span></div>
 <p>每一份方案对应一场单人试炼，三位英雄各自购买。其他方案的余款不能抵扣本场开销。</p>${panels}`,
 `${btn('code',0,'配装码')}${btn('export',0,'复制清单','gold')}${btn('close',0,'完成','primary')}`,keep);
 modal('三人采购清单',`<div class="totalrow"><b>全队${overall<0?'还差':'余'} ${numeral(Math.abs(overall))}</b><span class="${low||missing||off?'bad':''}">${[low?low+' 人超支':'',missing?missing+' 件需再补货':'',off?off+' 格未生效':''].filter(Boolean).join(' · ')||'预算可行，仍需找到对应货物'}</span></div>
 <p>按谁付钱分组。右侧可以改付款人。代买时在商店选收货人的席位，买入背包后按 P 放到地上。刻印凿与余烬锤一律由装配者自己买。</p>${panels}`,
 `${btn('code',0,'配装码')}${btn('export',0,'复制清单','gold')}${btn('close',0,'完成','primary')}`,keep);
}
function codeDialog(){
 modal('保存或导入配装',`<p>配装码包括三份配装、各人的路线和代购分工，只能在这份配装簿中使用。复制留存，或用另一份配装码替换下方内容。</p><textarea id="code" aria-label="配装码" spellcheck="false" maxlength="12000">${shareId()}</textarea><p id="msg" role="status"></p>`,
 `${btn('list',0,'返回')}${btn('copy','code','复制配装码','gold')}${btn('import',0,'导入','primary')}`);
}
function exportDialog(){
 modal(single(g)?'单人试炼清单':'交给队友的清单',`<textarea id="text" rows="18" readonly aria-label="采购清单">${txtList()}</textarea><p id="msg" role="status"></p>`,btn('list',0,'返回')+btn('copy','text','再复制一次','gold'));
 copyText('text');
}
async function copyText(id){
 const tx=el(id),notice=el('msg');tx.focus();tx.select();
 let ok=false;
 try{ok=document.execCommand('copy')}catch{}
 if(!ok)try{await navigator.clipboard.writeText(tx.value);ok=true}catch{}
 notice.textContent=ok?'已复制。':'已选中全文，按 Ctrl + C 或长按复制。';
}
function help(){
 modal('配装簿怎么算',`<h3>先选玩法，再安排配装</h3>
  <p>左上可切换雾钟远征、单人四波、三人六波。试炼点波数查看每次整备的预算，点击金额查看赏金明细。切到单人后保留配装，改为全部自购。点撤销可回到切换前的采购分工。</p>
 <p>选队员，在四行中点核心换招，点小孔选宝石。每行第一孔已开，选择后面的孔会自动计算刻印凿。更换核心时，原有宝石保留。</p>
 <h3>自己买锻具，队友帮买宝石</h3>
 <p>刻印凿每枚 ${item.awl.price} C，开一孔。余烬锤每柄 ${item.mallet.price} C，淬炼一阶。锻具均绑定本人。选择寒月或烬金时可比较直购与淬炼的费用。若由 P2 代买给 P1，P2 出宝石钱，P1 自己买锤。</p>
 <p>「分配代购」只会调整当前角色的采购任务，保留队友的其他计划。单人试炼独立核算。资金条依次为本人锻具、本人装备和代购。若有双面铸模，第一次购买专属省 10 C。</p>
 <h3>货物与批次</h3>
 <p>每批随机六种货。开局有一个买得起的核心，其他摊位有零至两个。代购和自购用同一批货。浅区和起步摊位刷到刻印凿时只有一枚，深入后可能有两枚，终战前最多三枚。按件付钱。</p>
 <p>本簿按预计批数核算理想上限，勾选的目标不保证出现。远征行程可以单独调整批次。全开十六孔需要 12 枚凿，先留 ${item.awl.price*12} C。换装和清空只修改计划，游戏内不退款。</p>
 <h3>未生效的格子也占位</h3><p>同一行最多两颗同类通用或一颗同名专属生效。弹道装入剑刃风暴会变灰。F3 可进试招场，F1 可用两名模拟队友练习交接。</p>`,btn('close',0,'知道了','primary'));
}
function scrollToPanel(id) {
 if(window.matchMedia('(max-width:955px)').matches)el(id).scrollIntoView({block:'start',behavior:'instant'});
}
function chooseTab(t){
 const row=g.teams[h][r];
 if(t===1){selectSlot(r,0);return;}
 if(!j){const space=row.findIndex((v,i)=>i&&v===null);j=space>0?space:1;}
 cat=t;
 const list=choices(t,row),at=row[j];
 const match=at&&list.find(x=>x.id===at[0]);
 pick=(match||list[0]).id;payer=match?at[1]:h;pathRank=match?at[2]||0:0;
}
document.addEventListener('change',e=>{
 const target=e.target;
 if(target.id==='play'){
    const trial=Number(target.value);
    change(()=>{
      const oldTrial=g.trial;
      g.trial=trial;g.wave=trial?Math.min(oldTrial?(g.wave||0):0,prize(g).length):0;
      if(single(g))g.teams.forEach((kit,owner)=>kit.forEach(row=>row.forEach(pair=>{if(pair)pair[1]=owner})));
    });
    selectSlot(r,j);render();tell(single(g)?'三份单人方案已改为自购。撤销可恢复原分工。':trial?'已启用六波赏金。点波数查看整备预算。':'已恢复远征行程与信物。');
 }else if(target.id==='plan'){
    change(()=>g.styles[h]=+target.value,false);
    render();
    tell('已选「'+plans[h*4+g.styles[h]][0]+'」，点起步、成形或满配套用。');
 }else if(target.dataset.mold!==undefined)draft.mold[+target.dataset.mold]=target.checked;
 else if(target.dataset.pay){
    const [owner,rr,jj]=target.dataset.pay.split('-').map(Number);
    change(()=>g.teams[owner][rr][jj][1]=+target.value);
    selectSlot(r,j);render();listDialog(true);
 }
});
function handle(b){
 const action=b.dataset.act,v=b.dataset.v,x=Number(v);
 switch(action){
 case 'close':dlg.close();return;
 case 'wave':draft.wave=x;routeDialog();return;
 case 'step':change(()=>g.wave=x);break;
 case 'route':draft=copy(g);editSeat=g.route.every(v=>String(v)===String(g.route[h]))?3:h;routeDialog(false);return;
 case 'seat':editSeat=x;routeDialog();return;
 case 'progress':pickedSeats().forEach(s=>draft.route[s]=copy(journeys[x]));routeDialog();return;
 case 'incr':
 case 'decr':{
    const next=copy(draft.route[editSeat===3?h:editSeat]);
    next[x]=Math.min(income[x][2],Math.max(0,next[x]+(action==='incr'?1:-1)));
    if(x===6&&!next[6]){next[5]=0;next[7]=0}
    if(next[5]||next[7])next[6]=1;
    pickedSeats().forEach(s=>draft.route[s]=copy(next));routeDialog();return;
 }
 case 'applyRoute':change(()=>{g.route=draft.route;g.show=draft.show;g.mold=draft.mold;if(g.trial)g.wave=draft.wave});dlg.close();break;
 case 'guide':help();return;
 case 'list':listDialog();return;
 case 'code':codeDialog();return;
 case 'export':exportDialog();return;
 case 'copy':copyText(v);return;
 case 'import':{
   try{
     const str=el('code').value.trim();
     if(!str.startsWith('DY42.')||str.length>12000)throw Error();
     const newG=JSON.parse(atob(str.slice(5))), converted=convertOldPlan(newG);
     if(!valid(newG))throw Error();
     change(()=>g={v:1,trial:modeOf(newG),wave:newG.wave||0,route:newG.route,mold:newG.mold,styles:newG.styles,show:newG.show,i:-1,teams:newG.teams},false);
     h=0;selectSlot(0,0);dlg.close();tell(converted?'已移除旧版停用的格子内容，请核对预算和货物批次。':'三人的配装和预算已还原。');
   }catch{el('msg').textContent='配装码不完整或版本不匹配，原配装没有改变。';return}
   break;
 }
 case 'scene':change(()=>g=scene(x),false);h=0;selectSlot(0,x===0?1:0);break;
 case 'person':h=x;selectSlot(0,0);break;
 case 'apply':{
   change(()=>g.teams[h]=parseKit(plans[h*4+g.styles[h]][x+1],h));selectSlot(0,0);
   tell('已按本人付款套用「'+plans[h*4+g.styles[h]][0]+' · '+levels[x]+'」'+(single(g)?'。':'。可点分配代购。'));break;
 }
 case 'reset':change(()=>g.teams[h]=copy(defaultKits[h]));selectSlot(0,0);break;
 case 'auto':{
   const clone=copy(g),msg=assign(clone,h);
   if(msg){tell(msg);return;}
   change(()=>g.teams[h]=clone.teams[h]);selectSlot(r,j);
   const n=bills(g).notes[h];
   tell(n.received?'采购清单已更新，队友代买 '+numeral(n.received)+'。':'预算与批次上限允许自购。还需在摊位找到实物。');break;
 }
 case 'undo':if(!history.length)return;g=history.pop();selectSlot(0,0);save();tell('已撤销。');break;
 case 'slot':{const [line,col]=v.split('-').map(Number);selectSlot(line,col);render();scrollToPanel('market');return}
 case 'cat':chooseTab(x);break;
 case 'offer':{
    pick=v;const current=g.teams[h][r][j];payer=current&&current[0]===v?current[1]:h;pathRank=current&&current[0]===v?current[2]||0:0;
    renderMarket();return;
 }
 case 'rank':{
    pick=grade(item[pick],x).id;
    const current=g.teams[h][r][j];
    pathRank=current&&current[0]===pick?current[2]||0:0;
    renderMarket();return;
 }
 case 'path':pathRank=x===item[pick].rank?0:x;renderMarket();return;
 case 'payer':payer=x;renderMarket();return;
 case 'put':{
    const existing=g.teams[h][r][j],same=existing&&existing[0]===pick;
    change(()=>g.teams[h][r][j]=asEntry(pick,item[pick].price?payer:h,pathRank));
    const why=reason(g.teams[h][r],j,pick);
    tell(why?'已放入灰槽。'+why:same?'已更新采购方式，付款人 '+player(payer):'已选入「'+item[pick].name+'」');
    render();scrollToPanel('work');return;
 }
 case 'remove':if(j===0)return;change(()=>g.teams[h][r][j]=null);selectSlot(r,j);render();scrollToPanel('work');return;
 default:return;
 }
 render();
}
document.addEventListener('click',ev=>{
 const button=ev.target.closest('button[data-act]');if(!button||button.disabled)return;
 handle(button);
 if(ev.detail===0&&!dlg.open&&!button.isConnected){
   const candidates=[...document.querySelectorAll('button[data-act]')];
   const focus=candidates.find(b=>b.dataset.act===button.dataset.act&&b.dataset.v===button.dataset.v&&!b.disabled);
   if(focus)focus.focus({preventScroll:true});
 }
});
selectSlot(0,1);render();save();
})();
