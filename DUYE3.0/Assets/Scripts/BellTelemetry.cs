using UnityEngine;
using V=UnityEngine.Vector2;

public partial class Dusk {
    // Game-clock seconds only. The original atGate counter in PlayCheck counts script steps.
    bool _traceRun;
    float _thirdWatchAt,_idleSpan,_idleTotal,_idleLongest,_noOfferTime;
    string _lastOffer;
    bool _routeEnded;
    bool LoggingRoute=>!_routeEnded&&(_traceRun||testing&&(_pathRun||_burnRun||_abCheck));

    void BeginBellLog(){
        _thirdWatchAt=-1;
        _idleSpan=_idleTotal=_idleLongest=_noOfferTime=0;
        _lastOffer=null;
    }
    void ObserveBell(float dt,V move){
        if(!LoggingRoute)return;
        if(!ByBell){_idleSpan=0;_lastOffer=null;return;}
        string offer=DetourResult;
        if(offer!=_lastOffer){
            Debug.Log($"BELL offer day={day} at={elapsed:F2} left={clock:F2} round={_watchRound} result={offer} site={sideTrip?.key??"-"} hp={health:F1} nodes={_pathCount}");
            _lastOffer=offer;
        }
        bool free=move.sqrMagnitude<.001f&&!mapOpen&&page==Page.Run&&marker==null&&attack<0&&dash<=0
            &&action==KnightAction.Free&&_watchLine.Count==0&&!CanRingBell&&Nearby()==null&&NearBeacon()<0;
        if(free)foreach(var e in mobs)if(e.hp>0&&e.alert&&!e.returning&&(e.p-hero).sqrMagnitude<850*850){free=false;break;}
        if(!free){_idleSpan=0;return;}
        _idleTotal+=dt;
        if(sideTrip!=null&&health>life*.45f){_idleSpan=0;return;}
        _noOfferTime+=dt;
        _idleSpan+=dt;
        _idleLongest=Mathf.Max(_idleLongest,_idleSpan);
    }
    void FinishBellLog(){
        if(LoggingRoute)Debug.Log($"BELL summary day={day} third={_thirdWatchAt:F2} idle={_idleTotal:F2} noOffer={_noOfferTime:F2} longest={_idleLongest:F2} last={_lastOffer??"-"}");
    }
}
