using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector2;

// Opt-in standalone smoke test. Uses the same simulation and rewards, isolated from PlayerPrefs.
public partial class Dusk
{
    RenderTexture checkTarget;
    bool testing,waiting,recordFrames,recordMotion,gallery,explore;
    int motionFrame;
    V? _checkMapCursor;
    Texture2D film;
    RenderTexture filmTarget;
    string folder;
    int frames,seen,choices,checkEvades;
    int[] checkHits=new int[4];
    void InitCheck(){
        string[] args=System.Environment.GetCommandLineArgs();
        int k=System.Array.IndexOf(args,"-duyeTest");
        _traceRun=System.Array.IndexOf(args,"-duyeTrace")>=0;
        testing=k>=0&&k+1<args.Length;
        if(!testing&&System.Array.IndexOf(args,"-duyeShortRun")>=0)quick=true;
        gallery=System.Array.IndexOf(args,"-duyeGallery")>=0;recordFrames=gallery||System.Array.IndexOf(args,"-duyeFrames")>=0;
        recordMotion=System.Array.IndexOf(args,"-duyeMotion")>=0;
        if(testing){
            _abCheck=System.Array.IndexOf(args,"-duyeAB")>=0;
            _menuProbe=System.Array.IndexOf(args,"-duyeMenuExit")>=0;
            _mixProbe=System.Array.IndexOf(args,"-duyeMix")>=0;
            int rate=System.Array.IndexOf(args,"-duyeRate");
            if(rate>=0&&rate+1<args.Length&&int.TryParse(args[rate+1],out int fps))
                Application.targetFrameRate=Mathf.Clamp(fps,30,120);
            checkCamps=System.Array.IndexOf(args,"-duyeCamps")>=0;
            checkGems=System.Array.IndexOf(args,"-duyeGems")>=0;
            _fireCheck=System.Array.IndexOf(args,"-duyeFire")>=0;
            _burnRun=System.Array.IndexOf(args,"-duyeBurn")>=0;
            _chooseEmbers=_burnRun||_fireCheck;
            int combatTrial=System.Array.IndexOf(args,"-duyePath");
            if(combatTrial>=0&&combatTrial+1<args.Length&&int.TryParse(args[combatTrial+1],out int roleIndex)){
                _pathRun=true;job=(Job)Mathf.Clamp(roleIndex,0,4);_chooseEmbers=false;
            }
            _vigilCheck=System.Array.IndexOf(args,"-duyeVigil")>=0;
            checkFord=System.Array.IndexOf(args,"-duyeFord")>=0;
            checkSword=System.Array.IndexOf(args,"-duyeSword")>=0;
            strideCheck=System.Array.IndexOf(args,"-duyeStride")>=0;
            explore=System.Array.IndexOf(args,"-duyeExplore")>=0;
            hunt=System.Array.IndexOf(args,"-duyeIron")>=0?1:System.Array.IndexOf(args,"-duyeTide")>=0?2:0;
            folder=args[k+1];Directory.CreateDirectory(folder);Random.InitState(317);quick=System.Array.IndexOf(args,"-duyeQuick")>=0;Application.runInBackground=true;}
    }
    IEnumerator Snap(string tag){
        waiting=true;
        checkTarget=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
        Camera camera=GetComponent<Camera>();
        camera.targetTexture=checkTarget;
        camera.Render();
        camera.targetTexture=null;
        yield return new WaitForEndOfFrame();
        var prev=RenderTexture.active;
        RenderTexture.active=checkTarget;
        var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();
        File.WriteAllBytes(System.IO.Path.Combine(folder,tag+".png"),tex.EncodeToPNG());Destroy(tex);
        Debug.Log("CHECK "+tag+" t="+runTime+" hp="+health+" kills="+kills+" cleared="+cleared+" build="+Loadout());
        RenderTexture.active=prev;
        RenderTexture.ReleaseTemporary(checkTarget);checkTarget=null;
        waiting=false;
    }
    bool Capture(int n,string tag){
        if((seen&(1<<n))!=0)return false;
        seen|=1<<n;
        if(recordFrames){StartCoroutine(Snap(tag));return true;}
        Debug.Log("CHECK "+tag+" t="+runTime+" hp="+health+" kills="+kills+" cleared="+cleared+" build="+Loadout());return true;
    }
    // Optional silent, one-to-one footage of the first encounter and final arena at 60 Hz.
    void MotionFrame(){
        if(!film){
            film=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            filmTarget=RenderTexture.GetTemporary(film.width,film.height,24);
        }
        var camera=GetComponent<Camera>();
        var prev=RenderTexture.active;
        camera.targetTexture=filmTarget;camera.Render();camera.targetTexture=null;
        RenderTexture.active=filmTarget;
        film.ReadPixels(new Rect(0,0,film.width,film.height),0,0,false);
        RenderTexture.active=prev;
        File.WriteAllBytes(System.IO.Path.Combine(folder,"take"+motionFrame.ToString("0000")+".jpg"),film.EncodeToJPG(94));
        motionFrame++;
    }
    int daysVisited,visits,attended;
    bool VerifyPowers(){
        NewRun();Open(Page.Run);
        foreach(int id in new[]{0,1,2,3,6,7,12,13}){order.Add(id);have.Add(id);}
        SyncBuild();
        bool ok=Joined(0)&&Joined(1)&&Joined(2);
        mobs.Clear();Enemy iron=Spawn(6,hero+V.right*92);
        OnBlade(iron,2);
        ok&=iron.ward==0&&iron.stun>0&&iron.fracture>0;
        order.Remove(2);order.Remove(3);order.Add(14);order.Add(15);SyncBuild();
        float prev=iron.hp;Fire(hero,V.left,false,1);OnPulse();
        ok&=iron.hp<prev&&iron.fracture==0&&shots.Count==1&&shots[0].ally;
        order.Remove(14);order.Remove(15);order.Add(8);order.Add(9);SyncBuild();
        Enemy bell=Spawn(5,hero+V.left*110);bell.move=4;bell.wind=.6f;
        OnBlade(bell,3);ok&=bell.wind==0&&bell.stun>0&&bell.fracture>0;
        Enemy queen=Spawn(7,focus+V.up*168);
        QueenShift(queen);ok&=queen.move==1&&queen.wind>0&&queen.p.y<focus.y;
        NewRun();
        var altar=sites.Find(x=>x.type==Altar);
        hero=altar.p;Interact();
        ok&=souls==Bounty&&!firstVisit;
        var another=sites.Find(x=>x.type==Altar&&x!=altar);
        hero=another.p;Interact();ok&=souls==Bounty;
        NewRun();altar=sites.Find(x=>x.type==Altar);Pin(Point(altar.p));
        elapsed=TimeLimit*.34f;hero=altar.p;Interact();ok&=souls==0;
        Debug.Log("CHECK first visit, steel, pursuit, prayer, cross-school effects, three boss abilities = "+ok);
        return ok;
    }
    bool CheckWorldRules(){
        NewRun();
        Site a=sites[0],b=sites[1];
        bool ok=page==Page.Run&&!mapOpen&&marker==null&&hero==chosen;
        mapOpen=true;
        Click(Point(a.p));ok&=marker==a;
        Click(Point(b.p));ok&=marker==b;
        Click(Point(b.p));ok&=marker==null;
        Click(depart.center);ok&=page==Page.Run&&!mapOpen&&elapsed==0;
        var supply=sites.Find(x=>x.type==Chapel);
        hero=supply.p;Interact();Interact();
        ok&=capacity==3&&supply.done&&embers==1;
        var treasure=sites.Find(x=>x.type==0);
        hero=treasure.p;
        mobs.RemoveAll(e=>e.site==treasure);treasure.left=0;CheckSites();
        ok&=treasure.ready&&!treasure.done&&cleared==1;
        var guard=sites.Find(x=>x.type==Keep);
        Enemy wounded=mobs.Find(e=>e.site==guard);wounded.hp=11;
        elapsed=SettledAt;

        ok&=Mathf.Abs(Safe-11600)<.5f;
        elapsed=TimeLimit;
        AdvanceDay(.01f);
        ok&=night&&mobs.Count==1&&mobs[0].boss;
        mobs.Clear();DefeatBoss();Pick(0);
        ok&=day==2&&page==Page.Run&&!mapOpen&&marker==null&&hero==NightPoint(1)&&firstVisit&&treasure.ready&&supply.done&&mobs.Contains(wounded)&&wounded.hp==11;
        hero=treasure.p;Interact();
        ok&=page==Page.Choice&&treasure.done;
        Pick(0);int balance=embers;Interact();
        ok&=balance==embers&&order.Count==2&&page==Page.Run;
        for(int i=0;order.Count<RelicSlots;i++)if(have.Add(i))order.Add(i);
        Offer(0);Pick(0);int old=order[0],replacement=pending;
        ok&=page==Page.Exchange;
        Click(Slot(0).center);ok&=order.Count==RelicSlots&&!Has(old)&&Has(replacement);
        Offer(0);Pick(1);int previous=souls;Click(SalvageButton.center);
        ok&=souls==previous+Salvage&&order.Count==RelicSlots&&!Has(pending);
        for(int i=0;i<nameOf.Length;i++)have.Add(i);
        Offer(0);ok&=cards[0]==-1&&cards[1]==-2&&cards[2]==-3;
        Debug.Log("CHECK map, one-time loot, wounded patrol, overnight persistence, exchange, salvage, empty deck = "+ok);
        return ok;
    }
    bool CheckLandings(){
        bool ok=true;
        int count=0;float clearance=99999;
        var saved=chosen;int savedIndex=beach;
        for(int k=0;k<beaches.Length;k++){
            Open(Page.Camp);Click(planLink.center);Click(beachButton.center);ok&=page==Page.Shore;
            V old=chosen;Click(ShorePoint(V.zero));ok&=page==Page.Shore&&chosen==old;
            Click(ShorePoint(beaches[k]));ok&=page==Page.Plan&&beach==k;
            Click(planCommit.center);ok&=page==Page.Table;Click(commit.center);ok&=hero==beaches[k]&&hero==checkpoint&&marker==null&&!mapOpen&&page==Page.Run;
            ok&=Path(hero,NightPoint(1),probePath)&&Path(hero,points["P"].Pos,probePath);
            for(int j=0;j<12;j++)Tick(1/60f,V.zero,face,false,false,false);
            ok&=health==life&&clock<TimeLimit&&clock>TimeLimit-1;
        }
        int testCell=-1;
        for(int i=0;i<beachCells.Length;i++)if(beachCells[i]>0){
            V p=Cell(i);count++;
            foreach(var e in mobs)clearance=Mathf.Min(clearance,(p-e.p).magnitude);
            ok&=OpenAt(p)&&!Outside(p)&&!BesideSpan(p)&&Id(ShoreWorld(ShorePoint(p)))==i;
            if((p-beaches[beachCells[i]-1]).magnitude>500)testCell=i;
        }
        ok&=clearance>610&&testCell>=0;
        if(testCell>=0){
            Open(Page.Camp);Click(planLink.center);Click(beachButton.center);Click(ShorePoint(Cell(testCell)));Click(planCommit.center);Click(commit.center);
            ok&=hero==Cell(testCell)&&checkpoint==hero&&page==Page.Run;
        }
        chosen=saved;beach=savedIndex;
        Debug.Log("SPAWN pass="+ok+" anchors="+beaches.Length+" safeCells="+count+" minGuard="+clearance);
        return ok;
    }
    bool CheckTraversal(){
        NewRun();
        int valid=0;
        foreach(var node in province.points)if(Path(landing,node.Pos,probePath))valid++;
        bool ok=valid==34&&sites.Count==31&&province.roads.Length==68;
        int guards=0,guardCount=mobs.Count;
        foreach(var e in mobs)if(Path(landing,e.p,probePath))guards++;
        ok&=guards==mobs.Count;
        bool deck=true,under=true;
        foreach(V center in spansAt)for(int dir=-1;dir<=1;dir+=2){
            hero=center+V.left*(dir*1730);
            for(int i=0;i<173;i++)Travel(new V(10*dir,0));
            var dummy=new Enemy{p=center,hp=60};
            bool crossed=onBridge&&(hero-center).magnitude<1&&Foot(hero,true)>Surface(center)+200&&!CanHit(dummy);
            crossed&=Directions(hero,landing,true,probePath);
            for(int i=0;i<173;i++)Travel(new V(10*dir,0));
            crossed&=!onBridge&&(hero.x-center.x)*dir>1650&&OpenAt(hero);
            deck&=crossed;
            hero=center+new V(0,dir*380);
            for(int i=0;i<38;i++)Travel(new V(0,-10*dir));
            bool passage=!onBridge&&(hero-center).magnitude<1&&CanHit(dummy);
            for(int i=0;i<38;i++)Travel(new V(0,-10*dir));
            passage&=(hero-center-new V(0,-dir*380)).magnitude<1;
            under&=passage;
            if(!crossed||!passage)Debug.LogError("Crossing "+center+" dir="+dir+" deck="+crossed+" lower="+passage+" hero="+hero);
        }
        ok&=deck&&under;
        V wall=NightPoint(1)+new V(-270,-268);
        hero=wall+V.up*185;
        var obstacle=new Enemy{p=wall-V.up*177,hp=1};
        bool blocked=!CanHit(obstacle);Travel(V.down*195);
        ok&=blocked&&hero.y>wall.y&&OpenAt(hero);
        bool timer=Mathf.Abs(Boundary(FirstAt)-18000)<.1f&&Mathf.Abs(Boundary(SettledAt)-11600)<.1f
            &&Mathf.Abs(Boundary(LastAt)-11600)<.1f&&Mathf.Abs(Boundary(TimeLimit)-3000)<.1f;
        ok&=timer;
        var keep=sites.Find(s=>s.type==Keep);
        foreach(var e in mobs)if(e.site==keep&&e.objective)e.hp=0;
        Tick(1/60f,V.zero,V.left,false,false,false);
        var outer=mobs.Find(e=>e.site==keep&&!e.objective);
        bool partialClear=keep.ready&&outer!=null;
        if(partialClear){
            hero=keep.p;
            Damage(outer,1,V.zero);
            partialClear=outer.alert&&!keep.active&&Nearby()==keep;
            Interact();
            partialClear&=keep.done&&page==Page.Choice;
        }
        ok&=partialClear;
        Debug.Log("TRAVEL pass="+ok+" points="+valid+" guards="+guards+"/"+guardCount+" deck="+deck+" under="+under+" blocked="+blocked+" storm="+timer+" keep="+partialClear);
        return ok;
    }
    int visit,slideNumber,playedTicks,atGate;
    Site extraStop;
    readonly string[] planA={"S1","F1","L1","S3","A2","L2","S6","H1","A1","S2","S14","A4"};
    readonly string[] planB={"S15","H2","L3","S8","A3","L4","H3","S13","L5","S11","S14","A4"};
    readonly string[] shortA={"S1","F1","S14","A4"};
    readonly string[] shortB={"S15","S6","H2","A3"};
    readonly System.Collections.Generic.List<V> probePath=new System.Collections.Generic.List<V>();
    void Tour(){
        if(slideNumber==0){
            NewRun();mapOpen=true;
            Debug.Log("TOUR points="+points.Count+" roads="+province.roads.Length+" guards="+mobs.Count);
            foreach(var pt in province.points)if(!Path(hero,pt.Pos,probePath))Debug.LogError("Unreachable "+pt.name);
            foreach(var g in mobs)if(!Path(hero,g.p,probePath))Debug.LogError("Inaccessible guard "+g.site?.name+" "+g.p);
            slideNumber++;Capture(1,"march");return;
        }
        if(slideNumber==1)mapOpen=false;
        switch(slideNumber++){
            case 1:hero=landing;break;
            case 2:hero=Ford+new V(-5,394);break;
            case 3:hero=points["S1"].Pos+new V(-214,251);break;
            case 4:hero=points["L2"].Pos+new V(-398,-772);break;
            case 5:hero=points["L1"].Pos+new V(-141,350);break;
            case 6:hero=points["L3"].Pos+new V(70,-340);break;
            case 7:hero=points["L4"].Pos+new V(270,102);break;
            case 8:hero=points["A2"].Pos;break;
            case 9:hero=focus;StartNight();break;
            case 10:day=2;focus=NightPoint(2);hero=focus;StartBoss();break;
            case 11:EnterFinal();break;
            case 12:NewRun();hero=Ford+new V(0,563);break;
            case 13:hero=points["L2"].Pos+new V(-380,380);break;
            case 14:hero=points["L2"].Pos+new V(82,-133);break;
            case 15:hero=points["S1"].Pos+new V(130,-95);break;
            case 16:hero=Ford;onBridge=true;spanIndex=0;break;
            case 17:onBridge=false;hero=points["L2"].Pos+new V(58,-1042);break;
            case 18:hero=points["L2"].Pos+new V(-407,-562);break;
            case 19:hero=points["S1"].Pos+new V(-50,440);break;
            case 20:hero=Ford+new V(151,107);break;
            case 21:spanIndex=1;hero=SpanCenter;onBridge=true;break;
            case 22:spanIndex=2;hero=SpanCenter;onBridge=true;break;
            case 23:onBridge=false;hero=spansAt[2]+new V(0,490);break;
            case 24:Open(Page.Camp);Click(planLink.center);Click(beachButton.center);Capture(25,"shore");return;
            case 25:Click(ShorePoint(beaches[4]));Click(planCommit.center);Click(commit.center);Capture(26,"east");return;
            case 26:hero=landing;SnapCamera();Tick(1/60f,V.down,V.down,false,true,false);Capture(27,"northDash");return;
            case 27:ResetMoves();Tick(1/60f,V.up,V.up,false,true,false);Capture(28,"southDash");return;
            default:waiting=true;RequestExit();return;
        }
        if(!night){marker=null;tipTime=0;navRefresh=0;Guide(.02f);}
        SnapCamera();
        Capture(slideNumber,"district"+(slideNumber-1));
    }
    // Input-only locomotion capture. The two cuts place the same avatar beside a wall and a garrison.
    bool strideCheck;
    int strideTick,blockedTicks,driftTicks,freeTicks;
    float strideDistance;
    void StrideReel(){
        if(strideTick==0){NewRun();tipTime=0;}
        for(int batch=0;batch<8;batch++){
            int f=strideTick++;
            if(f==390){hero=NightPoint(1)+new V(-270,28);ResetMoves();SnapCamera();}
            if(f==498){hero=points["S1"].Pos+new V(-393,362);ResetMoves();SnapCamera();}
            if(f>=684){
                Debug.Log("STRIDE immobile="+blockedTicks+" animatedWhenBlocked="+driftTicks+" free="+freeTicks+" path="+strideDistance+" attacks="+bladeHits);
                if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                waiting=true;
                if(blockedTicks==0||driftTicks!=0||bladeHits==0){Debug.LogError("Stride check failed");Application.Quit(4);}
                else RequestExit();
                return;
            }
            V move=f<27?V.zero:f<94?V.right:f<144?V.left:f<165?V.zero:f<229?V.down:f<290?V.up:f<338?new V(1,-1).normalized:f<363?V.right:f<390?V.zero:f<472?V.down:f<498?V.zero:f<538?new V(1,-.45f).normalized:f<586?V.right:V.zero;
            bool evade=f==342||f==559;
            V before=hero;
            visual=f/60f;
            Tick(1/60f,move,AutoAim(move),f>516,evade,false);
            float distance=(hero-before).magnitude;
            if(f<338&&move.sqrMagnitude>.5f){freeTicks++;strideDistance+=distance;}
            if(f>=390&&f<472&&distance<.005f){blockedTicks++;if(walking)driftTicks++;}
            if(f%6==0)Debug.Log("STEP "+f+" pos="+hero+" screen="+HeroScreen+" heading="+heading+" depth="+depthFacing+" gait="+gait+" move="+walking+" dash="+dash+" attack="+attack);
            if(f%2==0)MotionFrame();
        }
    }
    void CheckFrame(){
        if(waiting||Time.frameCount<5)return;
        if(_mixProbe){AudioPlaybackCheck();return;}
        if(_menuProbe){MenuExitCheck();return;}
        if(_abCheck){CheckSample();return;}
        if(_fireCheck){FireCheck();return;}
        if(_vigilCheck){VigilCheck();return;}
        if(checkGems){GemReel();return;}
        if(checkCamps){CampReel();return;}
        if(checkFord){FordReel();return;}
        if(checkSword){SwordReel();return;}
        if(strideCheck){StrideReel();return;}
        if(Capture(0,"camp"))return;
        if(gallery){Tour();return;}
        for(int i=0;i<500;i++){
            if(frames++>225000){Debug.LogError("Check timed out at "+runTime+" / "+page+" / day "+day+" / "+hero);Application.Quit(2);return;}
            if(page==Page.Camp){Click(start.center);continue;}
            if(page==Page.Table){
                if(_pathRun&&(seen&(1<<24))==0){visual+=1;Capture(24,"role");return;}
                Click(commit.center);continue;
            }
            if(page==Page.Run&&!night&&daysVisited<day){
                if(mapOpen||elapsed!=0||marker!=null){Debug.LogError("Unexpected daily prompt");Application.Quit(3);return;}
                daysVisited++;visit=0;extraStop=null;
                if(day==1)Debug.Log($"ROUTE version={Application.version} seed=317 job={job} hunt={hunt} shore={beach} short={quick} plan={string.Join(",",quick?shortA:planA)}/{string.Join(",",quick?shortB:planB)}");
                Debug.Log("DAWN "+day+" direct spawn="+hero+" clock="+clock);
                if((_burnRun||_pathRun)&&day==1&&NearBeacon()>=0){
                    Interact();
                    if(page==Page.Tide&&Capture(19,"firstTide"))return;
                }
                continue;
            }
            if(page==Page.Tide&&(_burnRun||_pathRun)){
                BurnStill("tide",37);
                Click(Card(1).center);
                if(recordMotion){
                    mapOpen=true;var ford=sites.Find(s=>s.ford);
                    Pin(Point(ford.p));BurnStill("map",34);Pin(Point(ford.p));mapOpen=false;
                }
                continue;
            }
            if(page==Page.Choice){
                if(Capture(1,"choice"))return;
                if(dawn&&Capture(2,"dawn"))return;
                int pick=choices++%3;
                if(!Master(CounterType))for(int j=0;j<3;j++)if(cards[j]/6==CounterType){pick=j;break;}
                if((_burnRun||_pathRun)&&_pathOffer){
                    foreach(var e in FireGoal){
                        int index=System.Array.IndexOf(_pathCards,e);
                        if(index<0)continue;
                        pick=index;break;
                    }
                    Debug.Log((_burnRun?"FLAME":"VIGIL")+" pick "+_rewardSite+" "+NodeName(_pathCards[pick]));
                    if(_pathCount==0||dawn||_pathCount==PathLimit-1)BurnStill(_rewardSite,52);
                }
                bool showMap=recordMotion&&_pathRun&&_pathOffer&&_pathCount==0&&!night;
                Pick(pick);
                if(showMap&&page==Page.Run&&RouteTabs){
                    mapOpen=true;_checkMapCursor=PathPin(0).center;
                    BurnStill("next camp",52);
                    _checkMapCursor=null;mapOpen=false;
                }
                continue;
            }
            if(page==Page.Exchange){
                if(Capture(17,"exchange"))return;
                int remove=order.FindIndex(id=>id/6!=CounterType);
                Exchange(pending/6==CounterType&&!Master(CounterType)?remove:-1);
                continue;
            }
            if(page==Page.Pause){page=Page.Run;continue;}
            if(page==Page.Refuge){
                if(Capture(14,"shelter"))return;
                BurnStill("final",35);
                Debug.Log("CHECK hunt "+hunt+" build "+string.Join("/",school));
                while(souls>=Cost)Upgrade();
                EnterFinal();continue;
            }
            if(page==Page.Result){
                if(Capture(3,"result"))return;
                if(recordMotion&&(_burnRun||_pathRun)){BurnStill("clear",57);FinishFireFilm();}
                Debug.Log("CHECK hits "+string.Join("/",checkHits)+" evades="+checkEvades+" visits="+visits+" altars="+attended);
                Debug.Log("CLOCK combat="+runTime+" realSteps="+playedTicks/60f+" choices="+choices+" level="+level+" atGate="+atGate/60f);
                Debug.Log("CHECK contract="+hunt+" won="+won+" nightWins="+nightWins+" bank="+bank+" day="+day+" hp="+health);
                bool ok=won&&nightWins==2&&daysVisited==2&&cleared>=4&&order.Count>=4;
                if(_burnRun)Debug.Log($"FLAME expedition {PathList()} harm={_fireDamage} peak={_firePeak} turns={_fireTurns} bursts={_fireBursts} bells={_forgeBells}");
                if(_burnRun)ok&=_pathCount>=3&&_firePeak==3&&_fireTurns>0&&_fireDamage>0;
                if(_pathRun){
                    Debug.Log($"VIGIL route={PathList()} casts={_styleCasts} harm={_styleDamage} count={_pathCount} won={won} nights={nightWins}");
                    ok&=NativePath&&!Burning&&_pathCount>=3&&_styleDamage>0&&_styleCasts>0;
                }
                _routeEnded=true;
                Open(Page.Camp);Buy(0);NewRun();
                ok&=life==112&&order.Count==0&&cleared==0&&marker==null;
                Open(Page.Run);souls=123;Fall("test");
                ok&=lost==123&&souls==0;
                StartNight();Fall("test");ok&=health>0&&!revive;Fall("test");
                ok&=page==Page.Result&&!won;
                ok&=CheckWorldRules();ok&=VerifyPowers();ok&=CheckTraversal();ok&=CheckLandings();
                if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                if(!ok){Debug.LogError("CHECK failed");Application.Quit(3);}
                else{Debug.Log("CHECK PASS expedition, reset, death, revival");RequestExit();}
                waiting=true;return;
            }

            if(health<life-49)Drink();
            V goal=focus;
            bool danger=false,retreat=!night&&(clock<26||Outside(hero));
            Site destination=null;Enemy targetEnemy=null;
            if(!night&&!retreat){
                string[] plan=quick?(day==1?shortA:shortB):(day==1?planA:planB);
                while(visit<plan.Length){
                    var s=sites.Find(t=>t.key==plan[visit]);
                    if(s.done||Outside(s.p)){visit++;continue;}
                    destination=s;goal=s.Goal;break;
                }
                if(explore&&destination==null){
                    if(extraStop!=null&&(extraStop.done||Outside(extraStop.p)))extraStop=null;
                    if(extraStop==null&&sideTrip!=null&&!sideTrip.done&&health>life*.45f){
                        extraStop=sideTrip;
                        Debug.Log("DETOUR "+extraStop.key+" at "+elapsed+" budget="+tripSeconds+" left="+clock);
                    }
                    if(extraStop!=null){destination=extraStop;goal=destination.Goal;}
                }
                Site nearby=Nearby();
                if(nearby!=null&&!nearby.done){
                    Interact();
                    if(!nearby.done){
                        Debug.LogError("Failed to collect "+nearby.key+" active="+nearby.active+" ready="+nearby.ready);
                        waiting=true;Application.Quit(3);return;
                    }
                    visits++;
                    if(nearby.type==Altar){attended++;while(souls>=Cost)Upgrade();}
                    Debug.Log("VISIT "+nearby.key+" at "+elapsed+" lv="+level+" hp="+health+" left="+clock);
                    continue;
                }
            }
            float near=9999;
            if((_burnRun||_pathRun)&&destination==null&&!quick&&!night&&!retreat&&CanRingBell&&Nearby()==null&&health>life*.4f){
                Interact();continue;
            }
            foreach(var e in mobs){
                float d=(e.p-hero).magnitude;
                bool needed=destination!=null&&destination==e.site&&e.objective;
                if((_burnRun||_pathRun)&&_watchLine.Contains(e))needed=true;
                if(d<near&&(night||needed&&d<2400||d<407&&e.alert)&&!retreat){near=d;targetEnemy=e;}
                if(e.wind>0&&e.wind<.119f&&d<237&&e.move!=4)danger=true;
            }
            if(targetEnemy!=null)goal=targetEnemy.p;
            if(onBridge)goal=SpanCenter+V.right*(goal.x<SpanCenter.x?-1680:1680);
            V waypoint=onBridge?goal:Next(hero,goal,probePath);
            if(frames%1800==0)Debug.Log("PROGRESS day="+day+" time="+elapsed+" night="+night+" hero="+hero+" goal="+goal+" hp="+health+" kills="+kills+" boss="+(night?mobs[0].hp:0));
            if(!night&&elapsed>.25f&&Capture(4,"day"))return;
            if(!night&&day==2&&elapsed>4&&(seen&(1<<18))==0){
                page=Page.Pause;Capture(18,"pause");return;
            }
            if(!night&&mobs.Exists(e=>e.wind>0)&&Capture(5,"warning"))return;
            if(attack>=0&&hitStop>0&&Capture(6,"strike"))return;
            if(attack==3&&hitStop>0&&Capture(10,"dashcut"))return;
            if(attack==2&&hitStop>0&&Capture(11,"finisher"))return;
            if(night&&day==3&&mobs[0].move==4&&mobs[0].wind>.1f&&Capture(16,"ring"))return;
            if(night&&elapsed>.22f&&Capture(6+day,"boss"+day))return;
            if(!night&&clock<11&&Capture(15,"circle"))return;
            V mv=(goal-hero).magnitude>(near<9999&&CanHit(targetEnemy)?65:12)?(waypoint-hero).normalized:V.zero;
            if(_burnRun){
                if(!night&&_pathCount==1&&Capture(20,"trail"))return;
                if(RingCount==3&&BackReady&&Capture(21,"fold"))return;
                if(night&&RingCount==3&&day==3&&Capture(22,"wheel"))return;
                if(!night&&_watchLine.Count>0&&Capture(23,"guards"))return;
                if(recordMotion&&BurnFootage())return;
            }
            if(_pathRun){
                if(night&&day==3&&_visualKick>.09f&&Capture(25,"burst"))return;
                if(!night&&_visualKick>.08f&&Capture(26,"nature"))return;
                if(recordMotion&&BurnFootage())return;
            }
            if(!_pathRun&&!_burnRun&&recordMotion&&((day==1&&choices==0&&motionFrame<460)||(day==3&&elapsed<4.5f&&motionFrame<830))){
                if(elapsed==0&&day==3)Debug.Log("CHECK final footage starts at "+motionFrame);
                visual=motionFrame/60f;
                MotionFrame();
            }
            bool attackNow=near<188&&targetEnemy!=null&&CanHit(targetEnemy);
            if(!night&&mv==V.zero&&near>=9999&&(hero-focus).sqrMagnitude<60*60)atGate++;
            bool roll=danger;
            if(_burnRun&&Burning&&!onBridge){
                if(BackReady)roll=_backWindow<firePath.window-.19f;
                else if(near<206&&dashCd<=0&&attack!=2&&frames%9==0)roll=true;
            }
            if(_pathRun){
                bool close=near<218&&targetEnemy!=null&&CanHit(targetEnemy);
                if((job==Job.Knight||job==Job.Hunter)&&close&&attack!=2&&frames%11==0&&dashCd<=0)roll=true;
                bool press=close&&!roll&&(skillCd<=0||CanReturn&&shadowWindow<.89f);
                V aim=AutoAim(mv);
                bool art=MasterArt&&close&&!roll&&((energy==100&&!MoreTraps&&frames%13==0)||CanFinish);
                playedTicks++;Tick(1/60f,roll?aim:mv,aim,attackNow,roll,press,art,false,near,aim);
            }else {playedTicks++;Tick(1/60f,roll?AutoAim(mv):mv,AutoAim(mv),attackNow,roll,near<174&&!roll);}
        }
    }
}
