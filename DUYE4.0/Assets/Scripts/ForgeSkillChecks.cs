using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Deterministic targets, real cast input and damage paths. Invoked only by -forgeCheck.
    const float ForgeDt=1f/120;
    const int FQ=CombatInput.Fire,FL=CombatInput.LeftMouse,FE=CombatInput.Skill,
        FR=CombatInput.Ultra,FD=CombatInput.Roll,FM=CombatInput.Right;
    Unit ForgeSetup(int who,string code,bool companion=false){
        role=who;oldTrial=true;_forgeBuddy=companion;
        _forgeSaved[role]=ForgeBoard.Read(role,code,_forgeTuning);
        if(_forgeSaved[role]==null)throw new System.InvalidOperationException("Illegal loadout "+code);
        StartRun();ForgeBegin();quota=0;
        panel["CR"]=panel["DV"]=panel["DR"]=panel["ALL"]=0;panel["ATK"]=100;
        h.p=V.zero;h.d=X;h.iframe=0;noticeT=0;
        foreach(var u in mob){u.wait=900;u.cool=900;u.speed=0;u.rig.root.gameObject.SetActive(false);}
        ClearFX();
        return ForgeShow(0,X*2);
    }
    Unit ForgeShow(int i,V pos){
        Unit e=mob[i];e.p=pos;e.wait=0;e.hp=e.max=10000;e.d=(h.p-pos).normalized;
        e.rig.root.gameObject.SetActive(true);return e;
    }
    void ForgePlay(int ticks,int keys=0,int pressed=0,V? cursor=null){
        for(int i=0;i<ticks;i++){
            if(mode!=Mode.Fight)throw new System.InvalidOperationException("Left court at "+timer);
            ApplyCombat(new CombatInput{keys=keys,pressed=i==0?pressed:0,point=cursor??(X*10)});
            Sim(ForgeDt);
        }
    }
    void ForgeExpect(bool passed,string label){
        if(!passed)throw new System.InvalidOperationException($"{label} t={timer:F3} {_forge?.Code()} action={h.act} phase={h.phase:F3} hero={h.p} attacks={uses[0]}/{uses[1]}/{uses[2]} hp={h.hp} damage={amount[0]}/{amount[1]}/{amount[2]}/{amount[3]} hits={hits[0]}/{hits[1]}/{hits[2]}/{hits[3]}");
        WildAssert(true,label);
    }
    void CheckForgeSkills(){
        var a=ForgeSetup(0,"JQ|JE|JR2,JR2A|D0");
        a.hp*=.38f;ForgeCycleHealth();
        var elite=Spawn(3,X*7);
        ForgeExpect(a.max==50000&&a.hp==19000&&elite.max==enemies[3].hp*5,"Health x5 preserves current and incoming HP ratios");
        ForgeCycleHealth();ForgeCycleHealth();
        ForgeExpect(Abs(a.hp-3800)<.01f&&a.max==10000&&elite.max==enemies[3].hp,"Health x20 then x1 restores normal HP");
        elite.wait=0;elite.cool=0;elite.speed=2;elite.rig.root.gameObject.SetActive(true);
        a.Start(1,1.5f);a.phase=.2f;
        ForgePlay(1,FR|1,FR);ForgePlay(15);
        V sealedPoint=a.p,enemyPoint=elite.p;
        ForgeExpect(_forgeSealed.Contains(a)&&a.act==0&&h.act==6&&_forgeRetreat&&_forgeSealed.Count==1,"JR2 interrupts the struck enemy only");
        a.speed=5;a.cool=0;
        ForgePlay(80);
        ForgeExpect(a.p==sealedPoint&&a.cool==0&&a.act==0&&elite.p!=enemyPoint&&h.iframe>0,"JR2 prevents movement and attacks while unstruck enemies move");
        ForgeShot("19-seal");
        ForgePlay(193);
        ForgeExpect(h.act==0&&_forgeSealed.Count==0&&slashes==14&&Dist(h.p,V.zero)<.09f,"JR2A returns on the last beat and unseals on time");
        ForgePlay(45);
        ForgeExpect(a.p!=sealedPoint||a.act!=0,"JR2 enemies resume after the final slash");

        a=ForgeSetup(0,"JQ|JE|JR1|D0");
        var other=ForgeShow(1,-X*3);
        Hit(a,120,3,h.p,0); // Damage before the first slash must not count.
        ForgePlay(1,FR,FR);ForgePlay(111);
        ForgeExpect(_forgeMarks.TryGetValue(a,out int n)&&n==600&&a.hp==9280&&_forgeMarks.Count==1,"JR1 includes the marking hit and excludes prior damage");
        Hit(a,400,3,h.p,0);
        ForgeShot("20-mark");FinishOmni();
        ForgeExpect(_forgeLastBurst==300&&_forgeLastHits==1&&a.hp==8580&&other.hp==10000&&_forgeMarks.Count==0,"JR1 600 + 400 actual damage yields one 300 burst");
        ForgeOmniEnd();
        ForgeExpect(a.hp==8580,"JR1 never repeats or recursively charges");
        ForgePlay(8);ForgeShot("21-burst");
        a=ForgeSetup(0,"JQ|JE|JR1,U04|D0");
        ForgePlay(1,FR,FR);ForgePlay(290);
        ForgeExpect(_forgeLastBurst==518&&amount[2]==1725&&h.act==0&&hits[3]==1,"JR1 natural end after 15 hits, U04 applies only once");
        a=ForgeSetup(0,"JQ|JE|JR1,JR1A|D0",true);
        ForgePlay(1,FR,FR);ForgePlay(14);a.p=h.p-X*9.2f;
        ForgePlay(92);
        ForgeExpect(steps==13&&_forgeChased&&h.duration<2.1f&&_forgeMarks[a]==amount[2]+18,"JR1A spends two hits and counts the companion's real shot");
        ForgePlay(150);
        ForgeExpect(h.act==0&&_forgeMarks.Count==0&&slashes==13&&_forgeLastBurst==401,"JR1A early end settles exactly once");
        a=ForgeSetup(0,"JQ|JE|JR1|D0");other=ForgeShow(1,-X*3);
        ForgePlay(1,FR,FR);ForgePlay(13);a.p=-X*12;
        ForgePlay(21);
        ForgeExpect(_forgeMarks.ContainsKey(other)&&_forgeMarks.Count==2,"JR1 tracks each target separately");
        Hit(other,200,3,h.p,0);FinishOmni();
        ForgeExpect(a.hp==9870&&other.hp==9610&&_forgeLastBurst==120&&_forgeLastHits==2,"JR1 per-target detonation does not share damage");
        a=ForgeSetup(0,"JQ|JE|JR1|D0");
        ForgePlay(1,FR,FR);ForgePlay(14);a.p=-X*12;ForgePlay(2);
        ForgeExpect(h.act==0&&_forgeLastBurst==30&&_forgeMarks.Count==0,"Losing the final target settles the mark immediately");
        a=ForgeSetup(0,"JQ|JE|JR1|D0");
        a.hp=30;ForgePlay(1,FR,FR);ForgePlay(20);
        ForgeExpect(kills==1&&_forgeLastHits==0&&_forgeMarks.Count==0,"Dead targets do not pay damage twice");
        CheckForgeSword();
        CheckForgeBow();
        CheckForgeHammer();
        CheckForgeChanges();
        Menu();
    }
    void CheckForgeChanges(){
        var a=ForgeSetup(0,"JQ1,U03|JE|JR1|D0",true);
        ForgePlay(1,FR,FR);ForgePlay(95);
        int prior=amount[2];float life=h.hp/h.max;float energy=spirit;
        ForgeOpen();ForgeChooseSlot(0,2,true);ForgeClose(true);
        ForgeExpect(h.act==6&&amount[2]==prior&&_forgeMarks.Count==1&&!_forgeWasChanged,"An empty socket preserves active actions and statistics");
        ForgeOpen();ForgeFocusHero(2);ForgePreset(1);ForgeClose(true);
        ForgeExpect(role==2&&amount[2]==prior&&amount[3]>18&&_forgeFriendDamage==18&&_forgeDamageAt[3]==amount[3]&&
            _forgeSealed.Count==0&&_forgeMarks.Count==0&&_forgeWasChanged&&h.act==0&&spirit==energy&&Abs(h.hp/h.max-life)<.001f,"A swap settles the mark before starting new stats");
        ForgePlay(1,FE,FE);ForgePlay(183);
        ForgeExpect(_forgeField!=null&&amount[1]>_forgeDamageAt[1]&&_forgeUseAt[1]==0,"New loadout statistics exclude the previous hero");
        Pause();ForgeShot("36-current");_forgeShowTotals=true;ForgeShot("37-totals");
        ForgeOpen();ForgeFocusHero(1);ForgePreset(1);ForgeClose(true);
        ForgeExpect(mode==Mode.Pause&&_forgeField==null&&!_forgeShowTotals&&role==1&&cd[1]>0,"Swap from pause clears fields and keeps pending cooldown");
        mode=Mode.Fight;Gain(100);
        ForgePlay(1,FR,FR);ForgePlay(45);ForgePlay(44,FL,FL);ForgePlay(1);
        ForgeExpect(high&&shots.Count>0,"Platform and projectile active before swapping");
        ForgeOpen();ForgeFocusHero(0);ForgePreset(2);ForgeClose(true);
        ForgeExpect(!high&&shots.Count==0&&_forgeField==null&&role==0&&h.act==0,"Swap retires ice, arrows and all temporary actions");
        ForgeOpen();ForgeChooseSlot(0,0);string before=FEdit.Code();ForgePut("JQ2");ForgeUndo();
        ForgeExpect(FEdit.Code()==before,"Undo restores displaced dedicated and universal pieces");
        ForgeClose(false);
        Menu();_forgeBuddy=false;
        OpenRoster(true);EnterPractice(2);
        ForgeExpect(!_forgeActive&&_forgeCompanion==null&&ForgeHealthScale==1&&allies.Count==1&&!_forgePanel,"New training session uses its original ally and settings");
        BackFromPractice();
        ForgeExpect(ElementRoster&&!practice&&!_forgeActive,"Training returns to the originating solo roster");
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
            ForgeOpen();ForgeFocusHero(1);ForgePreset(2);
            pendingClick=mode;clickPosition=ForgeScreenPoint(FsApply.center.x,FsApply.center.y);
            WildShot("38-launch");
            ForgeExpect(_forgeActive&&role==1&&Ft(0,"RQ2")&&mode==Mode.Fight,"Apply-and-play button starts the selected hero and kit");
        }
        Menu();
    }
    void CheckForgeHammer(){
        var a=ForgeSetup(2,"HQ1,HQ1A,HQ1B|HE|HR|D0");
        ForgePlay(5,FQ,FQ);ForgePlay(36);
        ForgeExpect(hits[0]==1&&a.hp==9880&&hits[3]==0,"HQ1 short tap preserves the ordinary hammer");
        a=ForgeSetup(2,"HQ1,HQ1A,HQ1B|HE|HR|D0");
        var b=ForgeShow(1,-X*2);
        ForgePlay(100,FL,FL);ForgePlay(36);
        ForgeExpect(hits[0]==1&&amount[0]==250&&a.hp==9690&&b.hp==9940&&hits[3]==2,"HQ1B charged hit and nonrecursive shockwave reach both sides");
        a=ForgeSetup(2,"HQ1,HQ1A|HE|HR|D0");
        ForgePlay(56,FQ,FQ);ForgePlay(1,FQ|FD|1,FD);ForgePlay(36);
        ForgeExpect(_forgeKeepUntil>timer&&h.act==0&&hits[0]==0,"HQ1A cancels the swing and stores half charge");
        ForgePlay(1,FQ,FQ);ForgeExpect(h.act==2&&Abs(h.phase-.5f)<.01f,"HQ1A resumes at 0.4 seconds");
        a=ForgeSetup(2,"HQ2,HQ2A,HQ2B|HE|HR|D0");b=ForgeShow(1,X*4.35f);
        ForgePlay(1,FL,FL);ForgePlay(35);
        ForgeExpect(hits[0]==1&&a.hp==9928&&_forgeHammerSecond&&a.p.x==2,"HQ2 first 72 hit has no knockback");
        ForgePlay(54,2);
        ForgeExpect(a.hp==9856&&hits[3]==1&&b.hp==9920&&a.p.x>4.8f,"HQ2B launches one live target, one collision per victim");
        a=ForgeSetup(2,"HQ2,HQ2B|HE|HR|D0");a.hp=100;b=ForgeShow(1,X*4.35f);
        ForgePlay(1,FL,FL);ForgePlay(95,2);
        ForgeExpect(kills==1&&b.hp==9920&&thrown.Count==0,"HQ2B lethal second beat also launches a short-lived projectile");
        a=ForgeSetup(2,"HQ2,HQ2A|HE|HR|D0");b=ForgeShow(1,Z*2);
        ForgePlay(1,FL,FL);ForgePlay(34);ForgePlay(25,4);
        ForgeExpect(hits[0]==1&&_forgeHammerSecond,"HQ2A turning adds 100ms to the second swing");
        ForgePlay(20,4);ForgeExpect(a.hp==9928&&b.hp==9928,"HQ2A second swing has independent facing");
        a=ForgeSetup(2,"HQ2|HE|HR|D0");ForgePlay(1,FQ,FQ);ForgePlay(36);ForgePlay(1,FD,FD);ForgePlay(43);
        ForgeExpect(hits[0]==1&&!_forgeHammerSecond,"HQ2 dash cancels second hit");

        a=ForgeSetup(2,"HQ|HE1,HE1A,HE1B,U06|HR|D0");a.p=X*4;
        ForgePlay(46,FE,FE,X*6);
        ForgeExpect(hammerState==3&&h.unarmed&&Abs(cap[1]-5.95f)<.01f,"HE1A holding E skips the planted phase");
        ForgePlay(42);ForgeExpect(hammerState==0&&!h.unarmed&&amount[1]==400,"HE1A outbound, landing and return hit only once each");
        a=ForgeSetup(2,"HQ|HE1,HE1A,HE1B|HR|D0");a.p=X*5;
        ForgePlay(1,FE,FE,X*6);ForgePlay(50);
        ForgeExpect(hammerState==2&&returnAt-timer>4.8f&&h.unarmed,"HE1B tap keeps hammer down for five seconds");
        ForgeShot("30-planted");
        ForgePlay(1,FE,FE);ForgePlay(55);
        ForgeExpect(h.p.x>5.9f&&hammerState==0&&amount[1]==500,"HE1 leap substitutes the return hit");
        a=ForgeSetup(2,"HQ|HE2,HE2A,HE2B|HR|D0");a.p=X*3;
        ForgePlay(1,FE,FE);ForgePlay(66);
        ForgeExpect(strikeIndex==1&&Abs(ForgePullCenter.x-1.5f)<.01f&&a.p.x<3,"HE2B offset gravity stays at original aim");
        ForgePlay(1,FE,FE);ForgePlay(33);
        float x=h.p.x;
        ForgeExpect(_forgeEarly&&amount[1]==230&&a.pushTime<=0&&timer<.88f,"HE2A slams at second sweep for 80 + 150 without pushing");
        ForgePlay(62);
        ForgeExpect(h.act==0&&hits[1]==2&&Abs(x-h.p.x)<.01f,"HE2A no late sweep, lurch or repeated slam");
        a=ForgeSetup(2,"HQ|HE2|HR|D0");a.p=X*4;
        ForgePlay(1,FE,FE);ForgePlay(168);
        ForgeExpect(hits[1]==3&&amount[1]==310&&a.pushTime>0,"HE2 full sequence keeps both sweeps and the outward slam");
        a=ForgeSetup(2,"HQ|HE3|HR|D0");a.p=X*4.4f;spirit=0;
        ForgePlay(1,FE,FE);ForgePlay(166);
        ForgeExpect(_forgeField!=null&&_forgeField.count==8&&hits[1]==3&&amount[1]==270,"HE3 exchanges 40 slam damage for eight pulses");
        float energy=spirit;ForgePlay(489);
        ForgeExpect(_forgeField==null&&hits[3]==8&&amount[3]==144&&Abs(spirit-energy)<.01f,"HE3 eight ticks of 18 do not charge ultimate");
        a=ForgeSetup(2,"HQ|HE3,HE3A,HE3B,U09,U01|HR|D0");
        a.p=X*9+Z*1.10f;b=ForgeShow(1,X*9+Z*2.1f);
        ForgePlay(1,FE,FE);ForgePlay(230);
        ForgeExpect(_forgeField!=null&&_forgeField.strip&&_forgeField.count==10&&_forgeField.beats==1&&a.hp==9982&&b.hp==10000,"HE3A eight-meter line scales width and tick count");
        ForgePlay(1,FE,FE);ForgePlay(58);
        ForgeExpect(_forgeField?.beats==2&&a.hp==9964,"HE3B cannot collect before two ticks");
        ForgeShot("31-tremor");ForgePlay(1,FE,FE);
        ForgeExpect(_forgeField==null&&a.hp==9910&&b.hp==10000&&hits[3]==5,"HE3B collapses three ticks on targets still inside");

        a=ForgeSetup(2,"HQ|HE|HR1,HR1A,U01|D0");
        h.hp=h.max*.5f;h.p=-X*7;a.p=X*8;
        ForgePlay(1,FR,FR,X*12);ForgePlay(92);
        ForgeExpect(Abs(landing.x-8)<.01f&&Abs(ForgeUltimateRadius-5.4f)<.01f&&h.hp==h.max*.5f&&sunPulses==0,"HR1 travels fifteen meters, HR1A delays all heals");
        ForgePlay(78);
        ForgeExpect(Abs(h.hp-h.max*.65f)<.01f&&sunPulses==3&&amount[2]==300,"HR1A heals at impact and after 250/500ms");
        a=ForgeSetup(2,"HQ|HE|HR1,HR1A,HR1B|D0",true);
        h.hp=h.max*.5f;_forgeCompanion.p=-X*2;
        ForgePlay(1,FR,FR,-X*7);ForgePlay(64);
        ForgeExpect(_forgePartnerGuard&&_forgeBuddyShield==10&&h.hp==h.max*.5f,"HR1B shields the ally once along the flight path");
        float hp=_forgeCompanion.hp;ForgeBuddyHit(_forgeCompanion.p,1,16);
        ForgeExpect(_forgeBuddyShield==0&&_forgeCompanion.hp==hp-6,"HR1B protects actual companion health");
        ForgePlay(110);
        ForgeExpect(Abs(h.hp-h.max*.6f)<.01f&&_forgeBuddyShield==0,"HR1B trades the first of three heals and does not restack");
        a=ForgeSetup(2,"HQ|HE|HR|HD1,HD1A");b=ForgeShow(1,X*2.8f+Z*.5f);
        ForgePlay(1,FD|2,FD);ForgePlay(30,2);
        ForgeExpect(a.p.x>h.p.x&&b.p.z>1.35f&&hits[0]==0&&a.hp==10000,"HD1A carries the first mob and pushes other mobs aside");
    }
    void CheckForgeBow(){
        var a=ForgeSetup(1,"RQ1,RQ1A,RQ1B|RE|RR|D0");a.p=X*3;
        var b=ForgeShow(1,X*6);
        ForgePlay(43,FL,FL);ForgePlay(32);
        ForgeExpect(a.hp==9928&&b.hp==9918&&hits[0]==2&&spirit==100,"RQ1B boosts later targets on the outbound flight");
        ForgePlay(20);ForgeShot("25-return");ForgePlay(38);
        ForgeExpect(hits[3]==2&&amount[3]==144&&shots.Count==0,"RQ1A returns at 65 percent range without extra direct effects");
        a=ForgeSetup(1,"RQ1,RQ1A,U03|RE|RR|D0");a.p=Turn(X,6)*4;b=ForgeShow(1,Turn(X,-6)*4);
        ForgePlay(1,FL,FL);ForgePlay(40);
        ForgeExpect(hits[0]==2&&hits[3]==0&&shots.Count==0,"U03 on tap sends two arrows, no return");
        a=ForgeSetup(1,"RQ2,RQ2A,RQ2B|RE|RR|D0");a.p=X*3;
        ForgePlay(46,FL,FL);
        ForgeExpect(Abs(BowRange(DrawAmount)-11.2f)<.01f&&Abs(V.Angle(h.d,ForgeArrowSide(1,1))-6)<.01f,"RQ2A full draw narrows side arrows and trims range");
        ForgePlay(30);
        ForgeExpect(hits[0]==3&&amount[0]==155,"RQ2 same-target direct damage is 77 + 39 + 39");
        a=ForgeSetup(1,"RQ2,RQ2A,RQ2B|RE|RR|D0");a.p=X*8;
        ForgePlay(42,FL,FL);ForgePlay(1,4);
        ForgeExpect(shots.Count==3&&Abs(V.Angle(shots[0].d,X)+V.Angle(shots[1].d,X)-18)<.02f&&
            Min(V.Angle(shots[0].d,X),V.Angle(shots[1].d,X))<.02f,"RQ2B shifts only the moving side at release");
        a=ForgeSetup(1,"RQ3,RQ3A,RQ3B|RE|RR|D0");
        b=ForgeShow(1,X*6);var c=ForgeShow(2,X*9);
        ForgePlay(188,FL,FL,X*6);
        ForgeExpect(ForgePin&&Dist(ForgePinPoint(),b.p)<.01f,"RQ3A delayed aim point matches the cursor");
        ForgeShot("26-aim");ForgePlay(34,0,0,X*6);ForgeShot("27-fragments");ForgePlay(28);
        ForgeExpect(a.hp==10000&&b.hp==9820&&c.hp==9965&&hits[0]==1&&hits[3]==1,"RQ3B pinned detonation bypasses front, no double-dip at center, one shard behind");
        a=ForgeSetup(1,"RQ3,RQ3A,U01|RE|RR|D0");a.p=X*4;b=ForgeShow(1,a.p+Z*2.65f);
        ForgePlay(184,FQ,FQ,-Z*7);
        ForgeExpect(Dist(ForgePinPoint(),a.p)<.01f,"RQ3A Q guide follows target instead of cursor");
        ForgePlay(52,0,0,-Z*7);
        ForgeExpect(a.hp==9820&&b.hp==9820&&amount[0]==360,"RQ3A Q releases at enemy feet, U01 enlarges detonation");
        a=ForgeSetup(1,"RQ3,RQ3A,RQ3B|RE|RR|D0");b=ForgeShow(1,X*3.6f);
        ForgePlay(1,FL,FL);ForgePlay(50);
        ForgeExpect(hits[0]==1&&a.hp==9940&&b.hp==10000&&hits[3]==0,"RQ3 uncharged tap stays a single ordinary arrow");
        a=ForgeSetup(1,"RQ|RE1,RE1A,RE1B|RR|D0");
        ForgePlay(42,FM,FM,X*6);
        ForgeExpect(_rainIndex>=0&&Drawing&&Abs(V.Angle(ForgeFan(0),X)-20.625f)<.05f,"RE1 narrow opening fan");
        ForgePlay(1,0,0,Z*6);
        ForgeExpect(ForgeFanCount==10&&V.Dot(ForgeFan(5),X)>.97f&&Abs(V.Angle(ForgeFan(9),Z)-41.25f)<.05f,"RE1A first six keep launch aim, RE1B opens wide on final four");
        ForgePlay(38);ForgeShot("28-fan");ForgePlay(90);
        ForgeExpect(_rainIndex==10&&uses[1]==1&&hits[1]==1,"RE1 shares one hit per target across the sweep");
        a=ForgeSetup(1,"RQ|RE1|RR|D0");
        a.p=X*2;b=ForgeShow(1,X*4);c=ForgeShow(2,X*6);
        ForgePlay(1,FE,FE);ForgePlay(140);
        ForgeExpect(hits[1]==3&&a.hp==9900&&b.hp==9900&&c.hp==9900,"RE1 sends piercing volleys through three aligned enemies");
        a=ForgeSetup(1,"RQ|RE2,RE2A,RE2B,U06|RR|D0");
        ForgePlay(1,FE,FE);ForgePlay(48);
        ForgeExpect(hits[1]==0&&Drawing,"RE2A forced windup");
        ForgePlay(8);
        ForgeExpect(shots.Count>0&&Abs(shots[0].speed-37.5f)<.01f&&Abs(cap[1]-5.95f)<.01f,"RE2A faster arrows with independent cooldown");
        ForgePlay(80);
        ForgeExpect(hits[1]==5&&amount[1]==235,"RE2 limits single target to 135 + 4 x 25");
        a=ForgeSetup(1,"RQ|RE2,RE2B|RR|D0");
        ForgePlay(1,FE,FE);ForgePlay(52);
        ForgeExpect(_rainVolley!=null&&_rainVolley.forgeFirst==a,"RE2B retains first victim");
        a.p=Z*5;float normal=RainArc*.22f*(.5f-6/11f);
        ForgeExpect(Abs(V.Angle(ForgeFan(6),Turn(X,normal))-6)<.05f,"RE2B seventh arrow steers by at most six degrees");
        a=ForgeSetup(1,"RQ|RE|RR1,RR1A,RR1B,U09|D0");
        ForgePlay(1,FR|2,FR);
        ForgeExpect(high&&Abs(summit.x-1.8f)<.01f&&Abs(ForgeUltimateRadius-4.2f)<.01f&&
            Abs(highDuration-6.5f)<.01f&&!InsideHigh(a.p),"RR1A offsets the wider platform without trapping a mob");
        ForgePlay(38);ForgeShot("29-platform");
        for(int i=0;i<200&&high;i++)ForgePlay(1,1);
        float start=h.p.x;ForgePlay(28);
        ForgeExpect(!high&&start-h.p.x>1.8f&&start-h.p.x<=2.01f&&h.iframe<=0,"RR1B slides two meters when leaving early");
        a=ForgeSetup(1,"RQ|RE|RR|RD1,RD1A,RD1B");a.p=X*7;
        ForgePlay(43,FL,FL);ForgePlay(1,FL|4|FD,FD);
        for(int i=0;i<40&&_forgeRolling;i++)ForgePlay(1,FL|4);
        ForgeExpect(Drawing&&h.phase>.59f&&h.phase<=.61f&&_forgeAssist==a,"RD1 keeps sixty percent on a turning dash, RD1B stores target");
        ForgePlay(1);ForgeExpect(shots.Count==1&&V.Angle(shots[0].d,a.p-h.p)<.2f,"RD1B aims first arrow back at the locked enemy");
        a=ForgeSetup(1,"RQ|RE|RR|RD1,RD1A");a.p=X*7;
        ForgePlay(42,FQ,FQ);ForgePlay(1,FQ|1|FD,FD);
        for(int i=0;i<40&&_forgeRolling;i++)ForgePlay(1,FQ|1);
        ForgeExpect(Drawing&&Abs(h.phase-.9f)<.001f,"RD1A fixed aim saves ninety percent of the draw");
    }
    void CheckForgeSword(){
        var a=ForgeSetup(0,"JQ1,JQ1A,JQ1B,U03,U04|JE|JR|JD1");
        a.p=X*4;
        var l=ForgeShow(1,X*4+Z*2.7f);var r=ForgeShow(2,X*4-Z*2.7f);
        ForgePlay(1,FL,FL);ForgePlay(19);
        ForgeExpect(shots.Count==2&&amount[0]==0,"JQ1 U03 emits two independent lanes");
        ForgePlay(25);ForgeShot("22-split");
        ForgePlay(62);
        ForgeExpect(hits[3]==3&&a.hp>=9965&&a.hp<=9966&&l.hp<10000&&r.hp<10000&&_forgeRend==a,"JQ1A splits once, JQ1B marks only the first distant hit");
        int bonus=_forgeRendHit;h.p=X*2;float hp=a.hp;
        ForgePlay(1,FL,FL);ForgePlay(18);
        ForgeExpect(_forgeRend==null&&hp-a.hp==115+bonus,"JQ1B melee consumes exactly one wound without reapplying U04");
        a=ForgeSetup(0,"JQ1,U01|JE|JR|D0");
        a.p=Turn(X,55)*2;ForgePlay(1,FL,FL);ForgePlay(23);
        ForgeExpect(a.hp==9900,"U01 expands the basic hit cone");
        a=ForgeSetup(0,"JQ2,JQ2A,JQ2B|JE|JR|D0");
        a.p=X*5.5f;l=ForgeShow(1,X*3+Z*2);
        ForgePlay(72,FL,FL);
        ForgeExpect(h.act==1&&hits[0]==0&&h.p==V.zero,"JQ2 holds a fully charged slash until release");
        ForgeShot("23-draw");
        ForgePlay(9,2);
        ForgeExpect(h.p.x>.7f&&h.p.x<1.5f&&h.iframe<=0&&hits[0]==0,"JQ2A steps before contact without invulnerability");
        ForgePlay(8,2);
        ForgeExpect(_forgePerfect&&Abs(h.p.x-1.5f)<.01f&&a.hp==9750&&l.hp==10000,"JQ2B perfect release uses a 70 degree cone for 250");
        a=ForgeSetup(0,"JQ2,JQ2A,JQ2B|JE|JR|D0");a.p=Turn(X,55)*3;
        ForgePlay(1,FL,FL);ForgePlay(70);
        ForgeExpect(!_forgePerfect&&h.p==V.zero&&a.hp==9800,"JQ2 early tap keeps the full ordinary fan");
        a=ForgeSetup(0,"JQ3,JQ3A,JQ3B|JE|JR|D0");
        ForgePlay(1,FQ,FQ);ForgePlay(57);ForgePlay(1,FQ,FQ);ForgePlay(22);
        ForgeExpect(_forgeStoredThird&&swordStep==2&&hits[0]==2,"JQ3 second contact stores the third cut");
        ForgePlay(1,FD|2,FD);ForgePlay(265);
        ForgeExpect(swordStep==2&&_forgeComboEnd>timer,"JQ3B dash extends the combo once");
        a.p=h.p+X*1.55f;l=ForgeShow(1,h.p-X*1.55f);V at=h.p;
        int start=amount[0];ForgePlay(21,FL,FL,h.p+X*5);
        ForgeExpect(h.jump&&h.p==at&&swordStep==0&&amount[0]-start==220&&l.hp==9890,"JQ3A held landing hits front and rear in place");
        a=ForgeSetup(0,"JQ3,JQ3A|JE|JR|D0");swordStep=2;_forgeComboEnd=timer+1;
        ForgePlay(1,FQ,FQ);ForgePlay(21);
        ForgeExpect(h.jump&&a.hp==9840&&h.p==V.zero,"JQ3 tap preserves the 160 damage directional jump");
        a=ForgeSetup(0,"JQ|JE1,JE1A,JE1B,U01,U06,U09|JR|D0");
        a.p=X*3;ForgePlay(1,FE,FE);
        ForgeExpect(zone!=null&&zone.radius>2.86f&&zone.radius<2.91f&&Abs(zone.life-5)<.001f&&Abs(cd[1]-6.8f)<.01f,"JE1B and U01/U06/U09 adjust width, cooldown and lifetime");
        ForgePlay(40);ForgePlay(1,FE,FE);
        ForgeExpect(zone!=null&&a.p.x<3,"JE1 pulls and cannot cancel before one second");
        ForgePlay(207);
        ForgeExpect(Abs(zone.radius-4.86f)<.01f&&hits[1]==10,"JE1B reaches its full area after two seconds");
        ForgePlay(1,FE,FE);
        ForgeExpect(zone==null&&a.pushTime<=0&&cd[1]>4.6f,"JE1A ends spin without knockback or refund");
        a=ForgeSetup(0,"JQ|JE2,JE2A,JE2B|JR|D0",true);
        ForgePlay(5,FE|2,FE);float health=h.hp,buddyHP=_forgeCompanion.hp;
        Hurt(20,a.p);ForgeBuddyHit(h.p,3,20);
        ForgeExpect(h.hp==health-12&&_forgeCompanion.hp==buddyHP-16&&h.p==V.zero&&_forgeCounter,"JE2A trades personal mitigation for ally cover");
        ForgePlay(25,2);
        ForgeExpect(!_forgeCounter&&amount[3]==40&&hits[3]==1&&h.p==V.zero,"JE2B retaliates once without moving");
        ForgeShot("24-cover");
        a=ForgeSetup(0,"JQ|JE2|JR|JD1,JD1A,JD1B,U06");
        ForgePlay(1,FD|2|4,FD);ForgePlay(29,2|4);
        ForgeExpect(_forgeDashBent&&V.Dot(h.d,(a.p-h.p).normalized)>.95f&&_forgeQuickUntil>timer&&Abs(cap[3]-.8925f)<.001f,"JD1B turns the roll then faces the original target");
        ForgePlay(1,FQ,FQ);
        ForgeExpect(Abs(h.release*h.duration-.06f)<.001f&&Abs(h.duration-.45f)<.001f,"JD1A shortens windup only");
        a=ForgeSetup(0,"JQ|JE2|JR|D1,D1A,D1B");
        ForgePlay(1,FD|2,FD);ForgePlay(31);float before=h.p.x,cdBefore=cd[3];
        ForgePlay(8,FD,FD);ForgePlay(1);
        ForgeExpect(before>3&&h.p.x>1&&h.p.x<before&&!_forgeReturning&&h.iframe<=0&&cd[3]>cdBefore+.5f,"D1B releases Space to stop midway, with full cooldown and no immunity");
        a=ForgeSetup(0,"JQ|JE|JR|D1,D1A");
        ForgePlay(1,FD|2,FD);ForgePlay(32);ForgePlay(1,FD,FD);ForgePlay(24);
        ForgeExpect(h.p.magnitude<.01f&&!_forgeReturning,"D1A returns the full roll distance without overshoot");
    }
}
