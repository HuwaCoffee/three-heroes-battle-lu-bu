using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash {
 // A pending tap owns its release and aim, even when it arrives during recovery.
 bool nextManual,nextLoose,nextAuto,bowManual,loose,automatic,fullCue;
 V nextAim,releaseAim;
 float bowSpeed;
 float DrawAmount=>InverseLerp(TapTime/bowSpeed,h.duration,h.phase*h.duration);
 float BowRange(float fraction)=>Lerp(TapRange,basicForm.range,fraction)*(Has("R05")?P("R05")*.01f:1);
 float FanRange=>special.radius*(1+S("AOE")*.01f);
 bool Drawing=>role==1&&h!=null&&(h.act==1||h.act==5)&&!h.fired;
 void Nock(bool manual,bool autoLoose){
   if(bufTime>0||h.act==5&&!h.fired)return;
   nextManual=manual;nextAuto=autoLoose;nextLoose=false;nextAim=mouseWorld;
   buffer=1;bufTime=.3f;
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
 void BowControls(){
   BowButton(mouseAim,Down(KeyCode.Q)||Down(KeyCode.J),_attackPressed,Key(KeyCode.Q)||Key(KeyCode.J));
   if(Key(KeyCode.Space))Queue(7);
   else if(Key(KeyCode.R))Queue(6);
   else if(Key(KeyCode.E)||Input.GetMouseButtonDown(1))Queue(5);
 }
 void BeginDraw(bool rain){
   bowSpeed=rain?1:1+BonusSpeed()*.01f;
   bowManual=rain?!auto:nextManual;
   automatic=rain||nextAuto;loose=!rain&&nextLoose;releaseAim=nextAim;
   float duration=rain?P("R17"):Has("R03")?P("R03"):basicForm.wind;
   h.Start(rain?5:1,Max(.001f,duration/bowSpeed));
   h.release=1;bufTime=0;fullCue=false;
   if(rain&&duration==0)h.phase=1;
 }
 void BowPlayer(float dt){
   if(h.fired&&h.act!=0&&h.phase>=1)h.act=0;
   if(bufTime>0&&h.dash<=0){
     if(buffer==7&&cd[3]<=0){
       Face();if(walk.sqrMagnitude>.01f)h.d=walk.normalized;
       h.act=0;h.dash=.235f;h.iframe=.325f;cd[3]=cap[3];bufTime=0;trail.Clear();
       Spray(h.p,gold,16,2);Play("Swing1",.58f,.82f);
     }else if(buffer==6&&spirit>=100){bufTime=0;CastUltimate();}
     else if(buffer==5&&cd[1]<=0)BeginDraw(true);
     else if(buffer==1&&h.act==0)BeginDraw(false);
   }
   bufTime-=dt;
   V speed=walk*MoveSpeed();
   if(h.dash>0){
     speed=h.d*Lerp(20,13,1-h.dash/.235f);
     LineFx(h.p+Y*.65f,h.p+speed*dt+Y*.65f,.73f,gold,.16f);
   }else if(Drawing){
     bool rain=h.act==5;
     h.phase=Clamp01(h.phase);
     Face(bowManual,loose?releaseAim:mouseWorld);
     if(!automatic&&!loose&&h.phase>=1&&!fullCue){
       fullCue=true;Play("Near",.28f,1.72f);
     }
     bool fire=automatic?h.phase>=1:loose&&h.phase*h.duration+.00001f>=TapTime/bowSpeed;
     if(fire){
       if(rain)CastSpecial();else{FireArrows(false,DrawAmount);uses[0]++;}
       h.fired=true;h.duration=rain?.2f:BowRecovery/bowSpeed;h.phase=0;
       speed=V.zero;
     }else speed*=DrawMove;
   }else if(h.act!=0){
     // Only the instant of release plants the feet. Recovery gates the next shot.
     speed*=SmoothStep(0,1,InverseLerp(.2f,.58f,h.phase));
   }else if(walk.sqrMagnitude>.01f)h.d=PlanarTurn(h.d,walk,dt*19);
   else if(Nearest(h.p) is Unit target)h.d=PlanarTurn(h.d,target.p-h.p,dt*9);
   h.v=V.zero;h.Walk(dt,speed);h.p=ClampArena(h.p);
 }
 V RainDirection(int i)=>Turn(h.d,RainArc*(i/(RainCount-1f)-.5f));
 void FireArrows(bool rain,float fraction){
   var v=new Volley{rain=rain};
   float range=rain?FanRange:BowRange(fraction);
   float speed=rain?RainSpeed*(1+P("R17",2)*.01f):basicForm.speed;
   float power=rain?special.power*(1+P("R17",1)*.01f):
     Lerp(TapPower,basicForm.power,fraction)*(1+P("R03",2)*.01f*fraction);
   if(!rain&&Has("R01"))power*=P("R01",1)*.01f;
   void Emit(V dir,float side=0){
     V at=ClampArena(h.p+Turn(h.d,90)*side);
     shots.Add(new Bolt{volley=v,origin=at,p=at,d=dir,left=range,speed=speed,factor=power});
   }
   if(rain){
     for(int i=0;i<RainCount;i++)Emit(RainDirection(i));
   }else if(Has("R05")){Emit(h.d,-P("R05",1));Emit(h.d,P("R05",1));}
   else{
     if(Has("R01")){Emit(Turn(h.d,-P("R01")));Emit(Turn(h.d,P("R01")));}
     Emit(h.d);
   }
   Play("Arrow",rain?.9f:.68f,rain?1.32f:Lerp(1.42f,.94f,fraction));
 }
 void ArrowHit(Bolt b,Unit e){
   var v=b.volley;v.counts.TryGetValue(e,out int prior);
   if(v.rain?prior>0&&!Has("R18"):Has("R01")&&prior>=N("R01",2))return;
   float power=b.factor;
   if(v.rain&&prior>0)power*=P("R18")*.01f;
   if(!v.rain)power*=1+b.jumps*P("R02",2)*.01f;
   v.counts[e]=prior+1;
   Direct(e,v.rain?1:0,power,v.rain?special.proc:basicForm.proc,first:!v.connected,volley:v);
   Connect(v);
 }
 void Detonate(Bolt b,V center){
   float radius=P("R03",1);
   Bright(center,fire,1.35f);Spray(center+Y*.6f,gold,24,5);Play("Weight1",.66f,.82f);
   foreach(var e in Nearby(center,radius))if(Live(e))ArrowHit(b,e);
 }
 bool StepArrow(Bolt b,float dt){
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
   foreach(var e in mob){
     if(!Live(e)||b.touched.Contains(e))continue;
     V delta=e.p-from;float t=V.Dot(delta,b.d),radius=.24f+.39f*e.size;
     if(t<0&&delta.sqrMagnitude>radius*radius)continue;
     float side2=(delta-b.d*Clamp(t,0,length)).sqrMagnitude;
     if(side2>radius*radius)continue;
     if(pierce){b.touched.Add(e);ArrowHit(b,e);continue;}
     float at=Max(0,t-Sqrt(Max(0,radius*radius-(delta-b.d*t).sqrMagnitude)));
     if(at<earliest){first=e;earliest=at;}
   }
   if(first!=null){
     if(blast){Detonate(b,first.p);return true;}
     b.touched.Add(first);ArrowHit(b,first);
     if(!rain&&b.jumps<N("R02",1)){
       var next=Closest(first.p,P("R02"),b.touched);
       if(next!=null){
         b.p=first.p;b.seeking=next;b.jumps++;b.left=P("R02");
         b.d=(next.p-b.p).normalized;return false;
       }
     }
     return true;
   }
   if(done&&blast)Detonate(b,b.p);
   return done;
 }
}
