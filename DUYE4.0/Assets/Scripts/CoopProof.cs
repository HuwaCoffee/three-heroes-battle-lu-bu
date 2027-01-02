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
        _harborWire=_wildProof&&Array.IndexOf(args,"-harborWire")>=0;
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
        CheckDownCamera(m);
        CheckRescueWeapons(m);
        CheckTrialStages(m);
        CheckExpeditionRescue(m);
        CoopLeave("",true);auto=true;
        Require(_court.localScale==V.one && Abs(ClampArena(X*40).x-12.62f)<.001f);
        Debug.Log("COOP COMBAT CHECK skills, release aim, ally heals, duplicate heroes, rejoin and frame size="+length);
    }

    void CheckDownCamera(Party m)
    {
        m.Begin();
        foreach(var e in mob)e.stun=60;
        h.iframe=0;Hurt(5,h.p-Z);
        float kick=shake;
        m.Step();
        Require(kick>0&&shake>0&&shake<kick);
        h.iframe=0;h.hp=1;Hurt(10,h.p-Z);
        m.Step();
        Require(h.hp<=0&&m.Players[0].Down);
        CoopPose(1f/60);
        V still=cam.transform.position;
        float drift=0;
        for(int i=0;i<180;i++){
            // A boss impact can still reach the host's effects after the host falls.
            if(i==60)Impact(h.p+X*4,fire,.14f);
            m.Step();clock+=1f/60;
            if(i%15==0){CoopPose(1f/60);drift=Max(drift,Dist(still,cam.transform.position));}
        }
        Debug.Log($"COOP DOWN CAMERA kick={kick:F3} residual={shake:F4} drift={drift:F5}");
        Require(shake==0&&shakeZoom==0&&drift<.0001f);
    }

    void CheckExpeditionRescue(Party m)
    {
        for(int i=0;i<3;i++)m.Players[i].Kind=i;
        m.SetExpedition(true);m.Begin();
        foreach(var c in _fighters)c.WildCancel();
        var fallen=m.Players[0];var helper=m.Players[2];
        h.p=Isles[0].p;helper.unit.p=h.p+X*1.7f;
        void Fall(){
            h.iframe=0;h.hp=1;Hurt(10,h.p-Z);
            m.Step();
            Require(fallen.CanRescue&&fallen.Rescue==0&&shake==0);
        }
        void Swing(){
            m.Input(2,new CombatInput{keys=CombatInput.LeftMouse,pressed=CombatInput.LeftMouse,point=h.p},0,m.Wave,m.Cycle);
            m.Step();
        }
        void Help(){
            Swing();
            for(int t=0;t<400&&fallen.Hp==0;t++){
                m.Input(2,new CombatInput{keys=CombatInput.LeftMouse,point=h.p},0,m.Wave,m.Cycle);
                m.Step();
            }
            m.Input(2,default,0,m.Wave,m.Cycle);
            Require(fallen.Hp==40&&!fallen.Down&&fallen.Tier>0&&fallen.Rescue==0&&h.iframe==1.5f);
            Hurt(8,h.p-X);Require(fallen.Hp==40&&shake==0);
            for(int t=0;t<95;t++)m.Step();
            Hurt(8,h.p-X);Require(fallen.Hp==32&&shake>0);
        }
        Fall();
        // F can still collect the adjacent supply while a teammate waits for help.
        wild.drops[1]=h.p;
        WildCommand(2,1,V.zero);
        Require(helper.fighter.WildTaken(1)&&fallen.Rescue==0);
        Swing();m.Input(2,default,0,m.Wave,m.Cycle);
        for(int t=0;t<35;t++)m.Step();
        Require(fallen.Rescue>0&&m.GraceLeft(fallen)>0);
        for(int t=0;t<31*60;t++)m.Step();
        Require(m.Stage==Party.Fight&&fallen.CanRescue&&fallen.Rescue==0&&shake==0);
        Help();Fall();Require(m.RescueLimit(fallen)==115);Help();
        Fall();Require(m.RescueLimit(fallen)==130);
        V spawn=h.p;
        for(int t=0;t<60;t++){
            m.Input(0,new CombatInput{keys=2|CombatInput.Fire,pressed=CombatInput.Roll},0,m.Wave,m.Cycle);
            m.Step();
        }
        Require(Dist(spawn,h.p)>.70f&&Dist(spawn,h.p)<.81f&&fallen.Hp==0&&h.act==0);
        h.p=Isles[0].p;wild.guard=Dist(Isles[1].p,h.p)>17?1:2;
        WildNight(false);
        Require(Dist(h.p,fallen.DownAt)<.001f&&Dist(h.p,spawn)>4f);
        V pulled=h.p;m.Step();
        Require(Dist(pulled,h.p)<.02f&&fallen.CanRescue&&m.RescueLimit(fallen)==130);
        WildAdvance(WildFirst);
        Require(!fallen.Down&&fallen.Tier==0&&fallen.Hp>0);
        Debug.Log("COOP EXPEDITION RESCUE pickup, 31s idle, repeat revives, crawl, night pull, dawn reset passed="+!verificationFailed);
    }

    void CheckRescueWeapons(Party m)
    {
        void Start(int first,int second){
            m.Players[0].Kind=first;m.Players[1].Kind=second;m.Players[2].Kind=1;
            m.Begin();
            // Keep the 15 m sword wave's exit path clear in rescue-only timing runs.
            foreach(var e in mob){e.stun=100;e.p=X*12+Z*7;}
            var fallen=m.Players[2];fallen.unit.hp=0;fallen.unit.p=V.zero;
            h.p=-X*(first==1?7:1.8f);
            _fighters[1].h.p=Z*(second==1?7:1.8f);
            m.Step();
        }
        void TimeRescue(int first,int second=-1,string upgrade="",int tier=0,bool tap=false){
            Start(first,Max(0,second));
            if(upgrade!="")Take(upgrade);
            if(tap)h.p=-X*2.5f;
            var p=m.Players[2];p.Tier=tier;int[] prior=new int[2];
            int target=m.RescueLimit(p);
            int ticks=0;
            while(ticks<420&&p.Hp==0){
                for(int i=0;i<(second<0?1:2);i++){
                    int keys=tap?(ticks%18==0?CombatInput.LeftMouse:0):RescueAttackKeys(_fighters[i],ticks);
                    m.Input(i,new CombatInput{keys=keys,pressed=keys&~prior[i],point=p.P},0,m.Wave,m.Cycle);
                    prior[i]=keys;
                }
                m.Step();ticks++;
            }
            Debug.Log($"COOP RESCUE TIME roles={first}/{second} upgrade={(tap?"tap":upgrade)} target={target} ticks={ticks} seconds={ticks/60f:F2} hp={p.Hp}");
            Require(p.Hp==32&&p.Tier==Min(2,tier+1)&&p.Rescue==0);
            if(upgrade!="")Require(ticks>=132&&ticks<=300);
            else Require(second<0?ticks>=170&&ticks<=252+60*tier:ticks>=78&&ticks<=132+36*tier);
            foreach(var member in m.Players)Require(member.Damage==0&&member.Energy==0);
        }
        for(int tier=0;tier<=2;tier++){
            TimeRescue(0,tier:tier);TimeRescue(1,tier:tier);TimeRescue(2,tier:tier);
            TimeRescue(0,1,tier:tier);TimeRescue(0,2,tier:tier);TimeRescue(1,2,tier:tier);
        }
        foreach(string mod in new[]{"J01","J02","J03","J04"})TimeRescue(0,-1,mod);
        TimeRescue(1,tap:true);
        foreach(string mod in new[]{"R01","R03","R05"})TimeRescue(1,-1,mod);
        foreach(string mod in new[]{"H01","H03","H04"})TimeRescue(2,-1,mod);
        // A wave that continues past the teammate can still damage a real enemy.
        Start(0,1);Take("J02");
        var rear=m.Foes[0].unit;rear.hp=rear.max=1000;rear.p=X*6;
        m.Input(0,new CombatInput{keys=CombatInput.LeftMouse,pressed=CombatInput.LeftMouse,point=V.zero},0,m.Wave,m.Cycle);
        m.Step();m.Input(0,default,0,m.Wave,m.Cycle);
        for(int i=0;i<44;i++)m.Step();
        Require(m.Players[2].Rescue==Aid.sword+Aid.swordWave&&rear.hp<rear.max&&m.Players[0].Damage==rear.max-rear.hp);
        Debug.Log($"COOP RESCUE WAVE progress={m.Players[2].Rescue} rear={rear.max-rear.hp} credited={m.Players[0].Damage}");
        // Ordinary damage multipliers must not leak into rescue, including charged attacks.
        foreach(int hero in new[]{0,1,2}){
            Start(hero,0);
            if(hero==2)Take("H03");
            Take("F01");
            panel["ATK"]=400;panel["ALL"]=150;panel["CR"]=100;
            var ally=m.Players[2];int old=0;
            for(int t=0;t<140&&ally.Rescue==0;t++){
                int keys=RescueAttackKeys(this,t);
                m.Input(0,new CombatInput{keys=keys,pressed=keys&~old,point=ally.P},0,m.Wave,m.Cycle);
                old=keys;m.Step();
            }
            Debug.Log($"COOP RESCUE STATS hero={hero} atk={S("ATK")} all={S("ALL")} rescue={ally.Rescue:F2}");
            Require(Abs(ally.Rescue-(hero==0?13:hero==1?15:45))<.01f&&spirit==0);
        }

        Start(0,1);
        var fallen=m.Players[2];
        h.hp=50;Take("J13");
        float savedHP=h.hp;
        m.Input(0,new CombatInput{keys=CombatInput.Skill,pressed=CombatInput.Skill},0,m.Wave,m.Cycle);
        for(int i=0;i<25;i++)m.Step();
        Require(fallen.Rescue>0&&h.hp==savedHP&&spirit==0&&amount[1]==0);
        float before=fallen.Rescue;
        var enemy=m.Foes[0].unit;enemy.p=fallen.P+Z;enemy.hp=10000;
        for(int i=0;i<12;i++)m.Step();
        Require(fallen.Rescue>before&&enemy.hp<10000&&amount[1]>0&&spirit>0);
        m.Occupy(2,false);m.Occupy(2,true);
        Require(m.Players[2].Rescue==0&&m.Players[2].Hp>0);
        Start(1,2);
        h.p=-X*3;
        // A fan without the multi-hit upgrade credits at most one arrow.
        var bowInput=new CombatInput{keys=CombatInput.Right,pressed=CombatInput.Right,point=m.Players[2].P};
        m.Input(0,bowInput,0,m.Wave,m.Cycle);m.Step();
        bowInput.keys=bowInput.pressed=0;m.Input(0,bowInput,0,m.Wave,m.Cycle);
        for(int i=0;i<74;i++)m.Step();
        Require(Abs(m.Players[2].Rescue-20)<.01f&&spirit==0);
        _fighters[1].spirit=100;
        m.Input(1,new CombatInput{pressed=CombatInput.Ultra,point=V.zero},0,m.Wave,m.Cycle);
        for(int i=0;i<55;i++)m.Step();
        Require(m.Players[2].Rescue>90&&m.Players[2].Hp==0);
        Debug.Log("COOP RESCUE WEAPONS ranged, team, skills, simultaneous foe, seat replacement passed="+!verificationFailed);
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
        Require(m.RescueLimit(fallen)==100&&m.GraceTicks==180);
        void Tap(int seat,V point){
            m.Input(seat,new CombatInput{keys=CombatInput.LeftMouse,pressed=CombatInput.LeftMouse,point=point},0,m.Wave,m.Cycle);
            m.Step();m.Input(seat,default,0,m.Wave,m.Cycle);
        }
        for(int t=0;t<250;t++){
            m.Input(0,new CombatInput{keys=CombatInput.Interact,pressed=t==0?CombatInput.Interact:0},0,m.Wave,m.Cycle);
            m.Step();
        }
        Require(fallen.CanRescue&&fallen.Rescue==0);
        Tap(0,h.p-X);Steps(36);Require(fallen.Rescue==0);
        h.p=fallen.P-X*4;
        Tap(0,fallen.P);Steps(36);Require(fallen.Rescue==0);
        h.p=fallen.P-X*1.75f;
        Tap(0,fallen.P);Steps(35);
        Require(Abs(fallen.Rescue-13)<.001f&&spirit==0&&m.Players[0].Damage==0);
        float retained=fallen.Rescue;
        int left=m.GraceLeft(fallen);
        h.p=fallen.P-X*6;
        Replay();Require(m.GraceLeft(fallen)==left&&fallen.Rescue==retained&&fallen.CanRescue);
        Steps(left);Require(fallen.Rescue==retained);
        Steps(24);Require(Abs(fallen.Rescue-(retained-4.8f))<.001f);
        _fighters[2].h.p=fallen.P+X*1.8f;
        Tap(2,fallen.P);Steps(18);
        Require(fallen.Rescue>retained&&m.GraceLeft(fallen)>110&&fallen.Hp==0);
        Steps(380);Require(fallen.Rescue==0&&fallen.RescueUntil==0&&fallen.CanRescue);
        h.p=fallen.P-X*1.75f;
        for(int t=0;t<240&&fallen.Hp==0;t++){
            int cut=t%30==0?CombatInput.LeftMouse:0;
            m.Input(0,new CombatInput{keys=cut,pressed=cut,point=fallen.P},0,m.Wave,m.Cycle);
            m.Input(2,new CombatInput{keys=CombatInput.LeftMouse,pressed=t==0?CombatInput.LeftMouse:0,point=fallen.P},0,m.Wave,m.Cycle);
            m.Step();
        }
        Require(fallen.Hp==32&&fallen.Tier==1&&fallen.Rescue==0&&fallen.unit.iframe==1.5f);
        Require(m.Players[0].Damage==0&&m.Players[2].Damage==0);
        fallen.unit.hp=0;m.Step();Tap(0,fallen.P);Steps(70);
        Require(fallen.Hp==0&&fallen.Rescue>0&&fallen.CanRescue&&m.RescueLimit(fallen)==115);
        Replay();Require(m.RescueLimit(fallen)==115&&fallen.CanRescue);
        Debug.Log("COOP RESCUE CHECK F ignored, misses, hit, replay, grace, decay, assist, zero, repeat rescue passed="+!verificationFailed);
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
        Require(m.FightTicks==0&&m.Kills==0&&m.Batch==1&&fallen.Tier==0&&got.Count==0);
        Debug.Log($"COOP TRIAL CHECK waves={Party.Rounds.Length} guards={total} rescue, capacity, fire, king, wipe and restart passed={!verificationFailed}");
    }

    int _botKeys;
    bool _checkRescue;
    void CoopBot()
    {
        if(_harborWire)PortWirePrepare();
        if(_wildProof&&InExpedition){WildBot();return;}
        if(InCourt&&_party.Stage==Party.Pick){CourtWireShop();return;}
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
            // A real guest moves the casualty, the other guest swings at the new position.
            var targetSeat=_party.Players[1];
            if(targetSeat.CanRescue){
                float moved=Dist(targetSeat.P,targetSeat.DownAt);
                if(MySeat==1&&moved<.62f)keys=targetSeat.Tier==1?1:2;
                if(MySeat==2&&moved>.48f&&_party.FightTicks>=60)
                    keys=RescueAttackKeys(this,_party.Tick);
            }
            CoopInput(new CombatInput{keys=keys,pressed=keys&~_botKeys,point=targetSeat.P});
            _botKeys=keys;return;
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
        if(DawnWireBot()||DawnLateInput())return;
        int command=0,keys=0;
        V point=h.p+Z*3;
        if(wh.source!=-1&&_options.Count>0)command=(wh.port.back?14:4)+MySeat%_options.Count;
        else if(wild.phase==0&&wild.ages[MySeat]<=0){
            command=7;wildPoint=ProofPin(MySeat);
        }else if(_party.Players[1].Hp==0){
            point=_party.Players[1].P;
            var fallen=_party.Players[1];
            float crawled=Dist(fallen.P,fallen.DownAt);
            if(MySeat==1&&fallen.CanRescue&&crawled<.64f)keys=2;
            if(MySeat==2&&crawled>.45f)keys=RescueAttackKeys(this,_party.Tick);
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
        bool checkMist=Array.IndexOf(Environment.GetCommandLineArgs(),"-mistWire")>=0;
        float edge=0;
        bool sawMotion=false;
        float lastRescue=-1;
        bool waitingShot=false,progressShot=false,crawlSeen=false,lobbyShot=false;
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
                if(_harborWire&&!lobbyShot&&m.Stage==Party.Waiting&&m.CanStart&&age>.25f){
                    lobbyShot=true;CoopShot("wire-lobby-"+MySeat);
                }
                if(hosting&&m.CanStart&&age>(_harborWire?1.2f:.5f)){
                    CoopBegin();
                    // Reproducible stock for a cross-hero gift, a discounted
                    // signature and a tool after the first night. No granted items.
                    if(wild!=null){wild.seed=85360;wild.course.Begin(wild);}
                }
                if(!InExpedition)continue;
                Advance($"arrival z={h.p.z:F1}");continue;
            }
            if(step==1){
                if(!_dawnWireFinished||!Everyone(c=>c.wh.source==-1))continue;
                if(!Array.TrueForAll(m.Players,p=>p.P.z< -100))continue;
                bool pins=true;
                for(int i=0;i<3;i++)if(Dist(wild.pins[i],ProofPin(i))>.1f)pins=false;
                if(!pins)continue;
                if(_harborWire&&!PortWireItems()){CheckEnd(false,"loadout or remote flip mismatch");yield break;}
                if(_harborWire)CoopShot("wire-field-"+MySeat);
                Advance("three shoppers, three physical drops and distant pins");
                if(hosting){Gather(Isles[0].p);m.Players[1].unit.hp=0;}
                continue;
            }
            if(step==2){
                var fallen=m.Players[1];
                if(!crawlSeen&&fallen.CanRescue&&Dist(fallen.P,fallen.DownAt)>.48f){
                    crawlSeen=true;
                    Debug.Log($"COOP_CRAWL seat={MySeat} distance={Dist(fallen.P,fallen.DownAt):F2} target={m.RescueLimit(fallen)}");
                    CoopShot("world-crawl-"+MySeat);
                }
                if(!waitingShot&&fallen.CanRescue){
                    waitingShot=true;
                    var helper=m.Players[2].fighter;
                    Debug.Log($"COOP_DOWN seat={MySeat} helper={helper.role} upgrade={helper.Gear.Row(0).id} distance={Dist(helper.h.p,fallen.P):F2} blocked={WildBlocked(helper.h.p,fallen.P)}");
                    CoopShot("world-down-"+MySeat);
                }
                if(!progressShot&&m.RescueFraction(fallen)>=.4f){
                    progressShot=true;CoopShot("world-rescue-"+MySeat);
                }
                if(hosting&&fallen.Rescue!=lastRescue&&m.FightTicks<620&&m.GraceLeft(fallen)==m.GraceTicks){
                    lastRescue=fallen.Rescue;
                    Debug.Log($"COOP_PROGRESS tick={m.FightTicks} rescue={fallen.Rescue:F2} grace={m.GraceLeft(fallen)}");
                }
                if(fallen.Rescue>0)rescuing=true;
                if(!rescuing||fallen.Hp==0)continue;
                if(!crawlSeen||fallen.Tier!=1){CheckEnd(false,"expedition crawl or tier missing");yield break;}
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
                    if(checkMist){wild.left=405.35f;wild.course.Sample(wild);}
                    Gather(Isles[4].p-Z*5);WildExplore();
                    var lead=mob.Find(e=>e.wildLead&&e.wildSite==4);
                    lead.hp=lead.max*.6f;WildRetinue();
                }
                Advance("all personal drops claimed");continue;
            }
            if(step<=9){
                if(step==5){
                    if(checkMist&&wild.phase==0&&wild.mist.moving){
                        if(edge==0)edge=wild.radius;
                        var f=wild.mist;
                        if(!sawMotion&&edge-wild.radius>.18f){
                            if(f.round!=1||f.goalRadius!=244||Abs(f.travel-wild.left+300)>.01f||
                                Dist(wild.fogCenter,V.Lerp(V.zero,f.goal,1-f.travel/105))>.002f){
                                CheckEnd(false,"moving mist snapshot out of sync");yield break;
                            }
                            sawMotion=true;
                            Debug.Log($"MIST_WIRE_PASS seat={MySeat} left={wild.left:F3} edge={wild.radius:F3} center={f.center} goal={f.goal} next={f.goalRadius}");
                            VisitPage(Leaf.Map);
                            if(!MovingAtlas){CheckEnd(false,"moving map unavailable");yield break;}
                            CoopShot("moving-map-"+MySeat);PreviousPage();
                        }
                    }
                    if(checkMist&&wild.phase!=0&&!sawMotion){CheckEnd(false,"no live edge");yield break;}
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
                    if(phase==2){
                        if(hosting&&age<.60f)Gather(Reach41(DawnSite(32),DawnSite(32)-Z*2.74f-X*2.3f));
                        if(hosting&&age>4&&_dawnLateOK){Gather(Isles[wild.guard].p);wild.left=.01f;}
                    }else if(phase==1||phase==3){
                        if(hosting&&age>1.25f)foreach(var e in mob)e.hp=0;
                    }else if(hosting&&age>1.25f){
                        if(phase!=4)Gather(Isles[wild.guard].p);
                        wild.left=.01f;
                    }
                    continue;
                }
                if(phase==2&&!_dawnLateOK){CheckEnd(false,"second day skill or sound failed to reach this player");yield break;}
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
                if(_harborWire&&!PortWireResult()){CheckEnd(false,"ledger mismatch");yield break;}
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
        bool receivedProgress=false,rescueDone=false,crawlSeen=false;
        int rescuesSeen=0;
        int seenDrops=0;
        bool seededRescue=false;int waveBegan=0;
        bool hosting=_proof=="host"||_proof=="lan"||_proof=="web"||_proof=="direct";
        if(hosting)
        {
            CoopShot("home");
            if(rt!=null)
            {
                ClickMenu(MenuEntry.Team);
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
                    CoopBegin();if(InCourt)_courtMarket.seed=33;
                }
            }
            if(dropsOnly&&m.Stage!=Party.Waiting){
                if(m.Stage==Party.Pick){
                    if(Time.realtimeSinceStartup-_proofStart>95){CheckEnd(false,"stalled at market "+m.Wave);yield break;}
                    if(m.Wave==1&&Market.stones.Count>0&&!File.Exists(Path.Combine(_proofDir,"transfer-"+MySeat+".png")))
                        CoopShot("transfer-"+MySeat);
                    continue;
                }
                if(m.Stage==Party.Fight&&m.Wave>seenDrops){
                    var main=_fighters[0];
                    bool valid=m.Wave==seenDrops+1&&InCourt&&m.MarketTrial&&main.Art("q1")&&main.Gem(0,'n')==1&&
                        (m.Wave==1?main.Gear.pack[Token("q11").code]==1&&main.Gear.open[0]==1:main.Art("q11")&&main.Gear.open[0]==2)&&
                        _fighters[1].Gear.open[0]==1&&_fighters[2].Gear.open[0]==1&&Market.stones.Count==0;
                    if(!valid){CheckEnd(false,"market state mismatch "+m.Wave);yield break;}
                    seenDrops++;waveBegan=m.Tick;
                    Debug.Log($"COURT_WIRE seat={MySeat} wave={m.Wave} cash={Gear.cash} body={wh.spent} level={wh.level} core={main.Gear.Row(0).name} count={main.Gem(0,'n')} wound={main.Art("q11")}");
                    if(m.Wave==Party.BossWave){
                        if(hosting){CoopShot("king");yield return new WaitForSecondsRealtime(.9f);}
                        CheckEnd(seenDrops==7&&wh.level==15&&wh.spent>0,"market trades, six bounties, king reached");yield break;
                    }
                }
                if(hosting&&_checkRescue&&!seededRescue&&m.Stage==Party.Fight){
                    seededRescue=true;
                    var fallen=m.Players[1];fallen.unit.hp=0;
                    h.p=fallen.P-X*1.85f;_fighters[2].h.p=fallen.P+X*1.85f;
                    foreach(var e in mob)e.stun=60;
                }
                if(_checkRescue&&!rescueDone){
                    var fallen=m.Players[1];
                    if(m.FightTicks>1650||m.Wave!=1||m.FightTicks<60&&fallen.Rescue>0){
                        CheckEnd(false,"invalid rescue timing");yield break;
                    }
                    if(fallen.CanRescue){
                        if(fallen.Tier!=rescuesSeen){CheckEnd(false,"wrong rescue tier");yield break;}
                        if(!crawlSeen&&Dist(fallen.P,fallen.DownAt)>.45f){
                            crawlSeen=true;
                            Debug.Log($"COOP_CRAWL seat={MySeat} tier={fallen.Tier} target={m.RescueLimit(fallen)} moved={Dist(fallen.P,fallen.DownAt):F2}");
                        }
                        if(!receivedProgress&&fallen.Rescue>0){
                            receivedProgress=true;CoopShot($"trial-crawl-{MySeat}-{rescuesSeen}");
                        }
                        continue;
                    }
                    if(!receivedProgress||fallen.Hp==0)continue;
                    if(!crawlSeen||m.FightTicks<=60||fallen.Hp!=32||fallen.Tier!=Min(2,rescuesSeen+1)){
                        CheckEnd(false,"rescue progress or HP");yield break;
                    }
                    rescuesSeen++;rescueDone=rescuesSeen==3;
                    receivedProgress=crawlSeen=false;
                    Debug.Log($"COOP_RESCUE seat={MySeat} count={rescuesSeen} ticks={m.FightTicks} hp={fallen.Hp}");
                    if(hosting){
                        yield return new WaitForSecondsRealtime(.6f);
                        if(!rescueDone)fallen.unit.hp=0;
                    }
                    if(!rescueDone)continue;
                }
                // Speed up enemy cleanup only. Real clients submit every trade and ready request.
                if(hosting&&m.Stage==Party.Fight&&m.Tick-waveBegan>=26)foreach(var e in mob)e.hp=0;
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
                        success=mode==Mode.Fight&&CourtStall&&!WildModal&&mob.Count==0&&Gear.cash==DB.start;
                        if(success){CourtLaunch();success=mob.Count>0&&!CourtStall;}
                        Menu();
                    }
                    CheckEnd(success && _didFight,"host restarted, returned to single player");yield break;
                }
            }
        }
        CheckEnd(false,"timeout");
    }
}
