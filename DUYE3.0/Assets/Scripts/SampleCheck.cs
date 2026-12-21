using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

// Standalone only, -duyeTest <folder> -duyeAB [-duyeFrames] [-duyeRate 30|60|120].
public partial class Dusk {
    bool _abCheck,_abPass=true,_menuProbe,_checkDetails;
    void MenuExitCheck(){
        if(Time.realtimeSinceStartup<1.2f||Time.frameCount<20)return;
        Debug.Log($"AB menu exit page={page} music={_chapel.source.isPlaying} dsp={AudioSettings.dspTime:F2}");
        waiting=true;Click(quitLink.center);
    }
    bool _mixProbe;
    double _nextSoundCheck;
    int _pausedSample;
    void AudioPlaybackCheck(){
        if(Time.realtimeSinceStartup>45){Debug.LogError("MIX failed: audio clock timeout");waiting=true;Application.Quit(19);return;}
        double now=AudioSettings.dspTime;
        if(now<_nextSoundCheck)return;
        _nextSoundCheck=now+.36;
        switch(_abSlide++){
            case 0:SelectShore(0);NewRun();break;
            case 1:
                SampleAssert(_chapel.source.isPlaying&&_salt.source.isPlaying&&_pulse.source.isPlaying&&_watch.source.isPlaying&&_rain.source.isPlaying,"scheduled music");
                SampleAssert(_salt.source.volume>0&&_watch.source.volume==0,"field gain");
                Open(Page.Pause);break;
            case 2:
                _pausedSample=_salt.source.timeSamples;break;
            case 3:
                SampleAssert(_frozen&&_pausedSample==_salt.source.timeSamples,"paused sample position");
                Open(Page.Run);break;
            case 4:
                SampleAssert(_salt.source.timeSamples!=_pausedSample,"resumed sample position");
                elapsed=TimeLimit-10;AdvanceDay(.01f);break;
            case 5:
                SampleAssert(_bells.isPlaying&&_farRang,"far bell");StartNight();break;
            case 6:
                SampleAssert(_bells.isPlaying&&_watch.source.volume>0,"night crossfade");
                Fall("probe");EnterFinal();var e=mobs[0];e.move=4;e.wind=e.total=.95f;WindSound(e);
                for(int j=0;j<12;j++)BladeCue(BellCue.Cut);
                break;
            case 7:
                SampleAssert(_outer.isPlaying&&_duck<.7f,"outer protected from crowd");
                EndOuter(true);mobs[0].wind=0;break;
            case 8:
                SampleAssert(!_outer.isPlaying&&_alerts.isPlaying,"interrupt silences charge");
                Open(Page.Camp);break;
            case 9:NewRun();break;
            default:
                SampleAssert(_score==Score.Field&&_watch.source.volume==0&&_salt.source.isPlaying,"new expedition");
                Debug.Log($"MIX pass={_abPass} checks={_abTests} sources={GetComponents<AudioSource>().Length} dsp={now:F2}");
                waiting=true;if(_abPass)RequestExit();else Application.Quit(19);break;
        }
    }
    int _abSlide,_abTests;
    void SampleAssert(bool condition,string note){
        _abTests++;
        if(condition)return;
        _abPass=false;Debug.LogError("AB failed "+note);
    }
    void TestSampleRules(){
        job=Job.Knight;
        SampleAssert(_nocturne!=null&&_nocturne.width*2==_nocturne.height*3,"five portraits and bell");
        SampleAssert(_markTitles.Length==_markTones.Length&&_tideMarks.Length==9&&_relicMarks.Length==desc.Length,"symbol count");
        for(int g=0;g<=5;g++)for(int i=0;i<8;i++)
            SampleAssert(_traitBrief[g][i].Length<=16&&(int)_traitMarks[g][i]<_markTitles.Length,"short reward "+g+"/"+i);
        for(int d=1;d<=2;d++){
            day=d;
            string name=BossName;
            for(int contract=0;contract<3;contract++){
                hunt=contract;
                SampleAssert(TonightLine.Contains(name)&&ContractLine.Contains(Quarry[contract])&&!TonightLine.Contains(Quarry[contract]),"map "+d+"/"+contract);
            }
        }
        hunt=0;
        for(int j=1;j<beaches.Length;j++){
            SelectShore(j);NewRun();
            SampleAssert(NearBeacon()<0&&_firstCamp!=null&&FirstHint()!=null&&!FirstHint().Contains("潮印"),"shore "+j);
        }
        SelectShore(0);NewRun();
        SampleAssert(NearBeacon()==0&&_firstCamp.ford,"south shore");
        Interact();TakeTide(1);
        SampleAssert(NativePath&&_collected[0]&&FirstHint()!=null,"seal");
        for(int j=0;j<9;j++){have.Add(j);order.Add(j);}
        SyncBuild();
        int ash=souls;
        OfferNodes(_firstCamp);Pick(0);
        int chosenRelic=pending;
        SampleAssert(page==Page.Exchange&&_pathCount==0&&!Has(chosenRelic),"pending");
        Click(Reconsider.center);
        SampleAssert(page==Page.Choice&&_pathCount==0&&order.Count==9&&souls==ash,"reconsider");
        Pick(1);var node=_pathCards[1];chosenRelic=pending;
        Exchange(-1);
        SampleAssert(Learned(node)&&!Has(chosenRelic)&&souls==ash+Salvage&&_rewardText.Contains(NodeName(node))&&_rewardText.Contains(Salvage.ToString()),"salvage");
        OfferNodes(_firstCamp);Pick(0);node=_pathCards[0];chosenRelic=pending;
        Exchange(0);
        SampleAssert(Learned(node)&&Has(chosenRelic)&&!Has(0)&&_rewardText.Contains(NodeName(node))&&_rewardText.Contains(nameOf[chosenRelic]),"swap");
        SampleAssert(!RingHurts(135)&&RingHurts(135.1f)&&RingHurts(429.9f)&&!RingHurts(430),"ring limits");
        StartFord(V.zero);
        var blocked=_firstCamp.watch.guards[2];
        V dir=Unit(blocked.p-hero,V.right);
        float clear=ClearRay(hero,dir);
        SampleAssert(clear<(hero-blocked.p).magnitude&&Visible(hero,hero+dir*clear)&&!Visible(hero,hero+dir*(clear+.3f)),"arrow occlusion");
        var target=_firstCamp.watch.guards[1];
        target.armour=5;target.armourMax=5;
        int breaks=_breakCount;
        Damage(target,6,V.right);Damage(target,6,V.right);
        SampleAssert(_breakCount==breaks+1,"single armour break");
        NewRun();mobs.Clear();
        int cuts=_cutCount;
        for(int j=0;j<30;j++)Tick(FordStep,V.zero,V.right,j==0,false,false);
        SampleAssert(cuts==_cutCount&&shake==0&&hitStop<=0,"miss");
        CheckSampleTiming();
        NewRun();hero=focus;_watchRound=3;sideTrip=null;
        for(int j=0;j<5;j++)ObserveBell(.1f,V.zero);
        ObserveBell(.1f,V.right);
        for(int j=0;j<8;j++)ObserveBell(.1f,V.zero);
        SampleAssert(Abs(_idleLongest-.8f)<.001f&&Abs(_idleTotal-1.3f)<.001f,"idle separation");
        CheckScoreRules();
        NewRun();_rewardLeft=0;RewardNotice("sample");mapOpen=true;
        GuideCombat(.25f);SampleAssert(Abs(_rewardLeft-2.4f)<.01f,"map defers reward");
        mapOpen=false;
        var archer=mobs[0];archer.alert=true;archer.p=hero;archer.wind=.62f;
        GuideCombat(.25f);SampleAssert(_underThreat&&Abs(_rewardLeft-2.4f)<.01f,"warning defers reward");
        archer.wind=0;GuideCombat(.25f);
        SampleAssert(!_underThreat&&_rewardLeft<2.4f,"reward resumes");
        SampleAssert(FirstHint()==null,"interact takes priority over combo");
        hero=market+new V(-120,587);archer.p=hero+V.right*100;
        GuideCombat(.01f);
        _usesMouse=true;_missCount=2;tipTime=0;
        string follow=FirstHint();
        SampleAssert(follow!=null&&follow.Contains("左键")&&follow.Contains("靠近"),"second miss mouse");
        _usesMouse=false;
    }
    void CheckSampleTiming(){
        float dt=1f/Application.targetFrameRate;
        Enemy Dummy(float range){
            var e=Spawn(0,hero+new V(range,0));e.home=e.p;
            e.max=e.hp=500;PostGuard(e,new Watch(),V.left,V.zero);
            return e;
        }
        foreach(int move in new[]{0,3,2}){
            StartFord(new V(-120,587));mobs.Clear();
            int cuts=_cutCount;
            Dummy(102);var second=Dummy(102);
            second.p+=V.up*12;second.home=second.p;
            if(move==3)dashLink=.18f;
            if(move==2){combo=2;comboWindow=.3f;lastSword=3;}
            int began=-1,contact=-1,stops=0,ready=-1;
            for(int n=0;n<60;n++){
                bool skip=hitStop>0;
                Tick(dt,V.zero,V.right,n==0,false,false);
                if(began<0&&attack==move)began=n;
                if(contact<0&&_cutCount>cuts)contact=n;
                if(skip)stops++;
                if(contact>=0&&hitStop<=0&&dashCd<=0&&CanCancelRole){ready=n+1;break;}
            }
            float stop=move==2?saltRoad.heavyStop:move==3?saltRoad.dashStop:saltRoad.lightStop;
            SampleAssert(began==0&&contact>=0&&ready>contact&&stops==CeilToInt(stop/dt)&&_cutCount==cuts+1,"contact "+move);
            SampleAssert(move!=2||_lessonDone,"linked heavy");
            Tick(dt,V.zero,V.right,false,true,false);
            SampleAssert(dash>0,"first legal dodge "+move);
            Debug.Log($"AB timing hz={Application.targetFrameRate} move={move} press=0 start={began} hit={contact} canEvade={ready} stopFrames={stops} simulatedMs={1000*dt*stops:F1}");
        }
        // Verify unassisted pointer vs auto-aim, plus L's forward ray vs Q's ground point.
        StartFord(new V(-120,587));mobs.Clear();Dummy(102);
        SampleAssert(AutoAim(V.left).x>.99f,"J auto");
        Tick(dt,V.zero,V.left,true,false,false);
        SampleAssert(face.x<-.99f,"pointer");
        foreach(bool keyboard in new[]{true,false}){
            StartFord(new V(-120,587));mobs.Clear();
            var victim=Dummy(350);
            Tick(dt,V.zero,V.right,false,false,true,false,false,keyboard?-1:350,V.right);
            SampleAssert(action==KnightAction.Hook&&hooked==victim,"hook "+keyboard);
            Tick(dt,V.zero,V.right,false,true,false);
            SampleAssert(action==KnightAction.Free&&dash>0&&tethered==null,"cancel hook");
        }
        StartFord(new V(-120,587));mobs.Clear();energy=100;
        Tick(dt,V.zero,V.right,false,false,false,true,true);
        inv=0;Hurt(3,V.left);
        SampleAssert(energy==100&&action==KnightAction.Free,"interrupted charge");
        StartFord(new V(-120,587));mobs.Clear();
        _tier=1;dashLink=.19f;
        int before=_cutCount;
        for(int i=0;i<CeilToInt(.35f/dt);i++)Tick(dt,V.zero,V.right,i==0,false,false);
        SampleAssert(before==_cutCount&&shake==0&&_whirl>0,"empty spin has no impact");
    }
    void CheckScoreRules(){
        SampleAssert(_chapel.source.clip!=null&&_salt.source.clip!=null&&_watch.source.clip!=null&&_rain.source.clip!=null&&_pulse.source.clip!=null,"music assets");
        for(int k=0;k<sounds.Length;k++)SampleAssert(sounds[k]!=null&&sounds[k].frequency==44100&&sounds[k].channels==1,"cue "+k);
        NewRun();
        var guard=mobs[0];guard.alert=true;
        for(int i=0;i<60;i++)StepScore(.02f);
        SampleAssert(_pulse.mix>0&&_salt.mix>0,"alert pulse");
        guard.alert=false;
        for(int i=0;i<205;i++)StepScore(.02f);
        SampleAssert(_pulse.mix==0,"disengage");
        for(int i=0;i<2;i++){
            quick=i==1;NewRun();
            int far=_farCount,near=_nearCount;
            elapsed=TimeLimit-10;AdvanceDay(.02f);AdvanceDay(.02f);
            elapsed=TimeLimit;AdvanceDay(.02f);
            SampleAssert(_farCount==far+1&&_nearCount==near+1&&_score==Score.Watch,"bell order");
            Fall("sample");SampleAssert(_nearCount==near+1&&_score==Score.Watch,"revival");
            StepScore(.02f);float mix=_watch.mix;
            Open(Page.Pause);StepScore(.02f);
            SampleAssert(_frozen&&_watch.mix==mix,"pause");
            Open(Page.Run);StepScore(.02f);
            SampleAssert(!_frozen&&_score==Score.Watch,"resume");
            ToggleMute();SampleAssert(_watch.source.volume==0&&speaker.volume==0&&_outer.volume==0,"mute");ToggleMute();
            Open(Page.Camp);StepScore(.02f);
            SampleAssert(_score==Score.Camp&&_chapel.mix>0,"home");
        }
        quick=false;
        NewRun();EnterFinal();
        var lord=mobs[0];lord.wind=lord.total=.95f;lord.move=4;WindSound(lord);
        for(int i=6;i<=9;i++)order.Add(i);
        SyncBuild();OnBlade(lord,3);
        SampleAssert(_ringCaster==null&&lord.wind==0&&lord.stun>0,"interrupt");
        Open(Page.Pause);Click(MixTab.center);Click(MixStep(0,3).center);Click(MixStep(1,4).center);Click(ShakeButton(1).center);
        SampleAssert(_music==3&&_effects==4&&_motion==1,"settings");
        _music=7;_effects=8;_motion=2;ApplyMix();Open(Page.Camp);
    }
    void CheckSample(){
        int slide=_abSlide++;
        if(slide==0){
            try {TestSampleRules();}
            catch(System.Exception error){Debug.LogException(error);_abPass=false;}
            Debug.Log($"AB checks={_abTests} pass={_abPass} rate={Application.targetFrameRate} size={Screen.width}x{Screen.height}");
        }
        if(!recordFrames||slide>24){
            waiting=true;
            if(_abPass)RequestExit();else Application.Quit(18);
            return;
        }
        string tag;
        switch(slide){
            case 0:SelectShore(0);NewRun();tag="south";break;
            case 1:mapOpen=true;tag="map";break;
            case 2:mapOpen=false;Open(Page.Pause);Click(MixTab.center);tag="mix";break;
            case 3:SelectShore(4);NewRun();tag="east";break;
            case 4:SelectShore(0);NewRun();Interact();TakeTide(1);hero=market+new V(-120,587);
                tipTime=0;SnapCamera();Guide(0);tag="ford";break;
            case 5:case 6:{
                var e=_firstCamp.watch.guards[3];
                hero=Stand(e.p+new V(-220,140));SnapCamera();Engage(e,false);
                e.dir=Unit(hero-e.p,V.left);e.move=1;e.wind=.26f;e.total=.78f;
                GuideCombat(.02f);Guide(0);if(slide==6)OpenWhirl();
                tag=slide==5?"arrow":"arrowBurst";break;
            }
            case 7:case 8:{
                if(slide==7){EnterFinal();var e=mobs[0];e.hp=e.max*.4f;e.move=4;e.total=.95f;e.wind=.43f;
                    hero=Stand(e.p+new V(90,70));SnapCamera();GuideCombat(.02f);}
                else {OpenWhirl();_force=3;BladeSurge();attack=2;attackTime=.19f;face=V.left;}
                tag=slide==7?"outer":"outerBurst";break;
            }
            case 9:NewRun();Interact();TakeTide(1);OfferNodes(_firstCamp);tag="pair";break;
            case 10:Pick(0);tag="both";break;
            case 11:day=2;hunt=2;mapOpen=true;tag="mapTwo";break;
            case 12:mapOpen=false;NewRun();Interact();TakeTide(1);OfferNodes(_firstCamp);_checkDetails=true;tag="details";break;
            case 13:Open(Page.Run);mapOpen=true;tag="legend";break;
            default:
                _checkDetails=slide>=19;mapOpen=false;job=(Job)((slide-14)%5);
                EnterTable();visual+=1;
                _inspectAmount=slide>=19?1:0;
                _guestAngle=slide==24?175:0;
                tag=slide==24?"back":(slide>=19?"close":"portrait")+(int)job;break;
        }
        StartCoroutine(Snap(tag));
    }
}
