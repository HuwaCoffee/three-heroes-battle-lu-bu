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
   Caption("选择强化",cy-391);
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
     Sheet(x,y,354,436,hot?tint:Color.Lerp(tint,line,.5f));
     Box(x+1,y,352,4,tint);
     string top="休整",extra="";
     if(index<catalog.Length){
       var r=catalog[index];top=r.owner+"   /   "+r.type;
       extra=r.group!="无"?"锁定  ·  "+r.group:r.cooldown>0?"触发间隔  "+r.cooldown+" 秒":"";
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
     Cap((i+1).ToString(),x+160,y+393,34,hot);
     if(click&&hot&&Time.realtimeSinceStartup-pickTime>.24f){if(_inRoom)_pick=1+page*3+i;else Pick(i);return;}
   }
   Mid("生命 +70     ·     冷却重置     ·     "+(round==4?"迎战铸钟之王":"下一波"),cy+320,18,paper);
 }
 string BowHint(){
   if(h.act==5){
     if(h.fired)return "箭雨  ·  从右向左扫射";
     string name=Has("R17")?"蓄势箭雨":"箭雨";
     string cue=automatic||_rainReleased?"抬弓":_rainByMouse?"松开右键释放":"松开 E 释放";
     return $"{name}  ·  {cue}    {FanRange:0.0} 米";
   }
   return Drawing?(h.phase>=1?"满弓  ·  松开发射":"拉弓")+$"    {BowRange(DrawAmount):0.0} 米":"按住左键蓄力  ·  松开发射";
 }
 void GrowthHUD(){
   string label=role==2?HammerHint():role==1?BowHint():Has("J04")?
     (h.act==1&&h.jump&&strikeIndex==0?"跳劈中":swordStep==2?"下一刀  ·  跳劈":"下一刀  ·  普攻 "+(swordStep+1)+" / 3"):
     Has("J01")?"按住左键  ·  连续斩击":Has("J03")?"点按左键  ·  拔刀斩":"点按左键  ·  斩击";
   if((role==0&&!Has("J04"))||(h.act==0&&!high&&hammerState==0&&!Has("J04")))label="";
   if(shield>0)label+="     护盾 "+CeilToInt(shield);
   if(label!="")T(label,32,_inRoom?(got.Count>0?247:204):!practice&&got.Count>0?154:106,392,30,18,jade,1);
   if(high||timer<lockUntil){
     string hint=high?ultimate.name+"  "+(highDuration-highAge).ToString("0.0")+" 秒"+(Has("V03")&&highAge>=P("V03",3)?"   R 引爆":""):
       "充能暂停  "+(lockUntil-timer).ToString("0.0")+" 秒";
     T(hint,cx-178,H-155,356,32,18,frost);
   }
 }
 void BowGuide(){
   bool rain=h.act==5;
   float length=rain?FanRange:BowRange(DrawAmount);
   Color tint=h.phase>=1?gold:frost;
   V center=h.p+Y*(_lift+.08f);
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
     V end=origin+dir*reach+Y*.085f,start=origin+dir*.75f+Y*(.085f+_lift);
     V side=Turn(dir,90);
     glow.Beam(start,end,.24f,A(tint,.19f*alpha));
     glow.Beam(start,end,.05f,A(tint,.87f*alpha));
     for(int sideSign=-1;sideSign<=1;sideSign+=2)
       glow.Beam(end-dir*.43f+side*sideSign*.24f,end,.095f,A(tint,alpha));
   }
   if(rain){
     for(int i=0;i<RainCount;i++)Path(RainDirection(i),0,i==0?1:i==RainCount-1?.84f:.25f);
   }else if(Has("R05")){Path(h.d,-P("R05",1),1);Path(h.d,P("R05",1),1);}
   else{
     Path(h.d,0,1);
     if(Has("R01")){Path(Turn(h.d,P("R01")),0,.7f);Path(Turn(h.d,-P("R01")),0,.7f);}
   }
 }
 // Constant slope also gives constant screen speed with the tilted ortho camera.
 // Limit the slope on short taps. Ricochets stay at target height.
 V ArrowPoint(Bolt b,float flown,float back){
   float slope=Min(.06f,.62f/Max(.01f,flown+b.left));
   float height=b.jumps==0?1.70f-slope*(flown-back):1.08f;
   // Keep the simulated ray on the floor. Reconstruct launch height from the synced cast age.
   if((high||_shelf!=null)&&b.jumps==0&&b.speed>0&&Dist(b.origin,summit)<=ultimate.radius+.001f){
     float sinceEnd=high?0:Max(0,timer-_shelf.end);
     float atLaunch=highAge+sinceEnd-flown/b.speed;
     float lift=atLaunch<=highAge?ArcherLift(atLaunch):0;
     height+=lift*(1-Clamp01((flown-back)/Max(.01f,flown+b.left)));
   }
   return b.p-b.d*back+Y*height;
 }
 const int ArrowFadeFx=9;
 const float ArrowMissLife=.105f,ArrowHitLife=.065f;
 void ArrowRibbon(V from,V to,Color tint,float width,float opacity){
   V side=V.Cross(to-from,Eye).normalized*width;
   glow.Quad(from,to-side,to+side,from,A(tint,0),A(tint,.34f*opacity));
   side*=.32f;
   glow.Quad(from,to-side,to+side,from,A(tint,0),A(ivory,.84f*opacity));
 }
 // Only a streak remains after contact or expiry. No moving tip, hitbox or RNG.
 void FadeArrow(Bolt b,float back,bool hit){
   float flown=Dist(b.origin,b.p),length=Min(flown-back,b.volley.rain?1.55f:3.55f);
   if(length<.12f)return;
   float life=hit?ArrowHitLife:ArrowMissLife;
   if(_recording)RecordCue(new Cue{kind=9,p=ArrowPoint(b,flown,back+length),b=ArrowPoint(b,flown,back),
     radius=b.volley.rain?.082f:.10f,color=b.volley.rain?frost:Has("R03")?fire:gold,life=life});
   fx.Add(new Fx{kind=ArrowFadeFx,p=ArrowPoint(b,flown,back+length),b=ArrowPoint(b,flown,back),
     c=b.volley.rain?frost:Has("R03")?fire:gold,r=b.volley.rain?.082f:.10f,life=life,full=life});
 }
 void DrawBasicArrow(Bolt b){
   float flown=Dist(b.origin,b.p);
   if(flown<.01f)return;
   V tip=ArrowPoint(b,flown,0),tail=ArrowPoint(b,flown,Min(1.42f,flown));
   V axis=(tip-tail).normalized,side=V.Cross(axis,Eye).normalized;
   Color tint=Has("R03")?fire:gold;
   Color rim=Ink(0x382536);
   float alpha=Lerp(.56f,1,Seg(b.left/b.speed,0,.055f));
   float length=Min(flown,3.55f);
   if(length>1.42f)ArrowRibbon(ArrowPoint(b,flown,length),tail,tint,.095f,alpha*Seg(length,1.42f,2.6f));
   dark.Beam(tail,tip,.105f,A(rim,.84f*alpha));
   glow.Beam(tail,tip,.046f,A(gold,.96f*alpha));
   float size=Min(1,flown/1.42f);
   V basePoint=tip-axis*(.31f*size);
   glow.Disc(basePoint,.33f*size,A(tint,.36f*alpha));
   for(int sign=-1;sign<=1;sign+=2){
     V wing=side*(sign*size);
     V barb=tip-axis*(.45f*size)+wing*.165f;
     dark.Quad(tip,barb,basePoint,tip,A(rim,alpha),A(rim,alpha));
     glow.Quad(tip,barb,basePoint,tip,A(ivory,alpha),A(tint,(sign>0?.92f:.55f)*alpha));
     if(flown<1.42f)continue;
     V plume=tail+axis*.035f+wing*.105f;
     glow.Quad(tail+axis*.11f,plume,plume+axis*.21f,tail+axis*.43f,
       A(tint,.86f*alpha),A(tint,.52f*alpha));
   }
   glow.Beam(basePoint,tip,.052f,A(ivory,alpha),0);
 }
 // Inward streaks stop at the damage circle. The fine outer arcs mark attraction only.
 void DrawPull(V center,float damageRadius,Color tint){
   float edge=damageRadius+PullMargin;
   V ground=center+Y*.09f;
   for(int i=0;i<12;i++){
     float angle=i*PI/6+timer*.36f;
     glow.Halo(ground,edge,.031f,A(tint,.58f),angle,.36f,10);
     float progress=Repeat(timer*1.65f+i*.38197f,1);
     float fade=Sin(PI*progress);
     V head=ground+Dir(angle+.36f*progress)*(edge-PullMargin*progress);
     V tail=ground+Dir(angle+.36f*progress-.085f)*(edge-PullMargin*progress+.58f*fade);
     glow.Beam(head,tail,.068f,A(tint,.87f*fade),0);
     glow.Disc(head,.115f,A(ivory,.83f*fade));
   }
   foreach(var e in mob){
     V delta=e.p-center;
     if(!Live(e)||e.kind==4||delta.magnitude>edge||delta.magnitude<PullStop+.18f)continue;
     V basePoint=e.p+Y*.32f;
     V dir=delta.normalized,side=V.Cross(dir,Y)*.19f;
     foreach(int sign in sides){
       V from=basePoint+side*sign;
       glow.Beam(from,from+dir*.84f+side*sign*.72f,.094f,A(tint,.86f),0);
     }
   }
 }
 void DrawCombat(){
   foreach(var b in shots){
     V p=b.p+Y;
     if(role==0)glow.Halo(p,.86f,.14f,gold,Atan2(b.d.x,b.d.z)-.88f,1.76f,24);
     else if(!b.volley.rain)DrawBasicArrow(b);
     else{
       float flown=Dist(b.origin,b.p);
       p=ArrowPoint(b,flown,0);
       float alpha=Lerp(.56f,1,Seg(b.left/b.speed,0,.055f));
       V tail=ArrowPoint(b,flown,Min(1.55f,flown));
       ArrowRibbon(tail,p,frost,.084f,alpha);
       glow.Beam(ArrowPoint(b,flown,Min(.42f,flown)),p,.185f,A(frost,alpha),0);
     }
   }
   if(h.act==1&&h.jump&&strikeIndex==0)
     glow.Halo(h.p+Y*(_lift+.05f),swing.range,.046f,A(gold,.76f));
   if(role==0&&h.act==6)glow.Disc(h.p+Y*(1+_lift),1.75f,A(jade,.45f));
   if(shield>0)glow.Halo(h.p+Y*(_lift+.12f),.93f,.057f,jade);
   if(Drawing)BowGuide();
   if(h.act==1&&strikeIndex==0&&Has("J03"))
     glow.Halo(h.p+Y*(_lift+.08f),1,.08f,gold,0,PI*2*Clamp01(h.phase/h.release));
   foreach(var z in zones){
     if(z.type=="JS2"){
       if(Has("J18"))DrawPull(z.p,z.radius,jade);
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
 }
 static byte StatusMarks(Ailments s,float now)=>(byte)((s.fire>0?1:0)|(s.chill>0?2:0)|(s.poison>0?4:0)|(s.bleed>0?8:0)|(s.shock>now?16:0));
 void DrawEnemyStatus(){
   DrawQuakes();
   foreach(var e in mob)if(Live(e)){
     int marks=_inRoom?e.teamMarks:StatusMarks(e.state,timer);V p=e.p+Y*.1f;
     if((marks&1)!=0)glow.Halo(p,.54f,.07f,fire);
     if((marks&4)!=0)glow.Halo(p,.66f,.06f,Ink(0x9dd952));
     if((marks&2)!=0||e.freeze>0)glow.Halo(p,.75f,.06f,frost);
     if((marks&8)!=0)glow.Halo(p,.46f,.06f,danger);
     if((marks&16)!=0)glow.Beam(p+Y*1.8f,p+Y*2.3f,.16f,gold,0);
     if(e.freeze>0)for(int i=0;i<5;i++){V q=p+Dir(i*1.257f)*.46f;glow.Beam(q,q+Y*1.4f,.35f,A(frost,.68f),0);}
   }
 }
}
