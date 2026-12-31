using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    bool _forgeHammerSaved,_forgeHammerSecond,_forgeEarly,_forgePartnerGuard;
    float _forgeRepeatTime,_forgeFlightLeft;
    V _forgeRepeatDir,_forgeGravity,_forgeFlightDir;
    Unit _forgeLaunched;
    readonly HashSet<Unit> _forgeKnocked=new();
    sealed class ForgeField{
        public V at,dir;
        public float radius,period,first;
        public int count,beats;
        public bool strip;
        public bool Contains(V point){
            if(!strip)return Dist(point,at)<=radius;
            V delta=point-at;
            float along=V.Dot(delta,dir);
            return along>=0&&along<=8&&Abs(V.Dot(delta,Turn(dir,90)))<=radius;
        }
    }
    ForgeField _forgeField;
    void ForgeHammerReset(){
        _forgeHammerSaved=_forgeHammerSecond=_forgeEarly=_forgePartnerGuard=false;
        _forgeRepeatTime=_forgeFlightLeft=0;_forgeField=null;_forgeLaunched=null;_forgeKnocked.Clear();
    }
    void ForgeHammerFace(){
        _forgeEarly=false;
        V dir=(mouseWorld-h.p).normalized;
        _forgeGravity=ClampArena(h.p+(dir==V.zero?h.d:dir)*1.5f);
    }
    V ForgePullCenter=>Ft(1,"HE2B")?_forgeGravity:h.p;
    void ForgeHammerStrike(bool repeat){
        if(!repeat){
            reverseNext=!reverseNext;
            if(Ft(0,"HQ2")){
                _forgeHammerSecond=true;_forgeRepeatTime=timer+.2f;_forgeRepeatDir=h.d;
            }
        }
        V facing=h.d;
        if(repeat){
            facing=_forgeRepeatDir;
            if(Ft(0,"HQ2A")&&walk.sqrMagnitude>.01f)
                facing=Turn(facing,Clamp(V.SignedAngle(facing,walk,Y),-120,120));
            h.d=facing;
        }
        float charge=h.hammerCharge;
        bool heavy=Ft(0,"HQ1"),paired=Ft(0,"HQ2"),shock=heavy&&charge>=.999f&&Ft(0,"HQ1B");
        float range=basicForm.range*HammerRangeScale(charge);
        float arc=HammerArc*ForgeRadius(0);
        float damage=heavy?Lerp(basicForm.power,P("H03",1),charge):basicForm.power*(paired?.6f:1);
        float push=paired?0:HammerPush*(shock?1:1+charge);
        float minCos=Cos(arc*Deg2Rad*.5f);
        if(repeat)Arc(h.p+Y*.81f,facing,range,gold,.17f);
        Volley trace=new();swing=basicForm;
        bool mayLaunch=repeat&&Ft(0,"HQ2B")&&V.Dot(walk,facing)>.5f;
        foreach(var e in Nearby(h.p,range)){
            if(!Live(e))continue;
            V delta=e.p-h.p;
            if(delta.magnitude>(heavy?.001f:.8f)&&V.Dot(delta.normalized,facing)<minCos)continue;
            Direct(e,0,damage,basicForm.proc,first:!trace.connected,push:push,secondHit:repeat);
            if(!repeat)Connect(trace);
            else trace.connected=true;
            if(mayLaunch&&e.kind<=2){
                mayLaunch=false;
                if(!Live(e)){
                    // Ordinary first-wave foes often die to the second beat.
                    // They should still travel and hit the enemy behind them.
                    e.launchDistance=3;e.launchDir=facing;e.launchPower=80*ForgeDamage(0);
                    continue;
                }
                _forgeLaunched=e;_forgeFlightDir=facing;_forgeFlightLeft=3;
                e.act=0;e.stun=.24f;e.v=V.zero;_forgeKnocked.Clear();
            }
        }
        if(trace.connected)Play(repeat?"Weight1":"Weight0",.83f,.98f);
        if(charge>.30f)Rocks(h.p+facing*range*.68f,range*.5f,11);
        if(shock){
            Ring(h.p,3,gold,.26f);Rocks(h.p,2.1f,14);
            foreach(var e in Nearby(h.p,3))Extra(e,60*ForgeDamage(0));
        }
    }
    void ForgeHammerTick(float dt){
        if(_forgeHammerSecond){
            if(h.act!=1||h.dash>0)_forgeHammerSecond=false;
            else{
                if(Ft(0,"HQ2A")&&walk.sqrMagnitude>.01f&&V.Dot(_forgeRepeatDir,walk)<.995f)_forgeTurnHammer=true;
                if(timer+.00001f>=_forgeRepeatTime+(_forgeTurnHammer?.10f:0)){
                    _forgeHammerSecond=false;ForgeHammerStrike(true);
                }
            }
        }
        if(_forgeFlightLeft>0&&Live(_forgeLaunched)){
            Unit u=_forgeLaunched;V before=u.p;
            float travel=Min(_forgeFlightLeft,dt*16);_forgeFlightLeft-=travel;
            u.p=ClampArena(u.p+_forgeFlightDir*travel);
            if(Dist(before,u.p)<travel-.001f)_forgeFlightLeft=0;
            LineFx(before+Y*.7f,u.p+Y*.7f,.18f,gold,.14f);
            foreach(var e in Nearby(u.p,.94f))if(e!=u&&_forgeKnocked.Add(e))Extra(e,80*ForgeDamage(0));
        }
    }
    bool _forgeTurnHammer;

    void ForgeMakeField(){
        bool strip=Ft(1,"HE3A");
        float duration=_forgeTuning.tremor.y+ForgeTime(1),period=Max(.08f,_forgeTuning.pulseSeconds);
        _forgeField=new ForgeField{at=h.p,dir=h.d,strip=strip,radius=(strip?1:_forgeTuning.tremor.x)*ForgeRadius(1),
            period=period,first=timer,count=Max(1,FloorToInt(duration/period+.0001f))};
    }
    void ForgeBeat(int beats){
        var f=_forgeField;
        float ratio=_forgeTuning.tremor.z*ForgeDamage(1);
        foreach(var enemy in mob){
            if(!Live(enemy)||!f.Contains(enemy.p))continue;
            for(int n=0;n<beats&&Live(enemy);n++)Extra(enemy,ratio);
            Spray(enemy.p+Y*.3f,gold,3,1.6f);
        }
        if(f.strip)LineFx(f.at+Y*.11f,ClampArena(f.at+f.dir*8)+Y*.11f,.15f*beats,gold,.15f);
        else Ring(f.at,f.radius,beats>1?ivory:gold,.24f);
    }
    void ForgeTremorTick(){
        var f=_forgeField;
        while(f.beats<f.count&&timer+.00001f>=f.first+(f.beats+1)*f.period){
            ForgeBeat(1);f.beats++;
        }
        if(f.beats>=f.count)_forgeField=null;
    }
    void ForgeCollect(){
        int n=Min(3,_forgeField.count-_forgeField.beats);
        if(n>0){ForgeBeat(n);Tell("收震   ·   结算 "+n+" 次",2,.85f);}
        _forgeField=null;
    }
    void ForgeWardAlongPath(){
        if(_forgePartnerGuard||!Ft(2,"HR1B")||!Live(_forgeCompanion)||h.phase>SunHit+.02f)return;
        if(Dist(_forgeCompanion.p,h.p)>1.2f)return;
        _forgePartnerGuard=true;_forgeBuddyShieldEnd=timer+2;_forgeBuddyShield=_forgeCompanion.max*.05f;
        Popup(_forgeCompanion.p+Y*1.5f,"沿途接应",jade,false);
    }
    float ForgeHealAt(int i)=>Ft(2,"HR1A")?SunHit*h.duration+i*ultimate.period:(i+1)*ultimate.period;
}
