(() => {
'use strict';
const $=s=>document.querySelector(s), el=id=>document.getElementById(id);
const {c:db,p:plans}=JSON.parse(el('cfg').textContent), all=db.items;
const item=Object.fromEntries(all.map(a=>[a.id,a])), people=[0,1,2], faces=['主宰','卓尔游侠','破晓辰星'], poses=['普攻','技能','大招','冲刺'], keycaps=['Q','E','R','空格'], levels=['起步','成形','满配'];
const scenarios=['渡口赠宝','三人成形','合养绯雨','全开十六格'];
const zones=['落地','铸坊','过夜','终战','全收'];
const income=[['精英营地',db.elite,4],['铸坊',db.forge,3],['黑铁要塞',db.commander,1],['熔岩祭坛',db.priest,1],['巨兽巢',db.beast,1],['次日反攻',db.raid,2],['第一夜',db.night1,1],['第二夜',db.night2,1],['另访完整货架',0,2]];
const journeys=[[0,0,0,0,0,0,0,0,0],[0,1,0,0,0,0,0,0,0],[0,1,1,0,1,2,1,0,0],[3,1,1,1,1,2,1,1,1],[4,3,1,1,1,2,1,1,2]];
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
const stalls=r=>r[1]+r[2]+r[3]+r[4]+r[6]+r[7]+r[8];
const shelf=(a,ex)=>{
 if(a.price===0)return true;
 if(a.kind===0)return 'ncadstlg'.includes(a.id);
 const p=a.kind===1?a:item[a.parent];
 return !p.price||p.slot===0&&p.id!=='q4'||p.slot===ex&&p.id.endsWith('2');
};
function reason(row,j,k) {
 if(!k||!j)return '';
 const a=item[k],c=item[row[0][0]];
 if(a.kind===2&&a.parent!==c.id)return `仅「${item[a.parent].name}」生效`;
 if(a.kind===0&&!c.valid.includes(k))return a.grey;
 const count=row.slice(1,j).filter(x=>x&&x[0]===k).length;
 if(a.kind===2&&count>0)return '一行只能生效一颗同名专属宝石。';
 if(a.kind===0&&count>1)return '一行最多生效两颗同名通用宝石。';
 if(k==='q14'&&!row.some(x=>x&&x[0]==='n'))return '本行还要装数量＋1，才有侧边剑气可以合拢。';
 return '';
}
function open(row){let last=4;while(last>1&&!row[last])last--;return last}
function locks(row){return sum(db.slots.slice(0,open(row)-1))}
const gearvalue=g=>sum(g.map(row=>sum(row.filter(Boolean).map(([id])=>item[id].price))+locks(row)));
function bills(g) {
 const notes=people.map(h=>({money:lineCost(g,h),fee:sum(g.teams[h].map(locks)),self:0,gift:0,received:0,save:0,pending:0,grey:0,lit:0,visits:g.trial?g.wave:stalls(g.route[h]),bought:[],supply:{}})), lines=[];
 for(const owner of people)g.teams[owner].forEach((row,r)=>row.forEach((entry,j)=>{
    if(!entry)return;
    const [id,pay]=entry,a=item[id],n=notes[pay],to=notes[owner],why=reason(row,j,id);
    if(j)to[why?'grey':'lit']++;
    if(!a.price)return;
    const discount=!g.trial&&g.mold[pay]&&a.kind===2&&n.save===0?10:0;
    const count=n.supply[id]=(n.supply[id]||0)+1;
    const lack=count>n.visits+Number(shelf(a,g.show));
    const cost=a.price-discount;
    const line={owner,r,j,pay,a,why,cost,discount,lack};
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
 const opts=(p,a)=>notes[p].visits+Number(shelf(a,g.show));
 if(pay[h].free<0)return `开槽就差 ${numeral(-pay[h].free)}。这笔钱只能本人出。`;
 const target=lines.filter(l=>l.owner===h);
 if(!target.length)return '这套装备没有需要购买的货品。';
 for(const l of lines)if(l.owner!==h){
    const b=pay[l.pay],a=l.a;
    b.limits[a.id]=(b.limits[a.id]||0)+1;
    b.free-=a.price;
    if(a.kind===2&&b.disc){b.free+=10;b.disc=false;}
    if(b.limits[a.id]>opts(l.pay,a))return '其他配装已经超出货架库存，先调整采购清单。';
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
      const b=pay[p],disc=b.disc&&a.kind===2,amount=a.price-(disc?10:0),used=b.limits[a.id]||0;
      if(used>=opts(p,a)||amount>b.free)continue;
      b.free-=amount;if(disc)b.disc=false;b.limits[a.id]=used+1;result[i]=p;
      if(explore(i+1))return true;
      b.limits[a.id]=used;b.free+=amount;if(disc)b.disc=true;
    }
    return false;
 }
 if(!explore(0))return '暂未找到分法。检查限购、余款或增加完整货架。';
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
       if(!size(pair,2)||typeof pair[0]!=='string'||!Object.hasOwn(item,pair[0])||!people.includes(pair[1]))return false;
       if(single(g)&&pair[1]!==h)return false;
       const a=item[pair[0]];
       return j===0?a.kind===1&&a.hero===h&&a.slot===idx&&(a.price>0||pair[1]===h):a.kind!==1;
     }));
 });
}
const storageKey='duye422.port.budget.v1';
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
       }else if(i>0&&/^(q3|d1)[1-4]$/.test(pair[0])&&people.includes(pair[1])){
          row[i]=null;converted=true;
       }
     });
   }
 }
 return converted;
}
let g=scene(0),h=0,r=0,j=1,cat=0,pick='n',payer=1,history=[],timer=null,draft=null,editSeat=3;
try{const saved=JSON.parse(localStorage.getItem(storageKey)||localStorage.getItem('duye42.port.budget.v1'));convertOldPlan(saved);if(valid(saved))g=saved;}catch{}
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
 payer=v?v[1]:h;
}
function icon(a,size=34){
 if(typeof a==='string')a=item[a];
 if(a.id==='q0'||a.id==='d0')return '<i class="ic baseMove" aria-hidden="true" style="--z:'+size+'px;--move:var(--'+(a.id==='q0'?'blade':'roll')+')"></i>';
 return `<i class="ic" aria-hidden="true" style="--z:${size}px;--xx:${(a.icon%16)*100/15}%;--yy:${Math.floor(a.icon/16)*100/15}%"></i>`;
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
    <span class="account"><em>开槽 ${a.fee}</em><span>自购 ${a.self}</span>${single(g)?'':'<span>代买 '+a.gift+'</span>'}<span>${a.pending?`<b class="bad">缺货 ${a.pending}</b>`:a.grey?`<b class="bad">灰槽 ${a.grey}</b>`:`已用 ${a.spent} / ${a.money}`}</span></span>`,active(t===h),`aria-pressed="${t===h}"`);
 }).join('');
 const style=g.styles[h],rec=plans[h*4+style],actual=snap(h);
 const plan=`<div class="plan"><div class="role"><h2>${faces[h]}</h2></div><select aria-label="推荐搭配" id="plan">${plans.slice(4*h,4*h+4).map((p,i)=>`<option value="${i}" ${i===style?'selected':''}>${p[0]}</option>`).join('')}</select>
 <div class="choices">${levels.map((s,i)=>btn('apply',i,s,active(rec[i+1]===actual),`title="应用${s}方案，总价 ${numeral(gearvalue(parseKit(rec[i+1],h)))}"`)).join('')}</div></div>`;
 const board=kits.map((row,i)=>`<div class="lane ${i===r?'focus':''}"><div class="num">${poses[i]}<kbd>${keycaps[i]}</kbd></div>${row.map((v,l)=>{
    const a=v&&item[v[0]],why=v&&reason(row,l,v[0]),on=i===r&&l===j,free=l<=open(row);
    const text=a?a.name:free?'空槽':numeral(db.slots[l-2]);
    const label=poses[i]+(l?'第 '+l+' 格':'核心')+' · '+text+(why?' · 未生效 · '+why:'')+(v&&a.price?' · '+player(v[1])+' 购买':'');
    const gift=v&&v[1]!==h?`<span class="donor">${who(v[1])}</span>`:'';
    const content=l===0?`${icon(a,44)}<span><b>${text}</b><small>${price(a)}</small></span>`:`${a?icon(a,39):svg(free?'plus':'lock')}<span>${why?'灰 · ':''}${text}</span>`;
    return btn('slot',i+'-'+l,gift+content,`${on?'selected':''} ${l===0?'core':!a?free?'empty plus':'empty':why?'dormant':''}`,`title="${label}" aria-label="${label}" aria-pressed="${on}"`)
 }).join('')}</div>`).join('');
 let focus='';let note='';
 if(n.fee>n.money){
   focus=`开槽还缺 ${numeral(n.fee-n.money)}`;note=single(g)?'减少最右边的宝石，或等下一波赏金。':'物品可以代买。减少最右边的宝石，或为这名队员增加赏金。';
 }else if(n.grey){
   focus=`${n.grey} 颗宝石未生效`;note='点灰色格子看原因，换掉它或更换本行核心。';
 }else if(n.remain<0){
   focus=`${single(g)?faces[h]:'这位队员'}还缺 ${numeral(-n.remain)}`;note=single(g)?'单人只能花自己的钱。减少一颗宝石，或查看后续波次的预算。':'请队友分担购物。自己的代购任务也可以在采购清单里转给别人。';
 }else if(n.pending||lines.some(l=>l.owner===h&&l.lack)){
   focus=g.trial?(g.wave===prize(g).length?'本局货架不足':'下一波后再补货'):'需要再找一家商人';note=g.trial?'每次整备，同款每人限购一次。第一波结束后货架补齐。':'检查采购清单里的缺货项。同一件货，每位队员在同一家店只能买一次。';
 }else if(!g.trial&&g.i===0&&h===0){
   focus='两颗宝石，自己开第二格';note=`P2 送数量，P3 送撕裂。${item.q1.price} C 买剑气，铸坊赏金到账后再付 ${db.slots[0]} C 开槽，余 ${n.remain} C。`;
 }else if(n.received){
   focus=`队友帮买 ${numeral(n.received)}，开槽自付 ${numeral(n.fee)}`;
   note=`${people.filter(z=>z!==h).map(z=>who(z)+' 代买 '+numeral(sum(lines.filter(l=>l.owner===h&&l.pay===z).map(l=>l.cost)))).join('，')}。按采购清单交接。`;
 }else{
   focus=n.gift?`已替队友买了 ${numeral(n.gift)}`:`${n.lit} 颗生效，余 ${numeral(n.remain)}`;
   note=n.gift?'代买的物品先到你的背包，按 P 选中后放到地上。':levels.some((_,i)=>rec[i+1]===actual)?rec[4]:'点核心换招式，点小槽选宝石。切换核心会保留本行宝石。';
 }
 el('work').innerHTML=plan+`<div class="spells">${board}</div><div class="rowcost"><span>装备原价 <b>${numeral(gearvalue(kits)-n.fee)}</b></span><span>开槽 <b>${numeral(n.fee)}</b></span><span>生效 <b>${n.lit} 颗</b></span>${btn('reset',0,'还原初始','link')}</div>
 <div class="advice"><div><b class="${n.fee>n.money||n.pending||n.grey||n.remain<0?'bad':''}">${focus}</b><p>${note}</p></div>${single(g)?btn('route',0,'查看赏金'):btn('auto',0,'分配代购','',`title="只重新分配本角色的装备采购，保留另外两人的配装"`)}</div>`;
 renderMarket(notes);
}
function choices(t,row){
 const core=row[0][0];
 if(t===0)return all.filter(a=>a.kind===0);
 if(t===1)return all.filter(a=>a.kind===1&&a.hero===h&&a.slot===r);
 let list=all.filter(a=>a.kind===2&&a.parent===core);
 const v=row[j]&&item[row[j][0]];
 if(v&&v.kind===2&&v.parent!==core)list.unshift(v);
 return list;
}
function renderMarket(notes=bills(g).notes){
 if(single(g))payer=h;
 const row=g.teams[h][r],existing=row[j],core=item[row[0][0]];
 if(!choices(cat,row).some(a=>a.id===pick))pick=choices(cat,row)[0].id;
 const a=item[pick],coreFocus=cat===1,focus=coreFocus?0:j,was=row[focus],unchanged=was&&was[0]===pick;
 const gap=reason(row,focus,pick);
 const items=choices(cat,row).map(opt=>{
    const conflict=reason(row,focus,opt.id);
    const label=opt.name+(conflict?' · '+conflict:'');
    const badge=opt.price?opt.price+' C':'初始';
    const current=was&&was[0]===opt.id;
    const availability=notes[payer].visits||shelf(opt,g.show);
    const second=conflict?'灰槽':current?'已选入':!availability?'后续商人':cat===2?'专属宝石':opt.price?'替换核心':'随身';
    return btn('offer',opt.id,`${icon(opt,cat===0?27:34)}<span><b>${opt.name}</b>${cat===0?conflict?'<sup>灰</sup>':'':`<small>${second}</small>`}</span><em>${badge}</em>`,`${conflict?'unfit':''} ${opt.id===pick?'selected':''}`,`aria-label="${label} ${badge}" aria-pressed="${opt.id===pick}" title="${label}"`)
 }).join('');
 const testing=copy(g);
 testing.teams[h][r][focus]=[pick,a.price?payer:h];
 const bill=bills(testing);
 const purchase=bill.lines.find(l=>l.r===r&&l.j===focus&&l.owner===h);
 const inc=bill.notes[h].fee-notes[h].fee;
 const previewUnlit=bill.notes[h].grey;
 let warnings=[];
 if(gap)warnings.push('未生效 · '+gap);
 if(coreFocus&&previewUnlit>notes[h].grey)warnings.push('切换后新增 '+(previewUnlit-notes[h].grey)+' 个灰槽');
 if(purchase?.lack)warnings.push(g.trial?g.wave===0&&!shelf(a,g.show)?'首波后有售':'本波缺货，每波每人同款限购一次':'这名买家需要多访一家行商');
 if(inc>0)warnings.push(`${who(h)} 需再付 ${numeral(inc)} 开槽`);
 if(bill.notes[h].remain<0)warnings.push(`${who(h)} 差 ${numeral(-bill.notes[h].remain)}`);
 if(payer!==h&&bill.notes[payer].remain<0)warnings.push(`${who(payer)} 差 ${numeral(-bill.notes[payer].remain)}`);
 if(!warnings.length)warnings.push(coreFocus?'更换核心会保留本行的宝石。':unchanged?'已生效 · '+(payer===h?'本人购买':player(payer)+' 代购'):'可以生效 · 只强化本行'+core.name);
 const caption=gap||purchase?.lack||bill.notes[h].remain<0||bill.notes[payer].remain<0||previewUnlit>notes[h].grey;
 let label=coreFocus?'换入核心':'放入第 '+focus+' 格';
 if(gap)label='仍然放入';
 if(unchanged)label=was[1]===payer?'已在方案中':'调整付款人';
 if(!unchanged&&inc>0)label+=' · 开槽 '+inc+' C';
 const tabs=[[1,'核心'],[2,'专属'],[0,'通用']].map(([index,title])=>btn('cat',index,title,active(cat===index),`aria-pressed="${cat===index}"`)).join('');
 const payUI=`<div class="payments"><em>付款人</em>${people.map(p=>btn('payer',p,`${who(p)} ${p===h?'自己':faces[p]}`,payer===p?'chosen':'',`aria-pressed="${payer===p}"`)).join('')}</div>`;
 const detail=`<div class="inspect"><div class="detailhead">${icon(a,45)}<div><h3>${a.name}</h3><em>${a.tag}</em></div><b>${purchase?numeral(purchase.cost):'初始'}</b></div>
   <p>${a.desc}</p><div class="status ${caption?'bad':''}">${warnings.join('　·　')}${purchase?.discount?'　·　铸模省 10 C':''}</div>
   ${a.price&&!single(g)?payUI:''}<div class="split">${focus&&existing?btn('remove',focus,'清空此格','outline'):''}
   ${btn('put',focus,label,gap?'gold':'primary',unchanged&&was[1]===payer?'disabled':'')}</div></div>`;
 el('market').innerHTML=`<div class="target"><h2>${poses[r]}　·　${core.name}</h2><span>${focus?'第 '+focus+' 格　/　4':'核心槽'}</span></div><div class="tabs">${tabs}</div>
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
    const steps=[db.start,...bounties].map((pay,w)=>btn('wave',w,`<span>${waveName(draft,w)}</span><b>${w?'+':''}${pay} C</b><strong>${balance(draft,w)} C</strong><span>${w?'完整货架 × '+w:'起步货架'}</span>`,active(draft.wave===w),'aria-pressed="'+(draft.wave===w)+'"')).join('');
    return modal(trialName(draft)+' · 赏金明细',`<p>${single(draft)?'三份方案分别试算，每位英雄只花自己的钱。':'每人独立领赏，队友能代买商品。开孔只用本人手里的钱。'} 试炼不带入白帆渡信物。</p>
      <div class="ledger"><div><span>整备</span><span>本次</span><span>累计</span><span>补货</span></div>${steps}</div>
      <p>每次整备，同款每人限购一次。第一波后所有商品上架。预算含开局的 ${db.start} C，按已完成的波数累计。</p>
      <label>开场轮换商品<select id="showcase" aria-label="开场轮换商品">${['只计保底货品','技能第二核心','大招第二核心','冲刺第二核心'].map((s,i)=>`<option value="${i}" ${draft.show===i?'selected':''}>${s}</option>`).join('')}</select></label>`,`<span>${waveName(draft,draft.wave)}　${numeral(balance(draft))}</span>${btn('close',0,'取消')}${btn('applyRoute',0,'使用此预算','primary')}`,keep);
 }

 const base=editSeat===3?h:editSeat,values=draft.route[base],money=bank(values),stage=journeys.findIndex(row=>String(values)===String(row));
 const selector=[3,0,1,2].map(z=>btn('seat',z,z===3?'三人同行':player(z),active(z===editSeat))).join('');
 const levels=journeys.map((s,i)=>btn('progress',i,zones[i]+' '+numeral(bank(s)),active(stage===i))).join('');
 const fields=income.map(([name,value,max],idx)=>`<div class="showline"><span>${name}　<small>${value?'+'+value+' C':'钟楼 / 南望塔'}</small></span>${btn('decr',idx,'−','','aria-label="减少'+name+'" '+(values[idx]===0?'disabled':''))}<b>${values[idx]}</b>${btn('incr',idx,'＋','','aria-label="增加'+name+'" '+(values[idx]===max?'disabled':''))}</div>`).join('');
 modal('行程与赏金',`<div class="choices">${selector}</div><p>${editSeat===3?'当前以 '+who(base)+' 为参照，同行调整会统一三人的路线。':'只改这一人。离头领太远漏领了钱，可以在这里减去。'} 起始每人 ${db.start} C。</p>
 <h3>行程预设</h3><div class="choices">${levels}</div><div class="countergrid">${fields}</div>
 <div class="totalrow"><span>目前预算　<b>${numeral(money)}</b></span><span>渡口 ＋ ${stalls(values)} 个完整货架</span></div>
 <label>渡口轮换商品<select id="showcase" aria-label="渡口轮换商品">${['只计保底货品','技能第二核心','大招第二核心','冲刺第二核心'].map((s,i)=>`<option value="${i}" ${draft.show===i?'selected':''}>${s}</option>`).join('')}</select></label>
 <h3>双面铸模</h3><p>勾选携带信物的买家。首次购买专属省 10 C，替别人下单也会用掉折扣。</p>
 <div class="choices">${people.map(p=>`<label><input type="checkbox" data-mold="${p}" ${draft.mold[p]?'checked':''}>${player(p)}　</label>`).join('')}</div>`,
 `<span>${people.map(p=>who(p)+' '+numeral(bank(draft.route[p]))).join('　')}</span>${btn('close',0,'取消')}${btn('applyRoute',0,'确认行程','primary')}`,keep);
}
function txtList(){
 const {notes}=bills(g);
 let txt=['《渡夜》@VERSION@　'+trialName(g)+(g.trial?'　'+waveName(g,g.wave):'　组队采购'),single(g)?'三份独立方案，只能本人购买。':'每人自己开槽，代买后放在地上，接货人靠近按 F。'];
 for(const p of people){
  const n=notes[p];
  txt.push('','【'+player(p)+'】 预算 '+numeral(n.money)+'，开槽 '+numeral(n.fee)+'，买货 '+numeral(n.self+n.gift)+'，'+(n.remain<0?'还差 ':'余 ')+numeral(Math.abs(n.remain)));
  if(n.save>0)txt.push('双面铸模已计入，首颗专属省 10 C。');
  for(const target of [p,...people.filter(z=>z!==p)]){
    const list=n.bought.filter(a=>a.owner===target);
    if(list.length)txt.push((target===p?'买给自己':'代买给 '+player(target))+'　'+list.map(l=>l.a.name+' '+l.cost+' C'+(l.lack?'（缺货）':'')).join('、'));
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
    let rows=n.bought.map(l=>`<div class="mini"><span>${icon(l.a,28)}${l.a.name}${l.lack?'<small class="bad"> · 缺货</small>':''}${l.why?'<small class="bad"> · 灰槽</small>':''}</span><em>${who(l.owner)} · ${poses[l.r]}</em><b>${numeral(l.cost)}</b><select aria-label="${who(l.owner)} ${l.a.name} 付款人" ${single(g)?"disabled":""} data-pay="${l.owner}-${l.r}-${l.j}">${people.map(a=>`<option value="${a}" ${a===p?'selected':''}>${who(a)} 付</option>`).join('')}</select></div>`).join('');
    return `<h3>${player(p)}　<span class="${n.remain<0?'bad':''}">${n.remain<0?'还差':'余'} ${numeral(Math.abs(n.remain))}</span></h3><p>开槽 ${numeral(n.fee)}　自购 ${numeral(n.self)}${single(g)?"":"　代买 "+numeral(n.gift)}${n.save?'　铸模已省 10 C':''}</p>${rows||'<p>没有采购任务。</p>'}`;
 }).join('');
 if(single(g))return modal('单人试炼 · 三份方案',`<div class="totalrow"><b>${waveName(g,g.wave)}</b><span>每人独立试算 ${numeral(balance(g))}</span></div>
 <p>每一份方案对应一场单人试炼，三位英雄各自购买。其他方案的余款不能抵扣本场开销。</p>${panels}`,
 `${btn('code',0,'配装码')}${btn('export',0,'复制清单','gold')}${btn('close',0,'完成','primary')}`,keep);
 modal('三人采购清单',`<div class="totalrow"><b>全队${overall<0?'还差':'余'} ${numeral(Math.abs(overall))}</b><span class="${low||missing||off?'bad':''}">${[low?low+' 人超支':'',missing?missing+' 件缺货':'',off?off+' 格未生效':''].filter(Boolean).join(' · ')||'三人预算、货架数量和槽位都够'}</span></div>
 <p>按谁付钱分组。右侧可以改付款人。代买时在商店选收货人的席位，买入背包后按 P 放到地上。开槽费始终归装配者。</p>${panels}`,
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
 <p>点 P1、P2、P3 切换要培养的角色。点技能图标换核心，点小槽装宝石。直接点后面的锁，会算入前面所有必要的开槽费。每行第一格免费，随后依次为 ${db.slots.join("、")} C。</p>
 <p>点「起步」「成形」「满配」可套用所选方案，同时将该角色的物品改为自购。只有当前排好的物品计价。清空右侧格子会降低计划成本，实战中开过的槽和花掉的钱不会退还。</p>
 <h3>借宝石可以，借开槽费不行</h3>
 <p>单件可指定付款人。点「分配代购」会尽量让当前角色自己付，缺钱或缺货时请另外两人帮买，只会调整当前角色这套货。采购清单可以继续改分工。资金条从左到右分别是个人开槽、本人装备、代买。</p>
 <p>两个满配示例是配装目标。「合养绯雨」假设三个人都拿到 ${bank(journeys[3])} C。「全开十六格」的个人开槽费为 ${sum(db.slots)*4} C，先确认本人能付这笔钱，再分配代购。</p>
 <h3>价格与货架</h3>
 <p>每位买家每家店每种货限购一次。渡口只算常备货，可在行程里补选轮换。铸坊、要塞、祭坛、巨兽巢和两次守夜各计一次完整货架。中央钟楼与南望塔按实际访问补上。双面铸模按买家扣一次。</p>
 <p>此处只核算你计划拿到的预算、到访货架和最终装备。赶路、领取范围、店铺先后与临场换装要在实战里安排。次日反攻最多两次，首夜前需有清场并领取过奖励的候选营地。</p>
 <h3>灰色格子也占位</h3><p>同一行最多两颗同名通用或一颗同名专属生效。换核心保留原宝石。试把「数量＋1」装在剑刃风暴上，再点那一格看原因。主菜单按 F3 可进游戏试招，按 F1 可用两名模拟队友练习交接。</p>`,btn('close',0,'知道了','primary'));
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
 pick=(match||list[0]).id;payer=match?at[1]:h;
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
 }else if(target.id==='showcase')draft.show=+target.value;
 else if(target.dataset.mold!==undefined)draft.mold[+target.dataset.mold]=target.checked;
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
     h=0;selectSlot(0,0);dlg.close();tell(converted?'主宰旧起手已还原斩击和翻滚，旧专属留空，请核对预算。':'三人的配装和预算已还原。');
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
   tell(n.received?'采购清单已更新，队友代买 '+numeral(n.received)+'。':'本人预算和货架足够，不需要代买。');break;
 }
 case 'undo':if(!history.length)return;g=history.pop();selectSlot(0,0);save();tell('已撤销。');break;
 case 'slot':{const [line,col]=v.split('-').map(Number);selectSlot(line,col);render();scrollToPanel('market');return}
 case 'cat':chooseTab(x);break;
 case 'offer':{
    pick=v;const current=g.teams[h][r][j];payer=current&&current[0]===v?current[1]:h;
    renderMarket();return;
 }
 case 'payer':payer=x;renderMarket();return;
 case 'put':{
    const existing=g.teams[h][r][j],same=existing&&existing[0]===pick;
    change(()=>g.teams[h][r][j]=[pick,item[pick].price?payer:h]);
    const why=reason(g.teams[h][r],j,pick);
    tell(why?'已放入灰槽。'+why:same?'付款人已改为 '+player(payer):'已选入「'+item[pick].name+'」');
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
