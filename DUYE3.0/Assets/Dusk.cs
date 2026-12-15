using UnityEngine;
using System.Collections.Generic;
using V = UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk : MonoBehaviour
{
    enum Page { Camp, Run, Choice, Pause, Result }
    Page page;
    const float Y=.68f, Radius=1060, NightRadius=370;
    static V mid=new V(640,357);
    static V Proj(V p)=>new V(p.x,p.y*Y);
    static V Dir(float r)=>new V(Cos(r),Sin(r));
    static V Turn(V v)=>new V(-v.y,v.x);
    static float Angle(V v)=>Atan2(v.y,v.x);
    static V Unit(V p,V fallback)=>p.sqrMagnitude<.01f?fallback:p.normalized;
    V hero,cam,face=V.right,dashDir,shakeVec;
    V ScreenPos(V p)=>mid+Proj(p-cam)+shakeVec;
    float health,life,inv,bruise,dash,dashCd,dashLink,atkBuf,dashBuf,comboWindow,skillCd,skillBuf,hitStop,shake;
    float clock,elapsed,visual,lockTime,tipTime,step,attackTime,runTime;
    int day,combo,attack=-1,kills,cleared,embers,bank,earned,nightWins;
    bool night,won,walking,muted;
    string tip="",reason;
    float TimeLimit=>day==1?49:55;
    float Safe=>night?NightRadius:Lerp(Radius+40,NightRadius,Clamp01(1.5f-clock/TimeLimit*1.5f));
    string BossName=>day==1?"赤面 · 守渡人":"蚀月 · 千灯王";
    int[] camp=new int[3];
    string[] campNames={"长生","疾行","归元"};
    string[] campInfo={"生命上限 +12","冲刺冷却 −5%","清除据点多回 4 血"};
    int Price(int i)=>3+camp[i]*3;
    class Site {
        public V p;
        public int type;
        public bool active,done;
    }
    class Enemy {
        public V p,dir,push;
        public float hp,max,cd,wind,total,rest,flash,stun,r,speed,age,charge;
        public int type,move,seq,mark=-1;
        public Site site;
        public bool boss=>type>=3;
        public float reach=>boss?(type==4?201:175):100;
        public float width=>boss?62:45;
        public float length=>boss?380:275;
    }
    class Shot {
        public V p,v;
        public bool ally;
        public float life,r,damage;
        public HashSet<Enemy> struck;
    }
    class Fx {
        public V p,v;
        public Color color;
        public float life,total,size;
        public int kind;
        public string text;
    }
    List<Site> sites=new List<Site>();
    List<Enemy> mobs=new List<Enemy>();
    List<Shot> shots=new List<Shot>();
    List<Fx> fx=new List<Fx>();
    HashSet<int> have=new HashSet<int>();
    List<int> order=new List<int>();
    int[] cards=new int[3];
    bool Has(int i)=>have.Contains(i);
    readonly string[] groups={"刀术","身法","灵印"};
    readonly string[] nameOf={
        "破浪","回锋","断潮","惊蛰","连山","追月",
        "留影","穿云","飞燕","掠火","借势","回雪",
        "雷引","震岳","汲魂","鸣雷","灯花","潮生"};
    readonly string[] desc={
        "第三刀与冲刺斩\n向前发出穿透剑气","第三刀命中时\n在敌人脚下再斩一圈","所有刀招范围 +28%\n包括冲刺斩","每第 4 次刀击命中\n引发连锁闪电","第三刀伤害 +85%\n冲击更强","普攻速度 +25%\n加快整套连击",
        "冲刺起点留下残影\n爆开造成范围伤害","冲刺穿过敌人时\n造成 30 点伤害","冲刺冷却缩短 35%\n更频繁地闪避","冲刺斩释放 5 道\n扇形穿透剑气","冲刺斩命中时\n回复 4 点生命","冲刺斩命中后\n下一刀直接打出第三刀",
        "灵爆命中敌人时\n引发连锁闪电","灵爆半径 +35%\n伤害提高 55%","击败敌人恢复 5 血\n首领战每刀回 1 血","每次刀击命中\n灵爆冷却减少 0.6 秒","灵爆同时放出\n12 道穿透剑气","每次释放灵爆\n重置冲刺并恢复 10 血"};
    int bladeHits,serial;
    float SkillRadius=>Has(13)?300:222;
    float DashDelay=>(.86f-camp[1]*.043f)*(Has(8)?.65f:1);
    float Pace=>Has(5)?1.25f:1;
    float[] starts={.042f,.055f,.102f,.025f},sweeps={.104f,.115f,.153f,.136f},ends={.255f,.282f,.416f,.30f};
    float[] ranges={145,154,176,188},powers={23,29,48,46},spans={1.25f,1.51f,2.05f,1.84f};
    float Range(int n)=>ranges[n]*(Has(2)?1.28f:1);
    float ArcAt(int n,float u)=>Angle(face)+spans[n]*(n==1?1:-1)*(1-2*u);
    float Speed(int n)=>n==3?1:Pace;
    void Awake(){
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=120;
        InitCheck();
        InitArt();
        InitAudio();
        bank=Load("bank");
        for(int i=0;i<3;i++) camp[i]=Load("level"+i);
        muted=Load("mute")==1;
    }
    int Load(string k)=>testing?0:PlayerPrefs.GetInt("duye."+k,0);
    void Save(){
        if(testing)return;
        PlayerPrefs.SetInt("duye.bank",bank);
        for(int i=0;i<3;i++)PlayerPrefs.SetInt("duye.level"+i,camp[i]);
        PlayerPrefs.SetInt("duye.mute",muted?1:0);
        PlayerPrefs.Save();
    }
    void Buy(int i){
        if(camp[i]>=4||bank<Price(i))return;
        bank-=Price(i);camp[i]++;Save();Sound(5);
    }
    void Open(Page p){page=p;lockTime=.18f;}
    void Tip(string s){tip=s;tipTime=2.4f;}
    void NewRun(){
        have.Clear();order.Clear();day=1;nightWins=bladeHits=serial=kills=cleared=embers=0;
        runTime=step=0;life=health=100+camp[0]*12;
        StartDay();
    }
    void ResetMoves(){
        attack=-1;combo=0;dash=dashCd=dashLink=atkBuf=dashBuf=comboWindow=skillCd=skillBuf=hitStop=shake=bruise=0;
        shakeVec=V.zero;walking=false;inv=1;
    }
    void StartDay(){
        Open(Page.Run);dawn=false;ResetMoves();hero=cam=V.zero;face=V.right;
        sites.Clear();mobs.Clear();shots.Clear();fx.Clear();
        night=false;clock=TimeLimit;elapsed=0;
        float theta=day==1?0:.44f;
        for(int i=0;i<6;i++)sites.Add(new Site{p=Dir(theta+i*PI/3)*(i%2==0?405:785),type=(i+day-1)%3});
        Tip(day==1?"靠近光柱，击败守军，三选一强化":"第二日   /   保留已有强化，准备迎战千灯王");
        Sound(5);
    }
    Enemy Spawn(int type,V pos,Site home=null){
        float hp=new float[]{74,64,114,1340,2940}[type]*(day==2&&type<3?1.59f:1);
        var e=new Enemy{type=type,p=pos,dir=Unit(hero-pos,V.left),site=home,hp=hp,max=hp,
            cd=.52f+.12f*(mobs.Count%4),speed=new float[]{118,88,104,116,145}[type],
            r=type>=3?37:type==2?24:18};
        mobs.Add(e);Ring(pos,Red,56,.34f);return e;
    }
    void StartNight(){
        night=true;clock=0;elapsed=0;
        mobs.Clear();shots.Clear();fx.Clear();ResetMoves();
        hero=V.ClampMagnitude(hero,235);
        cam=V.zero;
        Spawn(day+2,-Unit(hero,V.down)*202);
        Tip("入夜   /   "+BossName);Sound(3);
    }
    void Offer(int type){
        var pool=new List<int>();
        for(int i=0;i<18;i++)if(!Has(i))pool.Add(i);
        for(int i=0;i<3;i++){
            var theme=pool.FindAll(x=>x/6==type);
            var src=i<2&&theme.Count>0?theme:pool;
            cards[i]=src[Random.Range(0,src.Count)];pool.Remove(cards[i]);
        }
        Open(Page.Choice);Sound(5);
    }
    bool dawn;
    void Pick(int i){
        int id=cards[i];have.Add(id);order.Add(id);
        if(dawn){day++;StartDay();dawn=false;}
        else {Open(Page.Run);inv=Max(.65f,inv);Tip("获得「"+nameOf[id]+"」");Sound(5);}
        atkBuf=dashBuf=0;
    }
    void EndRun(bool win,string cause){
        won=win;reason=cause;earned=embers+(win?5:0);
        bank+=earned;Save();Open(Page.Result);Sound(win?5:3);
    }
    void Update(){
        float dt=Min(Time.unscaledDeltaTime,.043f);visual+=dt;lockTime-=dt;
        if(testing){CheckFrame();return;}
        if(Input.GetKeyDown(KeyCode.M)){muted=!muted;Save();}
        if(lockTime<=0){
            if(Input.GetKeyDown(KeyCode.Escape)){
                if(page==Page.Pause)Open(Page.Run);else if(page==Page.Run)Open(Page.Pause);
                return;
            }
            if(Input.GetMouseButtonDown(0)&&Click(MousePoint()))return;
            if(page==Page.Camp&&Input.GetKeyDown(KeyCode.Return)){NewRun();return;}
            if(page==Page.Result){
                if(Input.GetKeyDown(KeyCode.R))NewRun();
                else if(Input.GetKeyDown(KeyCode.Return))Open(Page.Camp);
                return;
            }
            if(page==Page.Choice)for(int i=0;i<3;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){Pick(i);return;}
        }
        if(page!=Page.Run)return;
        V mv=new V((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.S)?1:0)-(Input.GetKey(KeyCode.W)?1:0));
        V mouse=MousePoint()-ScreenPos(hero);mouse.y/=Y;
        bool j=Input.GetKey(KeyCode.J);
        if(!night&&hero.magnitude<112&&elapsed>3&&Input.GetKeyDown(KeyCode.E)){StartNight();return;}
        Tick(dt,mv.normalized,j?AutoAim(mv):Unit(mouse,face),j||Input.GetMouseButton(0),
            Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(1)||Input.GetKeyDown(KeyCode.K),
            Input.GetKeyDown(KeyCode.Q)||Input.GetKeyDown(KeyCode.L));
    }
    V AutoAim(V mv){
        V f=Unit(mv,face);float best=330;
        foreach(var e in mobs){V d=e.p-hero;if(d.magnitude<best&&e.hp>0){best=d.magnitude;f=Unit(d,f);}}
        return f;
    }
    void Tick(float dt,V mv,V aim,bool cut,bool evade,bool skill){
        if(skill)skillBuf=.17f;
        if(cut)atkBuf=.16f;
        if(evade)dashBuf=.15f;
        if(hitStop>0){hitStop-=dt;return;}
        elapsed+=dt;runTime+=dt;tipTime-=dt;
        inv-=dt;bruise-=dt;dashCd-=dt;dashLink-=dt;skillCd-=dt;comboWindow-=dt;
        shake=Max(0,shake-dt*37);shakeVec=Random.insideUnitCircle*shake;
        for(int i=fx.Count-1;i>=0;i--){var f=fx[i];f.life-=dt;f.p+=f.v*dt;if(f.life<=0)fx.RemoveAt(i);}
        if(!night){
            if(clock>6&&sites.TrueForAll(s=>s.done)){clock=6;Tip("据点已清   /   返回中央灯阵");}
            clock-=dt;
            if(clock<=0){StartNight();return;}
            foreach(var s in sites)if(!s.active&&(hero-s.p).magnitude<216){
                s.active=true;
                for(int i=0;i<3+day;i++)Spawn(i==1?1:i==3||i==4?2:0,s.p+Dir(1.3f+i*2.4f)*118,s);
            }
        }
        if(hero.magnitude>Safe){health-=dt*(night?21:10);bruise=.06f;if(health<=0){EndRun(false,"迷失在夜雾中");return;}}
        MoveHero(dt,mv,aim,skillBuf>0);
        skillBuf-=dt;
        dashBuf-=dt;atkBuf-=dt;
        cam=V.Lerp(cam,night?hero*.22f:hero,1-Exp(-10*dt));
        foreach(var e in mobs)if(e.hp>0)EnemyAI(e,dt);
        Projectiles(dt);
        if(health<=0){EndRun(false,night?"倒在"+BossName+"面前":"倒在渡口守军手中");return;}
        for(int i=mobs.Count-1;i>=0;i--){
            var e=mobs[i];if(e.hp>0)continue;
            mobs.RemoveAt(i);kills++;Burst(e.p,Gold,16,220);if(Has(14))Heal(5);
            if(e.boss){
                nightWins++;embers+=3;
                if(day==2){EndRun(true,"两夜已渡，灯火长明");return;}
                dawn=true;Heal(55);Offer(-1);return;
            }
        }
        foreach(var s in sites)if(!night&&s.active&&!s.done&&!mobs.Exists(e=>e.site==s)){
            cleared++;embers++;s.done=true;Heal(11+camp[2]*4);dawn=false;Offer(s.type);return;
        }
    }
}
