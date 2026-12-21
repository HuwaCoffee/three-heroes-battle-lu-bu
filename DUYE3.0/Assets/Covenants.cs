using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    // Hunt order is also the final boss atlas order (types 5, 6, 7).
    int hunt;
    bool firstVisit;
    const int Bounty=120;
    static readonly string[] Quarry={"无冕的敲钟人","铁棺公爵","溺海女王"};
    static readonly int[] Counter={1,0,2};
    static readonly string[] Advice={
        "半血后贴近首领避开外环，猎影四件可打断。",
        "第三击削盾 3 格。盾碎后趁他失衡追击。",
        "她会移形并释放弹幕，圣祷两件可贴身按 Q 清弹。"};
    string TonightLine=>"今夜对手    "+BossName+(day==1?"    ·    侧闪冲锋":"    ·    躲开弹幕");
    static readonly string[] FinalPlan={
        "猎影四件，冲刺斩打断外环","钢铁四件，第三击击破铁棺","圣祷四件，清弹后反击"};
    string ContractLine=>"终战准备    "+Quarry[hunt]+"    ·    "+FinalPlan[hunt];
    static readonly string[] Routes={
        "鸦巢   /   猎影 4 件，冲刺斩打断外环钟声",
        "铁卫营   /   钢铁 4 件，第三击直接击碎铁棺",
        "隐修院   /   圣祷 4 件，清除的弹幕化为反击"};
    static readonly string[] Signs={"裂甲","追猎","净界"};
    static readonly string[] Gifts={
        "第三击标记敌人，3 秒内受伤提高 25%",
        "冲刺斩命中后缩短冲刺冷却，伤害 +35%",
        "震波清弹，贴身可原地放"};
    static readonly string[] Masters={"第三击增伤 40%，粉碎铁棺","冲刺斩打断外环，命中追加追击","净化的弹幕化作反击碎片"};
    bool Master(int g)=>school[g]>=4;
    static readonly string[] Links={"断翼","流火","圣裁"};
    static readonly string[] LinkedEffect={"冲刺斩也能施加裂甲","冲刺落地引发小型震波","震波引爆裂甲，额外造成 110 伤害"};
    int CounterType=>Counter[hunt];
    int[] school=new int[3];
    bool HasPair(int i)=>school[i]>=2;
    bool Joined(int i)=>HasPair(i)&&HasPair((i+1)%3);
    float notice;
    string proc="";
    void SyncBuild(){
        System.Array.Clear(school,0,3);
        foreach(int id in order)school[id/6]++;
    }
    string PreviewGift(int id){
        if(id<0)return "";
        int g=id/6;
        if(school[g]>=4)return groups[g]+"专精已激活";
        if(school[g]==3)return "可激活"+groups[g]+"专精";
        if(school[g]==2)return groups[g]+"  3 / 4  ·  专精";
        if(school[g]==0)return groups[g]+"  1 / 2  ·  "+Signs[g];
        for(int i=0;i<3;i++){
            int j=(i+1)%3;
            if((g==i&&HasPair(j))||(g==j&&HasPair(i)))return "可激活 "+Signs[g]+" + "+Links[i];
        }
        return "可激活 "+Signs[g];
    }
    void Proc(string text){
        proc=text;notice=.86f;
    }
    void OnBlade(Enemy target,int a){
        if((a==2&&HasPair(0))||(a==3&&Joined(0))){
            if(target.fracture<=0)Proc(a==3?"断翼  ·  裂甲":"裂甲");
            target.fracture=3;
        }
        if(a==3&&HasPair(1)&&!pursued){
            dashCd=Max(0,dashCd-.24f);pursued=true;
            Proc("追猎  ·  冲刺加速");
            if(Master(1))Fire(hero,Unit(target.p-hero,face),true,45);
        }
        if(target.type==5&&a==3&&target.move==4&&target.wind>0&&Master(1)){
            EndOuter(true);BreakGuard(target,1.1f);Proc("钟声中断");
        }
        if(target.type==6&&target.ward>0){
            int impact=a==2?(Master(0)?6:3):a==3&&Joined(0)?3:1;
            target.ward=Max(0,target.ward-impact);
            if(target.ward==0){
                BladeCue(BellCue.Shatter);BreakGuard(target,1.7f);
                target.wardDelay=9;Proc("铁棺破碎  ·  失衡");
            }
        }
    }
    void BreakGuard(Enemy target,float time){
        target.rest=target.charge=target.wind=0;target.stun=time;
        target.cd=time+.32f;
        hitStop=Max(hitStop,.069f);shake=Max(shake,8);
        Ring(target.p,Gold,198,.32f);Burst(target.p,Gold,18,290);
    }
    void OnPulse(){
        if(Joined(2)){
            foreach(Enemy e in mobs)if(e.hp>0&&CanHit(e)&&e.fracture>0&&(e.p-hero).magnitude<SkillRadius+e.r){
                e.fracture=0;Damage(e,110,face);Ring(e.p,Gold,128,.28f);Proc("圣裁  ·  引爆裂甲");
            }
        }
        if(!HasPair(2))return;
        int removed=0;
        for(int i=shots.Count-1;i>=0;i--){
            Shot s=shots[i];
            if(s.ally||onBridge||!Visible(hero,s.p)||(s.p-hero).magnitude>SkillRadius+52)continue;
            shots.RemoveAt(i);Burst(s.p,Blue,5,210);removed++;
        }
        if(removed==0)return;
        if(!Master(2)){Proc("净界  ·  消除 "+removed+" 枚");return;}
        Proc("净界  ·  消除 "+removed+" 枚");
        Enemy nearest=null;
        foreach(var e in mobs)if(e.hp>0&&CanHit(e)&&(nearest==null||(e.p-hero).sqrMagnitude<(nearest.p-hero).sqrMagnitude))nearest=e;
        if(nearest!=null){
            Proc("净界  ·  净化 "+removed+"  反击 "+Min(removed,8));
            for(int i=0;i<Min(removed,8);i++){
                V from=hero+Dir(i*2.4f)*62;
                Fire(from,Unit(nearest.p-from,face),true,37);
            }
        }
    }
    // No route, assignment or prerequisite. Keep the original early visit income.
    void Visit(Site s){
        if(!firstVisit||s.done||elapsed>=FirstAt)return;
        firstVisit=false;souls+=Bounty;Proc("今日初访    魂灰 +"+Bounty);
    }
    bool pursued;
    // The queen telegraphs a sidestep before firing.
    V QueenLanding(Enemy e)=>Stand(focus+new V(e.p.x>focus.x?-1100:1100,e.p.y>focus.y?-310:310));
    void QueenShift(Enemy e){
        V dest=QueenLanding(e);
        Ring(e.p,Blue,131,.36f);Burst(e.p,Blue,24,185);
        e.p=dest;Ring(dest,Blue,125,.35f);
        e.dir=Unit(hero-dest,V.right);
        e.wind=e.total=.83f;e.move=1;
        e.facing=e.dir.x<0?-1:1;
    }
}
