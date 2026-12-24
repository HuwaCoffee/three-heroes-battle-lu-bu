using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // Each seat owns one instance of the existing combat state. Only the camera instance
    // receives Unity callbacks. The other two live on inactive objects and are stepped explicitly.
    readonly Ash[] _fighters=new Ash[3];
    readonly Unit[] _hostiles=new Unit[Party.MaxFoes];
    readonly Ailments[,] _ailments=new Ailments[3,Party.MaxFoes];

    Ash Seat(int id,int kind)
    {
        if(_fighters[id]!=null && _fighters[id].role!=kind)ReleaseSeat(id);
        if(_fighters[id]!=null)return _fighters[id];
        Ash c=this;
        if(id!=MySeat){
            var obj=new GameObject("Coop seat "+id);
            obj.SetActive(false);
            c=obj.AddComponent<Ash>();
            c._inRoom=true;c.cam=cam;c._audioOwner=this;c.voices=voices;c.clips=clips;
            c.dark=dark;c.glow=glow;c.fx=fx;c.nums=nums;c.mob=mob;
        }
        c._seat=id;c._cues=_cues;c._recording=_link.Host;
        c.role=kind;c.h=new Unit(0,new V((id-1)*2.6f,0,-2.4f),kind);
        c.got.Clear();c.InitGrowth();c.walk=V.zero;c.mouseAim=false;c.second=false;
        c.timer=c.hold=c.lastHit=c.shake=c.flash=c.flare=c.shakeZoom=c.hitred=0;
        c.kills=c.chain=c.slashes=0;c.clean=c.saved=c.automatic=false;c.finale=0;
        Array.Clear(c.amount,0,4);Array.Clear(c.hits,0,4);Array.Clear(c.uses,0,4);
        _fighters[id]=c;
        for(int j=0;j<Party.MaxFoes;j++)_ailments[id,j]=new Ailments();
        return c;
    }
    void ReleaseSeat(int id)
    {
        var c=_fighters[id];if(c==null)return;
        c.allies.Clear();c.ClearThrown();c.StopBlade();c.h.rig.Dispose();c.h=null;
        if(c!=this)Destroy(c.gameObject);
        _fighters[id]=null;
    }
    void SyncTeam()
    {
        foreach(var c in _fighters)if(c!=null){
            c.boss=boss;c.allies.Clear();
            foreach(var other in _fighters)if(other!=null && c!=other)c.allies.Add(other.h);
        }
    }
    void DisposeFoes()
    {
        mob.Clear();boss=null;
        for(int i=0;i<_hostiles.Length;i++){
            _hostiles[i]?.rig.Dispose();_hostiles[i]=null;
        }
    }
    void CoopClear()
    {
        if(!_drawScene)return;
        for(int i=0;i<3;i++)ReleaseSeat(i);
        DisposeFoes();ClearFX();_court.localScale=V.one;_drawScene=false;_recording=false;_cues.Clear();
    }
    void SceneFor(int cycle,int wave)
    {
        if(_drawScene && cycle==_shownCycle && wave==_shownWave)return;
        if(!_drawScene || cycle!=_shownCycle){
            CoopClear();Clear();_drawScene=true;practice=false;
            _court.localScale=new V(TeamScale,1,TeamScale);
            cam.transform.rotation=Quaternion.Euler(48,0,0);
            cam.transform.position=-cam.transform.forward*37;
        }
        DisposeFoes();ClearFX();
        _poseTick=-1;_shownCycle=cycle;_shownWave=wave;_awaitUp=true;_pick=0;
        if(wave==1)Music("Watch");
        if(wave==Party.BossWave)Music("Pulse");
        Shader.SetGlobalFloat("_Night",wave==Party.BossWave?.7f:.2f);
        for(int i=0;i<3;i++)for(int j=0;j<Party.MaxFoes;j++)_ailments[i,j]=new Ailments();
        foreach(var c in _fighters)if(c!=null){
            if(c.high||c.h.act==6)c.lockUntil=c.timer+2;
            c.ClearThrown();c.ResetRoom();
        }
    }
    void BeginWave(int wave)
    {
        round=wave;ResetReward();
        h.act=0;h.dash=h.hurt=hold=0;h.jump=h.recoverWalk=false;h.v=V.zero;
        h.hp=Min(h.max,(h.hp<=0?40:h.hp)+70);h.iframe=.75f;
        Array.Clear(cd,0,cd.Length);
    }
    sealed partial class Party
    {
        internal const int Waiting=0,Fight=1,Pick=2,Won=3,Lost=4;
        internal const int MaxFoes=12;
        internal int Stage,Wave,Kills,Cycle,Tick;
        internal readonly Body[] Players={new(),new(),new()};
        internal readonly Body[] Foes=new Body[MaxFoes];
        internal int Count {get{int n=0;foreach(var p in Players)if(p.Active)n++;return n;}}
        internal int Left {get{int n=0;foreach(var e in Foes)if(e.Active)n++;return n;}}
        readonly Ash world;
        internal Party(Ash owner){world=owner;for(int i=0;i<MaxFoes;i++)Foes[i]=new Body();}
        internal sealed class Body
        {
            internal bool Active,Down,Rescued;
            internal int Group,Rescue;
            internal int Kind,Choice,Damage,LastPacket,Elapsed,HitAt,Duration,Cool;
            internal V Target;
            internal Thrown exit;
            internal CombatInput Input;
            internal Unit unit;
            internal Ash fighter;
            internal V P=>unit?.p??V.zero;
            internal int Hp=>Max(0,CeilToInt(unit?.hp??0));
            internal int MaxHp=>CeilToInt(unit?.max??0);
            internal int Action=>unit?.act??0;
            internal float Energy=>fighter.spirit;
            internal float Special=>Max(0,fighter.cd[1]);
            internal float Dodge=>Max(0,fighter.cd[3]);
        }
        internal void Occupy(int id,bool connected)
        {
            int kind=id;
            if(connected)for(int j=0;j<3;j++)if(!Array.Exists(Players,p=>p.Active&&p.Kind==j)){kind=j;break;}
            // A replacement player cannot inherit either side of an interrupted rescue.
            for(int i=0;i<Players.Length;i++)_rescueHeld[id,i]=_rescueHeld[i,id]=0;
            world.ReleaseSeat(id);
            var p=Players[id]=new Body{Active=connected,Kind=kind};
            if(Stage==Waiting)return;
            if(connected){
                p.fighter=world.Seat(id,kind);p.unit=p.fighter.h;p.fighter.BeginWave(Wave);
                if(Stage==Pick)p.fighter.PrepareDrop();
            }
            world.SyncTeam();
        }
        internal void Begin()
        {
            Cycle++;Wave=Kills=FightTicks=0;
            foreach(var p in Players)p.Damage=0;
            NextWave();
        }
        void NextWave()
        {
            Stage=Fight;Wave++;world.SceneFor(Cycle,Wave);
            for(int id=0;id<3;id++){
                var p=Players[id];if(!p.Active)continue;
                p.fighter=world.Seat(id,p.Kind);p.unit=p.fighter.h;
                p.fighter.BeginWave(Wave);p.Input=default;p.Choice=0;p.Down=false;
            }
            for(int i=0;i<MaxFoes;i++)Foes[i]=new Body();
            StartTrialWave();
            world.SyncTeam();
        }
        internal void Input(int index,CombatInput input,int option,int wave,int cycle)
        {
            var p=Players[index];if(!p.Active||wave!=Wave||cycle!=Cycle)return;
            if(Stage==Waiting && option>=1&&option<=3)p.Kind=option-1;
            if(Stage==Pick){
                if(p.Choice!=0)return;
                var c=p.fighter;
                if(c._rewardOpen){
                    if(option>=1&&option<=3&&c.ClaimDrop(option-1))p.Choice=option;
                    return;
                }
                // Keep only walking input between waves. Never accept an open and a claim together.
                p.Input=new CombatInput{keys=input.keys&15};p.LastPacket=Tick;
                if((input.pressed&CombatInput.Interact)!=0)c.InteractDrop();
                return;
            }
            if(Stage!=Fight||p.Hp<=0)return;
            // A release and another press can both arrive before the next simulation step.
            if((p.Input.keys&CombatInput.Interact)!=0&&(input.keys&CombatInput.Interact)==0)
                for(int i=0;i<Players.Length;i++)_rescueHeld[index,i]=0;
            input.pressed|=p.Input.pressed;
            p.Input=input;p.LastPacket=Tick;
        }
        internal Body Near(V pos)
        {
            Body best=null;float dist=float.MaxValue;
            foreach(var e in Foes)if(e.Active&&(pos-e.P).sqrMagnitude<dist)
            {best=e;dist=(pos-e.P).sqrMagnitude;}
            return best;
        }
        internal static float Radius(int kind)=>kind==1?1.9f:kind==2?1.7f:kind==3?3.1f:4.1f;

        // Ailment timers and on-kill effects belong to the caster, HP and displacement are shared.
        void Activate(int id)
        {
            for(int j=0;j<MaxFoes;j++)if(Foes[j].Active)Foes[j].unit.state=world._ailments[id,j];
        }
        internal void Step()
        {
            Tick++;
            if(Stage==Pick){
                foreach(var p in Players)if(p.Active&&p.Choice==0)
                    p.fighter.ApproachDrop(1f/60,Tick-p.LastPacket>30?0:p.Input.keys);
                if(!Array.Exists(Players,p=>p.Active&&p.Choice==0))NextWave();
                return;
            }
            if(Stage!=Fight)return;
            FightTicks++;
            foreach(var e in world.mob){e.pulling=false;e.controlTime=Tick/60f;}
            for(int i=0;i<3;i++){
                var p=Players[i];if(!p.Active||p.Hp<=0)continue;
                Activate(i);
                if(Tick-p.LastPacket>30)p.Input=default;
                var c=p.fighter;
                c.ApplyCombat(p.Input);p.Input.pressed=0;
                float dt=1f/60;
                if(c.hold>0){c.hold-=dt;dt*=.12f;}
                for(int sub=0;sub<2;sub++){
                    float s=dt*.5f;
                    c.timer+=s;c.lastHit-=s;c.noticeT-=s;c.shake*=Exp(-11*s);
                    c.UpdateThrown(s);c.Player(s);c.Spells(s);
                    foreach(var e in world.mob)if(Live(e))c.TickStatus(e,s);
                }
            }
            for(int j=0;j<MaxFoes;j++)if(Foes[j].Active&&Foes[j].Hp>0)EnemyStep(Foes[j],j);
            foreach(var c in world._fighters)if(c!=null&&c.h.hp>0&&c.high)c.GuardHigh();
            for(int j=0;j<MaxFoes;j++){
                var e=Foes[j];if(!e.Active||e.Hp>0)continue;
                for(int i=0;i<3;i++)if(Players[i].Active){Activate(i);Players[i].fighter.OnFallen(e.unit);}
                e.Active=false;Kills++;world.mob.Remove(e.unit);world._hostiles[j]=null;
                var owner=e.unit.finisher;
                if(owner!=null&&(e.unit.launchDistance>0||e.unit.deathPush>0))
                    e.exit=owner.ThrowDefeated(e.unit,owner.h.p,e.unit.deathPush);
                else e.unit.rig.Dispose();
            }
            foreach(var p in Players)if(p.Active){
                var a=p.fighter.amount;p.Damage=a[0]+a[1]+a[2]+a[3];
            }
            Activate(0);
            foreach(var u in world.mob){
                u.teamMarks=0;
                for(int i=0;i<3;i++)if(Players[i].Active&&Players[i].Hp>0)
                    u.teamMarks|=StatusMarks(world._ailments[i,u.foeIndex],Players[i].fighter.timer);
            }
            if(Wave==BossWave&&!Foes[0].Active){
                Stage=Won;
                foreach(var e in Foes)e.Active=false;
                world.DisposeFoes();world.SyncTeam();
            }else if(Wave!=BossWave&&Remaining==0){
                Stage=Pick;
                world.ClearFX();
                foreach(var p in Players)if(p.Active){
                    p.Input=default;p.Down=false;p.Rescue=0;
                    p.fighter.PrepareDrop();
                }
            }else{
                FireStep();
                RescueStep();
                if(!Array.Exists(Players,p=>p.Active&&p.Hp>0))Stage=Lost;
                else Reinforcements();
            }
            if(Stage!=Fight)BrandCount=BrandTicks=0;
        }
        void EnemyStep(Body e,int index)
        {
            var u=e.unit;
            const float dt=1f/60;
            u.Tick(dt,TeamScale);u.p=world.ClampArena(u.p);
            if(e.Cool>0)e.Cool--;
            if(u.freeze>0||u.stun>0){
                if(u.freeze>dt)u.freeze-=dt;else world.Thaw(u);
                u.act=0;u.run=0;return;
            }
            Body target=null;float distance=float.MaxValue,slow=1;
            for(int i=0;i<3;i++){
                var p=Players[i];if(!p.Active||p.Hp<=0)continue;
                u.state=world._ailments[i,index];
                slow=Min(slow,p.fighter.SlowFactor(u)*p.fighter.QuakeSpeed(u));
                float d=Dist(u.p,p.P);if(d<distance){distance=d;target=p;}
            }
            if(target==null)return;
            bool mage=e.Kind==2,king=e.Kind==4;
            float r=Radius(e.Kind);
            if(u.act==0){
                if(distance>.01f)u.d=(target.P-u.p).normalized;
                V before=u.p;
                float speed=king?(Batch==2?4.15f:3.6f):e.Kind==3?2.15f:mage?2.45f:2.65f+Wave*.08f;
                bool chase=!u.pulling&&u.pushTime<=0&&distance>(mage?7.5f:r*.74f);
                u.Walk(dt,chase?u.d*(speed*slow):V.zero);
                if(king)foreach(var c in world._fighters)if(c!=null&&c.h.hp>0&&c.InsideHigh(u.p)&&!c.InsideHigh(before))u.p=before;
                if(e.Cool==0&&distance<(mage?9:r)){
                    e.Target=mage?target.P:u.p;e.Duration=king?80:65;e.HitAt=king?48:e.Kind==3?41:mage?39:29;e.Elapsed=0;
                    u.Start(e.Kind>=3?5:1,e.Duration*dt);u.target=e.Target;
                    e.Cool=king?120-16*Batch:mage?128:103;
                }
                if(!u.pulling)foreach(var other in world.mob)if(other!=u&&Dist(other.p,u.p)<1.1f)
                    u.p+=(u.p-other.p).normalized*.021f;
                u.p=world.ClampArena(u.p);return;
            }
            if(++e.Elapsed>=e.Duration){u.act=0;return;}
            if(e.Elapsed!=e.HitAt)return;
            for(int i=0;i<3;i++){
                var p=Players[i];
                if(!p.Active||p.Hp<=0||world._ailments[i,index].shock<=p.fighter.timer)continue;
                Activate(i);p.fighter.Discharge(u);
            }
            u.fired=true;world.Ring(e.Target,r,danger,.3f);world.Play("Weight1",.3f);
            for(int i=0;i<3;i++){
                var p=Players[i];
                if(!p.Active||p.Hp<=0||Dist(e.Target,p.P)>r||!mage&&p.fighter.InsideHigh(p.P))continue;
                Activate(i);p.fighter.Hurt(StrikeDamage(e.Kind),e.Target);
            }
        }
    }
    Unit AddFoe(int id,int kind,V position)
    {
        var e=_hostiles[id]=new Unit(kind,position){foeIndex=id};mob.Add(e);
        if(kind==4)boss=e;
        return e;
    }
}
