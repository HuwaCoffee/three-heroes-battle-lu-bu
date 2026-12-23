using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 static readonly string[] poolNames={"锤子","赐福","觉醒","属性"};
 static readonly Color[] tones={Ink(0xffc46b),Ink(0x83e6c5),Ink(0xbda9ff),Ink(0x8fcfff)};
 void SwitchPool(int dir){
   for(int i=0;i<4;i++){page=(page+dir+4)%4;if(pools[page].Count>0)break;}
 }
 void Badge(int i,float x,float y,float size){
   int pool=i<catalog.Length?catalog[i].pool:3;
   Box(x,y,size,size,Ink(0x13151b));Frame(x,y,size,size,tones[pool]);
   string word=RewardName(i).Substring(0,1);
   if(pool==1)word=catalog[i].type=="双重"?"双":catalog[i].owner.Substring(0,1);
   T(word,x,y,size,size,RoundToInt(size*.55f),tones[pool],0,true);
 }
 // Keep numerical units and Chinese punctuation with the preceding line.
 void CardText(string text,float x,float y,float width,float height){
   int size=19,px=Max(11,RoundToInt(size*sc));
   regular.RequestCharactersInTexture(text,px,FontStyle.Normal);
   var rows=new System.Collections.Generic.List<string>();
   for(int start=0;start<text.Length;){
     float length=0;int end=start;
     for(;end<text.Length;end++){
       if(regular.GetCharacterInfo(text[end],out CharacterInfo ch,px))length+=ch.advance/sc;
       if(length>width-2)break;
     }
     if(end<text.Length){
       if(text.Length-end<5)end=Max(start+1,text.Length-6);
       while(end>start+1&&("，。%、）秒次米点层 ".Contains(text[end])||char.IsDigit(text[end])&&char.IsDigit(text[end-1])||text[end]=='.'||text[end-1]=='.'))end--;
       if(char.IsDigit(text[end-1])&&"米秒次%".Contains(text[end]))while(end>start+1&&char.IsDigit(text[end-1]))end--;
       for(int i=end-1;i>start+8;i--)if("。，".Contains(text[i])&&end-i<4){end=i+1;break;}
     }
     end=Max(start+1,end);rows.Add(text.Substring(start,end-start).Trim());start=end;
   }
   float step=Min(26,height/rows.Count);
   for(int i=0;i<rows.Count;i++)T(rows[i],x,y+height*.5f+(i-rows.Count*.5f)*step,width,step,size,fog);
 }
 void ChooseGrowth(){
   Mid("第 "+round+" 波  ·  肃清",cy-396,21,brass);
   Mid("选择一项强化",cy-352,43,ivory,true);
   for(int k=0;k<4;k++){
     float x=cx-428+216*k,y=cy-263;
     if(k==2&&role==2)continue;
     if(role==2)x=cx-320+(k==3?2:k)*216;
     if(pools[k].Count==0){T(k==0?"锤子已满":"觉醒已满",x,y,208,56,20,line);continue;}
     string label=k==2?(pools[k].Count==3?"一阶觉醒":"二阶觉醒"):poolNames[k];
     if(Btn(label,x,y,208,k==page))page=k;
   }
   var options=pools[page];
   for(int i=0;i<options.Count;i++){
     int index=options[i];float x=cx-options.Count*187+i*374+10,y=cy-165;
     bool hot=Hot(x,y,354,436);if(hot)y-=6;
     Color tint=tones[page];
     Box(x,y,354,436,hot?Ink(0x252329):Ink(0x11141b));Frame(x,y,354,436,hot?tint:line,2);
     Box(x+1,y,352,4,tint);
     string top="休整",extra="";
     if(index<catalog.Length){
       var r=catalog[index];top=r.owner+"   /   "+r.type;
       extra=r.group!="无"?"锁定  ·  "+r.group:r.cooldown>0?"触发间隔  "+r.cooldown+" 秒":"本局生效";
       if(r.type=="二阶")extra="进阶自  ·  "+catalog[IndexOfReward(r.needs)].name;
     }else if(index<catalog.Length+stats.Length){
       var a=stats[index-catalog.Length];top="本局属性   /   "+levels[a.id]+" / "+a.limit;
       if(a.id=="HP"&&Has("J13"))extra=$"{h.max:0}    →    {LifeCap(Min(a.cap,S("HP")+a.step)):0}";
       else extra=$"{S(a.id):0.##}{a.unit}    →    {Min(a.cap,S(a.id)+a.step):0.##}{a.unit}";
     }

     T(top,x+7,y+20,340,36,19,tint);
     Badge(index,x+140,y+72,74);
     T(RewardName(index),x+5,y+156,344,55,33,ivory,0,true);
     T(extra,x+4,y+213,346,32,17,brass);
     CardText(RewardText(index),x+21,y+247,312,125);
     Box(x+27,y+377,300,1,line);
     T("按  "+(i+1)+"  选择",x,y+381,354,50,19,hot?ivory:tint);
     if(click&&hot&&Time.realtimeSinceStartup-pickTime>.24f){Pick(i);return;}
   }
   Mid("←  →   切换奖励池      ·      本波只能领取一项",cy+300,20,ivory);
   Mid("领取后回复 70 点生命，重置技能冷却，"+(round==4?"迎战铸钟之王":"进入下一波"),cy+345,18,fog);
 }
 void GrowthHUD(){
   string label=role==2?HammerHint():role==1?(Drawing?(h.act==5?"蓄势箭雨":h.phase>=1?"满弓  ·  松开发射":"拉弓")+"    "+(h.act==5?FanRange:BowRange(DrawAmount)).ToString("0.0")+" 米":"按住左键蓄力  ·  松开发射"):Has("J04")?
     (h.act==1&&h.jump&&strikeIndex==0?"跳劈中":swordStep==2?"下一刀  ·  跳劈":"下一刀  ·  普攻 "+(swordStep+1)+" / 3"):
     Has("J01")?"按住左键  ·  连续斩击":Has("J03")?"点按左键  ·  拔刀斩":"点按左键  ·  单次斩击";
   if(shield>0)label+="     护盾 "+CeilToInt(shield);
   T(label,39,got.Count>0?162:113,392,30,18,jade,1);
   if(high||timer<lockUntil){
     string hint=high?"高地  "+(highDuration-highAge).ToString("0.0")+" 秒"+(Has("V03")&&highAge>=P("V03",3)?"   R 引爆":""):
       "充能暂停  "+(lockUntil-timer).ToString("0.0")+" 秒";
     T(hint,cx-178,H-181,356,32,18,frost);
   }
 }
 void BowGuide(){
   bool rain=h.act==5;
   float length=rain?FanRange:BowRange(DrawAmount);
   Color tint=h.phase>=1?gold:frost;
   V center=h.p+Y*.08f;
   glow.Halo(center,.86f,.088f,tint,0,PI*2*h.phase,44);
   void Path(V dir,float offset,float alpha){
     V origin=h.p+Turn(h.d,90)*offset;
     float reach=length;
     if(Dist(ClampArena(origin+dir*reach),origin+dir*reach)>.001f){
       float lo=0,hi=reach;
       for(int i=0;i<10;i++){
         float mid=(lo+hi)*.5f;V test=origin+dir*mid;
         if(Dist(test,ClampArena(test))>.001f)hi=mid;else lo=mid;
       }
       reach=lo;
     }
     if(reach<.9f)return;
     V end=origin+dir*reach+Y*.085f,start=origin+dir*.75f+Y*.085f;
     V side=Turn(dir,90);
     glow.Beam(start,end,.24f,A(tint,.19f*alpha));
     glow.Beam(start,end,.05f,A(tint,.87f*alpha));
     for(int sideSign=-1;sideSign<=1;sideSign+=2)
       glow.Beam(end-dir*.43f+side*sideSign*.24f,end,.095f,A(tint,alpha));
   }
   if(rain){
     for(int i=0;i<RainCount;i++)Path(RainDirection(i),0,i==0||i==RainCount-1?.98f:.37f);
   }else if(Has("R05")){Path(h.d,-P("R05",1),1);Path(h.d,P("R05",1),1);}
   else{
     Path(h.d,0,1);
     if(Has("R01")){Path(Turn(h.d,P("R01")),0,.7f);Path(Turn(h.d,-P("R01")),0,.7f);}
   }
 }
 void DrawCombat(){
   foreach(var b in shots){
     V p=b.p+Y;
     if(role==0)glow.Halo(p,.86f,.14f,gold,Atan2(b.d.x,b.d.z)-.88f,1.76f,24);
     else{
       Color c=b.volley.rain?frost:Has("R03")?fire:gold;
       glow.Beam(p-b.d*1.45f,p,.105f,A(c,.55f));glow.Beam(p-b.d*1.08f,p,.055f,ivory);
       glow.Beam(p-b.d*.28f,p+b.d*.14f,.19f,c,0);
     }
   }
   if(h.act==1&&h.jump&&strikeIndex==0)
     glow.Halo(h.p+Y*.05f,swing.range,.046f,A(gold,.76f));
   if(role==0&&h.act==6)glow.Disc(h.p+Y,1.75f,A(jade,.45f));
   if(shield>0)glow.Halo(h.p+Y*.12f,.93f,.057f,jade);
   if(Drawing)BowGuide();
   if(h.act==1&&strikeIndex==0&&Has("J03"))
     glow.Halo(h.p+Y*.08f,1,.08f,gold,0,PI*2*Clamp01(h.phase/h.release));
   foreach(var z in zones){
     if(z.type=="JS2"){
       Swirl(z.p,z.radius,fire,.87f);
       continue;
     }
     Color col=z.type=="F03"?fire:z.type=="P02"?Ink(0x99e051):z.type=="K05"?jade:frost;
     void DrawCircle(V p){
       glow.Halo(p+Y*.04f,z.radius,.047f,A(col,.81f));
       glow.Halo(p+Y*.04f,z.radius-.12f,.04f,A(col,.55f),timer,2*PI*(1-Clamp01(z.age/z.life)));
       glow.Disc(p,z.radius,A(col,.14f),true);
     }
     DrawCircle(z.p);
   }
   if(high){
     float r=ultimate.radius;
     glow.Disc(summit,r,A(ice,.37f),true);glow.Halo(summit+Y*.14f,r,.09f,frost);
     for(int i=0;i<24;i++){
       V p=summit+Dir(i*PI/12)*r;
       glow.Beam(p,p+Y*(.32f+.24f*(i%2)),.23f,A(frost,.8f),0);
     }
     if(Has("V01"))for(int side=-1;side<=1;side+=2){
       V p=summit+X*(2*side);glow.Beam(p,p+Y*1.5f,.67f,frost,0);glow.Disc(p+Y,1.1f,A(ice,.4f));
       glow.Beam(p+Y-X*.6f,p+Y+X*.6f,.14f,frost);
     }
   }
   foreach(var e in mob)if(Live(e)){
     var s=e.state;V p=e.p+Y*.1f;
     if(s.fire>0)glow.Halo(p,.54f,.07f,fire);
     if(s.poison>0)glow.Halo(p,.66f,.06f,Ink(0x9dd952));
     if(s.chill>0||e.freeze>0)glow.Halo(p,.75f,.06f,frost);
     if(s.bleed>0)glow.Halo(p,.46f,.06f,danger);
     if(s.shock>timer)glow.Beam(p+Y*1.8f,p+Y*2.3f,.16f,gold,0);
     if(e.freeze>0)for(int i=0;i<5;i++){V q=p+Dir(i*1.257f)*.46f;glow.Beam(q,q+Y*1.4f,.35f,A(frost,.68f),0);}
   }
 }
}
