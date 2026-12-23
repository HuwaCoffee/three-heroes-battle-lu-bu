using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Ash {
 // Units in allies share the player's team. Test companions never enter the enemy or reward lists.
 readonly List<Unit> allies=new();
 void ClearAllies(){foreach(var a in allies)a.rig.Dispose();allies.Clear();}
 const float HammerPush=13f,SunHit=.62f,SunHeal=.05f;
 const int SunBeats=3;
 int sunPulses;
 V landing;
 bool hammerHeld,windManual,alternateFist;
 V _queuedSpinDir,_spinOriginDir;
 float _spinTravelled,_spinTurn;
 sealed class Thrown {
   public Rig rig;
   public V at,dir;
   public float distance,age,life,power;
   public Q facing;
   public HashSet<Unit> touched=new();
 }
 readonly List<Thrown> thrown=new();
 void ThrowDefeated(Unit e,V from,float push){
   bool launch=e.launchDistance>0;
   thrown.Add(new Thrown{rig=e.rig,at=e.p,dir=launch?e.launchDir:(e.p-from).normalized,
     distance=launch?e.launchDistance:push*.112f,life=launch?e.launchDistance/P("H02",2):.26f,
     power=e.launchPower,facing=e.rig.root.rotation});
 }
 void ClearThrown(){foreach(var f in thrown)f.rig.Dispose();thrown.Clear();}
 void UpdateThrown(float dt){
   for(int i=thrown.Count-1;i>=0;i--){
     var f=thrown[i];float t=Clamp01((f.age+=dt)/f.life);
     V next=f.at+f.dir*f.distance*(f.power>0?t:1-(1-t)*(1-t));
     V p=ClampArena(next);
     if(f.power>0){
       foreach(var e in Nearby(p,.95f))if(f.touched.Add(e))Extra(e,f.power);
       LineFx(p+Y*.7f,p-f.dir*.55f+Y*.7f,.12f,gold,.09f);
     }
     if(t>=1||Dist(next,p)>.001f){f.rig.Dispose();thrown.RemoveAt(i);continue;}
     p.y=(f.power>0?.58f:.12f)*Sin(PI*t)-.39f*Seg(t,.72f,1);
     f.rig.root.SetPositionAndRotation(p,Q.AngleAxis((f.power>0?350:76)*t,V.Cross(Y,f.dir))*f.facing);
   }
 }
 void HammerControls(bool held,bool pressed){
   hammerHeld=held;
   if(Key(KeyCode.Space))Queue(7);
   else if(Key(KeyCode.R))Queue(6);
   else if(Key(KeyCode.E)||Input.GetMouseButtonDown(1))Queue(5);
   else if(Has("H03")&&hammerState==0){if(pressed)Queue(1);}
   else TwinInput(held||pressed,pressed);
 }
 void StartSwing(float amount){
   h.hammerCharge=amount;strikeIndex=0;uses[0]++;trail.Clear();
   h.punch=h.unarmed;h.reverse=h.punch?alternateFist:reverseNext;
   float time=h.punch?.32f:1/basicForm.rate;
   h.Start(1,time/(1+BonusSpeed()*.01f));
   h.release=h.punch?.32f:basicForm.wind/time;
   Play("Swing1",.6f,h.punch?1.45f:.76f);
 }
 void BeginArt(int act){
   bufTime=0;strikeIndex=0;trail.Clear();h.recoverWalk=false;
   if(act==1){
     windManual=_queuedTwinManual;
     Face(windManual,mouseAim?mouseWorld:_queuedTwinPoint);
     if(!auto&&Has("H03")&&hammerState==0&&hammerHeld){
       h.reverse=reverseNext;h.Start(2,P("H03")/(1+BonusSpeed()*.01f));return;
     }
     StartSwing(0);
   }else if(act==5){
     uses[1]++;
     cap[1]=cd[1]=(Has("H06")?7:special.cd)*(1-S("CD")*.01f);
     if(Has("G02")){guardUntil=timer+P("G02",2);Shield(P("G02"));}
     if(Has("H06")){Face(!auto,mouseWorld);Hurl();return;}
     if(auto)Face(false,h.p);else h.d=_queuedSpinDir;
     _spinOriginDir=h.d;_spinTravelled=_spinTurn=0;
     h.Start(5,special.life);h.iframe=.54f;Play("Outer",.58f,.83f);
   }else{
     ReturnHammer();spirit=0;sunPulses=0;pulseText.Clear();uses[2]++;
     V point=auto?(Nearest(h.p)?.p??h.p):mouseWorld;
     landing=ClampArena(h.p+V.ClampMagnitude(point-h.p,12));
     Face(true,landing);omniCenter=V.Lerp(h.p,landing,.5f);
     h.Start(6,ultimate.life);h.iframe=h.duration+.22f;Play("Near",.88f,.65f);
     nums.RemoveAll(n=>n.text=="能量已满  ·  R");BlessUltimate();
   }
 }
 void HammerPlayer(float dt){
   TickHammerWorld(dt);
   if(h.act==2){
     Face(windManual,mouseWorld);h.phase=Clamp01(h.phase);
     if(!hammerHeld)StartSwing(h.phase);
   }
   if(h.act==3&&h.phase>=1)CatchHammer();
   if(h.act!=2&&h.act!=0&&h.phase>=1)h.act=0;
   if(bufTime>0&&h.dash<=0&&h.act!=6&&h.act!=3){
     if(buffer==7&&cd[3]<=0){
       Face();if(walk.sqrMagnitude>.01f)h.d=walk.normalized;
       h.act=0;h.dash=.235f;h.iframe=.325f;cd[3]=cap[3];bufTime=0;trail.Clear();
       Spray(h.p,gold,16,2);Play("Swing1",.58f,.82f);
     }else if(buffer==6&&spirit>=100)BeginArt(6);
     else if(buffer==5&&cd[1]<=0&&hammerState==0)BeginArt(5);
     else if(buffer==1&&h.act==0)BeginArt(1);
   }
   bufTime-=dt;
   float speed=MoveSpeed()*(h.unarmed?1.15f:1);
   V motion=walk*speed;
   if(h.dash>0){
     motion=h.d*Lerp(20,13,1-h.dash/.235f);
     LineFx(h.p+Y*.65f,h.p+motion*dt+Y*.65f,.73f,gold,.16f);
   }else if(h.act==1){
     if(strikeIndex==0&&h.phase>=h.release){strikeIndex++;HammerStrike();}
     if(strikeIndex==1&&h.phase>=h.release+.21f&&walk.sqrMagnitude>.01f&&bufTime<=0)h.recoverWalk=true;
     if(!h.recoverWalk)motion=V.zero;
     else if(walk.sqrMagnitude>.01f)h.d=PlanarTurn(h.d,walk,dt*19);
   }else if(h.act==2)motion=V.zero;
   else if(h.act==3){
     h.p=V.Lerp(h.origin,hammerAt,h.phase);motion=V.zero;
     LineFx(h.p+Y,h.p-h.d*1.6f+Y,.22f,gold,.14f);
   }else if(h.act==4)motion=V.zero;
   else if(h.act==5){
     if(h.phase>=StarRecover&&walk.sqrMagnitude>.01f){
       h.act=0;h.d=PlanarTurn(h.d,walk,dt*19);
     }else{
       SpinStep(dt);motion=V.zero;
     }
   }else if(h.act==6){SunStep();motion=V.zero;}
   else if(walk.sqrMagnitude>.01f)h.d=PlanarTurn(h.d,walk,dt*19);
   else if(Nearest(h.p) is Unit enemy)h.d=PlanarTurn(h.d,enemy.p-h.p,dt*9);
   h.v=V.zero;h.Walk(dt,motion);h.p=ClampArena(h.p);
 }
 float HammerRangeScale(float charge)=>Has("H03")?Lerp(1,P("H03",2),charge):1;
 float HammerArc=>Has("H03")?P("H03",3):basicForm.angle;
 // A second hit belongs to the original swing, even if the hero has since changed action.
 sealed class HammerRepeat {
   public readonly List<Unit> targets=new();
   public float delay,power,charge;
   public V dir;
   public bool launched,punch;
 }
 readonly List<HammerRepeat> _hammerRepeats=new();
 bool LaunchHammerKill(Unit e,V dir,float charge){
   if(!Has("H02")||e.hp>0||e.kind>2)return false;
   e.launchDistance=P("H02")*(1+charge*.5f);e.launchPower=P("H02",1)*(1+charge);
   e.launchDir=dir;return true;
 }
 void TickHammerRepeats(float dt){
   for(int i=_hammerRepeats.Count-1;i>=0;i--){
     var repeat=_hammerRepeats[i];
     if((repeat.delay-=dt)>.00001f)continue;
     _hammerRepeats.RemoveAt(i);
     bool landed=false;
     foreach(var target in repeat.targets){
       if(!Live(target))continue;
       Direct(target,0,repeat.power,100,push:0,secondHit:true);
       landed=true;
       if(!repeat.launched)repeat.launched=LaunchHammerKill(target,repeat.dir,repeat.charge);
     }
     if(landed)Play("Weight1",.60f,repeat.punch?1.36f:1.06f);
   }
 }
 void HammerStrike(){
   // Commit the pose once per swing, even on a miss. An interrupted windup keeps its pose.
   if(h.punch)alternateFist=!alternateFist;else reverseNext=!reverseNext;
   float strength=h.hammerCharge;
   bool paired=Has("H01");
   float minDot=Cos(Deg2Rad*(h.punch?55:HammerArc*.5f));
   float close=!h.punch&&Has("H03")?.001f:.8f;
   float radius=h.punch?1.8f:basicForm.range*HammerRangeScale(strength);
   float power=(h.punch?65:basicForm.power)*(paired?P("H01")*.01f:1)*Lerp(1,Has("H03")?P("H03",1):1,strength);
   float push=paired||h.punch?0:HammerPush*(1+strength);
   bool launched=false;var v=new Volley();swing=basicForm;
   HammerRepeat repeat=null;
   foreach(var e in Nearby(h.p,radius)){
     if(!Live(e))continue;
     V delta=e.p-h.p;
     if(delta.magnitude>close&&V.Dot(delta.normalized,h.d)<minDot)continue;
     Direct(e,0,power,100,first:!v.connected,push:push);
     if(paired&&Live(e)){
       repeat??=new HammerRepeat{delay=P("H01",1),power=power,charge=strength,dir=h.d,punch=h.punch};
       repeat.targets.Add(e);
     }
     Connect(v);
     if(!launched)launched=LaunchHammerKill(e,h.d,strength);
   }
   if(repeat!=null){repeat.launched=launched;_hammerRepeats.Add(repeat);}
   if(v.connected)Play("Weight0",h.punch?.52f:.79f,h.punch?1.4f:.78f);
   if(!h.punch){
     V head=ClampArena(h.p+h.d*radius*.68f);
     if(Has("H04"))Quake(head,strength);
     if(strength>.3f)Rocks(head,radius*.5f,11);
   }
 }
 float QuakeSpeed(Unit e)=>e.quakeUntil>timer?1-P("H04",2)*.01f*(e.kind==4?.5f:1):1;
 void Quake(V center,float scale){
   float radius=P("H04")*HammerRangeScale(scale);
   Ring(center,radius,gold,.32f);Rocks(center,radius*.75f,14);
   for(int i=0;i<8;i++){
     V dir=Dir(i*PI/4+.14f);V mid=center+dir*(radius*.53f)+Turn(dir,90)*.18f;
     LineFx(center+Y*.09f,mid+Y*.09f,.066f,fire,.34f);
     LineFx(mid+Y*.09f,center+dir*radius+Y*.09f,.044f,gold,.37f);
   }
   var targets=Nearby(center,radius);
   if(targets.Count>0)Play("Weight1",.59f,.68f);
   foreach(var e in targets){
     e.quakeUntil=Max(e.quakeUntil,timer+P("H04",3));
     Extra(e,P("H04",1)*(1+scale),false,S("BA"));
   }
 }
 // One counter per recipient keeps successive beats clear of the health bar.
 readonly Dictionary<Unit,TextFX> pulseText=new();
 void HealPulse(Unit ally){
   if(ally.hp<=0||Dist(ally.p,landing)>ultimate.radius)return;
   float prev=ally.hp;ally.hp=Min(ally.max,prev+ally.max*SunHeal);
   if(ally.hp>prev){
     if(!pulseText.TryGetValue(ally,out var n)||n.life<=0){
       pulseText[ally]=n=new TextFX{c=jade,big=true};nums.Add(n);
     }
     n.amount+=CeilToInt(ally.hp-prev);n.text="+"+n.amount;
     n.p=ally.p-X*1.52f+Y*2.05f;n.life=.47f;
   }
   Ring(ally.p,.9f,jade,.24f);
 }
 void SunStep(){
   h.p=V.Lerp(h.origin,landing,Seg(h.phase,.17f,SunHit));
   while(sunPulses<SunBeats&&h.phase*h.duration>=(sunPulses+1)*ultimate.period){
     sunPulses++;Ring(landing,ultimate.radius,jade,.29f);
     HealPulse(h);foreach(var ally in allies)HealPulse(ally);
     Play("Near",.4f,1+sunPulses*.15f);
   }
   if(strikeIndex==0&&h.phase>=SunHit){
     strikeIndex=1;h.p=landing;
     foreach(var e in Nearby(landing,ultimate.radius))Direct(e,2,ultimate.power,0);
     Ring(landing,ultimate.radius,sun,.34f);Impact(landing,fire,.19f);Rocks(landing,1.9f,25);
     for(int j=0;j<14;j++)LineFx(landing+Y*.21f,landing+Y*.12f+Dir(PI*j/7)*ultimate.radius,.13f,gold,.31f);
     Play("Weight1",.94f,.61f);
   }
 }
 // Special and thrown hammer. State 0 is held, 1 outbound, 2 planted, 3 returning.
 int hammerState;
 bool catchRequested;
 float returnAt,nextTrail;
 V hammerAt,hammerGoal;
 readonly HashSet<Unit> flightHits=new();
 sealed class Patch{public V at;public float radius,until;}
 readonly List<Patch> embers=new();
 float nextBurn;
 float SkillSize=>(1+S("AOE")*.01f)*(1+P("H07")*.01f);
 float SkillScale=>1+P("H07",1)*.01f;
 void ResetHammer(){
   _hammerRepeats.Clear();
   hammerState=0;catchRequested=alternateFist=hammerHeld=false;
   nextTrail=nextBurn=0;embers.Clear();pulseText.Clear();flightHits.Clear();
   if(h!=null){h.unarmed=false;h.rig.Recall();}
 }
 void ReturnHammer(){
   hammerState=0;catchRequested=false;flightHits.Clear();
   h.unarmed=false;h.rig.Recall();
   if(h.act==1&&h.punch)h.act=0;
 }
 void Scatter(V at,float radius){
   if(!Has("H05"))return;
   embers.Add(new Patch{at=at,radius=radius,until=timer+P("H05")});
   if(nextBurn<=0)nextBurn=timer+P("H05",1);
 }
 void Shift(Unit e,V at,float amount){
   if(e.kind==4||!Live(e))return;
   if(e.kind==3)amount*=.5f;
   V dir=Dist(e.p,at)>.001f?(e.p-at).normalized:Dir(mob.IndexOf(e)*2.4f);
   e.p=ClampArena(amount<0?V.MoveTowards(e.p,at,-amount):e.p+dir*amount);
 }
 void SkillPulse(V at,float radius,float power,float movement){
   bool hit=false;
   foreach(var e in Nearby(at,radius)){
     if(!Live(e))continue;
     Direct(e,1,power*SkillScale,special.proc);hit=true;
     if(movement!=0)Shift(e,at,movement);
   }
   if(hit)Charge(special.energy);
   Ring(at,radius,gold,.28f);Scatter(at,radius);
 }
 void SpinStep(float dt){
   float f=h.phase;
   // Steer within the original arc. Neutral and directly opposite input hold the last heading.
   if(f<StarSlam&&walk.sqrMagnitude>.01f&&V.Dot(walk,_spinOriginDir)>-.985f){
     float target=Clamp(V.SignedAngle(_spinOriginDir,walk,Y),-StarTurnLimit,StarTurnLimit);
     _spinTurn=MoveTowards(_spinTurn,target,StarTurnRate*dt);
     h.d=Turn(_spinOriginDir,_spinTurn);
   }
   // Advance before each impact. Incremental steps preserve external knockback.
   float distance=StarTravel*(.32f*Seg(f,.055f,StarFirst)+.32f*Seg(f,StarFirst,StarSecond)
     +.36f*Seg(f,.49f,StarSlam));
   h.p=ClampArena(h.p+h.d*(distance-_spinTravelled));
   _spinTravelled=distance;
   if(strikeIndex<3&&f>=(strikeIndex==0?StarFirst:strikeIndex==1?StarSecond:StarSlam))SpinStrike(++strikeIndex);
 }
 void SpinStrike(int index){
   bool slam=index==3;
   float movement=Has("H08")?(slam?P("H08",2):-P("H08",index-1)):slam?.55f:0;
   SkillPulse(h.p,(slam?4.7f:special.radius)*SkillSize,slam?170:special.power,movement);
   if(slam){Impact(h.p,sun,.14f);Rocks(h.p,1.4f,15);}
   Play(slam?"Weight0":"Swing1",.76f,slam?.69f:.89f);
 }
 void Hurl(){
   hammerAt=h.p;hammerState=1;catchRequested=false;flightHits.Clear();
   float range=auto?P("H06"):Clamp(Dist(mouseWorld,h.p),1,P("H06"));
   hammerGoal=ClampArena(h.p+h.d*range);
   h.Start(4,.31f);h.unarmed=true;nextTrail=0;h.rig.FlyHammer(hammerAt,false,timer);
   Play("Swing1",.8f,.74f);
 }
 void CatchHammer(){
   h.p=hammerAt;h.act=0;ReturnHammer();
   SkillPulse(h.p,3.5f*SkillSize,220,P("H08",2));
   Impact(h.p,gold,.11f);Play("Weight1",.71f,.78f);
 }
 void TickHammerWorld(float dt){
   TickHammerRepeats(dt);
   foreach(var ally in allies)ally.rig.Pose(ally,timer);
   embers.RemoveAll(p=>timer>p.until+.0001f);
   if(embers.Count==0)nextBurn=0;
   else if(timer+.0001f>=nextBurn){
     nextBurn+=P("H05",1);
     foreach(var e in mob){
       if(!Live(e))continue;
       foreach(var patch in embers)if(Dist(patch.at,e.p)<=patch.radius){
         Extra(e,P("H05",2)*SkillScale,true);break;
       }
     }
   }
   if(hammerState==0)return;
   if(hammerState==1||hammerState==3){
     bool back=hammerState==3;
     V goal=back?h.p:hammerGoal;
     hammerAt=V.MoveTowards(hammerAt,goal,P("H06",1)*dt);
     foreach(var e in Nearby(hammerAt,.85f*SkillSize))if(flightHits.Add(e)){
       Direct(e,1,(back?120:160)*SkillScale,special.proc);
       if(flightHits.Count==1)Charge(special.energy);
     }
     if(timer>=nextTrail){Scatter(hammerAt,1.2f*SkillSize);nextTrail=timer+.045f;}
     if(Dist(hammerAt,goal)<.001f){
       if(back){ReturnHammer();return;}
       hammerState=2;returnAt=timer+P("H06",2);
       SkillPulse(hammerAt,2.4f*SkillSize,120,0);Play("Weight0",.67f,.86f);
       if(Has("H04"))Quake(hammerAt,0);
     }
   }
   if(hammerState==2&&h.act!=3){
     if(Has("H08"))foreach(var e in Nearby(hammerAt,4.8f*SkillSize))Shift(e,hammerAt,-dt*3.8f);
     if(catchRequested&&h.dash<=0){
       catchRequested=false;bufTime=0;Face(true,hammerAt);
       h.Start(3,Max(.09f,Dist(h.p,hammerAt)/P("H06",3)));h.iframe=h.duration+.08f;
       Play("Outer",.65f,1.1f);
     }else if(timer>=returnAt){hammerState=3;flightHits.Clear();}
   }
   h.rig.FlyHammer(hammerAt,hammerState==2,timer);
 }
 string HammerHint(){
   if(h.act==5)return strikeIndex<2?"星旋  ·  WASD 微调方向":strikeIndex==2?"星旋  ·  跃起砸地":"星旋  ·  收锤";
   if(h.act==6)return strikeIndex==0?$"日陨  ·  治疗脉冲  {sunPulses} / {SunBeats}":"日陨  ·  落地重击";
   if(h.act==3)return "飞身拾锤";
   if(hammerState==2)return $"空手  ·  E 拾锤    {Max(0,returnAt-timer):0.0} 秒后召回";
   if(hammerState!=0)return hammerState==3?"空手  ·  战锤返回":"空手  ·  再按 E 飞向战锤";
   if(h.act==2)return $"原地蓄力  ·  {RoundToInt(100*h.phase)}%    松开挥锤";
   if(Has("H01"))return Has("H03")?"原地蓄力  ·  一锤两段":"双重锤击  ·  一锤两段，不击退";
   return Has("H03")?"按住左键蓄力  ·  松开重击":Has("H04")?"震地猛击  ·  锤头周围减速 35%":"重锤  ·  近身击退";
 }
 void DrawArts(){
   foreach(var ally in allies){
     glow.Halo(ally.p+Y*.06f,.73f,.054f,jade);
     V c=ally.p+Y*1.45f;
     glow.Beam(c-X*.19f,c+X*.19f,.105f,jade);
     glow.Beam(c-Y*.25f,c+Y*.25f,.108f,jade);
   }
   foreach(var e in mob)if(Live(e)&&e.quakeUntil>timer){
     glow.Halo(e.p+Y*.08f,.61f,.061f,gold,timer*3,PI*2*Clamp01((e.quakeUntil-timer)/1.5f));
     for(int j=0;j<2;j++){
       V p=e.p+Y*(.22f+.27f*j);
       glow.Beam(p,p+X*.19f+Y*.2f,.05f,gold);glow.Beam(p,p-X*.19f+Y*.2f,.05f,gold);
     }
   }
   foreach(var p in embers){
     float alpha=Clamp01((p.until-timer)*3);
     glow.Disc(p.at,p.radius,A(gold,alpha*.19f),true);
     glow.Halo(p.at+Y*.05f,p.radius,.04f,A(gold,alpha*.63f),timer,PI*1.84f,23);
     for(int i=0;i<5;i++){
       V q=p.at+Dir(i*2.4f)*p.radius*.64f+Y*Repeat(timer*.6f+i*.2f,.8f);
       glow.Beam(q,q+Y*.2f,.041f,A(gold,alpha),0);
     }
   }
   if(hammerState!=0){
     glow.Halo(hammerAt+Y*.12f,hammerState==2?1.1f:.55f,.065f,gold);
     glow.Disc(hammerAt+Y*.74f,.96f,A(sun,.41f));
     if(hammerState==2&&Has("H08"))glow.Halo(hammerAt+Y*.07f,4.8f*SkillSize*(1-Repeat(timer,.99f)),.044f,gold);
   }
   if(h.act==2){
     float angle=HammerArc*Deg2Rad,range=basicForm.range*HammerRangeScale(h.phase);
     float start=Atan2(h.d.x,h.d.z)-angle*.5f;
     V center=h.p+Y*.08f;
     Color tint=h.phase>=1?gold:ivory;
     glow.Halo(center,range,.065f,tint,start,angle);
     for(int i=0;i<2;i++){
       V dir=Dir(start+i*angle);
       glow.Beam(center+dir*.74f,center+dir*range,.042f,A(tint,.7f));
     }
   }
   if(h.act==5&&h.phase>.12f&&h.phase<.75f)Swirl(h.p,special.radius*SkillSize,sun,.73f);
   if(h.act==6&&strikeIndex==0){
     float r=ultimate.radius;
     glow.Disc(landing,r,A(jade,.18f),true);
     glow.Halo(landing+Y*.08f,r,.085f,gold);
     glow.Halo(landing+Y*.09f,r*Repeat(h.phase*h.duration/ultimate.period,1),.105f,jade);
     for(int i=0;i<12;i++){
       V p=landing+Dir(PI*i/6+timer*.43f)*r*.92f;
       glow.Beam(p,p+Y*3,.088f,A(jade,.38f),0);
     }
   }
 }
}
