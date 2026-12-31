using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
public partial class Ash {
 sealed class Volley {
   public bool forgeRend;
   public Unit forgeFirst;
   public float forgeCorrection;
   public readonly HashSet<Unit> forgeBack=new();
   public bool connected,rain,splashed,ripped,turned;
   public readonly HashSet<Unit> aided=new();
   public readonly Dictionary<Unit,int> returnHits=new();
   public float draw;
   public byte cueId;
   public int elSerial;
   public readonly Dictionary<Unit,int> counts=new(),dealt=new();
 }
 sealed class Bolt {
   public bool forgeBack,forgePoint,forgeBlast,forgeShard,forgeReturn;
   public int forgePierced;
   public V origin,p,d;
   public float left,factor=1,speed;
   public int jumps,order;
   public float wing;
   public bool back;
   public Unit seeking;
   public Volley volley;
   public readonly HashSet<Unit> touched=new();
 }
 readonly List<Bolt> shots=new();
 Form swing;
 // Normalized thresholds are fixed on startup, like duration and the damage frame.
 float chainAt,walkAt;
 bool LightCut=>role==0&&!h.jump&&!Has("J03");
 int swordStep;
 bool reverseNext;
 int critCount,lightningCount,shieldCount;
 float hasteUntil,leechUntil,leeched;
 float shield,shieldUntil,guardUntil,steadyUntil,rageUntil,lockUntil;
 bool saved;
 void ResetCombat(){
   swordStep=0;reverseNext=false;swing=basicForm;
   critCount=lightningCount=shieldCount=0;
   leechUntil=leeched=shield=shieldUntil=guardUntil=steadyUntil=rageUntil=lockUntil=0;
   hasteUntil=0;nextArrowAt=0;waitingArrowPhase=-1;
 }
 void ResetRoom(){
   saved=false;
   StopBlade();
 }
 static bool Live(Unit e)=>e!=null&&e.hp>0&&e.wait<=0;
 List<Unit> Nearby(V p,float r){
   var list=mob.FindAll(e=>Live(e)&&Dist(p,e.p)<=r);
   list.Sort((a,b)=>{int cmp=(a.p-p).sqrMagnitude.CompareTo((b.p-p).sqrMagnitude);return cmp!=0?cmp:mob.IndexOf(a)-mob.IndexOf(b);});
   return list;
 }
 Unit Closest(V p,float r,HashSet<Unit> exclude=null){
   Unit found=null;
   foreach(var e in mob)if(Live(e)&&(exclude==null||!exclude.Contains(e))&&(wild==null||!WildBlocked(p,e.p))){
     float d=Dist(p,e.p);if(d<r||found==null&&d==r){found=e;r=d;}
   }
   return found;
 }
 void Heal(float n){if(h.hp>0)h.hp=Min(h.max,h.hp+n);}
 float BonusSpeed()=>Min(150,S("AS")+15*Gem(0,'s')+(_dawn.focus>0?45:0)+(timer<hasteUntil?P("W08"):0));
 float MoveSpeed(){
   float speed=S("MS")*(1+.01f*((timer<hasteUntil?P("W08",1):0)+(shield>0?P("G09",1):0)));
   if(wild!=null&&wh!=null&&wh.travelRamp>0){
     // Leave the first 0.16 s at walking speed for short positioning taps.
     float ramp=SmoothStep(0,1,InverseLerp(.2f,1,wh.travelRamp));
     speed*=Lerp(1,wild.tuning.travelSpeedPercent*.01f,ramp);
   }
   if(_elementsActive&&timer<_elFlow)speed*=1+_elements.sprintPercent*.01f;
   return Min(10,speed);
 }
 // The solo simulation and the host run this once per hero per movement step.
 void WildTravel(float dt){
   // Let ordinary running catch up with repeated rolls. The roll itself still
   // travels the same distance, but its early cooldown does not build speed.
   if((wild.phase!=0&&wild.phase!=2)||wh.source!=-1||h.hp<=0||walk.sqrMagnitude<.01f||
      h.act!=0||h.dash>0||cd[3]>.4f||h.hurt>0||bufTime>0||high||zone!=null||h.unarmed){
     wh.travelRamp=0;
     return;
   }
   // Ease down over the last 4 m. Once engaged, clear the outer radius before
   // accelerating again. Troops retreating from a cleared site no longer count.
   float limit=1;
   for(int i=1;i<Isles.Length;i++){
     if(wild.active[i]==0||HasWildBit(wild.done,i)||WildBlocked(h.p,Isles[i].p))continue;
     limit=Min(limit,InverseLerp(15,19,Dist(h.p,Isles[i].p)));
   }
   foreach(var e in mob){
     if(e.hp<=0||HasWildBit(wild.done,e.wildSite)||WildBlocked(h.p,e.p))continue;
     limit=Min(limit,InverseLerp(9,13,Dist(h.p,e.p)));
   }
   if(limit<=0)wh.travelBlocked=true;
   else if(limit>=1)wh.travelBlocked=false;
   wh.travelRamp=wh.travelBlocked?0:Min(limit,wh.travelRamp+dt/.8f);
 }
 void Charge(float n){if(!high&&h.act!=6&&timer>=lockUntil&&_dawn.focus<=0)Gain(n*S("ER")*.01f);}
 int Power(float ratio,float bonus=0,float multiplier=1)=>Max(0,FloorToInt(S("ATK")*.01f*ratio*(1+.01f*(S("ALL")+bonus))*multiplier+.5f));
 void Echo(Unit e,int n,TickKind tick=TickKind.None){
   if(!Live(e)||n<=0)return;
   uses[3]++;Hit(e,n,3,h.p,0,tick:tick);
 }
 void Extra(Unit e,float ratio,float bonus=0,TickKind tick=TickKind.None)=>Echo(e,Power(ratio,bonus),tick);
 void Blast(V center,float radius,float ratio,Color c){
   Ring(center,radius,c,.31f);
   foreach(var e in Nearby(center,radius))Extra(e,ratio);
 }
 // Only direct attacks enter this path. Copies, status ticks and god damage terminate in Echo.
 int Direct(Unit e,int slot,float ratio,float chance,float bonus=0,float crit=0,bool first=false,bool guaranteed=false,float push=-1,bool secondHit=false,Volley volley=null){
   if(!Live(e))return 0;
   var st=e.state;
   float life=e.hp/e.max*100;
   if(slot==0){
     bonus+=P("F01")+P("I01");
     crit+=P("W01");
   }
   if(slot==1)bonus+=P("W02");
   bool burning=st.fire>0,cold=Cold(e),bleeding=st.bleed>0;
   int poisoned=st.poison;
   bonus+=(burning?P("F05"):0)+(cold?P("I05"):0)+Min(P("P06",1),poisoned*P("P06"))+
     (life<P("W06")?P("W06",1):0)+(shield>0?P("G05"):0);
   crit+=DawnCritical(slot)+(secondHit&&slot==0&&Art("hq31")?30:0)+S("CR")+(timer<rageUntil?P("W03",1):0)+(shield>0?P("G09"):0);
   bool critical=guaranteed||crit>=100||R.value<crit*.01f;
   float multiplier=critical?Min(500,S("CM")+P("W04")+(cold?P("D11"):0))*.01f:1;
   int damage=Power(ratio*DawnDamage(slot),bonus,multiplier*ForgeDamage(slot));
   float actual=Min(e.hp,damage);
   // Grade the move before modifiers, so low remaining HP cannot shrink a finisher.
   bool heavy=ratio>=200||(role==0&&slot==0&&h.jump)||(role==2&&slot==1&&ratio>=StarSlamPower)
     ||(role==1&&slot==0&&ratio>=basicForm.power);
   Hit(e,damage,slot,h.p,push>=0?push:slot==0?1:0,secondHit,critical,heavy,volley);
   if(damage>0&&Gear!=null){if(wild!=null)PortStrike(e,slot);DawnFirst(e,slot,damage,volley);}
   if(slot==0&&role!=0)Leech(actual,S("LS"));
   if(critical){
     if(bleeding&&Trigger("W07"))Extra(e,P("W07"));
     if(Has("W08"))hasteUntil=timer+P("W08",2);
     if(Trigger("D04"))Zap(e,Power(P("D04")));
     if(burning&&Trigger("D08")){Bleed(e,N("D08"));Extra(e,P("D08",1));}
     if(poisoned>0&&Trigger("D13"))PoisonTick(e,N("D13"),false);
     if(shield>0&&Trigger("D15"))Blast(e.p,P("D15"),P("D15",1),gold);
     if(Has("W10")&&++critCount%N("W10")==0){
       Ring(e.p,P("W10",1),danger,.35f);
       foreach(var u in Nearby(e.p,P("W10",1))){Extra(u,P("W10",2));Bleed(u,N("W10",3));}
     }
     if(slot==0&&Has("W01"))Bleed(e,N("W01",1));
     if(timer<rageUntil)Bleed(e,N("W03",2));
   }
   if((e.freeze>0||e.kind==4&&st.chill>=5)&&Trigger("I07")){Thaw(e);st.chill=0;Extra(e,P("I07"));}
   if(slot<2&&st.chill>0&&Trigger("I09"))for(int i=0;i<N("I09");i++)Extra(e,P("I09",1));
   if(slot==0&&first&&poisoned>=P("P09")&&Trigger("P09"))Extra(e,P("P09",1));
   if(_elementsActive&&!secondHit)ElemDirect(e,slot,volley);
   if(slot<2)BlessHit(e,slot,chance);
   return damage;
 }
 void Leech(float actual,float percent){
   if(percent<=0||actual<=0)return;
   if(timer>=leechUntil){leechUntil=timer+1;leeched=0;}
   float gain=Min(actual*Min(LeechCap,percent)*.01f,Max(0,h.max*.05f-leeched));
   Heal(gain);leeched+=gain;
 }
 bool NextJump=>role==0&&Has("J04")&&swordStep==N("J04")-1;
 void BeginBasic(){
   V aim=mouseAim?mouseWorld:_queuedTwinPoint;
   Face(_queuedTwinManual,aim,true);
   strikeIndex=0;bufTime=0;
   h.jump=NextJump;
   h.reverse=role==0&&!h.jump&&reverseNext;
   swing=Has("J04")&&!h.jump?forms[0]:basicForm;
   h.Start(1,1/(swing.rate*(1+BonusSpeed()*.01f)));
   _bladeAirPending=true;
   bool continuous=role==0&&Has("J01");
   h.release=(continuous&&h.reverse?P("J01",2):swing.wind)*swing.rate;
   chainAt=continuous?P("J01",h.reverse?1:0)*swing.rate:1;
   walkAt=h.release+(LightCut?LightFollowThrough:HeavyFollowThrough)*swing.rate;
   if(_forgeActive)ForgeSwordBegin();else DawnWindup();
   uses[0]++;
 }
 void Connect(Volley v){
   if(v.connected)return;
   v.connected=true;
   if(v.rain){DawnCharge(special.energy,1);return;}
   float gain=role==1?basicForm.energy:swing.energy;
   if(Art("q2")||Art("q4")&&h.jump)gain=Gear.Row(0).energy;
   if(Art("hq2")&&!h.punch)gain=Lerp(gain,Gear.Row(0).energy,h.hammerCharge);
   DawnCharge(gain,0);
   if(Has("G01")&&++shieldCount%N("G01")==0)Shield(P("G01",1));
 }
 void FireBasic(){
   if(_forgeActive&&role==0){ForgeSwordArc();return;}
   var f=swing;
   var v=new Volley();
   float range=f.range*SizeD(0);
   if(role==0){
     // Commit once at the contact frame, independent of how many units were hit.
     if(Has("J04"))swordStep=(swordStep+1)%N("J04");
     if(!h.jump)reverseNext=!reverseNext;
     _dawn.spin=Art("q3")&&_dawn.stride>=DawnStride-.0001f;
     bool InCut(V at)=>_dawn.spin||f.angle>=360||(at-h.p).sqrMagnitude<=.000001f||
       V.Dot(h.d,(at-h.p).normalized)+.000001f>=Cos(f.angle*.5f*Deg2Rad);
     foreach(var ally in allies)
       if(ally.hp<=0&&Dist(h.p,ally.p)<=range&&InCut(ally.p))
         RescueHit(ally,h.p,h.jump?Aid.swordLeap:Has("J03")?Aid.swordDraw:Has("J01")?Aid.swordChain:Aid.sword,RescueContact.Blade);
     float bestLoss=0;
     foreach(var e in Nearby(h.p,range)){
       if(!InCut(e.p))continue;
       if(wild!=null&&WildBlocked(h.p,e.p))continue;
       float before=e.hp;
       float factor=_dawn.spin?1.65f:Art("q23")&&Dist(h.p,e.p)>=range*2/3?1.35f:
           Art("q44")&&h.jump&&Dist(h.p,e.p)<=1.5f?1.45f:1;
       int damage=Direct(e,0,DawnSwordPower*factor,f.proc,first:!v.connected,volley:v);
       v.dealt[e]=damage;
       bestLoss=Max(bestLoss,Min(before,damage));
       Connect(v);
     }
     Leech(bestLoss,S("LS")+P("J13"));
     if(h.jump){Ring(h.p,range,gold,.24f,h.d);Rocks(h.p,range*.56f,10);shake=Max(shake,.09f);}
     if(Has("J03"))Ring(h.p,range,gold,.19f,h.d);
     if(Gear!=null)DawnSwordImpact(v,range);
     else if(Has("J02"))shots.Add(new Bolt{volley=v,origin=h.p,p=h.p,d=h.d,left=P("J02",1),factor=f.power});
     return;
   }
 }
 void TickShots(float dt){
   for(int i=shots.Count-1;i>=0;i--){
     var b=shots[i];
     if(role==1){if(StepArrow(b,dt))shots.RemoveAt(i);continue;}
     if(_forgeActive){if(ForgeWaveStep(b,dt))shots.RemoveAt(i);continue;}
     if(Gear!=null){if(DawnWave(b,dt))shots.RemoveAt(i);continue;}
     float step=Min(b.left,dt*P("J02",3));V next=b.p+b.d*step;
     b.p=ClampArena(next);b.left-=step;
     float width=P("J02",2)*.5f;
     foreach(var ally in allies)
       if(ally.hp<=0&&Dist(ally.p,b.p)<=width+.39f*ally.size&&b.touched.Add(ally))
         RescueHit(ally,b.origin,Aid.swordWave);
     foreach(var e in Nearby(b.p,width+1.1f)){
       if(!Live(e)||Dist(e.p,b.p)>width+.39f*e.size||!b.touched.Add(e))continue;
       int basis=b.volley.dealt.TryGetValue(e,out int hit)?hit:Power(b.factor,P("F01")+P("I01"));
       Echo(e,RoundToInt(basis*P("J02")*.01f));
     }
     if(b.left<=.0001f||Dist(next,b.p)>.0001f)shots.RemoveAt(i);
   }
 }
}
