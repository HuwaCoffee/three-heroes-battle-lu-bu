using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash {
    // The cast serial belongs to the attack, not the target. A multi-hit cast owns one
    // anchor, with separate once-per-target sets for contact, entry, pull and status.
    sealed class ElementCast {
        public int slot,serial,mask;
        public float scale,rad,when,until,check;
        public V at;
        public bool started,ready,rocked,mist,pendingSelf,paid;
        public readonly HashSet<Unit> applied=new(),tugged=new(),misted=new(),direct=new();
        public bool Has(int id)=>(mask&(1<<id))!=0;
    }
    sealed class ElementMark {
        public float burn,fireAt,power,frost,weaken,crystal,crPower,shade,shadePower;
        public int crSlot,crQ,crE,crR;
        public int LastCast(int slot)=>slot==0?crQ:slot==1?crE:crR;
    }
    sealed class ElementStats {
        public int fire,shock,freeze,shatter,pull,bolt,enter,late,acid,turn,heal,flow,mark,shade;
        public int[] events=new int[3],zcasts=new int[3];
        public int[] damage=new int[13];
        public float gained,absorbed,runTime;
        public int guard,reduced,total;
    }
    int _elBowQ,_elBowE;
    bool _elBowReady;
    float _elShield,_elShieldEnd;
    float _elFlow,_elArmorCD,_elFlowCD,_elWound,_elHurtEnd,_elCharge;
    readonly float[] _elementCooldown=new float[3];
    readonly List<ElementCast> _elActions=new();
    readonly Dictionary<Unit,ElementMark> _elMarks=new();
    ElementStats _elementStats=new();
    ElementMark ElementMarkFor(Unit e){
        if(!_elMarks.TryGetValue(e,out var m))_elMarks[e]=m=new ElementMark();
        return m;
    }
    ElementCast ElementCastFor(int slot,int serial){
        foreach(var a in _elActions)if(a.slot==slot&&a.serial==serial)return a;
        var n=new ElementCast{slot=slot,serial=serial,when=timer,at=h.p,mask=ElMask(slot),scale=Max(0,_elements.damageScale[slot])};
        _elActions.Add(n);return n;
    }
    void ElemAnchor(int slot,V center){
        if(ElMask(slot)==0||uses[slot]<=_elBoundAt[slot])return;
        var a=ElementCastFor(slot,uses[slot]);
        ActivateElements(a,center,role==1&&slot==2);
    }
    void ElemReadyBow(){
        _elBowReady=ElMask(2)!=0;
        _elBowQ=uses[0];_elBowE=uses[1];
    }
    void ElemLandBow(){
        if(!_elBowReady)return;
        _elBowReady=false;
        var a=ElementCastFor(2,uses[2]);
        if(a.Has(ElLight)||a.Has(ElWater)){_elementStats.events[2]++;ApplyElementBuffs(a);}
    }
    void ApplyElementBuffs(ElementCast a){
        int s=a.slot;
        if(a.Has(ElLight)&&timer>=_elArmorCD){
            _elArmorCD=timer+_elements.shieldCooldown;
            _elShield=Max(timer<_elShieldEnd?_elShield:0,h.max*_elements.shieldPercent[s]*.01f);
            _elShieldEnd=timer+_elements.shieldSeconds;_elementStats.guard++;
            Ring(h.p,1.15f,_elementColors[ElLight],.26f);
        }
        if(a.Has(ElWater)&&timer>=_elFlowCD)_elCharge=timer+_elements.chargeSeconds;
    }
    void TryBloodRecovery(ElementCast a){
        if(a.paid||!a.ready)return;
        a.paid=true;
        if(a.Has(ElBlood)&&_elWound>0&&timer<=_elHurtEnd&&h.hp>0){
            float pre=h.hp;Heal(Min(h.max*_elements.healCapPercent*.01f,_elWound*_elements.recoverPercent*.01f));_elWound=0;
            if(h.hp>pre){
                _elementStats.heal++;_elementStats.gained+=h.hp-pre;Popup(h.p+Y*2.3f,"+"+CeilToInt(h.hp-pre),_elementColors[ElBlood],false);
            }
        }
    }
    void ElemGust(){
        if(uses[1]<=_elBoundAt[1]||(ElMask(1)&(1<<ElWind))==0)return;
        var a=ElementCastFor(1,uses[1]);
        a.at=ClampArena(h.p+h.d*1.9f);
        float r=_elements.radius.y+_elements.pullMargin+(a.Has(ElLightning)?_elements.lightningRadius:0);
        Ring(a.at,r,_elementColors[ElWind],.24f);
        foreach(var e in Nearby(a.at,r))ElPull(a,e);
    }
    void ActivateElements(ElementCast a,V center,bool platform=false){
        if(a.started)return;
        int s=a.slot;
        a.started=true;a.at=center;a.when=timer;
        if(a.mask==0||_elementCooldown[s]>timer+.0001f)return;
        a.ready=true;_elementCooldown[s]=timer+(s==0?_elements.basicCooldown:0);_elementStats.events[s]++;
        a.rad=Max(.2f,_elements.radius[s])+(a.Has(ElLightning)?_elements.lightningRadius:0);
        if(s==2&&(h.act==6||high)){
            a.pendingSelf=a.Has(ElLight)||a.Has(ElWater);
        }else ApplyElementBuffs(a);
        if(a.Has(ElPoison)){
            foreach(var old in _elActions)if(old.slot==s&&old!=a)old.mist=false;
            a.mist=true;a.check=timer+_elements.mistInterval;a.until=timer+_elements.mistSeconds;_elementStats.zcasts[s]++;
        }
        if(a.Has(ElLightning))Ring(a.at,a.rad,_elementColors[ElLightning],.36f);
        else if(a.Has(ElWind))Ring(a.at,a.rad,_elementColors[ElWind],.27f);
        if(platform||a.Has(ElLightning)||a.mist||a.Has(ElWind)){
            foreach(var u in Nearby(center,a.rad+(a.Has(ElWind)?_elements.pullMargin:0f))){
                if(!Live(u))continue;
                if(a.Has(ElWind))ElPull(a,u);
                if(Dist(center,u.p)>a.rad)continue;
                if(platform||a.Has(ElLightning)||a.mist)TryBloodRecovery(a);
                if(a.Has(ElLightning)){
                    LineFx(center+Y*.48f,u.p+Y*.7f,.074f,_elementColors[ElLightning],.14f);
                    if(ElDamage(u,ElLightning,_elements.lightningDamage*a.scale)>0)_elementStats.bolt++;
                }
                if(a.mist)EnterElementMist(a,u);
                else if(a.Has(ElLightning)||platform)ApplyElementStatus(a,u);
            }
        }
    }
    int ElDamage(Unit e,int type,float ratio){
        if(!Live(e))return 0;
        int old=amount[3];Extra(e,ratio);int loss=amount[3]-old;
        _elementStats.total+=loss;_elementStats.damage[type]+=loss;return loss;
    }
    void ElemDirect(Unit e,int slot,Volley volley){
        int id=volley!=null&&volley.elSerial!=0?volley.elSerial:uses[slot];
        if(id<=_elBoundAt[slot])return;
        if(_elMarks.TryGetValue(e,out var tagged)&&tagged.shade>0)tagged.shade=timer+_elements.shadowDelay;
        if(tagged!=null&&tagged.crystal>timer&&tagged.crSlot!=slot&&id>tagged.LastCast(slot)&&Live(e)){
            tagged.crystal=0;
            if(ElDamage(e,ElCrystal,tagged.crPower)>0){
                _elementStats.shatter++;Ring(e.p,1.06f,_elementColors[ElCrystal],.25f);
                Spray(e.p+Y,_elementColors[ElCrystal],9,3.1f);
            }
        }
        // Only the slam (or the planted H06 hammer) carries E. The two sweeps, throw,
        // recall and catch remain direct attacks for breaking crystals, without extra fields.
        if(role==2&&slot==1&&(Has("H06")?hammerState!=2:strikeIndex<3))return;
        if(ElMask(slot)!=0){
            var a=ElementCastFor(slot,id);
            if(!a.direct.Add(e))return;
            if(!a.started)ActivateElements(a,e.p);
            TryBloodRecovery(a);
            if(a.ready)ApplyElementStatus(a,e);
        }
        if(role==1&&high&&_elBowReady&&slot<=1&&id>(slot==0?_elBowQ:_elBowE)){
            _elBowReady=false;
            ElemAnchor(2,e.p);
        }
    }
    void EnterElementMist(ElementCast a,Unit e){
        if(!Live(e))return;
        TryBloodRecovery(a);
        if(a.misted.Add(e)){
            if(ElDamage(e,ElPoison,_elements.entryDamage*a.scale)>0){
                _elementStats.enter++;if(timer>a.when+.1f)_elementStats.late++;
            }
        }
        ApplyElementStatus(a,e,true);
    }
    void ElPull(ElementCast a,Unit e){
        if(!Live(e)||e.kind==4||a.tugged.Contains(e))return;
        V offset=a.at-e.p;float d=offset.magnitude;
        float cap=Min(a.slot==0?_elements.basicPull:_elements.skillPull,Max(0,d-.86f));
        if(cap<.08f)return;a.tugged.Add(e);
        e.releaseOffset=offset.normalized*cap*(e.kind==3?.5f:1);
        e.pushTime=PushDuration;e.v=V.zero;
        LineFx(e.p+Y*.35f,e.p+e.releaseOffset+Y*.35f,.085f,_elementColors[ElWind],.22f);
        _elementStats.pull++;
    }
    void ApplyElementStatus(ElementCast a,Unit e,bool maintain=false){
        if(!Live(e))return;
        bool fresh=a.applied.Add(e);if(!fresh&&!maintain)return;
        if(a.Has(ElWind)&&fresh&&Dist(e.p,a.at)<=a.rad+_elements.pullMargin)ElPull(a,e);
        if(!(a.Has(ElFire)||a.Has(ElIce)||a.Has(ElAcid)||a.Has(ElCrystal)||a.Has(ElShadow)))return;
        var m=ElementMarkFor(e);
        if(a.Has(ElFire)){
            if(m.burn<=timer){m.fireAt=timer+_elements.burnInterval;m.power=0;}
            m.power=Max(m.power,_elements.burnDamage*a.scale);m.burn=timer+_elements.burnSeconds;
        }
        if(a.Has(ElIce)){m.frost=timer+_elements.slowSeconds;if(fresh)_elementStats.freeze++;}
        if(a.Has(ElAcid)){m.weaken=timer+_elements.weakenSeconds;if(fresh)_elementStats.acid++;}
        if(a.Has(ElCrystal)&&fresh&&(m.crystal<=timer||m.crSlot==a.slot)){
            m.crystal=timer+_elements.crystalSeconds;m.crSlot=a.slot;m.crPower=_elements.shatterDamage*a.scale;_elementStats.mark++;
            m.crQ=uses[0];m.crE=uses[1];m.crR=uses[2];
            Ring(e.p,.82f,_elementColors[ElCrystal],.3f);
        }
        if(a.Has(ElShadow)&&fresh){
            if(m.shade<=0)_elementStats.shade++;
            m.shade=timer+_elements.shadowDelay;m.shadePower=Max(m.shadePower,_elements.shadowDamage*a.scale);
        }
    }
    void ElemStep(float dt){
        bool moving=walk.sqrMagnitude>.01f&&h.dash<=0&&h.act!=6&&!high&&h.run>.04f;
        if(_elCharge>timer&&moving){
            _elCharge=0;_elFlow=timer+_elements.sprintSeconds;_elFlowCD=timer+_elements.sprintCooldown;_elementStats.flow++;
            Ring(h.p,1.3f,_elementColors[ElWater],.27f);
        }
        if(_elFlow>timer&&moving)_elementStats.runTime+=dt;
        for(int i=_elActions.Count-1;i>=0;i--){
            var a=_elActions[i];float age=timer-a.when;
            if(a.pendingSelf&&h.act!=6&&!high){ApplyElementBuffs(a);a.pendingSelf=false;}
            if(a.ready&&a.Has(ElRock)&&!a.rocked&&age>=_elements.quakeDelay){
                a.rocked=true;Ring(a.at,a.rad,_elementColors[ElRock],.35f);Rocks(a.at,a.rad*.57f,8);
                foreach(var u in Nearby(a.at,a.rad)){
                    if(!Live(u))continue;
                    if(ElDamage(u,ElRock,_elements.quakeDamage*a.scale)>0)_elementStats.shock++;
                    ApplyElementStatus(a,u);
                }
            }
            if(a.mist&&a.until<timer)a.mist=false;
            if(a.mist&&a.check<=timer){
                a.check=timer+_elements.mistInterval;
                foreach(var u in Nearby(a.at,a.rad))if(Live(u))EnterElementMist(a,u);
            }
            // Hold the last serial until the next cast so late multi-hits cannot emit twice.
            // Older volleys have a short grace period for arrows in flight.
            bool pendingQuake=a.ready&&a.Has(ElRock)&&!a.rocked;
            if(age>6.2f&&uses[a.slot]!=a.serial&&!a.pendingSelf&&!a.mist&&!pendingQuake)
                _elActions.RemoveAt(i);
        }
        foreach(var e in mob){
            if(!Live(e)||!_elMarks.TryGetValue(e,out var m))continue;
            if(m.shade>0&&timer>=m.shade){
                m.shade=0;
                LineFx(e.p+Y*1.8f-X*.88f,e.p+X*.88f+Y*.2f,.15f,_elementColors[ElShadow],.24f);
                if(ElDamage(e,ElShadow,m.shadePower)>0)_elementStats.turn++;
                m.shadePower=0;
            }
            if(m.burn>0&&m.fireAt<=Min(timer,m.burn)+.0001f){
                m.fireAt+=_elements.burnInterval;
                if(ElDamage(e,ElFire,m.power)>0)_elementStats.fire++;
            }
        }
    }
    float ElemSlow(Unit u){
        if(!_elMarks.TryGetValue(u,out var m)||m.frost<=timer)return 1;
        return 1-(u.kind==4?_elements.bossSlowPercent:_elements.slowPercent)*.01f;
    }
    float ElemWeaken(Unit u,float damage){
        if(!_elMarks.TryGetValue(u,out var m)||m.weaken<=timer)return damage;
        float less=damage*_elements.weakenPercent*.01f*(u.kind==4?.5f:1);
        if(h.iframe<=0&&h.hp>0)_elementStats.reduced++;
        return damage-less;
    }
    // Light is separate from the regular blessing shield. It cannot trigger shield blessings.
    bool ElemAbsorb(ref float damage){
        if(_elShieldEnd<=timer||_elShield<=0||damage<=0)return false;
        float absorbed=Min(_elShield,damage);
        _elShield-=absorbed;damage-=absorbed;
        _elementStats.absorbed+=absorbed;
        if(damage>0)return false;
        h.iframe=.54f;
        Popup(h.p+Y,"光盾",_elementColors[ElLight],false);
        return true;
    }
    void ElemWound(float damage){
        if(damage<=0)return;
        _elWound=damage;
        _elHurtEnd=timer+_elements.woundSeconds;
    }
}
