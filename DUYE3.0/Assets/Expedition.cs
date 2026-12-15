using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    const int Keep=3, Chapel=4, Forge=5, Altar=6;
    static readonly string[] Place={"铁卫营","鸦巢","隐修院","黑垒","礼拜堂","铸炉","祭坛"};
    static readonly string[] Mark={"铁","鸦","祷","垒","泉","炉","塔"};
    static readonly string[] Loot={"钢铁圣物 · 连击与范围","猎影圣物 · 冲刺与回复","圣祷圣物 · 丧钟震波","精英领主 · 圣物与生命上限","圣瓶上限 +1，补满圣瓶","夺回铸炉 · 本局伤害 +10%","首次祷告回满状态，可反复升级"};
    static readonly string[] Vows={"荆冠","圣血","挽钟"};
    static readonly string[] VowInfo={"所有伤害提高 18%","生命上限 +45，圣瓶 +1","震波冷却缩短至 3 秒"};
    class Site {
        public V p;
        public int type,wave;
        public bool active,ready,done;
        public bool combat=>type<=Keep||type==Forge;
        public int waves=>type==Keep?3:type==Forge?1:2;
        public string status=>type==Altar?(done?"已祷告":"可休整"):done?"已领取":ready?"待领取":active?"交战中":combat?"未清剿":"可探索";
    }
    readonly List<Site> sites=new List<Site>();
    readonly List<Site> route=new List<Site>();
    readonly List<Enemy> resting=new List<Enemy>();
    int souls,level,forges,flasks,capacity,lost,vow;
    bool mapOpen,quick,revive;
    V focus,checkpoint,grave,landing;
    float potionCd,procession;
    int escorts;
    float TimeLimit=>quick?(day==1?90:105):(day==1?180:210);
    int Cost=>70+(level-1)*30;
    float Power=>1+.06f*(level-1)+.1f*forges+(day==3&&vow==0?.18f:0);
    // Two closing fronts separated by a travel window. Both always contain the next circle.
    float First=>Mathf.InverseLerp(.30f,.51f,elapsed/TimeLimit);
    float Second=>Mathf.InverseLerp(.74f,1,elapsed/TimeLimit);
    V CenterOfStorm=>night?focus:focus*(.5f*(First+Second));
    float Safe=>night?NightRadius:Radius-(Radius-3280)*First-(3280-NightRadius)*Second;
    string Phase=>First<=0?"搜寻遗物":First<1?"第一轮灰雨":Second<=0?"转移至钟楼":"最后收缩";
    float NextPhase=>TimeLimit*(First<=0?.30f:First<1?.51f:Second<=0?.74f:1)-elapsed;
    bool Outside(V p)=>(p-CenterOfStorm).magnitude>Safe;
    V TowardCircle=>First<1?focus*.5f:focus;
    Site Nearby(){
        foreach(Site s in sites)if((hero-s.p).sqrMagnitude<215*215&&(!s.done||s.type==Altar))return s;
        return null;
    }
    Site Target(){
        if(route.Count>0)return route[0];
        Site next=null;
        float closest=float.MaxValue;
        foreach(Site s in sites){
            if(s.done||s.type==Altar||Outside(s.p))continue;
            float d=(s.p-hero).sqrMagnitude;
            if(d<closest){closest=d;next=s;}
        }
        return next;
    }
    void BeginPilgrimage(){
        souls=lost=forges=0;level=1;vow=0;capacity=flasks=2;
        sites.Clear();resting.Clear();route.Clear();mobs.Clear();
        float turn=Random.value*2*PI;
        // Each band has a different mix. The same locations, loot and wounded guards persist overnight.
        roads.Clear();
        int[][] bands={new[]{0,1,2,3,4,6},new[]{0,1,2,3,0,5,6,1,4,2},
            new[]{3,1,2,4,0,3,5,2,0,1,6,3,5,4}};
        for(int b=0;b<bands.Length;b++){
            int[] deck=bands[b];
            for(int i=deck.Length-1;i>0;i--){int k=Random.Range(0,i+1);(deck[k],deck[i])=(deck[i],deck[k]);}
            for(int i=0;i<deck.Length;i++){
                float angle=turn+b*.75f+(i+Random.Range(-.12f,.12f))*PI*2/deck.Length;
                sites.Add(new Site{type=deck[i],p=Dir(angle)*(1470+1820*b+Random.Range(-195,195))});
            }
        }
        var start=sites.Find(s=>s.p.magnitude>4300&&s.type<Keep);
        landing=start.p+start.p.normalized*510;
        sites.Add(new Site{p=V.zero,type=Altar});
        foreach(Site s in sites)foreach(Site other in sites)
            if(other.p.x>s.p.x&&(other.p-s.p).magnitude<2380)roads.Add((s.p,other.p));
        hero=landing;
        StartDay();
    }
    void StartDay(){
        Open(Page.Council);pledge=null;ResetMoves();night=false;elapsed=0;clock=TimeLimit;mapOpen=false;
        mobs.Clear();mobs.AddRange(resting);resting.Clear();shots.Clear();fx.Clear();
        if(day==2)hero=focus;
        for(int i=0;i<40;i++){
            focus=Dir(Random.value*2*PI)*Random.Range(1450,2300);
            if(!sites.Exists(s=>(s.p-focus).magnitude<865)&&(hero-focus).magnitude>750)break;
        }
        checkpoint=cam=hero;face=-hero.normalized;flasks=capacity;potionCd=0;
        procession=TimeLimit*.40f;escorts=0;route.Clear();Tip("M  查看行军图     ·     F  交互     ·     E  饮用圣瓶");Sound(5);
    }
    void SpawnWave(Site s){
        s.active=true;s.wave++;
        bool elite=s.type==Keep;
        int count=(elite?4:3)+(day==2?1:0)+(s.p.magnitude>4250?1:0);
        for(int i=0;i<count;i++){
            bool captain=(elite||s.type==Forge)&&s.wave==s.waves&&i==0;
            int kind=captain?2:i==0&&s.type<Keep?s.type:(i+s.wave+s.type)%3;
            var e=Spawn(kind,s.p+Dir(i*(PI*2/count)+s.wave*.8f)*(140+35*(i%2)),s);
            if(captain){e.captain=true;e.hp=e.max*=4;e.r=32;e.speed=132;}
        }
    }
    bool AdvanceDay(float dt){
        clock=Max(0,TimeLimit-elapsed);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(!testing&&Input.GetKeyDown(KeyCode.F8))clock=0;
#endif
        if(clock<=0){StartNight();return true;}
        if(elapsed>=procession&&clock>9&&!Outside(hero)&&
            !mobs.Exists(e=>(hero-e.p).sqrMagnitude<880*880)){
            procession=elapsed+(quick?20:17);
            escorts++;
            V march=Unit(focus-hero,V.right);
            V start=hero+march*360;
            for(int i=0;i<day+2;i++){
                V p=start+Turn(march)*(i-(day+1)*.5f)*112;
                var e=Spawn(i%3,V.ClampMagnitude(p,Radius));
                if(i==0&&escorts%2==0){e.captain=true;e.hp=e.max*=3;e.r=33;}
            }
            Tip("送葬巡队接近  ·  击退可收集魂灰");
        }
        if(pledge!=null&&PledgeTime<=0){pledge=null;Proc("晨誓已过期");}
        if(lost>0&&(grave-hero).magnitude<95){souls+=lost;Tip("寻回 "+lost+" 魂灰");lost=0;}
        foreach(var s in sites)
            if(!s.active&&!s.done&&!s.ready&&s.combat&&(hero-s.p).sqrMagnitude<285*285)SpawnWave(s);
        return false;
    }
    void CheckSites(){
        foreach(var s in sites){
            if(!s.active||mobs.Exists(e=>e.site==s&&e.hp>0))continue;
            if(s.wave<s.waves){SpawnWave(s);continue;}
            s.active=false;s.ready=true;cleared++;
            Heal(11+camp[2]*4);Tip("守军已灭  ·  回到金色遗物旁按 F 领取");
        }
    }
    void Upgrade(){
        if(souls<Cost){Tip("升级需要 "+Cost+" 魂灰");return;}
        souls-=Cost;level++;life+=9;Heal(9);Tip("誓阶提升至 "+level+"  ·  生命 +9，伤害 +6%");Sound(5);
    }
    void Interact(){
        Site s=Nearby();
        if(s==null||s.active)return;
        if(s.type==Altar){
            ClaimPledge(s);checkpoint=s.p;route.Remove(s);
            if(!s.done){s.done=true;health=life;flasks=capacity;Tip("已祷告，恢复生命与圣瓶  ·  再按 F 升级");Sound(5);}
            else Upgrade();
            return;
        }
        if(s.done||(!s.ready&&s.combat))return;
        ClaimPledge(s);s.done=true;s.ready=false;route.Remove(s);embers+=s.type==Keep?3:1;
        if(s.type==Chapel){capacity++;flasks=capacity;Tip("圣瓶上限增至 "+capacity+"  ·  已补满");Sound(5);}
        else if(s.type==Forge){forges++;Tip("重铸誓印  ·  本局伤害 +10%");Sound(5);}
        else {
            if(s.type==Keep){life+=15;Heal(15);}
            Offer(s.type);
        }
    }
    void Drink(){
        if(potionCd>0||flasks==0||health>=life)return;
        flasks--;Heal(55);potionCd=.85f;Sound(5);
    }
    void Fall(string cause){
        if(night){
            if(!revive){EndRun(false,cause);return;}
            revive=false;hero=focus;health=life*.65f;Tip("替身圣烛已熄灭  ·  此战无法再次复生");
        }else{
            grave=hero;lost=souls;souls=0;
            if(level>1){level--;life-=9;}
            hero=Outside(checkpoint)?CenterOfStorm:checkpoint;
            health=life;flasks=capacity;Tip("已在庇护地醒来  ·  前往墓标寻回魂灰");
        }
        cam=hero;ResetMoves();inv=2;shots.Clear();fx.Clear();mapOpen=false;
    }
    void StartNight(){
        resting.Clear();
        foreach(var e in mobs)if(e.site!=null)resting.Add(e);
        StartBoss();
    }
    V CameraGoal(){
        if(!night)return hero;
        if(mobs.Count==0)return focus;
        V boss=mobs[0].p;
        V goal=V.Lerp(focus,hero,.28f);
        // Preserve the high crown and the player's feet even at opposite ends of the arena.
        goal.y=Clamp(Min(goal.y,boss.y+165),hero.y-350,hero.y+303);
        goal.x=Clamp(goal.x,hero.x-610,hero.x+610);
        return goal;
    }
    void StartBoss(){
        Open(Page.Run);night=revive=true;mapOpen=false;clock=elapsed=potionCd=0;
        mobs.Clear();shots.Clear();fx.Clear();ResetMoves();
        hero=focus+V.ClampMagnitude(hero-focus,245);cam=focus;
        V entrance=Unit(focus-hero,V.right);
        if(Abs(entrance.y)>.58f)entrance=Unit(new V(.88f,entrance.y*.42f),V.right);
        Spawn(day==3?5+hunt:day+2,focus+entrance*225);
        Tip(day==3?Advice[hunt]:"钟声已至  ·  此战可复生一次");Sound(3);
    }
    void DefeatBoss(){
        embers+=3;souls+=160;shots.Clear();fx.Clear();
        if(day==3){EndRun(true,Quarry[hunt]+"已倒下，灰雨止息。");return;}
        nightWins++;Heal(55);
        if(day==1)Offer(-1,true);
        else {Open(Page.Refuge);Sound(5);}
    }
    void EnterFinal(){
        day=3;focus=V.zero;hero=new V(-182,50);
        if(vow==1){life+=45;capacity++;}
        health=life;flasks=capacity;resting.Clear();StartBoss();
    }
}
