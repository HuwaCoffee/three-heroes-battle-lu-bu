using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    const int Keep=3, Chapel=4, Forge=5, Altar=6;
    static readonly string[] Place={"铁卫营","鸦巢","隐修院","黑垒","礼拜堂","铸炉","祭坛"};
    static readonly string[] Mark={"铁","鸦","祷","垒","泉","炉","塔"};
    static readonly string[] Loot={"钢铁圣物 · 连击与范围","猎影圣物 · 冲刺与回复","圣祷圣物 · 技能震波","击败领主和两名近卫 · 圣物与生命上限","圣瓶上限 +1，补满圣瓶","夺回铸炉 · 本局伤害 +10%","首次祷告回满状态，可反复升级"};
    static readonly string[] Vows={"荆冠","圣血","挽钟"};
    static readonly string[] VowInfo={"伤害加成增加 18 个百分点","生命上限 +45，圣瓶 +1","主动技能冷却缩短至 3 秒"};
    class Site {
        public V p;
        public int type,theme,left;
        public string key,name;
        public V Goal=>type==Keep&&!ready&&!done?p+new V(0,-440):p;
        public bool active,ready,done;
        public Watch watch;
        // Optional sentries can still fight after the core falls. The reward stays available.
        public void RaiseAlarm(){if(!ready&&!done)active=true;}
        public bool combat=>type<=Keep||type==Forge;
        public bool ford=>key=="S1";
        public bool hasCore=>ford||type==Keep;
        public int Budget=>ready||done?0:ford?20:type==Keep?105:type==Forge?28:combat?30:5;
        public string Title=>name+"  ·  "+(type==Keep?"大营":combat&&type!=Forge?"小营":Place[type]);
        public string Prize=>ford?"南侧枪兵、东侧射手 · 钢铁圣物":type!=Keep?Loot[type]:(theme==3?"混合":themes[theme])+"圣物 · 生命上限 +10";
        static readonly string[] themes={"钢铁","猎影","圣祷"};
        public string status=>type==Altar?(done?"已祷告":"可休整"):done?"已领取":ready?"待领取":active?"交战中":combat?"未清剿":"可探索";
    }
    readonly List<Site> sites=new List<Site>();
    Site marker;
    readonly List<Enemy> resting=new List<Enemy>();
    int souls,level,forges,flasks,capacity,lost,vow;
    bool mapOpen,quick,revive;
    V focus,checkpoint,grave,landing;
    float potionCd;
    float TimeLimit=>quick?(day==1?90:105):540;
    int Cost=>70+(level-1)*30;
    float Power=>(1+.06f*(level-1)+.1f*forges+(day==3&&vow==0?.18f:0))*(1+quality*.05f);
    float FirstAt=>165f/540*TimeLimit;
    float SettledAt=>285f/540*TimeLimit;
    float LastAt=>420f/540*TimeLimit;
    float Front(float t)=>InverseLerp(FirstAt,SettledAt,t);
    float Closing(float t)=>InverseLerp(LastAt,TimeLimit,t);
    float Second=>Closing(elapsed);
    V CenterOfStorm=>night?focus:focus*Front(elapsed);
    float Boundary(float t)=>Radius-6400*Front(t)-8600*Closing(t);
    float Safe=>night?NightRadius:Boundary(elapsed);
    string Phase=>elapsed<FirstAt?"搜寻遗物":elapsed<SettledAt?"第一轮灰雨":elapsed<LastAt?"转移至钟楼":"最后收缩";
    float NextPhase=>(elapsed<FirstAt?FirstAt:elapsed<SettledAt?SettledAt:elapsed<LastAt?LastAt:TimeLimit)-elapsed;
    bool Outside(V p)=>(p-CenterOfStorm).sqrMagnitude>Safe*Safe;
    Site Nearby(){
        foreach(Site s in sites)if(!onBridge&&(hero-s.p).sqrMagnitude<215*215&&(!s.done||s.type==Altar)&&(!s.combat||s.ready)&&Visible(hero,s.p))return s;
        return null;
    }
    Site Target(){
        if(marker!=null)return marker;
        if(Teaching&&_firstCamp!=null&&!_firstCamp.done&&!Outside(_firstCamp.Goal)
           &&(_firstCamp.active||(_firstCamp.Goal-hero).sqrMagnitude<(_firstCamp.Goal-landing).sqrMagnitude+1400*1400)){
            if(_firstCamp.active||_firstCamp.ready||!sites.Exists(s=>s.active&&s!=_firstCamp))return _firstCamp;
        }
        Site next=null;
        float closest=float.MaxValue;
        foreach(Site s in sites){
            if(s.done||s.type==Altar||Outside(s.p))continue;
            float d=(s.Goal-hero).sqrMagnitude;
            if(d<closest){closest=d;next=s;}
        }
        return next;
    }
    void BeginPilgrimage(){
        souls=lost=forges=0;level=1;vow=0;capacity=flasks=2;
        sites.Clear();resting.Clear();marker=null;mobs.Clear();
        foreach(var m in province.points){
            int g=m.kind=="铁"?0:m.kind=="鸦"?1:m.kind=="祷"?2:3;
            int type=m.id[0] switch {'L'=>Keep,'A'=>Altar,'F'=>Forge,'H'=>Chapel,'S'=>g,_=>-1};
            if(type<0)continue;
            var site=new Site{type=type,key=m.id,name=m.name,p=m.Pos,theme=g};
            sites.Add(site);
            if(site.combat)Garrison(site);
        }
        PostSaltRoad();
        resting.AddRange(mobs);
        landing=hero=chosen;
        StartDay();
    }
    void StartDay(){
        Open(Page.Run);firstVisit=true;lastStand=job==Job.Knight;ResetMoves();night=onBridge=false;elapsed=0;clock=TimeLimit;mapOpen=false;
        mobs.Clear();mobs.AddRange(resting);resting.Clear();shots.Clear();fx.Clear();
        if(day==2){
            hero=focus;
            foreach(var s in sites){
                s.active=false;
                if(s.watch!=null)s.watch.nextStart=0;
            }
            foreach(var e in mobs){
                if(e.hp>=e.max){e.max*=1.95f;e.hp=e.max;}
                e.speed*=1.08f;
                ResetPost(e);
            }
        }
        focus=NightPoint(day);
        ResetBell();TravelScore();
        _routeWarningEnd=0;
        checkpoint=hero;face=-hero.normalized;flasks=capacity;potionCd=0;
        if(day==1)FirstObjective();
        marker=null;marchLine.Clear();navRefresh=reviewAt=0;sideTrip=null;SnapCamera();NightWatch();Guide(0);
        tipTime=0;if(day==2)Tip("第二日  ·  折旗长街    /    M 行军图    F 领取    E 圣瓶");Sound(5);
    }
    bool AdvanceDay(float dt){
        clock=Max(0,TimeLimit-elapsed);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(!testing&&Input.GetKeyDown(KeyCode.F8))clock=0;
#endif
        if(clock<=0){StartNight();return true;}
        DistantBell();
        if(lost>0&&(grave-hero).magnitude<95){souls+=lost;Tip("寻回 "+lost+" 魂灰");lost=0;}
        return false;
    }
    void CheckSites(){
        CheckBell();
        foreach(var s in sites){
            if(!s.combat||s.ready||s.done)continue;
            if(s.left>0){
                if(s.watch!=null&&s.active){
                    s.active=false;
                    foreach(var guard in s.watch.guards)if(guard.hp>0&&guard.alert){s.active=true;break;}
                }
                if(s.active&&(hero-s.Goal).sqrMagnitude>2600*2600)s.active=false;
                continue;
            }
            s.active=false;s.ready=true;cleared++;navRefresh=0;
            Heal(11+camp[2]*4);Tip(s.name+" 已攻下  ·  回到金色遗物旁按 F 领取");
        }
    }
    void Upgrade(){
        if(souls<Cost){Tip("升级需要 "+Cost+" 魂灰");return;}
        souls-=Cost;level++;life+=9;Heal(9);Tip("誓阶提升至 "+level+"  ·  生命 +9，伤害 +6%");Sound(5);
    }
    void Interact(){
        Site s=Nearby();
        if(s==null){
            if(NearBeacon()>=0)OpenTide();else CallWatch();
            return;
        }
        if(s.active)return;
        if(s.type==Altar){
            Visit(s);checkpoint=s.p;if(marker==s)marker=null;
            if(!s.done){
                s.done=true;lastStand=job==Job.Knight;mana=MaxMana;health=life;flasks=capacity;
                Tip("生命、圣瓶"+(lastStand?"与护命":job==Job.Mage?"与法力":"")+"已恢复  ·  再按 F 升级");Sound(5);
            }
            else Upgrade();
            return;
        }
        if(s.done||(!s.ready&&s.combat))return;
        Visit(s);s.done=true;s.ready=false;if(marker==s)marker=null;embers+=s.type==Keep?3:1;
        if(s.type==Chapel){capacity++;flasks=capacity;Tip("圣瓶上限增至 "+capacity+"  ·  已补满");Sound(5);}
        else if(s.type==Forge){
            forges++;
            Tip("重铸誓印  ·  伤害 +10%    /    "+TemperBenefit);Sound(5);
        }
        else {
            if(s.type==Keep){life+=10;Heal(10);}
            if(job==Job.Hunter&&quality<3&&Random.value<travellers.findUpgrade){
                quality++;Proc("猎行刀升至"+qualities[quality]+"  ·  伤害 +"+quality*5+"%");notice=2.5f;
            }
            OfferNodes(s);
        }
    }
    void Drink(){
        if(potionCd>0||flasks==0||health>=life)return;
        flasks--;Heal(55);potionCd=.85f;Sound(5);
    }
    void Fall(string cause){
        if(!night||revive)Cue(BellCue.Fall);
        if(night){
            if(!revive){EndRun(false,cause);return;}
            revive=false;hero=focus;health=life*.65f;Tip("替身圣烛已熄灭  ·  此战无法再次复生");
        }else{
            grave=hero;lost=souls;souls=0;
            if(level>1){level--;life-=9;}
            hero=Outside(checkpoint)?Stand(CenterOfStorm):checkpoint;
            health=life;flasks=capacity;Tip("已在庇护地醒来  ·  前往墓标寻回魂灰");
        }
        _idleSpan=0;
        onBridge=false;SnapCamera();ResetMoves();inv=2;shots.Clear();fx.Clear();mapOpen=false;
    }
    void StartNight(){
        FinishBellLog();
        resting.Clear();
        foreach(var e in mobs)if(e.site!=null||e.roadGuard)resting.Add(e);
        StartBoss();
    }
    void StartBoss(){
        _watchLine.Clear();_rewardLeft=0;EnterScore(Score.Watch);
        Open(Page.Run);night=revive=true;mapOpen=false;clock=elapsed=potionCd=0;
        mobs.Clear();shots.Clear();fx.Clear();ResetMoves();
        onBridge=false;
        if((hero-focus).sqrMagnitude>NightRadius*NightRadius)hero=Stand(focus+Unit(hero-focus,V.right)*1220);
        V entrance=Unit(focus-hero,V.right);
        V start=Stand(focus+entrance*335);
        if(Final)start=Stand(new V(71,176));
        var lord=Spawn(day==3?5+hunt:day+2,start);
        if(quick)lord.hp=lord.max*=.27f;
        lord.home=start;lord.shiftTimer=day==1?7:6;SnapCamera();
        Tip(day==3?Advice[hunt]:"钟声已至  ·  此战可复生一次");
    }
    void DefeatBoss(){
        embers+=3;souls+=160;shots.Clear();fx.Clear();
        if(day==3){EndRun(true,Quarry[hunt]+"已倒下，灰雨止息。");return;}
        nightWins++;Heal(55);
        if(day==1)OfferNodes(null,true);
        else {Open(Page.Refuge);Sound(5);}
    }
    void EnterFinal(){
        day=3;focus=V.zero;hero=new V(-182,780);
        if(vow==1){life+=45;capacity++;}
        health=life;flasks=capacity;resting.Clear();StartBoss();
    }
}
