using UnityEngine;
using System.Collections.Generic;
using V = UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk : MonoBehaviour
{
    enum Page { Camp, Run, Choice, Pause, Result, Refuge, Exchange, Table, Plan, Shrine, Shore, Tide, Gems }
    Page page;
    const float Y=.68f, Radius=18000, NightRadius=3000;
    static V mid=new V(640,357);
    static V Proj(V p)=>new V(p.x,p.y*Y);
    static V Dir(float r)=>new V(Cos(r),Sin(r));
    static V Turn(V v)=>new V(-v.y,v.x);
    static float Angle(V v)=>Atan2(v.y,v.x);
    static V Unit(V p,V fallback)=>p.sqrMagnitude<.01f?fallback:p.normalized;
    V hero,cam,face=V.right,dashDir,shakeVec;
    V ScreenPos(V p)=>GroundPoint(p);
    float health,life,inv,bruise,dash,dashCd,dashLink,atkBuf,dashBuf,comboWindow,skillCd,skillBuf,hitStop,shake;
    float clock,elapsed,visual,lockTime,tipTime,attackTime,runTime;
    int day,combo,attack=-1,kills,cleared,embers,bank,earned,nightWins;
    bool night,won,walking,muted;
    string tip="",reason;
    string BossName=>day==1?"断誓者 · 奥德里克":day==2?"空席主教 · 缪勒":Quarry[hunt];
    int[] camp=new int[3];
    string[] campNames={"铁血誓词","远征誓词","施济誓词"};
    string[] campInfo={"生命上限 +12","冲刺冷却 −5%","清剿后额外恢复 4 生命"};
    int Price(int i)=>3+camp[i]*3;
    class Enemy {
        public V p,dir,push;
        public float hp,max,cd,wind,total,rest,flash,stun,r,speed,age,charge;
        public int type,move,seq,mark=-1;
        public Site site;
        public Sentry watch;
        public bool captain,objective,alert,returning,roadGuard,roadElite,emberSpent;
        public float armour,armourMax,weightTime;
        public V weightDir;
        public V home;
        public int reward;
        public float lostSight,shiftTimer,contact;
        public List<V> path=new List<V>();
        public float fracture,wardDelay,weaken,exposed,bound;
        public int fireStacks;
        public float nextHeat,nextTrail;
        public bool leftAsh;
        public int verses;
        public float verseEnd,verseTick;
        public bool versePassed;
        public int facing=1,ward;
        public bool boss=>type>=3;
        public float reach=>boss?(type==5?227:type==6?212:type==4?201:175):100;
        public float width=>boss?62:45;
        public float length=>boss?380:275;
    }
    class Shot {
        public V p,v;
        public bool ally,linked;
        public int weapon=-1,affinity,swing;
        public float life,r,damage;
        public HashSet<Enemy> struck;
        public TideCast tide;
        public bool tideWave;
    }
    class Fx {
        public V p,v,arcEnd;
        public Color color;
        public float life,total,size,halfAngle;
        public int kind;
        public string text;
    }
    List<Enemy> mobs=new List<Enemy>();
    List<Shot> shots=new List<Shot>();
    List<Fx> fx=new List<Fx>();
    HashSet<int> have=new HashSet<int>();
    List<int> order=new List<int>();
    const int RelicSlots=9;
    const int Salvage=90;
    int[] cards=new int[3];
    int pending;
    bool Has(int i)=>have.Contains(i);
    readonly string[] groups={"钢铁","猎影","圣祷"};
    readonly string[] nameOf={
        "裂风之刃","余震","巨人的臂铠","雷痕","处刑仪式","迅捷铭文",
        "灰烬替身","荆棘斗篷","渡鸦之翼","碎镜","红棘契约","断罪步伐",
        "引雷圣骨","圣堂回响","血税","告解","星芒祭","殉道者之赦"};
    readonly string[] desc={
        "第三击与冲刺斩\n射出贯穿敌人的锋芒","第三击命中时\n在目标脚下引发余震","武器射程增加 28%\n对冲刺斩同样生效","每 4 次武器命中\n引发连锁闪电","第三击的伤害\n提高 85%","普通连击速度\n提高 25%",
        "在冲刺起点留下灰影\n爆裂造成范围伤害","冲刺穿过敌人时\n造成 30 点伤害","冲刺冷却缩短 35%","冲刺斩向前释放\n5 道贯穿碎片","冲刺斩每次命中\n恢复 4 点生命","冲刺追击再接重击命中\n返还 0.35 秒冲刺冷却",
        "技能震波击中敌人时\n引发连锁闪电","震波半径增加 35%\n伤害提高 55%","击杀恢复 5 生命\n武器命中首领再回 1","每次武器命中\n主动冷却减少 0.6 秒","释放震波时\n向四周射出 12 道碎片","使用震波时\n重置冲刺并恢复 10 生命"};
    int bladeHits,serial;
    float SkillRadius=>Has(13)?300:222;
    float DashDelay=>(.86f-camp[1]*.043f)*(Has(8)?.65f:1);
    float Pace=>Has(5)?1.25f:1;
    float[] starts={.075f,.068f,.102f,.035f},sweeps={.104f,.115f,.153f,.136f},ends={.255f,.282f,.416f,.30f};
    float[] ranges={145,154,176,188},powers={23,29,48,46},spans={1.25f,1.51f,2.05f,1.84f};
    static readonly float[] boltRanges={375,385,415,355};
    float Range(int n)=>(job==Job.Mage?boltRanges[n]:ranges[n]*(job==Job.Rogue?.78f:job==Job.Hunter?.91f:1))*(Has(2)?1.28f:1);
    // The baked sword uses smoothstep from -arc to +arc (reversed for the backhand).
    float ArcAt(int n,float u)=>Angle(face)+spans[n]*(n==1?-1:1)*(2*Smooth(u)-1);
    float Speed(int n)=>n==3?1:Pace*(job==Job.Rogue?1.23f:job==Job.Mage?.89f:job==Job.Bard?travellers.bardPace:1);
    void Awake(){
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=120;
        InitCheck();
        InitArt();InitProvince();PrepareShore();
        bank=Load("bank");
        for(int i=0;i<3;i++) camp[i]=Load("level"+i);
        muted=Load("mute")==1;
        InitAudio();
    }
    int Load(string k)=>testing?0:PlayerPrefs.GetInt("duye."+k,0);
    void Save(){
        if(testing)return;
        PlayerPrefs.SetInt("duye.bank",bank);
        for(int i=0;i<3;i++)PlayerPrefs.SetInt("duye.level"+i,camp[i]);
        PlayerPrefs.SetInt("duye.mute",muted?1:0);
        PlayerPrefs.SetInt("duye.music",_music);
        PlayerPrefs.SetInt("duye.effects",_effects);
        PlayerPrefs.SetInt("duye.motion",_motion);
        PlayerPrefs.Save();
    }
    void Buy(int i){
        if(camp[i]>=4||bank<Price(i))return;
        bank-=Price(i);camp[i]++;Save();Sound(5);
    }
    void Open(Page p){
        if(p!=Page.Run)_idleSpan=0;
        if(p==Page.Camp)homeFocus=0;
        if(p==Page.Pause)helpTab=_mixTab=false;
        page=p;lockTime=.18f;atkBuf=dashBuf=skillBuf=artBuf=0;
        blockMouse=Input.GetMouseButton(0);
    }
    void Tip(string s){tip=s;tipTime=2.4f;}
    void NewRun(){
        ResetPath();
        BeginGems();
        ResetTides();have.Clear();order.Clear();SyncBuild();day=1;nightWins=bladeHits=serial=kills=cleared=embers=0;
        runTime=0;energy=50;quality=element=0;life=health=100+camp[0]*12;
        // Avoid loading the attack and skill sheets on the first swing.
        if(job!=Job.Knight){
            CompanySheet(Costume(job)+1);CompanySheet(Costume(job)+2);
            if(job==Job.Mage||job==Job.Hunter)CompanySheet(Companions);
        }
        invalidBeach=false;BeginPilgrimage();
    }
    void ResetMoves(){
        shockCount=shockSeed=0;
        ClearStyle();
        ClearFireMotion();
        ResetStones();
        ClearTideMotion();ResetKnight();ClearRoles();attack=-1;combo=0;dash=dashCd=dashLink=atkBuf=dashBuf=comboWindow=skillCd=skillBuf=hitStop=shake=bruise=0;
        shakeVec=V.zero;walking=false;inv=1;
        gait=cast=recoil=ghostTimer=notice=0;heading=1;depthFacing=0;pursued=false;lastSword=-1;dashLanded=false;
    }
    Enemy Spawn(int type,V pos,Site home=null){
        float hp=new float[]{74,64,114,21100,45800,81300,85400,75400}[type]*(day==2&&type<3?1.55f:1);
        var e=new Enemy{type=type,p=pos,dir=Unit(hero-pos,V.left),site=home,hp=hp,max=hp,
            cd=.52f+.12f*(mobs.Count%4),speed=new float[]{118,88,104,125,138,158,130,154}[type],
            r=type>=3?40:type==2?24:18};
        e.facing=e.dir.x<0?-1:1;
        e.ward=type==6?6:0;
        mobs.Add(e);if(e.boss)Ring(pos,Red,56,.34f);return e;
    }
    // An exhausted deck still gives a useful choice. No duplicate relics or empty rolls.
    void Offer(int type,bool afterBoss=false){
        _pathOffer=false;_pathPicked=-1;
        dawn=afterBoss;
        var pool=new List<int>();
        for(int i=0;i<nameOf.Length;i++)if(!Has(i))pool.Add(i);
        for(int i=0;i<3;i++){
            if(pool.Count==0){cards[i]=-1-i;continue;}
            var theme=pool.FindAll(x=>x/6==type);
            var src=i<2&&theme.Count>0?theme:pool;
            cards[i]=src[Random.Range(0,src.Count)];pool.Remove(cards[i]);
        }
        Open(Page.Choice);Sound(5);
    }
    bool dawn,blockMouse;
    void Pick(int i){
        if(page!=Page.Choice||i<0||i>=3)return;
        _pathPicked=i;
        int id=cards[i];
        if(id>=0&&order.Count>=RelicSlots){pending=id;Open(Page.Exchange);return;}
        if(id>=0){int sockets=LinkCount;have.Add(id);order.Add(id);OnNewSocket(sockets);}
        else if(id==-1){life+=8;Heal(8);}
        else if(id==-2)souls+=100;
        else Heal(40);
        ResumeJourney("获得「"+CardName(id)+"」");
    }
    void Exchange(int slot){
        if(page!=Page.Exchange)return;
        if(slot<0){souls+=Salvage;ResumeJourney("圣物分解  ·  魂灰 +"+Salvage);return;}
        have.Remove(order[slot]);order[slot]=pending;have.Add(pending);
        ResumeJourney("已装备「"+nameOf[pending]+"」");
    }
    void ResumeJourney(string message){
        Cue(BellCue.Choose);
        message=ConfirmNode(message);
        RewardNotice(message);
        SyncBuild();
        if(dawn){dawn=false;day++;StartDay();Tip(message);}
        else {Open(Page.Run);inv=Max(.65f,inv);navRefresh=0;Guide(0);Tip(message);}
    }
    void EndRun(bool win,string cause){
        won=win;reason=cause;earned=embers+(win?5:0);
        bank+=earned;Save();mapOpen=false;Open(Page.Result);EnterScore(Score.Silent);Cue(win?BellCue.Choose:BellCue.Fall);
    }
    void Update(){
        float dt=Min(Time.unscaledDeltaTime,.043f);visual+=dt;lockTime-=dt;
        if(testing){CheckFrame();return;}
        if(!Input.GetMouseButton(0))blockMouse=false;
        bool enter=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        bool map=Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Tab);
        if(Input.GetKeyDown(KeyCode.F1))ToggleMute();
        if(lockTime<=0){
            if(GemKeys(enter,esc))return;
            if(page==Page.Pause&&Input.GetKeyDown(KeyCode.Tab)){
                if(_mixTab)_mixTab=false;else if(helpTab){helpTab=false;_mixTab=true;}else helpTab=true;
                return;
            }
            if(page==Page.Run&&!night&&(map||(esc&&mapOpen))){
                mapOpen=!mapOpen;blockMouse=true;return;
            }
            if(esc){
                if(page==Page.Tide)Open(Page.Run);
                else if(page==Page.Exchange)Open(Page.Choice);
                else if(page==Page.Pause)Open(Page.Run);else if(page==Page.Run)Open(Page.Pause);
                else if(AtMenu)MenuBack();
                return;
            }
            if(Input.GetMouseButtonDown(0)&&Click(MousePoint()))return;
            if(AtMenu){MenuInput(enter,map);return;}
            if(page==Page.Refuge){
                if(enter)EnterFinal();
                else if(Input.GetKeyDown(KeyCode.F))Upgrade();
                else for(int i=0;i<3;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))vow=i;
                return;
            }
            if(page==Page.Result){
                if(Input.GetKeyDown(KeyCode.R))EnterTable();
                else if(enter)Open(Page.Camp);
                return;
            }
            if(page==Page.Exchange){
                if(Input.GetKeyDown(KeyCode.F))Exchange(-1);
                else for(int i=0;i<RelicSlots;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i)){Exchange(i);break;}
                return;
            }
            if(page==Page.Tide){
                for(int i=0;i<3;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i)){TakeTide(i);break;}
                return;
            }
            if(page==Page.Choice)for(int i=0;i<3;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i)){Pick(i);return;}
        }
        if(page!=Page.Run)return;
        V mv=new V((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.S)?1:0)-(Input.GetKey(KeyCode.W)?1:0));
        V mouse=MousePoint()-HeroScreen;
        bool j=Input.GetKey(KeyCode.J);
        if(j||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.K))_usesMouse=false;
        else if(!mapOpen&&(!blockMouse&&Input.GetMouseButton(0)||Input.GetMouseButtonDown(1)))_usesMouse=true;
        if(!mapOpen&&job==Job.Mage&&Input.GetKeyDown(KeyCode.Z)){
            element=(element+1)%3;Proc(elements[element]+"  ·  "+summons[element]);
        }
        if(Input.GetKeyDown(KeyCode.E))Drink();
        if(!night&&!mapOpen&&Input.GetKeyDown(KeyCode.F)){Interact();if(page!=Page.Run)return;}
        V cursor=CursorVector(mouse);
        bool keyboardHook=Input.GetKeyDown(KeyCode.L);
        hoverHook=job==Job.Knight&&!mapOpen&&!legacyPulse&&!onBridge&&skillCd<=0&&action==KnightAction.Free
            ?HookUnderCursor(mouse+HeroScreen):null;
        if(!mapOpen&&!onBridge&&job!=Job.Knight){
            var target=HookUnderCursor(mouse+HeroScreen);
            if(target!=null)cursor=target.p-hero;
        }
        V aim=j?AutoAim(mv):Unit(cursor,face);
        if(hoverHook!=null&&!keyboardHook)cursor=hoverHook.p-hero;
        Tick(dt,mv.normalized,aim,j||(!blockMouse&&!mapOpen&&Input.GetMouseButton(0)),
            Input.GetKeyDown(KeyCode.Space)||(!mapOpen&&Input.GetMouseButtonDown(1))||Input.GetKeyDown(KeyCode.K),
            !mapOpen&&(Input.GetKeyDown(KeyCode.Q)||keyboardHook),
            !mapOpen&&Input.GetKeyDown(KeyCode.R),Input.GetKey(KeyCode.R),
            keyboardHook?-1:cursor.magnitude,keyboardHook?Unit(mv,face):Unit(cursor,face));
    }
    V AutoAim(V mv){
        V f=Unit(mv,face);float best=job==Job.Mage?420:330;
        foreach(var e in mobs){V d=e.p-hero;if(d.sqrMagnitude<best*best&&e.hp>0&&CanHit(e)){best=d.magnitude;f=Unit(d,f);}}
        return f;
    }
    void Tick(float dt,V mv,V aim,bool cut,bool evade,bool skill,bool art=false,bool held=false,float pointerRange=-1,V hookDirection=default){
        if(skill){
            skillBuf=.28f;
            hookAim=Unit(hookDirection,aim);
            hookRange=pointerRange;
        }
        if(art){
            artBuf=.28f;
            artAim=Unit(hookDirection,aim);artRange=pointerRange;
        }
        artHeld=held;
        if(cut)atkBuf=.18f;
        // A very fast second tap must survive the rest of the outward animation.
        if(evade)dashBuf=_hotDash&&!_comingBack&&Learned(PathNode.Step)?Max(.15f,dash+.055f):.15f;
        if(hitStop>0){hitStop-=dt;return;}
        StepEchoes(dt);
        elapsed+=dt;runTime+=dt;tipTime-=dt;
        inv-=dt;bruise-=dt;dashCd-=dt;dashLink-=dt;skillCd-=dt;comboWindow-=dt;
        shake=Max(0,shake-dt*37);shakeVec=Random.insideUnitCircle*shake*(_motion==2?1:_motion==1?.30f:0);
        for(int i=fx.Count-1;i>=0;i--){var f=fx[i];f.life-=dt;f.p+=f.v*dt;if(f.life<=0)fx.RemoveAt(i);}
        potionCd-=dt;notice-=dt;cast-=dt;recoil-=dt;ghostTimer-=dt;
        if(!night&&AdvanceDay(dt))return;
        if(!_training&&(hero-CenterOfStorm).magnitude>Safe){
            health-=dt*(night?21:7);bruise=.06f;
            if(health<=0){Fall("葬身灰雨");return;}
        }
        V lastPosition=hero;
        MoveHero(dt,mv,aim,skillBuf>0);
        if(job!=Job.Knight)StepRoleEffects(dt);
        skillBuf-=dt;artBuf-=dt;dashBuf-=dt;atkBuf-=dt;
        ScrollCamera(dt,V.ClampMagnitude((hero-lastPosition)/Max(.001f,dt*TravelSpeed),1));
        foreach(var e in mobs){
            if(e.hp<=0)continue;
            if(_training){PracticeDummy(e,dt);continue;}
            if(e.boss)EnemyAI(e,dt);
            else{
                if(!e.alert&&!e.returning&&e.watch.inspect<=0&&(e.home-hero).sqrMagnitude>1600*1600)continue;
                V before=e.p;
                EnemyAI(e,dt);
                float distance=(e.p-before).magnitude;
                e.watch.moving=distance>.001f;
                e.watch.motion=e.p-before;
                e.watch.steps=Repeat(e.watch.steps+distance/64f,2);
            }
        }
        Projectiles(dt);
        StepStones(dt);
        StepFire(dt);
        StepStyle(dt);
        StepTides(dt);
        if(_training){PracticeTick();return;}
        if(health<=0){Fall(night?"死于"+BossName+"之手":"倒在灰钟领");return;}
        for(int i=mobs.Count-1;i>=0;i--){
            var e=mobs[i];if(e.hp>0)continue;
            mobs.RemoveAt(i);kills++;Burst(e.p,Gold,16,220);if(Has(14)){RelicUsed(14);Heal(5);}
            if(e.boss){if(testing)Debug.Log("NIGHT duration "+day+" "+elapsed+" hp="+health+" level="+level);DefeatBoss();return;}
            souls+=e.reward;
            if(e.objective&&e.site!=null)e.site.left--;
        }
        if(!night){CheckSites();Guide(dt);ObserveBell(dt,mv);}
        GuideCombat(dt);
    }
}
