using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    sealed class Pyre {
        public V centre,velocity;
        public float radius,time,total,pulse,angle,flash;
        public bool orbit,spark;
        public bool Moving=>velocity.sqrMagnitude>0;
        public bool Main=>!Moving&&!spark;
        public readonly HashSet<Enemy> swept=new HashSet<Enemy>();
    }
    struct Scar {
        public V a,b;
        public float left;
    }
    struct Collapse {
        public V from,to;
        public float left,total,damage,radius;
        public bool sun;
    }
    readonly List<Pyre> _rings=new List<Pyre>(10);
    readonly List<Scar> _scars=new List<Scar>(32);
    readonly List<Collapse> _echoFire=new List<Collapse>(8);
    readonly HashSet<Enemy> _crossed=new HashSet<Enemy>();
    readonly HashSet<Pyre> _rekindled=new HashSet<Pyre>();
    V _tripStart,_recall,_qStart;
    float _backWindow,_backTravel,_fireTime,_rewardFlash,_coal,_flameAudio,_fireRecovery;
    bool _hotDash,_comingBack,_canMark,_qMoving;
    int _wheelSlot;
    int RingCount {
        get {int count=0;foreach(var ring in _rings)if(ring.Main)count++;return count;}
    }
    float DashProgress=>1-dash/(_comingBack?_backTravel:.156f);
    bool BackReady=>_backWindow>0&&dash<=0&&!onBridge&&(_recall-hero).sqrMagnitude<=365*365&&HookLane(hero,_recall);
    void ClearFireMotion(){
        _rings.Clear();_scars.Clear();_echoFire.Clear();_crossed.Clear();_rekindled.Clear();
        _fireTime=_backWindow=_backTravel=_rewardFlash=_coal=_flameAudio=_fireRecovery=0;
        _wheelSlot=0;_hotDash=_comingBack=_canMark=_qMoving=false;
        foreach(var g in mobs)ResetHeat(g);
        foreach(var g in resting)ResetHeat(g);
    }
    static void ResetHeat(Enemy g){
        g.fireStacks=0;g.nextHeat=g.nextTrail=0;g.leftAsh=false;
    }
    void FireHit(Enemy e,float amount){
        if(e.hp<=0)return;
        float before=e.hp+e.armour;
        float existing=e.flash;
        Damage(e,amount,V.zero,0,true);
        e.flash=Max(existing,amount<=firePath.pulse?.03f:.058f);
        _fireDamage+=Max(0,before-Max(0,e.hp)-e.armour);
    }
    void FireBlast(V at,float radius,float amount,float weight=1){
        if(onBridge||!OpenAt(at))return;
        bool hit=false;
        foreach(var e in mobs)if(e.hp>0&&(e.p-at).sqrMagnitude<=Pow(radius+e.r,2)&&Visible(at,e.p)){
            FireHit(e,amount);hit=true;
        }
        _fireBursts++;
        Strike(at,StrikeLight.Cinder,radius,HotAmber,.77f);
        Effect(at,V.zero,Gold,.32f,radius,15);
        Burst(at,FlameGold,8,282);
        if(hit){
            shake=Max(shake,2.2f*weight);
            if(weight>1)hitStop=Max(hitStop,.026f);
            if(_flameAudio<=0){Sound(11);_flameAudio=.13f;}
        }
    }
    void AddRing(V p,V velocity=default,bool spark=false){
        if(onBridge||!OpenAt(p))return;
        bool small=velocity.sqrMagnitude>0;
        int left=small?4:3;
        for(int i=_rings.Count-1;i>=0;i--){
            var other=_rings[i];
            if(other.Moving==small&&other.spark==spark&&--left==0){_rings.RemoveAt(i);break;}
        }
        bool orbit=!small&&!spark&&Learned(PathNode.Orbit);
        float seconds=small?.61f:spark?1.65f:FireDuration;
        var ring=new Pyre {
            centre=p,velocity=velocity,radius=firePath.radius*(small?.47f:spark?.65f:orbit?.80f:1),
            total=seconds,time=seconds,orbit=orbit,spark=spark,flash=.19f,
            angle=orbit?(_wheelSlot++%3)*PI*2/3:Repeat(_fireTime*1.8f,PI*2)
        };
        _rings.Add(ring);
        _firePeak=Max(_firePeak,RingCount);
    }
    void WakeAt(V start,bool canReturn){
        if(onBridge||!Burning||!OpenAt(hero))return;
        V dir=Unit(hero-start,face);
        bool hit=_crossed.Count>0;
        foreach(var e in mobs){
            if(e.hp<=0||(e.p-hero).sqrMagnitude>Pow(firePath.radius+e.r,2)||!CanHit(e))continue;
            hit=true;FireHit(e,firePath.impact);
        }
        AddRing(hero);NodeUsed(PathNode.Orbit);NodeUsed(PathNode.Fork);
        if(Learned(PathNode.Fork)){
            AddRing(hero,(Turn(dir)+dir*.37f)*462);
            AddRing(hero,(-Turn(dir)+dir*.37f)*462);
        }
        _canMark=canReturn&&Learned(PathNode.Step)&&(hero-start).sqrMagnitude>60*60;
        if(_canMark){
            NodeUsed(PathNode.Step);
            _recall=start;
            if(hit)PrimeBack();
        }
        Burst(hero,FlameGold,9,194);
        if(hit){shake=Max(shake,2.6f);Sound(7);}
    }
    void PrimeBack(){
        if(!_canMark||!HookLane(hero,_recall))return;
        _canMark=false;_backWindow=firePath.window;
    }
    bool UseBack(){
        if(!BackReady||(_recall-hero).sqrMagnitude<24*24)return false;
        _backTravel=(_recall-hero).magnitude/firePath.returnSpeed;
        return true;
    }
    void StartFireDash(bool returning){
        _backWindow=0;_comingBack=returning;_canMark=false;_qMoving=false;
        _hotDash=Burning&&!onBridge;
        _tripStart=hero;
        if(!_hotDash)return;
        _crossed.Clear();_rekindled.Clear();
        _fireRecovery=firePath.recovery;
        if(returning)_fireTurns++;
        Sound(10);
    }
    // Test the actual swept line, not just the endpoint. A crossing can hit each
    // target and ignite each previously laid ring at most once per leg.
    void TraceFire(V from,V to){
        if(!Burning||onBridge||(to-from).sqrMagnitude<.01f||!Visible(from,to))return;
        int k=_scars.Count-1;
        if(k>=0&&_scars[k].b==from&&(_scars[k].a-from).sqrMagnitude<42*42&&
           V.Dot(Unit(from-_scars[k].a,face),Unit(to-from,face))>.99f&&Visible(_scars[k].a,to)){
            var scar=_scars[k];scar.b=to;_scars[k]=scar;
        }else _scars.Add(new Scar{a=from,b=to,left=firePath.trailLife});
        foreach(var e in mobs){
            if(e.hp<=0||_crossed.Contains(e)||Segment(e.p,from,to,out float t)>e.r+32||
               !Visible(V.Lerp(from,to,t),e.p))continue;
            _crossed.Add(e);FireHit(e,firePath.crossing*(Attuned(0,1)?1.25f:1));Burst(e.p,FlameGold,7,235);
        }
        if(!Learned(PathNode.Echo)&&!Learned(PathNode.Flow))return;
        foreach(var ring in _rings){
            if(!ring.Main||_rekindled.Contains(ring)||Segment(ring.centre,from,to,out float u)>ring.radius||
               !Visible(V.Lerp(from,to,u),ring.centre))continue;
            _rekindled.Add(ring);ring.flash=.18f;
            if(_rekindled.Count==1&&Learned(PathNode.Flow)){
                dashCd=Max(0,dashCd-firePath.refund);_rewardFlash=.34f;
            }
            if(Learned(PathNode.Echo)){
                float delay=.046f+.078f*(_rekindled.Count-1);
                _echoFire.Add(new Collapse{from=ring.centre,to=ring.centre,left=delay,total=delay,
                    damage=firePath.echo,radius=ring.radius*1.36f});
            }
        }
    }
    void FinishFireDash(){
        if(_hotDash&&!onBridge)WakeAt(_tripStart,!_comingBack);
        _comingBack=_hotDash=false;
    }
    // Q keeps its profession's own movement rules and its normal gem binding.
    void BeginFireSkill(){
        _canMark=false;_backWindow=0;_qMoving=Burning&&!onBridge;
        _qStart=hero;_crossed.Clear();_rekindled.Clear();
    }
    void FireSkillStep(V from){
        if(_qMoving)TraceFire(from,hero);
    }
    void EndFireSkill(bool returnLeg=false){
        if(!_qMoving)return;
        _qMoving=false;
        if((hero-_qStart).sqrMagnitude<28*28||onBridge)return;
        if(returnLeg)_fireTurns++;
        WakeAt(_qStart,false);Sound(10);
    }
    void PerfectFire(){
        if(!Burning||dash<=0||onBridge||_coal>0)return;
        _coal=3.5f;
        Sound(7);Ring(hero,FlameGold,114,.22f);GainEnergy(5);
        Proc("完美闪避  ·  重击或追击清弹");
    }
    void FireFinish(Enemy e,int move){
        if(!Burning||onBridge||move<2)return;
        if(move==3)PrimeBack();
        if(_coal>0){
            _coal=0;
            foreach(var s in shots){
                V v=s.p-hero;
                if(!s.ally&&v.sqrMagnitude<250*250&&V.Dot(v,face)>0&&Visible(hero,s.p)){
                    s.life=0;Burst(s.p,Gold,5,174);
                }
            }
            FireBlast(e.p,150,firePath.flare);
        }
        if(move!=2||!Learned(PathNode.Finisher))return;
        int gathered=0;
        for(int i=_rings.Count-1;i>=0;i--){
            var w=_rings[i];
            if(!w.Main||(w.centre-e.p).sqrMagnitude>540*540||!Visible(w.centre,e.p))continue;
            float delay=.155f+.049f*gathered++;
            _echoFire.Add(new Collapse{from=w.centre,to=e.p,total=delay,left=delay,
                damage=firePath.sun,radius=149+gathered*12,sun=true});
            _rings.RemoveAt(i);
        }
        if(gathered>0){Proc("烈日坠落   × "+gathered);Sound(10);}
    }
    void FeedStone(V point){
        if(!Burning||onBridge)return;
        foreach(var ring in _rings)if(ring.Main&&(ring.centre-point).sqrMagnitude<=Pow(ring.radius+20,2)&&Visible(ring.centre,point)){
            ring.flash=.23f;ring.time=Min(ring.total,ring.time+.5f);
            FireBlast(point,134,firePath.resonate);
            Proc("宝石引燃  ·  火环续燃");return;
        }
    }
    void StepFire(float dt){
        if(!Burning)return;
        if(onBridge){if(_rings.Count+_scars.Count+_echoFire.Count>0||_hotDash||_backWindow>0||_coal>0)ClearFireMotion();return;}
        _fireTime+=dt;_backWindow-=dt;_rewardFlash-=dt;_coal-=dt;_flameAudio-=dt;
        // Keep a vulnerable interval even with both pursuit refunds and a crossed wheel.
        dashCd=Max(dashCd,_fireRecovery);_fireRecovery=Max(0,_fireRecovery-dt);
        if(dash<=0&&dashLink<=0&&attack!=3)_canMark=false;
        for(int i=_echoFire.Count-1;i>=0;i--){
            var c=_echoFire[i];c.left-=dt;
            if(c.left>0){_echoFire[i]=c;continue;}
            _echoFire.RemoveAt(i);FireBlast(c.to,c.radius,c.damage,c.sun?2.3f:1);
        }
        for(int i=_scars.Count-1;i>=0;i--){
            var scar=_scars[i];scar.left-=dt;
            if(scar.left<=0)_scars.RemoveAt(i);else _scars[i]=scar;
        }
        for(int i=_rings.Count-1;i>=0;i--){
            Pyre w=_rings[i];w.time-=dt;w.flash-=dt;w.pulse-=dt;
            if(w.time<=0){_rings.RemoveAt(i);continue;}
            V previous=w.centre;
            if(w.orbit){
                V target=hero+Dir(w.angle+_fireTime*firePath.spin)*(firePath.orbit*Smooth((w.total-w.time)/.22f));
                w.centre=Visible(hero,target)?target:hero;
            }
            if(w.Moving){
                V to=previous+w.velocity*dt;
                if(!HookLane(previous,to)){_rings.RemoveAt(i);continue;}
                w.centre=to;
                foreach(var e in mobs){
                    if(e.hp<=0||(e.p-to).sqrMagnitude>140*140||w.swept.Contains(e)||
                       Segment(e.p,previous,to,out float t)>w.radius+e.r||!Visible(V.Lerp(previous,to,t),e.p))continue;
                    w.swept.Add(e);FireHit(e,firePath.forkHit);w.flash=.12f;
                }
                continue;
            }
            if(w.pulse>0)continue;
            w.pulse+=firePath.interval;
            foreach(var e in mobs){
                float limit=e.r+w.radius;
                if(e.hp<=0||(e.p-w.centre).sqrMagnitude>limit*limit||!Visible(w.centre,e.p))continue;
                // One global heat tick per target in a short window, even with three overlapping wheels.
                if(e.nextHeat>runTime)continue;
                e.nextHeat=runTime+firePath.interval*.49f;
                FireHit(e,firePath.pulse);
                if(Learned(PathNode.Brand)&&++e.fireStacks>=3){
                    e.fireStacks=0;FireBlast(e.p,109,firePath.flare);
                }
            }
        }
        if(_scars.Count!=0)foreach(var e in mobs){
            if(e.hp<=0||e.nextTrail>runTime||(hero-e.p).sqrMagnitude>1500*1500)continue;
            foreach(var line in _scars){
                if(Segment(e.p,line.a,line.b,out float t)>e.r+21||!Visible(V.Lerp(line.a,line.b,t),e.p))continue;
                e.nextTrail=runTime+firePath.interval;
                FireHit(e,firePath.pulse);break;
            }
        }
        if(Learned(PathNode.Spread))foreach(var e in mobs){
            if(e.hp>0||e.boss||e.leftAsh)continue;
            e.leftAsh=true;
            for(int i=0;i<_rings.Count;i++){
                Pyre w=_rings[i];
                if(!w.Main||(e.p-w.centre).sqrMagnitude>Pow(e.r+w.radius,2)||!Visible(w.centre,e.p))continue;
                AddRing(e.p,default,true);break;
            }
        }
    }
}
