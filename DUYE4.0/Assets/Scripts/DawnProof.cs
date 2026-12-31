using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Only reached by the existing, isolated -batchmode -mistbellAudit runner.
public partial class Ash
{
    void DawnProof(){
        UnityEngine.Random.InitState(1132);role=0;Menu();StartRun(false,true);wild.seed=FindLot("q1","n","awl","q11");
        WildAssert(wh.source==-1&&Gear.cash==100&&Art("q0")&&Art("e1")&&Art("r1")&&Art("d0"),"landing: four default moves, no forced draft, 100 C");
        foreach(var n in new[]{"JadeLand","JadeSet","CoinPay","WaveRend","WaveBack","ForgeOpen","MarketOpen","SteelCatch","SkyCut"})
            WildAssert(clips.ContainsKey(n)&&clips[n].samples>0,"clip "+n);
        WildShot("01-wharf");
        Debug.Log("DAWN_MERCHANT "+DawnNear()+" "+DawnSite(0)+" "+WildPrompt());
        WildAssert(DawnNear()==0,"spawn can shop immediately");
        DawnPage(0);WildShot("02-stall");
        var temp=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        var savedTarget=cam.targetTexture;var active=RenderTexture.active;cam.targetTexture=temp;
        try{
            void Press(float x,float y){
                UIClick(cx-680+x,cy-409+y);int command=WildInput();if(command!=0)WildCommand(0,command,wildPoint);
                cam.Render();
            }
            _stallAuditTime=100;
        void ShopTap(float x,float y)=>Press(x-40,y-16);
        WildAssert(AtStall&&_dawnSelected==Token("q1").code,"dedicated merchant at landing");
        void On(string id){var pt=MerchAt(Array.IndexOf(_stockView,Token(id)));ShopTap(pt.x,pt.y);}
        On("q11");
        WildAssert(_dawnSelected==Token("q11").code&&Gear.cash==100,"inspect sword-wave exclusive without purchase");
        On("q1");
        WildAssert(_dawnSelected==Token("q1").code,"select sword wave");
        ShopTap(1244,760);
        WildAssert(Art("q1")&&Gear.cash==10&&Gear.pack[Token("q0").code]==1,"shop click buys and equips");
        WildAssert(_stallOrder!=null&&!_stallOrder.pending&&_stallOrder.equipped,"confirmed equipped receipt");
        _stallAuditTime+=.34f;WildShot("02b-pay");
        ShopTap(1244,760);WildAssert(Gear.paid==90&&Gear.cash==10,"double-click suppressed");
        _stallAuditTime+=.39f;WildShot("02c-delivered");
        _stallAuditTime+=.93f;
        On("n");WildShot("03-common");
        WildAssert(_dawnSelected==Token("n").code,"common gemstone");
        On("awl");WildShot("04-slot");
        WildAssert(_dawnSelected==Token("awl").code,"slot tool details");
        On("n");ShopTap(754,701);WildShot("05-compat");
        WildAssert(_dawnRow==1&&_dawnSelected==Token("n").code,"select universal target");
        ShopTap(1345,54);_stallAuditTime=-1;
        WildAssert(wildPage==0,"close panel");
        }finally{cam.targetTexture=savedTarget;RenderTexture.active=active;RenderTexture.ReleaseTemporary(temp);}
        void Action(DawnOp op,int a,int b=0)=>WildCommand(0,DawnRequest(op,a,b),V.zero);
        int extra=Token("n").code;
        DawnCredit(9,60);DawnCredit(9,60);
        WildAssert(Gear.cash==70,"one boss reward only");
        int request=DawnRequest(DawnOp.Buy,extra,0);
        WildCommand(0,request,V.zero);WildCommand(0,request,V.zero);
        WildAssert(Gear.cash==30&&Gear.socket[0]==extra&&Gem(0,'n')==1,"replayed purchase cannot duplicate");
        Action(DawnOp.Buy,extra,0);WildAssert(Gear.cash==30,"sold stays sold");
        Action(DawnOp.Remove,0,extra);Action(DawnOp.Equip,extra,4);
        WildAssert(!Gear.lit[4]&&Gem(1,'n')==0&&Gear.socket[4]==extra,"quantity slots into storm but inactive");
        DawnPage(-1);_dawnRow=1;_dawnInspect=4;WildShot("06-inactive");wildPage=0;
        Action(DawnOp.Toss,extra,5);
        WildAssert(Gear.socket[4]==0&&wild.stones.Count==1&&DawnNearest()==null,"actual throw before landing");
        for(int i=0;i<67;i++)Sim(1f/120);
        WildShot("07-jade");
        var item=DawnNearest();WildAssert(item!=null&&_dawnObjects.ContainsKey(item.serial),"ground mesh exists and reachable");
        Action(DawnOp.Pick,item.serial,item.serial>>8);Action(DawnOp.Pick,item.serial,item.serial>>8);
        WildAssert(Gear.pack[extra]==1&&wild.stones.Count==0,"pickup exact object once");
        Action(DawnOp.Equip,extra,0);
        Action(DawnOp.Unlock,0,1);WildAssert(Gear.open[0]==1&&Gear.cash==30,"no borrowing for slot");
        DawnCredit(19,100);Action(DawnOp.Store,Token("awl").code);Action(DawnOp.Unlock,0,1);Action(DawnOp.Unlock,0,1);
        WildAssert(Gear.open[0]==2&&Gear.open[1]==1&&Gear.cash==95,"one row paid once");
        Action(DawnOp.Buy,Token("q11").code);
        WildAssert(Art("q11")&&Gear.cash==65,"rend socket");
        Action(DawnOp.Equip,Token("q0").code);
        WildAssert(!Gear.lit[0]&&!Gear.lit[1]&&!Art("q11")&&Gear.open[0]==2,"swap preserves locked gems as dormant");
        Action(DawnOp.Equip,Token("q1").code);
        WildAssert(Gem(0,'n')==1&&Art("q11"),"swap back relights both");
        WildXP(200);DawnPage(-1);DawnTab(2);WildShot("08-body");
        int before=Gear.cash;Action(DawnOp.Body,1);Action(DawnOp.Body,1);
        WildAssert(wh.spent==1&&Gear.cash==before&&S("ATK")==116,"one earned body point, free, level and body stats combine");
        DawnTab(1);_dawnRow=0;WildShot("09-pack");wildPage=0;
        // Use the same authority movement and projectiles as an expedition, with a stationary target.
        focus=h.p=Isles[1].p-Z*5;h.d=Z;h.iframe=0;noticeT=0;
        while(mob.Count>0)WildRemove(mob[0]);
        var dummy=Spawn(3,h.p+Z*4.65f);dummy.wait=0;dummy.hp=dummy.max=10000;dummy.rig.root.gameObject.SetActive(true);
        _queuedTwinManual=true;_queuedTwinPoint=dummy.p;mouseAim=false;
        BeginBasic();for(int j=0;j<51;j++){timer+=1f/120;Player(1f/120);Blades(1f/120);}
        WildShot("10-waves");
        WildAssert(shots.Count==2&&dummy.hp<10000&&dummy.state.rendEnd>timer,"two physical waves and wound");
        for(int j=0;j<381;j++){timer+=1f/120;Player(1f/120);Blades(1f/120);TickStatus(dummy,1f/120);}
        WildAssert(shots.Count==0&&dummy.state.rendEnd==0&&spirit==3,"wound expires and no duplicate charge");
        int priorRuns=_port.runs;
        Finish(false);Menu();OpenPort(3);PortStudyAction();
        WildAssert(_port.runs==priorRuns+1&&_port.log[0].dawn!=null,"personal expedition build archived");
        WildShot("11-replay");
        var trialTexture=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        var original=cam.targetTexture;var previous=RenderTexture.active;cam.targetTexture=trialTexture;
        try{
            UIClick(PortPanel+222,PortTop+395);cam.Render();
            WildAssert(_dawnSchool&&_dawnRehearsal&&Gear.Installed==2&&Art("q1")&&Art("q11")&&wh.spent==1&&S("ATK")==116,"rehearse from exact journal loadout");
            WildShot("12-rehearsal");
            DawnCompareNext();DawnLeaveStudy();cam.Render();
            WildAssert(_portOpen&&_portDetailed&&_portTab==3&&_portRecord==0&&_sampleKit==null,"leave comparison returns to the same journal detail");
            ClosePort();Menu();WildAssert(_port.runs==priorRuns+1&&!_dawnSchool,"rehearsal creates no voyage or progress");
            OpenRoster();StageRoster();WildShot("13-roster");
            UIClick(W-RosterLeft-DetailsWidth+84,cy+376);cam.Render();
            WildAssert(_dawnSchool&&Gear.Installed==13,"roster button enters workshop");
            DawnLeaveStudy();cam.Render();
            WildAssert(mode==Mode.Roster&&h==null&&wild==null&&!oldTrial,"leave trial room back to the expedition roster");
            Menu();mode=Mode.Help;WildShot("14-help");cam.Render();
            UIClick(W*.258f-45,cy+285);cam.Render();WildAssert(_dawnSchool&&_port.runs==priorRuns+1,"manual button enters workshop");
            DawnPage(0);DawnBrowse(Token("q2"),0,0);
            UIClick(cx+506,cy+320);int request2=WildInput();WildCommand(0,request2,V.zero);
            WildAssert(Art("q2")&&Gear.cash==0&&!Gear.lit[0],"free core changes only in trial");
            wildPage=0;Menu();
        }finally{cam.targetTexture=original;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(trialTexture);}
        role=0;StartRun(false,true);wild.seed=FindLot("q2","q21","n");DawnCredit(9,60);
        Action(DawnOp.Store,Token("q2").code);
        Action(DawnOp.Store,Token("q21").code);
        Action(DawnOp.Store,Token("n").code);
        foreach(string id in new[]{"q2","q21","n"})Action(DawnOp.Toss,Token(id).code);
        WildAssert(wild.stones.Count==3,"scroll, signature and universal in flight");
        for(int i=0;i<31;i++)Sim(1/120f);WildShot("15-flight");
        for(int i=0;i<103;i++)Sim(1/120f);WildShot("16-ground");
        foreach(var gem in wild.stones)WildAssert(_dawnObjects.ContainsKey(gem.serial),"mesh on ground "+Token(gem.item).id);
        wildPage=1;WildShot("18-drops-atlas");
        WildAssert(_dawnGroups==1&&_dawnCount[0]==3,"three close ground items share one map badge");
        var badge=_dawnAt[0];pendingClick=mode;clickPosition=new Vector2(badge.x*sc,Screen.height-badge.y*sc);WildShot("19-drops-hover");
        WildAssert(wildClick==7&&Dist(wildPoint,wild.stones[0].at)<.1f,"map badge clicks exact loot location");
        wildPage=0;wildClick=0;
        var first=DawnNearest();DawnCycle();var secondPick=DawnNearest();
        WildAssert(DawnNearbyStones()==3&&first!=secondPick,"cycle overlapping drops");
        Action(DawnOp.Pick,secondPick.serial,secondPick.serial>>8);DawnPage(-1);
        WildAssert(_dawnSelected==secondPick.item&&wild.stones.Count==2,"specific pickup selected when opening pack");
        wildPage=0;int credited=Gear.cash;DawnCredit(3,DB.elite);DawnCredit(3,DB.elite);
        wild.raids|=1u<<3;DawnCredit(3,DB.raid);DawnCredit(3,DB.raid);
        WildAssert(Gear.cash==credited+DB.elite+DB.raid,"second day raid bounty separate from prior elite, no repeat");
        WildAssert(DawnAtlasHit(DawnMapBadge(0))==0,"clickable market badge");
        wildPage=1;WildShot("17-merchants");wildPage=0;
        // A saved arrangement is a list for the next expedition. Never grant gear or slots.
        Menu();DawnStudy(0);DawnPage(0);
        var planView=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        original=cam.targetTexture;previous=RenderTexture.active;cam.targetTexture=planView;
        try{
            void PickUI(float x,float y){UIClick(cx-720+x,cy-425+y);int cmd=WildInput();if(cmd!=0)WildCommand(0,cmd,wildPoint);}
            PickUI(_dawnSchool?1160:1024,35);WildShot("20-plan");
            WildAssert(_dawnTab==4&&_dawnStyleIndex==0,"open matching sample plan");
            PickUI(1070,671);WildShot("21-saved");
            WildAssert(_dawnSavedPlan!=null&&DawnSame(Gear,_dawnSavedPlan),"save unique hero plan");
            _dawnPlanHero=-1;Menu();StartRun(false,true);wild.seed=FindLot("n");DawnPage(0);WildShot("22-road-list");DawnPage(-1);
            WildAssert(_dawnSavedPlan!=null&&DawnDesired(Token("q11"))&&DawnDesired(Token("n"))&&Gear.cash==100&&Gear.Installed==0,"read list without carrying items");
            PickUI(_dawnSchool?1160:1024,35);WildShot("23-cost");
            PickUI(388,282);WildAssert(_dawnTab==0&&_dawnSelected==Token("n").code,"click missing gem to preview in actual shop");
            Menu();DawnStudy(1);DawnPage(0);WildAssert(_dawnSavedPlan==null,"second hero does not get first plan");
            Menu();DawnStudy(0);DawnPreset(0,2);DawnPage(0);PickUI(_dawnSchool?1160:1024,35);
            PickUI(1222,732);WildAssert(_dawnSchool&&!WildModal&&Art("q1")&&Gem(0,'n')==2&&Art("q11"),"try saved kit in workshop");
            DawnPage(0);PickUI(_dawnSchool?1160:1024,35);PickUI(760,123);PickUI(760,123);PickUI(1280,669);
            WildAssert(_dawnConfirm==2&&DawnSame(Gear,_dawnSavedPlan),"first press cannot overwrite prior list");
            PickUI(1280,669);_dawnPlanHero=-1;DawnLoadPlan();
            WildAssert(_dawnSavedPlan.Row(0).id=="q2","confirmed replacement saved");
        }finally{cam.targetTexture=original;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(planView);}
        Menu();Debug.Log("DAWN_RENDER_PASS");
    }
}
