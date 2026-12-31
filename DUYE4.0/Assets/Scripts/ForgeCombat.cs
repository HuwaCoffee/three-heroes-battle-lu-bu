using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    bool _forgeHeld,_forgeSkillHeld,_forgeRolling,_forgeReturning,_forgeDashBent,_forgeDashCarry,_forgeBowKept;
    bool _forgeRollManual,_forgeHeldAtStart,_forgeStayedStraight;
    float _forgeRecallUntil,_forgeReturnAge,_forgeQuickUntil,_forgeRetain,_forgeDashSign,_forgeKeepUntil;
    V _forgeRollFrom,_forgeTurnDir,_forgeRollAim,_forgeReturnFrom,_forgeReturnGoal;
    Unit _forgeRollTarget,_forgeCarried,_forgeAssist;
    readonly HashSet<Unit> _forgeShoved=new();
    bool _forgeRollHeld;

    void ForgeResetEffects(){
        ForgeSwordReset();ForgeArrowReset();ForgeHammerReset();
        _forgeRolling=_forgeReturning=_forgeDashCarry=_forgeBowKept=_forgeDashBent=false;
        _forgeRollTarget=_forgeCarried=_forgeAssist=null;_forgeShoved.Clear();
        _forgeRecallUntil=_forgeQuickUntil=_forgeKeepUntil=-1;
        _forgeHeld=_forgeSkillHeld=false;
        _forgeBuddyShield=_forgeBuddyShieldEnd=0;
    }
    void ForgeActions(CombatInput input,bool held,bool pressed,ref bool skill,ref bool dash){
        _forgeHeld=held;_forgeRollHeld=(input.keys&CombatInput.Roll)!=0;
        _forgeSkillHeld=(input.keys&(CombatInput.Skill|CombatInput.Right))!=0;
        if(_forgeReturning){
            skill=dash=false;
        }
        if(dash&&Ft(3,"D1")&&timer<=_forgeRecallUntil&&h.dash<=0&&h.act==0&&zone==null){
            _forgeRecallUntil=-1;dash=false;bufTime=0;
            _forgeReturnFrom=h.p;_forgeReturnGoal=ClampArena(h.p+V.ClampMagnitude(_forgeRollFrom-h.p,Ft(3,"D1A")?5:3));
            _forgeReturning=true;_forgeReturnAge=0;
            cd[3]=Max(0,cd[3])+.6f;
            h.iframe=0;h.dodgeCueArmed=false;
            LineFx(h.p+Y*.3f,_forgeReturnGoal+Y*.3f,.14f,jade,.18f);
        }
        if(!_forgeHeld)_forgeBowKept=false;
        if(_forgeRolling&&_forgeStayedStraight){
            V newAim=_forgeRollManual?mouseWorld-h.p:_forgeTurnDir;
            if(newAim.sqrMagnitude>.001f&&V.Angle(newAim,_forgeTurnDir)>20)_forgeStayedStraight=false;
            if(walk.sqrMagnitude>.01f&&V.Angle(walk,h.d)>20)_forgeStayedStraight=false;
        }
        if(skill&&role==0&&zone!=null&&Ft(1,"JE1A")){
            if(zone.age>=1){
                zones.Remove(zone);Ring(h.p,zone.radius,jade,.21f);zone=null;
                h.act=0;bufTime=0;
                Tell("收风   ·   留住敌人",2,.85f);
            }
            skill=false;
        }
        if(skill&&role==2&&Ft(1,"HE2A")&&h.act==5&&strikeIndex==1){
            _forgeEarly=true;skill=false;
        }
        if(skill&&role==2&&Ft(1,"HE3B")&&_forgeField!=null&&_forgeField.beats>=2){
            ForgeCollect();skill=false;
        }
        if(pressed&&role==0&&h.act==1&&Has("J03")&&strikeIndex==0)_forgeCutReleased=true;
    }
    // Every hero starts from the existing roll. The extra leg never adds invulnerability.
    void ForgeDashStart(){
        _forgeAssist=null;
        _forgeRollFrom=h.p;_forgeRollTarget=Nearest(h.p);
        if(mouseAim&&Closest(mouseWorld,2.6f) is Unit pointed)_forgeRollTarget=pointed;
        _forgeRollManual=mouseAim;
        _forgeTurnDir=mouseAim?(mouseWorld-h.p).normalized:_forgeRollTarget!=null?(_forgeRollTarget.p-h.p).normalized:h.d;
        if(_forgeTurnDir==V.zero)_forgeTurnDir=h.d;
        _forgeRollAim=mouseWorld;
        _forgeRolling=true;_forgeDashBent=false;_forgeStayedStraight=true;
        _forgeShoved.Clear();_forgeCarried=null;
        _forgeDashSign=V.Dot(Turn(_forgeTurnDir,90),walk)>=0?1:-1;
        _forgeDashCarry=Ft(3,"HD1")&&!h.unarmed;
        _forgeBowKept=Ft(3,"RD1")&&Drawing&&h.act==1&&_forgeHeld;
        _forgeRetain=_forgeBowKept?h.phase:0;
        _forgeHeldAtStart=_forgeBowKept&&walk.sqrMagnitude>.01f&&Abs(V.Dot(walk,_forgeTurnDir))<.6f;
        if(Ft(0,"JQ3B")&&swordStep==2&&_forgeStoredThird&&timer<=_forgeComboEnd){
            _forgeComboEnd=timer+3;_forgeStoredThird=false;
            Popup(h.p+Y*2,"藏刀",gold,false);
        }
        if(Ft(0,"HQ1A")&&h.act==2&&h.phase>=.5f&&!_forgeHammerSaved&&!h.unarmed){
            _forgeKeepUntil=timer+1.5f;
            Popup(h.p+Y*2,"藏劲",gold,false);
        }
        _forgeHammerSecond=false;
    }
    void ForgeDashStep(float dt){
        if(_forgeReturning){
            _forgeReturnAge+=dt;
            float f=Clamp01(_forgeReturnAge/.18f);
            h.p=V.Lerp(_forgeReturnFrom,_forgeReturnGoal,f);
            if(f>=1||Ft(3,"D1B")&&!_forgeRollHeld)_forgeReturning=false;
        }
        if(!_forgeRolling)return;
        if(h.dash>0){
            float toward=V.Dot(h.d,_forgeTurnDir);
            if(Ft(3,"JD1B")&&Live(_forgeRollTarget)&&h.dash<.1175f&&toward>.06f&&toward<.95f&&!_forgeDashBent){
                h.d=Turn(h.d,_forgeDashSign*40);_forgeDashBent=true;
            }
            if(_forgeDashCarry){
                foreach(var e in mob){
                    if(!Live(e)||e.kind>=3||Dist(h.p,e.p)>1.02f||!_forgeShoved.Add(e))continue;
                    if(_forgeCarried==null&&Ft(3,"HD1A")&&V.Dot(walk,h.d)>.55f){_forgeCarried=e;e.act=0;e.v=V.zero;}
                    else{
                        V side=Turn(h.d,90);
                        e.p=ClampArena(e.p+side*(V.Dot(e.p-h.p,side)<0?-1:1));
                    }
                }
                if(Live(_forgeCarried)){_forgeCarried.p=ClampArena(h.p+h.d*.68f);_forgeCarried.stun=.04f;}
            }
            return;
        }
        _forgeRolling=false;
        if(_forgeDashCarry&&Live(_forgeCarried))_forgeCarried.p=ClampArena(h.p+h.d*.79f);
        _forgeCarried=null;
        if(Ft(3,"D1"))_forgeRecallUntil=timer+(Ft(3,"D1A")?.55f:.8f);
        if(Ft(3,"JD1")){
            if(mouseAim&&Dist(mouseWorld,_forgeRollAim)>.35f)Face(true,mouseWorld);
            else if(Live(_forgeRollTarget))Face(true,_forgeRollTarget.p);
            if(Ft(3,"JD1A"))_forgeQuickUntil=timer+.35f;
        }
        if(_forgeBowKept&&_forgeHeld&&h.act==0){
            nextManual=_forgeRollManual;nextAuto=nextLoose=false;nextAim=mouseWorld;
            BeginDraw(false);
            h.phase=Min(_forgeRetain,Ft(3,"RD1A")&&_forgeStayedStraight?.9f:.6f);
            _forgeDrawAt=timer+h.duration*(1-h.phase);
            if(Ft(3,"RD1B")&&_forgeHeldAtStart&&Live(_forgeRollTarget))_forgeAssist=_forgeRollTarget;
        }
        _forgeBowKept=false;
    }
    void ForgeBefore(float dt){
        if(_forgeReturning)bufTime=0;
        if(role==0&&Ft(0,"JQ3")&&swordStep!=0&&timer>_forgeComboEnd&&h.act!=1){
            swordStep=0;_forgeStoredThird=false;
        }
        if(role==2&&_forgeField!=null)ForgeTremorTick();
    }
    void ForgeAfter(float dt){
        ForgeDashStep(dt);
        if(role==2)ForgeHammerTick(dt);
        if(role==1)ForgeBowSlide(dt);
        ForgeBuddyTick(dt);
    }

    // Optional target for the two party-only sockets. It has no network seat, AI
    // aggro, inventory or reward rights. Its shots go through Hit, like other damage.
    Unit _forgeCompanion;
    float _forgeBuddyShot,_forgeBuddyShield,_forgeBuddyShieldEnd,_forgeBuddyRespawn;
    bool ForgeCover=>Ft(1,"JE2A")&&zone!=null&&Live(_forgeCompanion)&&Dist(zone.p,_forgeCompanion.p)<=zone.radius;
    void ForgeEnsureBuddy(){
        if(!_forgeBuddy&&_forgeCompanion!=null){
            allies.Remove(_forgeCompanion);_forgeCompanion.rig.Dispose();_forgeCompanion=null;
            _forgeBuddyShield=0;
        }
        if(!_forgeBuddy||_forgeCompanion!=null)return;
        _forgeCompanion=new Unit(0,ClampArena(h.p-X*1.7f+Z*.5f),1){max=200,hp=150};
        allies.Add(_forgeCompanion);_forgeCompanion.rig.Pose(_forgeCompanion,timer);
        _forgeBuddyShot=timer+.7f;
    }
    void ForgeBuddyTick(float dt){
        var b=_forgeCompanion;if(b==null)return;
        if(timer>=_forgeBuddyShieldEnd)_forgeBuddyShield=0;
        if(b.hp<=0){
            if(timer<_forgeBuddyRespawn)return;
            b.hp=b.max*.75f;b.p=ClampArena(h.p-X*1.7f);b.rig.root.gameObject.SetActive(true);
        }
        if(b.act!=0){b.phase+=dt/b.duration;if(b.phase>=1)b.act=0;}
        V offset=ClampArena(h.p-X*1.6f+Z*.55f)-b.p;
        b.Walk(dt,offset.magnitude>1?offset.normalized*Min(4,offset.magnitude*2):V.zero);b.p=ClampArena(b.p);
        var enemy=Closest(b.p,12);
        if(enemy!=null){
            b.d=(enemy.p-b.p).normalized;
            if(timer>=_forgeBuddyShot){
                _forgeBuddyShot=timer+Max(.3f,_forgeTuning.companion.y);
                b.Start(1,.34f);b.fired=true;
                LineFx(b.p+Y*1.2f,enemy.p+Y*.73f,.09f,jade,.14f);
                int prior=amount[3];
                uses[3]++;Hit(enemy,Max(1,RoundToInt(_forgeTuning.companion.x)),3,b.p,0);
                _forgeFriendDamage+=amount[3]-prior;
            }
        }
        b.rig.Pose(b,timer);
    }
    void ForgeBuddyHit(V at,float radius,float damage,Unit attacker=null){
        var b=_forgeCompanion;
        if(!Live(b)||Dist(b.p,at)>radius||attacker!=null&&V.Dot(attacker.d,(b.p-at).normalized)<=.04f)return;
        if(ForgeCover)damage*=.8f;
        float absorbed=Min(damage,_forgeBuddyShield);
        _forgeBuddyShield-=absorbed;damage-=absorbed;
        b.hp=Max(0,b.hp-damage);
        if(damage>0)Popup(b.p+Y*1.5f,"−"+CeilToInt(damage),fire,false);
        if(b.hp<=0){b.rig.root.gameObject.SetActive(false);_forgeBuddyRespawn=timer+5;}
    }
}
