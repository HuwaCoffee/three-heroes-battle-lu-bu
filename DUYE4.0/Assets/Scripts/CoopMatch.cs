using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // Each seat owns one instance of the existing combat state. Only the camera instance
    // receives Unity callbacks. The other two live on inactive objects and are stepped explicitly.
    readonly Ash[] _fighters=new Ash[3];
    readonly Unit[] _hostiles=new Unit[Party.WorldSlots];
    readonly Ailments[,] _ailments=new Ailments[3,Party.WorldSlots];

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
        c._seat=id;c._party=_party;c._cues=_cues;c._recording=_link.Host;
        c.role=kind;c.h=new Unit(0,new V((id-1)*2.6f,0,-2.4f),kind);
        c.got.Clear();c.InitGrowth();c.walk=V.zero;c.mouseAim=false;c.second=false;
        c.timer=c.hold=c.lastHit=c.shake=c.flash=c.flare=c.shakeZoom=c.hitred=0;
        c.kills=c.chain=c.slashes=0;c.clean=c.saved=c.automatic=false;c.finale=0;
        c._lastAidBeat=-1;c._aidAt=-1;c._aidBefore=c._aidForce=0;
        Array.Clear(c.amount,0,4);Array.Clear(c.hits,0,4);Array.Clear(c.uses,0,4);
        _fighters[id]=c;
        for(int j=0;j<_hostiles.Length;j++)_ailments[id,j]=new Ailments();
        return c;
    }
    void ReleaseSeat(int id)
    {
        var c=_fighters[id];if(c==null)return;
        c.allies.Clear();c.ClearThrown();c.StopBlade();c.h.rig.Dispose();c.h=null;
        if(c.InCourt)c.wh=null;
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
        _lastWorldPhase=-1;
        if(wild!=null)WildStop();
        CourtLeave();
        for(int i=0;i<3;i++)ReleaseSeat(i);
        _ambientAid=default;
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
        for(int i=0;i<3;i++)for(int j=0;j<_hostiles.Length;j++)_ailments[i,j]=new Ailments();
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
        internal bool MarketTrial;
        internal readonly Body[] Players={new(),new(),new()};
        internal Body[] Foes=new Body[MaxFoes];
        internal int Count {get{int n=0;foreach(var p in Players)if(p.Active)n++;return n;}}
        internal int Left {get{int n=0;foreach(var e in Foes)if(e.Active)n++;return n;}}
        readonly Ash world;
        internal Party(Ash owner){world=owner;for(int i=0;i<MaxFoes;i++)Foes[i]=new Body();}
        internal sealed class Body
        {
            internal Relic keepsake;
            internal bool Active,Down,Ready;
            internal int Group,RescueUntil,Tier,ReliefAt;
            internal V DownAt;
            internal float Rescue,AtLastHit;
            internal bool CanRescue=>Active&&Down&&Hp==0;
            internal void ClearRescue(){AtLastHit=Rescue=0;RescueUntil=0;}
            internal int Kind,Choice,Damage,LastPacket,Elapsed,HitAt;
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
            // Progress belongs to the casualty. A new occupant starts with a fresh Body.
            if(!connected&&MarketTrial&&world._courtMarket!=null&&world._fighters[id]?.Gear!=null)
                world._courtMarket.reserves[id]=Min(DB.start,world._fighters[id].Gear.cash);
            if(!connected&&Expedition&&world.wild!=null){
                world.wild.pins[id]=V.zero;world.wild.ages[id]=0;
                if(world._fighters[id]?.Gear!=null)world.wild.reserves[id]=Min(DB.start,world._fighters[id].Gear.cash);
            }
            world.ReleaseSeat(id);
            var p=Players[id]=new Body{Active=connected,Kind=kind};
            if(Stage==Waiting)return;
            if(connected){
                p.fighter=world.Seat(id,kind);p.unit=p.fighter.h;p.fighter.BeginWave(Wave);
                if(Expedition)world.WildJoin(id);
                if(MarketTrial)world.CourtJoin(id);
                else if(Stage==Pick)p.fighter.PrepareDrop();
            }
            world.SyncTeam();
        }
        internal ushort RoomNumber=(ushort)new System.Random().Next(10000,65536);
        internal const int ReadyOn=4,ReadyOff=5;
        internal bool CanStart=>Stage==Waiting&&Count==3&&Players[1].Ready&&Players[2].Ready;
        internal void Regroup(){
            if(Stage!=Won&&Stage!=Lost)return;
            Stage=Waiting;Wave=0;MarketTrial=false;
            foreach(var p in Players){p.Ready=false;p.Choice=0;p.Input=default;p.unit=null;p.fighter=null;}
            world.ReturnToLobby();
        }
        internal void Begin(bool market=false)
        {
            LoadRescueSettings();
            MarketTrial=market&&!Expedition;
            Cycle++;Wave=Kills=FightTicks=0;
            foreach(var p in Players)p.Damage=0;
            NextWave();
        }
        void NextWave()
        {
            Stage=Fight;Wave++;world.SceneFor(Cycle,Wave);
            if(MarketTrial&&Wave==1)world.CourtBoot(world._rescuePractice);
            for(int id=0;id<3;id++){
                var p=Players[id];if(!p.Active)continue;
                p.fighter=world.Seat(id,p.Kind);p.unit=p.fighter.h;
                p.fighter.BeginWave(Wave);if(MarketTrial)world.CourtJoin(id);
                p.Input=default;p.Choice=0;p.Down=false;
            }
            for(int i=0;i<Foes.Length;i++)Foes[i]=new Body();
            if(Expedition){
                Batch=BrandTicks=BrandCount=0;
                world.TeamResetRescue();
                world.WildStart();
            }else if(MarketTrial&&!world._rescuePractice){
                Stage=Pick;Batch=BrandTicks=BrandCount=0;
                ResetRescue();world.CourtRest(Wave);
            }else StartTrialWave();
            world.SyncTeam();
        }
        internal void Input(int index,CombatInput input,int option,int wave,int cycle)
        {
            var p=Players[index];if(!p.Active||wave!=Wave||cycle!=Cycle)return;
            if(Stage==Waiting){
                if(option>=1&&option<=3&&option-1!=p.Kind){p.Kind=option-1;p.Ready=false;p.keepsake=Relic.None;}
                if(index==0&&Expedition)p.keepsake=world._port.Equipped(p.Kind);
                if(index>0&&(option==ReadyOn||option==ReadyOff))p.Ready=option==ReadyOn;
                return;
            }
            if(Stage==Pick){
                if(MarketTrial){
                    p.Input=new CombatInput{keys=input.keys&15};p.LastPacket=Tick;
                    return;
                }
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
            if(Stage!=Fight)return;
            if(p.Hp<=0){
                // Keep held directions only. In particular never queue a dodge, attack or pickup on revival.
                p.Input=new CombatInput{keys=input.keys&15};p.LastPacket=Tick;return;
            }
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


        // Ailment timers and on-kill effects belong to the caster, HP and displacement are shared.
        internal void Activate(int id)
        {
            for(int j=0;j<Foes.Length;j++)if(Foes[j].Active)Foes[j].unit.state=world._ailments[id,j];
        }
        internal void CourtCommand(int seat,int command){
            if(!MarketTrial||Stage!=Pick&&Stage!=Fight||(uint)seat>=Players.Length)return;
            var p=Players[seat];var c=p.fighter;
            if(!p.Active||c?.Gear==null||p.Hp<=0)return;
            if((command&DawnFlag)!=0){
                int stamp=c.Gear.stamp;c.DawnAction(command);
                if(Stage==Pick&&stamp!=c.Gear.stamp)p.Choice=0;
            }else if(Stage==Pick&&(command==CourtReady||command==CourtWait)){
                p.Choice=command==CourtReady?1:0;
                p.Input=default;
            }
        }
        internal void Step()
        {
            Tick++;
            if(MarketTrial&&(Stage==Fight||Stage==Pick))world.DawnLandings(world.Market,1f/60);
            if(Stage==Pick){
                if(MarketTrial){
                    bool ready=true;
                    foreach(var p in Players)if(p.Active){
                        var c=p.fighter;c.noticeT-=1f/60;
                        c.CourtWalk(1f/60,p.Choice!=0||Tick-p.LastPacket>30?0:p.Input.keys);
                        if(p.Choice==0)ready=false;
                    }
                    if(ready&&Count>0){
                        foreach(var p in Players){p.Input=default;p.Choice=0;}
                        Stage=Fight;world.CourtLaunch();StartTrialWave();world.SyncTeam();
                    }
                    return;
                }
                foreach(var p in Players)if(p.Active&&p.Choice==0)
                    p.fighter.ApproachDrop(1f/60,Tick-p.LastPacket>30?0:p.Input.keys);
                if(!Array.Exists(Players,p=>p.Active&&p.Choice==0))NextWave();
                return;
            }
            if(Stage!=Fight)return;
            FightTicks++;
            if(Expedition){
                world.WildStep(1f/60);
                if(Stage!=Fight)return;
            }
            // Everyone aims at the same post-crawl position, independent of seat order.
            MoveCasualties();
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
                    c.UpdateThrown(s);c.Player(s);c.Blades(s);
                    foreach(var e in world.mob)if(Live(e))c.TickStatus(e,s);
                }
            }
            world.FlushAmbientAid();
            world.EnemyProjectiles(1f/60);
            for(int j=0;j<Foes.Length;j++)if(Foes[j].Active&&Foes[j].Hp>0)EnemyStep(Foes[j]);
            foreach(var c in world._fighters)if(c!=null&&c.h.hp>0&&c.high)c.GuardHigh();
            for(int j=0;j<Foes.Length;j++){
                var e=Foes[j];if(!e.Active||e.Hp>0)continue;
                for(int i=0;i<3;i++)if(Players[i].Active){Activate(i);Players[i].fighter.OnFallen(e.unit);}
                if(Expedition){
                    world.WildKill(e.unit);
                    if(!e.Active||Foes[j]!=e)continue;
                    if(world.boss==e.unit){world.boss=null;world.SyncTeam();}
                }
                e.Active=false;Kills++;world.mob.Remove(e.unit);world._hostiles[j]=null;
                var owner=e.unit.finisher;
                if(owner!=null&&owner.h!=null&&(e.unit.launchDistance>0||e.unit.deathPush>0))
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
            if(Expedition){
                if(Stage!=Fight)return;
                RescueStep();
                if(!Array.Exists(Players,p=>p.Active&&p.Hp>0))world.TeamEnd(false);
                return;
            }
            if(Wave==BossWave&&!Foes[0].Active){
                Stage=Won;
                foreach(var e in Foes)e.Active=false;
                world.DisposeFoes();world.SyncTeam();
            }else if(Wave!=BossWave&&Remaining==0){
                if(MarketTrial){NextWave();return;}
                Stage=Pick;
                world.ClearFX();
                foreach(var p in Players)if(p.Active){
                    p.Input=default;p.Down=false;p.ClearRescue();
                    p.fighter.PrepareDrop();
                }
            }else{
                FireStep();
                RescueStep();
                if(!Array.Exists(Players,p=>p.Active&&p.Hp>0))Stage=Lost;
                else Reinforcements();
            }
            if(Stage!=Fight){BrandCount=BrandTicks=0;world.jobs.Clear();}
        }
        void EnemyStep(Body e)
        {
            var u=e.unit;V before=u.p;
            if(Expedition&&world.WildLeash(u,1f/60))return;
            world.Enemy(u,1f/60);
            if(u.kind==4&&world.OnIce(u.p)&&!world.OnIce(before))u.p=before;
            else if(u.kind!=4&&!u.pulling)
                foreach(var other in world.mob)if(other!=u&&Dist(other.p,u.p)<1.1f)
                    u.p+=(u.p-other.p).normalized*.021f;
            u.p=world.ClampArena(u.p);
            e.Elapsed=RoundToInt(u.phase*u.duration*60);
            e.HitAt=RoundToInt(ImpactTime(u)*u.duration*60);
        }
    }
    Unit AddFoe(int id,int kind,V position)
    {
        var e=_hostiles[id]=new Unit(kind,position){foeIndex=id};mob.Add(e);
        if(kind==4)boss=e;
        return e;
    }
}
