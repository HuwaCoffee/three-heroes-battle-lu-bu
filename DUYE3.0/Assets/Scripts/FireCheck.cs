using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

// Only enabled by the opt-in standalone check. Never writes to a live profile.
public partial class Dusk {
    bool _burnRun,_fireCheck;
    readonly PathNode[] FireGoal={PathNode.Step,PathNode.Orbit,PathNode.Echo,PathNode.Flow,PathNode.Finisher,PathNode.Fork};
    int _lastRecorded=-10,_firstFight,_raid,_secondPatrol,_nightClip,_lastClip,_lastBlow,_bishop;
    readonly System.Collections.Generic.List<(int sample,int sound)> _filmFX=new System.Collections.Generic.List<(int,int)>();
    // For opt-in footage only. Retain the non-musical game effects at the same
    // simulation ticks as the captured frames, without opening the desktop audio device.
    void FilmSound(int code){
        int delta=playedTicks-_lastRecorded;
        if(delta>=0&&delta<=1&&motionFrame>0)_filmFX.Add(((motionFrame-1)*1470+delta*735,code));
    }
    readonly System.Collections.Generic.Dictionary<int,int> _outerEnds=new System.Collections.Generic.Dictionary<int,int>();
    void StopFilmOuter(){
        for(int c=_filmFX.Count-1;c>=0;c--){
            var cue=_filmFX[c];
            if(cue.sound!=(int)BellCue.Outer)continue;
            if(!_outerEnds.ContainsKey(cue.sample))_outerEnds[cue.sample]=Mathf.Max(cue.sample,(motionFrame-1)*1470+Mathf.Clamp(playedTicks-_lastRecorded,0,2)*735);
            break;
        }
    }
    void FinishFireFilm(){
        float[] output=new float[1470*motionFrame];
        for(int i=0;i<sounds.Length;i++){
            if(!_filmFX.Exists(c=>c.sound==i))continue;
            float[] samples=new float[sounds[i].samples];
            if(!sounds[i].GetData(samples,0))throw new System.InvalidOperationException("Unreadable effect "+i);
            foreach(var cue in _filmFX)if(cue.sound==i){
                int end=i==(int)BellCue.Outer&&_outerEnds.TryGetValue(cue.sample,out var stop)?stop:output.Length;
                for(int k=0;k<samples.Length&&cue.sample+k<end&&cue.sample+k<output.Length;k++)
                    output[cue.sample+k]+=samples[k]*Gain(i);
            }
        }
        using(var stream=new System.IO.BinaryWriter(System.IO.File.Create(System.IO.Path.Combine(folder,"combat.s16"))))
            foreach(float sample in output)stream.Write((short)(30500*System.Math.Tanh(sample*1.37)));
        Debug.Log($"FLAME film frames={motionFrame} fx={_filmFX.Count}");
    }
    void BurnStill(string tag,int hold){
        if(!(_burnRun||_pathRun)||!recordMotion)return;
        Debug.Log($"FLAME hold {tag} from {motionFrame} for {hold}");
        _filmFX.Add((motionFrame*1470,5));
        MotionFrame();
        string path=System.IO.Path.Combine(folder,"take"+(motionFrame-1).ToString("0000")+".jpg");
        for(int j=1;j<hold;j++)System.IO.File.Copy(path,System.IO.Path.Combine(folder,"take"+(motionFrame++).ToString("0000")+".jpg"),true);
        _lastRecorded=-10;
    }
    bool BurnFootage(){
        if(_lastRecorded==playedTicks||playedTicks%2!=0)return false;
        bool capture=false;
        if(day==1&&!night&&_pathCount==0&&elapsed>4.7f&&_firstFight<110){_firstFight++;capture=true;}
        if(!night&&day==1&&_pathCount>=1&&(_raid>0||mobs.Exists(e=>e.alert&&(e.p-hero).sqrMagnitude<325*325))&&_raid<68){_raid++;capture=true;}
        if(!night&&day==2&&(_secondPatrol>0||mobs.Exists(e=>e.alert&&(e.p-hero).sqrMagnitude<320*320))&&_secondPatrol<110){_secondPatrol++;capture=true;}
        if(night&&day==1&&elapsed>.92f&&_nightClip<94){_nightClip++;capture=true;}
        if(night&&day==2&&elapsed>1&&_bishop<91){_bishop++;capture=true;}
        if(night&&day==3&&elapsed>1.2f&&_lastClip<176){_lastClip++;capture=true;}
        else if(night&&day==3&&mobs.Count>0&&mobs[0].hp<mobs[0].max*.136f&&_lastBlow<210){_lastBlow++;capture=true;}
        if(!capture)return false;
        visual=playedTicks/60f;_lastRecorded=playedTicks;
        if(motionFrame%30==0)Debug.Log("FLAME clip "+motionFrame+" day "+day+" night "+night+" at "+elapsed);
        MotionFrame();
        return motionFrame%7==0;
    }
    int _fireCheckSlide;
    void FireCheck(){
        if(_fireCheckSlide==0){
            if(!VerifyFire()){Debug.LogError("FIRETEST failed");waiting=true;Application.Quit(15);return;}
            if(!recordFrames){waiting=true;RequestExit();return;}
        }
        string tag;
        void Move(int ticks,bool evade,bool attack=false){
            for(int i=0;i<ticks;i++)Tick(1/60f,V.zero,attack?AutoAim(V.zero):V.right,attack,evade&&i==0,false);
        }
        switch(_fireCheckSlide++){
            case 0:Open(Page.Camp);tag="title";break;
            case 1:Click(FireHome.center);Click(QuickPattern(3).center);Move(14,true);tag="training";break;
            case 2:Move(15,true);Move(16,false);Move(15,true);tag="orbit";break;
            case 3:LeavePractice(true);Click(commit.center);Interact();tag="tide";break;
            case 4:Click(Card(1).center);mapOpen=true;tag="map";break;
            case 5:mapOpen=false;OfferNodes(sites.Find(s=>s.ford));tag="cards";break;
            case 6:Pick(0);OfferNodes(sites.Find(s=>s.key=="S2"));tag="second";break;
            case 7:Pick(0);mapOpen=true;marker=sites.Find(s=>s.key=="S3");navRefresh=0;Guide(0);tag="route";break;
            case 8:mapOpen=false;Open(Page.Pause);tag="build";break;
            default:waiting=true;RequestExit();return;
        }
        StartCoroutine(Snap(tag));
    }
    bool VerifyFire(){
        bool ok=true;int wallet=bank,count=0;
        void Expect(bool condition,string note){
            count++;
            if(condition)return;
            ok=false;Debug.LogError("FIRETEST failed "+note);
        }
        void Frame(int number,bool roll=false,bool q=false,bool strike=false){
            for(int i=0;i<number;i++)Tick(1/60f,V.zero,V.right,strike,roll&&i==0,q&&i==0,false,false,125,V.right);
        }
        SelectShore(0);job=Job.Knight;
        Open(Page.Camp);Click(FireHome.center);Click(QuickPattern(3).center);
        Expect(_training&&Learned(PathNode.Step)&&Learned(PathNode.Orbit)&&_pathCount==PathLimit,"direct drill");
        _solo=true;ResetPractice();V start=hero;
        Frame(12,true);
        Expect(BackReady&&RingCount==1&&hero.x-start.x>190&&_fireDamage>0,"roll lights trail");
        Frame(13,true);
        Expect(!BackReady&&RingCount==2&&V.Distance(start,hero)<.1f&&_fireTurns==1,"retrace once");
        Frame(20);Frame(15,true);
        Expect(_firePeak==3&&_fireBursts>0&&_rewardFlash>0,"3 orbiting, stoke, echo");
        Frame(10);FireFinish(mobs[0],2);
        Expect(RingCount==0&&_echoFire.Count>=2,"heavy pulls in wheels");
        Frame(27);Expect(_echoFire.Count==0,"sun settles");
        Frame(230);Expect(_rings.Count==0&&_scars.Count==0&&!BackReady,"expires");
        ResetPractice();Frame(1,true);inv=1;Hurt(20,V.right);Frame(10);
        Fire(hero+V.right*100,V.zero,false,2);Fire(hero-V.right*100,V.zero,false,2);
        FireFinish(mobs[0],3);Projectiles(.01f);
        Expect(_coal==0&&shots.Count==1&&shots[0].p.x<hero.x,"perfect evasion clears front only");
        ResetPractice();Frame(13,true);onBridge=true;StepFire(.02f);
        Expect(RingCount==0&&_scars.Count==0&&!BackReady,"bridge cleanup");onBridge=false;
        job=Job.Rogue;ResetPractice();Frame(24,false,true);
        Expect(CanReturn&&RingCount==1,"shadow out");Frame(25,false,true);
        Expect(!CanReturn&&RingCount==2&&V.Distance(start,hero)<.1f,"shadow back");
        job=Job.Hunter;ResetPractice();Frame(26,false,true);
        Expect(hero.x-start.x>200&&RingCount==1,"hunter movement");
        job=Job.Knight;ResetPractice();mobs.Clear();
        Tick(1/60f,V.zero,V.right,false,false,true,false,false,380,V.right);Frame(43);
        Expect(RingCount==1&&hero.x-start.x>300,"knight travel");
        ResetPath();LearnNode(PathNode.Fork);LearnNode(PathNode.Brand);LearnNode(PathNode.Spread);
        ResetPractice();Frame(11,true);
        Expect(_rings.Count==3&&RingCount==1,"split");
        Frame(40);Expect(_rings.Count==1&&mobs[0].fireStacks==2,"two distinct pulses on trail");
        Frame(26);Expect(_fireBursts==1&&mobs[0].fireStacks==0,"third pulse detonates");
        var foe=mobs[0];foe.hp=0;StepFire(.01f);
        Expect(_rings.Count==2&&_rings[1].spark,"cinder once");
        StepFire(.01f);Expect(_rings.Count==2,"no recursive cinder");
        foreach(int hz in new[]{30,60,120}){
            PreviewFire();V origin=hero;
            for(int f=0;f<hz*.45f;f++)Tick(1f/hz,V.zero,V.right,false,f==0||f==1,false);
            Expect(_fireTurns==1&&RingCount==2&&V.Distance(hero,origin)<.05f,"buffered return "+hz+" Hz");
        }
        _solo=false;LeavePractice(true);Click(commit.center);
        Expect(!Burning&&_pathBits==0&&_fireDamage==0,"preview never enters run");
        Interact();Click(Card(1).center);Expect(Burning&&StoneAwake,"beach");
        var first=sites.Find(s=>s.ford);
        hero=first.p;first.active=false;first.left=0;CheckSites();
        Interact();Expect(page==Page.Choice&&_pathOffer&&_pathCards[0]==PathNode.Step,"first reward");
        Click(Card(0).center);int banked=embers;Interact();
        Expect(_pathCount==1&&Learned(PathNode.Step)&&embers==banked,"one-time pickup");
        mapOpen=true;
        Click(PathPin(0).center);
        Expect(marker!=null&&GrowthSite(marker)&&SitePreview(marker).Contains("炎轮")&&marchLine.Count>0,"map pin finds a wheel");
        var pinned=marker;Click(Point(marker.p));
        Expect(marker==null&&!pinned.done,"map pin can be cancelled");
        mapOpen=false;
        foreach(string key in new[]{"S2","S3","L1","S6"}){
            var s=sites.Find(x=>x.key==key);
            PathNode preview=SiteNode(s,0);
            OfferNodes(s);
            Expect(_pathCards[0]==preview&&!Learned(preview)&&_pathCards[1]!=_pathCards[2],"map "+key);Pick(0);
        }
        Expect(_pathCount==PathLimit&&_pathBits!=0,"limit");
        int kept=_pathBits;
        Fall("fire");Expect(_pathBits==kept&&RingCount==0,"revive");
        hero=focus;float clockStart=clock;
        for(int j=0;j<3;j++){
            CallWatch();Expect(_watchLine.Count==j+3,"bell round "+j);
            foreach(var enemy in _watchLine)enemy.hp=0;
            CheckBell();
        }
        CallWatch();Expect(_forgeBells==1&&_watchLine.Count==0&&clockStart==clock,"one temper per day");
        StartNight();mobs.Clear();DefeatBoss();Pick(0);
        Expect(_pathBits==kept&&day==2&&_forgeBells==1&&_watchRound==0,"day two");
        EnterFinal();Expect(_pathBits==kept&&RingCount==0&&night&&day==3,"final");
        NewRun();Expect(!Burning&&_pathCount==0&&_forgeBells==0&&wallet==bank,"reset and wallet");
        LearnNode(PathNode.Step);mobs.Clear();
        V wall=new V(-12544,8448);
        hero=wall-V.right*164;_recall=wall+V.right*164;_backWindow=.4f;
        Expect(!BackReady&&!UseBack(),"blocked recall");
        var behind=Spawn(0,_recall);behind.home=behind.p;PostGuard(behind,new Watch(),V.left,V.zero);
        float before=behind.hp;FireBlast(hero,414,65);
        Expect(behind.hp==before,"fire respects cover");
        V old=hero;
        _backWindow=0;Frame(15,true);
        Expect(!BackReady&&V.Distance(old,hero)<195,"collision stops dash");
        SelectShore(4);NewRun();
        var other=sites.Find(s=>s.type==1);
        hero=other.p;other.left=0;other.active=false;CheckSites();Interact();Pick(1);
        Expect(!Attuned(0,1)&&Learned(PathNode.Orbit)&&Burning,"alternative landing start");
        SelectShore(0);NewRun();
        PreviewFire();ResetPractice();Frame(11,true);
        float oldLife=_rings[0].time;
        FeedStone(_rings[0].centre);
        Expect(_rings[0].time>oldLife&&_fireBursts==1,"stone reignites once");
        Click(trialSwap.center);
        Expect(job==Job.Bard&&_training&&Burning&&RingCount==0&&_fireTurns==0,"switch role keeps fire preset");
        job=Job.Knight;
        LeavePractice(false);NewRun();
        Debug.Log($"FIRETEST pass={ok} checks={count} shader={_firePaint!=null}");
        return ok;
    }
}
