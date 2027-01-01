using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Full snapshots tolerate dropped frames. Only the host rolls upgrades and resolves hits.
    sealed partial class Party
    {
        static readonly string[] Fields={"JS2","P02","L03","F03","I10"};
        // Two centimetres per unit cover ±655 m including the outer camera margin.
        // Legacy trial snapshots keep their original centimetre precision.
        void Point(BinaryWriter w,V p){
            float scale=Expedition?50:100;
            w.Write(Coordinate(p.x,scale));w.Write(Coordinate(p.z,scale));
        }
        V Point(BinaryReader r){
            float scale=Expedition?.02f:.01f;
            return new V(r.ReadInt16()*scale,0,r.ReadInt16()*scale);
        }
        static void Seconds(BinaryWriter w,float t)=>w.Write((ushort)Clamp(RoundToInt(t*1000),0,65535));
        static float Seconds(BinaryReader r)=>r.ReadUInt16()*.001f;
        void WriteUnit(BinaryWriter w,Unit u){
            Point(w,u.p);Point(w,u.d);
            int life=Max(0,CeilToInt(u.hp)),limit=CeilToInt(u.max);
            if(Expedition){w.Write(life);w.Write(limit);}
            else {w.Write((ushort)life);w.Write((ushort)limit);}
            w.Write((byte)u.act);Seconds(w,u.phase);Seconds(w,u.duration);Seconds(w,u.run);
            Seconds(w,u.hurt);Seconds(w,u.dash);Seconds(w,u.freeze);
            w.Write(u.pace);w.Write(u.fired);
        }
        void ReadUnit(BinaryReader r,Unit u){
            u.p=Point(r);u.d=Point(r).normalized;
            u.hp=Expedition?r.ReadInt32():r.ReadUInt16();u.max=Expedition?r.ReadInt32():r.ReadUInt16();u.act=r.ReadByte();
            u.phase=Seconds(r);u.duration=Seconds(r);u.run=Seconds(r);
            u.hurt=Seconds(r);u.dash=Seconds(r);u.freeze=Seconds(r);
            u.pace=r.ReadSingle();u.fired=r.ReadBoolean();
            if(u.max<=0||u.hp<0||u.hp>u.max||u.act>6||!float.IsFinite(u.pace))throw new InvalidDataException();
        }
        static int Limit(BinaryWriter w,int n,int max){
            n=Min(n,max);w.Write((byte)n);return n;
        }
        void WritePlayer(BinaryWriter w,Body p){
            var c=p.fighter;var u=c.h;
            w.Write((byte)c.got.Count);foreach(int reward in c.got)w.Write((byte)reward);
            WriteUnit(w,u);
            w.Write(p.Damage);w.Write((byte)p.Choice);
            w.Write(p.Rescue);w.Write((ushort)GraceLeft(p));w.Write((byte)p.Tier);
            if(u.hp<=0)Point(w,p.DownAt);
            w.Write(c.timer);Seconds(w,c.cd[1]);Seconds(w,c.cd[3]);Seconds(w,c.shake);
            w.Write((byte)FloorToInt(c.spirit));w.Write((ushort)CeilToInt(c.shield));
            w.Write((byte)c.strikeIndex);w.Write((byte)c.swordStep);
            w.Write(u.jump);w.Write(u.reverse);w.Write(u.recoverWalk);w.Write(u.unarmed);w.Write(u.punch);
            Seconds(w,u.hammerCharge);Seconds(w,u.blink);Seconds(w,u.release);Seconds(w,c.bowSpeed);
            w.Write(c.high);Point(w,c.summit);Seconds(w,c.highAge);Seconds(w,c.highDuration);Seconds(w,c.lockUntil-c.timer);w.Write(c._rainByMouse);w.Write(c._rainReleased);w.Write((byte)c.sunPulses);
            w.Write((byte)c.hammerState);Point(w,c.hammerAt);Point(w,c.landing);Seconds(w,c.returnAt-c.timer);
            if(Expedition||MarketTrial){Point(w,c.omniCenter);Seconds(w,c.cap[1]);}
            if(Stage==Pick&&!MarketTrial){
                w.Write((byte)c._dropKind);w.Write(c._rewardOpen);
                w.Write((byte)c._options.Count);foreach(int reward in c._options)w.Write((byte)reward);
            }
            // Cap cosmetic lists only. Authoritative projectiles and collisions are never truncated.
            // Several volleys of 13 crescents can overlap. Prioritise the most
            // recent releases on an exceptional overflow instead of hiding them.
            int n=Limit(w,c.shots.Count,Expedition||MarketTrial?64:24);
            int firstShot=c.shots.Count-n;
            for(int i=0;i<n;i++){
                var b=c.shots[firstShot+i];Point(w,b.origin);Point(w,b.p);Point(w,b.d);
                Seconds(w,b.left);Seconds(w,b.speed);w.Write((byte)(b.jumps|(b.back?128:0)));w.Write(b.volley.rain);if(Expedition||MarketTrial)w.Write((sbyte)RoundToInt(b.wing*2));
            }
            n=Limit(w,c.zones.Count,12);
            for(int i=0;i<n;i++){
                var z=c.zones[i];w.Write((byte)Array.IndexOf(Fields,z.type));Point(w,z.p);
                Seconds(w,z.radius);Seconds(w,z.age);Seconds(w,z.life);
            }
            n=Limit(w,c.embers.Count,16);
            for(int i=0;i<n;i++){
                var b=c.embers[i];Point(w,b.at);Seconds(w,b.radius);Seconds(w,b.until-c.timer);
            }
        }
        static int Reward(BinaryReader r){
            int id=r.ReadByte();if(id>catalog.Length+stats.Length)throw new InvalidDataException();
            return id;
        }
        readonly int[] _frameRewards=new int[byte.MaxValue];
        void ReadPlayer(BinaryReader r,Body p,int id){
            var c=p.fighter=world.Seat(id,p.Kind);var u=p.unit=c.h;c.round=Wave;
            // Rejoining can replace a seat between snapshots without an empty seat frame.
            int count=r.ReadByte();if(!Expedition&&count>Rounds.Length)throw new InvalidDataException();
            bool reset=c.got.Count>count;
            for(int i=0;i<count;i++){
                _frameRewards[i]=Reward(r);
                if(i<c.got.Count&&c.got[i]!=_frameRewards[i])reset=true;
            }
            if(reset){c.got.Clear();c.InitGrowth();}
            for(int i=c.got.Count;i<count;i++)if(!c.Grant(_frameRewards[i]))throw new InvalidDataException();
            c.swing=c.basicForm;
            float prev=u.hp;
            ReadUnit(r,u);
            if(Expedition&&c==world&&u.hp<prev&&c.timer>0)c.hitred=.39f;
            if(u.hp>prev&&c.timer>0&&u.hp-prev>=2)world.Popup(u.p+Y*2.45f,"+"+CeilToInt(u.hp-prev),jade,true);
            if(u.hp<prev&&c.timer>0)world.Popup(u.p+Y*2.45f,"-"+CeilToInt(prev-u.hp),danger,true);
            p.Damage=r.ReadInt32();p.Choice=r.ReadByte();
            p.Rescue=r.ReadSingle();int grace=r.ReadUInt16();p.Tier=r.ReadByte();
            if(u.hp<=0)p.DownAt=Point(r);
            if(p.Tier>2||!float.IsFinite(p.Rescue)||p.Rescue<0||p.Rescue>RescueLimit(p)||grace>GraceTicks)
                throw new InvalidDataException("Invalid rescue progress");
            p.Down=u.hp<=0;p.RescueUntil=p.Rescue>0?Tick+grace:0;p.AtLastHit=p.Rescue;
            c.timer=r.ReadSingle();c.cd[1]=Seconds(r);c.cd[3]=Seconds(r);c.shake=Seconds(r);
            c.spirit=r.ReadByte();c.shield=r.ReadUInt16();
            c.strikeIndex=r.ReadByte();c.swordStep=r.ReadByte();
            u.jump=r.ReadBoolean();u.reverse=r.ReadBoolean();u.recoverWalk=r.ReadBoolean();
            u.unarmed=r.ReadBoolean();u.punch=r.ReadBoolean();
            u.hammerCharge=Seconds(r);u.blink=Seconds(r);u.release=Seconds(r);c.bowSpeed=Max(.001f,Seconds(r));
            c.high=r.ReadBoolean();c.summit=Point(r);c.highAge=Seconds(r);c.highDuration=Seconds(r);c.lockUntil=c.timer+Seconds(r);c._rainByMouse=r.ReadBoolean();c._rainReleased=r.ReadBoolean();c.sunPulses=r.ReadByte();
            int old=c.hammerState;c.hammerState=r.ReadByte();c.hammerAt=Point(r);c.landing=Point(r);c.returnAt=c.timer+Seconds(r);
            if(Expedition||MarketTrial){c.omniCenter=Point(r);c.cap[1]=Seconds(r);}
            if(c.hammerState!=0)u.rig.FlyHammer(c.hammerAt,c.hammerState==2,c.timer);
            else if(old!=0)u.rig.Recall();
            if(Stage==Pick&&!MarketTrial){
                c._dropKind=r.ReadByte();c.SetRewardOpen(r.ReadBoolean());
                int len=r.ReadByte();
                if(c._dropKind>AttributePool||len<1||len>3||p.Choice>len)throw new InvalidDataException();
                c._options.Clear();
                for(int i=0;i<len;i++){
                    int reward=Reward(r);
                    if((reward<catalog.Length?catalog[reward].pool:AttributePool)!=c._dropKind)throw new InvalidDataException();
                    c._options.Add(reward);
                }
            }else if(!Expedition)c.ResetReward();
            c.shots.Clear();c.zones.Clear();c.embers.Clear();
            for(int n=r.ReadByte();n>0;n--){
                var shot=new Bolt{origin=Point(r),p=Point(r),d=Point(r).normalized,
                    left=Seconds(r),speed=Max(.01f,Seconds(r)),jumps=r.ReadByte(),volley=new Volley{rain=r.ReadBoolean()}};
                shot.back=(shot.jumps&128)!=0;shot.jumps&=127;if(Expedition||MarketTrial)shot.wing=r.ReadSByte()*.5f;
                c.shots.Add(shot);
            }
            for(int n=r.ReadByte();n>0;n--){
                int key=r.ReadByte();if(key>=Fields.Length)throw new InvalidDataException();
                c.zones.Add(new Zone{type=Fields[key],p=Point(r),radius=Seconds(r),age=Seconds(r),life=Seconds(r)});
            }
            for(int n=r.ReadByte();n>0;n--)
                c.embers.Add(new Patch{at=Point(r),radius=Seconds(r),until=c.timer+Seconds(r)});
        }
        internal void Write(BinaryWriter w){
            w.Write((byte)(Stage|(Expedition?128:MarketTrial?64:0)));w.Write((byte)Wave);w.Write(Kills);w.Write(Cycle);w.Write(Tick);
            if(Stage!=Waiting){
                w.Write((ushort)Rules.target);w.Write((ushort)Rules.secondTarget);w.Write((ushort)Rules.thirdTarget);
                w.Write((ushort)GraceTicks);w.Write(Rules.crawlRadius);
            }
            foreach(var p in Players){
                w.Write(p.Active);if(!p.Active)continue;
                w.Write((byte)p.Kind);if(Stage!=Waiting)WritePlayer(w,p);else w.Write(p.Ready);
            }
            if(Stage==Waiting){
                w.Write(RoomNumber);
                if(Expedition)foreach(var p in Players)w.Write((byte)p.keepsake);
                return;
            }
            w.Write((byte)Batch);w.Write(FightTicks);w.Write((byte)BrandTicks);w.Write((byte)BrandCount);
            for(int n=0;n<BrandCount;n++)Point(w,Brands[n]);
            for(int i=0;i<Foes.Length;i++){
                var e=Foes[i];w.Write(e.Active);
                if(!e.Active){
                    var f=e.exit;
                    bool flying=f!=null&&f.age<f.life;
                    w.Write(flying);
                    if(flying){
                        Point(w,f.at);Point(w,f.dir);Seconds(w,f.distance);Seconds(w,f.life);Seconds(w,f.age);w.Write(f.power>0);
                    }
                    continue;
                }
                w.Write((byte)e.Kind);w.Write((byte)e.Group);
                if(Expedition){w.Write((short)e.unit.wildSite);w.Write(e.unit.wildLead);}
                WriteUnit(w,e.unit);Point(w,e.unit.target);
                w.Write((byte)e.unit.move);w.Write(e.unit.enraged);
                if(e.unit.move==1)Point(w,e.unit.origin);
                w.Write(e.unit.teamMarks);Seconds(w,e.unit.quakeUntil-e.unit.controlTime);
            }
            int count=Limit(w,world.jobs.Count,Expedition?128:24);
            for(int i=0;i<count;i++){
                var job=world.jobs[i];w.Write((byte)job.kind);Point(w,job.p);Seconds(w,job.delay);
                if(job.kind==3)Point(w,job.d);else Seconds(w,job.r);
            }
            world.WriteCues(w,Expedition);
            if(Expedition)world.WildWrite(w);
            else if(MarketTrial){
                w.Write(world.Market.elapsed);
                foreach(var p in Players)if(p.Active){
                    var c=p.fighter;
                    w.Write((byte)c.wh.level);w.Write((byte)c.wh.spent);
                    bool show=c.noticeT>0&&!string.IsNullOrEmpty(c.notice);
                    w.Write(show);
                    if(show){Seconds(w,c.noticeT);w.Write((byte)c.noticeColor);w.Write(c.notice);}
                }
                world.DawnWrite(w);
            }
        }
        internal void Read(BinaryReader r){
            int header=r.ReadByte();
            SetExpedition((header&128)!=0);
            MarketTrial=(header&64)!=0;
            Stage=header&63;Wave=r.ReadByte();Kills=r.ReadInt32();Cycle=r.ReadInt32();Tick=r.ReadInt32();
            if(MarketTrial&&(Expedition||Stage==Waiting)||Stage>Lost||Wave>BossWave||Stage!=Waiting&&Wave==0)throw new InvalidDataException();
            if(Stage!=Waiting){
                Rules.target=r.ReadUInt16();Rules.secondTarget=r.ReadUInt16();Rules.thirdTarget=r.ReadUInt16();
                Rules.graceSeconds=r.ReadUInt16()/60f;Rules.crawlRadius=r.ReadSingle();
                if(!Rules.ValidFrame())throw new InvalidDataException("Invalid rescue settings");
                world.SceneFor(Cycle,Wave);
                if(MarketTrial){
                    if(!world.InCourt)world.CourtBoot(false);
                    var m=world._courtMarket;
                    if(m.next!=Wave||m.rest!=(Stage==Pick)||Stage>=Won)world.CourtClose();
                    m.next=Wave;m.rest=Stage==Pick;
                }
            }
            for(int id=0;id<3;id++){
                var p=Players[id];p.Active=r.ReadBoolean();
                if(!p.Active){world.ReleaseSeat(id);continue;}
                p.Kind=r.ReadByte();if(p.Kind>2)throw new InvalidDataException();
                if(Stage!=Waiting){
                    ReadPlayer(r,p,id);
                    if(MarketTrial){
                        if(p.Choice>1)throw new InvalidDataException("整备状态异常");
                        world.CourtJoin(id,true);
                    }
                }else p.Ready=r.ReadBoolean();
            }
            if(Stage==Waiting){
                RoomNumber=r.ReadUInt16();
                if(Expedition&&PortTail(r))foreach(var p in Players)p.keepsake=PortReadItem(r);
                if(world._drawScene)world.ReturnToLobby();
                if(!Expedition)world._portOpen=false;
                return;
            }
            if(!Players[world.MySeat].Active)throw new InvalidDataException();
            Batch=r.ReadByte();FightTicks=r.ReadInt32();BrandTicks=r.ReadByte();BrandCount=r.ReadByte();
            if(Batch>(Wave==BossWave?KingPhases.Length:Plan.Packs)||BrandTicks>WarningTicks||BrandCount>3)throw new InvalidDataException();
            for(int n=0;n<BrandCount;n++)Brands[n]=Point(r);
            for(int i=0;i<Foes.Length;i++){
                var e=Foes[i];e.Active=r.ReadBoolean();
                var u=world._hostiles[i];
                if(!e.Active){
                    Thrown flight=null;
                    if(r.ReadBoolean()){
                        flight=new Thrown{at=Point(r),dir=Point(r),distance=Seconds(r),life=Max(.001f,Seconds(r)),
                            age=Seconds(r),power=r.ReadBoolean()?1:0};
                    }
                    if(u!=null){
                        if(u==world.boss)world.boss=null;
                        world.Spray(u.p+Y,fire,10,3);world.mob.Remove(u);world._hostiles[i]=null;
                        if(flight!=null){
                            flight.rig=u.rig;flight.facing=u.rig.root.rotation;world.thrown.Add(flight);
                        }else u.rig.Dispose();
                    }
                    continue;
                }
                e.Kind=r.ReadByte();if(e.Kind<1||e.Kind>4)throw new InvalidDataException();
                int group=r.ReadByte();
                if(u!=null&&(group!=e.Group||u.kind!=e.Kind)){
                    if(u==world.boss)world.boss=null;
                    world.mob.Remove(u);u.rig.Dispose();u=world._hostiles[i]=null;
                }
                e.Group=group;
                e.unit=u??world.AddFoe(i,e.Kind,V.zero);
                if(Expedition){e.unit.wildSite=r.ReadInt16();e.unit.wildLead=r.ReadBoolean();}
                ReadUnit(r,e.unit);e.unit.target=Point(r);
                e.unit.move=r.ReadByte();e.unit.enraged=r.ReadBoolean();
                if(e.unit.move==1)e.unit.origin=Point(r);
                e.Elapsed=RoundToInt(e.unit.phase*e.unit.duration*60);
                e.HitAt=RoundToInt(ImpactTime(e.unit)*e.unit.duration*60);
                e.unit.teamMarks=r.ReadByte();e.unit.controlTime=Tick/60f;
                e.unit.quakeUntil=e.unit.controlTime+Seconds(r);
            }
            world.jobs.Clear();
            int count=r.ReadByte();if(count>(Expedition?128:24))throw new InvalidDataException();
            for(int i=0;i<count;i++){
                var job=new Job{kind=r.ReadByte(),p=Point(r),delay=Seconds(r)};
                if(job.kind==3){job.p+=Y*.86f;job.d=Point(r).normalized;}
                else if(job.kind==4)job.r=Seconds(r);else throw new InvalidDataException();
                world.jobs.Add(job);
            }
            world.SyncTeam();world.ReadCues(r,Expedition);
            if(Expedition){
                world.WildRead(r);
                if(Stage==Fight&&world.wh!=null)world.wh.port.sailed=true;
                if(Stage>=Won)world.PortObserve(true,Stage==Won);
            }else if(MarketTrial){
                float age=r.ReadSingle();
                if(!float.IsFinite(age)||age<0)throw new InvalidDataException("整备时钟异常");
                world.Market.elapsed=age;
                foreach(var p in Players)if(p.Active){
                    var c=p.fighter;var a=c.wh;
                    a.level=r.ReadByte();a.spent=r.ReadByte();
                    if(a.level<1||a.level>15||a.spent>a.level/3)throw new InvalidDataException("试炼成长数据异常");
                    c.WildStats();c.noticeT=0;
                    if(r.ReadBoolean()){c.noticeT=Seconds(r);c.noticeColor=r.ReadByte();c.notice=r.ReadString();}
                }
                world.DawnRead(r);
            }
        }
    }
    // Short-lived feedback is sent once and never controls combat or rewards.
    static readonly string[] CueSounds={"Arrow","Cut0","Cut1","Weight0","Weight1","Outer","Swing0","Swing1","Near","Break",
        "Dash","Perfect","Heal","Level","Charge","Shatter0","Shatter1","Sigil","Salvo","Rift","Warden",
        "HammerSwing","HammerCast","HammerBurst","Fist","BowReady","VolleyBow","ArrowHit","ArrowBlast","BowBurst",
        "BladeArt","BladeBurst","FoeSwipe","FoeSlam","FoeBolt","GuardBreak","Harvest","RescueRise",
        "CoinPay","JadeSet","JadeFree","JadeToss","JadeLand","JadePick","ForgeOpen","ForgeBody","WaveCut","WaveSplit","WaveRend","WaveBack","SteelCatch","SkyCut","WaveSpin","JadeAura","StoneRift",
        "SteelDraw","RendTick","WaveGather","GalePush","EdgeArc","StarGuard","ArrowSkip","FrostStep","StoneEcho","PinShot","BloodEdge",
        "ForgeReady","StrideReady","ArrowFan","PerfectCatch","ShardBreak","SoulLock",
        "BalmPulse","WardShatter","MarkSnap","SocketStrike","EmberSmith"};
    int _seat;
    byte _volleyId;
    readonly Volley[] _shownVolleys=new Volley[256];
    struct Cue {public byte volley;public int kind,value,foe,seat,flags;public Unit target;public V p,b;public Color32 color;public float radius,life;}
    System.Collections.Generic.List<Cue> _cues=new();
    // The tail of a busy frame can be dropped. Keep rescue confirmation ahead of
    // cosmetic debris even if a single skill also hit a large crowd.
    void RecordCue(Cue cue){
        if(!_inRoom||!_recording)return;
        if(cue.kind==RescueCue||cue.kind==10&&CueSounds[cue.value]=="RescueRise"){
            if(_cues.Count==128)_cues.RemoveAt(127);
            int at=0;
            while(at<_cues.Count&&_cues[at].kind==RescueCue)at++;
            _cues.Insert(at,cue);
        }else if(_cues.Count<128)_cues.Add(cue);
    }
    bool _recording;
    static short Coordinate(float metres,float scale)=>(short)Clamp(RoundToInt(metres*scale),short.MinValue,short.MaxValue);
    void WriteCues(BinaryWriter w,bool expedition){
        float scale=expedition?50:100;
        void Position(V point){
            w.Write(Coordinate(point.x,scale));w.Write(Coordinate(point.y,scale));w.Write(Coordinate(point.z,scale));
        }
        int budget=expedition?CoopLink.MaxFrame-4400:4096;
        int n=Min(_cues.Count,Max(0,(budget-(int)w.BaseStream.Position)/24));
        w.Write((byte)n);
        for(int i=0;i<n;i++){
            var a=_cues[i];
            w.Write((byte)a.kind);w.Write((ushort)a.value);
            Position(a.p);Position(a.b);
            if(a.kind==11){
                // A last hit and the next pack can share one snapshot. Keep that number
                // at the defeated guard's location instead of attaching it to the newcomer.
                bool replaced=_hostiles[a.foe]!=null&&_hostiles[a.foe]!=a.target;
                w.Write(replaced?byte.MaxValue:(byte)a.foe);
                w.Write((byte)a.seat);w.Write((byte)a.flags);w.Write(a.volley);
            }
            else {w.Write(a.color.r);w.Write(a.color.g);w.Write(a.color.b);w.Write(a.color.a);}
            w.Write((ushort)RoundToInt(a.radius*1000));w.Write((ushort)RoundToInt(a.life*1000));
        }
        _cues.Clear();
    }
    void ReadCues(BinaryReader r,bool expedition){
        float scale=expedition?.02f:.01f;
        V Position()=>new V(r.ReadInt16()*scale,r.ReadInt16()*scale,r.ReadInt16()*scale);
        for(int n=r.ReadByte();n>0;n--){
            int kind=r.ReadByte(),value=r.ReadUInt16();V pos=Position(),b=Position();
            int foe=0,seat=0,flags=0,volley=0;Color32 color=default;
            if(kind==11){foe=r.ReadByte();seat=r.ReadByte();flags=r.ReadByte();volley=r.ReadByte();}
            else color=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
            float radius=r.ReadUInt16()*.001f,life=r.ReadUInt16()*.001f;
            if(kind==10){
                // Old packets left these spare color bytes zero. Keep the same packet size.
                if(value<CueSounds.Length)ReceiveSound(CueSounds[value],pos,radius,life,color.r-1,color.g==1);
            }else if(kind==RescueCue){
                PresentRescue(pos,b,color.r,color.g,(RescueContact)color.b,radius,life,value,color.a/255f);
            }else if(kind==11){
                if(foe==byte.MaxValue){
                    bool critical=(flags&8)!=0;
                    Popup(pos+Y*2,value+(critical?"!":""),critical?gold:Color.white,critical);
                    continue;
                }
                if(foe>=_party.Foes.Length||seat>=3)continue;
                var target=_party.Foes[foe].unit;var owner=_fighters[seat];
                if(target==null||owner==null)continue;
                Volley group=volley==0?null:(owner._shownVolleys[volley]??=new Volley());
                owner.DamageText(target,value,flags&3,(flags&4)!=0,(flags&8)!=0,(flags&16)!=0,group,(TickKind)(flags>>5));
                Spray(pos+Y,(flags&8)!=0?gold:fire,5,2.7f);
            }else if(kind==2||kind==4||kind==5||kind==9)Add(kind,pos,life,radius,color).b=b;
        }
        FlushAmbientAid();
    }
}
