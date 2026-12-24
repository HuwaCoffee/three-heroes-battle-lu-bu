using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;

public partial class Ash {
 sealed class Reward {
   public readonly int pool,weight;
   public readonly string id,name,owner,type,text,needs,also,group;
   public readonly float cooldown;
   public readonly float[] value;
   public Reward(int pool,string id,string name,string owner,string type,string text,string needs,string also,string group,float cooldown,int weight,params float[] value){
     this.pool=pool;this.id=id;this.name=name;this.owner=owner;this.type=type;this.text=text;
     this.needs=needs;this.also=also;this.group=group;this.cooldown=cooldown;this.weight=weight;this.value=value;
   }
 }
 sealed class Stat {
   public string id,name,unit,rule;
   public float sword,bow,hammer,cap,step;
   public bool PercentOfBase=>id=="HP"||id=="ATK";
   public float Initial(int hero)=>hero==1?bow:hero==2?hammer:sword;
   public float AtLevel(int hero,int level){
     float initial=Initial(hero);
     float gain=PercentOfBase?initial*step/100f:step;
     return Min(cap,initial+gain*level);
   }
   public int limit;
   public Stat(string id,string name,float sword,float bow,float hammer,string unit,float cap,string rule,float step,int limit){
     this.id=id;this.name=name;this.sword=sword;this.bow=bow;this.hammer=hammer;this.unit=unit;
     this.cap=cap;this.rule=rule;this.step=step;this.limit=limit;
   }
 }
 sealed class Form {
   public string id,name;
   public float power,rate,range,angle,speed,proc,energy,wind;
   public int count,maxHits,pierce;
   public Form(string id,string name,float power,float rate,int count,int maxHits,float range,float angle,float speed,int pierce,float proc,float energy,float wind){
     this.id=id;this.name=name;this.power=power;this.rate=rate;this.count=count;this.maxHits=maxHits;this.range=range;
     this.angle=angle;this.speed=speed;this.pierce=pierce;this.proc=proc;this.energy=energy;this.wind=wind;
   }
 }
 sealed class Skill {
   public string id,name;
   public float power,cd,life,period,radius,proc,energy;
   public Skill(string id,string name,float power,float cd,float life,float period,float radius,float proc,float energy){
     this.id=id;this.name=name;this.power=power;this.cd=cd;this.life=life;this.period=period;
     this.radius=radius;this.proc=proc;this.energy=energy;
   }
 }
 sealed class Status {
   public float life,period,power;
   public int max;
   public Status(float life,int max,float period,float power){this.life=life;this.max=max;this.period=period;this.power=power;}
 }
 readonly Dictionary<string,Reward> owned=new();
 readonly HashSet<string> groups=new();
 readonly Dictionary<string,float> readyAt=new();
 readonly Dictionary<string,float> panel=new();
 readonly Dictionary<string,int> levels=new();
 const int AttributePool=2;
 readonly List<int>[] pools={new(),new(),new()};
 int page,hammerCount,godCount;
 Form basicForm;
 Skill special=>kit[role*4+2];
 Skill ultimate=>kit[role*4+3];
 int IndexOfReward(string id)=>System.Array.FindIndex(catalog,r=>r.id==id);
 bool Has(string id)=>owned.ContainsKey(id);
 float P(string id,int index=0)=>owned.TryGetValue(id,out var item)?item.value[index]:0;
 int N(string id,int index=0)=>(int)P(id,index);
 float S(string id)=>panel[id];
 bool Trigger(string id,float chance=100){
   if(!owned.TryGetValue(id,out var item)||readyAt.TryGetValue(id,out float t)&&timer+.0001f<t)return false;
   if(chance<100&&R.value>=chance*.01f)return false;
   if(item.cooldown>0)readyAt[id]=timer+item.cooldown;
   return true;
 }
 void InitGrowth(){
   owned.Clear();groups.Clear();readyAt.Clear();panel.Clear();levels.Clear();
   page=hammerCount=godCount=0;
   foreach(var list in pools)list.Clear();
   foreach(var a in stats){panel[a.id]=a.Initial(role);levels[a.id]=0;}
   basicForm=forms[role==0?0:role==1?5:4];h.hp=h.max=S("HP");spirit=0;cap[1]=special.cd;
   ResetCombat();
 }
 bool Needs(string s)=>s=="无"||System.Array.Exists(s.Split('/'),Has);
 static bool BowConflict(string a,string b){
   if(a==b)return false;
   if(a=="R03"||b=="R03")return IsBowAttack(a)&&IsBowAttack(b);
   return (a=="R01"||a=="R05")&&(b=="R01"||b=="R05")||
          (a=="R02"||a=="R04")&&(b=="R02"||b=="R04");
 }
 static bool IsBowAttack(string id)=>id=="R01"||id=="R02"||id=="R03"||id=="R04"||id=="R05";
 bool Allowed(Reward r)=>(r.pool!=0||hammerCount<2)
   &&(role!=1||r.pool!=0||!got.Exists(i=>i<catalog.Length&&BowConflict(r.id,catalog[i].id)))&&!Has(r.id)&&(r.pool==1||r.owner==(role==0?Titles[0]:role==1?"射手":"大锤"))
   &&!groups.Contains(r.group)&&Needs(r.needs)&&Needs(r.also);
 bool CanGrow(Stat a)=>levels[a.id]<a.limit&&S(a.id)<a.cap;
 float NextValue(Stat a)=>a.AtLevel(role,levels[a.id]+1);
 void DraftGrowth(){
   foreach(var list in pools)list.Clear();
   for(int k=0;k<AttributePool;k++){
     var choices=new List<int>();
     for(int i=0;i<catalog.Length;i++)if(catalog[i].pool==k&&Allowed(catalog[i]))choices.Add(i);
     while(choices.Count>0&&pools[k].Count<3){
       var eligible=choices;
       if(pools[k].Count==0){
         if(k==1&&godCount<3)eligible=choices.FindAll(i=>catalog[i].group!="无");
         if(eligible.Count==0)eligible=choices;
       }
       int total=0;foreach(int i in eligible)total+=catalog[i].weight;
       int roll=R.Range(0,total);
       foreach(int i in eligible)if((roll-=catalog[i].weight)<0){pools[k].Add(i);choices.Remove(i);break;}
     }
   }
   var opts=new List<int>();
   for(int i=0;i<stats.Length;i++)if(CanGrow(stats[i]))opts.Add(catalog.Length+i);
   while(opts.Count>0&&pools[AttributePool].Count<3){int j=R.Range(0,opts.Count);pools[AttributePool].Add(opts[j]);opts.RemoveAt(j);}
   if(pools[AttributePool].Count==0)pools[AttributePool].Add(catalog.Length+stats.Length);
   if(pools[page].Count==0)page=pools[0].Count>0?0:AttributePool;
 }
 float LifeCap(float hp)=>Floor(hp*(1-P("J13",1)*.01f));
 bool Grant(int i){
   if(i>=catalog.Length){
     int index=i-catalog.Length;
     if(index==stats.Length){Heal(h.max*.2f);return true;}
     var a=stats[index];if(!CanGrow(a))return false;
     panel[a.id]=NextValue(a);levels[a.id]++;
     if(a.id=="HP"){float capHP=LifeCap(S("HP"));h.hp+=capHP-h.max;h.max=capHP;}
   }else{
     var r=catalog[i];if(!Allowed(r))return false;
     owned.Add(r.id,r);if(r.group!="无")groups.Add(r.group);
     if(r.pool==0)hammerCount++;if(r.pool==1)godCount++;
     if(r.id=="J13"){h.max=LifeCap(S("HP"));h.hp=Min(h.hp,h.max);}
     if(r.id=="J04"){swordStep=0;reverseNext=false;}
     foreach(var form in forms)if(form.id==r.id)basicForm=form;
   }
   got.Add(i);return true;
 }
 string RewardName(int i)=>i<catalog.Length?catalog[i].name:i==catalog.Length+stats.Length?"恢复生命":stats[i-catalog.Length].name;
 string RewardText(int i){
   if(i<catalog.Length)return catalog[i].text;
   if(i==catalog.Length+stats.Length)return "恢复最大生命的 20%。";
   var a=stats[i-catalog.Length];
   return $"+{a.step}{(a.PercentOfBase?"%":a.unit)}  ·  {a.rule}";
 }
}
