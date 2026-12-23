using UnityEngine;
using System.Collections.Generic;

public partial class Ash {
 void Take(string id){
   int index=IndexOfReward(id);
   if(index<0||!Grant(index)){Debug.LogError("Cannot grant "+id);Require(false);}
 }
 void CheckGrowth(){
   StartRun();Require(spirit==0&&h.max==(role==0?150:100)&&got.Count==0&&catalog.Length==117);
   for(int j=0;j<4;j++){
     foreach(var e in mob)e.rig.Dispose();mob.Clear();quota=0;
     Draft();
     Require(pools[0].Count==3&&pools[1].Count==3&&pools[3].Count==3);
     Require(pools[2].Count==(j<2?3:j==2?2:0));
     int first=pools[0][0];page=0;SwitchPool(1);SwitchPool(-1);Require(first==pools[0][0]);
     page=new[]{0,2,2,3}[j];Pick(0);Pick(0);Require(got.Count==j+1&&round==j+2);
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
     Require(spirit==100);target.wait=0;Take("K01");Take("K04");
     Queue(6);Sim(.01f);Require(spirit==0&&h.act==6);
     for(int t=0;t<180;t++)Sim(.01f);
     Require(slashes==14&&h.act==0&&spirit==0);
   }else{
     Require(high&&spirit==0);target.wait=0;GuardHigh();Require(!InsideHigh(target.p));
     Queue(5);Sim(.01f);Queue(1);
     for(int t=0;t<60;t++)Sim(.01f);
     Require(high&&uses[0]==0&&uses[1]==1&&hits[1]>0);
     for(int t=0;t<90;t++)Sim(.01f);
     Require(high&&hits[0]>0&&hits[1]>0&&spirit==0);
     h.p+=X*4;Sim(.01f);Require(!high&&lockUntil>timer);
     StartRun();Take("V03");Take("V09");spirit=100;Queue(6);Sim(.01f);
     for(int t=0;t<205;t++)Sim(.01f);
     Queue(6);Require(!high&&zones.Count==1);
     Queue(6);Require(zones.Count==1);
   }
   StartRun();Take("F01");Take("F06");Take("G02");
   var enemy=mob[0];enemy.wait=0;enemy.hp=enemy.max=10000;
   Burn(enemy,2);timer=.5f;TickStatus(enemy,.01f);Require(enemy.hp==9972);
   Shield(12);Require(shield>0);h.iframe=0;float hp=h.hp;Hurt(7,h.p+X);Require(h.hp==hp);
   StartRun();
   Require(!CanGrow(stats[11])&&!CanGrow(stats[16]));
   Take("P01");Require(CanGrow(stats[16]));
   for(int i=0;i<stats.Length;i++){
     var a=stats[i];float initial=S(a.id);
     for(int n=0;n<a.limit;n++)Require(Grant(catalog.Length+i));
     Require(!Grant(catalog.Length+i)&&Mathf.Abs(S(a.id)-Mathf.Min(a.cap,initial+a.limit*a.step))<.01f);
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
     Require(hits[0]==2&&spirit==5);
     Queue(1);for(int i=0;i<65;i++)Sim(.01f);
     Require(hits[0]==4&&spirit==10);
     StartRun();foreach(var e in mob)e.wait=30;
     boss=Spawn(4,h.p+Z*1.4f);boss.wait=0;boss.cool=30;
     var old=boss.p;spirit=100;CastUltimate();Require(high&&InsideHigh(h.p)&&!InsideHigh(boss.p)&&boss.p==old);
     h.iframe=0;hp=h.hp;Hurt(14,boss.p);Require(h.hp<hp);
     for(int i=0;i<805;i++)Sim(.01f);Require(!high&&lockUntil>timer);
     Debug.Log("ARCHER CHECK fan, double shot, boss, highland timeout and ranged damage");
   }
   // Exercise all four forms with their own prerequisites and all six god cores.
   string[] builds=role==0?new[]{
     "J01 J13 L01 L04 L05 L06 L07 L08 L09 L10 P02 D03 W03 D04 D13 K02 K06",
     "J02 J19 F01 F04 F05 F06 F07 F08 F09 F10 I02 D06 G03 D09 D12 K02 K07",
     "J03 J18 P01 P04 P05 P06 P07 P08 P09 P10 W02 L03 D03 D04 D13 K03 K08",
     "J04 J22 W01 W04 W05 W06 W07 W08 W09 W10 G02 I03 D11 D12 D15 K01 K05",
     "J02 J04 I01 I04 I05 I06 I07 I08 I09 I10 L02 F03 D01 D02 D06 K03 K09"
   }:new[]{
     "R01 R02 L01 I02 G03 D02 D05 D12 V01 V04",
     "R17 R19 I01 P02 L03 D02 D03 D10 V02 V06",
     "R03 R18 W01 F02 P03 D07 D08 D13 V03 V08",
     "R04 R05 G01 G04 G05 G06 G07 G08 G09 G10 W02 F03 D08 D09 D15 V01 V05",
     "R01 R04 F01 G02 I03 D06 D09 D12 V02 V07"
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
