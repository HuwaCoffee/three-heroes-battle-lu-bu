using System;
using System.Collections;
using System.IO;
using System.Net;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

// 后台回归测试。只从显式指定的本机测试目录读取本次进程组的邀请。
public partial class Ash
{
    string _proof="", _proofDir="";
    float _proofStart,_fullAt;
    int _logWave=-1,_logCount=-1;
    bool _didFight,_didRestart,_wildProof;

    void CoopProofSetup()
    {
        if(!Application.isBatchMode || auto)return;
        var args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"-partyJourney")>=0){StartCoroutine(MeasureFullParty());return;}
        if(Array.IndexOf(args,"-wildBalance")>=0){StartCoroutine(MeasureParty());return;}
        int pos=Array.IndexOf(args,"-coopCheck");
        if(pos<0 || args.Length<=pos+2)return;
        _proof=args[pos+1];_proofDir=args[pos+2];
        _wildProof=Array.IndexOf(args,"-wildProof")>=0;
        if(!Directory.Exists(_proofDir)){Application.Quit(3);return;}
        Application.runInBackground=true;
        Application.targetFrameRate=60;
        _proofStart=Time.realtimeSinceStartup;
        StartCoroutine(CoopVerify());
    }

    // Exercise the real fixed-step host without opening a socket or contacting a service.
    void CheckPartyCombat()
    {
        Menu();auto=false;CoopOpen();_link=new CoopLink{Seat=0};
        var m=_party=new Party(this);
        for(int i=0;i<3;i++)m.Occupy(i,true);
        m.Begin();
        var bow=_fighters[1];var hammer=_fighters[2];
        Require(h.max==100&&bow.h.max==80&&hammer.h.max==140);
        void Press(int id,int keys,int edge,V point){
            m.Input(id,new CombatInput{keys=keys,pressed=edge,point=point},0,m.Wave,m.Cycle);
        }
        void Advance(int ticks){for(int i=0;i<ticks;i++)m.Step();}
        foreach(var enemy in m.Foes)if(enemy.Active){
            enemy.unit.hp=enemy.unit.max=20000;enemy.unit.stun=100;enemy.unit.p=-X*10;
        }
        var dummy=m.Foes[0].unit;dummy.p=h.p+Z*1.8f;
        Press(0,CombatInput.Skill,CombatInput.Skill,dummy.p);
        Press(2,CombatInput.Skill,CombatInput.Skill,hammer.h.p+X*6);
        V start=hammer.h.p;
        for(int i=0;i<38;i++){
            if(i==12)Press(0,CombatInput.Roll,CombatInput.Roll,dummy.p);
            Press(1,CombatInput.Right,i==0?CombatInput.Right:0,bow.h.p+Z*5);m.Step();
            Require(h.dash<=0&&cd[3]<=0&&h.act==5);
        }
        Require(bow.Drawing&&bow.shots.Count==0&&bow.cd[1]<=0);
        Press(1,0,0,bow.h.p+X*5);m.Step();
        Require(bow.shots.Count==1&&V.Dot(bow.h.d,X)>.99f);
        Advance(55);
        Require(bow._rainIndex==12&&hammer.strikeIndex==3&&Abs(Dist(start,hammer.h.p)-3)<.005f);
        Advance(155);Require(zone==null&&hits[1]==20&&amount[1]==600);
        h.hp=60;bow.h.hp=40;hammer.h.hp=80;
        hammer.spirit=100;Press(2,CombatInput.Ultra,CombatInput.Ultra,bow.h.p);Advance(56);
        Require(hammer.sunPulses==3&&Abs(bow.h.hp-52)<.01f&&Abs(h.hp-75)<.01f);
        spirit=bow.spirit=100;
        Press(0,CombatInput.Ultra,CombatInput.Ultra,dummy.p);Press(1,CombatInput.Ultra,CombatInput.Ultra,bow.h.p);
        Advance(5);Require(h.iframe>0&&bow.high);
        Advance(150);Require(slashes==15&&amount[2]==1500);
        // A guest's mark triggers on the foe's attack even when the guest is out of range.
        var attacker=m.Foes[0];var mark=_ailments[1,0];
        mark.shock=bow.timer+2;mark.fire=1;mark.fireEnd=mark.fireNext=bow.timer+5;
        Advance(1);Require((dummy.teamMarks&17)==17);
        int before=bow.amount[3];
        dummy.stun=0;dummy.Start(1,1);dummy.phase=.48f;dummy.target=X*11;Advance(2);
        Require(mark.shock==0&&bow.amount[3]==before+bow.Power(status[0].power)&&(dummy.teamMarks&17)==1);
        dummy.freeze=.012f;Advance(1);hammer.Freeze(dummy,1);
        Require(dummy.freeze<=0&&dummy.freezeImmune>dummy.controlTime);
        hammer.Take("H04");hammer.Quake(dummy.p,0);Advance(1);
        Require(Abs(hammer.QuakeSpeed(dummy)-.65f)<.001f);
        // Replay the actual wire data. Two arrows in the same volley merge only for their caster.
        nums.Clear();_cues.Clear();
        foreach(var c in _fighters)c._recording=true; // Socket-free host in this test.
        var volley=new Volley();
        bow.DamageText(dummy,13,0,false,false,false,volley,TickKind.None);
        bow.DamageText(dummy,17,0,false,false,false,volley,TickKind.None);
        DamageText(dummy,11,0,false,false,false,new Volley(),TickKind.None);
        Require(nums.Count==2&&nums[0].amount==30);
        using(var bytes=new MemoryStream()){
            m.Write(new BinaryWriter(bytes));bytes.Position=0;
            nums.Clear();dummy.teamMarks=0;dummy.quakeUntil=0;
            foreach(var c in _fighters)c._recording=false;
            m.Read(new BinaryReader(bytes));
            Require(bytes.Position==bytes.Length&&nums.Count==2&&nums[0].amount==30&&nums[1].amount==11);
            Require(dummy.teamMarks==1&&Abs(hammer.QuakeSpeed(dummy)-.65f)<.001f);
        }
        Debug.Log("COOP STATUS CHECK shock, thaw, quake, guest volley passed");
        m.Players[1].Kind=0;m.Players[2].Kind=0;m.Begin();
        Require(_fighters[1].role==0&&_fighters[2].role==0);
        Take("J13");_fighters[1].Take("J01");
        Require(h.max==80&&_fighters[1].h.max==100&&!Has("J01")&&!_fighters[2].Has("J13"));
        m.Occupy(1,false);Require(allies.Count==1);m.Occupy(1,true);
        Require(allies.Count==2&&_fighters[1].got.Count==0);
        // A replacement with the same hero must not inherit the previous guest's upgrades.
        using(var bytes=new MemoryStream()){
            m.Write(new BinaryWriter(bytes));bytes.Position=0;
            _fighters[1].Take("R05");m.Read(new BinaryReader(bytes));
            Require(_fighters[1].got.Count==0&&_fighters[1].h.max==80&&!_fighters[1].Has("R05")&&Has("J13"));
        }
        // Exercise a full frame with all three seats at the cosmetic limits.
        for(int j=0;j<m.Foes.Length;j++)if(!m.Foes[j].Active){
            var enemy=m.Foes[j];enemy.Active=true;enemy.Kind=1;enemy.unit=AddFoe(j,1,V.zero);
        }
        m.Stage=Party.Pick;
        foreach(var c in _fighters){
            c.DraftGrowth();
            for(int j=0;j<24;j++)c.shots.Add(new Bolt{volley=new Volley()});
            for(int j=0;j<40;j++)c.embers.Add(new Patch());
            for(int j=0;j<12;j++)c.Field("P02",V.zero,1,1,1);
        }
        for(int j=0;j<128;j++)_cues.Add(new Cue{kind=11,value=10});
        int length=CoopLink.Packet(CoopLink.Frame,m.Write).Length;
        Require(length<=4098);
        CheckTrialStages(m);
        CoopLeave("",true);auto=true;
        Require(_court.localScale==V.one && Abs(ClampArena(X*40).x-12.62f)<.001f);
        Debug.Log("COOP COMBAT CHECK skills, release aim, ally heals, duplicate heroes, rejoin and frame size="+length);
    }

    // Exercise boundary cases deterministically, separately from the live three-process match.
    void CheckTrialStages(Party m)
    {
        void Steps(int ticks){for(int n=0;n<ticks;n++)m.Step();}
        void Replay(){
            using var bytes=new MemoryStream();
            m.Write(new BinaryWriter(bytes));bytes.Position=0;
            m.Read(new BinaryReader(bytes));
            Require(bytes.Position==bytes.Length);
        }
        for(int i=0;i<3;i++)m.Players[i].Kind=i;
        m.Begin();
        Require(Abs(ClampArena(X*40).x-12.62f*TeamScale)<.001f&&_court.localScale.x==TeamScale);
        foreach(var p in m.Players)Require(p.fighter.ClampArena(Z*20).z>10);
        foreach(var e in mob)e.stun=60;
        var fallen=m.Players[1];fallen.unit.hp=0;
        h.p=fallen.P-X*1.75f;_fighters[2].h.p=fallen.P+X*6;
        var help=new CombatInput{keys=CombatInput.Interact};
        void Hold(int ticks,int seats){
            for(int n=0;n<ticks;n++){
                m.Input(0,(seats&1)!=0?help:default,0,m.Wave,m.Cycle);
                m.Input(2,(seats&4)!=0?help:default,0,m.Wave,m.Cycle);
                m.Step();
            }
        }
        Steps(241);Require(fallen.Hp==0&&fallen.Rescue==0);
        m.Input(0,new CombatInput{pressed=CombatInput.Interact},0,m.Wave,m.Cycle);
        m.Step();Require(fallen.Rescue==0);
        Hold(120,1);Replay();Require(fallen.Rescue==120&&fallen.Hp==0);
        Hold(1,0);Require(fallen.Rescue==0);
        Hold(50,1);h.p=fallen.P-X*(Party.RescueRadius+.01f);
        Hold(1,1);Require(fallen.Rescue==0);
        h.p=fallen.P-X*1.75f;
        Hold(35,1);Steps(31);Require(fallen.Rescue==0);
        Hold(8,1);m.Input(0,default,0,m.Wave,m.Cycle);
        Hold(1,1);Require(fallen.Rescue==1);
        _fighters[2].h.p=fallen.P+X*1.8f;
        Hold(59,1);Hold(60,5);Require(fallen.Rescue==120);
        Hold(1,4);Require(fallen.Rescue==61);
        Hold(178,4);Replay();Require(fallen.Hp==0&&fallen.Rescue==239);
        Hold(1,4);Require(fallen.Hp==32&&fallen.Rescued&&fallen.Rescue==0&&fallen.unit.iframe>1);
        fallen.unit.hp=0;Hold(241,5);Require(fallen.Hp==0&&fallen.Rescue==0);
        Debug.Log("COOP RESCUE CHECK idle, tap, release, range, timeout, overlap, 239/240 ticks, once per wave passed="+!verificationFailed);
        Steps(360);Require(m.Batch==1&&m.Left==8);
        for(int i=0;i<4;i++)m.Foes[i].unit.hp=0;
        var previous=m.Foes[0].unit;
        _ailments[1,0].fire=3;
        m.Step();
        Require(m.Batch==2&&m.Left==Party.MaxFoes&&m.Remaining==20&&_ailments[1,0].fire==0);
        nums.Clear();_cues.Clear();
        _cues.Add(new Cue{kind=11,value=99,foe=0,target=previous,p=previous.p});
        Replay();
        Require(nums.Count==1&&nums[0].target==null&&nums[0].text=="99");
        foreach(var p in m.Players)p.unit.hp=0;
        m.Step();Require(m.Stage==Party.Lost);
        m.Begin();
        int[] expected={WeaponPool,ElementPool,AttributePool,WeaponPool,AttributePool,ElementPool};
        Require(Party.Rounds.Length==expected.Length);
        int total=0;
        foreach(var plan in Party.Rounds){
            Require(m.Stage==Party.Fight&&m.Remaining==plan.Size*plan.Packs);
            for(int b=1;b<=plan.Packs;b++){
                Require(m.Batch==b&&m.Left==plan.Size&&m.Stage==Party.Fight);
                foreach(var e in mob){
                    Require(Dist(e.p,ClampArena(e.p))<.01f);
                    foreach(var p in m.Players)Require(Dist(e.p,p.P)>4.45f);
                    e.hp=0;
                }
                if(b==plan.Packs)m.Players[2].unit.hp=0;
                m.Step();total+=plan.Size;
            }
            Require(m.Stage==Party.Pick&&m.Kills==total&&m.Players[2].Hp>0);
            int wave=m.Wave;
            foreach(var p in m.Players){
                var c=p.fighter;
                p.unit.p=X*4;
                Require(c._dropKind==expected[wave-1]&&!c._rewardOpen&&c._options.Count==3);
                Require(c._options.TrueForAll(n=>(n<catalog.Length?catalog[n].pool:AttributePool)==c._dropKind));
            }
            var press=new CombatInput{pressed=CombatInput.Interact};
            m.Input(0,press,0,wave,m.Cycle);m.Input(0,default,1,wave,m.Cycle);
            Require(!_rewardOpen&&got.Count==wave-1);
            for(int i=0;i<3;i++)m.Input(i,new CombatInput{keys=1},0,wave,m.Cycle);
            Steps(28);Replay();
            for(int i=0;i<3;i++){
                var c=m.Players[i].fighter;
                Require(c.WithinReach&&!c._rewardOpen);
                int first=c._options[0];
                m.Input(i,default,1,wave,m.Cycle);
                m.Input(i,press,0,wave-1,m.Cycle);
                Require(!c._rewardOpen&&c.got.Count==wave-1);
                m.Input(i,press,1,wave,m.Cycle);
                Replay();
                Require(c._rewardOpen&&c._options[0]==first&&c.got.Count==wave-1);
                m.Input(i,default,7,wave,m.Cycle);
                Require(c.got.Count==wave-1);
                m.Input(i,default,1,wave,m.Cycle);
                m.Input(i,default,2,wave,m.Cycle);
                Require(c.got.Count==wave&&c.got[wave-1]==first&&!c._rewardOpen);
                if(i<2){m.Step();Require(m.Stage==Party.Pick);}
            }
            Debug.Log($"DROP CHECK wave={wave} kind={_dropKind} distance, revive, independent choices, frame replay, duplicate rejection");
            Replay();m.Step();
        }
        foreach(var p in m.Players){
            var c=p.fighter;
            Require(c.hammerCount==2&&c.godCount==2&&c.got.FindAll(i=>i>=catalog.Length).Count==2);
        }
        Require(m.Wave==Party.BossWave&&m.Left==1&&boss.hp==m.KingHP);
        boss.stun=60;Steps(360);
        Require(m.BrandCount==3&&m.BrandTicks==Party.WarningTicks);
        Replay();
        h.p=m.Brands[0]-X*5;
        Steps(Party.WarningTicks);
        Require(m.BrandCount==0&&h.hp==h.max&&fallen.Hp<fallen.MaxHp);
        boss.hp=m.KingHP*65/100;m.Step();Require(m.Batch==1&&m.Left==6);
        boss.hp=m.KingHP*30/100;m.Step();Require(m.Batch==2&&m.Left==11);
        m.Step();Require(m.Left==11);
        boss.hp=0;m.Step();
        Require(m.Stage==Party.Won&&m.Kills==total+1&&mob.Count==0&&boss==null);
        m.Regroup();
        Require(m.Stage==Party.Waiting&&!m.CanStart&&m.Count==3&&!_drawScene&&h==null);
        m.Input(1,default,Party.ReadyOn,0,m.Cycle-1);Require(!m.Players[1].Ready);
        m.Input(1,default,Party.ReadyOn,0,m.Cycle);m.Input(2,default,Party.ReadyOn,0,m.Cycle);
        Require(m.CanStart);Replay();Require(m.CanStart);
        m.Occupy(2,false);Require(!m.CanStart);m.Occupy(2,true);Require(!m.CanStart);
        m.Input(2,default,Party.ReadyOn,0,m.Cycle);Require(m.CanStart);
        m.Begin();
        Require(m.FightTicks==0&&m.Kills==0&&m.Batch==1&&!fallen.Rescued&&got.Count==0);
        Debug.Log($"COOP TRIAL CHECK waves={Party.Rounds.Length} guards={total} rescue, capacity, fire, king, wipe and restart passed={!verificationFailed}");
    }

    int _botKeys;
    bool _checkRescue;
    void CoopBot()
    {
        if(_wildProof&&InExpedition){WildBot();return;}
        int keys=0;
        if(MySeat>0&&_party.Stage==Party.Waiting&&!_party.Players[MySeat].Ready)_pick=Party.ReadyOn;
        if(_party.Stage==Party.Pick && _shownStage==Party.Pick && _party.Players[MySeat].Choice==0){
            if(_rewardOpen){
                if(Time.realtimeSinceStartup-pickTime>.48f)_pick=1+MySeat%_options.Count;
            }else if(!WithinReach||h.p.magnitude>RewardReach-.15f){
                keys=(h.p.x>.4f?1:h.p.x<-.4f?2:0)|(h.p.z>.4f?8:h.p.z<-.4f?4:0);
            }else if(clock-_dropBorn>.9f&&(_botKeys&CombatInput.Interact)==0)keys=CombatInput.Interact;
        }
        if(_checkRescue&&_party.Stage==Party.Fight&&_party.Wave==1){
            // In the loopback test only the remote guest in seat 3 holds F.
            if(MySeat==2&&_party.FightTicks>=60)keys=CombatInput.Interact;
        }else if(_party.Stage==Party.Fight)
        {
            var p=_party.Players[MySeat];var e=_party.Near(p.P);
            if(e!=null && p.Hp>0)
            {
                V d=e.P-p.P;
                if(d.magnitude>(p.Kind==1?5.3f:2.25f))
                {
                    if(d.x<-.5f)keys|=1;if(d.x>.5f)keys|=2;
                    if(d.z>.5f)keys|=4;if(d.z<-.5f)keys|=8;
                }
                if(p.Kind==0?(_party.Tick%10<5):p.Kind==1?(_party.Tick%24<19):true)keys|=CombatInput.Fire;
                if(p.Special==0 && d.magnitude<4.3f)keys|=CombatInput.Skill;
                if(p.Energy>=100 && d.magnitude<6)keys|=CombatInput.Ultra;
                if(e.Action>0 && e.Elapsed>=e.HitAt-7 && e.Elapsed<e.HitAt && p.Dodge==0)keys|=CombatInput.Roll;
            }
        }
        var target=_party.Near(h==null?V.zero:h.p);
        CoopInput(new CombatInput{keys=keys,pressed=keys&~_botKeys,point=target?.P??V.zero});
        _botKeys=keys;
    }

    // Only used by -batchmode -coopCheck with -wildProof. No test input or
    // clock overrides run during a normal game. Guests use the live input path.
    static V ProofPin(int seat)=>new V(156+seat*17,0,-167-seat*3);
    void WildBot()
    {
        int command=0,keys=0;
        V point=h.p+Z*3;
        if(wh.source!=-1&&_options.Count>0)command=4+MySeat%_options.Count;
        else if(wild.phase==0&&wild.ages[MySeat]<=0){
            command=7;wildPoint=ProofPin(MySeat);
        }else if(_party.Players[1].Hp==0){
            if(MySeat==2)keys=CombatInput.Interact;
        }else if(wild.phase==0&&!WildTaken(1)){
            if(WildNearDrop()==1)command=1;
            else if(_party.Near(h.p) is Party.Body e){
                point=e.P;
                V d=point-h.p;
                if(d.magnitude>1.8f){
                    if(d.x<-.45f)keys|=1;if(d.x>.45f)keys|=2;
                    if(d.z>.45f)keys|=4;if(d.z<-.45f)keys|=8;
                }
                if(role==1?(_party.Tick%33<25):role==2||_party.Tick%12<6)keys|=CombatInput.LeftMouse;
                if(role==0&&d.magnitude<3)keys|=CombatInput.Skill;
            }
        }
        CoopInput(new CombatInput{keys=keys,pressed=keys&~_botKeys,point=point},command);
        _botKeys=keys;
    }

    IEnumerator WildPartyProof(bool hosting)
    {
        var m=_party;
        int step=0;
        float since=Time.realtimeSinceStartup;
        bool rescuing=false,sawFlag=false,sawOpening=false;
        void Advance(string check){
            Debug.Log($"COOP_WORLD seat={MySeat} step={step} ticks={m.FightTicks} "+check);
            step++;since=Time.realtimeSinceStartup;
        }
        bool Everyone(Func<Ash,bool> ok)=>Array.TrueForAll(_fighters,c=>c!=null&&ok(c));
        void Gather(V where){
            for(int i=0;i<3;i++)_fighters[i].h.p=where+X*(i-1)*1.6f;
        }
        while(Time.realtimeSinceStartup-_proofStart<160){
            yield return null;
            float age=Time.realtimeSinceStartup-since;
            if(!Connected||m.Stage==Party.Lost||age>30){
                CheckEnd(false,$"world step={step} stage={m.Stage} age={age:F1} phase={wild?.phase} issue={_tip}");yield break;
            }
            if(step==0){
                if(hosting&&m.CanStart&&age>.5f)CoopBegin();
                if(!InExpedition)continue;
                Advance($"arrival z={h.p.z:F1}");continue;
            }
            if(step==1){
                if(!Everyone(c=>c.got.Count==1&&c.wh.source==-1))continue;
                if(!Array.TrueForAll(m.Players,p=>p.P.z< -100))continue;
                bool pins=true;
                for(int i=0;i<3;i++)if(Dist(wild.pins[i],ProofPin(i))>.1f)pins=false;
                if(!pins)continue;
                Advance("three weapon choices and distant pins");
                if(hosting){Gather(Isles[0].p);m.Players[1].unit.hp=0;}
                continue;
            }
            if(step==2){
                var fallen=m.Players[1];
                if(fallen.Rescue>0)rescuing=true;
                if(!rescuing||fallen.Hp==0)continue;
                Advance("guest rescue hp="+fallen.Hp);
                if(hosting)Gather(Isles[1].p-Z*4);
                continue;
            }
            if(step==3){
                if(!Array.Exists(m.Players,p=>p.Damage>0)||m.Kills==0&&age<3)continue;
                Advance($"combat damage={m.Players[0].Damage}/{m.Players[1].Damage}/{m.Players[2].Damage}");
                continue;
            }
            if(step==4){
                if(hosting){
                    foreach(var e in mob)if(e.wildSite==1)e.hp=0;
                    if(wild.drops[1]!=V.zero)Gather(wild.drops[1]);
                }
                if(!Everyone(c=>c.WildTaken(1)))continue;
                if(hosting){
                    Gather(Isles[4].p-Z*5);WildExplore();
                    var lead=mob.Find(e=>e.wildLead&&e.wildSite==4);
                    lead.hp=lead.max*.6f;WildRetinue();
                }
                Advance("all personal drops claimed");continue;
            }
            if(step<=9){
                if(step==5){
                    var banner=mob.Find(e=>e.wildBanner&&e.wildSite==4&&e.hp>0);
                    if(banner!=null){
                        sawFlag=true;
                        if(hosting&&age>.65f)banner.hp=0;
                    }
                    if(sawFlag&&!sawOpening&&mob.Exists(e=>e.wildSite==4&&e.wildLead&&e.wildOpening>0)){
                        sawOpening=true;Debug.Log("COOP_FLANK seat="+MySeat+" banner and opening synced");
                    }
                    if(wild.phase!=0&&!sawOpening){CheckEnd(false,"daytime opening missing");yield break;}
                }
                // Drive the two nights and the intermission through real transitions,
                // only shortening travel, day timers and the leaders' remaining HP.
                int phase=step-5;
                if(wild.phase==phase){
                    if(phase==1||phase==3){
                        if(hosting&&age>1.25f)foreach(var e in mob)e.hp=0;
                    }else if(hosting&&age>1.25f){
                        if(phase!=4)Gather(Isles[wild.guard].p);
                        wild.left=.01f;
                    }
                    continue;
                }
                if(wild.phase!=phase+1){CheckEnd(false,"phase jump "+wild.phase);yield break;}
                Advance("entered phase="+wild.phase);continue;
            }
            if(step==10){
                Unit leader=mob.Find(e=>e.wildLead&&e.wildSite==WildEnd);
                if(leader==null||h.p.z<320||leader.p.z<320)continue;
                if(hosting&&leader.max<65536)leader.hp=leader.max=120000;
                if(leader.max<65536)continue;
                Advance($"final hp={leader.max} z={leader.p.z:F1}");
                if(hosting)CoopShot("world-final");
                continue;
            }
            if(step==11){
                if(hosting&&age>1&&m.Stage==Party.Fight)foreach(var e in mob)e.hp=0;
                if(m.Stage!=Party.Won)continue;
                if(hosting)CoopShot("world-report");
                Advance("victory");continue;
            }
            if(step==12){
                if(hosting&&age>1)Regroup();
                if(m.Stage!=Party.Waiting)continue;
                if(wild!=null||_drawScene||h!=null||mob.Count!=0){CheckEnd(false,"world cleanup");yield break;}
                Advance("regroup");
                if(hosting)yield return new WaitForSecondsRealtime(.8f);
                CheckEnd(true,"expedition complete");yield break;
            }
        }
        CheckEnd(false,"world timeout step="+step);
    }

    void CoopShot(string filename)
    {
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        if(rt==null)
        {
            logdir=_proofDir;rt=new RenderTexture(Screen.width,Screen.height,24);
            rt.Create();cam.targetTexture=rt;
        }
        Shot(filename);
    }

    void CheckEnd(bool pass,string info)
    {
        Debug.Log("COOP_TEST "+_proof+" "+(pass?"PASS ":"FAIL ")+info);
        _link?.Dispose();_link=null;
        Application.Quit(pass?0:4);
    }

    IEnumerator CoopVerify()
    {
        for(int i=0;i<8;i++)yield return null;
        string path=Path.Combine(_proofDir,"invite.txt");
        bool dropsOnly=(_proof=="host"||_proof=="guest")&&Array.IndexOf(Environment.GetCommandLineArgs(),"-dropCheck")>=0;
        _checkRescue=dropsOnly&&Array.IndexOf(Environment.GetCommandLineArgs(),"-rescueCheck")>=0;
        bool receivedProgress=false,rescueDone=false;
        int seenDrops=0;
        bool hosting=_proof=="host"||_proof=="lan"||_proof=="web"||_proof=="direct";
        if(hosting)
        {
            CoopShot("home");
            if(rt!=null)
            {
                pendingClick=mode;clickPosition=new Vector2(MenuX*sc, Screen.height-(MenuRow(1)+34)*sc);
                cam.Render();
                if(!_inRoom){CheckEnd(false,"menu click");yield break;}
                Debug.Log("COOP_MENU_BUTTON_OK");
            }
        }
        CoopOpen();
        _routeChoice=_proof=="web"?0:_proof=="direct"?3:2;
        if(hosting)
        {
            _adapter=_proof=="host"?_adapters.Count-1:0;
            if(_proof=="lan" && IPAddress.IsLoopback(_adapters[_adapter])){CheckEnd(false,"no LAN");yield break;}
            CoopShot("connect");
            CoopStart(true);
            if(_proof=="web"||_proof=="direct")
            {
                while(_link!=null&&!Connected)yield return null;
                if(_link!=null && _proofDir.EndsWith("-ws"))File.WriteAllText(Path.Combine(_proofDir,"port.txt"),_link.CheckPort.ToString());
            }
            if(_link==null){CheckEnd(false,_tip);yield break;}
            File.WriteAllText(path,_link.Invite);
            Debug.Log("COOP_LISTEN "+_proof);
        }
        else
        {
            if(!File.Exists(path)){CheckEnd(false,"missing invitation");yield break;}
            _invite=File.ReadAllText(path).Trim();
            if(_proofDir.EndsWith("-ws"))_webTestPort=int.Parse(File.ReadAllText(Path.Combine(_proofDir,"port.txt")));
            if(!CoopRoute.IsCode(_invite) && (!CoopLink.Parse(_invite,out var address) || !_adapters.Contains(address)))
                {CheckEnd(false,"test requires local address");yield break;}
            if(_proof=="wrong")_invite=_invite.Substring(0,_invite.Length-1)+(_invite.EndsWith("F")?"A":"F");
            CoopStart(false);
        }
        while(Time.realtimeSinceStartup-_proofStart<540)
        {
            yield return null;
            if(hosting && File.Exists(Path.Combine(_proofDir,"abort.txt"))){CheckEnd(false,"cancelled after failed join");yield break;}
            if(_link==null)
            {
                bool ok=_proof=="wrong"?_tip.Contains("失效"):_proof=="fourth"?_tip.Contains("已满"):_didFight && _didRestart;
                CheckEnd(ok,_tip);yield break;
            }
            if(!Connected)continue;
            if(_wildProof){yield return WildPartyProof(hosting);yield break;}
            var m=_party;
            if(m.Count!=_logCount || _logWave!=m.Wave)
            {
                _logCount=m.Count;_logWave=m.Wave;
                Debug.Log($"COOP_STATE seat={MySeat} count={m.Count} wave={m.Wave} kills={m.Kills} stage={m.Stage} time={m.FightTicks/60f:F1}");
            }
            if(m.CanStart && hosting)
            {
                if(_fullAt==0){_fullAt=Time.realtimeSinceStartup;CoopShot("lobby");}
                if(Time.realtimeSinceStartup-_fullAt>6 || File.Exists(Path.Combine(_proofDir,"start.txt"))){
                    CoopBegin();
                    if(_checkRescue){
                        var fallen=m.Players[1];fallen.unit.hp=0;
                        h.p=fallen.P-X*1.85f;_fighters[2].h.p=fallen.P+X*1.85f;
                        foreach(var e in mob)e.stun=60;
                    }
                }
            }
            if(dropsOnly&&m.Stage!=Party.Waiting){
                if(_checkRescue&&!rescueDone){
                    var fallen=m.Players[1];
                    if(m.FightTicks>900||m.Wave!=1||m.FightTicks<60&&fallen.Rescue>0){
                        CheckEnd(false,"invalid rescue timing");yield break;
                    }
                    if(fallen.Rescue>0)receivedProgress=true;
                    if(!fallen.Rescued)continue;
                    if(!receivedProgress||m.FightTicks<300||fallen.Hp!=32){
                        CheckEnd(false,"rescue progress or HP");yield break;
                    }
                    rescueDone=true;
                    Debug.Log($"COOP_RESCUE seat={MySeat} ticks={m.FightTicks} hp={fallen.Hp}");
                    if(hosting)yield return new WaitForSecondsRealtime(.3f);
                }
                // Loopback regression only. Clear guards and let CoopBot walk, interact and claim normally.
                if(m.Stage==Party.Pick&&_rewardOpen&&m.Wave>seenDrops){
                    if(m.Wave!=seenDrops+1||_dropKind!=WaveDrops[seenDrops]||_options.Count!=3){
                        CheckEnd(false,"unexpected reward");yield break;
                    }
                    seenDrops++;
                    Debug.Log($"COOP_DROP seat={MySeat} wave={m.Wave} kind={_dropKind} options={_options.Count}");
                    if(hosting)CoopShot("offer"+m.Wave);
                }
                if(m.Wave==Party.BossWave){
                    bool ok=seenDrops==Party.Rounds.Length&&got.Count==seenDrops&&hammerCount==2&&godCount==2;
                    if(hosting)yield return new WaitForSecondsRealtime(.6f);
                    CheckEnd(ok,"six drops, boss reached");yield break;
                }
                if(hosting&&m.Stage==Party.Fight)foreach(var e in mob)e.hp=0;
                continue;
            }
            if(m.Stage==Party.Fight && m.Count==3 && m.Players[0].Damage>0 && m.Players[1].Damage>0 && m.Players[2].Damage>0 && !_didFight)
            {
                _didFight=true;
                Debug.Log($"COOP_HITS {m.Players[0].Damage} {m.Players[1].Damage} {m.Players[2].Damage}");
                if(hosting)CoopShot("battle");
            }
            if(hosting && m.Stage==Party.Fight && m.BrandTicks==48 && !File.Exists(Path.Combine(_proofDir,"brands.png")))CoopShot("brands");
            if(hosting && m.Stage==Party.Fight && m.Wave==Party.BossWave && m.Batch==2 && !File.Exists(Path.Combine(_proofDir,"king.png")))CoopShot("king");
            if(m.Stage==Party.Pick&&hosting){
                if(ShowDrop&&clock-_dropBorn>.5f&&!File.Exists(Path.Combine(_proofDir,"drop.png")))CoopShot("drop");
                if(_rewardOpen&&!File.Exists(Path.Combine(_proofDir,"reward.png")))CoopShot("reward");
            }
            if(m.Stage==Party.Lost){CheckEnd(false,"party wiped");yield break;}
            if(m.Stage==Party.Won && !_didRestart)
            {
                Debug.Log($"COOP_CLEAR kills={m.Kills} seconds={m.FightTicks/60f:F1} total={m.Players[0].Damage+m.Players[1].Damage+m.Players[2].Damage}");
                if(hosting)CoopShot("won");
                _didRestart=true;
                if(hosting){yield return new WaitForSecondsRealtime(1.5f);Regroup();}
            }
            if(_didRestart && m.Cycle==2 && m.Wave==1)
            {
                if(hosting)
                {
                    yield return new WaitForSecondsRealtime(1.2f);
                    CoopLeave(); _routeChoice=2;_adapter=_adapters.Count-1; CoopStart(true);
                    bool success=_link!=null && Connected && _party.Count==1;
                    CoopLeave("",true);
                    yield return null;
                    success=success && !_inRoom && mode==Mode.Title && _link==null && h==null && mob.Count==0;
                    if(success)
                    {
                        OpenRoster(true);ChooseRole(0);Deploy();
                        success=mode==Mode.Fight && h!=null && mob.Count>0;
                        Menu();
                    }
                    CheckEnd(success && _didFight,"host restarted, returned to single player");yield break;
                }
            }
        }
        CheckEnd(false,"timeout");
    }
}
