using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    // World units and seconds. Daylight traversal never changes combat or night speed.
    const float WalkSpeed=274,RunSpeed=340,RunDelay=.65f;
    float runHeld,runBlend;
    bool Sprinting=>runBlend>.45f;
    float TravelSpeed=>Lerp(WalkSpeed,RunSpeed,runBlend)*(job==Job.Bard?1.1f:1);
    void UpdateRun(float dt,V mv){
        if(mv.sqrMagnitude<.01f||night||attack>=0||recoil>0||cast>0||atkBuf>0){
            runHeld=runBlend=0;
            return;
        }
        bool engaged=false;
        foreach(var e in mobs){
            if(e.hp>0&&e.alert&&!e.returning&&(hero-e.p).sqrMagnitude<730*730){
                engaged=true;break;
            }
        }
        runHeld=engaged?0:runHeld+dt;
        runBlend=MoveTowards(runBlend,runHeld>=RunDelay?1:0,dt*6);
    }

    enum KnightAction { Free, Hook, Charge, Recoil, Technique, Ultimate }
    KnightAction action;
    [SerializeField,Tooltip("勾选后用原版丧钟震波对照钩索手感。")] private bool legacyPulse;
    const float HookMin=180,HookMax=550,HookBrace=.09f,BlastMinimum=.25f,BlastFull=.85f,BlastRecovery=.32f;
    float SkillDelay=>day==3&&vow==2?3:job==Job.Knight?6:travellers.cooldown;
    int energy;
    bool lastStand,artHeld,bladeConnected,linkedHeavy;
    float artBuf,actionTime,hookRange,hookFlight,hookDuration,blastPower;
    V hookAim,anchor,pullFrom,pullTo;
    Enemy hooked,tethered,hoverHook;
    float ChargeFraction=>Clamp01((actionTime-BlastMinimum)/(BlastFull-BlastMinimum));
    static float Outgoing(Enemy e,float n)=>e.weaken>0?n*.75f:n;
    void GainEnergy(int n){
        if(energy==100)return;
        energy=Min(100,energy+n);
        if(energy==100)Tip(job==Job.Knight?"火焰爆轰就绪  ·  R 点按或长按蓄力":ArtName+"就绪  ·  按 R 施放");
    }
    // A completed action keeps late Q / R presses. Interrupts and resets discard them.
    void FinishAction(){
        action=KnightAction.Free;hooked=tethered=null;
        actionTime=runHeld=runBlend=0;
    }
    void CancelKnight(){
        FinishAction();artBuf=skillBuf=0;
    }
    void ResetKnight(){
        CancelKnight();hoverHook=null;artHeld=bladeConnected=linkedHeavy=false;
    }
    void BeginKnight(KnightAction next){
        action=next;actionTime=runHeld=runBlend=0;
        attack=lastSword=-1;combo=0;
        atkBuf=comboWindow=dashLink=cast=recoil=artBuf=skillBuf=0;
    }
    // A dash can cancel a pull or a wind-up. An interrupted blast costs nothing until release.
    bool KnightStep(float dt,V mv,V aim,bool skill){
        if(job!=Job.Knight)return RoleStep(dt,mv,skill);
        if(action==KnightAction.Free){
            if(attack>=0&&attackTime<starts[attack]+sweeps[attack])return false;
            if(artBuf>0){
                artBuf=0;
                if(energy<100)Proc("爆轰 "+energy+"/100  ·  近战命中蓄能");
                else if(onBridge)Proc("请在桥下或岸上施放");
                else {BeginKnight(KnightAction.Charge);face=aim;Sound(6);}
            }
            if(action==KnightAction.Free&&skill&&skillCd<=0){
                skillBuf=0;
                if(legacyPulse){skillCd=SkillDelay;Pulse();TriggerStone(Binding.Technique,hero);return false;}
                TryHook();
            }
        }
        if(action==KnightAction.Free)return false;
        actionTime+=dt;
        if(action==KnightAction.Hook){StepHook();return true;}
        if(action==KnightAction.Charge){
            face=aim;
            // Charging permits a short adjustment but cannot take the caster onto a bridge.
            V step=mv*(dt*68);
            if(HookLane(hero,hero+step))hero+=step;
            if(actionTime>=BlastFull||(!artHeld&&actionTime>=BlastMinimum))ReleaseBlast();
        }else if(action==KnightAction.Recoil){
            float shove=Max(0,Min(dt,.13f-(actionTime-dt)));
            Travel(-face*(shove*(98+blastPower*155)));
            if(actionTime>=BlastRecovery)FinishAction();
        }
        return true;
    }

    // Same floor and prop clearance as walking, without sliding sideways or entering a ramp.
    bool HookLane(V from,V to){
        if(onBridge||!Visible(from,to))return false;
        int count=Max(1,CeilToInt(V.Distance(from,to)/10));
        V prev=from;
        for(int i=1;i<=count;i++){
            V p=V.Lerp(from,to,i/(float)count);
            if(!Pass(prev,p,false))return false;
            if(!Final)foreach(var center in spansAt){
                V d=p-center;
                if(Abs(d.y)<135&&Abs(d.x)>1450&&Abs(d.x)<1560)return false;
            }
            prev=p;
        }
        return true;
    }
    // The reticle follows the visible torso as well as the footprint, including on slopes.
    Enemy HookUnderCursor(V mouse){
        Enemy candidate=null;
        float best=float.MaxValue;
        foreach(var e in mobs){
            float range=(e.p-hero).sqrMagnitude;
            if(e.hp<=0||range>HookMax*HookMax)continue;
            V local=(mouse-ScreenPos(e.p))/zoom;
            float height=EnemyHeight(e);
            float score=new V(local.x,local.y+Clamp(-local.y,8,height-15)).sqrMagnitude;
            if(score<best&&score<(e.r+25)*(e.r+25)&&HookLane(hero,e.p)){
                best=score;candidate=e;
            }
        }
        return candidate;
    }
    void TryHook(){
        if(onBridge){Proc("桥面无法挂钩");return;}
        bool pointer=hookRange>=0;
        float distance=pointer?Min(hookRange,HookMax):HookMax;
        V point=hero+hookAim*distance;
        Enemy target=null;
        bool close=false,blocked=false;
        float best=float.MaxValue;
        foreach(var e in mobs){
            V d=e.p-hero;
            if(e.hp<=0||d.sqrMagnitude>HookMax*HookMax)continue;
            float range=d.magnitude;
            float dot=V.Dot(Unit(d,hookAim),hookAim);
            float offset=V.Distance(point,e.p);
            // Mouse picks under the cursor; keyboard prioritizes aim, then proximity.
            if(pointer?offset>e.r+78:dot<.76f)continue;
            if(!HookLane(hero,e.p)){blocked=true;continue;}
            if(range<HookMin){close=true;continue;}
            float score=pointer?offset:range+600*(1-dot);
            if(score<best){target=e;best=score;}
        }
        if(target==null||pointer&&distance<HookMin){
            if(close||distance<HookMin){
                if(HasPair(2)){skillCd=SkillDelay;Pulse();TriggerStone(Binding.Technique,hero);}
                else Proc("距离太近  ·  钩索范围 180–550");
                return;
            }
            if(blocked||!HookLane(hero,point)){Proc("挂点被阻挡");return;}
        }
        BeginKnight(KnightAction.Hook);
        BeginFireSkill();
        hooked=target;anchor=target!=null?target.p:point;
        face=Unit(anchor-hero,hookAim);
        hookFlight=.055f+V.Distance(hero,anchor)/3700;
        hookDuration=0;skillCd=SkillDelay;
        Sound(8);
    }
    void StepHook(){
        if(hooked!=null&&(hooked.hp<=0||(tethered==null&&V.Distance(hooked.p,anchor)>150)||!HookLane(hero,hooked.p))){
            if(hookDuration==0)skillCd=0;
            CancelKnight();Proc("钩索脱开");return;
        }
        if(actionTime<hookFlight)return;
        if(hookDuration==0){
            if(hooked!=null){
                anchor=hooked.p;face=Unit(anchor-hero,face);
                if(!hooked.boss&&!hooked.captain&&hooked.type!=2){
                    tethered=hooked;
                    tethered.wind=tethered.charge=0;
                    tethered.push=V.zero;tethered.path.Clear();
                }
                Damage(hooked,18,face,0);
                GainEnergy(10);
            }
            Ring(anchor,Gold,53,.18f);Burst(anchor,Gold,10,194);Sound(7);
            float gap=hooked==null?0:Min(V.Distance(anchor,hero),hooked.r+76);
            pullFrom=tethered!=null?anchor:hero;
            pullTo=tethered!=null?hero+face*gap:anchor-face*gap;
            hookDuration=Max(.09f,V.Distance(pullFrom,pullTo)/1870);
            if(hooked!=null&&hooked.hp<=0){FinishHook();return;}
        }
        float u=Clamp01((actionTime-hookFlight-HookBrace)/hookDuration);
        if(u<=0)return;
        V next=V.Lerp(pullFrom,pullTo,Smooth(u));
        V current=tethered!=null?tethered.p:hero;
        if(!HookLane(current,next)){CancelKnight();return;}
        if(tethered!=null)tethered.p=next;
        else{
            hero=next;
            FireSkillStep(current);
            if(hooked!=null&&V.Distance(hero,hooked.p)<=hooked.r+68)u=1;
        }
        if(u>=1)FinishHook();
    }
    void FinishHook(){
        EndFireSkill();
        ClassTechnique();
        if(tethered!=null)tethered.stun=Max(tethered.stun,.27f);
        if(hooked!=null&&hooked.hp>0)face=Unit(hooked.p-hero,face);
        var target=hooked;
        FinishAction();
        dashLink=.31f;inv=Max(inv,.12f);
        Ring(hero,Mint,94,.21f);Burst(hero,Mint,10,156);Sound(2);
        if(school[2]>0)Pulse();
        TriggerStone(Binding.Technique,hero,target!=null&&target.hp>0?target:null);
        if(notice<=0)Proc("收链  ·  J 接冲刺斩");
    }
    void Pulse(){
        cast=.255f;recoil=0;OnPulse();
        inv=Max(inv,.22f);shake=6;Sound(3);
        Ring(hero,Gold,SkillRadius,.36f);Burst(hero,Gold,34,530);
        bool hit=Area(hero,SkillRadius,Has(13)?79:51);
        if(hit)RelicUsed(12);RelicUsed(13);RelicUsed(16);RelicUsed(17);
        if(hit&&Has(12))Chain(hero);
        if(Has(16))for(int i=0;i<12;i++)Fire(hero,Dir(i*PI/6),true,21);
        if(Has(17)){dashCd=_fireRecovery=0;Heal(10);}
    }

    V BlastCenter(){
        V center=hero;
        for(int i=1;i<=8;i++){
            V next=hero+face*(i*16);
            if(!Pass(center,next,false))break;
            center=next;
        }
        return center;
    }
    static float BlastRadius(float charge)=>Lerp(143,205,charge);
    void ReleaseBlast(){
        blastPower=ChargeFraction;
        V center=BlastCenter();
        float radius=BlastRadius(blastPower);
        energy=0;action=KnightAction.Recoil;actionTime=0;
        inv=Max(inv,.22f);shake=9+blastPower*6;Sound(9);
        Strike(center,StrikeLight.Cinder,radius,HotAmber,.83f+.25f*blastPower,face);
        if(!glass)Effect(center,face,Coral,.46f,radius,7);
        Burst(center,Gold,38,440);Burst(center,Red,26,590);
        foreach(var e in mobs){
            V d=e.p-hero;
            if(e.hp<=0||V.Dot(d,face)<0||V.Distance(e.p,center)>radius+e.r||!CanHit(e)||!Visible(center,e.p))continue;
            Damage(e,Lerp(110,220,blastPower),Unit(e.p-center,face),470+blastPower*300);
            if(blastPower>=1&&e.hp>0)e.weaken=4;
            if(!e.boss&&e.charge<=0&&e.wind<=0)e.stun=Max(e.stun,.35f);
            hitStop=Max(hitStop,.058f+blastPower*.035f);
        }
        Proc(blastPower>=1?"满蓄爆轰  ·  削攻 4 秒":"火焰爆轰");
        ClassArt(center);
    }
}
