using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    readonly Dictionary<Unit,int> _forgeMarks=new();
    readonly HashSet<Unit> _forgeSealed=new();
    Unit _forgeFirst,_forgeRend;
    bool _forgeBurst,_forgeChased,_forgeRetreat,_forgeCounter,_forgeStoredThird;
    bool _forgeCutReleased,_forgePerfect,_forgeLunging,_forgeCutReady;
    int _forgeRendHit,_forgeLastBurst,_forgeLastHits;
    float _forgeComboEnd,_forgeRendEnd,_forgeCounterAt,_forgeFullAt,_forgeStepAge,_forgeReleasedAt;
    V _forgeStepOrigin,_forgeOmniOrigin;
    void ForgeSwordReset(){
        _forgeMarks.Clear();_forgeSealed.Clear();_forgeFirst=_forgeRend=null;
        _forgeBurst=_forgeChased=_forgeRetreat=_forgeCounter=_forgeStoredThird=false;
        _forgeFullAt=_forgeComboEnd=_forgeRendEnd=_forgeCounterAt=_forgeReleasedAt=-1;
        _forgeCutReleased=_forgeCutReady=_forgePerfect=_forgeLunging=false;
        _forgeLastBurst=_forgeLastHits=0;
    }
    void ForgeSwordBegin(){
        _forgeCutReleased=!_forgeHeld;_forgeLunging=_forgeCutReady=_forgePerfect=false;
        _forgeFullAt=timer+h.release*h.duration;_forgeReleasedAt=_forgeCutReleased?timer:-1;
        if(Ft(3,"JD1A")&&timer<=_forgeQuickUntil){
            _forgeQuickUntil=-1;
            if(LightCut)h.release=Max(.06f/h.duration,h.release-.06f/h.duration);
        }
    }
    void ForgeSwordClock(float dt){
        if(_forgeRend!=null&&(!Live(_forgeRend)||timer>_forgeRendEnd))_forgeRend=null;
        if(h.act!=1||strikeIndex!=0||!Ft(0,"JQ2"))return;
        if(!_forgeHeld)_forgeCutReleased=true;
        if(_forgeCutReleased&&_forgeReleasedAt<0)_forgeReleasedAt=timer;
        if(timer+.00001f<_forgeFullAt)return;
        // Hold the contact pose without advancing the hit frame. Recovery time is unchanged.
        if(!_forgeCutReady){
            if(!_forgeCutReleased&&timer<_forgeFullAt+.6f){h.phase=h.release-.0001f;return;}
            _forgeCutReady=true;
            _forgePerfect=Ft(0,"JQ2B")&&_forgeReleasedAt>=_forgeFullAt-.0001f&&_forgeReleasedAt<=_forgeFullAt+.1501f;
            _forgeLunging=Ft(0,"JQ2A")&&V.Dot(walk,h.d)>.5f;
            _forgeStepOrigin=h.p;_forgeStepAge=0;
        }
        if(_forgeLunging){
            _forgeStepAge+=dt;h.p=ClampArena(_forgeStepOrigin+h.d*(1.5f*Clamp01(_forgeStepAge/.12f)));
            if(_forgeStepAge<.12f){h.phase=h.release-.0001f;return;}
        }
        h.phase=h.release;
    }
    float ForgeCutAngle=>Ft(0,"JQ2")&&_forgePerfect?70:Ft(0,"JQ3A")&&h.jump&&_forgeHeld?360:swing.angle;
    float ForgeCutRange=>Ft(0,"JQ3A")&&h.jump&&_forgeHeld?1.8f*ForgeRadius(0):swing.range;
    void ForgeSwordArc(){
        bool round=h.jump&&_forgeHeld&&Ft(0,"JQ3A");
        float arc=Min(360,ForgeCutAngle*ForgeRadius(0));
        float reach=ForgeCutRange,power=round?110:swing.power*(_forgePerfect?1.25f:1);
        var volley=new Volley();
        if(!h.jump)reverseNext=!reverseNext;
        if(Ft(0,"JQ3")){
            swordStep=(swordStep+1)%3;_forgeComboEnd=timer+2;
            _forgeStoredThird=false;
        }
        foreach(var e in Nearby(h.p,reach)){
            if(!Live(e))continue;
            V offset=e.p-h.p;
            if(arc<360&&offset.sqrMagnitude>.000001f&&V.Dot(h.d,offset.normalized)+.000001f<Cos(arc*.5f*Deg2Rad))continue;
            int n=Direct(e,0,power,swing.proc,first:!volley.connected);
            volley.dealt[e]=n;Connect(volley);
            if(e==_forgeRend&&timer<=_forgeRendEnd){
                _forgeRend=null;Echo(e,_forgeRendHit);Ring(e.p,.8f,fire,.16f);
            }
            if(swordStep==2&&Ft(0,"JQ3B"))_forgeStoredThird=true;
        }
        if(_forgePerfect)Popup(h.p+Y*2,"居合",jade,false);
        if(h.jump||Ft(0,"JQ2"))Ring(h.p,reach,_forgePerfect?jade:gold,.22f,round?V.zero:h.d);
        if(h.jump){Rocks(h.p,reach*.56f,10);shake=Max(shake,.09f);}
        if(!Ft(0,"JQ1"))return;
        void Wave(float degrees){
            shots.Add(new Bolt{volley=volley,origin=h.p,p=h.p,d=Turn(h.d,degrees),left=P("J02",1),factor=power});
        }
        if(Ft(0,"U03")){Wave(-7.5f);Wave(7.5f);}else Wave(0);
    }
    bool ForgeWaveStep(Bolt b,float dt){
        var v=b.volley;
        bool child=b.seeking!=null;
        if(child){
            if(!Live(b.seeking))return true;
            b.d=(b.seeking.p-b.p).normalized;
        }
        float step=Min(b.left,dt*P("J02",3));V next=b.p+b.d*step;
        b.p=ClampArena(next);b.left-=step;
        float width=P("J02",2)*.5f;
        if(child){
            if(Dist(b.p,b.seeking.p)<=.38f+.39f*b.seeking.size){
                Echo(b.seeking,RoundToInt(b.factor));
                return true;
            }
            return b.left<=.0001f||Dist(next,b.p)>.0001f;
        }
        foreach(var e in Nearby(b.p,width+1.1f)){
            if(!Live(e)||Dist(e.p,b.p)>width+.39f*e.size||v.counts.ContainsKey(e))continue;
            bool first=v.counts.Count==0;v.counts[e]=1;
            bool close=v.dealt.TryGetValue(e,out int basic);
            int damage=RoundToInt((close?basic:Power(b.factor,0,ForgeDamage(0)))*P("J02")*.01f);
            Echo(e,damage);
            if(!close&&Ft(0,"JQ1B")&&!v.forgeRend&&Live(e)){
                _forgeRend=e;_forgeRendEnd=timer+_forgeTuning.swordSplit.z;
                _forgeRendHit=damage;v.forgeRend=true;
            }
            if(!first||!Ft(0,"JQ1A"))continue;
            int branches=0;
            foreach(var target in Nearby(e.p,_forgeTuning.swordSplit.y)){
                if(e==target||!Live(target))continue;
                shots.Add(new Bolt{volley=v,origin=e.p,p=e.p,d=(target.p-e.p).normalized,seeking=target,
                    left=_forgeTuning.swordSplit.y,factor=damage*_forgeTuning.swordSplit.x*.01f});
                if(++branches==2)break;
            }
        }
        return b.left<=.0001f||Dist(next,b.p)>.0001f;
    }
    void ForgeOmniStart(){
        _forgeFirst=null;_forgeChased=false;_forgeLastBurst=_forgeLastHits=0;
        _forgeSealed.Clear();_forgeMarks.Clear();_forgeOmniOrigin=h.p;
        Unit target=Closest(h.p,ultimate.radius);
        _forgeRetreat=Ft(2,"JR2A")&&target!=null&&V.Dot(walk,(target.p-h.p).normalized)<-.4f;
    }
    bool ForgeCanFollow()=>Ft(2,"JR1A")&&!_forgeChased&&Live(_forgeFirst)&&strikeIndex<steps-2&&
        Dist(_forgeFirst.p,h.p)>ultimate.radius&&Dist(_forgeFirst.p,h.p)<=11;
    void ForgeOmniHit(Unit e){
        if(Ft(2,"JR2")){
            _forgeSealed.Add(e);e.act=0;e.phase=e.run=e.pushTime=e.stun=0;e.v=V.zero;e.pulling=false;
        }
        if(Ft(2,"JR1")&&!_forgeMarks.ContainsKey(e)){
            _forgeMarks.Add(e,0);
            _forgeFirst??=e;
        }
        Direct(e,2,ultimate.power,0);
    }
    void ForgeOmniEnd(){
        _forgeSealed.Clear();
        if(_forgeMarks.Count==0)return;
        // The strike that attaches a mark is counted at Hit, after mitigation.
        // Detonation is terminal. No allied hits, crit or bonus can multiply it again.
        _forgeBurst=true;
        foreach(var pair in _forgeMarks){
            Unit e=pair.Key;if(!Live(e))continue;
            int n=FloorToInt(pair.Value*_forgeTuning.markPercent*.01f+.5f);
            if(n<=0)continue;
            _forgeLastBurst+=Min(n,CeilToInt(e.hp));_forgeLastHits++;
            Ring(e.p,1.38f,gold,.24f);Spray(e.p+Y*.85f,fire,12,3.5f);
            uses[3]++;Hit(e,n,3,h.p,0);
        }
        _forgeBurst=false;_forgeMarks.Clear();_forgeFirst=null;
        if(_forgeLastHits>0)Tell("剑印爆裂    "+_forgeLastHits+" 名    追加 "+_forgeLastBurst+" 伤害",2,1.5f);
    }
}
