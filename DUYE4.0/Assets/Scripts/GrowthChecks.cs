using UnityEngine;
using System.Collections.Generic;

public partial class Ash {
 void Take(string id){
   int index=IndexOfReward(id);
   if(index<0||!Grant(index)){Debug.LogError("Cannot grant "+id);Require(false);}
 }
 // Verify final values as well as the combat events that use them.
 void CheckBalance(){
   void AddStat(string key){
     int i=System.Array.FindIndex(stats,x=>x.id==key);
     Require(i>=0&&Grant(catalog.Length+i));
   }
   for(int i=0;i<3;i++){
     StartPractice(i);
     float hp=i==0?100:i==1?80:140, atk=i==1?80:100;
     Require(h.max==hp&&S("ATK")==atk&&S("CR")==0&&S("CM")==150&&S("DR")==0&&S("DV")==0&&S("LS")==0);
     Require(basicForm.energy==(i==1?2:3)&&special.cd==(i==1?7:8));
     Require(System.Array.FindAll(stats,CanGrow).Length==11&&catalog.Length==99);
     float before=h.hp;
     AddStat("HP");AddStat("HP");AddStat("ATK");AddStat("ATK");
     Require(h.max==hp*130/100&&h.hp==before+hp*3/10&&Mathf.Abs(S("ATK")-atk*1.24f)<.001f);
     AddStat("AS");AddStat("CR");AddStat("MS");AddStat("DR");AddStat("CD");AddStat("ER");AddStat("ALL");
     Require(S("AS")==12&&S("CR")==10&&S("DR")==9&&S("CD")==9&&S("ER")==120&&S("ALL")==9);
     Require(Mathf.Abs(S("MS")-(i==1?5.6f:6.1f))<.001f);
     for(int n=0;n<4;n++)AddStat("DV");
     for(int n=0;n<4;n++)AddStat("LS");
     Require(S("DV")==30&&S("LS")==24);
     h.hp=20;Leech(12,S("LS"));Require(Mathf.Abs(h.hp-22.88f)<.001f);
     Debug.Log($"BALANCE STATS hero={i} hp={h.max} attack={S("ATK")} dodge={S("DV")} leech={S("LS")}");
   }
   StartPractice();var a=mob[0];var b=mob[1];
   for(int k=2;k<mob.Count;k++)mob[k].wait=99;
   spirit=0;Take("L01");BeginBasic();h.d=Z;FireBasic();
   Require(amount[0]==200&&amount[3]==27&&spirit==3);
   Require(a.hp==a.max-115&&b.hp==b.max-112);
   StartPractice();a=mob[0];Burn(a,1);Poison(a,1);Bleed(a,1);
   timer=.5f;TickStatus(a,.01f);Require(amount[3]==7);
   timer=1;TickStatus(a,.01f);Require(amount[3]==24);
   StartPractice();Take("J03");Require(Power(basicForm.power)==200&&basicForm.energy==3);
   StartPractice(1);FireArrows(0);FireArrows(1);
   Require(Power(shots[0].factor)==48&&Power(shots[1].factor)==88);
   StartPractice(1);Take("R05");FireArrows(0);FireArrows(1);
   Require(shots.Count==4&&shots.TrueForAll(x=>x.factor==100));
   StartPractice(1);Take("R03");FireArrows(1);Require(Power(shots[0].factor)==144);
   StartPractice(2);Take("H03");h.hammerCharge=1;h.d=X;HammerStrike();
   Require(mob[0].max-mob[0].hp==250);
   Debug.Log("BALANCE CHECK attributes, energy, lightning, burn, poison, bleed, weapon ratios passed="+!verificationFailed);
 }
 void CheckGrowth(){
   StartRun();Require(spirit==0&&h.max==(role==0?100:80)&&got.Count==0&&catalog.Length==99);
   for(int j=0;j<4;j++){
     foreach(var e in mob)e.rig.Dispose();mob.Clear();quota=0;
     Draft();
     Require(!_rewardOpen&&_dropKind==WaveDrops[j]&&_options.Count==3);
     int first=_options[0];h.p=X*4;InteractDrop();Pick(0);
     Require(!_rewardOpen&&got.Count==j);
     for(int step=0;step<32;step++)ApproachDrop(1f/60,1);
     Require(WithinReach&&!_rewardOpen);
     Pick(0);Require(got.Count==j);
     InteractDrop();InteractDrop();
     Require(_rewardOpen&&_options[0]==first);
     Pick(0);Pick(0);Require(got.Count==j+1&&round==j+2&&!_rewardOpen);
   }
   StartRun();Take(role==0?"J04":"R05");Require(!Allowed(catalog[IndexOfReward(role==0?"J01":"R01")]));
   Take("L01");Require(!Allowed(catalog[IndexOfReward("I01")])&&!Allowed(catalog[IndexOfReward("D02")]));
   Take("I02");Take("D02");Require(!Allowed(catalog[IndexOfReward("L10")]));
   Take("L08");Take("L10");
   StartRun();Require(owned.Count==0&&got.Count==0&&spirit==0);
   foreach(var e in mob)e.wait=100;
   var target=mob[0];target.p=h.p+Z*2;target.hp=target.max=10000;
   spirit=100;Queue(6);Sim(.01f);
   if(role==0){
     Require(spirit==100);target.wait=0;
     Queue(6);Sim(.01f);Require(spirit==0&&h.act==6);
     for(int t=0;t<260;t++)Sim(.01f);
     Require(slashes==15&&amount[2]==1500&&h.act==0&&spirit==0);
   }else{
     Require(high&&spirit==0);target.wait=0;GuardHigh();Require(!InsideHigh(target.p));
     Queue(5);Sim(.01f);Queue(1);
     for(int t=0;t<60;t++)Sim(.01f);
     Require(high&&uses[0]==0&&uses[1]==1&&hits[1]>0);
     for(int t=0;t<90;t++)Sim(.01f);
     Require(high&&hits[0]>0&&hits[1]>0&&spirit==0);
     h.p+=X*4;Sim(.01f);Require(!high&&lockUntil>timer);
   }
   StartRun();Take("F01");Take("F06");Take("G02");
   var enemy=mob[0];enemy.wait=0;enemy.hp=enemy.max=10000;
   Burn(enemy,2);timer=.5f;TickStatus(enemy,.01f);Require(enemy.hp==(role==0?9982:9986));
   Shield(12);Require(shield>0);h.iframe=0;float hp=h.hp;Hurt(7,h.p+X);Require(h.hp==hp);
   StartRun();
   Require(System.Array.FindAll(stats,CanGrow).Length==11);
   for(int i=0;i<stats.Length;i++){
     var a=stats[i];float initial=S(a.id);
     for(int n=0;n<a.limit&&CanGrow(a);n++)Require(Grant(catalog.Length+i));
     Require(!Grant(catalog.Length+i)&&Mathf.Abs(S(a.id)-Mathf.Min(a.cap,initial+(a.id=="ATK"||a.id=="HP"?initial/100:1)*a.limit*a.step))<.01f);
   }
   Require(h.max==S("HP")&&h.hp==h.max);
   if(role==1){
     StartRun();foreach(var e in mob)e.wait=30;
     var dummy=mob[0];dummy.wait=0;dummy.p=h.p+Z*1.55f;dummy.hp=dummy.max=10000;dummy.cool=30;dummy.speed=0;
     Take("R18");Take("R19");Queue(5);
     for(int i=0;i<70;i++)Sim(.01f);
     Debug.Log($"FAN hits={hits[1]} energy={spirit}");Require(zone==null&&hits[1]>=2&&spirit==special.energy);
     StartRun();foreach(var e in mob)e.wait=30;
     dummy=mob[0];dummy.wait=0;dummy.p=h.p+Z*1.55f;dummy.hp=dummy.max=10000;dummy.cool=30;dummy.speed=0;
     Take("R05");Queue(1);for(int i=0;i<65;i++)Sim(.01f);
     Require(hits[0]==2&&amount[0]==160&&spirit==2);
     Queue(1);for(int i=0;i<65;i++)Sim(.01f);
     Require(hits[0]==4&&amount[0]==320&&spirit==4);
     StartRun();foreach(var e in mob)e.wait=30;
     boss=Spawn(4,h.p+Z*1.4f);boss.wait=0;boss.cool=30;
     var old=boss.p;spirit=100;CastUltimate();Require(high&&InsideHigh(h.p)&&!InsideHigh(boss.p)&&boss.p==old);
     h.iframe=0;hp=h.hp;Hurt(14,boss.p);Require(h.hp<hp);
     for(int i=0;i<805;i++)Sim(.01f);Require(!high&&lockUntil>timer);
     Debug.Log("ARCHER CHECK fan, double shot, boss, highland timeout and ranged damage");
   }
   // Exercise all four forms with their own prerequisites and all six god cores.
   string[] builds=role==0?new[]{
     "J01 J13 L01 L04 L05 L06 L07 L08 L09 L10 P02 D03 W03 D04 D13",
     "J02 J19 F01 F04 F05 F06 F07 F08 F09 F10 I02 D06 G03 D09 D12",
     "J03 J18 P01 P04 P05 P06 P07 P08 P09 P10 W02 L03 D03 D04 D13",
     "J04 J22 W01 W04 W05 W06 W07 W08 W09 W10 G02 I03 D11 D12 D15",
     "J02 J04 I01 I04 I05 I06 I07 I08 I09 I10 L02 F03 D01 D02 D06"
   }:new[]{
     "R01 R02 L01 I02 G03 D02 D05 D12",
     "R17 R19 I01 P02 L03 D02 D03 D10",
     "R03 R18 W01 F02 P03 D07 D08 D13",
     "R04 R05 G01 G04 G05 G06 G07 G08 G09 G10 W02 F03 D08 D09 D15",
     "R01 R04 F01 G02 I03 D06 D09 D12"
   };
   foreach(string build in builds){
     StartRun();foreach(var id in build.Split(' '))Take(id);
     int j=0;foreach(var e in mob){e.wait=0;e.hp=e.max=30000;e.p=h.p+Z*(1.6f+j*.32f);e.cool=100;j++;}
     h.hp=h.max=10000;Queue(5);
     for(int t=0;t<1200;t++){
       if(t==650){spirit=100;Queue(6);}
       if(t%5==0&&bufTime<=0)Queue(1);
       Sim(.01f);
     }
     Debug.Log("GROWTH RUN "+basicForm.id+" hits="+string.Join(",",hits)+" R="+uses[2]);
     Require(hits[0]>0&&hits[1]>0&&uses[2]==1);
   }
   Debug.Log("GROWTH CHECK passed role="+role);
 }
}
