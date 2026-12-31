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
 bool _hammerAirPending;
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
 Thrown ThrowDefeated(Unit e,V from,float push){
   bool launch=e.launchDistance>0;
   var flight=new Thrown{rig=e.rig,at=e.p,dir=launch?e.launchDir:(e.p-from).normalized,
     distance=launch?e.launchDistance:push*.112f,life=launch?e.launchDistance/(_forgeActive?16:P("H02",2)):.26f,
     power=e.launchPower,facing=e.rig.root.rotation};
   thrown.Add(flight);return flight;
 }
 void ClearThrown(){foreach(var f in thrown)f.rig.Dispose();thrown.Clear();}
 void UpdateThrown(float dt,bool visualsOnly=false){
   for(int i=thrown.Count-1;i>=0;i--){
     var f=thrown[i];float t=Clamp01((f.age+=dt)/f.life);
     V next=f.at+f.dir*f.distance*(f.power>0?t:1-(1-t)*(1-t));
     V p=ClampArena(next);
     if(f.power>0){
       if(!visualsOnly)foreach(var e in Nearby(p,.95f))if(f.touched.Add(e))Extra(e,f.power);
       LineFx(p+Y*.7f,p-f.dir*.55f+Y*.7f,.12f,gold,.09f);
     }
     if(t>=1||Dist(next,p)>.001f){f.rig.Dispose();thrown.RemoveAt(i);continue;}
     p.y=(f.power>0?.58f:.12f)*Sin(PI*t)-.39f*Seg(t,.72f,1);
     f.rig.root.SetPositionAndRotation(p,Q.AngleAxis((f.power>0?350:76)*t,V.Cross(Y,f.dir))*f.facing);
   }
 }
 void StartSwing(float amount){
   h.hammerCharge=amount;strikeIndex=0;uses[0]++;trail.Clear();
   h.punch=h.unarmed;h.reverse=h.punch?alternateFist:reverseNext;
   float time=h.punch?.32f:1/basicForm.rate;
   h.Start(1,time/(1+BonusSpeed()*.01f));
   h.release=h.punch?.32f:basicForm.wind/time;
   _hammerAirPending=!h.punch;
 }
 void BeginArt(int act){
   bufTime=0;strikeIndex=0;trail.Clear();h.recoverWalk=false;
   if(act==1){
     windManual=_queuedTwinManual;
     Face(windManual,mouseAim?mouseWorld:_queuedTwinPoint,true);
     if(!auto&&Has("H03")&&hammerState==0&&hammerHeld){
        _dawn.hammerReady=false;
       h.reverse=reverseNext;h.Start(2,P("H03")/(1+BonusSpeed()*.01f));
       if(_forgeActive){_forgeHammerSaved=_forgeKeepUntil>timer;_forgeKeepUntil=-1;if(_forgeHammerSaved)h.phase=.5f;}
       return;
     }
     StartSwing(0);
   }else if(act==5){
     uses[1]++;
     cap[1]=cd[1]=CoolD(Has("H06")?7:special.cd)*ForgeCool(1);
     if(Has("G02")){guardUntil=timer+P("G02",2);Shield(P("G02"));}
     if(Has("H06")){Face(!auto,mouseWorld);Hurl();return;}
     if(auto)Face(false,h.p);else h.d=_queuedSpinDir;
     _spinOriginDir=h.d;_spinTravelled=_spinTurn=0;
     if(_forgeActive)ForgeHammerFace();
     h.Start(5,special.life);h.iframe=.54f;_hammerAirPending=true;
   }else{
     if(DawnUltimate())return;
     ReturnHammer();spirit=0;sunPulses=0;pulseText.Clear();uses[2]++;
     V point=auto?(Nearest(h.p)?.p??h.p):mouseWorld;
     _forgePartnerGuard=false;
     landing=ClampArena(h.p+V.ClampMagnitude(point-h.p,Ft(2,"HR1")?15:12*ReachD(2)));
     if(wild!=null)landing=Reach41(h.p,landing);
     Face(true,landing);omniCenter=V.Lerp(h.p,landing,.5f);
     h.Start(6,ultimate.life);h.iframe=h.duration+.22f;_hammerAirPending=true;
     BlessUltimate();
   }
 }
 void HammerPlayer(float dt){
   TickHammerWorld(dt);
   if(h.act==2){
     Face(windManual,mouseWorld,true);h.phase=Clamp01(h.phase);
     if(h.phase>=1&&Art("hq2")&&!_dawn.hammerReady){
       _dawn.hammerReady=true;
       Play("ForgeReady",.66f,1.09f);
       Ring(h.p,.94f,gold,.26f);
     }
     if(!hammerHeld)StartSwing(_forgeActive&&h.phase*h.duration<=.10f?0:h.phase);
   }
   if(h.act==3&&h.phase>=1)CatchHammer();
   if(h.act!=2&&h.act!=0&&h.phase>=1)h.act=0;
   if(bufTime>0&&h.dash<=0&&h.act!=6&&h.act!=3){
     if(buffer==7&&cd[3]<=0){
       if(_forgeActive)ForgeDashStart();
       Face();if(walk.sqrMagnitude>.01f)h.d=walk.normalized;
       DawnStartDash();h.act=0;h.dash=.235f;h.iframe=.325f;cd[3]=cap[3];bufTime=0;trail.Clear();
       Spray(h.p,gold,16,2);PlayDash();
     }else if(buffer==6&&spirit>=100)BeginArt(6);
     else if(buffer==5&&cd[1]<=0&&hammerState==0)BeginArt(5);
     else if(buffer==1&&h.act==0)BeginArt(1);
   }
   bufTime-=dt;
   float speed=MoveSpeed()*(h.unarmed?1.15f:1);
   V motion=walk*speed;
   if(h.dash>0){
     motion=h.d*Lerp(20,13,1-h.dash/.235f)*ReachD(3);
     LineFx(h.p+Y*.65f,h.p+motion*dt+Y*.65f,.73f,gold,.16f);
   }else if(h.act==1){
     // The head starts moving after the lift. An interrupted lift makes no impact sound.
     if(_hammerAirPending&&(h.release-h.phase)*h.duration<=.20f){
       _hammerAirPending=false;
       Play("HammerSwing",.64f+.12f*h.hammerCharge,(h.reverse?1.03f:.97f)-.09f*h.hammerCharge);
     }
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
 float HammerRangeScale(float charge)=>SizeD(0)*(Has("H03")?Lerp(1,P("H03",2),charge):1);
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
       if(target.kind==0){RescueHit(target,h.p,HammerAid(repeat.punch,repeat.charge)*.5f,RescueContact.Beat);continue;}
       if(!Live(target))continue;
       Direct(target,0,repeat.power,basicForm.proc,push:0,secondHit:true);
       landed=true;
       if(!repeat.launched)repeat.launched=LaunchHammerKill(target,repeat.dir,repeat.charge);
     }
     if(landed&&Art("hq32")){cd[1]=Max(0,cd[1]-.3f);Play("StoneEcho",.38f,1.19f);}
     if(landed)Play(repeat.punch?"Fist":"Weight1",repeat.punch?.49f:.67f,repeat.punch?1.06f:1.02f);
   }
 }
 void HammerStrike(){
   if(_forgeActive&&!h.punch){_forgeTurnHammer=false;ForgeHammerStrike(false);return;}
   // Commit the pose once per swing, even on a miss. An interrupted windup keeps its pose.
   if(h.punch)alternateFist=!alternateFist;else reverseNext=!reverseNext;
   float strength=h.hammerCharge;
   bool paired=Has("H01");
   float minDot=Cos(Deg2Rad*(h.punch?55:HammerArc*.5f));
   float close=!h.punch&&Has("H03")?.001f:.8f;
   float radius=h.punch?1.8f*SizeD(0):basicForm.range*HammerRangeScale(strength);
   // Paired swings use an attack ratio, preserving the charge multiplier.
   float power=h.punch?65:Has("H03")?Lerp(basicForm.power,Art("hq2")?Gear.Row(0).power:P("H03",1),strength):basicForm.power;
   if(paired)power*=P("H01")/(h.punch?100:basicForm.power);
   float push=paired||h.punch?0:HammerPush*(1+strength);
   bool launched=false;var v=new Volley();swing=basicForm;
   HammerRepeat repeat=null;
   bool InSwing(V offset)=>offset.magnitude<=close||V.Dot(offset.normalized,h.d)>=minDot;
   void SecondBeat(Unit target){
     repeat??=new HammerRepeat{delay=P("H01",1),power=power,charge=strength,dir=h.d,punch=h.punch};
     repeat.targets.Add(target);
   }
   foreach(var ally in allies){
     if(ally.hp>0||Dist(h.p,ally.p)>radius||!InSwing(ally.p-h.p))continue;
     if(RescueHit(ally,h.p,HammerAid(h.punch,strength)*(paired?.5f:1),h.punch?RescueContact.Fist:RescueContact.Hammer)&&paired)SecondBeat(ally);
   }
   foreach(var e in Nearby(h.p,radius)){
     if(!Live(e)||!InSwing(e.p-h.p))continue;
     Direct(e,0,power*(Art("hq23")&&strength>=.999f&&e.kind>=3?1.35f:1),basicForm.proc,first:!v.connected,push:push);
     if(paired&&Live(e))SecondBeat(e);
     Connect(v);
     if(!launched)launched=LaunchHammerKill(e,h.d,strength);
   }
   if(repeat!=null){repeat.launched=launched;_hammerRepeats.Add(repeat);}
   if(v.connected){
     if(h.punch)Play("Fist",.58f,h.reverse?1.04f:.96f);
     else Play("Weight0",.84f+.1f*strength,(h.reverse?1.02f:.96f)-.12f*strength);
   }
   if(!h.punch){
     V head=ClampArena(h.p+h.d*radius*.68f);
     if(Has("H04"))Quake(head,strength,!v.connected);
     if(strength>.3f)Rocks(head,radius*.5f,11);
   }
 }
 float QuakeSpeed(Unit e)=>e.quakeUntil>ControlTime(e)?1-P("H04",2)*.01f*(e.kind==4?.5f:1):1;
 void Quake(V center,float scale,bool soundOnContact=false){
   float radius=P("H04")*HammerRangeScale(scale);
   Ring(center,radius,gold,.32f);Rocks(center,radius*.75f,14);
   for(int i=0;i<8;i++){
     V dir=Dir(i*PI/4+.14f);V mid=center+dir*(radius*.53f)+Turn(dir,90)*.18f;
     LineFx(center+Y*.09f,mid+Y*.09f,.066f,fire,.34f);
     LineFx(mid+Y*.09f,center+dir*radius+Y*.09f,.044f,gold,.37f);
   }
   RescueArea(center,radius,Aid.quake);
   var targets=Nearby(center,radius);
   if(soundOnContact&&targets.Count>0)PlayFrom("Weight1",center,.62f,.9f);
   foreach(var e in targets){
     e.quakeUntil=Max(e.quakeUntil,ControlTime(e)+P("H04",3));
     Extra(e,P("H04",1)*(1+scale));
   }
 }
 // One counter per recipient keeps successive beats clear of the health bar.
 readonly Dictionary<Unit,TextFX> pulseText=new();
 bool HealPulse(Unit ally){
   if(ally.hp<=0||Dist(ally.p,landing)>HighRadius)return false;
   float prev=ally.hp;ally.hp=Min(ally.max,prev+ally.max*(Art("hr11")?.08f:SunHeal));
   if(ally.hp>prev){
     if(!pulseText.TryGetValue(ally,out var n)||n.life<=0){
       pulseText[ally]=n=new TextFX{c=jade,big=true};nums.Add(n);
     }
     n.amount+=CeilToInt(ally.hp-prev);n.text="+"+n.amount;
     n.p=ally.p-X*1.52f+Y*2.05f;n.life=.47f;
   }
   Ring(ally.p,.9f,jade,.24f);
   return ally.hp>prev;
 }
 void SunStep(){
   h.p=V.Lerp(h.origin,landing,Seg(h.phase,.17f,SunHit));
   if(_forgeActive)ForgeWardAlongPath();
   if(_hammerAirPending&&(SunHit-h.phase)*h.duration<=.27f){
     _hammerAirPending=false;Play("HammerSwing",.67f,.83f);
   }
   while(sunPulses<SunBeats&&h.phase*h.duration>=ForgeHealAt(sunPulses)){
     sunPulses++;if(sunPulses==1&&Ft(2,"HR1B"))continue;
       Ring(landing,HighRadius,jade,.29f);
     bool healed=HealPulse(h);
     foreach(var ally in allies)healed|=HealPulse(ally);
     // One sound for an effective pulse, even when all three players recover.
     if(Gear!=null&&healed)PlayFrom("BalmPulse",landing,.51f,1.09f);
   }
   if(strikeIndex==0&&h.phase>=SunHit){
     strikeIndex=1;h.p=landing;
     RescueArea(landing,HighRadius,Aid.hammerUltimate,RescueContact.Hammer);
     if(_elementsActive)ElemAnchor(2,landing);
     foreach(var e in Nearby(landing,HighRadius)) {Direct(e,2,ultimate.power,0);if(Art("hr12"))ReleasePull(e,landing,3);}
     Ring(landing,HighRadius,gold,.34f);Impact(landing,gold,.19f);Rocks(landing,1.9f,25);
     Play("HammerBurst",.92f);
   }
 }
 // Special and thrown hammer. State 0 is held, 1 outbound, 2 planted, 3 returning.
 int hammerState;
 bool catchRequested;
 float returnAt,nextTrail;
 V hammerAt,hammerGoal;
 readonly HashSet<Unit> flightHits=new();
 readonly HashSet<Unit> flightRescues=new();
 void ClearFlight(){flightHits.Clear();flightRescues.Clear();}
 sealed class Patch{public V at;public float radius,until,damage,period;}
 readonly List<Patch> embers=new();
 float nextBurn;
 float SkillSize=>_forgeActive?ForgeRadius(1):SizeD(1)*(1+P("H07")*.01f);
 float SkillScale=>1+P("H07",1)*.01f;
 void ResetHammer(){
   _hammerRepeats.Clear();
   _hammerAirPending=false;
   hammerState=0;catchRequested=alternateFist=hammerHeld=false;
   nextTrail=nextBurn=0;embers.Clear();pulseText.Clear();ClearFlight();
   if(h!=null){h.unarmed=false;h.rig.Recall();}
 }
 void ReturnHammer(){
   hammerState=0;catchRequested=false;ClearFlight();
   h.unarmed=false;h.rig.Recall();
   if(h.act==1&&h.punch)h.act=0;
 }
 void Scatter(V at,float radius){
   if(!Has("H05"))return;
   embers.Add(new Patch{at=at,radius=radius,until=timer+P("H05"),damage=P("H05",2)*SkillScale,period=P("H05",1)});
   if(nextBurn<=0)nextBurn=timer+P("H05",1);
 }
 bool SkillPulse(V at,float radius,float power,float movement,float rescuePoints){
   RescueArea(at,radius,rescuePoints,RescueContact.Hammer);
   bool hit=false;
   foreach(var e in Nearby(at,radius)){
     if(!Live(e))continue;
     Direct(e,1,power*SkillScale,special.proc);hit=true;
     if(movement!=0&&Live(e)&&e.kind!=4){
       if(Has("H08"))ReleasePull(e,at,movement);
       else e.p=ClampArena(e.p+(e.p-at).normalized*movement*(e.kind==3?.5f:1));
     }
   }
   if(hit)DawnCharge(special.energy,1);
   Ring(at,radius,gold,.28f);Scatter(at,radius);
   return hit;
 }
 void SpinStep(float dt){
   float f=h.phase;
   if(_forgeActive&&_forgeEarly&&strikeIndex==3)return;
   // One rotating chain spans both passes. Actual contact is a separate cue.
   if(_hammerAirPending&&f>=StarFirst-.08f){
     _hammerAirPending=false;Play("HammerCast",.68f,.94f);
   }
   // Steer within the original arc. Neutral and directly opposite input hold the last heading.
   if(f<StarSlam&&walk.sqrMagnitude>.01f&&V.Dot(walk,_spinOriginDir)>-.985f){
     float target=Clamp(V.SignedAngle(_spinOriginDir,walk,Y),-StarTurnLimit,StarTurnLimit);
     _spinTurn=MoveTowards(_spinTurn,target,StarTurnRate*dt);
     h.d=Turn(_spinOriginDir,_spinTurn);
   }
   // Advance before each impact. Incremental steps preserve external knockback.
   float distance=StarTravel*ReachD(1)*(.32f*Seg(f,.055f,StarFirst)+.32f*Seg(f,StarFirst,StarSecond)
     +.36f*Seg(f,.49f,StarSlam));
   h.p=ClampArena(h.p+h.d*(distance-_spinTravelled));
   _spinTravelled=distance;
   if(Has("H08")&&strikeIndex<3){
     float active=Min(dt,Max(0,(StarSlam-f)*h.duration+dt));
     PullField(ForgePullCenter,special.radius*SkillSize+PullMargin,P("H08"),active);
   }
   if(_forgeActive&&_forgeEarly&&strikeIndex==1&&f>=StarSecond){
     strikeIndex=3;SpinStrike(3);h.phase=StarRecover+.06f;
     Tell("截锤   ·   提前砸地",2,.85f);return;
   }
   if(strikeIndex<3&&f>=(strikeIndex==0?StarFirst:strikeIndex==1?StarSecond:StarSlam))SpinStrike(++strikeIndex);
 }
 void SpinStrike(int index){
   bool slam=index==3;
   float movement=slam?(Has("H08")?P("H08",2):.55f):0;
   if(_forgeActive&&(_forgeEarly||Ft(1,"HE3")))movement=0;
   if(_elementsActive&&index==1)ElemGust();
   if(_elementsActive&&slam)ElemAnchor(1,h.p);
   bool connected=SkillPulse(h.p,(slam?StarSlamRadius:special.radius)*SkillSize,slam?(Ft(1,"HE3")?110:StarSlamPower):special.power,movement,slam?Aid.hammerSlam:Aid.hammerSweep);
   if(slam&&Ft(1,"HE3"))ForgeMakeField();
   if(slam){Impact(h.p,gold,.14f);Rocks(h.p,1.4f,15);}
   if(slam)Play("Weight0",.88f,.87f);
   else if(connected)Play("Weight1",.59f,index==1?1.07f:.97f);
 }
 void Hurl(){
   if(_forgeActive)_forgeKeepUntil=-1;
   hammerAt=h.p;hammerState=1;catchRequested=false;ClearFlight();
   float reach=P("H06")*ReachD(1),range=auto?reach:Clamp(Dist(mouseWorld,h.p),1,reach);
   hammerGoal=ClampArena(h.p+h.d*range);
   if(wild!=null)hammerGoal=Reach41(h.p,hammerGoal);
   h.Start(4,.31f);h.unarmed=true;nextTrail=0;h.rig.FlyHammer(hammerAt,false,timer);
   Play("HammerCast",.74f,1.06f);
 }
 void CatchHammer(){
   h.p=wild!=null?Reach41(h.p,hammerAt):hammerAt;h.act=0;ReturnHammer();
   SkillPulse(h.p,3.5f*SkillSize,220,P("H08",2),Aid.hammerCatch);
   Impact(h.p,gold,.11f);Play("Weight1",.82f,.9f);
 }
 void TickHammerWorld(float dt){
   TickHammerRepeats(dt);
   if(!_inRoom)foreach(var ally in allies)ally.rig.Pose(ally,timer);
   embers.RemoveAll(p=>timer>p.until+.0001f);
   if(embers.Count==0)nextBurn=0;
   else if(timer+.0001f>=nextBurn){
     nextBurn+=Max(.01f,embers[0].period);
     foreach(var e in mob){
       if(!Live(e))continue;
       foreach(var patch in embers)if(Dist(patch.at,e.p)<=patch.radius){
         Extra(e,patch.damage);break;
       }
     }
   }
   if(hammerState==0)return;
   if(hammerState==1||hammerState==3){
     bool back=hammerState==3;
     V goal=back?h.p:hammerGoal;
     hammerAt=V.MoveTowards(hammerAt,goal,P("H06",1)*VelocityD(1)*dt);
     foreach(var ally in allies)
       if(ally.hp<=0&&Dist(hammerAt,ally.p)<=.85f*SkillSize&&flightRescues.Add(ally))
         RescueHit(ally,hammerAt,back?Aid.hammerReturn:Aid.hammerThrow,RescueContact.Hammer);
     foreach(var e in Nearby(hammerAt,.85f*SkillSize))if(flightHits.Add(e)){
       Direct(e,1,(back?120:160)*SkillScale,special.proc);
       if(flightHits.Count==1){
         DawnCharge(special.energy,1);
         if(back||Dist(hammerAt,goal)>2.5f)PlayFrom("Weight1",hammerAt,.56f,1.07f);
       }
     }
     if(timer>=nextTrail){Scatter(hammerAt,1.2f*SkillSize);nextTrail=timer+.045f;}
     if(Dist(hammerAt,goal)<.001f){
       if(back){ReturnHammer();return;}
       hammerState=2;returnAt=timer+P("H06",2)*TimeD(1)+(Ft(1,"HE1B")?2:0);
       if(Ft(1,"HE1A")&&_forgeSkillHeld){returnAt=timer;catchRequested=false;}
       if(_elementsActive)ElemAnchor(1,hammerAt);
       SkillPulse(hammerAt,2.4f*SkillSize,120,0,Aid.hammerLand);PlayFrom("Weight0",hammerAt,.82f,.93f);
       if(Gear==null&&Has("H04"))Quake(hammerAt,0);
     }
   }
   if(hammerState==2&&h.act!=3){
     if(Has("H08"))PullField(hammerAt,4.8f*SkillSize+PullMargin,P("H08",1),dt);
     if(catchRequested&&h.dash<=0){
       catchRequested=false;bufTime=0;Face(true,hammerAt);
       h.Start(3,Max(.09f,Dist(h.p,hammerAt)/P("H06",3)));h.iframe=h.duration+.08f;
       Play("HammerSwing",.54f,1.12f);
     }else if(timer>=returnAt){
       hammerState=3;ClearFlight();PlayFrom("HammerCast",hammerAt,.54f,1.14f);
     }
   }
   h.rig.FlyHammer(hammerAt,hammerState==2,timer);
 }
 void DrawQuakes(){
   foreach(var e in mob)if(Live(e)&&e.quakeUntil>ControlTime(e)){
     glow.Halo(e.p+Y*.08f,.61f,.061f,gold,timer*3,PI*2*Clamp01((e.quakeUntil-ControlTime(e))/1.5f));
     for(int j=0;j<2;j++){
       V p=e.p+Y*(.22f+.27f*j);
       glow.Beam(p,p+X*.19f+Y*.2f,.05f,gold);glow.Beam(p,p-X*.19f+Y*.2f,.05f,gold);
     }
   }
 }
 // Small, horizontal highlight on the hammer as it gathers light.
 void HammerGlint(V point,float strength){
   glow.Disc(point,1.08f*strength,A(fire,.66f*strength));
   glow.Disc(point,.44f*strength,A(ivory,.96f*strength));
   foreach(int side in sides)glow.Beam(point,point+X*(side*1.48f*strength),.052f,A(gold,strength),0);
 }
 void DrawStar(){
   float t=h.phase;
   if(t<StarSlam&&Has("H08"))DrawPull(ForgePullCenter,special.radius*SkillSize,gold);
   if(t<.52f){
     // A short moving front edge for each swing. Stop at the lift, before the slam.
     float beat=t<.34f?StarFirst:StarSecond;
     float p=InverseLerp(beat-.074f,beat+.078f,t);
     if(p<=0||p>=1)return;
     float a=Atan2(h.d.x,h.d.z)+Lerp(2.7f,-2.7f,p);
     float r=special.radius*SkillSize;
     float fade=Sin(p*PI);
     V center=h.rig.root.position+Y*(beat==StarFirst?.8f:.44f);
     glow.Halo(center,r*.90f,.11f,A(fire,.62f*fade),a-.46f,2.45f,30);
     glow.Halo(center,r*.94f,.036f,A(gold,.94f*fade),a-.43f,2.05f,26);
     glow.Halo(center,r*.82f,.033f,A(gold,.78f*fade),a-.2f,2.2f,26);
   }else if(t<StarSlam){
     float rise=Seg(t,.52f,.59f);
     HammerGlint(h.rig.tip,rise);
     glow.Halo(h.rig.root.position+Y*.065f,StarSlamRadius*SkillSize,.037f,A(gold,.42f*rise));
   }else{
     float fade=1-Seg(t,StarSlam,StarRecover);
     HammerGlint(h.rig.tip,fade);
   }
 }
 void DrawSun(){
   V core=landing+Y*.09f;
   float r=HighRadius,t=h.phase;
   if(t<SunHit){
     float charge=Seg(t,0,SunHit),pulse=Clamp01((t*h.duration-sunPulses*ultimate.period)/ultimate.period);
     glow.Disc(core,r,A(fire,.09f+.13f*charge),true);
     glow.Halo(core,r,.052f,A(gold,.87f),0,PI*2,96);
     glow.Halo(core,r*.965f,.022f,A(gold,.65f),0,PI*2,96,.035f);
     glow.Halo(core,r*Seg(pulse,0,1),.075f,A(jade,.74f*Sin(PI*pulse)));
     for(int i=0;i<24;i++){
       V d=Dir(PI*i/12),rim=core+d*r;
       float flicker=.5f+.5f*Sin(i*2.4f+timer*14);
       glow.Beam(rim,rim-d*(.16f+.24f*flicker),.039f,A(gold,.93f),0);
       if(i%3!=0)continue;
       V foot=core+d*r*.84f;
       glow.Fire(foot,foot+Y*(1.08f+flicker)+d*.45f,.46f,A(gold,.64f+charge*.28f));
       glow.Disc(foot,.74f,A(fire,.35f+.35f*flicker));
       glow.Beam(foot,foot-d*(.64f+1.3f*charge),.068f,A(gold,.75f),0);
     }
     float shaft=.18f+.65f*Seg(t,SunHit-.15f,SunHit);
     glow.Fire(core,core+Y*9,1.36f,A(gold,shaft),.74f);
     glow.Beam(core,core+Y*8,.12f,A(ivory,shaft*.63f),.18f);
   }else{
     float p=InverseLerp(SunHit,SunHit+.21f,t),fade=(1-p)*(1-p);
     if(fade<=0)return;
     glow.Disc(core,r*.9f,A(gold,fade*.6f),true);
     glow.Fire(core,core+Y*10,1.82f,A(ivory,fade),.26f);
     for(int i=0;i<16;i++){
       V d=Dir(PI*i/8);
       float length=r*(i%2==0?1:.64f);
       glow.Beam(core+d*(p*length),core+d*length,.31f*fade,A(gold,fade),0);
     }
   }
 }
 void DrawArts(){
   foreach(var ally in allies)if(ally.hp>0){
     V feet=ally.rig.root.position;
     glow.Halo(feet+Y*.06f,.73f,.054f,jade);
     V c=feet+Y*1.45f;
     glow.Beam(c-X*.19f,c+X*.19f,.105f,jade);
     glow.Beam(c-Y*.25f,c+Y*.25f,.108f,jade);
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
   if(hammerState==2){
     float beat=.5f+.5f*Cos(timer*7);
     V basePoint=hammerAt+Y*.08f;
     glow.Disc(basePoint,1.48f,A(fire,.56f),true);
     glow.Halo(basePoint,1.05f,.048f,A(gold,.64f+.24f*beat));
     for(int i=0;i<7;i++){
       V d=Dir(i*PI*2/7);
       V p=basePoint+d*.47f;
       glow.Fire(p,p+Y*(.62f+.27f*Sin(timer*9+i)),.23f,A(gold,.86f));
     }
     if(h.act==3)HammerGlint(h.p+Y,.84f);
     if(Has("H08"))DrawPull(hammerAt,4.8f*SkillSize,gold);
   }else if(hammerState!=0){
     glow.Disc(hammerAt+Y*1.24f,.95f,A(fire,.54f));
     glow.Disc(hammerAt+Y*.06f,.86f,A(gold,.17f),true);
   }
   if(h.act==2){
     HammerGlint(h.rig.tip,h.phase);
     float angle=HammerArc*ForgeRadius(0)*Deg2Rad,range=basicForm.range*HammerRangeScale(h.phase);
     float start=Atan2(h.d.x,h.d.z)-angle*.5f;
     V center=h.p+Y*(_lift+.08f);
     Color tint=h.phase>=1?gold:ivory;
     glow.Halo(center,range,.065f,tint,start,angle);
     for(int i=0;i<2;i++){
       V dir=Dir(start+i*angle);
       glow.Beam(center+dir*.74f,center+dir*range,.042f,A(tint,.7f));
     }
   }
   if(h.act==5)DrawStar();
   if(h.act==6)DrawSun();
 }
}
