using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // Values belong to one contact of an action. Damage, enemy armour, critical rolls
    // and character growth never enter the rescue calculation.
    [System.Serializable] sealed class RescueSettings
    {
        public int target=100,secondTarget=115,thirdTarget=130;
        public float graceSeconds=3,decayPerSecond=12,reliefSeconds=90;
        public float crawlSpeed=.8f,crawlRadius=6;
        public float sword=13,swordChain=9.5f,swordDraw=34,swordLeap=20,swordWave=3;
        public float swordSpin=5.25f,swordUltimate=18;
        public float arrowTap=8,arrowFull=15,arrowBlast=35,arrowExtra=2,rain=20,rainExtra=4;
        public float hammer=22,hammerFull=45,fist=11,quake=6;
        public float hammerSweep=20,hammerSlam=35,hammerThrow=30,hammerReturn=20;
        public float hammerLand=20,hammerCatch=40,hammerUltimate=75;

        public bool ValidFrame()=>target>=1&&secondTarget>=target&&thirdTarget>=secondTarget&&thirdTarget<=10000&&
                graceSeconds>=0&&graceSeconds<=60&&crawlRadius>=.1f&&crawlRadius<=50;
        public bool Valid(){
            if(!ValidFrame()||!(decayPerSecond>0&&decayPerSecond<=10000&&
                reliefSeconds>=1&&reliefSeconds<=3600&&crawlSpeed>0&&crawlSpeed<=5))return false;
            foreach(float points in new[]{sword,swordChain,swordDraw,swordLeap,swordWave,swordSpin,
                swordUltimate,arrowTap,arrowFull,arrowBlast,arrowExtra,rain,rainExtra,hammer,
                hammerFull,fist,quake,hammerSweep,hammerSlam,hammerThrow,hammerReturn,
                hammerLand,hammerCatch,hammerUltimate})
                if(!(points>=0&&points<=10000))return false;
            return sword>0&&arrowTap>0&&arrowFull>0&&hammer>0;
        }
    }

    static readonly RescueSettings SoloAid=new();
    RescueSettings Aid=>_party?.Rules??SoloAid;
    float HammerAid(bool punch,float charge)=>punch?Aid.fist:Lerp(Aid.hammer,Aid.hammerFull,charge);

    // A downed ally is never passed to Direct, Hit or Connect.
    Party.Body RescueTarget(Unit ally)
    {
        if(!_inRoom||_party==null||_party.Stage!=Party.Fight||h.hp<=0||
           ally==h||ally.hp>0||_party.Players[_seat].fighter!=this)return null;
        foreach(var p in _party.Players)
            if(p.unit==ally&&p.CanRescue&&p.Rescue<_party.RescueLimit(p))return p;
        return null;
    }

    Unit ClosestRescue(float radius)
    {
        Unit best=null;
        foreach(var ally in allies){
            if(ally.hp>0||RescueTarget(ally)==null)continue;
            float d=Dist(h.p,ally.p);
            if(d>radius||WildBlocked(h.p,ally.p))continue;
            best=ally;radius=d;
        }
        return best;
    }

    bool RescueHit(Unit ally,V origin,float points,RescueContact contact=RescueContact.Beat)
    {
        var p=RescueTarget(ally);
        if(p==null||points<=0||WildBlocked(origin,ally.p))return false;
        float before=_party.RescueFraction(p);
        _party.AddRescue(p,points);
        _party.Contact(this,p,origin,contact,before);
        return true;
    }

    void RescueArea(V center,float radius,float points,RescueContact contact=RescueContact.Beat)
    {
        if(!_inRoom)return;
        foreach(var ally in allies)
            if(ally.hp<=0&&Dist(center,ally.p)<=radius)RescueHit(ally,center,points,contact);
    }

    sealed partial class Party
    {
        internal RescueSettings Rules=new();
        internal int RescueLimit(Body p)=>p.Tier==0?Rules.target:p.Tier==1?Rules.secondTarget:Rules.thirdTarget;
        internal int GraceTicks=>RoundToInt(Rules.graceSeconds*60);
        internal float RescueFraction(Body p)=>Clamp01(p.Rescue/RescueLimit(p));
        internal int GraceLeft(Body p)=>Max(0,p.RescueUntil-Tick);
        int ReliefTicks=>RoundToInt(Rules.reliefSeconds*60);

        void LoadRescueSettings()
        {
            var path=Path.Combine(Application.streamingAssetsPath,"Rescue.json");
            Rules=new RescueSettings();
            if(!File.Exists(path))return;
            try{
                var cfg=new RescueSettings();
                JsonUtility.FromJsonOverwrite(File.ReadAllText(path),cfg);
                if(!cfg.Valid())throw new InvalidDataException("救援参数超出范围");
                Rules=cfg;
            }catch(System.Exception ex){
                Debug.LogWarning("Rescue.json 无法使用，已启用默认救援参数。"+ex.Message);
            }
        }

        internal void ResetRescue()
        {
            foreach(var p in Players){
                p.ClearRescue();p.Tier=p.ReliefAt=0;p.Down=false;p.DownAt=V.zero;
            }
        }

        internal void AddRescue(Body p,float points)
        {
            p.AtLastHit=p.Rescue=Min(RescueLimit(p),p.Rescue+points);
            p.RescueUntil=Tick+GraceTicks;
        }

        void MoveCasualties()
        {
            foreach(var p in Players){
                if(!p.Active)continue;
                if(p.Hp>0){
                    if(p.Tier>0&&Tick>=p.ReliefAt){
                        p.Tier--;p.ReliefAt=p.Tier>0?Tick+ReliefTicks:0;
                    }
                    continue;
                }
                if(!p.CanRescue)continue;
                var u=p.unit;
                if(Tick-p.LastPacket>30)p.Input=default;
                V dir=WalkDirection(p.Input.keys),from=u.p;
                if(dir.sqrMagnitude>0){
                    float step=Rules.crawlSpeed/60f;
                    V goal=p.DownAt+V.ClampMagnitude(from+dir*step-p.DownAt,Rules.crawlRadius);
                    V end=world.ClampArena(goal);
                    // Projection onto scenery must not push a prone player through a wall or past the leash.
                    if(Dist(from,end)<=step+.0002f&&Dist(p.DownAt,end)<=Rules.crawlRadius+.0002f&&
                        !WildBlocked(from,end))u.p=end;
                    u.d=PlanarTurn(u.d,dir,12f/60);
                }
                float moved=Dist(from,u.p);
                u.pace=Repeat(u.pace+moved*2*PI/.94f,2*PI);
                u.run=MoveTowards(u.run,Clamp01(moved*60/Rules.crawlSpeed),.12f);
            }
        }

        // Resolve after all three inputs. Only progress decays. A downed player
        // never loses health or recovers a tier by waiting on the ground.
        void RescueStep()
        {
            V? riseAt=null;
            foreach(var p in Players){
                if(!p.Active||p.Hp>0)continue;
                var c=p.fighter;var u=p.unit;
                c.shake=c.shakeZoom=0;
                c.noticeT=Max(0,c.noticeT-1f/60);
                if(!p.Down){
                    p.Down=true;p.DownAt=u.p;p.ReliefAt=0;p.ClearRescue();p.Input=default;c.StopBlade();
                    u.hp=0;u.act=0;u.dash=u.hurt=u.run=u.pace=u.pushTime=c.hold=0;u.v=c.walk=V.zero;
                    u.jump=u.recoverWalk=u.dodgeCueArmed=false;
                    if(c.wh!=null)c.wh.travelRamp=0;
                }
                if(p.Rescue<=0)continue;
                if(p.Rescue>=RescueLimit(p)){
                    p.ClearRescue();p.Down=false;p.Input=default;
                    p.Tier=Min(2,p.Tier+1);p.ReliefAt=Tick+ReliefTicks;
                    u.run=0;u.hp=Ceil(u.max*.4f);u.iframe=1.5f;
                    world.Ring(p.P,1.62f,AidWarm,.55f);
                    world.Ring(p.P,.86f,AidLilac,.36f);
                    // One ring-out for a nearby pair. Preserve positional audio for
                    // revivals that happen on opposite sides of the expedition.
                    if(!riseAt.HasValue||Dist(riseAt.Value,p.P)>4)world.PlayFrom("RescueRise",p.P,.60f,1);
                    riseAt=p.P;
                }else if(Tick>p.RescueUntil){
                    // Compute from the last contact instead of repeatedly subtracting a
                    // fractional tick. Integer HUD values and the zero boundary stay exact.
                    p.Rescue=Max(0,p.AtLastHit-(Tick-p.RescueUntil)*Rules.decayPerSecond/60);
                    if(p.Rescue==0)p.ClearRescue();
                }
            }
        }
    }
}
