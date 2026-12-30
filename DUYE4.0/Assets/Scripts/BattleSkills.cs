using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash {
 sealed class Zone {
   public string type;
   public V p;
   public float radius,period,age,life;
   public int pulses;

 }
 Zone zone;
 readonly List<Zone> zones=new();
 bool high;
 V summit;
 float highAge,highDuration;
 Zone Field(string type,V p,float radius,float life,float period){
   var z=new Zone{type=type,p=p,radius=radius,life=life,period=period};
   zones.Add(z);return z;
 }
 void CastSpecial(){
   // Bow input is consumed at BeginDraw; a later queued attack belongs to recovery.
   if(role==0)bufTime=0;
   if(zone!=null)return;
   var skill=special;
   cap[1]=cd[1]=skill.cd*(1-S("CD")*.01f);uses[1]++;
   float radius=skill.radius;
   if(role==0){
     Face();
     zone=Field("JS2",h.p,radius,skill.life,skill.period);
     trail.Clear();h.Start(5,skill.life);
   }else BeginRain();
   if(Has("G02")){guardUntil=timer+P("G02",2);Shield(P("G02"));}
 }
 void PulseMain(Zone z){
   // Match the sustained whirl to grouped damage beats, including a spin that misses.
   int stride=Max(1,RoundToInt(.6f/z.period));
   if((z.pulses-1)%stride==0){
     bool first=z.pulses==1;
     Play("BladeArt",first?.69f:.48f,((z.pulses-1)/stride&1)==0?1:.96f);
   }
   if(_elementsActive&&z.pulses==1)ElemAnchor(1,z.p);
   RescueArea(z.p,z.radius,Aid.swordSpin);
   bool connected=false;
   foreach(var e in Nearby(z.p,z.radius)){
     if(!Live(e))continue;
     Direct(e,1,special.power,special.proc);
     connected=true;
   }
   if(connected)Charge(special.energy);
 }
 // Keep a small open center so enemies remain visible and can follow a moving caster.
 void PullField(V center,float radius,float speed,float dt){
   if(dt<=0)return;
   foreach(var e in mob){
     if(!Live(e)||e.kind==4||e.pushTime>0)continue;
     V toward=center-e.p;float distance=toward.magnitude;
     if(distance>radius)continue;
     e.pulling=true;
     float gap=distance-PullStop;
     V inward=distance>.001f?toward/distance:Dir(mob.IndexOf(e)*2.4f);
     V velocity=inward*Clamp(gap*6f,-4f,speed);
     // Spread neighbours along the rim, without counteracting the radial pull.
     if(gap<1.2f){
       V tangent=V.Cross(Y,inward);
       foreach(var other in mob){
         if(other==e||!Live(other))continue;
         V offset=e.p-other.p;float spacing=offset.magnitude;
         if(spacing>=.8f)continue;
         float side=V.Dot(tangent,offset);
         if(Abs(side)<.001f)side=mob.IndexOf(e)<mob.IndexOf(other)?-1:1;
         velocity+=tangent*(Sign(side)*(.8f-spacing)*7);
       }
     }
     e.p=ClampArena(e.p+V.ClampMagnitude(velocity,speed)*dt*(e.kind==3?.5f:1));
   }
 }
 void ReleasePull(Unit e,V center,float meters){
   if(!Live(e)||e.kind==4)return;
   V away=e.p-center;
   V dir=away.sqrMagnitude<.0001f?Dir(mob.IndexOf(e)*2.4f):away.normalized;
   e.releaseOffset=dir*meters*(e.kind==3?.5f:1);
   e.pushTime=PushDuration;
 }
 void TickZones(float dt){
   for(int i=0;i<zones.Count;i++){
     var z=zones[i];z.age+=dt;
     if(z==zone){
       z.p=h.p;
       z.radius=special.radius+P("J19")*Clamp01(z.age/z.life);
       if(Has("J18"))PullField(z.p,z.radius+P("J18",2),P("J18"),Min(dt,Max(0,z.life-z.age+dt)));
     }else if(z.type=="L03"||z.type=="F03")z.p=h.p;
     while((z.pulses+1)*z.period<=Min(z.age,z.life)+.0001f){
       z.pulses++;
       if(z==zone)PulseMain(z);else PulseField(z);
     }
     if(z.age+.0001f<z.life)continue;
     if(z==zone){
       if(h.act==5)h.act=0;
       if(Has("J18")){
         Ring(z.p,z.radius,gold,.32f);
         foreach(var e in Nearby(z.p,z.radius))ReleasePull(e,z.p,P("J18",1));
       }
       zone=null;
     }
     zones.RemoveAt(i--);
   }
 }
 Unit OmniTarget()=>Closest(h.p,ultimate.radius)??ClosestRescue(ultimate.radius);
 void CastUltimate(){
   if(role==0){
     if(zone!=null||OmniTarget()==null){Tell("无可用目标",0,.9f);return;}
     h.blink=ultimate.period;
     steps=RoundToInt(ultimate.life/h.blink);
     h.Start(6,ultimate.life);strikeIndex=0;
     omniCenter=h.p;h.iframe=h.duration;trail.Clear();
   }else{
     if(high||!PlaceHigh()){Tell("冰川空间不足",0,.9f);return;}
     high=true;highAge=0;highDuration=ultimate.life;
     GuardHigh();
   }
   uses[2]++;if(_elementsActive&&role==1)ElemReadyBow();spirit=0;Play(role==0?"BladeBurst":"BowBurst",.82f);
   if(role==0)Ring(h.p,1.5f,jade,.45f);
   BlessUltimate();
 }
 void TickOmni(){
   float elapsed=h.phase*h.duration;
   if(strikeIndex<steps&&elapsed+.0001f>=(strikeIndex+.5f)*h.blink){
     var target=OmniTarget();
     if(target==null){FinishOmni();return;}
     V at=target.p,dir=Dir(strikeIndex*2.4f);
     V end=ClampArena(at+dir*1.03f);
     h.p=wild!=null?Reach41(h.p,end):end;h.d=-dir;omniCenter=at;strikeIndex++;slashes++;
     LineFx(at+Y-dir*2,at+Y+dir*2,.25f,jade,.21f);
     // Leave space for contact ticks between blinks.
     if(strikeIndex%2==1)Play(strikeIndex%4==1?"Swing0":"Swing1",.36f,1.23f);
     Ring(at,1.3f,jade,.16f);
     if(target.kind==0)RescueHit(target,h.p,Aid.swordUltimate);
     else Direct(target,2,ultimate.power,0);
   }
   if(h.phase>=1||OmniTarget()==null)FinishOmni();
   else h.iframe=h.duration-elapsed;
 }
 void FinishOmni(){
   h.act=0;h.iframe=0;lockUntil=timer+2;trail.Clear();
 }
 bool InsideHigh(V p)=>role==1&&high&&Dist(p,summit)<=ultimate.radius+.001f;
 bool PlaceHigh(){
   summit=h.p;
   if(boss==null||boss.hp<=0||Dist(boss.p,h.p)>ultimate.radius+.01f)return true;
   float best=float.PositiveInfinity;
   for(int i=0;i<180;i++){
     var p=boss.p+Dir(i*PI/90)*(ultimate.radius+.02f);
     float d=Dist(p,h.p);
     if(d<best&&d<=ultimate.radius&&Dist(p,ClampArena(p))<.001f){summit=p;best=d;}
   }
   return best<float.PositiveInfinity;
 }
 void GuardHigh(){
   foreach(var e in mob)if(e.kind!=4&&Live(e)&&InsideHigh(e.p)){
     V dir=e.p-summit;
     if(dir.sqrMagnitude<.0001f)dir=Z;
     V edge=ClampArena(summit+dir.normalized*(ultimate.radius+.05f));
     if(InsideHigh(edge)){
       float best=float.PositiveInfinity;
       for(int i=0;i<48;i++){
         V p=ClampArena(summit+Dir(i*PI/24)*(ultimate.radius+.05f));
         if(!InsideHigh(p)&&Dist(p,e.p)<best){edge=p;best=Dist(p,e.p);}
       }
     }
     e.p=edge;
   }
 }
 void TickHigh(float dt){
   if(!InsideHigh(h.p)){EndHigh();return;}
   highAge+=dt;
   if(highAge+.0001f>=highDuration)EndHigh();
 }
 void EndHigh(){
   if(!high)return;
   if(_elementsActive)ElemLandBow();
   high=false;lockUntil=timer+2;
 }
}
