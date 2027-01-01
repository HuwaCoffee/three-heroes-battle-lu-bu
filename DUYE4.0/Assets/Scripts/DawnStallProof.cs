using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

// Deterministic pointer and clock are set only by the headless Unity audits.
// Transactions are delivered via the production UI and voyage input envelope.
public partial class Ash
{
    XY? _stallAuditPointer;
    void StallProofCursor(){
        var a=mp;
        WBegin();
        WFace(a,a+new XY(1,26),a+new XY(9,18),a+new XY(23,17),Ink(0x271307));
        WEdge(a+new XY(6,11),a+new XY(15,28),8,Ink(0x271307));
        WFace(a+new XY(2,4),a+new XY(3,21),a+new XY(9,16),a+new XY(18,15),StallIvory);
        WEdge(a+new XY(7,12),a+new XY(15,27),4,StallIvory);
        GL.End();
    }
    int FindLot(params string[] want){
        for(int trial=7;trial<120000;trial++){
            var shelf=Deal(trial,0,0,0,role);if(SingleShelf)TailorSolo(shelf);
            bool ok=true;
            foreach(var id in want)if(Array.IndexOf(shelf,Token(id))<0){ok=false;break;}
            if(ok)return trial;
        }
        throw new Exception("test fixture not found "+string.Join("/",want));
    }
    void StockSample(){
        int enough=0,tailored=0;int[] supply=new int[28];
        int two=0,three=0;var spots=new int[8];var seen=new HashSet<string>();var roles=new HashSet<string>();
        var rows=new System.Text.StringBuilder("tier,stalls,core,exclusive,common,chisels,hammers,white,moon,ember\n");
        for(int grade=0;grade<4;grade++){
            int count=0,core=0,extra=0,tool=0,hammer=0;var ranks=new int[4];
            for(int seed=1;seed<=1750;seed++){
                if(grade==0){
                    uint mask=TradingPosts(seed);
                    int n=0;
                    for(int k=0;k<MarketRoads.Length;k++){
                        if(!HasWildBit(mask,MarketRoads[k]))continue;
                        n++;spots[k]++;
                        for(int j=0;j<k;j++)if(HasWildBit(mask,MarketRoads[j])&&Dist(Isles[MarketRoads[j]].p,Isles[MarketRoads[k]].p)<100)
                            throw new Exception("posts too close");
                    }
                    if(n==2)two++;else if(n==3)three++;else throw new Exception("route count "+n);
                    int available=0;
                    void Visit(int place,int period,int tier){
                        if(Array.IndexOf(Deal(seed,period,place,tier,0),Token("awl"))>=0)available+=DB.stock.chiselCount[tier];
                    }
                    Visit(0,0,0);Visit(0,2,2);Visit(32,2,2);Visit(33,4,3);
                    foreach(int siteId in MarketRoads)if(HasWildBit(mask,siteId)){
                        Visit(siteId,0,siteId==9||siteId==19||siteId==20?2:1);
                        Visit(siteId,2,2);
                    }
                    supply[available]++;
                    if(available>=12)enough++;
                }
                int site=grade==0?0:grade==1?13:grade==2?32:33;
                var baseline=Deal(seed,grade,site,grade,0);string cross="";
                for(int hero=0;hero<3;hero++){
                    var lots=Deal(seed,grade,site,grade,hero);
                    if(lots.Length!=6)throw new Exception("stock size");
                    var solo=(DawnItem[])lots.Clone();TailorSolo(solo);
                    for(int i=0;i<6;i++){
                        if(NeedsPartner(solo[i])||(!NeedsPartner(lots[i])&&solo[i]!=lots[i])||Array.IndexOf(solo,solo[i])!=i||
                            solo[i].kind!=lots[i].kind||solo[i].hero!=lots[i].hero||solo[i].Archived)throw new Exception("solo stock");
                        if(solo[i]!=lots[i])tailored++;
                    }
                    count++;int cheap=0,forms=0;
                    for(int i=0;i<6;i++){
                        var a=lots[i];var b=baseline[i];
                        if(a.Archived||a.price<=0||a.hero>=0&&a.hero!=hero||Array.IndexOf(lots,a)!=i)throw new Exception("invalid offer "+a.id);
                        if(a.kind!=b.kind||a.hero<0&&a!=b)throw new Exception("gift stock drift");
                        if(a.Core){core++;forms++;if(grade==0)cross+=a.id+"/";}else if(a.Tool){if(a.id=="awl")tool++;else hammer++;}
                        else if(a.Universal)ranks[a.rank]++;else extra++;
                        if(a.price<=100)cheap++;
                        seen.Add(a.id);
                    }
                    if(grade==0&&(forms!=1||cheap<4))throw new Exception("poor start");
                }
                if(grade==0)roles.Add(cross);
            }
            int common=ranks[1]+ranks[2]+ranks[3];
            string data=$"{grade},{count},{core},{extra},{common},{tool},{hammer},{ranks[1]},{ranks[2]},{ranks[3]}";
            rows.AppendLine(data);Debug.Log("LOT_STATS "+data);
        }
        File.WriteAllText(Path.Combine(_auditRoot,"stock.csv"),rows.ToString());
        WildAssert(two>0&&three>0&&Array.TrueForAll(spots,k=>k>0),$"random posts in 1750 worlds: two={two} three={three}  "+string.Join(",",spots));
        WildAssert(tailored>0,"solo offers mapped "+tailored+" in 21000 pairs of team and single shelves");
        Debug.Log("CHISEL_COUNTS full route >=12 "+enough+" of 1750 by count="+string.Join(",",supply));
        int possible=1;
        for(int role=0;role<3;role++){
            int choices=0;
            foreach(var a in DB.items)if(a.hero==role&&a.Core&&!a.Archived&&a.price>0&&a.price<=DB.start)choices++;
            possible*=choices;
        }
        WildAssert(roles.Count==possible,$"independent starting core combinations {roles.Count}/{possible}");
        foreach(var a in DB.items)if(!a.Archived&&a.price>0&&!seen.Contains(a.id))throw new Exception("unreachable "+a.id);
        WildAssert(seen.Count>100,"all sellable items reached "+seen.Count);
    }
    void StallProof(){
        UnityEngine.Random.InitState(1132);role=0;Menu();StartRun(false,true);
        var saved=cam.targetTexture;var active=RenderTexture.active;
        var target=RenderTexture.GetTemporary(cam.pixelWidth,cam.pixelHeight,24,RenderTextureFormat.ARGB32);
        float t=15;
        void Check(bool good,string name)=>WildAssert(good,"stall "+name);
        void Go(int site){
            _stallAuditTime=t;DawnPage(site);t+=.88f;_stallAuditTime=t;_stallAuditPointer=new XY(359,413);cam.Render();
        }
        void Advance(float seconds){t+=seconds;_stallAuditTime=t;cam.Render();}
        int ClickAt(float x,float y,bool deliver=true){
            _stallAuditPointer=new XY(x,y);UIClick(cx-720+x,cy-425+y);var request=WildInput();
            if(deliver&&request!=0)WildCommand(0,request,wildPoint);
            cam.Render();return request;
        }
        XY Spot(string id){int k=Array.IndexOf(_stockView,Token(id));if(k<0)throw new Exception("missing "+id);return MerchAt(k);}
        void Select(string id){var p=Spot(id);ClickAt(p.x,p.y);}
        void Act(DawnOp op,int a,int b=0)=>WildCommand(0,DawnRequest(op,a,b),wildPoint);
        try{
            cam.targetTexture=target;cam.Render();StockSample();
            int picked=FindLot("q1","awl","mallet","d");
            wild.seed=picked;Debug.Log("STALL_SEED "+picked);
            Go(0);
            Check(AtStall&&Gear.cash==100&&Art("q0")&&Art("d0"),"enter without draft");
            WildShot("01-entry");CheckTable(6,"01b-table");
            var first=(DawnItem[])_stockView.Clone();
            var old=DawnRemember();old.slots[0]="q3";old.slots[1]="q31";old.slots[6]="s";old.slots[15]="d1";old.slots[16]="d13";
            var kit=new DawnKit(0);
            Check(old.Restore(0,kit)&&DawnUpdateLegacyKit(kit)&&kit.Row(0).id=="q0"&&kit.Row(3).id=="d0"&&kit.socket[4]==0&&old.slots[6]=="s","archived IDs converted in a copy");
            string before=JsonUtility.ToJson(old);
            string fixture=Path.Combine(_auditRoot,"market-plan-0.json");
            if(!_auditWorld||fixture!=DawnPreviousPlan||File.Exists(fixture))throw new InvalidOperationException("Isolated audit folder required");
            File.WriteAllText(fixture,before);_dawnPlanHero=-1;DawnLoadPlan();
            Check(_dawnSavedPlan?.Row(0).id=="q0"&&_dawnSavedPlan.Row(3).id=="d0","legacy favourite");
            DawnSavePlan(Gear);Check(File.ReadAllText(fixture)==before&&File.Exists(DawnPlanFile),"separate save");
            _dawnNewsEnd=0;_stallAuditPointer=Spot("mallet");WildShot("02-hover");
            Check(_stallHover?.id=="mallet"&&_dawnSelected==Token("q1").code&&Gear.cash==100,"hover is not an order");
            Select("awl");WildShot("03-locked");
            int cmd=ClickAt(1261,756,false);ClickAt(1261,756);
            Check(cmd!=0&&Gear.cash==100&&_stallOrder.pending&&Gear.open[0]==1,"no spend before host");
            WildCommand(0,cmd,wildPoint);WildCommand(0,cmd,wildPoint);Advance(.01f);
            Check(Chisels==1&&Gear.cash==65&&!_stallOrder.pending&&Gear.open[0]==1,"one chisel, no free hole");
            Advance(.28f);WildShot("04-payment");Advance(.65f);WildShot("05-receipt");
            ClickAt(1253,762);Check(Gear.cash==65&&Chisels==1,"no double charge");
            ClickAt(1339,41);Go(0);
            for(int k=0;k<6;k++)if(first[k]!=_stockView[k])throw new Exception("reroll");
            Check(StallSold(Token("awl")),"sold persists on reopen");CheckTable(5,null);
            Select("q1");Check(ClickAt(1253,762)==0&&Gear.cash==65,"insufficient money");
            Act(DawnOp.Store,Token("q2").code);Check(Gear.paid==35,"reject unlisted goods");
            Act(DawnOp.Toss,Token("awl").code);Act(DawnOp.Equip,Token("awl").code);
            Check(wild.stones.Count==0&&Gear.Installed==0&&Chisels==1,"bound tool");
            DawnCredit(9,60);DawnCredit(19,100);cam.Render();Select("d");ClickAt(1253,762);Advance(1.15f);
            Check(Gear.socket[0]==Token("d").code&&Abs(DawnDamage(0)-1.12f)<.0001f,"buy with auto equip");
            Select("mallet");ClickAt(1253,762);Advance(1.1f);Check(Embers==1&&Gear.cash==145,"ember tool");
            Select("q1");ClickAt(1253,762);Advance(.96f);Check(Art("q1")&&Gear.cash==55&&Gear.pack[Token("q0").code]==1,"buy core");
            _stallAuditPointer=null;WildShot("06-sold");CheckTable(2,"06b-table");ClickAt(1212,43);
            Check(!AtStall&&_dawnTab==1,"P pack");
            _stallAuditPointer=null;WildShot("07-pack");
            var oldPlan=_dawnSavedPlan;var damage=Token("d");var bladePlan=new DawnKit(role);
            bladePlan.cores[0]=Token("q1").code;bladePlan.socket[0]=damage.Next.Next.code;bladePlan.Rebuild();
            _dawnSavedPlan=bladePlan;
            Check(DawnDesired(Token("mallet"))&&!DawnDesired(damage.Next.Next),"hammer marked for owned source");
            SatchelPage(4);_stallAuditPointer=null;WildShot("07-planned");
            ClickAt(392,274);Check(_dawnTab==1&&_pouchPreview==2&&_pouchBefore==damage.code&&Embers==1,"select planned stone previews temper");
            _dawnSavedPlan=oldPlan;DawnPage(-1);
            CheckSmithUI(target);
            wildPage=0;
            var site=Array.Find(MarketRoads,i=>Posted(i));
            WildShot("08-play");wildPage=1;WildShot("09-map");wildPage=0;
            Check(DawnAtlasHit(DawnMapBadge(site))==site,"unvisited post visible");
            int stale=DawnRequest(DawnOp.Store,Token("d").code);int cash=Gear.cash;
            wild.phase=2;WildCommand(0,stale,wildPoint);Check(Gear.cash==cash,"old stock request expires");
            h.p=DawnSite(0)-Z*2.85f;Go(0);Check(AtStall&&DawnNear()==0&&Array.Exists(_stockView,a=>Array.IndexOf(first,a)<0)&&Array.TrueForAll(_stockView,a=>!StallSold(a)),"new day new wares");
            WildShot("10-dawn");CheckTable(6,null);
            var spike=Token("awl");
            if(!DawnStock(0,spike,role)){
                do wild.seed++;while(!DawnStock(0,spike,role));
                Go(0);
            }
            DawnCredit(20,100);int pocket=Gear.cash,inventory=Chisels;Select("awl");
            Check(UnitsLeft(0,spike)==2,"second day chisel stock");WildShot("10a-stock");
            int firstOrder=ClickAt(1253,762);Advance(.12f);
            Check(ClickAt(1253,762)==0,"double click during delivery blocked");
            WildCommand(0,firstOrder,wildPoint);Advance(1);
            Check(_stallOrder!=null&&!_stallOrder.pending&&_stallOrder.arrived&&Chisels==inventory+1&&UnitsLeft(0,spike)==1&&!StallSold(spike)&&Gear.cash==pocket-spike.price,"one unit paid, receipt and late replay");
            Go(0);Select("awl");Check(UnitsLeft(0,spike)==1,"reopen partial stock");CheckTable(6,null);
            ClickAt(1253,762);Advance(1);ClickAt(1253,762);Advance(1);
            Check(UnitsLeft(0,spike)==0&&StallSold(spike)&&Chisels==inventory+2&&Gear.cash==pocket-2*spike.price,"no third unit in double stock");CheckTable(5,null);
            wild.phase=4;wild.drops[33]=h.p;
            while(!DawnStock(33,spike,role))wild.seed++;
            h.p=DawnSite(33)-Z*2.85f;Go(33);Check(AtStall&&DawnNear()==33,"at actual final post");DawnCredit(33,100);pocket=Gear.cash;Check(UnitsLeft(33,spike)==3,"final chisel stock");
            for(int n=0;n<3;n++){
                Select("awl");ClickAt(1253,762);Advance(1.1f);
                Check(UnitsLeft(33,spike)==2-n&&Chisels==inventory+3+n&&Gear.cash==pocket-(n+1)*spike.price,"final stock unit "+(n+1));
            }
            Menu();DawnTrain(0);
            var companion=_fighters[1];var wanted=Token("bq2");
            WildCommand(1,companion.DawnRequest(DawnOp.Want,wanted.code,0),wildPoint);
            Go(0);ClickAt(658,47);
            Check(StallTeam&&DawnSubject==companion&&_dawnSelected==wanted.code,"partner requested a move");
            Select("awl");Check(ClickAt(1230,759)==0&&Chisels==0,"no shared tools");
            Select("bq2");WildShot("11-request");
            ClickAt(1240,759);Advance(1);
            Check(Gear.pack[wanted.code]==1&&Gear.cash==100-wanted.price&&companion.Gear.cash==100&&Art("q0"),"partner order");
            ClickAt(475,47);Check(StallSold(Token("q1")),"no recipient reroll");CheckTable(5,null);
            ClickAt(1213,43);Check(_dawnSelected==wanted.code,"select gift in bag");_stallAuditPointer=null;
            WildShot("12-gift");DropGiftInAudit();
            Check(wild.stones.Count==1&&wild.stones[0].item==wanted.code&&Gear.pack[wanted.code]==0,"drop via bag");
            for(int f=0;f<43;f++){CoopInput(default);DrillStep();clock+=1/60f;}
            var drop=wild.stones[0];companion.h.p=drop.at;WildShot("13-ground");
            WildCommand(1,companion.DawnRequest(DawnOp.Pick,drop.serial,drop.serial>>8),wildPoint);
            Check(companion.Gear.pack[wanted.code]==1&&companion.Gear.wish==0&&wild.stones.Count==0,"partner receives and wish clears");
            Go(0);Select("n");ClickAt(1153,702);
            Check(Gear.wish==Token("n").code&&Gear.cash==30,"request without paying");
            ClickAt(1153,702);Check(Gear.wish==0,"cancel wish");
            CoopLeave("",true);Menu();
            Debug.Log("STALL_CHECK_PASS "+cam.pixelWidth+"x"+cam.pixelHeight);
        }finally{
            _stallAuditPointer=null;_stallAuditTime=-1;
            cam.targetTexture=saved;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);
        }
    }
    // Two independent 100 C landings. The recording uses ordinary seeded
    // stock and pointer events. No injected gifts, balance or free sockets.
    IEnumerator StallShow(){
        UnityEngine.Random.InitState(1132);role=0;Menu();
        const int fps=30,first=645,total=1245;
        int w=Screen.width,ht=Screen.height;
        bool keyframes=Array.IndexOf(Environment.GetCommandLineArgs(),"-quickShow")>=0;
        var saved=cam.targetTexture;var active=RenderTexture.active;
        var target=RenderTexture.GetTemporary(w,ht,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,Max(1,QualitySettings.antiAliasing));
        var tex=new Texture2D(w,ht,TextureFormat.RGB24,false);
        using var track=new StreamWriter(Path.Combine(_auditRoot,"cues.tsv"));
        bool silent=muted;
        cam.targetTexture=target;muted=false;
        _filmCue=(name,pitch,gain,pan)=>track.WriteLine(FormattableString.Invariant($"{_filmFrame}\t{name}\t{pitch:F4}\t{gain:F4}\t{pan:F4}"));
        var routeA=new (int f,XY p)[]{
            (0,new XY(338,442)),(79,new XY(338,442)),(103,MerchAt(4)),(127,MerchAt(4)),
            (148,new XY(1225,759)),(181,new XY(1225,759)),(196,MerchAt(5)),(227,MerchAt(5)),
            (242,new XY(1234,756)),(273,new XY(1234,756)),(286,new XY(1220,42)),(301,new XY(1220,42)),
            (325,new XY(74,650)),(339,new XY(74,650)),(375,new XY(551,272)),(400,new XY(551,272)),(410,new XY(622,294)),
            (435,new XY(1161,38)),(448,new XY(1161,38)),(468,MerchAt(3)),(481,MerchAt(3)),
            (495,new XY(751,703)),(504,new XY(751,703)),(531,new XY(1232,758)),(552,new XY(1232,758)),
            (571,new XY(1215,41)),(581,new XY(1215,41)),(610,new XY(835,329)),(646,new XY(835,329))
        };
        var routeB=new (int f,XY p)[]{
            (0,new XY(323,391)),(78,new XY(323,391)),(92,MerchAt(3)),(116,MerchAt(3)),
            (133,new XY(754,703)),(142,new XY(754,703)),(163,new XY(1231,756)),(190,new XY(1231,756)),
            (208,MerchAt(5)),(233,MerchAt(5)),(247,new XY(1235,756)),(270,new XY(1235,756)),
            (292,new XY(1219,43)),(309,new XY(1219,43)),(342,new XY(74,650)),(357,new XY(74,650)),
            (391,new XY(405,272)),(419,new XY(405,272)),(439,new XY(574,363)),(464,new XY(1331,35)),
            (478,new XY(1331,35)),(612,new XY(1331,35))
        };
        var clickA=new[]{112,153,218,246,289,335,439,476,498,538,573};
        var clickB=new[]{109,135,166,217,252,295,348,465,480};
        try{
            for(_filmFrame=0;_filmFrame<total;_filmFrame++){
                bool forge=_filmFrame>=first;
                int f=_filmFrame-(forge?first:0),end=forge?total-first:first;
                if(f==0){
                    if(forge)Menu();
                    role=0;StartRun(false,true);wild.seed=forge?430:28;wild.pairs=PortPairs(wild.seed);
                    WildView(1);h.rig.Pose(h,timer);DrawFX(.016f);
                    WildAssert(Gear.cash==100&&Gear.Installed==0,"show starts with exact personal budget");
                }
                clock+=1f/fps;
                _stallAuditTime=20f+_filmFrame/(float)fps;
                if(f<60||forge&&f>480){
                    for(int j=0;j<4;j++){
                        int key=forge&&f==494&&j==0?CombatInput.Skill:0;
                        ApplyCombat(new CombatInput{point=h.p+Z*8,keys=key,pressed=key});Sim(1/120f);
                    }
                    WildView(1f/fps);h.rig.Pose(h,timer);DrawFX(1f/fps);
                }
                if(f==60)DawnPage(DawnNear());
                if(wildPage==4){
                    var path=forge?routeB:routeA;
                    int k=1;while(path[k].f<f)k++;
                    var last=path[k-1];var next=path[k];
                    XY p=XY.Lerp(last.p,next.p,SmoothStep(0,1,(float)(f-last.f)/(next.f-last.f)));
                    _stallAuditPointer=p;
                    int grab=forge?348:335,drop=forge?413:392;
                    _proofHeld=f>=grab&&f<drop;
                    if(f==drop){
                        _proofRelease=true;cam.Render();_proofRelease=false;
                        int command=WildInput();WildAssert(command!=0,"release directly uses tool");
                        WildCommand(0,command,wildPoint);
                    }
                    if(Array.IndexOf(forge?clickB:clickA,f)>=0){
                        UIClick(cx-720+p.x,cy-425+p.y);
                        int request=WildInput();if(request!=0)WildCommand(0,request,wildPoint);
                        Debug.Log($"STALL_REEL frame={_filmFrame} at={p} action={request} page={_dawnTab} gear={Gear.Installed} funds={Gear.cash}");
                    }
                }else _stallAuditPointer=null;
                if(!forge){
                    if(f==168)WildAssert(Gear.cash==65&&GemPoints(1,'c')==15,"show cooldown purchase");
                    if(f==269)WildAssert(Chisels==1&&Gear.cash==30,"show chisel paid");
                    if(f==405)WildAssert(Gear.open[1]==2&&Chisels==0,"show physical socket");
                    if(f==585)WildAssert(Gear.cash==5&&Gear.Installed==2&&GemPoints(1,'a')==20&&_dawnTab==1,"show two equipped gems");
                }else{
                    if(f==190)WildAssert(Gear.cash==50&&GemPoints(1,'a')==32,"show moon range");
                    if(f==287)WildAssert(Gear.cash==0&&Embers==1,"show hammer paid");
                    if(f==410)WildAssert(_pouchDrag==Token("mallet").code&&_pouchMoved&&_pouchPreview==0,"show direct drop");
                    if(f==453)WildAssert(Gear.cash==0&&Embers==0&&GemPoints(1,'a')==50,"show gold upgrade");
                    if(f==512)WildAssert(zone!=null&&Abs(zone.radius-special.radius*1.5f)<.001f,"show larger storm");
                }
                cam.Render();
                if(!keyframes||f%30==0||f==401||f==436){
                    RenderTexture.active=target;
                    if(f<60||f>end-15){
                        GL.PushMatrix();
                        GL.LoadPixelMatrix(0,W,H,0);
                        float intro=SmoothStep(0,1,Clamp01((60-f)/13f));
                        if(f<60){
                            Box(0,0,W,H,A(RelicInk,.6f*intro));
                            RuneLine(cx-391,cy-92,782,RelicBrass,intro);
                            ForgeText(forge?"第二趟    /    余烬锤":"第一趟    /    刻印凿",cx-450,cy-76,900,77,44,A(RelicText,intro),0,4);
                            ForgeText(forge?"100 C    ·    将风暴范围从 32% 淬炼至 50%":"100 C    ·    给剑刃风暴开孔，兼顾冷却与范围",cx-467,cy+4,934,56,24,A(RelicLight,intro),0,1.3f);
                            RuneLine(cx-391,cy+84,782,RelicBrass,intro);
                        }
                        Box(0,0,W,H,A(Color.black,1-Clamp01(Min(f,end-1-f)/14f)));
                        GL.PopMatrix();
                    }
                    tex.ReadPixels(new Rect(0,0,w,ht),0,0);tex.Apply();
                    File.WriteAllBytes(Path.Combine(_auditRoot,$"f{_filmFrame:D4}.jpg"),tex.EncodeToJPG(96));
                }
                if(f%13==12)yield return null;
            }
            Debug.Log("STALL_SHOW_PASS "+total+" frames");
        }finally{
            _proofHeld=_proofRelease=false;_filmCue=null;_stallAuditTime=-1;_stallAuditPointer=null;muted=silent;
            cam.targetTexture=saved;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);Destroy(tex);
        }
    }

    void CheckTable(int expected,string shot){
        WildView(.016f);
        int shown=0;
        var lot=Wares(0,role);
        for(int i=0;i<lot.Length;i++){
            var a=lot[i];
            bool exists=_dawnObjects.ContainsKey(TableKey(0,i,a.code));
            if(exists==StallSold(a))throw new InvalidOperationException("stale table slot "+a.id);
            if(exists)shown++;
        }
        foreach(var key in _dawnObjects.Keys)if(key>=300000&&key<300000+6*256)shown--;
        WildAssert(shown==0&&Array.FindAll(lot,a=>!StallSold(a)).Length==expected,"counter matches "+expected+" unsold wares");
        if(shot==null||SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        var close=new GameObject("Merchant closeup").AddComponent<Camera>();
        var target=RenderTexture.GetTemporary(1408,880,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var prev=RenderTexture.active;
        var tex=new Texture2D(1408,880,TextureFormat.RGB24,false);
        try{
            close.CopyFrom(cam);close.enabled=false;close.targetTexture=target;
            close.orthographic=true;close.orthographicSize=2.51f;
            close.transform.rotation=Quaternion.Euler(28,8,0);
            close.transform.position=Surface41(DawnSite(0))+Y*1.61f+X*.26f-close.transform.forward*7;
            close.Render();RenderTexture.active=target;
            tex.ReadPixels(new Rect(0,0,1408,880),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(_auditRoot,shot+".png"),tex.EncodeToPNG());
        }finally{
            close.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(target);
            DestroyImmediate(close.gameObject);DestroyImmediate(tex);
        }
    }
}
