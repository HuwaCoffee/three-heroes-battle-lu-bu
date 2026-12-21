using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // This is a drill, never a fourth contract. It uses the court floor, normal inputs,
    // real collision and skill timers. No clock, map, reward, death or settlement code.
    bool _training,_solo,_firstLook,_previewPair;
    Page _practiceBack;
    float _practiceDamage,_recentDamage;
    readonly Queue<(float time,float amount)> _recentHits=new Queue<(float,float)>();

    void EnterPractice(){
        if(page!=Page.Camp&&page!=Page.Table)return;
        _practiceBack=page;_solo=false;
        SetupPractice();
        EditGems();
        _firstLook=true;
    }
    void SetupPractice(){
        NewRun();
        _training=true;
        day=3;night=true;vow=1;focus=V.zero;
        sites.Clear();resting.Clear();
        ResetPractice();
    }
    void ResetPractice(){
        if(!_training)return;
        _practiceDamage=_recentDamage=_stoneHarm=elapsed=runTime=0;
        _fireDamage=0;_fireTurns=_firePeak=_fireBursts=0;
        _styleDamage=_styleCasts=0;
        _recentHits.Clear();_stoneCasts=0;
        mobs.Clear();shots.Clear();fx.Clear();ResetMoves();
        tipTime=notice=0;energy=100;health=Round(life*.6f);
        bool hook=_pattern.binding==Binding.Technique&&job==Job.Knight&&!legacyPulse;
        hero=new V(hook?-294:-168,120);face=V.right;
        var post=new Watch();
        void PlaceDummy(int type,float x,float y){
            var e=Spawn(type,Stand(new V(x,y)));
            e.home=e.p;e.hp=e.max=3000;
            PostGuard(e,post,V.left,V.zero);
            e.alert=true;
        }
        PlaceDummy(2,-43,120);
        if(!_solo){
            PlaceDummy(0,92,-28);PlaceDummy(0,127,241);
            PlaceDummy(1,288,108);PlaceDummy(1,365,-45);
        }
        SnapCamera();Open(Page.Run);
    }
    void LeavePractice(bool depart){
        if(!_training)return;
        _training=_firstLook=_previewPair=false;
        _recentHits.Clear();mobs.Clear();shots.Clear();fx.Clear();ResetMoves();
        night=false;
        if(depart||_practiceBack==Page.Table)EnterTable();else Open(Page.Camp);
    }
    void RecordPracticeHit(float amount){
        _practiceDamage+=amount;_recentDamage+=amount;
        _recentHits.Enqueue((runTime,amount));
    }
    void PracticeTick(){
        while(_recentHits.Count!=0&&runTime-_recentHits.Peek().time>=5)
            _recentDamage-=_recentHits.Dequeue().amount;
        foreach(var e in mobs)if(e.hp<=0){
            e.hp=e.max;e.leftAsh=false;e.fireStacks=0;ClearVerse(e);Ring(e.p,Gold,60,.24f);
        }
    }
    void PracticeDummy(Enemy e,float dt){
        e.age+=dt;e.flash-=dt;e.stun-=dt;e.bound-=dt;e.exposed-=dt;e.fracture-=dt;e.weaken-=dt;
        e.push=V.zero;e.watch.callout=0;
        if(Concert&&e!=tethered&&CanHit(e)){
            V pull=hero-e.p;
            if(pull.magnitude>105&&pull.magnitude<=315)e.p=Slide(e.p,pull.normalized*(192*dt));
        }
    }
    void PracticePreset(int index){
        if(index==3){PreviewFire();return;}
        if(index==4){PreviewStyle();return;}
        ResetPath();
        _pattern=Recipe((Stone)index);
        _remembered[(int)job]=_pattern;
        ResetPractice();Sound(5);
    }
    void NextPracticeRole(){
        bool keepFire=Burning,keepStyle=NativePath;
        job=(Job)(((int)job+1)%roles.Length);
        SetupPractice();
        if(keepFire)PreviewFire();
        if(keepStyle)PreviewStyle();
    }
    void PreviewPair(){
        _previewPair=!_previewPair;ResetPractice();
    }
    static readonly Rect trialPair=new Rect(24,638,231,58);
    static readonly Rect trialSwap=new Rect(36,70,126,33),trialSize=new Rect(170,70,136,33),
        trialReset=new Rect(943,31,119,64),trialDepart=new Rect(1074,31,167,64);
    static Rect QuickPattern(int index)=>new Rect(193+181*index,124,172,39);
    bool TrialClick(V point){
        if(trialSwap.Contains(point))NextPracticeRole();
        else if(trialSize.Contains(point)){_solo=!_solo;ResetPractice();}
        else if(trialReset.Contains(point))ResetPractice();
        else if(trialPair.Contains(point))PreviewPair();
        else if(trialDepart.Contains(point))LeavePractice(true);
        else {
            for(int i=0;i<5;i++)if(QuickPattern(i).Contains(point)){PracticePreset(i);return true;}
            return false;
        }
        return true;
    }
    void PracticeUI(){
        Color c=StoneTone(_pattern.stone);
        BandUI(23,19,296,94,Gold,.91f);
        Txt(39,25,264,40,"试炼庭    /    "+RoleName,21,Ivory,false,true);
        WorkshopKey(trialSwap,"C   换角色",false,Gold);
        WorkshopKey(trialSize,_solo?"Tab   换群靶":"Tab   换单靶",false,Gold);
        BandUI(334,19,581,94,c,.90f);
        void Metric(int index,string label,string value,Color tint){
            float x=336+index*144;
            if(index>0)Fill(x,35,1,60,A(Gold,.24f));
            Txt(x,28,144,26,label,15,Steel,true);
            Txt(x,56,144,43,value,24,tint,true);
        }
        Metric(0,"总伤害",RoundToInt(_practiceDamage).ToString(),Ivory);
        Metric(1,"近 5 秒均伤",RoundToInt(Max(0,_recentDamage)/5).ToString()+"/秒",Ivory);
        if(NativePath){
            Metric(2,"流派伤害",RoundToInt(_styleDamage).ToString(),PathTint);
            Metric(3,StyleAction,_styleCasts+" 次",PathTint);
        }else if(Burning){
            Metric(2,"焚影伤害",RoundToInt(_fireDamage).ToString(),FlameGold);
            Metric(3,"折返",_fireTurns+" 次",FlameGold);
        }else{
            Metric(2,"宝石伤害",RoundToInt(_stoneHarm).ToString(),c);
            Metric(3,"宝石触发",_stoneCasts+" 次",c);
        }
        BandUI(931,19,323,94,Gold,.9f);
        WorkshopKey(trialReset,"T  重置",false,Gold);
        WorkshopKey(trialDepart,"Enter  去圆桌",true,Gold);
        for(int i=0;i<3;i++){
            var r=QuickPattern(i);Color tone=StoneTone((Stone)i);
            bool selected=!OnPath&&_pattern.Matches(Recipe((Stone)i));
            WorkshopKey(r,(i+1)+"    "+RecipeNames[i],selected,tone);
        }
        string hint=_pattern.off?"宝石停用中    ·    G 重新镶嵌":_pattern.binding switch{
            Binding.Step=>"向靶群按空格冲刺，落地触发    ·    按住 J 接追击",
            Binding.Technique=>job==Job.Knight&&!legacyPulse?"按 L 向前出钩，或用 Q 瞄准远靶    ·    收链后按住 J":"向靶群使用 Q "+SkillName+"    ·    触发强化宝石",
            _=>"按住 J 自动连击，第三击触发    ·    空格接 J 也可触发"
        };
        WorkshopKey(QuickPattern(3),"4    焚影折返",Burning,FlameGold);
        WorkshopKey(QuickPattern(4),"5    "+Styles[(int)job],NativePath,StyleInk[(int)job]);
        if(Burning)hint="向靶群连按两次空格，穿敌折返    ·    按住 J 接追击、重击收环";
        if(NativePath)hint=Cues[(int)job];
        BandUI(307,534,666,63,OnPath?PathTint:c,.91f);
        Txt(311,536,658,28,hint,17,Ivory,true);
        Txt(311,566,658,25,OnPath?PathList()+"   /   Esc 离开":"1–5  快速试招      G  自由镶嵌      Esc  离开试炼      ·      不结算奖励",15,Gold,true);
        FieldBar();
    }
    void PracticeBar(){
        var r=trialPair;int group=(int)_pattern.binding;
        Color c=Accent(group);
        BandUI(r.x,r.y,r.width,r.height,c);
        if(r.Contains(MousePoint())||_previewPair)Fill(r.x,r.y,r.width,r.height,A(c,.13f));
        string text=_previewPair?"F   "+groups[group]+"共鸣 +"+Percent(gemLinks.pairPower-1):"F   模拟"+groups[group]+"共鸣";
        Txt(r.x,r.y+2,r.width,28,text,16,c,true);
        string state=job==Job.Mage?RoleStatus()+"  Z 换元素":"能量 "+energy;
        Txt(r.x+5,r.y+29,r.width-10,24,"生命 "+CeilToInt(health)+"    "+state,14,Steel,true);
    }
}
