using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash {
 sealed class Ailments {
   public int fire,chill,poison,bleed;
   public float drag,dragEnd,rendNext,rendEnd;
   public float shock,fireEnd,chillEnd,poisonEnd,bleedEnd,fireNext,poisonNext,bleedNext,mist,icePatch;
 }
 bool Cold(Unit e)=>e.state.chill>0||e.freeze>0;
 void Shield(float percent){
   shield=Min(h.max*(40+P("G04"))*.01f,shield+h.max*percent*.01f*(1+P("G08")*.01f));
   shieldUntil=timer+status[6].life+P("G04",1);
   Ring(h.p,1.08f,jade,.22f);
   if(Trigger("D05")){
     int count=N("D05",1);
     foreach(var e in Nearby(h.p,P("D05"))){Zap(e,Power(P("D05",2)));if(--count==0)break;}
   }
   if(Trigger("D12"))foreach(var e in Nearby(h.p,P("D12"))){Chill(e,N("D12",1));Extra(e,P("D12",2));}
 }
 bool Mitigate(ref float n){
   if(S("DV")>0&&Random.value<S("DV")*.01f){Popup(h.p+Y,"闪避",jade,false);return true;}
   float factor=1-S("DR")*.01f;
   if(timer<guardUntil)factor*=1-P("G02",1)*.01f;
   DawnDefence(ref factor);
   if(zone!=null)factor*=1-P("J22")*.01f;
   n=Floor(n*Max(.25f,factor)+.5f);
   if(DawnAbsorb(ref n))return true;
   if(_elementsActive&&ElemAbsorb(ref n))return true;
   if(shield>0){
     float absorb=Min(n,shield);shield-=absorb;n-=absorb;
     if(Trigger("G06"))Blast(h.p,P("G06"),P("G06",1),jade);
     if(shield<=0){
       if(Trigger("G07"))Heal(h.max*P("G07")*.01f);
       if(Has("D09"))foreach(var u in Nearby(h.p,P("D09",1)))Burn(u,N("D09",2));
     }
     if(n<=0){h.iframe=.54f;Popup(h.p+Y,"护盾",jade,false);return true;}
   }
   if(n>=h.hp&&!saved&&Trigger("G10")){
     shield=0;saved=true;h.hp=Min(h.max,P("G10")+h.max*P("G10",1)*.01f);h.iframe=.54f;
     Popup(h.p+Y,"不屈",gold,true);return true;
   }
   return false;
 }
 void Zap(Unit e,int damage){
   LineFx(e.p+Y*5,e.p,.12f,frost,.18f);Echo(e,damage);
 }
 void Lightning(Unit target,string id,float ratio){
   lightningCount++;
   bool over=Has("L09")&&lightningCount>1&&(lightningCount-1)%N("L09")==0;
   float bonus=over?P("L09",1):0;
   int power=Power(ratio,bonus);
   var main=id=="L02"?Nearby(target.p,P("L02")):new List<Unit>{target};
   if(!main.Contains(target))main.Insert(0,target);
   var used=new HashSet<Unit>(main);
   foreach(var e in main){
     Zap(e,power);
     if(Has("L04"))e.state.shock=timer+status[0].life;
     if(Trigger("L06"))Blast(e.p,P("L06"),P("L06",1),ice);
     if(Trigger("L08",P("L08")))Zap(e,power);
     if(e.state.fire>0&&Trigger("D01"))Blast(e.p,P("D01"),P("D01",1),fire);
     if(Cold(e)&&Trigger("D02")){
       int n=N("D02",1);
       foreach(var u in Nearby(e.p,P("D02")))if(u!=e){Zap(u,Power(P("D02",2)));if(--n==0)break;}
     }
     if(e.state.poison>0&&Trigger("D03"))Extra(e,e.state.poison*P("D03"));
   }
   void Jump(float radius,int damage){
     var e=Closest(target.p,radius,used);if(e==null)return;
     used.Add(e);LineFx(target.p+Y,e.p+Y,.09f,jade,.18f);Echo(e,damage);
   }
   if(id=="L01")Jump(P("L01",1),Power(P("L01",2),bonus));
   if(Has("L05"))Jump(P("L05"),RoundToInt(power*P("L05",1)*.01f));
   if(Has("L10")&&lightningCount%N("L10")==0){
     Ring(target.p,P("L10",1),jade,.38f);
     foreach(var e in Nearby(target.p,P("L10",1))){Zap(e,Power(P("L10",2)));e.state.shock=timer+status[0].life;}
   }
 }
 void BlessHit(Unit e,int slot,float chance){
   if(slot==0){
     if(Trigger("L01",chance))Lightning(e,"L01",P("L01"));
     if(Trigger("F01",chance))Burn(e,N("F01",1));
     if(Trigger("I01",chance))Chill(e,N("I01",1));
     if(Trigger("P01",chance))Poison(e,N("P01"));
   }else{
     if(Trigger("L02",chance))Lightning(e,"L02",P("L02",1));
     if(Trigger("F02",chance)){
       Ring(e.p,P("F02"),fire,.23f);
       foreach(var u in Nearby(e.p,P("F02"))){Extra(u,P("F02",1));Burn(u,N("F02",2));}
     }
     if(Trigger("I02",chance))foreach(var u in Nearby(e.p,P("I02"))){Chill(u,N("I02",1));Extra(u,P("I02",2));}
     if(Trigger("P02",chance))Field("P02",e.p,P("P02"),P("P02",1),P("P02",2));
     if(Trigger("W02",chance))Bleed(e,N("W02",1));
   }
 }
 void BlessUltimate(){
   PortReturnLight();
   if(Has("L03"))Field("L03",h.p,P("L03",2),P("L03"),P("L03",1));
   if(Has("F03"))Field("F03",h.p,P("F03"),P("F03",1),1);
   if(Has("I03"))foreach(var u in Nearby(h.p,P("I03"))){Extra(u,P("I03",1));Chill(u,N("I03",2));}
   if(Has("P03"))foreach(var u in Nearby(h.p,P("P03")))Poison(u,N("P03",1),true);
   if(Has("W03"))rageUntil=timer+P("W03");
   if(Has("G03")){steadyUntil=timer+P("G03",1);Shield(P("G03"));}
 }
 void PulseField(Zone z){
   switch(z.type){
     case "L03":
       var target=Closest(z.p,z.radius);if(target!=null)Lightning(target,"L03",P("L03",3));break;
     case "F03":
       foreach(var e in Nearby(z.p,z.radius)){Extra(e,P("F03",2));Burn(e,N("F03",3));}break;
     case "P02":
       foreach(var e in Nearby(z.p,z.radius))if(timer+.0001f>=e.state.mist){e.state.mist=timer+z.period;Poison(e,N("P02",3));}break;
     case "I10":
       foreach(var e in Nearby(z.p,z.radius))if(timer+.0001f>=e.state.icePatch){e.state.icePatch=timer+z.period;Extra(e,P("I10",3));}break;
   }
 }
 void Melt(Unit e){
   if(e.state.fire>0&&Cold(e)&&Trigger("D06")){e.state.fire=0;Blast(e.p,P("D06"),P("D06",1),fire);}
 }
 void Burn(Unit e,int stacks){
   var s=e.state;var a=status[1];int max=a.max+N("F09");
   if(s.fire==0)s.fireNext=timer+a.period;
   s.fire=Min(max,s.fire+stacks+N("F09",1)+(shield>0?N("D09"):0));
   s.fireEnd=timer+a.life+P("F04");
   if(Trigger("F10"))BurnTick(e,N("F10"));
   if(s.fire==max&&Trigger("F08")){s.fire=0;Blast(e.p,P("F08"),P("F08",1),fire);}
   Melt(e);
 }
 void BurnTick(Unit e,int n=1)=>Extra(e,n*e.state.fire*(status[1].power+P("F06")),(e.state.poison>0?P("D07"):0),TickKind.Burn);
 void Bleed(Unit e,int stacks){
   var s=e.state;var a=status[5];
   if(s.bleed==0)s.bleedNext=timer+a.period;
   s.bleed=Min(a.max,s.bleed+stacks);s.bleedEnd=timer+a.life+P("W05");
 }
 float PoisonPeriod=>Has("P08")?P("P08"):status[4].period;
 void Poison(Unit e,int stacks,bool burst=false){
   var s=e.state;var a=status[4];int max=a.max+N("P04");
   if(s.poison==0)s.poisonNext=timer+PoisonPeriod;
   s.poison=Min(max,s.poison+stacks);s.poisonEnd=timer+a.life+P("P05");
   bool capped=s.poison==max;
   if(burst){Extra(e,s.poison*P("P03",2));s.poison-=s.poison/2;}
   if(capped&&Trigger("P10")){Extra(e,P("P10"));s.poison=Max(0,s.poison-N("P10",1));}
 }
 void PoisonTick(Unit e,int n,bool natural){
   Extra(e,n*e.state.poison*(status[4].power+(Cold(e)?P("D10"):0)),(e.state.fire>0?P("D07"):0),TickKind.Poison);
   if(natural&&Trigger("D14"))Shield(P("D14"));
 }
 void Chill(Unit e,int stacks,bool spread=true){
   if(e.freeze>0)return;
   var a=status[2];var s=e.state;int prior=s.chill;
   s.chill=Min(a.max,s.chill+stacks);s.chillEnd=timer+a.life+P("I04");
   if(prior<a.max&&s.chill==a.max){
     if(Trigger("I06"))Extra(e,P("I06",1));
     if(Trigger("I10"))Field("I10",e.p,P("I10",2),P("I10",1),1);
   }
   Melt(e);
   if(s.chill==a.max)Freeze(e,status[3].life);
   if(spread&&prior>0&&Trigger("I08"))foreach(var u in Nearby(e.p,P("I08")))if(u!=e)Chill(u,N("I08",1),false);
 }
 void Discharge(Unit e){
   if(e.state.shock<=timer||!Live(e))return;
   e.state.shock=0;
   Extra(e,(Has("L04")?P("L04"):status[0].power)*(1+.01f*P("L07")));
 }
 // Shared controls use the enemy clock, independent of each player's hit stop.
 float ControlTime(Unit e)=>_inRoom?e.controlTime:timer;
 void Freeze(Unit e,float duration){
   if(e.kind==4||ControlTime(e)<e.freezeImmune)return;
   e.state.chill=0;e.freeze=duration;e.act=0;e.v=V.zero;
 }
 void Thaw(Unit e){if(e.freeze>0){e.freeze=0;e.freezeImmune=ControlTime(e)+2;}}
 float SlowFactor(Unit e)=>Min(DawnSlowFactor(e),1-e.state.chill*((e.kind==4?3:8)+P("I04",1))*.01f);
 bool TickStatus(Unit e,float dt){
   var s=e.state;
   if(!_inRoom&&e.freeze>0&&e.freeze<=dt)Thaw(e);
   if(s.rendEnd>0){
     if(s.rendNext<=Min(timer,s.rendEnd)+.0001f){
       Extra(e,10,0,TickKind.Bleed);s.rendNext+=1;
       PlayFrom("RendTick",e.p,.31f,.94f);
       Spray(e.p+Y*.92f,DawnRed,5,1.83f);
     }
     if(timer>=s.rendEnd)s.rendEnd=0;
   }
   if(s.chill>0){
     if(s.chill==status[2].max&&e.kind!=4&&ControlTime(e)>=e.freezeImmune)Freeze(e,status[3].life);
     if(timer>=s.chillEnd)s.chill=0;
   }
   if(s.fire>0){
     if(s.fireNext<=Min(timer,s.fireEnd)+.0001f){BurnTick(e);s.fireNext+=status[1].period;}
     if(timer>=s.fireEnd&&e.hp>0)s.fire=0;
   }
   if(s.poison>0){
     if(s.poisonNext<=Min(timer,s.poisonEnd)+.0001f){PoisonTick(e,1,true);s.poisonNext+=PoisonPeriod;}
     if(timer>=s.poisonEnd&&e.hp>0)s.poison=0;
   }
   if(s.bleed>0){
     if(s.bleedNext<=Min(timer,s.bleedEnd)+.0001f){
       Extra(e,s.bleed*(status[5].power+P("W05",1)),0,TickKind.Bleed);s.bleedNext+=status[5].period;
     }
     if(timer>=s.bleedEnd&&e.hp>0)s.bleed=0;
   }
   return e.hp<=0;
 }
 void OnFallen(Unit e){
   var s=e.state;
   if(s.fire>0&&Trigger("F07")){
     int n=N("F07",1);foreach(var u in Nearby(e.p,P("F07"))){Burn(u,N("F07",2));if(--n==0)break;}
   }
   if(s.poison>0&&Trigger("P07")){
     int n=N("P07",1);foreach(var u in Nearby(e.p,P("P07"))){Poison(u,N("P07",2));if(--n==0)break;}
   }
   if(s.bleed>0&&Trigger("W09"))Heal(h.max*.01f*P("W09"));
 }
 void TickCombat(float dt){
   if(timer>=shieldUntil)shield=0;
   TickShots(dt);TickZones(dt);if(high)TickHigh(dt);
 }
}
