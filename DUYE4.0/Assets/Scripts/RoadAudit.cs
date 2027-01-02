using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    void RoadAudit(){
        var glow=new GainGlow();
        WildAssert(glow.Read(0,0)==0&&glow.Read(20,1)==1&&glow.Read(20,2)==0&&glow.Read(40,3)==1&&glow.Read(0,3)==0,"counter flashes only when this seat earns");
        Vector2Int last=new(1237,708);
        foreach(var screen in new[]{new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(3440,1440)}){
            WildAssert(ChoosePixels(true,screen,last)==screen&&ChoosePixels(false,screen,last)==last,"native and restore "+screen);
        }
        WildAssert(DisplayOverride(new[]{"-screen-width","1440"})&&!DisplayOverride(new[]{"-logFile","batch.log"}),"honor explicit display arguments");
        Debug.Log($"SCREEN_CHECK render={Screen.width}x{Screen.height} monitor={DisplayPixels()} mode={Screen.fullScreenMode}");
        UnityEngine.Random.InitState(81741);
        role=0;StartRun(false,true);
        var w=wild;int original=w.seed;
        int early=100,late=100,bonus=100;
        const int samples=384;
        for(int round=0;round<samples;round++){
            w.seed=1+round*2311;
            for(int phase=0;phase<3;phase+=2){
                w.phase=phase;WildRoadDay();
                if(phase==0)early=Min(early,w.patrols.Count);else late=Min(late,w.patrols.Count);
                int escorts=0;
                foreach(var b in w.patrols){
                    if(b.convoy>=0){
                        escorts++;
                        if(ConvoyAtTest(b.home)!=b.convoy||w.convoys[b.convoy]!=b.home)throw new System.Exception("region");
                    }
                    foreach(var site in Isles)if(Dist(b.home,site.p)<28.99f)throw new System.Exception("camp overlap");
                    foreach(var other in w.patrols)if(other!=b&&Dist(other.home,b.home)<41.99f)throw new System.Exception("road overlap");
                    for(int k=0;k<b.count;k++){
                        var at=b.posts[k];
                        if(OnIce(at)||Dist(at,WildBound(at))>.29f||WildBlocked(at,b.home))
                            throw new System.Exception("unreachable "+at+" seed "+w.seed);
                    }
                }
                if(phase==2)bonus=Min(bonus,escorts);
            }
        }
        int ConvoyAtTest(V p)=>p.x< -83?0:p.x>83?2:1;
        Debug.Log($"ROAD_MIN seeds={samples} early={early} late={late} convoys={bonus}");
        WildAssert(early==w.tuning.firstPatrols&&late==w.tuning.secondPatrols&&bonus==3,"coverage across seeds");
        w.phase=0;w.seed=original;WildRoadDay();
        void Tick(int n){
            for(int j=0;j<n;j++)Sim(1/60f);
        }
        void Arrive(V p){
            h.p=WildBound(p);h.d=Z;h.act=0;h.iframe=4;w.sweep=0;
            Tick(40);
        }
        void Remove(Unit u){u.hp=0;Tick(1);}
        var first=w.patrols[0];
        var from=first.home-first.axis*6;
        Arrive(from);
        WildAssert(mob.FindAll(u=>u.road==first).Count==4,"first road encounter");
        WildShot("01-patrol");
        var one=mob.Find(u=>u.road==first&&u.roadSlot==0);
        var wounded=mob.Find(u=>u.road==first&&u.roadSlot==2);
        wounded.hp=wounded.max*.42f;
        Remove(one);
        Arrive(Isles[0].p);
        WildAssert(!first.loaded&&!mob.Exists(u=>u.road==first)&&!first.Cleared,"despawn without reward");
        Arrive(from);
        wounded=mob.Find(u=>u.road==first&&u.roadSlot==2);
        WildAssert(mob.FindAll(u=>u.road==first).Count==3&&Abs(wounded.hp/wounded.max-.42f)<.001f,"no healing or resurrecting on reload");
        foreach(var u in mob)if(u.road==first)u.hp=0;
        Tick(2);
        int prior=wh.xp;
        RoadKill(one);Arrive(Isles[0].p);Arrive(from);
        WildAssert(first.Cleared&&!mob.Exists(u=>u.road==first)&&wh.xp==prior&&prior>0,"road reward once");
        // Exhaust every first-day reward, independently of movement time. This is
        // deliberately harsher than the full clock route and uses the real grant path.
        int stops=0,bodies=0,foes=0;
        foreach(var b in w.patrols){
            foes+=b.count;
            if(b.Cleared)continue;
            Arrive(b.home-b.axis*6);
            foreach(var u in mob)if(u.road==b)u.hp=0;
            Tick(1);
            if(!b.Cleared)throw new System.Exception("unloaded pack "+b.home);
        }
        for(int i=1;i<32;i++){
            if(Facility(i))continue;
            Arrive(Isles[i].p-Z*5);
            var lead=mob.Find(u=>u.wildSite==i&&u.wildLead);
            if(lead==null)throw new System.Exception("missing captain "+i);
            bodies+=mob.FindAll(u=>u.wildSite==i).Count;
            var minion=mob.Find(u=>u.wildSite==i&&!u.wildLead);
            if(minion!=null)Remove(minion);
            Remove(lead);
            if(i!=29){
                h.p=w.drops[i];WildCommand(0,1,V.zero);
                if(wh.source==i)WildCommand(0,4,V.zero);
                if(!WildTaken(i))throw new System.Exception("claim "+i);
            }
            stops++;
        }
        Debug.Log($"ROAD_SWEEP camps={stops} initialCampUnits={bodies} roadUnits={foes} level={wh.level} xp={wh.xp}");
        WildAssert(wh.level>=9&&wh.level<=12,"first day sweep still has growth");
        var pending=w.drops[29];h.p=Isles[w.guard].p;WildAdvance(WildFirst);
        int raids=0;
        for(int i=1;i<32;i++)if(IsRaid(i))raids++;
        WildAssert(raids==6&&w.drops[29]==pending&&pending!=V.zero&&!IsRaid(29),"adaptive raids protect unclaimed personal reward");
        WildAssert(w.patrols.Count==w.tuning.secondPatrols,"fresh second-day roads");
        Debug.Log($"ROAD_SECOND armed={w.patrols.Count} raids={raids} convoys={w.convoys[0]}/{w.convoys[1]}/{w.convoys[2]}");
        var escort=w.patrols[1];
        wildPage=1;cam.Render();
        var pin=ConvoyBadge(escort.home);UIClick(pin.x,pin.y);
        WildAssert(wildClick==7&&Dist(wildPoint,escort.home)<.1f,"coin routes to actual road");
        WildCommand(0,WildInput(),wildPoint);
        WildAssert(TrackingConvoy,"escort becomes the active objective");
        WildShot("02-day2-coin");
        UIClick(cx+436,cy+306);
        int cancel=WildInput();
        WildCommand(0,cancel,wildPoint);
        WildAssert(cancel==ClearFieldPin&&!WFlag(0)&&!TrackingConvoy&&wildPage==1,"clear escort pin without closing map");
        UIClick(WLand(Isles[2].p).x,WLand(Isles[2].p).y);
        WildCommand(0,WildInput(),wildPoint);
        WildAssert(WFlag(0)&&!TrackingConvoy,"regular map marker");
        UIClick(cx+553,cy+330);
        cancel=WildInput();
        WildCommand(0,cancel,wildPoint);
        WildAssert(cancel==ClearFieldPin&&!WFlag(0)&&wildPage==1,"clear standard pin");
        UIClick(pin.x,pin.y);
        WildCommand(0,WildInput(),wildPoint);
        WildAssert(TrackingConvoy,"retarget a cleared escort");
        wildPage=0;
        var atRoad=escort.home-escort.axis*6;
        Arrive(atRoad);
        var pay=mob.Find(e=>e.road==escort&&e.paymaster);
        WildAssert(pay!=null&&mob.FindAll(e=>e.road==escort).Count==6,"captain and five guards");
        noticeT=0;WildShot("03-convoy");
        int pocket=Gear.cash,ledger=Gear.earned;
        wh.pots=1;
        Remove(pay);
        Tick(14);
        WildAssert(!nums.Exists(n=>n.text!=null&&n.text.EndsWith(" C")),"no duplicate world-space payout over combat");
        WildShot("04-reward");
        RoadKill(pay);Arrive(Isles[0].p);Arrive(atRoad);
        WildAssert(Gear.cash==pocket+w.tuning.convoyCoins&&Gear.earned==ledger+w.tuning.convoyCoins&&
            !WFlag(0)&&w.convoys[1]==V.zero&&wh.pots==2&&!mob.Exists(u=>u.road==escort&&u.paymaster),"bounty and bottle once");
        WildNight(false);
        WildAssert(w.phase==3&&w.patrols.Count==0&&System.Array.TrueForAll(w.convoys,p=>p==V.zero)&&!mob.Exists(u=>u.road!=null),"night clears temporary patrols");
        WildXP(9999);
        WildAssert(wh.xp==0&&WildEarn(85)==0&&wh.level==15,"no phantom experience at max level");
        Menu();StartRun(false,true);
        WildAssert(wild!=w&&wh.level==1&&wild.patrols.Count==early&&wild.raids==0&&wild.done==0,"new expedition isolates road state");
        Debug.Log("ROAD_PASS");
        Menu();
    }

    bool _convoyRoute,_defensiveRoute;
    void WalkToConvoy(System.Action<V,float,bool> walkTo){
        RoadBand near=null;float length=float.MaxValue;
        foreach(var band in wild.patrols){
            if(band.convoy<0)continue;
            float d=Dist(band.home,h.p);
            if(d<length){length=d;near=band;}
        }
        int coins=Gear.cash;float start=wild.elapsed;
        walkTo(near.home,6.5f,true);
        _lastAudit=0;int frames=0,route=near.convoy;
        while(wild.convoys[route]!=V.zero&&frames<60*45&&mode==Mode.Fight){
            var captain=mob.Find(e=>e.road==near&&e.paymaster);
            if(captain==null)throw new System.Exception("missing convoy captain at "+near.home);
            if(h.hp<h.max*.5f&&wh.pots>0&&wh.drink<=0)WildCommand(0,2,V.zero);
            var close=Nearest(h.p);
            AuditAttack(close!=null&&close.road==near&&Dist(close.p,h.p)<3?close:captain,frames);
            float dt=1/60f;if(hold>0){hold-=dt;dt*=.12f;}
            Sim(dt*.5f);if(mode==Mode.Fight)Sim(dt*.5f);
            clock+=dt;frames++;nums.Clear();fx.Clear();
        }
        WildAssert(wild.phase==2&&Gear.cash==coins+wild.tuning.convoyCoins&&wild.convoys[route]==V.zero,"convoy on full-length route");
        Debug.Log($"CONVOY_TRIP hero={role} lane={route} distance={length:F0} seconds={wild.elapsed-start:F1} liveCombat={frames/60f:F1} cash={Gear.cash}");
        ApplyCombat(default);
    }
    System.Collections.IEnumerator DisplayAudit(){
        _observeDisplay=false;
        Vector2Int window=new(Screen.width,Screen.height);
        var output=DisplayPixels();
        _lastWindow=window;
        Debug.Log($"DISPLAY_BEGIN pixels={window} desktop={output} mode={Screen.fullScreenMode}");
        ApplyDisplayMode(true);
        for(int i=0;i<32;i++)yield return null;
        Vector2Int native=new(Screen.width,Screen.height);
        bool full=Screen.fullScreen;
        Debug.Log($"DISPLAY_FULL pixels={native} mode={Screen.fullScreenMode} camera={cam.pixelWidth}x{cam.pixelHeight}");
        WildShot("native-title");
        ApplyDisplayMode(false);
        for(int i=0;i<32;i++)yield return null;
        Vector2Int restored=new(Screen.width,Screen.height);
        Debug.Log($"DISPLAY_BACK pixels={restored} mode={Screen.fullScreenMode}");
        WildAssert(native==output&&full,"native display on the current monitor");
        WildAssert(restored==ChoosePixels(false,output,window)&&!Screen.fullScreen,"restore prior window");
    }

    KeyCode? _auditTap;
    void FieldAudit(){
        UnityEngine.Random.InitState(81697);
        void Press(KeyCode key,Leaf expect){
            _auditTap=key;
            try{
                MenuInput();
                int cmd=WildInput();
                if(cmd!=0)WildCommand(0,cmd,wildPoint);
                if(mode!=Mode.Fight||CurrentLeaf!=expect)
                    throw new System.Exception($"key {key} reached {CurrentLeaf}, expected {expect}, mode {mode} cmd {cmd}");
            }finally{_auditTap=null;}
        }
        for(int player=0;player<3;player++){
            role=player;StartRun(false,true);
            Press(KeyCode.Tab,Leaf.Blessings);
            WildShot($"journal-{player}");
            Press(KeyCode.M,Leaf.Map);
            Press(KeyCode.Escape,Leaf.Blessings);
            Press(KeyCode.M,Leaf.Map);
            Press(KeyCode.M,Leaf.Blessings);
            Press(KeyCode.P,Leaf.Pouch);
            Press(KeyCode.I,Leaf.Pouch);Press(KeyCode.O,Leaf.Pouch);
            _dawnShelf=2;_dawnRow=2;
            Press(KeyCode.K,Leaf.Growth);Press(KeyCode.M,Leaf.Map);
            Press(KeyCode.Escape,Leaf.Growth);Press(KeyCode.Escape,Leaf.Pouch);
            WildAssert(_dawnShelf==2&&_dawnRow==2,"keeps bag category and action "+player);
            Press(KeyCode.Escape,Leaf.Blessings);Press(KeyCode.Escape,Leaf.None);
            for(int i=0;i<7;i++){
                Press(KeyCode.P,Leaf.Pouch);Press(KeyCode.K,Leaf.Growth);Press(KeyCode.Tab,Leaf.Blessings);
            }
            WildAssert(_trailCount==8,"long journal trail remains bounded");
            for(int i=0;i<9;i++)PreviousPage();
            WildAssert(!WildModal&&wildPage==0&&_trailCount==0,"back returns control to play");
            h.p=DawnSite(0)-Z*2;
            Press(KeyCode.F,Leaf.Stall);Press(KeyCode.P,Leaf.Pouch);
            Press(KeyCode.Escape,Leaf.Stall);Press(KeyCode.Escape,Leaf.None);
            Press(KeyCode.P,Leaf.Pouch);Press(KeyCode.F,Leaf.Stall);
            Press(KeyCode.Escape,Leaf.Pouch);Press(KeyCode.Escape,Leaf.None);
            Press(KeyCode.I,Leaf.None);Press(KeyCode.O,Leaf.None);
            foreach(var a in DB.items)if(!a.Archived&&(a.Universal||a.Tool||a.hero==role&&a.Core))DawnGive(a.code);
            Press(KeyCode.P,Leaf.Pouch);WildShot($"gear-{player}");
            WildXP(200);
            Press(KeyCode.K,Leaf.Growth);WildShot($"growth-{player}");
            WildAssert(SmithGain(stats[0])==(player==1?"+12点":player==2?"+21点":"+15点")&&
                SmithGain(stats[1])==(player==1?"+9.6点":"+12点"),"training gain matches hero "+player);
            Press(KeyCode.M,Leaf.Map);WildShot($"map-{player}");
            Press(KeyCode.Escape,Leaf.Growth);Press(KeyCode.Escape,Leaf.Pouch);Press(KeyCode.Escape,Leaf.None);
            WildXP(1200);
            for(int i=0;i<stats[5].limit;i++)WildCommand(0,DawnRequest(DawnOp.Body,5),V.zero);
            WildAssert(wh.spent==stats[5].limit&&!CanGrow(stats[5])&&SmithGain(stats[5])=="已达上限","no gain preview beyond limit "+player);
            if(player==2){Press(KeyCode.K,Leaf.Growth);_dawnSelected=6;WildShot("growth-max");Press(KeyCode.Escape,Leaf.None);}
            Menu();
        }
        role=0;StartRun(false,true);
        var array=new[]{"q1","q11","n","d_2","t_3","a","l_2","c_3"};
        var meshes=new System.Collections.Generic.HashSet<Mesh>();
        V at=Isles[0].p+Z*20;
        for(int i=0;i<array.Length;i++){
            var token=Token(array[i]);
            h.p=WildBound(at+X*((i-3.5f)*1.85f-1.74f));h.d=X;
            DawnGive(token.code);
            WildCommand(0,DawnRequest(DawnOp.Toss,token.code),V.zero);
        }
        h.p=at-Z*3;h.d=Z;
        for(int i=0;i<83;i++)Sim(1/60f);
        noticeT=0;WildShot("ground");
        foreach(var item in wild.stones){
            var obj=_dawnObjects[item.serial];
            var mesh=obj.GetComponent<MeshFilter>().sharedMesh;
            if(mesh==null||mesh.vertexCount<50||!obj.gameObject.activeSelf||!meshes.Add(mesh))
                throw new System.Exception("missing or repeated silhouette "+item.serial);
        }
        WildAssert(meshes.Count==8,"scroll, seal and six distinct faceted ground meshes");
        while(wild.stones.Count>0){
            var item=wild.stones[0];h.p=item.at;
            int count=wild.stones.Count;
            WildCommand(0,DawnRequest(DawnOp.Pick,item.serial,item.serial>>8),V.zero);
            if(wild.stones.Count!=count-1)throw new System.Exception("pickup after landing");
        }
        DawnScene();WildAssert(wild.stones.Count==0&&!_dawnObjects.ContainsKey(1),"pickup clears physical mesh");
        WildXP(1500);noticeT=0;WildShot("cap");
        Debug.Log("FIELD_PASS "+cam.pixelWidth+"x"+cam.pixelHeight);
        Menu();
    }

    void SurfaceAudit(string[] args,int key){
        int width=int.Parse(args[key+1]),height=int.Parse(args[key+2]);
        if(width<640||height<480||width>4096||height>2880)throw new System.ArgumentOutOfRangeException();
        var saved=cam.targetTexture;var active=RenderTexture.active;
        var surface=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
        try{
            cam.targetTexture=surface;cam.aspect=width/(float)height;cam.Render();
            WildAssert(cam.pixelWidth==width&&cam.pixelHeight==height&&Abs(sc*W-width)<.02f&&Abs(sc*H-height)<.02f,
                "offscreen native canvas "+width+"x"+height);
            if(System.Array.IndexOf(args,"-stallCheck")>=0)StallProof();
            else if(System.Array.IndexOf(args,"-roadCheck")>=0)RoadAudit();
            else if(System.Array.IndexOf(args,"-tideCheck")>=0)TideAudit();
            else FieldAudit();
        }finally{
            cam.targetTexture=saved;cam.ResetAspect();RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(surface);
        }
    }
}
