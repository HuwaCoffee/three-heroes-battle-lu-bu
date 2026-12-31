using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 static readonly Color[] tones={Ink(0xffc46b),Ink(0x83e6c5),Ink(0xff8d86)};
 bool ShowDrop=>!InCourt&&!_rewardOpen&&(_inRoom?InTrial&&_party.Stage==Party.Pick&&_party.Players[MySeat].Choice==0:mode==Mode.Pick);
 // Shared arena centre. Each player's local view hides the drop only after their own interaction.
 void DrawDrop(){
   var tint=tones[_dropKind];float t=Max(0,clock-_dropBorn);
   float bob=Sin(t*2.6f)*.09f,fall=Max(0,1-t/.4f);
   V p=Y*(1.47f+bob+fall*fall*2.6f),floor=Y*.045f;
   dark.Disc(floor,1.19f,A(shadow,.95f),true);
   glow.Disc(floor,1.14f,A(tint,.31f),true);
   glow.Halo(floor,.76f,.036f,A(tint,.92f));
   for(int i=0;i<4;i++)glow.Halo(floor,.87f,.043f,A(tint,.9f),t*.72f+i*PI/2,.95f,13);
   glow.Fire(floor,p+Y*.7f,.58f,A(tint,.19f),.12f);
   glow.Disc(p,1.27f,A(tint,.34f));
   for(int i=0;i<11;i++){
     float a=i*2.4f+t*.8f,q=Repeat(i*.37f+t*.52f,1);
     V spark=Dir(a)*(.55f+.25f*Sin(i*3.6f))+Y*(.15f+2*q);
     glow.Beam(spark,spark+Y*.1f,.037f,A(tint,Sin(q*PI)),.2f);
   }
   void Gem(V at,float r,Color c){
     V top=at+Vup*r,bottom=at-Vup*r,left=at-X*r*.63f,right=at+X*r*.63f;
     dark.Quad(top,left,bottom,at,c,Color.Lerp(c,shadow,.57f));
     dark.Quad(top,at,bottom,right,ivory,c);
     glow.Beam(left,top,.046f,c);glow.Beam(top,right,.042f,ivory);
     glow.Beam(left,bottom,.028f,c);glow.Beam(bottom,right,.036f,c);
   }
   if(_dropKind==WeaponPool){
     V up=(Vup+X*.46f).normalized,side=(X-Vup*.46f).normalized;
     V head=p+up*.34f,grip=p-up*.64f;
     dark.Beam(grip,head,.19f,Ink(0x532715));glow.Beam(grip,head,.08f,gold);
     dark.Beam(head-side*.49f,head+side*.49f,.44f,Ink(0xa36026));
     glow.Beam(head-side*.49f+up*.19f,head+side*.49f+up*.19f,.075f,ivory);
     foreach(int s in sides){
       V end=head+side*(s*.46f);
       glow.Beam(end-up*.24f,end+up*.24f,.135f,tint);
       glow.Beam(head+side*(s*.12f),head+side*(s*.36f)-up*.07f,.047f,gold);
     }
     Gem(head,.21f,fire);glow.Beam(grip-side*.14f,grip+side*.14f,.11f,gold);
   }else if(_dropKind==ElementPool){
     glow.Disc(p,.5f,A(jade,.85f));glow.Disc(p,.28f,ivory);
     for(int i=0;i<6;i++){
       float a=t*.92f+i*PI/3;
       Gem(p+(X*Cos(a)+Vup*Sin(a))*.56f,.16f,ElementTints[i]);
     }
   }else{
     Gem(p,.69f+.06f*Cos(5*t),danger);
     glow.Disc(p,.39f,A(tint,.82f));
     foreach(int s in sides)Gem(p+X*(s*.55f),.22f,tint);
   }
 }
 static readonly Color[] ElementTints={Ink(0xffdf83),Ink(0xff7048),Ink(0x77dcff),Ink(0xa1ed65),Ink(0xff6586),Ink(0xd1a7ff)};
 void RewardHUD(){
   if(_rewardOpen){
     Box(0,0,W,H,A(shadow,.80f));ChooseGrowth();return;
   }
   if(!ShowDrop)return;
   var label=Project(Y*3.15f);
   Color c=tones[_dropKind];
   bool close=WithinReach;
   float x=Clamp(label.x,164,W-164),y=Clamp(label.y-63,104,H-160);
   float width=(_dropKind==WeaponPool?194:152)+(close?50:0);
   Sheet(x-width/2,y,width,48,c,.93f);
   if(close)Cap("F",x-width/2+14,y+11,34,true);
   T(DropNames[_dropKind],x-width/2+(close?48:0),y,width-(close?48:0),48,23,c,0,true);
   Diamond(x,y+51,6,c);
 }
 void Badge(int i,float x,float y,float size){
   int pool=i<catalog.Length?catalog[i].pool:AttributePool;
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
       // Prefer a phrase break to splitting a short sentence across uneven lines.
       int boundary=end;
       for(int i=start+1;i<end;i++)
         if("。，".Contains(text[i])&&Abs(2*(i+1-start)-(text.Length-start))<Abs(2*(boundary-start)-(text.Length-start)))boundary=i+1;
       if(boundary>=start+5&&text.Length-boundary<=end-start+2)end=boundary;
       else if(text.Length-end<5)end=Max(start+1,text.Length-6);
       while(end>start+1&&("，。%、）秒次点层名 ".Contains(text[end])||char.IsDigit(text[end])&&char.IsDigit(text[end-1])||text[end]=='.'||text[end-1]=='.'))end--;
       if(char.IsDigit(text[end-1])&&"秒次%".Contains(text[end]))while(end>start+1&&char.IsDigit(text[end-1]))end--;
       for(int i=end-1;i>start+8;i--)if("。，".Contains(text[i])&&end-i<4){end=i+1;break;}
     }
     end=Max(start+1,end);rows.Add(text.Substring(start,end-start).Trim());start=end;
   }
   float step=Min(26,height/rows.Count);
   for(int i=0;i<rows.Count;i++)T(rows[i],x,y+height*.5f+(i-rows.Count*.5f)*step,width,step,size,fog);
 }
 void ChooseGrowth(){
   Caption(DropNames[_dropKind],cy-263);
   Color tint=tones[_dropKind];
   const float width=362,height=314,step=384;
   for(int i=0;i<_options.Count;i++){
     int index=_options[i];
     float x=cx+(i-(_options.Count-1)*.5f)*step-width*.5f,y=cy-119,m=x+width*.5f;
     bool hot=Hot(x,y,width,height);if(hot)y-=6;
     Sheet(x,y,width,height,hot?tint:Color.Lerp(tint,line,.55f));
     Box(x+1,y,width-2,hot?4:2,tint);
     if(index>=catalog.Length&&index<catalog.Length+stats.Length){
       var a=stats[index-catalog.Length];
       bool life=a.id=="HP";
       float from=life?h.max:S(a.id),to=life?LifeCap(NextValue(a)):NextValue(a);
       T(a.name,x+8,y+26,width-16,48,30,ivory,0,true);
       T(StatGain(a),x,y+80,width,56,39,tint,0,true);
       T($"{from:0.##}{a.unit}    →    {to:0.##}{a.unit}",x,y+144,width,38,22,paper);
       if(a.rule.Length>0)CardText(a.rule,x+21,y+183,width-42,62);
     }else{
       var r=index<catalog.Length?catalog[index]:null;
       string type=r==null?"休整":r.pool==WeaponPool?(r.type=="形态"?"普攻形态":r.type):r.owner+"  ·  "+r.type;
       T(type,x,y+21,width,34,19,tint);
       T(RewardName(index),x+6,y+58,width-12,56,33,ivory,0,true);
       bool cooldown=r!=null&&r.cooldown>0;
       CardText(RewardText(index),x+21,y+114,width-42,cooldown?99:132);
       if(cooldown)T($"触发间隔 {r.cooldown:0.######} 秒",x,y+214,width,31,17,brass);
     }
     Ornament(m,y+251,width-54,A(tint,.54f));
     Cap((i+1).ToString(),m-17,y+269,34,hot);
     if(click&&hot&&Time.realtimeSinceStartup-pickTime>.24f){if(_inRoom)_pick=1+i;else Pick(i);return;}
   }
 }
 void GrowthHUD(){
   string label="";
   if(NextJump&&!h.jump)label="下次跳劈";
   if(role==2){
     if(h.act==2)label=$"蓄力 {RoundToInt(100*h.phase)}%";
     else if(hammerState==2&&h.act!=3)label=$"回锤 {Max(0,returnAt-timer):0.0} 秒";
   }
   if(shield>0)label+=(label.Length>0?"    ":"")+"护盾 "+CeilToInt(shield);
   if(label.Length>0)T(label,32,_inRoom?(got.Count>0?247:204):!practice&&got.Count>0?154:106,392,30,18,jade,1);
   if(high||timer<lockUntil){
     string hint=high?ultimate.name+"  "+(highDuration-highAge).ToString("0.0")+" 秒":
       "充能暂停  "+(lockUntil-timer).ToString("0.0")+" 秒";
     T(hint,cx-178,H-155,356,32,18,frost);
   }
 }
 void BowGuide(){
   bool rain=h.act==5;
   float length=rain?FanRange:BowRange(DrawAmount);
   if(!rain&&_forgeActive){
     if(Ft(0,"RQ1A")&&DrawAmount>=.999f)length*=.65f;
     if(ForgePin)length=Dist(h.p,ForgePinPoint());
   }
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
     for(int i=0;i<(Art("be2")?1:ArrowCount);i++)Path(RainDirection(i),0,i==0?1:i==ArrowCount-1?.84f:.25f);
   }else if(Ft(0,"U03")){Path(Turn(h.d,-6),0,1);Path(Turn(h.d,6),0,1);
   }else if(Ft(0,"RQ2")){Path(h.d,0,1);Path(ForgeArrowSide(-1,DrawAmount),0,.8f);Path(ForgeArrowSide(1,DrawAmount),0,.8f);
   }else if(Has("R05")){Path(h.d,-P("R05",1),1);Path(h.d,P("R05",1),1);}
   else{
     Path(h.d,0,1);
     if(Has("R01")){Path(Turn(h.d,P("R01")),0,.7f);Path(Turn(h.d,-P("R01")),0,.7f);}
   }
   if(!rain)for(int j=0;j<Gem(0,'n');j++)Path(h.d,(j%2==0?1:-1)*((j/2+1)*.33f+(Has("R05")?.19f:0)),.76f);
 }
 // Constant slope also gives constant screen speed with the tilted ortho camera.
 // Limit the slope on short taps. Ricochets stay at target height.
 V ArrowPoint(Bolt b,float flown,float back){
   float slope=Min(.06f,.62f/Max(.01f,flown+b.left));
   float height=b.jumps==0?1.70f-slope*(flown-back):1.08f;
   // Keep the simulated ray on the floor. Reconstruct launch height from the synced cast age.
   if((high||_shelf!=null)&&b.jumps==0&&b.speed>0&&Dist(b.origin,summit)<=HighRadius+.001f){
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
   DawnDrawCombat();
   foreach(var b in shots){
     V p=b.p+Y;
     if(role==0&&Gear!=null)DawnDrawWave(b);
     else if(role==0)glow.Halo(p,.86f,.14f,gold,Atan2(b.d.x,b.d.z)-.88f,1.76f,24);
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
     SwordSector(h.p+Y*(_lift+.05f),h.d,_forgeActive?ForgeCutRange:swing.range*SizeD(0),
       (_forgeActive?Min(360,ForgeCutAngle*ForgeRadius(0)):swing.angle)*Deg2Rad,.046f,A(gold,.76f));
   if(role==0&&h.act==6)glow.Disc(h.p+Y*(1+_lift),1.75f,A(jade,.45f));
   if(shield>0)glow.Halo(h.p+Y*(_lift+.12f),.93f,.057f,jade);
   if(Drawing)BowGuide();
   if(h.act==1&&strikeIndex==0&&Has("J03"))
     glow.Halo(h.p+Y*(_lift+.08f),1,.08f,gold,0,PI*2*Clamp01(h.phase/h.release));
   foreach(var z in zones){
     if(z.type=="JS2"){
       Swirl(z.p,z.radius,fire,.87f);
       continue;
     }
     Color col=z.type=="F03"?fire:z.type=="P02"?Ink(0x99e051):frost;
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
