using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 const float Split=.445f,SpinWind=.18f,OmniWind=.1f,Blink=.2f;
 static readonly Color jade=Ink(0x61ffec);
 float spirit;
 bool second,_queuedTwinManual;
 V _queuedTwinPoint,omniCenter;
 int strikeIndex,steps;
 bool practice;
 Unit movingTarget;
 int patrolDir;
 static readonly string[] bowKeys={"","R05","R04","R03","R01","R02","R17","R18","R19"};
 static readonly string[] hammerKeys={"","H01","H02","H03","H04","H05","H06","H07","H08"};
 string[] trialKeys=>role==2?hammerKeys:role==1?bowKeys:swordKeys;
 static readonly string[] swordKeys={"","J01","J04","J03","J02","J13","J18","J19","J22"};
 void StartPractice(int hero=0){
   role=hero;StartRun();practice=true;quota=0;
   ClearFX();
   V[] spots={Z*1.43f,Z*1.28f-X*1.06f,Z*1.28f+X*1.06f,Z*5.3f,X*4.2f,-X*4.2f};
   if(role==1){
     h.p=-X*6;zoom=1.18f;
     spots=new[]{X*3.7f,X*7.4f,X*12.6f,X*4.8f+Z*2.6f,X*4.8f-Z*2.6f,
       X*3.2f+Z*4.9f,X*3.2f-Z*4.9f,X*8.4f+Z*4.2f,X*8.4f-Z*4.2f};
   }
   if(role==2){
     h.p=-X*3;zoom=1.12f;h.hp=h.max*.5f;
     spots=new[]{X*2.3f,X*5.25f,X*7.4f,X*9.7f,X*2.5f+Z*1.9f,X*2.5f-Z*1.9f,X*4.05f-Z*2.45f};
     var ally=new Unit(1,h.p+X*1.2f+Z*3.6f){max=200,hp=90,d=-Z};
     allies.Add(ally);ally.rig.Pose(ally,0);
   }
   for(int i=mob.Count-1;i>=0;i--){
     var e=mob[i];
     if(i>=spots.Length){e.rig.Dispose();mob.RemoveAt(i);continue;}
     e.wait=0;e.max=e.hp=100000;e.p=h.p+spots[i];e.d=-spots[i].normalized;
     e.rig.root.gameObject.SetActive(true);e.rig.Pose(e,0);
   }
   if(role==2){movingTarget=mob[mob.Count-1];patrolDir=1;}
   h.d=role==0?Z:X;spirit=100;View(1);h.rig.Pose(h,0);DrawFX(0);
   noticeT=0;
 }
 void PracticePick(int keyIndex){
   // Rebuild only the practice loadout. Keep positions so the same targets can be compared.
   var ids=new List<string>();
   foreach(int index in got)ids.Add(catalog[index].id);
   string id=trialKeys[keyIndex];
   if(role==2){
     if(keyIndex==0)ids.Clear();
   }else if(role==1){
     if(keyIndex==0)ids.Clear();
     else ids.RemoveAll(old=>BowConflict(id,old));
   }else if(keyIndex<4&&!ids.Contains(id))ids.RemoveAll(old=>catalog[IndexOfReward(old)].group=="剑术");
   if(id!=""&&!ids.Remove(id)){
     if(ids.Count==2){Tell("已满 · 再选一次可卸下");return;}
     ids.Add(id);
   }
   StopBlade();ClearFX();hold=0;h.act=0;h.jump=false;h.dash=0;h.v=V.zero;cd[1]=cd[3]=0;
   float previousHp=h.hp;
   got.Clear();InitGrowth();spirit=100;
   foreach(string item in ids)Grant(IndexOfReward(item));
   if(Has("J13"))h.hp=Min(previousHp,h.max);
   if(role==2){
     h.hp=h.max*.5f;h.iframe=0;ClearThrown();
     foreach(var a in allies)a.hp=a.max*.45f;
     foreach(var dummy in mob){dummy.max=dummy.hp=100000;dummy.quakeUntil=0;dummy.v=V.zero;}
     if(Has("H02")){var front=Nearest(h.p);if(front!=null)front.hp=front.max=50;}
   }
   Play("Choose",.52f);
   noticeT=0;
 }
 void StopBlade(){ResetHammer();ClearShelf();_rainVolley=null;shots.Clear();zones.Clear();zone=null;high=false;bufTime=0;trail.Clear();}
 void ResetBlade(){
   StopBlade();spirit=30;second=false;
   cam.transform.rotation=Quaternion.Euler(48,0,0);
 }
 void Gain(float value){
   if(spirit>=100)return;
   spirit=Min(100,spirit+value);
   if(spirit>=100){
     Play("Near",.7f,1.45f);Ring(h.p,1.62f,jade,.42f);
     Popup(h.p+Y*2.1f,"能量已满  ·  R",jade,true);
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
   if(role==1){BowPlayer(dt);return;}
   if(role==2){HammerPlayer(dt);return;}
   if(h.act==6)TickOmni();
   else if(h.act==1){
     bool nextCut=role==0&&buffer==1&&bufTime>0;
     if(h.phase>=1||nextCut&&h.phase+.00001f>=chainAt)h.act=0;
     // A held chain stays planted. Releasing it gives movement priority over the backswing.
     // Keep the original attack clock so stepping cannot restart the attack.
     else if(!h.jump&&strikeIndex>0&&h.phase>=walkAt&&walk.sqrMagnitude>.01f&&!(nextCut&&Has("J01")))
       h.recoverWalk=true;
   }
   if(zone!=null&&buffer==7)bufTime=0;
   // A full-energy R tapped during the leap may start only after the landing hit.
   bool landingPending=h.act==1&&h.jump&&strikeIndex==0;
   if(bufTime>0&&h.dash<=0&&h.act!=6&&!landingPending){
     int a=buffer;
     if(a==7&&cd[3]<=0){
       Face();if(walk.sqrMagnitude>.01f)h.d=walk.normalized;
       h.act=0;h.dash=.235f;h.iframe=.325f;cd[3]=cap[3];bufTime=0;trail.Clear();
       Spray(h.p,gold,16,2);Play("Swing1",.58f,.82f);
     }else if(a==6&&spirit>=100){
       bufTime=0;
       CastUltimate();
     }else if(a==5&&cd[1]<=0){
       CastSpecial();
     }else if(a==1&&h.act==0){
       BeginBasic();
     }
   }
   bufTime-=dt;
   V speed=walk*MoveSpeed();
   if(h.dash>0){
     V from=h.p;speed=h.d*Lerp(20,13,1-h.dash/.235f);
     LineFx(from+Y*.65f,from+speed*dt+Y*.65f,.73f,gold,.16f);
   }else if(h.act==1){
     if(strikeIndex==0&&h.phase>=h.release){strikeIndex++;FireBasic();}
     if(h.recoverWalk){
       if(walk.sqrMagnitude>.01f)h.d=PlanarTurn(h.d,walk,dt*19);
     }else speed=V.zero;
   }else if(h.act==6){
     speed=V.zero;
   }else if(h.act==5){
     if(Has("J22"))speed=V.zero;
   }else if(walk.sqrMagnitude>.05f)h.d=PlanarTurn(h.d,walk,dt*19);
   else if(Nearest(h.p) is Unit enemy)h.d=PlanarTurn(h.d,enemy.p-h.p,dt*9);
   h.v=V.zero;h.Walk(dt,speed);h.p=ClampArena(h.p);
 }
 void Area(V p,float radius,int damage,int source,Color tint){
   Ring(p,radius,tint,.34f);Spray(p+Y*.3f,tint,14,4);
   foreach(var e in mob)if(Dist(e.p,p)<radius)Hit(e,damage,source,p,2);
 }
 void Blades(float dt){
   TickCombat(dt);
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
   DrawCombat();if(role==2)DrawArts();
 }
}
