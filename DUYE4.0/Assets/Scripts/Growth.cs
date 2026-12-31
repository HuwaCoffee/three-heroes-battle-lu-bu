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
 const int WeaponPool=0,ElementPool=1,AttributePool=2;
 readonly List<int> _options=new(3);
 int _dropKind,hammerCount,godCount;
 bool _rewardOpen;
 float _dropBorn;
 bool WithinReach=>h!=null&&h.hp>0&&h.p.sqrMagnitude<=RewardReach*RewardReach;
 Form basicForm;
 Skill special=>kit[role*4+2];
 Skill ultimate=>kit[role*4+3];
 int IndexOfReward(string id)=>System.Array.FindIndex(catalog,r=>r.id==id);
 bool Has(string id)=>owned.ContainsKey(id)||(Gear!=null&&Gear.legacy.ContainsKey(id))||(_forgeActive&&_forgeForms.ContainsKey(id));
 float P(string id,int index=0){
   if(owned.TryGetValue(id,out var item))return item.value[index];
   if(Gear!=null&&Gear.legacy.TryGetValue(id,out var gem))return gem.value[index];
        if(!_forgeActive||!_forgeForms.TryGetValue(id,out item))return 0;
   if(id=="J22")return Ft(1,"JE2A")?40:60;
   return item.value[index];
 }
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
   hammerCount=godCount=0;
   ResetReward();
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
 float NextValue(Stat a){
   float value=a.AtLevel(role,levels[a.id]+1);
   if(Market!=null&&wh!=null&&a.PercentOfBase)value+=(wh.level-1)*(a.id=="HP"?4:2);
   return Min(a.cap,value);
 }
 void ResetReward(){
   _rewardOpen=false;_options.Clear();
 }
 // Generate once, on the authority. Moving up to the drop never rolls new cards.
 void DraftGrowth(){
   ResetReward();
   _dropKind=_forgeActive?AttributePool:WaveDrops[round-1];
   if(_dropKind!=AttributePool){
     var choices=new List<int>();
     for(int i=0;i<catalog.Length;i++)if(catalog[i].pool==_dropKind&&Allowed(catalog[i]))choices.Add(i);
     while(choices.Count>0&&_options.Count<3){
       var eligible=choices;
       if(_options.Count==0&&_dropKind==ElementPool&&godCount<3){
         var core=choices.FindAll(i=>catalog[i].group!="无");
         if(core.Count>0)eligible=core;
       }
       int total=0;foreach(int i in eligible)total+=catalog[i].weight;
       int roll=R.Range(0,total);
       foreach(int i in eligible)if((roll-=catalog[i].weight)<0){_options.Add(i);choices.Remove(i);break;}
     }
     if(_options.Count==3)return;
     // Never mix categories. Only an exhausted loadout needs an attribute fallback.
     _options.Clear();_dropKind=AttributePool;
   }
   var opts=new List<int>();
   for(int i=0;i<stats.Length;i++)if(CanGrow(stats[i]))opts.Add(catalog.Length+i);
   while(opts.Count>0&&_options.Count<3){int j=R.Range(0,opts.Count);_options.Add(opts[j]);opts.RemoveAt(j);}
   if(_options.Count==0)_options.Add(catalog.Length+stats.Length);
 }
 void PrepareDrop(){
   if(h.act==6||high)lockUntil=timer+2;
   StopBlade();ClearThrown();walk=Vector3.zero;
   h.act=0;h.dash=h.run=h.hurt=h.pushTime=0;h.jump=h.recoverWalk=false;h.v=Vector3.zero;
   if(h.hp<=0)h.hp=Min(h.max,40);
   bufTime=hold=shake=flash=flare=hitred=shakeZoom=0;
   _dropBorn=clock;pendingClick=null;
   DraftGrowth();
 }
 void ApproachDrop(float dt,int keys){
   var dir=_rewardOpen?Vector3.zero:WalkDirection(keys);
   if(dir.sqrMagnitude>0)h.d=dir;
   h.Walk(dt,dir*MoveSpeed());h.p=ClampArena(h.p);
 }
 void SetRewardOpen(bool open){
   if(open&&!_rewardOpen){pickTime=Time.realtimeSinceStartup;pendingClick=null;}
   _rewardOpen=open;
 }
 void InteractDrop(){
   if(!_rewardOpen&&WithinReach&&_options.Count>0)SetRewardOpen(true);
 }
 bool ClaimDrop(int n){
   if(!_rewardOpen||!WithinReach||n<0||n>=_options.Count||!Grant(_options[n]))return false;
   _rewardOpen=false;return true;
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
 static string StatGain(Stat a)=>$"+{a.step:0.######}{(a.PercentOfBase?"%":a.unit)}";
 string RewardText(int i){
   if(i<catalog.Length)return catalog[i].text;
   if(i==catalog.Length+stats.Length)return "回复20%最大生命。";
   var a=stats[i-catalog.Length];
   return a.name+StatGain(a)+"。"+a.rule;
 }
}
