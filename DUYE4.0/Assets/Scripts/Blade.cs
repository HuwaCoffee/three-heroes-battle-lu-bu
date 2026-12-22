using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 // Times in seconds. One input commits to both cuts unless cancelled by a skill or dodge.
 const float Split=.445f,SpinWind=.18f,SpinLife=2.18f,OmniWind=.15f,Blink=.155f;
 const float TwinTime=.83f;
 static readonly Color jade=Ink(0x61ffec);
 float spirit,spinNext;
 bool second;
 bool _queuedTwinManual,_twinManual;
 V _queuedTwinPoint;
 int strikeIndex,steps;
 V omniCenter;
 Unit previous;
 float SpinRadius=>perk[4]?5.15f:3.74f;
 class Wave { public V p,d;public float life; public int damage; public HashSet<Unit> hit=new(); }
 class Wake {public V p;public float life=.76f,tick;}
 readonly List<Wave> waves=new();
 readonly List<Wake> wakes=new();
 void StopBlade(){arrows.Clear();waves.Clear();wakes.Clear();previous=null;bufTime=0;trail.Clear();}
 void ResetBlade(){
   StopBlade();spirit=30;second=false;
   cam.transform.rotation=Quaternion.Euler(48,0,0);
 }
 void Gain(float value){
   if(spirit>=100)return;
   spirit=Min(100,spirit+value);
   if(spirit>=100){
     Play("Near",.7f,1.45f);Ring(h.p,1.62f,jade,.42f);
     Popup(h.p+Y*2.1f,"满势  ·  R",jade,true);
   }
 }
 void Face()=>Face(mouseAim,mouseWorld);
 void Face(bool manual,V point){
   var e=manual?null:Nearest(h.p);
   V d=manual?point-h.p:e!=null?e.p-h.p:walk;
   if(d.sqrMagnitude>.02f)h.d=d.normalized;
 }
 void Player(float dt){
   h.Tick(dt);cd[1]-=dt;cd[3]-=dt;
   if(h.act!=0&&h.phase>=1){
     if(role==0&&h.act==5&&perk[6])for(int i=0;i<10;i++)WaveAt(h.p,Dir(i*PI/5),72);
     if(role==0&&h.act==6)EndOmni();
     h.act=0;
   }
   if(bufTime>0&&h.dash<=0&&h.act!=6){
     int a=buffer;
     if(a==7&&cd[3]<=0){
       Face();if(walk.sqrMagnitude>.01f)h.d=walk.normalized;
       h.act=0;h.dash=.235f;h.iframe=.325f;cd[3]=cap[3];bufTime=0;trail.Clear();
       Spray(h.p,gold,16,2);Play("Swing1",.58f,.82f);
     }else if(a==6&&spirit>=100){
       bufTime=0;
       if(Nearest(h.p)==null){Tell("等待敌人现身   ·   剑势保留",0,1);}
       else{
         if(role!=0)BeginArt(6);else{
         spirit=0;omniCenter=h.p;previous=null;strikeIndex=0;steps=perk[8]?11:7;
         Face();h.Start(6,OmniWind+steps*Blink+.08f);h.iframe=h.duration+.31f;uses[2]++;trail.Clear();
         Play("Near",.77f,1.65f);Bright(h.p,jade,1.35f);Ring(h.p,2.3f,jade,.24f);}
       }
     }else if(a==5&&cd[1]<=0){
       if(role!=0)BeginArt(5);else{
       Face();bufTime=0;cd[1]=cap[1];h.Start(5,SpinLife);spinNext=SpinWind;
       strikeIndex=0;uses[1]++;h.iframe=.26f;Play("Outer",.82f,1.24f);trail.Clear();}
     }else if(a==1&&h.act==0){
       if(role!=0)BeginArt(1);else{
       _twinManual=_queuedTwinManual;
       Face(_twinManual,mouseAim?mouseWorld:_queuedTwinPoint);
       bufTime=0;h.Start(1,TwinTime);second=false;strikeIndex=0;uses[0]++;trail.Clear();}
     }
   }
   bufTime-=dt;
   V speed=walk*6.24f;
   float t=h.phase*h.duration;
   if(h.dash>0){
     V from=h.p;speed=h.d*Lerp(20,13,1-h.dash/.235f);
     LineFx(from+Y*.65f,from+speed*dt+Y*.65f,.73f,gold,.16f);
   }else if(role!=0&&h.act!=0){
     speed=PlayArt();
   }else if(h.act==1){
     // Releasing a manual attack keeps its first heading. Hold to steer the second cut.
     speed=V.zero;
     if(!second&&h.phase>=Split){
       second=true;
       if(!_twinManual||mouseAim)Face(_twinManual,mouseWorld);
     }
     if(strikeIndex==0&&h.phase>=.155f){Cut();strikeIndex++;}
     if(strikeIndex==1&&h.phase>=.655f){Cut();strikeIndex++;}
   }else if(h.act==5){
     speed*=1.08f;
     if(t>=SpinWind){
       if(perk[5])foreach(var e in mob){
         float d=Dist(h.p,e.p);
         if(e.wait<=0&&e.kind!=4&&d>1.2f&&d<SpinRadius+2.85f)e.p=V.MoveTowards(e.p,h.p,dt*(e.kind==3?4:10));
       }
       if(t>=spinNext&&strikeIndex<10){SpinTick();spinNext+=.2f;strikeIndex++;}
     }
   }else if(h.act==6){
     speed=V.zero;
     if(strikeIndex<steps&&t>=OmniWind+Blink*strikeIndex)JumpCut();
   }else if(walk.sqrMagnitude>.05f)h.d=PlanarTurn(h.d,walk,dt*19);
   else if(Nearest(h.p) is Unit enemy)h.d=PlanarTurn(h.d,enemy.p-h.p,dt*9);
   h.v=V.zero;h.Walk(dt,speed);h.p=ClampArena(h.p);
 }
 void Cut(){
   int count=0;
   float radius=second?3.48f:2.97f;
   Play(second?"Swing1":"Swing0",.78f,second?.89f:1.14f);
   foreach(var e in mob){
     V d=e.p-h.p;
     if(e.wait>0||e.hp<=0||d.magnitude>radius+.28f*e.size)continue;
     if(d.magnitude>1.15f&&V.Dot(d.normalized,h.d)<(second?-.23f:.09f))continue;
     count++;Hit(e,second?64:44,0,h.p,second?4:1);
   }
   if(count>0)Gain((second?11:7)+Min(6,2*(count-1)));
   if(perk[0])WaveAt(h.p,h.d,45);
   if(second){
     if(perk[1]){
       V p=h.p+h.d*1.78f;
       foreach(int side in sides)LineFx(p-X*1.95f+Y*(1+side),p+X*1.95f+Y*(1-side),.21f,gold,.28f);
       Area(p,2.5f,62,0,gold);
     }
     if(perk[2]){Area(h.p,4.45f,48,0,gold);Impact(h.p,gold,.074f);}
     if(perk[3]){
       WaveAt(h.p,Turn(h.d,-31),56);WaveAt(h.p,Turn(h.d,31),56);
     }
   }
 }
 void SpinTick(){
   int count=0;
   foreach(var e in mob)if(e.wait<=0&&e.hp>0&&Dist(e.p,h.p)<SpinRadius+e.size*.22f){
     Hit(e,32,1,h.p,0);count++;
   }
   if(count>0)Gain(5);
   if(strikeIndex%2==0){
     Play("Swing"+(strikeIndex/2%2),.55f,1.03f+.033f*strikeIndex);
     if(perk[7]&&Nearest(h.p) is Unit target){
       V d=(target.p-h.p).normalized;
       WaveAt(h.p,d,perk[0]?95:53);
       if(perk[3]){WaveAt(h.p,Turn(d,-31),56);WaveAt(h.p,Turn(d,31),56);}
     }
   }
 }
 void JumpCut(){
   float best=float.NegativeInfinity;Unit target=null;
   foreach(var e in mob){
     if(e.wait>0||e.hp<=0)continue;
     float score=(e.kind==4?200:e.kind==3?90:0)-Dist(e.p,h.p)*.69f-(e==previous?5:0);
     foreach(var x in mob)if(x.wait<=0&&x.hp>0&&Dist(x.p,e.p)<2.8f)score+=2;
     if(score>best){best=score;target=e;}
   }
   if(target==null){h.iframe=.31f;EndOmni();h.act=0;return;}
   V at=target.p,from=h.p;
   previous=target;
   V dir=Dist(from,at)<2.35f?Dir(strikeIndex*2.4f+.71f):(at-from).normalized;
   h.p=ClampArena(at+dir*1.03f);h.d=-dir;omniCenter=V.Lerp(omniCenter,at,.55f);
   trail.Clear();strikeIndex++;slashes++;
   Play("Swing"+strikeIndex%2,.65f,1.14f+.05f*(strikeIndex%4));
   LineFx(from+Y*.94f,h.p+Y*.91f,.3f,jade,.4f);
   LineFx(from+Y*.94f,h.p+Y*.91f,.075f,Color.white,.29f);
   V edge=Turn(dir,40)*2.45f+Y*(strikeIndex%2==0?1.03f:-.98f);
   LineFx(at+Y-edge,at+Y+edge,.34f,jade,.43f);
   LineFx(at+Y-edge,at+Y+edge,.084f,Color.white,.31f);
   V sweep=X*2.28f+Vup*(strikeIndex%2==0?1.51f:-1.51f);
   LineFx(at+Y-sweep,at+Y+sweep,.08f,jade,.36f);
   LineFx(at+Y*1.1f-sweep*.74f,at+Y*1.1f+sweep,.042f,Color.white,.23f);
   Ring(at,2.78f,jade,.27f);
   Bright(at,jade,1.13f);Spray(at+Y,jade,12,4);
   foreach(var e in mob)if(Dist(e.p,at)<2.78f)Hit(e,e==target?94:68,2,at,1);
   if(perk[9]&&strikeIndex%2==1){wakes.Add(new Wake{p=at});uses[3]++;}
 }
 void EndOmni(){
   if(strikeIndex==0)return;
   if(perk[10]){Area(h.p,5.45f,185,2,jade);Impact(h.p,jade,.17f);Play("Shatter0",.86f,.86f);}
   if(perk[11])Gain(35);
   Ring(h.p,2.44f,jade,.34f);h.iframe=.32f;trail.Clear();
 }
 void Area(V p,float radius,int damage,int source,Color tint){
   Ring(p,radius,tint,.34f);Spray(p+Y*.3f,tint,14,4);
   foreach(var e in mob)if(Dist(e.p,p)<radius)Hit(e,damage,source,p,2);
 }
 void WaveAt(V p,V d,int damage){
   waves.Add(new Wave{p=p,d=d.sqrMagnitude<.01f?h.d:d,life=.53f,damage=damage});uses[3]++;
 }
 void Blades(float dt){
   if(role!=0){AdvanceArrows(dt);return;}
   for(int i=waves.Count-1;i>=0;i--){
     var w=waves[i];w.life-=dt;w.p+=w.d*dt*17;
     foreach(var e in mob)if(e.wait<=0&&e.hp>0&&Dist(e.p,w.p)<1.37f&&w.hit.Add(e))Hit(e,w.damage,3,w.p,1);
     if(w.life<=0)waves.RemoveAt(i);
   }
   for(int i=wakes.Count-1;i>=0;i--){
     var w=wakes[i];w.life-=dt;w.tick-=dt;
     if(w.tick<=0){w.tick+=.2f;foreach(var e in mob)if(Dist(e.p,w.p)<2.5f)Hit(e,26,3,w.p,0);}
     if(w.life<=0)wakes.RemoveAt(i);
   }
 }
 void Swirl(V p,float radius,Color tint,float opacity){
   for(int k=0;k<3;k++){
     V prev=p;
     for(int j=0;j<=38;j++){
       float f=j/38f,a=timer*12.56637f+k*2.0944f+f*3.22f;
       V point=p+Dir(a)*radius*(.45f+.53f*f)+Y*(.19f+.86f*f);
       if(j>0){
         float curve=Sin(f*PI)*opacity;
         glow.Beam(prev,point,.085f,A(gold,curve*.73f));
         glow.Quad(prev,point,point-Y*.29f,prev-Y*.29f,A(tint,.34f*curve),A(tint,0));
         if(j%4==0)glow.Beam(point+Y*.19f,point+Y*.26f+Dir(a+1.57f)*.42f,.044f,A(gold,opacity),0);
       }
       prev=point;
     }
   }
   for(int i=0;i<6;i++){
     float start=timer*12.56637f+i*1.0472f;
     float r=radius*(.98f-.067f*(i%3));
     V origin=p+Y*(.34f+.27f*(i%3));
     glow.Halo(origin,r,.054f,A(tint,opacity*.86f),start,2.3f,32);
     glow.Halo(origin,r-.22f,.21f,A(tint,opacity*.32f),start+.2f,1.72f,29);
     glow.Halo(origin,r+.03f,.019f,A(Color.white,opacity*.86f),start+.74f,1.04f,18);
     V a=origin+Dir(start+1.37f)*r;glow.Disc(a,.54f,A(tint,opacity*.44f));
   }
 }
 void DrawBlades(){
   if(role!=0){DrawArts();return;}
   if(h.act==5)Swirl(h.p,SpinRadius,fire,Min(1,h.phase*10,(1-h.phase)*14));
   if(h.act==6)glow.Disc(h.p+Y,1.75f,A(jade,.45f));
   foreach(var w in waves){
     V p=w.p+Y*.88f-w.d*1.24f;
     float a=Atan2(w.d.x,w.d.z)-1.14f;
     glow.Halo(p,1.24f,.17f,A(gold,.82f),a,2.28f,24);
     glow.Halo(p,1.41f,.035f,Color.white,a,2.28f,24);
   }
   foreach(var w in wakes)Swirl(w.p,2.5f,jade,.44f*Clamp01(w.life*4));
 }
}
