using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash {
 // A pending tap owns its release and aim, even when it arrives during recovery.
 bool nextManual,nextLoose,nextAuto,bowManual,loose,automatic,fullCue;
 V nextAim,releaseAim;
 float bowSpeed,nextArrowAt,waitingArrowPhase=-1;
 float DrawAmount=>InverseLerp(TapTime/bowSpeed,h.duration,h.phase*h.duration);
 float BowRange(float fraction)=>Lerp(TapRange,basicForm.range,fraction)*(Has("R05")?P("R05")*.01f:Ft(0,"RQ2A")&&fraction>=.999f?.8f:1);
 float FanRange=>special.radius;
 Volley _rainVolley;
 int _rainIndex;
 float _rainInterval;
 bool _rainByMouse,_rainReleased;
 V _rainAim;
 bool Drawing=>role==1&&h!=null&&(h.act==1||h.act==5)&&!h.fired;
 void Nock(bool manual,bool autoLoose){
   if(bufTime>0||Drawing&&waitingArrowPhase>=0)return;
   nextManual=manual;nextAuto=autoLoose;nextLoose=false;nextAim=mouseWorld;
   buffer=1;
   bufTime=h.act==1&&h.fired?Max(.3f,(1-h.phase)*h.duration+.02f):.3f;
 }
 void BowButton(bool mouseHeld,bool keyHeld,bool mouseDown,bool keyDown){
   // Sample button-up before processing a fresh press. Never auto-repeat a held button.
   if(Drawing&&h.act==1&&!automatic&&!loose&&(!(bowManual?mouseHeld:keyHeld)||(bowManual?mouseDown:keyDown))){
     loose=true;releaseAim=mouseWorld;
   }
   if(mouseDown||keyDown)Nock(mouseDown,false);
   if(bufTime>0&&buffer==1&&!nextLoose&&!nextAuto&&!(nextManual?mouseHeld:keyHeld)){
     nextLoose=true;nextAim=mouseWorld;
   }
 }
 // Only the button that started the draw can release it, including a buffered tap.
 void RainButton(bool rightHeld,bool keyHeld,bool rightDown,bool keyDown,bool allowPress=true){
   bool pending=h.act==5&&!h.fired||buffer==5&&bufTime>0;
   if(!pending&&allowPress&&(rightDown||keyDown)){
     Queue(5);
     if(buffer!=5||bufTime<=0)return;
     _rainByMouse=rightDown;_rainReleased=false;
     if(_forgeActive){_forgeRainStart=(mouseWorld-h.p).normalized;_forgeRainEnd=V.zero;}
   }else if(!pending||_rainReleased)return;
   bool held=_rainByMouse?rightHeld:keyHeld;
   bool pressedAgain=pending&&(_rainByMouse?rightDown:keyDown);
   if(held&&!pressedAgain)return;
   V aim=mouseWorld-h.p;aim.y=0;
   _rainAim=aim.sqrMagnitude>.02f?aim.normalized:h.d;
   _rainReleased=true;
 }
 void BeginDraw(bool rain){
   waitingArrowPhase=-1;
   bowSpeed=rain?1:1+BonusSpeed()*.01f;
   bowManual=rain?!auto:nextManual;
   automatic=rain?auto:nextAuto;loose=!rain&&nextLoose;releaseAim=nextAim;
   float duration=rain?(Has("R17")?P("R17"):special.life):Has("R03")?P("R03"):basicForm.wind;
   h.Start(rain?5:1,Max(.001f,duration/bowSpeed));
   if(_forgeActive&&!rain)_forgeDrawAt=timer+h.duration;
   if(_forgeActive&&rain)_forgeAssist=null;
   h.release=1;bufTime=0;fullCue=false;
 }
 void BowPlayer(float dt){
   if(h.fired&&h.act!=0&&h.phase>=1)h.act=0;
   if(bufTime>0&&h.dash<=0){
     if(buffer==7&&cd[3]<=0){
       if(_forgeActive)ForgeDashStart();
       _rainVolley=null;
       Face();if(walk.sqrMagnitude>.01f)h.d=walk.normalized;
       h.act=0;h.dash=.235f;h.iframe=.325f;cd[3]=cap[3];bufTime=0;trail.Clear();
       Spray(h.p,gold,16,2);PlayDash();
     }else if(buffer==6&&spirit>=100){bufTime=0;CastUltimate();}
     else if(buffer==5&&cd[1]<=0)BeginDraw(true);
     else if(buffer==1&&h.act==0)BeginDraw(false);
   }
   // Keep one deliberate follow-up through windup and sweep. A dash replaces it.
   if(h.act!=5||buffer!=1)bufTime-=dt;
   V speed=walk*MoveSpeed();
   if(h.dash>0){
     speed=h.d*Lerp(20,13,1-h.dash/.235f);
     LineFx(h.p+Y*.65f,h.p+speed*dt+Y*.65f,.73f,gold,.16f);
   }else if(Drawing){
     bool rain=h.act==5;
     h.phase=waitingArrowPhase>=0?waitingArrowPhase:Clamp01(h.phase);
     bool released=rain?_rainReleased:loose;
     if(rain&&!automatic&&released)h.d=_rainAim;
     else Face(bowManual,loose?releaseAim:mouseWorld,true);
     if(!automatic&&!released&&h.phase>=1&&!fullCue){
       fullCue=true;Play("BowReady",.47f,rain?.94f:1.03f);
     }
     bool fire=rain?h.phase>=1&&(automatic||released):
       automatic?h.phase>=1:loose&&h.phase*h.duration+.00001f>=TapTime/bowSpeed;
     // A released arrow may have to wait for the previous shot's cadence.
     // Freeze its charge so the wait cannot turn a tap into a charged shot.
     if(fire&&!rain&&timer+.00001f<nextArrowAt){
       waitingArrowPhase=h.phase;
       fire=false;
     }
     if(fire){
       if(rain)CastSpecial();
       else{
         FireArrows(DrawAmount);uses[0]++;
         nextArrowAt=timer+tapInterval/bowSpeed;
         waitingArrowPhase=-1;
         h.duration=bowRecovery/bowSpeed;
       }
       h.fired=true;h.phase=0;
       speed=V.zero;
     }else speed*=DrawMove;
   }else if(h.act==5){
     if(_rainVolley!=null)EmitRain(h.phase*h.duration);
     speed*=SmoothStep(0,1,InverseLerp(h.release,1,h.phase));
   }else if(h.act!=0){
     // Only the instant of release plants the feet. Recovery gates the next shot.
     speed*=SmoothStep(0,1,InverseLerp(.2f,.58f,h.phase));
   }else if(walk.sqrMagnitude>.01f)h.d=PlanarTurn(h.d,walk,dt*19);
   else if(Nearest(h.p) is Unit target)h.d=PlanarTurn(h.d,target.p-h.p,dt*9);
   h.v=V.zero;h.Walk(dt,speed);h.p=ClampArena(h.p);
 }
 V RainDirection(int i)=>_forgeActive?ForgeFan(i):Turn(h.d,RainArc*(.5f-i/(RainCount-1f)));
 void BeginRain(){
   // All arrows share the release direction, hit counts, energy and cooldown.
   _rainVolley=new Volley{rain=true,elSerial=uses[1]};_rainIndex=0;
   _rainInterval=_forgeActive?special.period:special.period/Sqrt(1+P("R17",2)*.01f);
   if(_forgeActive)_forgeRainEnd=h.d;
   float sweep=(ForgeFanCount-1)*_rainInterval;
   h.duration=sweep+RainRecovery;h.release=sweep/h.duration;
   EmitRain(0);
 }
 void EmitRain(float elapsed){
   while(_rainIndex<ForgeFanCount&&elapsed+.00001f>=_rainIndex*_rainInterval){
     int i=_rainIndex++;
     V dir=RainDirection(i);
     shots.Add(new Bolt{volley=_rainVolley,origin=h.p,p=h.p,d=dir,left=FanRange,
       speed=RainSpeed*(1+P("R17",2)*.01f),factor=special.power*(_forgeActive?1:1+P("R17",1)*.01f)});
     // The whole fan is one release, including the accelerated volley.
     if(i==0)Play("VolleyBow",.76f,Clamp(.04f/_rainInterval,.88f,1.23f));
   }
   if(_rainIndex==ForgeFanCount)_rainVolley=null;
 }
 void FireArrows(float fraction){
   if(_forgeActive){ForgeBowFire(fraction);return;}
   var v=new Volley{draw=fraction,elSerial=uses[0]+1};
   float range=BowRange(fraction),speed=basicForm.speed;
   float power=Has("R05")?P("R05",2):Lerp(TapPower,Has("R03")?P("R03",2):basicForm.power,fraction);
   if(Has("R01"))power*=P("R01",1)*.01f;
   void Emit(V dir,float side=0){
     V at=ClampArena(h.p+Turn(h.d,90)*side);
     shots.Add(new Bolt{volley=v,origin=at,p=at,d=dir,left=range,speed=speed,factor=power});
   }
   if(Has("R05")){Emit(h.d,-P("R05",1));Emit(h.d,P("R05",1));}
   else{
     if(Has("R01")){Emit(Turn(h.d,-P("R01")));Emit(Turn(h.d,P("R01")));}
     Emit(h.d);
   }
   Play("Arrow",Lerp(.5f,.74f,fraction),Lerp(1.14f,.93f,fraction));
 }
 void ArrowHit(Bolt b,Unit e){
   var v=b.volley;v.counts.TryGetValue(e,out int prior);
   if(v.rain?prior>0&&!Has("R18"):Has("R01")&&prior>=N("R01",2))return;
   if(e.kind==0){
     // Count one release per target. Extra arrows only contribute the smaller follow-up value.
     float points=v.rain?(prior>0?Aid.rainExtra:Aid.rain):
         prior>0?Aid.arrowExtra:Lerp(Aid.arrowTap,Has("R03")?Aid.arrowBlast:Aid.arrowFull,v.draw);
     if(RescueHit(e,b.origin,points,prior>0?RescueContact.Beat:RescueContact.Arrow))v.counts[e]=prior+1;
     return;
   }
   float power=b.factor;
   if(v.rain&&prior>0)power*=P("R18")*.01f;
   if(!v.rain&&b.jumps>0){
     float change=P("R02",2)*.01f;
     // Scale the unrounded arrow power. Crit and target modifiers still roll per hit.
     power*=change<0?Pow(1+change,b.jumps):1+b.jumps*change;
   }
   v.counts[e]=prior+1;
   Direct(e,v.rain?1:0,power,v.rain?special.proc:basicForm.proc,first:!v.connected,volley:v);
   Connect(v);
 }
 void Detonate(Bolt b,V center){
   float radius=P("R03",1);
   Bright(center,fire,1.35f);Spray(center+Y*.6f,gold,24,5);
   PlayFrom("ArrowBlast",center,.72f,.98f);
   foreach(var ally in allies)
     if(ally.hp<=0&&Dist(ally.p,center)<=radius&&!WildBlocked(center,ally.p))ArrowHit(b,ally);
   foreach(var e in Nearby(center,radius))if(Live(e))ArrowHit(b,e);
 }
 bool StepArrow(Bolt b,float dt){
   if(_forgeActive)return ForgeArrowStep(b,dt);
   bool rain=b.volley.rain,blast=!rain&&Has("R03");
   if(Live(b.seeking)&&Dist(b.p,b.seeking.p)>.001f)b.d=(b.seeking.p-b.p).normalized;
   float step=Min(b.left,dt*b.speed);
   V from=b.p,end=from+b.d*step;
   b.p=ClampArena(end);b.left-=step;
   bool done=b.left<.0001f||Dist(end,b.p)>.0001f;
   // Sweep the entire segment so charged volleys don't skip narrow targets.
   float length=Dist(from,b.p);
   bool pierce=rain?Has("R19"):Has("R04");
   Unit first=null;float earliest=float.MaxValue;
   void Sweep(Unit e){
     if(b.touched.Contains(e))return;
     V delta=e.p-from;float t=V.Dot(delta,b.d),radius=.24f+.39f*e.size;
     if(t<0&&delta.sqrMagnitude>radius*radius)return;
     float side2=(delta-b.d*Clamp(t,0,length)).sqrMagnitude;
     if(side2>radius*radius)return;
     if(e.kind==0&&(RescueTarget(e)==null||WildBlocked(b.origin,e.p)))return;
     if(pierce){b.touched.Add(e);ArrowHit(b,e);return;}
     float at=Max(0,t-Sqrt(Max(0,radius*radius-(delta-b.d*t).sqrMagnitude)));
     if(at<earliest){first=e;earliest=at;}
   }
   foreach(var e in mob)if(Live(e))Sweep(e);
   foreach(var ally in allies)if(ally.hp<=0)Sweep(ally);
   if(first!=null){
     FadeArrow(b,Max(0,length-earliest),true);
     if(blast){Detonate(b,first.p);return true;}
     b.touched.Add(first);ArrowHit(b,first);
     if(first.kind!=0&&!rain&&b.jumps<N("R02",1)){
       var next=Closest(first.p,P("R02"),b.touched);
       if(next!=null){
         b.origin=b.p=first.p;b.seeking=next;b.jumps++;b.left=P("R02");
         b.d=(next.p-b.p).normalized;return false;
       }
     }
     return true;
   }
   if(done){
     FadeArrow(b,0,blast);
     if(blast)Detonate(b,b.p);
   }
   return done;
 }
}
