using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // -batchmode -mistbellAudit <path> -courtMarketCheck. Normal roster, economy,
    // snapshots and combat entry points, with accelerated opponent cleanup.
    void CourtMarketProof(){
        var previous=cam.targetTexture;var active=RenderTexture.active;
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        cam.targetTexture=target;
        try{
            int before=_port.runs;
            int wave=Token("q1").code,quantity=Token("n").code,red=Token("q11").code;
            void Check(bool ok,string label)=>WildAssert(ok,"court "+label);
            void Solo(string name){
                View(1);h.rig.Pose(h,clock);DrawFX(.016f);WildShot(name);
            }
            void TapUI(float x,float y){
                UIClick(x,y);CourtFrame(.015f);cam.Render();
            }
            void Do(DawnOp op,int a,int b=0)=>DawnAction(DawnRequest(op,a,b));
            void Eligible(int hero){
                Check(InCourt&&Gear.cash==DB.start&&wh.source==-1&&Gear.Installed==0&&role==hero,"fresh wallet "+hero);
                for(int i=0;i<4;i++)Check(Gear.cores[i]==DB.basic[hero,i]&&Gear.open[i]==1,"starter and one socket "+hero+"/"+i);
            }
            UnityEngine.Random.InitState(62038);role=0;Menu();cam.Render();
            ClickMenu(MenuEntry.Court);StageRoster();WildShot("01-court-roster");
            UIClick(W-RosterLeft-125,cy+374);Eligible(0);
            _courtMarket.seed=2835; // Stock fixture spans four actual rotations.
            Check(!_elementTrial&&!_forgeActive&&CourtStall&&mob.Count==0&&DawnNear()==0&&!WildModal,"no mandatory pick at landing");
            Solo("02-court-ready");Check(_dawnObjects.ContainsKey(StallKey),"merchant mesh in arena");
            for(int n=0;n<90;n++)CourtWalk(1f/60,4);
            Check(h.p.z<CourtCart.z-1.4f&&DawnNear()==0,"counter cannot hide a shopper");
            for(int n=0;n<240;n++)CourtWalk(1f/60,1);
            View(1);var screen=cam.WorldToViewportPoint(h.p);
            Check(screen.x>.01f&&screen.x<.99f&&DawnNear()<0,"shop camera follows a distant player");
            h.p=-Z*2.4f;h.d=Z;h.v=V.zero;h.run=0;View(1);
            TapUI(cx-236,H-150);Check(wildPage==4&&_dawnShop==0,"open stall via button");
            Solo("03-court-stall");
            TapUI(cx+517,cy+333);
            Check(Art("q1")&&Gear.cash==10&&Gear.pack[Token("q0").code]==1,"buy sword wave by clicking");
            TapUI(cx+615,cy-380);Check(!WildModal,"close shop via button");
            TapUI(cx+161,H-151);
            Check(!CourtStall&&round==1&&mob.Count>0&&DawnNear()<0,"first active wave");
            Solo("04-court-fight");
            Check(!_dawnObjects.ContainsKey(StallKey),"merchant leaves combat");
            int cash=10;
            for(int k=1;k<=4;k++){
                // Normal defeat removal and wave transition. No waits or purchases
                // are needed to trigger the next rest.
                for(int n=0;n<500&&!CourtStall;n++){
                    foreach(var foe in mob)foe.hp=0;
                    Sim(1f/120);
                }
                cash+=DB.courtSolo[k-1];
                Check(CourtStall&&DawnNear()==k&&Gear.cash==cash&&wh.level==k*3&&!_rewardOpen&&mob.Count==0,"solo rest "+k);
                CourtRest(k+1);Check(Gear.cash==cash&&wh.level==k*3,"no duplicate bounty "+k);
                if(k==1){
                    Solo("04b-rest");Check(_dawnObjects.ContainsKey(StallKey),"merchant returns at same location");
                    int order=DawnRequest(DawnOp.Buy,quantity,4);
                    DawnAction(order);DawnAction(order);cash-=40;
                    Check(Gear.cash==cash&&Gem(0,'n')==1,"second stall and exact-once charge");
                    Do(DawnOp.Remove,0,quantity);
                    DawnPage(-1);_dawnSelected=quantity;
                    TapUI(cx-315,cy-152);Check(_dawnSlot==4,"select empty storm socket by click");
                    TapUI(cx+510,cy+322);CourtClose();
                    Check(Gear.socket[4]==quantity&&!Gear.lit[4]&&Gem(1,'n')==0,"storm accepts dormant gem");
                    DawnPage(-1);_dawnRow=1;_dawnInspect=4;Solo("05-court-grey");CourtClose();
                    Do(DawnOp.Toss,quantity,5);
                    Check(DawnNearest()==null&&Market.stones.Count==1,"toss has travel time");
                    DawnLandings(Market,.55f);Solo("06-court-jade");
                    var s=DawnNearest();
                    Check(s!=null&&s.sounded&&_dawnObjects.ContainsKey(s.serial)&&_dawnObjects.ContainsKey(s.serial+200000),"mesh, tray and landing cue");
                    Do(DawnOp.Pick,s.serial,s.serial>>8);Do(DawnOp.Equip,quantity,0);
                    Do(DawnOp.Equip,Token("q0").code);
                    Check(!Gear.lit[0]&&Gear.socket[0]==quantity,"core change does not eject");
                    Do(DawnOp.Equip,wave);Check(Gem(0,'n')==1,"compatible again");
                    int points=wh.spent;Do(DawnOp.Body,DawnStats[0]);Check(wh.spent==points+1,"body point from wave");
                    wildPage=2;Solo("07-court-stats");CourtClose();
                }
                if(k==2){
                    Do(DawnOp.Unlock,0,1);
                    Check(Gear.open[0]==1&&Gear.cash==cash,"no tool no unlock");
                    Do(DawnOp.Store,Token("awl").code,8);cash-=35;
                    Check(Chisels==1&&Gear.open[0]==1,"paid tool held until used");
                    Do(DawnOp.Unlock,0,1);
                    Check(Gear.open[0]==2&&Gear.cash==cash,"private paid second hole");
                }
                if(k==3){
                    Do(DawnOp.Buy,red,12);cash-=30;
                    Check(Art("q11")&&Gear.cash==cash,"install exclusive");
                    Do(DawnOp.Equip,Token("q0").code);
                    Check(!Art("q11")&&!Gear.lit[1]&&Gear.socket[1]==red,"wrong parent kept dormant");
                    Do(DawnOp.Equip,wave);
                }
                if(k==4)Solo("08-court-final");
                CourtLaunch();
                Check(round==k+1&&Gear.cash==cash&&!CourtStall&&Art("q1")&&Gem(0,'n')==1,"launch "+round);
                if(k==1){
                    int held=Gear.cash;
                    Do(DawnOp.Buy,red,4);Check(Gear.cash==held&&!Gear.Carries(red),"cannot buy in combat");
                    mouseWorld=h.p+Z*8;_queuedTwinPoint=mouseWorld;_queuedTwinManual=true;
                    BeginBasic();for(int i=0;i<47;i++)Sim(1f/120);
                    Check(shots.Count==2,"combat uses purchased split");
                    Do(DawnOp.Remove,0,quantity);Check(Gear.socket[0]==quantity,"no swap in flight");
                    Solo("09-court-split");
                }
            }
            Check(boss!=null&&Art("q11")&&Gear.Installed==2,"boss reached with loadout");
            boss.hp=0;for(int n=0;n<250&&mode==Mode.Fight;n++)Sim(1f/120);
            Check(mode==Mode.Won&&_port.runs==before,"victory never creates a voyage");
            WildShot("10-court-result");
            UIClick(cx+253,cy+332);Check(oldTrial&&mode==Mode.Roster&&Market==null&&wh==null,"replay returns to correct roster");
            for(int hero=1;hero<3;hero++){
                ChooseRole(hero);Deploy();Eligible(hero);_courtMarket.seed=FindLot(hero==1?"bq2":"hq2");
                Do(DawnOp.Buy,Token(hero==1?"bq2":"hq2").code);
                Check(Gear.cash==30&&Art(hero==1?"bq2":"hq2"),"alternate basic "+hero);
                CourtLaunch();Pause();WildShot("11-pause-"+hero);OpenRoster(true);
            }
            Menu();CoopOpen();_link=CoopLink.JourneyHost();
            var party=_party=new Party(this);party.SetExpedition(true);party.SetExpedition(false);
            for(int i=0;i<3;i++){party.Occupy(i,true);party.Players[i].Ready=true;}
            CoopBegin();
            void ShotTeam(string name){CoopPose(1f/60);WildShot(name);}
            void Team(int seat,DawnOp op,int a,int b=0)=>party.CourtCommand(seat,_fighters[seat].DawnRequest(op,a,b));
            void Step(int n){for(int i=0;i<n;i++){clock+=1f/60;party.Step();}}
            void Snapshot(){
                using var ms=new MemoryStream();
                party.Write(new BinaryWriter(ms));long size=ms.Length;
                ms.Position=0;party.Read(new BinaryReader(ms));
                Check(size+8<CoopLink.MaxFrame&&ms.Position==size&&party.MarketTrial&&InCourt,"full trial snapshot "+size);
            }
            Check(party.Stage==Party.Pick&&party.Wave==1&&party.MarketTrial&&DawnNear()==0&&mob.Count==0&&!ShowDrop,"select six waves via lobby");
            var b=_fighters[1];var c=_fighters[2];_courtMarket.seed=33;
            Team(0,DawnOp.Buy,wave);Team(0,DawnOp.Want,red);
            party.CourtCommand(1,CourtReady);Step(3);
            Check(party.Players[1].Choice==1&&party.Stage==Party.Pick,"no forced timer while shopping");
            Team(1,DawnOp.Store,red);
            Check(party.Players[1].Choice==0&&b.Gear.cash==70&&b.Gear.pack[red]==1,"teammate order cancels ready");
            Team(1,DawnOp.Store,Token("awl").code);Team(1,DawnOp.Unlock,0,1);Team(1,DawnOp.Toss,red);Step(35);
            Check(Gear.open[0]==1&&b.Gear.open[0]==2&&b.Gear.cash==35,"holes never transfer");
            ShotTeam("12-court-team");Snapshot();
            var ground=Market.stones[0];h.p=ground.at;
            Team(0,DawnOp.Pick,ground.serial,ground.serial>>8);Team(2,DawnOp.Pick,ground.serial,ground.serial>>8);
            Check(Gear.pack[red]==1&&Gear.wish==0&&Market.stones.Count==0&&c.Gear.pack[red]==0,"first pickup wins and clears wish");
            Team(0,DawnOp.Equip,red,0);
            Check(Art("q11")&&Gear.cash==10,"team-funded exclusive");
            party.Occupy(1,false);Step(2);party.Occupy(1,true);b=_fighters[1];
            Check(b.Gear.cash==35&&b.Gear.open[0]==1&&!b.Gear.Carries(red)&&!b._rewardOpen,"rejoin fresh, no wallet reset");
            DawnPage(0);_dawnFor=2;ShotTeam("13-team-shop");CourtClose();
            int payout=0;
            for(int i=1;i<=Party.BossWave;i++){
                Check(party.Stage==Party.Pick&&party.Wave==i&&Gear.cash==10+payout&&Art("q11")&&Gear.open[0]==1,"team balance wave "+i);
                if(i==3){
                    party.Occupy(2,false);party.Occupy(2,true);c=_fighters[2];
                    Check(c.wh.level==wh.level&&c.Gear.cash==100&&c.Gear.Installed==0,"catch up level only");
                }
                for(int j=0;j<3;j++)party.CourtCommand(j,CourtReady);
                Step(1);
                Check(party.Stage==Party.Fight&&party.Wave==i&&party.Left>0&&!CourtStall,"unanimous ready starts wave "+i);
                if(i==1){ShotTeam("14-court-team-fight");Snapshot();}
                if(i<Party.BossWave)payout+=DB.courtTeam[i-1];
                for(int tick=0;tick<300&&party.Stage==Party.Fight;tick++){
                    foreach(var e in mob)e.hp=0;
                    Step(1);
                }
            }
            Check(party.Stage==Party.Won&&_port.runs==before,"six waves and king");
            ShotTeam("15-team-result");Snapshot();party.Regroup();Check(!InCourt&&wh==null&&_dawnObjects.Count==0,"full lobby cleanup");
            CoopLeave("",true);
            CourtPracticeProof();
            StartRun(false,true);
            Check(wild!=null&&!InCourt&&DawnNear()==0&&Gear.cash==100&&Gear.Installed==0,"return to expedition with no trial inheritance");
            Menu();
            Debug.Log("COURT_MARKET_PASS solo + trio + practice + return to island");
        }finally{cam.targetTexture=previous;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);}
    }
    void CourtPracticeProof(){
        OpenRescuePractice();
        string[] clip={"RescueBlade","RescueArrow","RescueHammer"};
        bool wasMuted=muted;muted=false;
        try{
            for(int hero=0;hero<3;hero++){
                ResetRescuePractice(hero);var p=_party.Players[1];
                WildAssert(InCourt&&Gear.cash==DB.start&&DawnNear()>=0&&p.CanRescue,"practice market "+hero);
                if(hero==0){
                    CoopPose(1f/60);WildShot("16-practice");
                    DawnPage(DawnNear());WildShot("17-practice-stall");CourtClose();
                }
                int count=0,rises=0;
                _traceEffect=(name,pitch,gain,pan)=>{if(name.StartsWith(clip[hero],StringComparison.Ordinal))count++;if(name=="RescueRise")rises++;};
                void Swing(bool away,int ticks){
                    int prior=0;
                    for(int i=0;i<ticks&&p.Hp==0;i++){
                        int keys=RescueAttackKeys(this,i);
                        CoopInput(new CombatInput{keys=keys,pressed=keys&~prior,point=away?h.p-X*9:p.P});
                        StepRescuePractice();prior=keys;
                    }
                }
                if(hero==0){
                    Swing(true,14);
                    WildAssert(Art("q0")&&Art("d0")&&count==0&&p.Rescue==0,"ordinary slash cannot revive a player behind the caster");
                    ResetRescuePractice(hero);p=_party.Players[1];_dawn.stride=0;count=0;
                }
                Swing(true,52);
                WildAssert(count==0&&p.Rescue==0,"no V4 contact on whiff "+hero);
                ResetRescuePractice(hero);p=_party.Players[1];count=rises=0;
                Swing(false,380);
                WildAssert(Gear.cash==DB.start+DB.courtTeam[0]&&wh.level==3,"first practice payout "+hero);
                WildAssert(p.Hp>0&&count>0&&rises==1&&_party.Players[0].Damage==0,"live starter V4 "+hero+" contacts "+count);
                _traceEffect=null;
            }
        }finally{_traceEffect=null;muted=wasMuted;CoopLeave("",true);}
    }

    // Only called by the local -coopCheck automation. Clients pick items and
    // ready up using the same envelope and receipt counters as a human player.
    void CourtWireShop(){
        if(_shownStage!=Party.Pick||Gear==null)return;
        var me=_party.Players[MySeat];int turn=_party.Wave;
        if(me.Choice!=0){CoopInput(default);return;}
        int cmd=0,keys=0;
        int n=Token("n").code,rend=Token("q11").code,sword=Token("q1").code;
        int shop=(turn-1)<<2;
        if(turn==1){
            if(MySeat==0){
                if(!Art("q1"))cmd=DawnRequest(DawnOp.Buy,sword);
                else if(Gear.pack[n]==0&&Gem(0,'n')==0||Gear.pack[rend]==0&&!Art("q11")){
                    int need=Gear.pack[n]==0&&Gem(0,'n')==0?n:rend;
                    if(Gear.wish!=need)cmd=DawnRequest(DawnOp.Want,need);
                    else{
                        var stone=Market.stones.Find(item=>item.item==need);
                        if(stone!=null){
                            if(DawnReachable(stone))cmd=DawnRequest(DawnOp.Pick,stone.serial,stone.serial>>8);
                            else {
                                V d=stone.at-h.p;
                                keys=(d.x<-.6f?1:d.x>.6f?2:0)|(d.z>.6f?4:d.z<-.6f?8:0);
                            }
                        }
                    }
                }else if(Gem(0,'n')==0)cmd=DawnRequest(DawnOp.Equip,n,0);
                else cmd=CourtReady;
            }else{
                int item=MySeat==1?n:rend;
                if(Gear.pack[item]>0)cmd=DawnRequest(DawnOp.Toss,item);
                else if(Gear.paid>0)cmd=CourtReady;
                else if(_fighters[0]?.Gear?.wish==item)cmd=DawnRequest(DawnOp.Store,item);
            }
        }else if(MySeat==0&&Gear.open[0]==1){
            cmd=Chisels>0?DawnRequest(DawnOp.Unlock,0,1):DawnRequest(DawnOp.Store,Token("awl").code,shop);
        }else if(MySeat==0&&!Art("q11")){
            cmd=DawnRequest(DawnOp.Equip,rend,1);
        }else if(wh.level/3>wh.spent&&CanGrow(stats[DawnStats[0]])){
            cmd=DawnRequest(DawnOp.Body,DawnStats[0]);
        }else if(turn>=3&&DawnStock(turn-1,Token("d"),role)&&Gear.cash>=Token("d").price&&!Gear.sold.Contains(DawnSku(turn-1,Token("d").code))){
            cmd=DawnRequest(DawnOp.Buy,Token("d").code,shop|1);
        }else if(clock-_dropBorn>.26f)cmd=CourtReady;
        CoopInput(new CombatInput{keys=keys},cmd);
    }


    // The expedition input driver plays four waves and the king without
    // teleporting, modifying combat state, killing foes or granting free items.
    // Repeat the archer seeds with a mobile player. Moving away from
    // crowds while drawing is possible with ordinary WASD input.
    V _courtRetreat;
    V CourtKite(int tick,V delta){
        if(tick%12!=0&&_courtRetreat.sqrMagnitude>0)return _courtRetreat;
        float best=float.NegativeInfinity;
        for(int i=0;i<8;i++){
            V direction=Dir(i*PI*.25f);
            V next=ClampArena(h.p+direction*3.2f);
            float score=Dist(next,h.p)-.15f*next.magnitude;
            foreach(var u in mob)if(Live(u)){
                float separation=Dist(next,u.p);
                score-=Max(0,5.5f-separation);
            }
            score-=Max(0,Dist(next,h.p+delta)-8);
            if(score<=best)continue;
            best=score;_courtRetreat=direction*8;
        }
        return _courtRetreat;
    }
    void CourtJourney(){
        int wins=0,attempts=0;
        foreach(int seed in new[]{81741,55309,29017})for(int i=0;i<3;i++)for(int strategy=0;strategy<(i==1?4:2);strategy++){
            UnityEngine.Random.InitState(seed);role=i;OpenRoster(true);Deploy();
            _dawnRoute=true;_dawnStrategy=strategy%2==0?0:2;_courtRetreat=V.zero;
            int tick=0,arrival=-1;
            while(mode==Mode.Fight&&tick<60*360){
                if(CourtStall){
                    DawnRouteVisit(0,_courtMarket.next);
                    if(_courtMarket.next==5)arrival=tick;
                    _lastAudit=0;CourtLaunch();
                }
                var foe=Nearest(h.p);
                if(foe!=null&&finale<=0)AuditAttack(foe,tick,kite:strategy>=2);
                else {ApplyCombat(default);_lastAudit=0;}
                Sim(1/120f);Sim(1/120f);clock+=1/60f;tick++;
                fx.Clear();nums.Clear();
            }
            WildAssert(mode==Mode.Won||mode==Mode.Lost,"court journey ended");
            WildAssert(Gear.cash+Gear.paid==DB.start+Gear.earned&&(strategy%2==0?Gear.paid>0:Gear.paid==0),"court journey balanced");
            if(mode==Mode.Won)wins++;attempts++;
            Debug.Log($"COURT_JOURNEY seed={seed} hero={role} shop={strategy%2==0} mobile={strategy>=2} result={mode} round={round} kills={kills} hp={h.hp} battle={tick/60f:F1} boss={(arrival<0?-1:(tick-arrival)/60f):F1} paid={Gear.paid} active={Gear.Installed} body={wh.spent}");
            Menu();
        }
        Debug.Log($"COURT_JOURNEY_PASS finished={attempts} wins={wins}");
    }

}
