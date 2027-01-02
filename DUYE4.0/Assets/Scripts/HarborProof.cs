using System;
using System.IO;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Only reached via -batchmode -mistbellAudit <empty folder> -harborCheck.
    // All disk cases stay in the audit root, outside the player's profile.
    void PortStorageAudit(string folder){
        var file=Path.Combine(folder,"roundtrip.json");
        var repo=new PortStorage(file);
        var book=repo.Load();
        book.lights=1;book.Wear(1,Relic.Mold);
        WildAssert(repo.Save(book)&&File.Exists(file),"first atomic save");
        book.lights=3;book.Wear(2,Relic.Compass);
        WildAssert(repo.Save(book)&&File.Exists(file+".bak")&&repo.Load().gear[2]==2,"rotate backup");
        File.WriteAllText(file,"{broken");
        var rescue=new PortStorage(file);var recovered=rescue.Load();
        WildAssert(recovered.lights==1&&recovered.gear[1]==1&&rescue.status!="","damaged primary falls back");
        WildAssert(rescue.Save(recovered)&&new PortStorage(file).Load().lights==1,"resave without losing backup");
        File.WriteAllText(file,"{\"version\":2}");
        var future=new PortStorage(file);
        WildAssert(!future.Save(future.Load())&&File.ReadAllText(file)=="{\"version\":2}","newer version protected");
        File.WriteAllText(file,"{}");File.WriteAllText(file+".bak","{}");
        var bad=new PortStorage(file);
        WildAssert(!bad.Save(bad.Load())&&File.ReadAllText(file)=="{}","both invalid protected");
        var invalid=PortBook.Fresh();invalid.gear[1]=77;
        WildAssert(!invalid.Valid(),"out-of-range gear rejected");
        invalid.gear[1]=2;
        WildAssert(!invalid.Valid(),"unearned gear rejected");
        invalid.gear[1]=0;invalid.order=4;
        WildAssert(!invalid.Valid(),"order without letter rejected");
        invalid.order=0;invalid.trim=3;
        WildAssert(!invalid.Valid(),"missing sail rejected");
        invalid.trim=0;invalid.guide=-1;
        WildAssert(!invalid.Valid(),"negative quest id rejected before relic lookup");
        invalid.guide=0;invalid.patchwork=true;
        WildAssert(!invalid.Valid(),"cannot wear unfinished patchwork");
        invalid.patchwork=false;invalid.farCloth=1;
        WildAssert(!invalid.Valid(),"missing cloth rejected");
        var single=PortBook.Fresh();single.lights=1;single.letters[0]=1;single.banners=2;
        WildAssert(single.Valid()&&PortCloth(single.banners,single.farCloth,1)==2,"old far-only landing has usable cloth");
        single.Land(1);
        WildAssert(single.Valid()&&single.farCloth==1,"second landing preserves old far choice");
        int covered=0;
        for(int mask=0;mask<64;mask++){
            var quilt=PortBook.Fresh();quilt.lights=PortAll;quilt.letters[0]=PortAll;
            for(int i=1;i<=6;i++){
                int order=1+(i+mask)%6;
                bool far=(mask&(1<<(order-1)))!=0;
                if(quilt.Land(PortSkin(order,far))!=(i==6)||!quilt.Valid())throw new InvalidDataException("six routes");
                if(quilt.Land(PortSkin(order,far))||!quilt.Valid())throw new InvalidDataException("repeat should not count");
            }
            if(PortCount(quilt.banners)!=6||quilt.farCloth!=mask||PortFamilies(quilt.banners)!=63)throw new InvalidDataException("one per route");
            quilt.patchwork=true;
            for(int i=1;i<=6;i++){
                bool far=(mask&(1<<(i-1)))!=0;
                if(quilt.Land(PortSkin(i,!far))||PortCloth(quilt.banners,quilt.farCloth,i)!=PortSkin(i,far))
                    throw new InvalidDataException("alternate landing must preserve first choice");
            }
            if(!quilt.Valid()||quilt.banners!=4095||quilt.farCloth!=mask)throw new InvalidDataException("second set of landings");
            covered++;
        }
        WildAssert(covered==64,"64 patchwork patterns, six distinct routes, preserved choices");
        var owner=new PortStorage(file+".share");owner.Acquire();
        var other=new PortStorage(file+".share");other.Acquire();
        WildAssert(owner.Save(PortBook.Fresh())&&!other.Save(PortBook.Fresh()),"second window cannot rotate an open profile");
        other.Release();owner.Release();
        var reopened=new PortStorage(file+".share");reopened.Acquire();
        WildAssert(reopened.Save(reopened.Load()),"profile lock released");reopened.Release();
        WildAssert(_portSettings.Valid()&&!new PortSettings().Valid(),"tuning bounds");
        var source=new PortStorage(file+".official");var saved=PortBook.Fresh();saved.lights=3;
        source.Acquire();WildAssert(source.Save(saved),"seed previous profile");source.Release();
        string original=File.ReadAllText(file+".official");
        var isolated=new PortStorage(file+".trial");isolated.Acquire();var fork=isolated.LoadTrial(file+".official");
        WildAssert(fork.lights==3&&isolated.Load().lights==3,"valid progress imported once");
        fork.lights=7;WildAssert(isolated.Save(fork)&&isolated.LoadTrial(file+".official").lights==7&&File.ReadAllText(file+".official")==original,"trial cannot replace previous profile");isolated.Release();
        string dir=Path.Combine(_auditRoot,"trial-profile-"+Guid.NewGuid().ToString("N"));
        string real=Path.Combine(dir,"harbor-market-42.json");
        var originalStore=new PortStorage(real);
        originalStore.Acquire();
        try{
            var actual=PortBook.Fresh();actual.lights=5;
            WildAssert(originalStore.Save(actual),"seed live wallet for trial profile");
            string untouched=File.ReadAllText(real);
            var staged=LoadStallProfile(dir,out var sandbox);
            try{
                WildAssert(staged.lights==5&&File.Exists(Path.Combine(dir,"harbor-market-425-trial.json")),"trial inherits live profile beside its open lock");
                staged.lights=9;
                WildAssert(sandbox.Save(staged)&&untouched==File.ReadAllText(real)&&!File.Exists(real+".bak"),"trial saves without touching original or backup");
            }finally{sandbox.Release();}
            var again=LoadStallProfile(dir,out var later);
            WildAssert(again.lights==9,"trial progress persists independently");
            later.Release();
            string second=Path.Combine(dir,"from-stall");
            string old=Path.Combine(second,"harbor-market-423-trial.json");
            Directory.CreateDirectory(second);
            File.Copy(real,Path.Combine(second,"harbor-market-42.json"));
            actual.lights=11;File.WriteAllText(old,JsonUtility.ToJson(actual));
            string backup=File.ReadAllText(old);
            var imported=LoadStallProfile(second,out var newTrial);
            try{
                WildAssert(imported.lights==11&&File.ReadAllText(old)==backup,"latest 4.2.3 progress inherited before base, source unchanged");
            }finally{newTrial.Release();}
            string third=Path.Combine(dir,"from-embers");
            Directory.CreateDirectory(third);
            File.Copy(old,Path.Combine(third,"harbor-market-423-trial.json"));
            string recent=Path.Combine(third,"harbor-market-424-trial.json");
            actual.lights=15;
            string original424=JsonUtility.ToJson(actual);File.WriteAllText(recent,original424);
            var carried=LoadStallProfile(third,out var nextTrial);
            try{
                WildAssert(carried.lights==15&&nextTrial.Save(carried)&&File.ReadAllText(recent)==original424&&
                    !File.Exists(recent+".bak"),"4.2.4 takes precedence and retains its own save and backup");
            }finally{nextTrial.Release();}
        }finally{originalStore.Release();}
    }
    void PortTestMold(){
        string key=role==0?"e11":role==1?"be12":"he11";
        var a=Token(key);int before=Gear.cash;wild.seed=FindLot(key);
        WildAssert(wh.source==-1&&DawnPrice(a)==a.price-10&&_options.Count==0,"mold discount offered "+role);
        WildCommand(0,DawnRequest(DawnOp.Buy,a.code,1),V.zero);PortObserve();
        WildAssert(Art(key)&&Gear.cash==before-a.price+10&&DawnPrice(a)==a.price&&Gear.mold&&wh.port.procs==1&&wh.port.impact==10,"first signature discounted once "+role);
    }
    void PortPreviewCheck(){
        WildAssert(_portPreview&&_portOpen&&_portTab==1&&_port.Valid()&&!_inRoom,"preview opens directly on the case");
        WildAssert(_port.lights==63&&_port.Letters==63&&_port.banners==4095&&_port.runs==0,"demo profile isolated");
        WildShot("preview-case");
        PortOpenDawn();WildShot("preview-end");PortWearPatchwork();
        WildAssert(_port.patchwork&&_port.Valid(),"demo controls the completed sail");
        PortWearPatchwork();PortCloseDawn();
        PortSelect(Relic.Mold);PortAction();PortStart();
        WildAssert(mode==Mode.Roster&&role==0,"preview roster");
        Deploy();PortTestMold();
        DawnPage(0);DawnBrowse(Token("e11"),1,0);WildShot("preview-shop");wildPage=0;
        Menu();WildShot("preview-title");CoopOpen();
        WildAssert(!_inRoom&&_portOpen,"preview cannot use multiplayer");
        ClosePort();OpenRescuePractice();
        WildAssert(_inRoom&&_rescuePractice,"local rescue still available");
        CoopLeave("",true);
        WildAssert(_port.runs==0,"abandoned demo didn't count");
        Debug.Log("HARBOR_PREVIEW_PASS");
    }
    bool _portMeasure,_portDeliveryTest,_portExpectLoss;
    sealed class PortDefeat : Exception{
        public readonly int encounter;
        internal PortDefeat(int site){encounter=site;}
    }
    int _portMeasureSeed=81741;
    int _portPassage;
    void PortRouteAudit(int hero,int item){
        _portMeasure=true;
        var args=Environment.GetCommandLineArgs();
        int seedAt=Array.IndexOf(args,"-harborSeed");
        if(seedAt>=0)_portMeasureSeed=int.Parse(args[seedAt+1]);
        _port=PortBook.Fresh();_port.lights=PortAll;
        if(!_port.Wear(hero,(Relic)item))throw new ArgumentException("Bad route option");
        _portExpectLoss=Array.IndexOf(args,"-harborExpectLoss")>=0;
        if(_portExpectLoss){
            string log=Path.Combine(_auditRoot,"defeat-"+Guid.NewGuid().ToString("N")+".json");
            _portStore=new PortStorage(log);
        }
        _portDeliveryTest=Array.IndexOf(Environment.GetCommandLineArgs(),"-harborDelivery")>=0;
        if(_portDeliveryTest){_port.order=1;_port.letters[2]=1;}
        int sailAt=Array.IndexOf(args,"-harborPassage");
        if(sailAt>=0){
            _portPassage=int.Parse(args[sailAt+1]);
            if(_portPassage<1||_portPassage>12)throw new ArgumentException("Passage must be 1..12");
            _port.order=PortFamily(_portPassage);
            _port.planFar=_portPassage%2==0;
            _port.letters[hero]=PortBit((Relic)_port.order);
        }
        try{
            WildMeasure(hero,true,hero==1);
            if(_portExpectLoss)throw new InvalidOperationException("Expected a defeat in this specific replay");
        }
        catch(PortDefeat loss)when(_portExpectLoss){
            // This test must never turn a failed transit or an unexpected win
            // into a success. Only a genuine death in the specified encounter.
            var trip=wh.port;
            WildAssert(loss.encounter==WildFirst&&h.hp<=0&&mode==Mode.Lost&&trip.reported&&
                trip.held==Relic.Clasp&&trip.Mastered,"first-night defeat after two openings");
            var saved=_portStore.Load();
            WildAssert(saved.runs==1&&saved.wins==0&&!saved.log[0].won&&saved.log[0].uses==trip.procs&&
                saved.log[0].letters==PortBit(Relic.Clasp)&&saved.letters[role]==PortBit(Relic.Clasp)&&
                saved.log[0].route.Length>0&&!trip.Has(PortFact.First),"loss on disk keeps earned letter but no first-night credit");
            Debug.Log($"PORT_DEFEAT seed={_portMeasureSeed} hero={hero} uses={trip.procs} value={trip.impact:F1} won={saved.wins} letter={saved.log[0].letters}");
            WildShot("real-loss");OpenPort(3);WildShot("real-ledger");
            PortStudyAction();WildShot("real-journey");ClosePort();Menu();
        }
        finally{
            if(wh!=null)Debug.Log($"PORT_STOP hero={hero} held={wh.port.held} seconds={wild.elapsed:F1} hp={h.hp:F1} procs={wh.port.procs} flags={wh.port.facts}");
            _portMeasure=false;
        }
    }
    // A real first-day passage. Clear intervening sites in the same order
    // as the map, pick up personal drops, and deliver with no scene warping.
    void PortSailProof(Func<int,bool> fight,Action<int> rest,Action<V,float,bool> march,Func<float> travelled,Action wait){
        var ferry=PortOrder;
        int target=ferry.Site(_port.planFar);
        int current=0;
        void GoTo(int end){
            var route=new WTrail();WPlan(route,Isles[end].p);
            int depth=0;
            while(current!=end){
                int next=route.hop[current];
                if(++depth>Isles.Length||next<1)throw new Exception("No path to "+end);
                current=next;
                if(Facility(current))rest(current);
                else if(!WildTaken(current))WildAssert(fight(current),"en route "+current);
                else march(Isles[current].p,6,true);
            }
        }
        WildAssert(PortNextSite()==ferry.load,"loading point tracked");
        GoTo(ferry.load);
        float loaded=wild.elapsed;
        WildAssert(PortCargo&&PortNextSite()==target,"landing tracked after claim");
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-harborDayTwo")>=0){
            GoTo(14);GoTo(13);GoTo(11);GoTo(9);GoTo(wild.guard);
            wait();
            WildAssert(PortCargo&&wild.phase==1&&!PortDeliver(),"cargo protected through night");
            WildAssert(fight(WildFirst)&&PortCargo&&wild.phase==2,"cargo after night reward");
            GoTo(14);
        }
        GoTo(target);
        if(PortDestination()<0)march(Isles[target].p,5.6f,true);
        WildAssert(PortDestination()>=0&&PortDeliver()&&wh.port.delivery==_portPassage&&
            PortOwnedSkin(_portPassage)&&_port.Valid()&&!PortDeliver(),"landing paid once");
        Debug.Log($"PORT_SAILED skin={_portPassage} hero={role} from={ferry.load} to={target} loaded={loaded:F1} landed={wild.elapsed:F1} walk={travelled():F0} left={wild.left:F1} hp={h.hp:F0}");
        WildShot("landed");
    }
    // Eight consecutive standard journeys. Start with a genuinely empty file,
    // use normal equip/contract actions and reopen the same file after each run.
    int _portEpisode;
    void PortStoryAudit(){
        _dawnRoute=true;
        string path=Path.Combine(_auditRoot,"voyages-"+Guid.NewGuid().ToString("N")+".json");
        _portMeasure=true;
        void Reopen(){
            _portStore?.Release();_portStore=new PortStorage(path);_portStore.Acquire();_port=_portStore.Load();
            WildAssert(_port.Valid()&&_portStore.status=="","profile reloaded without fallback");
        }
        Reopen();
        WildAssert(_port.runs==0&&_port.lights==0&&_port.banners==0&&_port.Seals==0,"story begins with no progress");
        // Each landing below is already on the chosen hero's itinerary.
        var plan=new (int seed,int hero,Relic wear,int sail)[]{
            (81741,0,Relic.None,0),    (29017,0,Relic.Mold,0),
            (55309,2,Relic.Compass,1), (58124,1,Relic.Clasp,4),
            (20710,1,Relic.Bell,8),    (66303,0,Relic.Flask,10),
            (38991,0,Relic.Lantern,5), (81741,1,Relic.Mold,12)
        };
        try{
            Menu();
            foreach(var step in plan){
                _portEpisode++;role=step.hero;_portMeasureSeed=step.seed;
                Debug.Log($"HARBOR_LEAVE n={_portEpisode} seed={step.seed} hero={step.hero} wear={step.wear} sail={step.sail}");
                OpenPort(1);
                if(step.wear!=Relic.None){
                    WildAssert(PortHas(_port.lights,step.wear),"already owns requested relic");
                    if(_port.Equipped(role)!=step.wear){PortSelect(step.wear);PortAction();}
                }
                if(step.sail!=0){
                    int order=PortFamily(step.sail);
                    WildAssert(PortHas(_port.Letters,(Relic)order),"letter earned on a previous voyage");
                    PortPage(4);_portSailing=order;PortPlanShore(PortGold(step.sail));PortAction();
                    WildAssert(_port.order==order,"passage signed at home");
                }
                ClosePort();
                WildAssert(_port.Equipped(role)==step.wear&&_port.Valid(),"depart with actual saved inventory");
                WildMeasure(role,true,role==1);
                Reopen();
                var last=_port.log[0];
                WildAssert(_port.runs==_portEpisode&&last.hero==step.hero&&last.gear==(int)step.wear&&
                    last.delivery==step.sail&&_port.order==0&&PortWoven==Max(0,_portEpisode-2),"ledger, mail and cargo persisted");
                if(step.wear!=Relic.None)WildAssert(PortHas(_port.letters[step.hero],step.wear),"completed equipped challenge");
                WildAssert(PortFinished==(_portEpisode==8),"ending only after six voyages with a delivery");
                Debug.Log($"HARBOR_STORY n={_portEpisode} seed={step.seed} hero={step.hero} gear={(int)step.wear} sail={step.sail} seconds={last.seconds} sites={last.sites} procs={last.uses} lights={PortCount(_port.lights)} letters={PortCount(_port.Letters)} seals={_port.Seals} cloth={PortWoven} wins={_port.wins}");
            }
            WildAssert(_port.Letters==PortAll&&_port.Seals==7&&_port.log.Count==8&&PortCount(_port.banners)==6,"six unique replies, seventh seal, six skins");
            OpenPort(4);_portSailing=6;PortOpenDawn();PortWearPatchwork();
            _portHint="";WildShot("story-finished");ClosePort();
            Reopen();
            WildAssert(_port.patchwork&&_port.farCloth==58&&_port.wins==8,"mixed shores, quilt and wins reloaded");
            OpenPort(3);WildShot("story-archive");ClosePort();
            Debug.Log("HARBOR_STORY_PASS");
        }finally{_portStore.Release();_portMeasure=false;_portEpisode=0;}
    }
    void PortRouteEnd(){
        var t=wh.port;
        int expected=Max(1,_portEpisode);
        WildAssert(_port.runs==expected&&_port.wins==expected&&_port.log[0].gear==(int)t.held&&_port.log[0].hero==t.hero,"one real route stored");
        var entry=_port.log[0];
        WildAssert(entry.measured&&entry.uses==t.procs&&entry.impact==t.impact&&
            (t.picked<0||entry.special==PortPickKey(t.picked)),"recorded actual effect of carried relic");
        Debug.Log($"PORT_EFFECT seed={_portMeasureSeed} hero={role} held={t.held} count={entry.uses} value={entry.impact:F2} special={entry.special}");
        Debug.Log($"PORT_SKILLS basic={uses[0]} skill={uses[1]} ultra={uses[2]} ultraDamage={amount[2]} roll={uses[3]} energy={PortEchoPower} lock={PortEchoCooldown}");
        WildAssert(_port.Valid()&&entry.picks.Length==got.Count&&entry.route.Length==wild.history.clears.Count&&
            entry.route.Any(k=>(k&64)!=0)&&entry.route.Any(k=>(k&64)==0),"complete two-day route and personal cards");
        if(_portDeliveryTest)WildAssert(entry.delivery==1&&_port.trim==1,"delivery during normal walking and fighting");
        if(_portEpisode==0&&SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
            OpenPort(3);WildShot("study-ledger");PortStudyAction();WildShot("study-day1");_portDay=1;WildShot("study-day2");
            PortStudyAction();WildShot("study-next");ClosePort();
        }
        Debug.Log($"PORT_ROUTE hero={role} held={t.held} t={wild.elapsed:F1} hp={h.hp:F0} procs={t.procs} flags={t.facts} earned={t.Lights} mastery={t.Mastered} sites={_port.log[0].sites} damage={_port.log[0].damage}");
    }
    void PortRestartAudit(string previous){
        string dir=File.ReadAllText(Path.Combine(previous,"session.txt")).Trim();
        if(!dir.StartsWith("test-",StringComparison.Ordinal)||!Guid.TryParseExact(dir.Substring(5),"N",out _))
            throw new InvalidDataException("Not a dedicated test profile");
        _port=new PortStorage(Path.Combine(previous,dir,"progress.json")).Load();
        _portStore=new PortStorage(null);
        WildAssert(_port.lights==1&&_port.runs==1&&_port.wins==0&&_port.log.Count==1&&
            !_port.log[0].won&&_port.log[0].lights==1,"loss loaded in another process");
        WildAssert(_port.Equipped(0)==Relic.Mold&&_port.Equipped(1)==Relic.None,"one loadout persisted");
        role=0;StartRun(false,true);
        WildAssert(wh.port.held==Relic.Mold&&wh.port.procs==0&&wh.level==1&&wh.pots==3&&
            got.Count==0&&h.hp==h.max&&wh.taken==0&&wild.done==0,"fresh expedition with prior loss reward");
        PortTestMold();
        role=1;StartRun(false,true);
        WildAssert(wh.port.held==Relic.None&&!PortCanFlip(-1)&&_port.runs==1,"other hero starts empty");
        Debug.Log("HARBOR_RESTART_PASS");
    }
    bool _harborWire;
    void PortWirePrepare(){
        if(!Connected||_party.Stage!=Party.Waiting||_port.lights!=0)return;
        // Batch tests use a fresh profile in each process and no disk save.
        Relic own=MySeat==0?Relic.Lantern:MySeat==1?Relic.Mold:Relic.Clasp;
        _port.lights=PortBit(own);
        _port.Wear(_party.Players[MySeat].Kind,own);
    }
    bool PortWireItems(){
        Debug.Log($"HARBOR_WIRE seat={MySeat} local={wh.port.held} bow={_fighters[1].Gear.Row(0).id}");
        return _fighters[0].wh.port.held==Relic.Lantern&&_fighters[1].wh.port.held==Relic.Mold&&
            _fighters[2].wh.port.held==Relic.Clasp&&_fighters[1].wh.port.Has(PortFact.Flipped)&&
            !_fighters[0].wh.port.Has(PortFact.Flipped)&&_fighters[1].Art("be12")&&_fighters[1].Gear.mold;
    }
    bool PortWireResult(){
        PortObserve(true,true);
        int expected=PortBit(wh.port.held)|PortBit(Relic.Mold);
        if(_port.runs!=1||_port.wins!=1||_port.lights!=expected||_port.log[0].hero!=role||
            _port.log[0].gear!=(int)wh.port.held||_port.log[0].party!=3||
            !_port.log[0].measured||MySeat==1&&_port.log[0].impact!=10){
            Debug.Log($"HARBOR_WIRE_FAIL {MySeat} expected={expected} got={_port.lights} runs={_port.runs}");
            return false;
        }
        Debug.Log($"HARBOR_WIRE_PASS seat={MySeat} ownLights={_port.lights} ownRuns={_port.runs}");
        return true;
    }
    void PortPartyAudit(){
        var before=_port;var store=_portStore;_portStore=new PortStorage(null);_port=PortBook.Fresh();
        _port.lights=1;_port.gear[0]=1;
        CoopOpen();_link=CoopLink.JourneyHost();
        var party=_party=new Party(this);party.SetExpedition(true);
        for(int i=0;i<3;i++)party.Occupy(i,true);
        party.Players[0].keepsake=Relic.Mold;party.Players[1].keepsake=Relic.Flask;party.Players[2].keepsake=Relic.Bell;
        party.Begin();
        WildAssert(_fighters[0].wh.port.held==Relic.Mold&&_fighters[1].wh.port.held==Relic.Flask&&
            _fighters[2].wh.port.held==Relic.Bell,"three independent loadouts");
        PortTestMold();
        WildAssert(!_fighters[1].Gear.mold&&_fighters[1].Gear.cash==100&&wh.port.impact==10,"private shop discount");
        var guest=_fighters[1];guest.h.hp=10;WildCommand(1,2,V.zero);
        h.p=Isles[12].p;WildCommand(0,1,V.zero);
        WildAssert(_fighters.All(c=>c.wh.port.Has(PortFact.Tower)),"tower shared while present");
        guest.wh.port.facts|=PortFact.Shrine;
        PortObserve();WildAssert(_port.lights==1&&guest._port==null,"host never inherits guest unlock");
        using(var bytes=new MemoryStream()){
            guest.wh.port.impact=11.25f;
            party.Write(new BinaryWriter(bytes));bytes.Position=0;
            int len=(int)bytes.Length;
            guest.wh.port.held=Relic.None;
            guest.wh.port.impact=0;
            party.Read(new BinaryReader(bytes));
            WildAssert(guest.wh.port.impact==11.25f&&wh.port.impact==10&&Art("e11"),"replay actual effect and shop choice");
            WildAssert(bytes.Position==bytes.Length&&len<CoopLink.MaxFrame&&guest.wh.port.held==Relic.Flask&&guest.wh.port.until>wild.elapsed,"read full team snapshot");
            Debug.Log("PORT_FRAME "+len);
        }
        party.Occupy(1,false);party.Occupy(1,true);
        WildAssert(_fighters[1].wh.port.held==Relic.None&&_fighters[1].wh.port.facts==0&&_fighters[1].wh.source==-1&&_fighters[1].Gear.Installed==0,"replacement has no previous progress or item");
        TeamEnd(false);PortObserve(true,false);
        WildAssert(_port.runs==1&&_port.log[0].party==3,"team result exactly once");
        party.Occupy(1,false);party.Occupy(1,true);
        WildAssert(!_fighters[1].wh.port.sailed,"post-result join not credited");
        party.Regroup();
        WildAssert(!InTrial&&wild==null&&wh==null,"lobby cleanup");
        CoopLeave("",true);_port=before;_portStore=store;
    }
    void PortMatrix(){
        var pairs=new System.Collections.Generic.HashSet<string>();
        for(int seed=1;seed<=4096;seed++){
            int[] list=PortPairs(seed);
            if(PortShrines.Any(i=>i==list[i]||list[list[i]]!=i))throw new Exception("pair "+seed);
            pairs.Add(string.Join(",",PortShrines.Select(i=>list[i])));
        }
        WildAssert(pairs.Count==15,"all 15 perfect matchings across 4096 seeds");
        for(int i=1;i<=21;i++){
            int id=PortRewardIndex(i);
            if(id<0||catalog[id].type!=(i<=15?"双重":"传奇"))throw new Exception("recipe "+i);
        }
        WildAssert(true,"all 21 codex recipes matched to live catalog");
    }
    // Replay the same eight-way inputs used both by the route proof and a
    // keyboard player. Test the approach on each side of the forge ramp.
    void PortWalkProof(){
        V to=Isles[11].p;
        int valid=0,tries=0;
        foreach(float x in new[]{-79.53563f,-79.67772f,-80.3f,-81.45f})
        foreach(float z in new[]{16.17887f,16.35f,16.03f,15.77f,17.12f})
        foreach(float step in new[]{.078f,.126f,.14209f,.163f}){
            var plan=new WTrail();
            V at=WildBound(new V(x,0,z)),origin=at;
            int blocked=0;
            for(int i=0;i<320&&at.x< -71.3f&&at.z<24;i++){
                WFollow(plan,to,at);
                V d=WildApproach(at,plan.aim);
                V keys=new(Abs(d.x)>.38f?Sign(d.x):0,0,Abs(d.z)>.38f?Sign(d.z):0);
                V moved=WildBound(at+keys.normalized*step);
                blocked=(moved-at).sqrMagnitude<.0000001f?blocked+1:0;
                if(blocked>4||i==319){
                    Debug.Log($"PORT_RAIL origin={origin} step={step} at={at:F4} aim={plan.aim} input={keys} steer={d} advanced={moved:F4}");
                    break;
                }
                at=moved;
            }
            tries++;
            if(at.x>=-71.3f||at.z>=24)valid++;
        }
        Debug.Log($"PORT_RAMP passed={valid} cases={tries}");
        WildAssert(valid==tries,"WASD exits forge ramp without pushing into rail");
    }
    void PortAudit(){
        string folder=Path.Combine(_auditRoot,"test-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        PortStorageAudit(folder);
        _portStore=new PortStorage(Path.Combine(folder,"progress.json"));
        _port=_portStore.Load();
        bool draw=SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null;
        var previous=RenderTexture.active;
        var target=draw?RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32):null;
        cam.targetTexture=target;
        try{
            void Click(float x,float y){UIClick(x,y);}
            void ShotPort(string file){if(draw)WildShot(file);}
            void Start(int kind,Relic key){
                role=kind;
                if(!_port.Wear(role,key))throw new InvalidOperationException("unearned "+key);
                StartRun(false,true);
                WildAssert(wh.port.held==key&&wh.port.facts==0&&wh.port.procs==0&&got.Count==0,"fresh "+key+" hero="+role);
            }
            void PickCard(int index=0){
                WildCommand(0,(wh.port.back?14:4)+index,V.zero);PortObserve();
            }
            Unit Go(int site){
                h.p=Isles[site].p-Z*5;h.d=Z;h.act=0;h.iframe=3;wild.sweep=0;
                for(int n=0;n<38;n++)Sim(1/60f);
                return mob.Find(u=>u.wildSite==site&&u.wildLead);
            }
            void ClearSite(int site,bool collect=true){
                var e=Go(site);
                if(e==null)throw new InvalidOperationException("no lead "+site);
                e.wait=0;Hit(e,CeilToInt(e.hp),0,h.p,0);
                for(int k=0;k<5&&mode==Mode.Fight;k++)Sim(1/60f);
                if(wild.drops[site]==V.zero)throw new InvalidOperationException("no drop "+site);
                h.p=wild.drops[site];
                if(collect)WildCommand(0,1,V.zero);
                PortObserve();
            }
            void Supply(int id){
                h.p=Isles[id].p;
                WildCommand(0,1,V.zero);if(wh.source==WildBody)WildCommand(0,3,V.zero);PortObserve();
            }
            void FinishNight(){
                var e=mob.Find(u=>u.wildLead&&u.wildSite>=32);
                e.wait=0;Direct(e,0,20,0);
                Hit(e,CeilToInt(e.hp),0,h.p,0);
                for(int k=0;k<7&&mode==Mode.Fight;k++)Sim(1/60f);
                PortObserve();
            }
            bool AllOwned()=>_port.lights==PortAll;
            UnityEngine.Random.InitState(81741);
            role=0;Menu();ShotPort("00-title");
            WildAssert(_port.Valid()&&_port.lights==0&&!_port.Wear(0,Relic.Mold),"new player locked");
            if(draw){
                ClickMenu(MenuEntry.Harbor);
                WildAssert(_portOpen&&_portSelected==Relic.Mold,"open port from title");
                ShotPort("01-arrival");
                Click(PortPanel+221,PortTop+615);
                WildAssert(_port.guide==1&&_port.Equipped(0)==Relic.None,"track without free gear");
                Click(PortRight-128,cy+390);
                WildAssert(mode==Mode.Roster&&!_portOpen,"to roster");
                StageRoster();ShotPort("02-roster");
                Click(W-RosterLeft-137,cy+374);
            }else Start(0,Relic.None);
            WildAssert(wild!=null&&wh.source==-1&&_options.Count==0&&Gear.cash==DB.start&&!PortCanFlip(-1),"new player baseline");
            V heroAtPost=new(-85.1502f,0,26.67755f),prize=new(-85.89363f,0,25.61096f);
            WildAssert(PathBlocked41(heroAtPost,prize)&&WildPickupClear(heroAtPost,prize),"can reach around a forge post when sight is clear");
            WildAssert(!WildPickupClear(new V(-92,0,2),new V(-92,0,16)),"solid gorge still blocks pickups");
            WildAssert(!WildPickupClear(new V(5.72f,0,-211),new V(6.96f,0,-211)),"pier railing still blocks short pickups");
            PortWalkProof();
            PickCard();ShotPort("03-pier");
            wildPage=1;ShotPort("04-guide");
            WildAssert(PortNextSite()==1,"nearest camp on first contract");
            if(draw){
                float height=Min(924,Min(H-111,(W-466)*.8f));
                float left=cx-(height*1.25f+328+66)*.5f;
                Click(left+height*1.25f+212,cy-height*.5f+668);
                WildAssert(wildClick==7&&Dist(wildPoint,Isles[1].p)<1,"guide button pins correct camp");
                WildCommand(0,WildInput(),wildPoint);
            }
            wildPage=0;
            ClearSite(1,false);
            WildAssert(_port.lights==0&&!WildTaken(1),"no unlock on kill alone");
            WildCommand(0,1,V.zero);PortObserve();ShotPort("05-earned");
            WildAssert(_port.lights==1&&_port.unread==1&&_port.guide==0&&WildTaken(1),"claim and autosave");
            PortObserve();WildCommand(0,1,V.zero);PortObserve();
            WildAssert(_port.lights==1&&_portStore.Load().lights==1,"idempotent claim");
            h.iframe=0;Hurt(5000,h.p-Z);Sim(.02f);PortObserve(true,false);
            WildAssert(mode==Mode.Lost&&_port.runs==1&&_port.wins==0&&_port.log[0].lights==1,"loss retained once");
            ShotPort("06-loss");
            WildAssert(PortNextChoice(out bool send)==Relic.Mold&&!send&&_port.Equipped(0)==Relic.None,"offer without auto-equip");
            if(draw)Click(cx+126,cy+161);else PortAcceptNext();
            WildAssert(_port.Equipped(0)==Relic.Mold&&_portStore.Load().Equipped(0)==Relic.Mold&&
                wh.port.held==Relic.None&&!PortAcceptNext(),"quick equip applies once to the next run");
            ShotPort("06-chosen");
            if(draw){
                Click(cx+261,cy+163);WildAssert(_portOpen&&_port.unread==0,"report to port");
                ShotPort("07-gift");Click(PortPanel+221,PortTop+615);
                WildAssert(_port.Equipped(0)==Relic.None,"may decline on return");
                Click(PortPanel+221,PortTop+615);
                WildAssert(_port.Equipped(0)==Relic.Mold,"wear from loss");
            }
            Menu();_port=_portStore.Load();
            WildAssert(_port.Equipped(0)==Relic.Mold&&_port.Equipped(1)==Relic.None&&_port.runs==1,"load from disk, hero isolation");
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-harborSaveAndQuit")>=0){
                File.WriteAllText(Path.Combine(_auditRoot,"session.txt"),Path.GetFileName(folder));
                Debug.Log("HARBOR_QUIT loss, mold earned, selected for blade");
                return;
            }
            Start(0,Relic.Mold);
            DawnPage(0);DawnBrowse(Token("e11"),1,0);
            ShotPort("08-mold-price");wildPage=0;
            PortTestMold();
            WildCommand(0,4,V.zero);
            WildAssert(got.Count==0&&!wh.port.back&&Art("e11"),"no stale draft on landing");
            DawnPage(0);DawnBrowse(Token("e12"),1,0);ShotPort("09-mold-spent");wildPage=0;
            ClearSite(13);
            WildAssert(hammerCount==0&&WildTaken(13)&&_port.letters[0]==1&&!_port.Wear(1,Relic.Lantern),"discount and forge supply earn mold letter");
            Supply(2);Supply(2);WildAssert(_port.lights==1,"same church not enough");
            Supply(14);WildAssert(PortHas(_port.lights,Relic.Flask),"two churches");
            Supply(12);WildAssert(!PortHas(_port.lights,Relic.Compass),"tower alone not enough");
            ClearSite(24);PickCard();
            WildAssert(PortHas(_port.lights,Relic.Compass),"shrine plus tower");
            ClearSite(17);WildAssert(!PortHas(_port.lights,Relic.Clasp),"elite without opening");
            var captain=Go(3);WildExpose(captain);Direct(captain,0,10,0);PortObserve();
            WildAssert(PortHas(_port.lights,Relic.Clasp),"opening plus elite");
            WildNight(false);FinishNight();
            WildAssert(wild.phase==2&&PortHas(_port.lights,Relic.Bell),"first vigil and strike");
            WildNight(false);FinishNight();WildNight(true);FinishNight();
            WildAssert(mode==Mode.Won&&AllOwned()&&_port.wins==1&&_port.runs==2,"victory all contracts");
            ShotPort("10-victory");
            WildAssert(PortNextChoice(out send)==Relic.Mold&&send,"offer passage after first letter");
            if(draw)Click(cx+126,cy+161);else PortAcceptNext();
            WildAssert(_portStore.Load().order==1&&_port.Equipped(0)==Relic.Mold&&!PortAcceptNext(),"quick order keeps equipped item");
            ShotPort("10-signed");
            _port.want=1;PortSailingAction();
            WildAssert(_port.order==0&&_port.want==1&&!PortAcceptNext(),"respect other active plan");
            _port.want=0;PortSave();
            Menu();ShotPort("11-home");OpenPort();ShotPort("12-harbor");
            PortPage(1);PortSelect(Relic.Compass);ShotPort("13-relics");
            PortPage(2);ShotPort("14-codex");
            PortAction();WildAssert(_port.want==1&&_port.guide==0,"track dual");
            PortPage(3);ShotPort("15-journal");
            PortStudyAction();ShotPort("15-replay");
            var report=_port.log[0];
            WildAssert(report.measured&&report.uses==1&&report.impact==10&&_portStore.Load().log[0].impact==10,"saved 10 C mold effect after restart");
            var oldKit=new DawnKit(report.hero);
            WildAssert(report.dawn!=null&&report.dawn.Restore(report.hero,oldKit)&&oldKit.active.Contains("e11")&&report.dawn.paid==30&&report.dawn.cash+report.dawn.paid==report.dawn.earn+DB.start,"journal retains exact discounted equipment");
            WildAssert(_portDetailed&&report.route.Length>=4&&report.picks.Length==got.Count&&report.target>0,
                "report offers a build-derived next goal");
            PortStudyAction();
            WildAssert(_portTab==2&&_portRecipe==report.target&&_port.want==1,"study suggests without replacing tracked card");
            ClosePort();
            for(int kind=1;kind<3;kind++){
                Start(kind,Relic.Mold);PortTestMold();
                DawnPage(0);DawnBrowse(Token(kind==1?"be12":"he11"),1,0);ShotPort("16-special-"+kind);wildPage=0;
            }
            Start(0,Relic.Compass);PickCard();
            wildPage=1;ShotPort("17-tides");wildPage=0;
            ClearSite(4);var original=_options.ToArray();
            int pair=PortPair(4);
            WildAssert(pair!=4&&PortPair(pair)==4&&PortCanFlip(4),"reciprocal current");
            WildCommand(0,8,V.zero);var offered=_options.ToArray();
            WildAssert(wh.port.back&&offered.Length==3&&offered.All(i=>catalog[i].owner==WildSchool(pair)),"other school only");
            ShotPort("18-borrow");
            WildCommand(0,3,V.zero);WildCommand(0,1,V.zero);
            WildAssert(!wh.port.back&&_options.SequenceEqual(original),"cancel retains original");
            WildCommand(0,8,V.zero);WildAssert(_options.SequenceEqual(offered),"borrow preview stable");
            PickCard();
            WildAssert(WildTaken(4)&&!WildTaken(pair)&&!PortCanFlip(pair)&&godCount==1,"single use own drop only");
            WildAssert(!PortHas(_port.Letters,Relic.Compass),"no compass letter for borrowing alone");
            var gotCore=catalog[got.Last()];
            var combo=catalog.First(r=>r.type=="双重"&&(PortInside(r.needs,gotCore.id)||PortInside(r.also,gotCore.id)));
            var ids=PortInside(combo.needs,gotCore.id)?combo.also:combo.needs;
            var other=ids.Split('/').First(id=>Allowed(catalog[IndexOfReward(id)]));
            WildAssert(Grant(IndexOfReward(other)),"another compatible school");
            wh.port.Claim(WildFirst,false,true,Grant(IndexOfReward(combo.id)));
            PortObserve();
            WildAssert(PortHas(_port.letters[0],Relic.Compass),"borrow plus a dual in one voyage");
            Start(0,Relic.None);PickCard();
            _port.want=1;
            ClearSite(24);ShotPort("19-tracked-card");
            int pos=_options.FindIndex(n=>catalog[n].id=="F01");
            WildAssert(pos>=0&&PortCardHint(_options[pos])=="目标前置","correct core hint");
            PickCard(pos);
            WildAssert(PortNextSite()==4&&Grant(IndexOfReward("G02")),"other prerequisite suggested");
            WildAssert(PortCardHint(IndexOfReward("W03"))=="会占用所需主位"&&PortCardHint(IndexOfReward("L03"))=="目标前置","slot warning");
            ClearSite(11);ShotPort("20-warning");WildCancel();
            WildAssert(Grant(IndexOfReward("L03"))&&Grant(IndexOfReward("D01")),"dual prerequisites");
            PortObserve();WildAssert(_port.want==0&&(_port.duos&1)!=0,"dual discovered");
            WildAssert(Grant(IndexOfReward("F07"))&&Grant(IndexOfReward("F10")),"legend prerequisites");
            PortObserve();WildAssert(_port.legends==2,"legend discovered");
            Start(1,Relic.Flask);PickCard();
            var dummy=Go(1);dummy.hp=dummy.max=100000;
            h.hp=h.max*.2f;WildCommand(0,2,V.zero);
            WildAssert(Abs(h.hp-h.max*.5f)<.01f&&wh.pots==2,"flask first half");
            Direct(dummy,0,10,0);WildAssert(wh.port.procs==0,"basic cannot cash flask");
            ShotPort("21-flask");Direct(dummy,1,10,0);Direct(dummy,1,10,0);
            WildAssert(Abs(h.hp-h.max*.8f)<.01f&&wh.port.procs==1,"one payout on multi-hit");
            WildAssert(Abs(wh.port.impact-h.max*PortSip)<.01f,"secondary heal counted, initial sip excluded");
            wh.drink=0;h.hp=1;WildCommand(0,2,V.zero);wild.elapsed+=PortSipWindow;
            Direct(dummy,1,10,0);WildAssert(wh.port.procs==1,"expired flask");
            wh.drink=0;h.hp=1;WildCommand(0,2,V.zero);Direct(dummy,1,10,0);PortObserve();
            WildAssert(PortHas(_port.letters[1],Relic.Flask)&&_port.letters[0]==3,"two sips and separate mastery");
            Start(0,Relic.Clasp);PickCard();
            var lead=Go(1);WildExpose(lead);cd[1]=0;Direct(lead,0,5,0);
            cd[1]=7;Direct(lead,0,5,0);Direct(lead,0,5,0);
            WildAssert(Abs(cd[1]-3)<.001f&&wh.port.procs==1,"clasp once not spent while ready");
            lead=Go(3);WildExpose(lead);cd[1]=2;Direct(lead,0,5,0);PortObserve();
            WildAssert(cd[1]==0&&PortHas(_port.letters[0],Relic.Clasp),"clasp floor and different sites");
            WildAssert(Abs(wh.port.impact-6)<.01f,"clasp only counts actual seconds saved");
            Start(2,Relic.Bell);PickCard();
            dummy=Go(1);h.iframe=.90f;h.dash=0;h.dodgeCueArmed=true;
            Hurt(20,h.p-Z);WildAssert(wh.port.until==0,"spawn iframe not a roll");
            void Roll(){
                h.dash=.1f;h.iframe=.19f;PlayDash();Hurt(7,h.p-Z);
            }
            Roll();float spirit0=spirit;
            Direct(dummy,0,5,0);Direct(dummy,0,5,0);
            WildAssert(wh.port.procs==1&&Abs(spirit-spirit0-PortEchoPower)<.01f,"one echo per roll");
            Roll();WildAssert(wh.port.until==0,"bell cooldown");
            WildNight(false);wild.elapsed+=PortEchoCooldown+1;boss.wait=0;Roll();Direct(boss,0,5,0);PortObserve();
            WildAssert(PortHas(_port.letters[2],Relic.Bell),"night echo mastery");
            float measured=wh.port.impact;
            spirit=99;wh.port.until=wild.elapsed+1;PortStrike(boss,0);
            WildAssert(spirit==100&&Abs(wh.port.impact-measured-1)<.01f,"echo clamps to one remaining charge point");
            Start(0,Relic.Lantern);PickCard();WildNight(false);h.hp=h.max*.5f;
            h.p=Isles[wild.guard].p;PortReturnLight();V origin=h.p;
            PortTick();WildAssert(wh.port.procs==0,"standing on own light does nothing");
            h.p+=X*3.5f;PortTick();ShotPort("22-lantern");
            h.p=origin;PortTick();PortTick();PortObserve();
            WildAssert(Abs(h.hp-h.max*.68f)<.01f&&wh.port.procs==1&&PortHas(_port.letters[0],Relic.Lantern),"leave and return once");
            measured=wh.port.impact;
            PortReturnLight();h.hp=h.max-1;h.p+=X*3.5f;PortTick();h.p=origin;PortTick();
            WildAssert(h.hp==h.max&&Abs(wh.port.impact-measured-1)<.01f,"no overheal in lantern ledger");
            PortReturnLight();h.hp=0;PortTick();WildAssert(wh.port.until==0&&h.hp==0,"no self-revive");
            Menu();
            WildAssert(_port.Letters==PortAll&&_port.Seals==6&&_portStore.Load().Letters==PortAll,"six letters earned across heroes");
            WildAssert(_portStore.Load().log[0].route.Length==report.route.Length&&_portStore.Load().log[0].target==report.target,
                "route and suggestion restored");
            WildAssert(_port.letters[0]==43&&_port.letters[1]==4&&_port.letters[2]==16,"switching heroes never duplicates a seal");
            PortPartyAudit();
            PortMatrix();
            StartRun();WildAssert(wh==null&&wild==null&&_port.runs==2,"legacy trial isolated");Menu();
            Menu();OpenPort(4);
            _portSailing=1;_portDistant=false;
            ShotPort("27-ship");
            if(draw)Click(PortPanel+222,PortTop+606);else PortAction();
            WildAssert(_port.order==1&&_portStore.Load().order==1,"signed the first passage");
            ClosePort();
            Start(0,Relic.Mold);PortTestMold();
            WildAssert(PortNextSite()==1&&!PortCargo&&!PortDeliver(),"no delivery before loading");
            OpenPort(1);PortSelect(Relic.Compass);PortAction();
            WildAssert(_port.Equipped(0)==Relic.Mold&&wh.port.held==Relic.Mold&&WildModal,"field journal locks item");
            wh.port.held=Relic.None;
            WildAssert(PortCarried==Relic.None&&_port.Equipped(0)==Relic.Mold,"field displays real loadout, home selection retained");
            wh.port.held=Relic.Mold;
            PortPage(4);PortAction();WildAssert(_port.order==1,"field journal locks passage");
            ClosePort();PortGuideToggle();
            WildAssert(PortNextSite()<0&&PortQuestHint()==""&&_portStore.Load().quiet,"quiet voyage turns recommendations off");
            PortGuideToggle();
            ClearSite(1);
            WildAssert(PortCargo&&PortNextSite()==2&&PortDestination()<0,"camp reward lights the boat");
            wildPage=1;ShotPort("28-cargo");wildPage=0;
            Supply(2);
            WildAssert(PortCargo&&PortDestination()==0&&_port.banners==0,"F rest never spends a lantern");
            _portToast="";ShotPort("29-shore");
            h.hp=0;WildAssert(!PortDeliver(),"downed delivery blocked");h.hp=h.max;
            wildPage=1;WildAssert(!PortDeliver(),"delivery blocked under map");wildPage=0;
            var randomBefore=UnityEngine.Random.state;
            WildAssert(PortDeliver()&&!PortDeliver()&&_port.banners==1&&_port.trim==1&&_port.order==0,"only one shore and first sail mounted");
            WildAssert(randomBefore.Equals(UnityEngine.Random.state),"delivery leaves combat RNG unchanged");
            ShotPort("30-return");
            h.iframe=0;Hurt(5000,h.p-Z);Sim(.02f);
            WildAssert(_port.runs==3&&_port.log[0].delivery==1&&_portStore.Load().banners==1,"delivery preserved after defeat");
            ShotPort("31-delivered");
            Menu();OpenPort(4);_portSailing=1;
            if(draw)Click(PortLeft+PortSpan-110,PortTop+24);else PortOpenDawn();
            WildAssert(_portDawn&&PortWoven==1&&PortCloth(1)==1&&!PortFinished,"early story from route book");
            ShotPort("37-unfinished");
            PortWearPatchwork();WildAssert(!_port.patchwork,"incomplete sail cannot be mounted");
            _portPiece=3;PortStitchAction();
            WildAssert(!_portDawn&&_portSailing==3&&_port.order==0,"inspect missing route without acceptance");
            _portSailing=1;PortPlanShore(true);PortAction();ClosePort();
            Start(0,Relic.Clasp);PickCard();
            ShotPort("32-red-sails");
            ClearSite(1);
            WildAssert(PortNextSite()==13&&PortCargo,"far route remembered");
            h.p=Isles[13].p;
            WildAssert(!PortFarReady&&!PortDeliver(),"far shore requires personal reward");
            ClearSite(13);PickCard();h.p=Isles[13].p;
            WildAssert(PortFarReady&&PortDestination()==1&&PortDeliver()&&_port.banners==3&&_port.trim==1,"far shore new pattern keeps old choice");
            Menu();OpenPort(4);_portSailing=1;PortPlanShore(true);PortWearSail(2);
            WildAssert(_portStore.Load().trim==2,"equipped second sail");
            ShotPort("33-twin");ClosePort();
            Start(2,Relic.Flask);PickCard();
            _portToast="";ShotPort("34-gold-sails");
            OpenPort(4);PortWearSail(1);
            WildAssert(_port.trim==2,"sail locked on the island");ClosePort();
            Menu();
            for(int order=1;order<=6;order++){
                var route=Ferries[order-1];
                WildAssert(!Facility(route.load)&&Facility(route.near)&&!Facility(route.far)&&route.load!=route.far,
                    "passage has two different valid landings "+order);
                for(int branch=0;branch<=1;branch++){
                    _port.order=order;_port.planFar=branch==1;
                    Start(order%3,Relic.None);PickCard();
                    var t=wh.port;
                    t.Claim(route.load,false,true,false);PortObserve();
                    int goal=route.Site(branch==1);
                    h.p=Isles[goal].p;
                    if(branch==1)t.Claim(goal,false,true,false);
                    int sea=wild.phase;wild.phase=1;WildAssert(!PortDeliver(),"no mooring during the night");wild.phase=sea;
                    WildAssert(PortDeliver()&&t.delivery==PortSkin(order,branch==1)&&_port.Valid(),"landing "+t.delivery);
                    if(order==6&&branch==0){
                        WildAssert(t.newSail&&PortFinished&&_port.banners!=4095,"finale available before all twelve skins");
                        h.iframe=0;Hurt(5000,h.p-Z);Sim(.02f);
                        WildAssert(PortShowEnding&&_portStore.Load().banners==_port.banners,"ending survives same-run loss");
                        ShotPort("38-finale-result");
                        OpenPort();WildAssert(_portDawn&&_portPiece==6,"ending at debrief");
                        ShotPort("39-last-piece");ClosePort();
                    }else WildAssert(!t.newSail,"single ending trigger "+t.delivery);
                    Menu();
                }
            }
            WildAssert(_port.banners==4095&&_portStore.Load().banners==4095,"all twelve sails persisted");
            OpenPort(4);_portSailing=6;PortPlanShore(true);PortWearSail(12);ShotPort("35-fleet");ClosePort();
            Start(1,Relic.Compass);PickCard();ShotPort("36-beacon");Menu();
            OpenPort();
            if(draw)Click(PortLeft+PortSpan-322,cy+277);else PortOpenDawn();
            WildAssert(_portDawn&&_port.farCloth==0,"harbor reopens first completed design");
            if(draw){
                Click(PortLeft+PortSpan*.25f,cy+241);
                Click(PortPanel+221,PortTop+519);
            }else {_portPiece=2;PortStitchAction();}
            WildAssert(_portPiece==2&&PortCloth(2)==4&&_portStore.Load().farCloth==2,"reweave one cloth without losing others");
            _portPiece=4;PortStitchAction();_portPiece=6;PortStitchAction();
            if(draw)Click(PortPanel+221,PortTop+599);else PortWearPatchwork();
            WildAssert(_portStore.Load().patchwork&&_port.farCloth==42&&_port.trim==12,"equip quilt without forgetting previous sail");
            _portPiece=1;_portHint="";ShotPort("40-sunrise");
            if(draw)Click(PortLeft+65,cy+389);else PortCloseDawn();
            WildAssert(!_portDawn&&_portOpen,"close finale to previous harbor tab");ClosePort();
            Start(1,Relic.Compass);PickCard();_portToast="";ShotPort("41-quilted-boats");
            OpenPort(4);PortOpenDawn();_portPiece=3;PortWearPatchwork();PortStitchAction();
            WildAssert(_port.patchwork&&_port.farCloth==42,"quilt immutable while at sea");
            ClosePort();Menu();OpenPort(4);PortOpenDawn();PortWearPatchwork();
            WildAssert(!_port.patchwork&&_port.trim==12,"remove quilt restores previous trim");
            _port.trim=0;PortWearPatchwork();ClosePort();
            Start(0,Relic.None);PickCard();ShotPort("42-quilt-only");
            WildAssert(_port.patchwork&&_port.trim==0&&_port.Valid(),"quilt works over plain canvas");Menu();
            OpenPort(4);PortWearSail(4);
            WildAssert(!_port.patchwork&&_port.trim==4&&_port.farCloth==42,"ordinary sail keeps stored pattern");ClosePort();
            var before=_port;
            _portStore=new PortStorage(null);_port=PortBook.Fresh();_port.lights=PortAll;
            for(int i=0;i<3;i++){_port.letters[i]=PortAll;_port.gear[i]=6-i;}
            _port.legends=63;_port.duos=32767;
            for(int i=0;i<13;i++)_port.Add(new PortEntry{hero=i%3,party=i%2==0?1:3,phase=i%6,won=i%3!=1,gear=i%6+1,damage=42000+i*501,sites=8+i,seconds=1500+i,duos=7,legends=1});
            WildAssert(_port.Seals==18&&_port.log.Count==8&&_port.Valid(),"bounded ledger and end state");
            OpenPort();PortSelect(Relic.Lantern);ShotPort("23-all-lit");PortPage(1);ShotPort("24-case");
            PortPage(2);_portRecipe=16;ShotPort("25-legends");PortPage(3);ShotPort("26-log");ClosePort();
            _port=before;
            Debug.Log("HARBOR_PASS profiles / real claims / six relics / UI / team / recipes");
        }finally{
            cam.targetTexture=null;RenderTexture.active=previous;
            if(target!=null)RenderTexture.ReleaseTemporary(target);
        }
    }
}
