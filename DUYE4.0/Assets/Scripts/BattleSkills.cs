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
 float highAge,highDuration,highPeriod;
 int highPulses,originalSteps,consecutive;
 Unit previous;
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
   float radius=skill.radius*(1+S("AOE")*.01f);
   if(role==0){
     Face();
     zone=Field("JS2",h.p,radius,skill.life,skill.period);
     trail.Clear();h.Start(5,skill.life);
     Play("Outer",.65f);
   }else BeginRain();
   if(Has("G02")){guardUntil=timer+P("G02",2);Shield(P("G02"));}
 }
 void PulseMain(Zone z){
   bool connected=false;
   foreach(var e in Nearby(z.p,z.radius)){
     if(!Live(e))continue;
     Direct(e,1,special.power,special.proc);
     connected=true;
   }
   if(connected)Charge(special.energy);
 }
 void Radial(V origin,int count,float range,float power,int capHits,Color color,bool skill){
   var nearby=Nearby(origin,range);
   var countByUnit=new Dictionary<Unit,int>();
   for(int i=0;i<count;i++){
     V dir=Dir(PI*2*i/count);
     V end=ClampArena(origin+dir*range);
     LineFx(origin+Y*.6f,end+Y*.6f,.09f,color,.24f);
     foreach(var e in nearby){
       float t=V.Dot(e.p-origin,dir);
       if(t<0||Dist(e.p,origin+dir*t)>.32f+.41f*e.size)continue;
       countByUnit.TryGetValue(e,out int n);if(n>=capHits)continue;
       countByUnit[e]=n+1;Extra(e,power,skill);
     }
   }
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
       z.radius=special.radius*(1+S("AOE")*.01f)+P("J19")*Clamp01(z.age/z.life);
       if(Has("J18"))PullField(z.p,z.radius+PullMargin,P("J18"),Min(dt,Max(0,z.life-z.age+dt)));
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
 void CastUltimate(){
   if(role==0){
     if(zone!=null||Closest(h.p,ultimate.radius)==null){Tell("范围内没有目标，保留能量",0,.9f);return;}
     originalSteps=steps=8+N("K01");
     h.blink=Has("K01")?P("K01",1):ultimate.period;
     h.Start(6,steps*h.blink);previous=null;strikeIndex=consecutive=0;
     omniCenter=h.p;h.iframe=h.duration;trail.Clear();
   }else{
     if(high||!PlaceHigh()){Tell("空间不足，无法施放冰川，保留能量",0,.9f);return;}
     high=true;highAge=highPulses=0;highDuration=ultimate.life+P("V06",2);
     highPeriod=Has("V01")?(Has("V04")?P("V04"):P("V01",2)):Has("V02")?(Has("V06")?P("V06",1):P("V02",1)):1;
     GuardHigh();
   }
   uses[2]++;spirit=0;nums.RemoveAll(n=>n.text=="能量已满  ·  R");Play("Near",.8f);
   if(role==0)Ring(h.p,1.5f,jade,.45f);
   BlessUltimate();
 }
 void TickOmni(){
   float elapsed=h.phase*h.duration;
   if(strikeIndex<steps&&elapsed+.0001f>=(strikeIndex+.5f)*h.blink){
     var target=Closest(h.p,ultimate.radius);
     if(Has("K04")&&Live(previous)&&Dist(h.p,previous.p)<=ultimate.radius)target=previous;
     if(target==null){FinishOmni();return;}
     consecutive=target==previous?consecutive+1:0;previous=target;
     V at=target.p,dir=Dir(strikeIndex*2.4f);
     h.p=ClampArena(at+dir*1.03f);h.d=-dir;omniCenter=at;strikeIndex++;slashes++;
     LineFx(at+Y-dir*2,at+Y+dir*2,.25f,jade,.21f);
     Play("Swing1",.46f,1.34f);Ring(at,1.3f,jade,.16f);
     float bonus=Min(consecutive,N("K04",1))*P("K04")+(target.hp*100<target.max*P("K08")?P("K08",target.kind==4?2:1):0);
     int dealt=Direct(target,2,ultimate.power,0,bonus,0,false,Has("K06")&&strikeIndex%N("K06",1)==0);
     if(Has("K03")&&target.hp<=0){
       steps=Min(originalSteps+N("K03",1),steps+N("K03"));h.duration=steps*h.blink;h.phase=elapsed/h.duration;
     }
     if(Has("K02")){
       var used=new HashSet<Unit>{target};
       for(int n=0;n<N("K02");n++){
         var other=Has("K07")?Closest(h.p,P("K07"),used):null;
         var victim=other??target;used.Add(victim);
         V d=Turn(dir,n==0?60:-60);
         LineFx(victim.p+Y-d*2,victim.p+Y+d*2,.16f,frost,.21f);
         Echo(victim,RoundToInt(dealt*(Has("K06")?P("K06"):P("K02",1))*.01f*(other==null?1+P("K07",1)*.01f:1)));
       }
     }
   }
   if(h.phase>=1||Closest(h.p,ultimate.radius)==null)FinishOmni();
   else h.iframe=h.duration-elapsed;
 }
 void FinishOmni(){
   h.act=0;h.iframe=0;lockUntil=timer+2;trail.Clear();
   if(Has("K05"))Field("K05",h.p,P("K05"),P("K05",1),P("K05",2));
   if(Has("K09"))Blast(h.p,P("K09"),P("K09",1)+Max(0,strikeIndex-originalSteps)*P("K09",2),jade);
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
   if((highPulses+1)*highPeriod<=Min(highAge,highDuration)+.0001f){
     highPulses++;
     if(Has("V01"))for(int i=0;i<N("V01");i++){
       V p=summit+X*(i==0?-2:2);
       bool aim=Has("V05")&&Live(marked)&&timer<markUntil&&Dist(p,marked.p)<=P("V01",1);
       Unit target=aim?marked:Closest(p,P("V01",1));if(target==null)continue;
       V d=(target.p-p).normalized;
       LineFx(p+Y*(1+ShelfHeight),target.p+Y,.13f,frost,.17f);Extra(target,P("V01",3),false,aim?P("V05"):0);
       if(Has("V04")){
         int left=N("V04",1);
         foreach(var u in Nearby(p,P("V01",1))){
           if(u==target||V.Dot(u.p-target.p,d)<=0||V.Cross(u.p-p,d).magnitude>.6f)continue;
           LineFx(target.p+Y,u.p+Y,.1f,frost,.17f);Extra(u,P("V01",3));if(--left==0)break;
         }
       }
     }
     if(Has("V02")){
       float r=P("V02")+P("V06");Ring(summit,r,ice,.4f);
       foreach(var e in Nearby(summit,r)){
         if(Has("V07")&&(e.state.chill>=N("V07")||e.freeze>0))Extra(e,P("V07",1));
         Extra(e,P("V02",2));Chill(e,N("V02",3));
       }
     }
   }
   if(highAge+.0001f>=highDuration)EndHigh();
 }
 void EndHigh(){
   if(!high)return;
   high=false;lockUntil=timer+2;
   if(!Has("V03"))return;
   Impact(summit,frost,.18f);Blast(summit,P("V03"),P("V03",1),frost);
   foreach(var e in Nearby(summit,P("V03")))if(e.kind<=2)Freeze(e,P("V03",2));
   if(Has("V08"))Radial(summit,N("V08"),P("V08",1),P("V08",2),N("V08",3),frost,false);
   if(Has("V09"))Field("V09",summit,P("V09",2),P("V09")*P("V09",1),P("V09"));
 }
}
