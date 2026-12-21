using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // A choice belongs to the run, while visited flags belong to physical beacons.
    // Reversing the route still offers the three tiers in order.
    readonly bool[] _collected=new bool[3];
    readonly int[] _tides=new int[3];
    int _tier,_pendingBank;
    bool Attuned(int tier,int option)=>_tier>tier&&_tides[tier]==option;
    void ResetTides(){
        System.Array.Clear(_collected,0,_collected.Length);
        _tier=0;_pendingBank=-1;_roadHint=null;
    }
    int NearBeacon(){
        if(night||onBridge||_tier>=3)return -1;
        for(int i=0;i<Beacons.Length;i++)
            if(!_collected[i]&&(hero-Beacons[i]).sqrMagnitude<212*212&&Visible(hero,Beacons[i]))return i;
        return -1;
    }
    void OpenTide(){
        if(page!=Page.Run||mapOpen)return;
        _pendingBank=NearBeacon();
        if(_pendingBank<0)return;
        Open(Page.Tide);Sound(5);
    }
    void TakeTide(int option){
        if(page!=Page.Tide||option<0||option>=3||_pendingBank<0||_pendingBank!=NearBeacon())return;
        var point=Beacons[_pendingBank];_collected[_pendingBank]=true;_pendingBank=-1;
        string label=TideName(_tier,option);
        int sockets=LinkCount;
        _tides[_tier++]=option;
        OnNewSocket(sockets);
        if(_tier==1&&option==0&&job==Job.Mage&&element==0)element=1;
        Open(Page.Run);inv=Max(inv,.65f);navRefresh=0;Guide(0);
        Ring(point,Mint,110,.36f);Burst(point,Gold,14,198);Sound(5);
        Tip("潮印 "+_tier+" / 3    "+label+"    ·    "+(_roadHint!=null?"前往"+_roadHint:"本局保留"));
    }

    // A cast outlives the swing when projectiles are still in flight. Family members share
    // hit sets. Secondary damage never calls WeaponHit, generates energy, or rolls relics.
    sealed class TideCast {
        public bool triggered;
        public int move;
        public HashSet<Enemy> bolts;
    }
    TideCast _swingTide;
    readonly List<Enemy> _jumped=new List<Enemy>(5);
    void ClearTideMotion(){
        _swingTide=null;_jumped.Clear();
    }
    void OpenTideStrike(int a){
        _swingTide=null;
        if(onBridge)return;
        var cast=_swingTide=new TideCast{move=a};
        if(job==Job.Mage)cast.bolts=new HashSet<Enemy>();
        if(_tier==0)return;
        if(Attuned(0,0)&&job!=Job.Mage){
            switch(job){
                case Job.Knight:
                    Fan(cast,face,a>=2?3:1,.33f,a>=2?34:21,495,865,26);break;
                case Job.Bard:
                    Fan(cast,face,3,.48f,18,367,700,31);break;
                case Job.Rogue:
                    Fan(cast,face,1,0,21,465,1190,15);break;
                case Job.Hunter:
                    Fan(cast,face,2,.24f,22,495,930,22);break;
            }
        }
        if(Attuned(1,2))Fan(cast,face,1,0,32,665,1120,21,true);
        if(Attuned(2,1)&&a>=2)Fan(cast,face,8,PI/4,29,425,765,18,true);
    }
    void Fan(TideCast cast,V direction,int count,float angle,float amount,float range,float speed,float size,bool gold=false){
        var hit=new HashSet<Enemy>();
        for(int k=0;k<count;k++){
            V d=Dir(Angle(direction)+angle*(k-(count-1)*.5f));
            shots.Add(new Shot{p=hero,v=d*speed,r=size,damage=amount,life=range/speed,ally=true,
                tide=cast,tideWave=true,struck=hit,affinity=gold?1:0});
        }
    }
    void ResolveCrest(Shot s,V from){
        V d=s.v.normalized;
        float travel=(s.p-from).magnitude;
        foreach(var e in mobs){
            if(e.hp<=0||s.struck.Contains(e))continue;
            V closest=from+d*Clamp(V.Dot(e.p-from,d),0,travel);
            if((e.p-closest).sqrMagnitude>(e.r+s.r)*(e.r+s.r)||!Visible(closest,e.p))continue;
            s.struck.Add(e);
            Damage(e,s.damage,d,40);
            TideContact(s.tide,e);
        }
    }
    void TideContact(TideCast cast,Enemy target){
        if(cast==null||cast.triggered||onBridge)return;
        cast.triggered=true;
        V p=target.p;
        if(Attuned(0,2)){
            Ring(p,Blue,235,.28f);
            foreach(var other in mobs){
                V delta=p-other.p;
                if(other==target||other.hp<=0||other.boss||other.captain||other.armour>0||
                   other.wind>0||other.charge>0||delta.sqrMagnitude>275*275||!Visible(p,other.p))continue;
                // Reuse collision-aware movement rather than teleporting across props.
                other.p=Slide(other.p,V.ClampMagnitude(delta*.56f,115));
                other.push=V.zero;
                Damage(other,16,face,0);
            }
        }
        if(Attuned(1,0))JumpArc(p,target,2,saltRoad.lightning,Blue);
        if(Attuned(1,1)){
            Area(p,160,saltRoad.impact);
            Ring(p,Coral,160,.22f);Burst(p,Gold,9,230);
        }
        if(Attuned(2,2)){
            skillCd=Max(0,skillCd-.42f);GainEnergy(4);
            GemFlash(p);
        }
        StoneContact(cast.move,target);
    }
    void GemFlash(V p)=>Effect(p,V.zero,Gold,.18f,26,4);
    void ArcFlash(V from,V to,Color colour,float seconds){
        fx.Add(new Fx{p=from,arcEnd=to,color=colour,kind=10,life=seconds,total=seconds});
    }
    Enemy NextArc(V origin,bool preferRelay=false){
        Enemy next=null;
        float limit=saltRoad.jumpRange*saltRoad.jumpRange,best=limit;
        bool relayFound=false;
        foreach(var g in mobs){
            float distance=(origin-g.p).sqrMagnitude;
            if(g.hp<=0||distance>=limit||_jumped.Contains(g)||!Visible(origin,g.p))continue;
            // In the middle of a line, prefer a relay over a nearer dead end.
            bool relay=false;
            if(preferRelay)foreach(var other in mobs){
                if(other==g||other.hp<=0||(other.p-g.p).sqrMagnitude>=limit||_jumped.Contains(other)||!Visible(g.p,other.p))continue;
                relay=true;break;
            }
            if(relayFound&&!relay||relay==relayFound&&distance>=best)continue;
            best=distance;next=g;relayFound=relay;
        }
        return next;
    }
    void JumpArc(V origin,Enemy first,int count,float damage,Color tone){
        if(onBridge)return;
        _jumped.Clear();
        if(first!=null)_jumped.Add(first);
        for(int i=0;i<count;i++){
            var next=NextArc(origin,i+1<count);
            if(next==null)break;
            _jumped.Add(next);
            ArcFlash(origin,next.p,tone,.21f);
            Damage(next,damage,Unit(next.p-origin,face),0);
            GemFlash(next.p);origin=next.p;
        }
    }
    void StepTides(float dt){
        if(!Attuned(2,0)||onBridge)return;
        foreach(var g in mobs){
            if(g.hp>0||g.emberSpent||g.boss)continue;
            g.emberSpent=true;_jumped.Clear();
            var other=NextArc(g.p);
            if(other==null)continue;
            ArcFlash(g.p,other.p,Coral,.29f);
            Damage(other,saltRoad.ember,Unit(other.p-g.p,face),35);
            if(other.hp<=0)other.emberSpent=true;
            Ring(other.p,Coral,81,.24f);Burst(other.p,Coral,9,193);
        }
    }
}
