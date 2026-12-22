using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 const float VolleyPeriod=.32f;
 const float HammerPush=4.4f;
 // Defeated enemies leave combat immediately. Finish the knockback on
 // their detached render rigs, without hitboxes or extra damage events.
 sealed class Thrown {
   public Rig rig;
   public V at,dir;
   public float distance,age;
   public Quaternion facing;
 }
 readonly List<Thrown> thrown=new();
 void ThrowDefeated(Unit e,V from,float push){
   thrown.Add(new Thrown{rig=e.rig,at=e.p,dir=(e.p-from).normalized,
     distance=push*.112f,facing=e.rig.root.rotation});
 }
 void ClearThrown(){
   foreach(var f in thrown)f.rig.Dispose();
   thrown.Clear();
 }
 void UpdateThrown(float dt){
   for(int i=thrown.Count-1;i>=0;i--){
     var f=thrown[i];float t=(f.age+=dt)/.26f;
     if(t>=1){f.rig.Dispose();thrown.RemoveAt(i);continue;}
     V p=ClampArena(f.at+f.dir*(f.distance*(1-(1-t)*(1-t))));
     p.y=.12f*Sin(PI*t)-.39f*Seg(t,.72f,1);
     f.rig.root.SetPositionAndRotation(p,Quaternion.AngleAxis(76*t,V.Cross(Y,f.dir))*f.facing);
   }
 }
 V landing;
 class Arrow {
   public V p,d;
   public int source,damage;
   public bool main;
   public float life=.66f;
   public readonly HashSet<Unit> touched=new();
 }
 readonly List<Arrow> arrows=new();
 readonly HashSet<Unit> frostBurst=new();
 void BeginArt(int act){
   Face();bufTime=0;strikeIndex=0;trail.Clear();second=false;
   if(act==1){
     h.Start(1,role==1?(perk[2]?.42f:.56f):.86f);uses[0]++;
     if(role==2)Play("Swing1",.68f,.7f);
   }else if(act==5){
     cap[1]=cd[1]=perk[7]?4:6.5f;
     h.Start(5,role==1?.73f:1.81f);uses[1]++;frostBurst.Clear();
     h.iframe=role==1?.22f:.54f;
     Play(role==1?"Near":"Outer",.58f,role==1?1.38f:.83f);
   }else{
     spirit=0;steps=perk[8]?7:5;
     var target=Nearest(h.p);
     landing=target!=null?target.p:h.p;
     omniCenter=h.p;
     h.Start(6,role==1?steps*VolleyPeriod:1.37f);uses[2]++;
     h.iframe=h.duration+.22f;
     Play("Near",.88f,role==1?1.4f:.65f);
     Ring(role==1?h.p:landing,role==1?1.7f:3.4f,Accents[role],.39f);
   }
 }
 V PlayArt(){
   float f=h.phase;
   if(role==1){
     if(h.act==6){
       if(strikeIndex<steps&&f*steps>=strikeIndex+.235f){
         if(Nearest(h.p) is Unit enemy)h.d=(enemy.p-h.p).normalized;
         FireFan(2,perk[9]?3:2,10,perk[10]?70:49);
         if(++strikeIndex==steps&&perk[11])Gain(35);
       }
     }else if(strikeIndex==0&&f>=.477f){
       strikeIndex++;
       if(h.act==1)FireFan(0,perk[0]?1:0,13,perk[1]?126:86);
       else FireFan(1,perk[4]?5:3,11,80);
     }
     return V.zero;
   }
   if(h.act==1){
     if(strikeIndex==0&&f>=.292f){
       strikeIndex++;
       int count=0;float radius=perk[0]?4.45f:3.65f;
       Play("Weight0",.83f,.8f);
       foreach(var e in mob){
         var offset=e.p-h.p;
         if(e.wait>0||e.hp<=0||offset.magnitude>radius+.23f*e.size)continue;
         if(offset.magnitude>1.15f&&V.Dot(offset.normalized,h.d)<-.14f)continue;
         count++;
         Hit(e,perk[1]?191:141,0,h.p,perk[2]?HammerPush*2:HammerPush);
         if(perk[2]&&e.kind==3)e.v+=offset.normalized*2.8f;
       }
       if(count>0)Gain((perk[3]?34:22)+Min(9,3*(count-1)));
     }
   }else if(h.act==5){
     if(strikeIndex<3&&f>=(strikeIndex==0?.24f:strikeIndex==1?.45f:.748f)){
       bool slam=++strikeIndex==3;
       float radius=(slam?4.7f:3.8f)+(perk[4]?1.4f:0);
       int count=0;
       foreach(var e in mob){
         if(e.hp<=0||e.wait>0||Dist(h.p,e.p)>radius)continue;
         Hit(e,slam?(perk[6]?280:165):72,1,h.p,!slam&&perk[5]?-9:slam?5:1);
         count++;
       }
       if(count>0)Gain(slam?19:11);
       Ring(h.p,radius,slam?sun:gold,.26f);
       if(slam){Impact(h.p,sun,.14f);Rocks(h.p,1.4f,15);}
       Play(slam?"Weight0":"Swing1",.76f,slam?.69f:.89f);
     }
     return walk*(f<.74f?4.6f:1.5f);
   }else{
     h.p=V.Lerp(h.origin,landing,Seg(f,.17f,.62f));omniCenter=h.p;
     if(strikeIndex==0&&f>=.618f){
       strikeIndex=1;SolarImpact(perk[9]?700:480);
       if(perk[11])Gain(35);
     }
     if(strikeIndex==1&&perk[10]&&f>=.823f){strikeIndex++;SolarImpact(215);}
   }
   return V.zero;
 }
 void SolarImpact(int damage){
   float r=perk[8]?8:6;
   Area(h.p,r,damage,2,sun);Impact(h.p,fire,.19f);Rocks(h.p,1.9f,25);
   for(int j=0;j<14;j++){
     V d=Dir(PI*j/7);
     LineFx(h.p+Y*.21f+d*.75f,h.p+Y*.12f+d*r,.13f,gold,.31f);
   }
   Play("Weight1",.94f,.61f);
 }
 void FireFan(int source,int sides,float angle,int power){
   Play("Arrow",.83f,source==0?1.26f:1.52f);
   for(int i=-sides;i<=sides;i++){
     var d=Turn(h.d,i*angle);
     arrows.Add(new Arrow{p=h.p+d*.42f,d=d,source=source,main=i==0,damage=source==0&&i!=0?power/2:power});
   }
 }
 void AdvanceArrows(float dt){
   for(int i=arrows.Count-1;i>=0;i--){
     var a=arrows[i];a.life-=dt;a.p+=a.d*dt*24;
     foreach(var e in mob){
       if(e.wait>0||e.hp<=0||Dist(e.p,a.p)>.29f+e.size*.49f||!a.touched.Add(e))continue;
       Hit(e,a.damage,a.source,h.p,.35f);
       if(a.source==0&&a.main&&a.touched.Count==1)Gain(perk[3]?28:18);
       if(a.source==1){
         if(e.kind<=2)e.freeze=perk[5]?1.6f:.9f;
         if(a.touched.Count==1)Gain(6);
         if(perk[6]&&frostBurst.Add(e)){uses[3]++;Area(e.p,2.15f,36,3,frost);}
       }
     }
     if(a.life<=0)arrows.RemoveAt(i);
   }
 }
 void DrawArts(){
   foreach(var a in arrows){
     V p=a.p+Y*1.03f,d=a.d,w=V.Cross(d,Y);
     Color c=a.source==0?ivory:frost;
     glow.Beam(p-d*.83f,p,.042f,c);
     glow.Beam(p-d*.17f,p+d*.08f,.14f,c,0);
     foreach(int side in sides)glow.Beam(p-d*.62f,p-d*.84f+side*w*.075f,.049f,c);
     if(a.source!=0)glow.Disc(p,.41f,A(frost,.58f));
   }
   if(role==1){
     foreach(var e in mob)if(e.freeze>0){
       glow.Halo(e.p+Y*.06f,.66f,.05f,frost);
       for(int i=0;i<5;i++){
         V d=Dir(PI*.4f*i);
         glow.Beam(e.p+d*.41f,e.p+Y*(.64f+i*.12f)+d*.62f,.25f,A(frost,.65f),0);
       }
     }
   }else if(h.act==5&&h.phase>.12f&&h.phase<.75f){
     Swirl(h.p,perk[4]?5.2f:3.8f,sun,.73f);
   }else if(h.act==6&&strikeIndex==0){
     float r=perk[8]?8:6;
     glow.Halo(landing+Y*.085f,r,.056f,gold);
     glow.Halo(landing+Y*.09f,r*(1-h.phase/.62f),.123f,sun);
     for(int i=0;i<9;i++){
       V p=landing+Dir(PI*2*i/9+timer*2)*1.54f;
       glow.Beam(p,p+Y*6,.19f,A(sun,.36f),.08f);
     }
   }
 }
}
