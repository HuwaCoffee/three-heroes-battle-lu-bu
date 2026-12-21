using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    enum Job { Knight, Bard, Mage, Rogue, Hunter }
    Job job;
    [System.Serializable]
    sealed class TravellerTuning {
        [Tooltip("四名新角色的主动技能基础冷却，单位秒。终战挽钟另计。"),Min(.1f)] public float cooldown=8;
        [Tooltip("每次领取营地圣物时，猎行刀升一阶的概率。"),Range(0,1)] public float findUpgrade=.25f;
        [Tooltip("诗人普攻相对基础攻速。"),Range(.55f,1)] public float bardPace=.78f;
        [Tooltip("诗人的终曲伤害随聚怪时间增加。"),Min(0)] public float finale=150;
        [Tooltip("用异色火毒法弹命中法阵中敌人的额外伤害。"),Min(0)] public float reaction=34;
        [Tooltip("术士每次法阵命中的基础伤害。"),Min(0)] public float pulse=16,firePulse=20;
        [Tooltip("火灵每次命中的基础伤害。"),Min(0)] public float spirit=18;
        [Tooltip("影袭基础伤害，之后结算背刺加成。"),Min(0)] public float shadow=52;
        [Tooltip("跃空散刃每一波的基础伤害。"),Min(0)] public float knives=30;
        [Tooltip("猎阵触发时的基础伤害。"),Min(0)] public float trap=36;
    }
    [SerializeField] TravellerTuning travellers=new TravellerTuning();
    const int MaxMana=24,FieldCost=6;
    int mana,element,quality,fieldKind,summonKind,waves,charges;
    float inspired,regen,roleDuration,artRange,fieldTime,fieldPulse,summonTime,summonHp,spiritShot,trapWindow,trapDelay;
    V artPoint,artAim,fieldAt,summonAt;
    Enemy prey;
    int bardHits;
    bool fullCircle,reacted;
    float shadowWindow;
    V shadowOrigin;
    bool CanReturn=>job==Job.Rogue&&shadowWindow>0;
    bool CanFinish=>Concert&&actionTime>=.5f;
    bool BardReady=>bardHits>=(inspired>0?1:2);
    float SongHalfAngle(int a)=>a==2&&fullCircle?PI:Deg2Rad*(a switch{0=>50,1=>60,2=>72,_=>63});
    bool SongHits(V d,int a){
        if(fullCircle||d.sqrMagnitude<1)return true;
        return V.Dot(face,d.normalized)>=Cos(SongHalfAngle(a));
    }
    void StartVerse(int a){
        if(a==0||a==3)bardHits=0;
        fullCircle=a==2&&BardReady;
        if(a==2)bardHits=0;
    }
    void FinishConcert(){
        float power=Lerp(.45f,1,Clamp01(actionTime/roleDuration));
        float radius=185+65*power;
        artBuf=0;FinishAction();
        Strike(hero,StrikeLight.Chime,radius,RoleColor);
        if(!glass){Ring(hero,Gold,radius,.43f);Ring(hero,RoleColor,radius*.86f,.26f);}
        Burst(hero,Gold,24,330);
        ClassArt(hero);
        if(Area(hero,radius,travellers.finale*power)){hitStop=.06f;shake=6;Sound(4);}
        Proc("终曲  ·  震退近敌");
    }
    void ReturnFromShadow(){
        skillBuf=0;
        if((hero-shadowOrigin).sqrMagnitude>460*460||!HookLane(hero,shadowOrigin)){
            Proc("影路受阻或距离太远");return;
        }
        Effect(hero,face,RoleColor,.17f,.82f,3);Ring(hero,RoleColor,49,.17f);
        BeginFireSkill();V from=hero;
        hero=shadowOrigin;shadowWindow=0;Ring(hero,RoleColor,65,.24f);
        FireSkillStep(from);EndFireSkill(true);
        ReturnCut(from);
        BeginKnight(KnightAction.Free);Sound(2);Proc("回影");
    }
    void IgniteField(Enemy e,int affinity){
        if(reacted||fieldTime<=0||fieldKind*affinity!=2||
           (e.p-fieldAt).magnitude>118+e.r||!Visible(e.p,fieldAt))return;
        reacted=true;
        Ring(fieldAt,Coral,118,.29f);Burst(fieldAt,ElementColor(2),18,268);Proc("火毒交汇");
        foreach(var other in mobs)if(other.hp>0&&(other.p-fieldAt).magnitude<118+other.r&&Visible(other.p,fieldAt))
            Damage(other,travellers.reaction,face,0);
    }
    static readonly float[] scatter={0,-33,30,-19,16,0};
    sealed class Snare { public V at;public float life=25; }
    readonly List<Snare> snares=new List<Snare>();
    bool Concert=>job==Job.Bard&&action==KnightAction.Ultimate;
    bool CanCancelRole=>action!=KnightAction.Ultimate||job!=Job.Rogue&&(!Concert||actionTime>=.2f);
    bool MoreTraps=>job==Job.Hunter&&trapWindow>0&&charges>0;
    void ClearRoles(){
        inspired=regen=fieldTime=summonTime=trapWindow=trapDelay=0;
        bardHits=0;fullCircle=reacted=false;shadowWindow=0;
        mana=MaxMana;charges=waves=0;prey=null;snares.Clear();
        foreach(var e in mobs)e.bound=e.exposed=0;
    }
    void CastBolt(int a){
        if(Attuned(0,0)){
            LaunchBolt(a,Dir(Angle(face)-.31f));
            LaunchBolt(a,Dir(Angle(face)+.31f));
        }
        LaunchBolt(a,face);
    }
    void LaunchBolt(int a,V direction){
        shots.Add(new Shot{p=hero,v=direction*1080,life=Range(a)/1080,r=27,weapon=a,
            ally=true,linked=linkedHeavy,swing=serial,affinity=element,tide=_swingTide});
    }
    static bool Behind(Enemy e,V from)=>V.Dot(e.dir,Unit(from-e.p,e.dir))<-.505f;
    void Backstab(Enemy e){
        Proc("背刺  ·  伤害 +30%");
        if(!e.boss&&e.charge<=0&&e.wind<=0)e.stun=Max(e.stun,.23f);
        Burst(e.p,RoleColor,8,240);
    }
    bool AimGround(V dir,float range,float reach,float fallback,out V point){
        point=hero+dir*(range<0?fallback:Min(range,reach));
        if(HookLane(hero,point))return true;
        Proc("落点受阻  ·  请指向空地");return false;
    }
    Enemy ShadowTarget(){
        Enemy target=null;
        float best=float.MaxValue;
        foreach(var e in mobs){
            V d=e.p-hero;
            if(e.hp<=0||d.sqrMagnitude>345*345||!CanHit(e))continue;
            float alignment=V.Dot(Unit(d,hookAim),hookAim);
            if(alignment<.35f&&d.sqrMagnitude>90*90)continue;
            float score=hookRange<0?d.magnitude+(1-alignment)*480:V.Distance(d,hookAim*Min(hookRange,345));
            if(score>=best||!HookLane(hero,e.p-e.dir*58))continue;
            target=e;best=score;
        }
        return target;
    }
    void Technique(){
        skillBuf=0;
        if(onBridge){Proc("请在岸上施放");return;}
        if(job==Job.Mage){
            if(mana<FieldCost){Proc("法力不足  ·  需要 6 点");return;}
            if(!AimGround(hookAim,hookRange,350,180,out fieldAt))return;
            mana-=FieldCost;reacted=false;fieldKind=element;fieldPulse=0;fieldTime=3;
            Strike(fieldAt,fieldKind==0?StrikeLight.Frost:fieldKind==1?StrikeLight.Cinder:StrikeLight.Venom,118,FieldDye);
            if(!glass)Ring(fieldAt,ElementColor(fieldKind),118,.35f);
        }else if(job==Job.Rogue){
            prey=ShadowTarget();
            if(prey==null){Proc("指向近处敌人  ·  背后需有空地");return;}
            inv=Max(inv,.31f);
        }else if(job==Job.Bard){
            inspired=5;Ring(hero,Gold,165,.35f);Proc("强化  ·  一击命中即可蓄满");
        }else{
            if(!HookLane(hero,hero+hookAim*21)){Proc("前方受阻");return;}
            inv=Max(inv,.25f);
        }
        BeginKnight(KnightAction.Technique);
        if(job==Job.Rogue||job==Job.Hunter)BeginFireSkill();
        roleDuration=job==Job.Hunter?14/60f:job==Job.Rogue?.3f:.26f;
        skillCd=SkillDelay;face=hookAim;Sound(job==Job.Hunter?2:5);
        if(school[2]>0&&job!=Job.Rogue)Pulse();
        if(job==Job.Mage||job==Job.Bard)TriggerStone(Binding.Technique,job==Job.Mage?fieldAt:hero);
        if(job==Job.Mage||job==Job.Bard)ClassTechnique();
    }
    void Ultimate(){
        artBuf=0;
        if(job==Job.Hunter&&trapWindow>0&&charges==0){Proc("猎阵已用尽  ·  "+CeilToInt(trapWindow)+" 秒后可再开");return;}
        if(!MoreTraps&&energy<100){Proc(ArtName+"  "+energy+"/100  ·  命中蓄能");return;}
        if(onBridge){Proc("请在岸上施放");return;}
        if(job==Job.Hunter&&trapDelay>0){Proc("猎阵尚在冷却");return;}
        if(job!=Job.Bard&&!AimGround(artAim,artRange,job==Job.Rogue?330:300,
            job==Job.Rogue?165:job==Job.Mage?125:90,out artPoint))return;
        if(job==Job.Hunter){
            foreach(var t in snares)if((t.at-artPoint).sqrMagnitude<52*52){Proc("猎阵间隔太近");return;}
            if(!MoreTraps){energy=0;charges=4;trapWindow=15;}
            charges--;trapDelay=1;snares.Add(new Snare{at=artPoint});
            ClassArt(artPoint);
            Ring(artPoint,Gold,52,.24f);
        }else energy=0;
        BeginKnight(KnightAction.Ultimate);
        face=artAim;Sound(5);
        roleDuration=job switch{Job.Bard=>4,Job.Rogue=>52/60f,Job.Mage=>.36f,_=>.2f};
        if(job==Job.Mage){
            summonAt=artPoint;summonTime=8;summonKind=element;summonHp=55;spiritShot=.4f;
            ClassArt(summonAt);
            Ring(summonAt,ElementColor(element),108,.4f);Proc(summons[element]);
        }else if(job==Job.Rogue){
            inv=Max(inv,roleDuration+.06f);waves=0;
        }else if(job==Job.Bard)Ring(hero,Gold,315,.42f);
    }
    bool RoleStep(float dt,V mv,bool skill){
        if(action==KnightAction.Free){
            if(attack>=0&&attackTime<starts[attack]+sweeps[attack])return false;
            if(artBuf>0)Ultimate();
            if(action==KnightAction.Free&&skill&&CanReturn){ReturnFromShadow();return true;}
            if(action==KnightAction.Free&&skill&&skillCd<=0)Technique();
            if(action==KnightAction.Free)return false;
        }
        float step=Min(dt,roleDuration-actionTime);
        actionTime+=dt;
        if(Concert){
            if(actionTime>=roleDuration||artBuf>0&&CanFinish){FinishConcert();return true;}
            V delta=mv*(step*TravelSpeed*.55f);
            if(HookLane(hero,hero+delta))hero+=delta;
            if(mv.sqrMagnitude>0)face=mv;
        }else if(action==KnightAction.Ultimate&&job==Job.Rogue){
            while(waves<scatter.Length&&actionTime>=(waves+1)*7/60f){
                V point=artPoint+Turn(face)*scatter[waves++];
                if(!OpenAt(point)||!Visible(hero,point))point=artPoint;
                Strike(point,StrikeLight.Split,90,RoleColor,.76f,face);
                Ring(point,RoleColor,90,.19f);
                for(int i=-1;i<=1;i++)Effect(point+Turn(face)*i*31,face,RoleColor,.16f,42,8);
                foreach(var e in mobs)if(e.hp>0&&(e.p-point).magnitude<=90+e.r&&Visible(point,e.p)){
                    if(MasterArt)AddVerse(e,1);
                    Damage(e,travellers.knives,face,0);
                }
                if(waves==scatter.Length)ClassArt(artPoint);
            }
        }else if(action==KnightAction.Technique&&job==Job.Rogue&&actionTime>=8/60f&&prey!=null){
            var e=prey;prey=null;
            V to=e.p-e.dir*58;
            if(e.hp<=0||!HookLane(hero,to)||!Visible(to,e.p)){
                skillCd=0;CancelKnight();Proc("影袭落空  ·  冷却返还");return true;
            }
            Effect(hero,face,RoleColor,.2f,.2f,3);
            shadowOrigin=hero;shadowWindow=1.65f;
            Strike(e.p,StrikeLight.Split,102,RoleColor,1,face);
            hero=to;face=Unit(e.p-hero,face);Backstab(e);Damage(e,travellers.shadow*1.3f,face,95);
            if(NativePath){AddVerse(e,Learned(PathNode.Brand)?3:2);Stamp(SealFx.Blades,shadowOrigin,hero,.26f,52);}
            GainEnergy(10);hitStop=.04f;Sound(4);
            FireSkillStep(shadowOrigin);EndFireSkill();
            if(school[2]>0)Pulse();
            TriggerStone(Binding.Technique,hero,e.hp>0?e:null);
        }else if(action==KnightAction.Technique&&job==Job.Hunter){
            V from=hero;
            V delta=face*(252*step/roleDuration);
            if(HookLane(from,from+delta))hero+=delta;
            FireSkillStep(from);
            if(NativePath)OrderMine(from,hero);
            if(ghostTimer<=0){Effect(from,face,Coral,.145f,actionTime/roleDuration,3);ghostTimer=.028f;}
            foreach(var e in mobs){
                V near=from+face*Clamp(V.Dot(e.p-from,face),0,(hero-from).magnitude);
                if(e.hp<=0||(near-e.p).magnitude>42+e.r||!Visible(near,e.p))continue;
                if(e.exposed<=0){Ring(e.p,Coral,55,.2f);Proc("破绽  ·  伤害 +25%");}
                e.exposed=4;
            }
        }
        if(actionTime>=roleDuration){
            if(job==Job.Hunter&&action==KnightAction.Technique){
                EndFireSkill();TriggerStone(Binding.Technique,hero);
            }
            FinishAction();
            if(job==Job.Rogue||job==Job.Hunter)dashLink=.30f;
        }
        return true;
    }

    void StepRoleEffects(float dt){
        inspired-=dt;trapWindow-=dt;trapDelay-=dt;shadowWindow-=dt;
        if(job==Job.Mage){
            if(mana<MaxMana){
                bool battle=night;
                if(!battle)foreach(var e in mobs)if(e.alert&&!e.returning&&e.hp>0){battle=true;break;}
                if(battle)regen+=dt;
                if(regen>=1.5f){regen-=1.5f;mana++;}
            }
            if(fieldTime>0){
                // Pulse at 0, .5, ..., 2.5 seconds even with variable frame times.
                fieldTime=Max(0,fieldTime-dt);
                while(fieldPulse<3&&3-fieldTime>=fieldPulse){
                    if(!glass)Ring(fieldAt,ElementColor(fieldKind),118,.36f);
                    else if(fieldPulse>0)Strike(fieldAt,StrikeLight.Cut,41,FieldDye,.64f);
                    fieldPulse+=.5f;
                    foreach(var e in mobs)if(e.hp>0&&(e.p-fieldAt).magnitude<=118+e.r&&Visible(fieldAt,e.p))
                        Damage(e,fieldKind==1?travellers.firePulse:travellers.pulse,Unit(e.p-fieldAt,face),0);
                }
            }
            summonTime-=dt;
            if(summonTime>0&&summonKind==1){
                spiritShot-=dt;
                if(spiritShot<=0){
                    Enemy target=null;float best=330*330;
                    foreach(var e in mobs){
                        float score=(e.p-summonAt).sqrMagnitude;
                        if(e.hp<=0||score>best||!Visible(summonAt,e.p))continue;
                        target=e;best=score;
                    }
                    if(target!=null){
                        V dir=Unit(target.p-summonAt,face);
                        shots.Add(new Shot{p=summonAt,v=dir*850,life=.46f,ally=true,r=21,damage=travellers.spirit,affinity=1});
                        spiritShot+=.75f;
                    }else spiritShot=.07f;
                }
            }
        }
        for(int i=snares.Count-1;i>=0;i--){
            var t=snares[i];t.life-=dt;
            if(t.life<=0){snares.RemoveAt(i);continue;}
            if(t.life>24.8f)continue;
            foreach(var e in mobs){
                if(e.hp<=0||(t.at-e.p).magnitude>52+e.r||!Visible(t.at,e.p))continue;
                bool pin=e.exposed>0;
                Damage(e,travellers.trap,Unit(e.p-t.at,face),0);
                if(pin){
                    e.exposed=e.wind=e.charge=0;e.bound=1.5f;e.push=V.zero;
                    Proc("猎阵收紧  ·  禁锢 1.5 秒");
                }else e.exposed=4;
                Strike(t.at,StrikeLight.Thorn,82,pin?Blue:Gold,.78f);
                if(!glass)Ring(t.at,pin?Blue:Gold,82,.25f);
                Burst(t.at,Gold,14,210);Sound(4);
                snares.RemoveAt(i);break;
            }
        }
    }
    // Control effects interrupt telegraphs. Keep independent status clocks in real combat seconds.
    bool RoleControl(Enemy e,float dt){
        e.exposed-=dt;e.bound-=dt;
        if(e.bound>0){e.flash-=dt;return true;}
        bool draw=Concert&&(hero-e.p).sqrMagnitude<315*315&&CanHit(e);
        bool decoy=summonTime>0&&summonKind==0&&(summonAt-e.p).sqrMagnitude<335*335&&Visible(summonAt,e.p);
        if(!draw&&!decoy)return false;
        e.wind=e.charge=0;e.push=V.zero;
        e.age+=dt;e.flash-=dt;e.stun-=dt;e.rest-=dt;e.cd-=dt;
        V goal=draw?hero:summonAt;
        V delta=goal-e.p;
        Look(e,delta);
        if(!e.boss&&!e.alert)Engage(e,false);
        float gap=delta.magnitude-(draw?105:e.r+44);
        if(gap>0)e.p=Slide(e.p,e.dir*Min(gap,dt*(draw?192:e.speed)));
        else if(decoy&&e.cd<=0&&e.stun<=0){
            float damage=e.boss?18:11;
            summonHp-=damage;e.cd=1.05f;e.rest=.52f;
            FloatNumber(summonAt,damage,false);Burst(summonAt,Blue,7,158);
            if(summonHp<=0){summonTime=0;Ring(summonAt,Blue,64,.25f);}
        }
        return true;
    }
}
