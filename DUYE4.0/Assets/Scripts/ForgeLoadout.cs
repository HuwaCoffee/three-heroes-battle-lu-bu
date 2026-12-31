using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // This editor is exclusive to the offline four-wave court. No catalogue keys or
    // command bytes are added to the expedition, old weapon rewards or network packets.
    [Serializable]
    sealed class ForgeTuning
    {
        [Tooltip("四种招式的额外孔位上限。仅限自由试配，实际可开数量取决于适用词条。")]
        [Range(1,6)] public int attackSlots=5, skillSlots=5, ultimateSlots=3, dodgeSlots=3;
        [Tooltip("通用加成按单招计算。伤害、范围与冷却以百分数为单位，持续以秒为单位。")]
        [Range(0,100)] public float damage=15, area=20;
        [Range(0,80)] public float cooldown=15;
        [Range(0,5)] public float duration=1;
        [Tooltip("首次斩中起记录实际失血。无敌斩收招时按此百分数爆裂一次。")]
        [Range(0,100)] public float markPercent=30;
        [Tooltip("剑气命中后的分支伤害百分比、寻敌距离（米）、撕裂秒数")]
        public Vector3 swordSplit=new(50,5,2);
        [Tooltip("震荡地带的半径（米）、持续（秒）、每次伤害（攻击力百分比）")]
        public Vector3 tremor=new(3,4,18);
        [Min(.08f)] public float pulseSeconds=.5f;
        [Tooltip("陪练同伴单次实伤，间隔（秒）")]
        public Vector2 companion=new(18,1.1f);
        public int Limit(int slot)=>Clamp(slot==0?attackSlots:slot==1?skillSlots:slot==2?ultimateSlots:dodgeSlots,1,6);
    }
    [Header("单人铸庭试炼 · 技能强化")]
    [SerializeField] private ForgeTuning _forgeTuning=new();

    sealed class ForgeItem
    {
        public readonly string id,name,effect,note,hint;
        public readonly int hero,slot,kind; // original, main, dedicated, universal
        public readonly string[] fits;
        public ForgeItem(string key,int owner,int action,int group,string title,string text,string detail,string tip,params string[] valid){
            id=key;hero=owner;slot=action;kind=group;name=title;effect=text;note=detail;hint=tip;fits=valid;
        }
        public bool IsMain(int who,int action)=>kind<=1&&(hero==who||hero<0)&&slot==action;
        public bool Fits(string main)=>Array.IndexOf(fits,main)>=0;
        public bool AllyOnly=>id=="JE2A"||id=="HR1B";
    }
    sealed class ForgePlan
    {
        public readonly int hero;
        public readonly string title,tip,code;
        public ForgePlan(int h,string name,string hint,string rows){hero=h;title=name;tip=hint;code=rows;}
    }
    static ForgeItem FItem(string id){
        if(!string.IsNullOrEmpty(id))foreach(var item in ForgeCards)if(item.id==id)return item;
        return null;
    }
    // Skill identity belongs to the hero and input, never to the saved modifier.
    // Keep row[0] as the effective form ID for compatibility with existing kits.
    static ForgeItem ForgeOriginal(int hero,int slot){
        foreach(var item in ForgeCards)if(item.kind==0&&item.IsMain(hero,slot))return item;
        throw new InvalidOperationException($"Missing original skill {hero}/{slot}");
    }
    string FName(string id)=>id switch{
        "U04"=>$"伤害+{_forgeTuning.damage:0.#}%",
        "U01"=>$"范围+{_forgeTuning.area:0.#}%",
        "U06"=>$"冷却-{_forgeTuning.cooldown:0.#}%",
        "U09"=>$"持续+{_forgeTuning.duration:0.#}秒",
        _=>FItem(id)?.name??"空孔"
    };
    sealed class ForgeBoard
    {
        public readonly int hero;
        public readonly List<string>[] row={new(),new(),new(),new()};
        public ForgeBoard(int owner){hero=owner;}
        public string Special(int slot)=>FItem(row[slot][0]).kind==1?row[slot][0]:"";
        public int SpecialCount{
            get{int n=0;for(int s=0;s<4;s++)if(Special(s)!="")n++;return n;}
        }
        public ForgeBoard Copy(){
            var clone=new ForgeBoard(hero);
            for(int i=0;i<4;i++)clone.row[i].AddRange(row[i]);
            return clone;
        }
        public string Code()=>string.Join("|",Array.ConvertAll(row,items=>string.Join(",",items)));
        public bool Has(int index,string id)=>row[index].Contains(id);
        public bool SameEffects(ForgeBoard other){
            if(other==null||hero!=other.hero||Count!=other.Count)return false;
            for(int i=0;i<4;i++)
                foreach(string id in row[i])if(id!=""&&!other.Has(i,id))return false;
            return true;
        }
        public int Count{
            get{int n=0;foreach(var r in row)for(int i=1;i<r.Count;i++)if(r[i]!="")n++;return n;}
        }
        public bool Put(int slot,int hole,string id){
            var items=row[slot];var item=FItem(id);
            if(hole<0||hole>=items.Count)return false;
            if(hole==0){
                if(item==null||!item.IsMain(hero,slot))return false;
                items[0]=id;
                for(int k=1;k<items.Count;k++)
                    if(items[k]!=""&&!FItem(items[k]).Fits(id))items[k]="";
            }else{
                if(id!=""&&(item==null||!item.Fits(items[0])||(items[hole]!=id&&items.Contains(id))))return false;
                items[hole]=id;
            }
            return true;
        }
        public int MaxHoles(int slot,ForgeTuning tuning){
            int n=0;
            foreach(var item in ForgeCards)if(item.Fits(row[slot][0]))n++;
            return Max(row[slot].Count-1,Min(tuning.Limit(slot),n));
        }
        public static ForgeBoard Read(int hero,string text,ForgeTuning tuning){
            if(string.IsNullOrEmpty(text)||text.Length>256)return null;
            var parts=text.Split('|');if(parts.Length!=4)return null;
            var board=new ForgeBoard(hero);
            for(int s=0;s<4;s++){
                var items=parts[s].Split(',');
                if(items.Length>7||FItem(items[0])?.IsMain(hero,s)!=true)return null;
                board.row[s].Add(items[0]);
                for(int k=1;k<items.Length&&k<=tuning.Limit(s);k++){
                    board.row[s].Add("");
                    if(!board.Put(s,k,items[k]))return null;
                }
                if(s<2&&board.row[s].Count==1)board.row[s].Add("");
            }
            return board;
        }
    }
    const string ForgeKey="duye.court.techniques.v1.";
    void ForgePreferences(){
        if(_forgePrefsRead||Application.isBatchMode)return;
        _forgePrefsRead=true;
        _forgeAcross=PlayerPrefs.GetInt(ForgeKey+"across",0)!=0;
        _forgeBuddy=PlayerPrefs.GetInt(ForgeKey+"companion",0)!=0;
    }
    readonly ForgeBoard[] _forgeSaved=new ForgeBoard[3];
    readonly Dictionary<string,Reward> _forgeForms=new();
    bool _forgeActive,_forgePanel,_forgeClassic,_forgeBuddy;
    int _forgeHealthStep;
    int ForgeHealthScale=>_forgeHealthStep==1?5:_forgeHealthStep==2?20:1;
    void ForgeCycleHealth(){
        // Keep the same fraction of life on current and incoming enemies. No free kills,
        // resurrections or boss phase transitions when switching between settings.
        if(!_forgeActive||mode!=Mode.Fight||finale>0)return;
        float previous=ForgeHealthScale;
        _forgeHealthStep=(_forgeHealthStep+1)%3;
        float ratio=ForgeHealthScale/previous;
        foreach(var e in mob)if(e.hp>0){e.hp*=ratio;e.max*=ratio;}
        Tell("试炼敌人生命   ×"+ForgeHealthScale+"     ·   伤害不变",2,1.25f);
    }
    ForgeBoard _forge;
    ForgeBoard DefaultForge(int hero)=>ForgeBoard.Read(hero,Array.Find(ForgeBuilds,p=>p.hero==hero).code,_forgeTuning);
    ForgeBoard SavedForge(int hero){
        if(_forgeSaved[hero]==null){
            string code=Application.isBatchMode?"":PlayerPrefs.GetString(ForgeKey+hero,"");
            _forgeSaved[hero]=ForgeBoard.Read(hero,code,_forgeTuning)??DefaultForge(hero);
        }
        return _forgeSaved[hero];
    }
    bool Ft(int slot,string id)=>_forgeActive&&_forge.Has(slot,id);
    float ForgeDamage(int slot)=>Ft(slot,"U04")?1+_forgeTuning.damage*.01f:1;
    float ForgeRadius(int slot)=>Ft(slot,"U01")?1+_forgeTuning.area*.01f:1;
    float ForgeCool(int slot)=>Ft(slot,"U06")?1-_forgeTuning.cooldown*.01f:1;
    float ForgeTime(int slot)=>Ft(slot,"U09")?_forgeTuning.duration:0;
    float ForgeUltimateRadius=>_forgeActive?(Ft(2,"RR1")?4.2f:Ft(2,"HR1")?4.5f:ultimate.radius)*ForgeRadius(2):ultimate.radius;
    void ForgeBind(ForgeBoard board){
        _forge=board;_forgeForms.Clear();
        // Reuse only the underlying animations and attack parameters, never the
        // reward ownership / stacking rules from the standard campaign.
        foreach(var r in board.row)foreach(string item in r){
            string id=item switch{
                "JQ1"=>"J02","JQ2"=>"J03","JQ3"=>"J04","JE1"=>"J18","JE2"=>"J22",
                "RQ1"=>"R04","RQ2"=>"R01","RQ3"=>"R03","RE1"=>"R19","RE2"=>"R18","RE2A"=>"R17",
                "HQ1"=>"H03","HQ2"=>"H01","HE1"=>"H06","HE2"=>"H08",_=>null
            };
            if(id!=null)_forgeForms[id]=catalog[IndexOfReward(id)];
        }
        basicForm=forms[role==2?4:role==1?5:Has("J04")?2:Has("J03")?3:0];
        swing=basicForm;
        cap[3]=1.05f*ForgeCool(3);
        cap[1]=(Has("H06")?7:special.cd)*(1-S("CD")*.01f)*ForgeCool(1);
    }
    void ForgeBegin(){
        if(_inRoom||practice||wild!=null||!oldTrial||mode!=Mode.Fight||_elementTrial)return;
        ForgePreferences();
        _forgeActive=true;ForgeBind(SavedForge(role));spirit=100;
        ForgeResetReport(true);
        ForgeEnsureBuddy();
        Tell("B  自由试配      R  大招已就绪",2,2);
    }
    void ForgeLeave(){
        _forgePanel=false;
        if(!_forgeActive)return;
        _forgeHealthStep=0;
        ForgeResetEffects();
        _forgeActive=false;_forge=null;_forgeForms.Clear();
        _forgeCompanion=null;
    }
    void ForgeRebind(int hero){
        if(!_forgeActive||h==null)return;
        var next=SavedForge(hero);
        if(next.SameEffects(_forge)){
            _forge=next;ForgeEnsureBuddy();return;
        }
        // A real change retires old effects instead of letting a flying projectile
        // borrow another move's modifiers. No healing, extra energy or CD refresh.
        if(role==0&&h.act==6)FinishOmni();
        ForgeResetReport(false);
        float life=h.hp/h.max,remaining=cd[1],roll=cd[3],energy=spirit,lockout=lockUntil;
        V pos=h.p,dir=h.d;
        StopBlade();ClearThrown();
        h.act=0;h.dash=h.run=0;h.v=V.zero;h.jump=h.recoverWalk=false;h.iframe=0;
        h.p=pos;h.d=dir;bufTime=0;_attackPressed=mouseAim=false;
        swordStep=0;reverseNext=false;strikeIndex=0;waitingArrowPhase=-1;
        if(hero!=role){
            role=hero;
            h.rig.Dispose();h=new Unit(0,pos,hero){d=dir};
            foreach(var a in stats)panel[a.id]=a.AtLevel(role,levels[a.id]);
            h.max=S("HP");h.hp=h.max*life;
            h.rig.Pose(h,timer);_numberAnchor=null;
            nextArrowAt=timer;
        }
        cd[1]=remaining;cd[3]=roll;spirit=energy;lockUntil=lockout;
        ForgeBind(next);ForgeEnsureBuddy();
        Tell(Titles[role]+"   ·   已应用新招式",2,1.35f);
    }
}
