using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // -batchmode -mistbellAudit <folder> -forgeCheck. Uses the real roster, combat
    // input, Sim, reward and rendering paths. Batch runs never read/write local kits.
    bool _forgeReview;
    void CheckCourtForge(){
        _forgeReview=true;
        UnityEngine.Random.InitState(81745);
        var mains=new HashSet<string>();var mods=new HashSet<string>();
        foreach(var plan in ForgeBuilds){
            var b=ForgeBoard.Read(plan.hero,plan.code,_forgeTuning);
            WildAssert(b!=null&&b.Code()==plan.code,"Kit "+plan.title);
        }
        for(int hero=0;hero<3;hero++){
            var b=DefaultForge(hero);
            for(int s=0;s<4;s++)foreach(var m in ForgeCards){
                if(!m.IsMain(hero,s))continue;
                b.row[s].Clear();b.row[s].Add(m.id);b.row[s].Add("");b.row[s].Add("");
                if(m.kind==1)mains.Add(m.id);
                foreach(var item in ForgeCards){
                    if(!item.Fits(m.id))continue;
                    mods.Add(item.id);
                    if(!b.Put(s,1,item.id)||b.Put(s,2,item.id)||!b.Put(s,1,""))
                        throw new System.InvalidOperationException("Invalid socket "+item.id+" / "+m.id);
                }
            }
        }
        WildAssert(mains.Count==23&&mods.Count==48,"All 23 forms and 48 socket effects reachable");
        var sword=DefaultForge(0);
        WildAssert(sword.Put(0,0,"JQ2")&&sword.row[0].Count==4&&sword.Has(0,"U04")&&
            !sword.Has(0,"JQ1A")&&!sword.Has(0,"U03")&&!sword.Put(0,1,"U03")&&!sword.Put(0,0,"RQ1"),"Swap retains compatible sockets and rejects mismatches");
        WildAssert(ForgeBoard.Read(0,"JQ,U04,U04|JE,|JR|D0",_forgeTuning)==null&&
            ForgeBoard.Read(2,"HQ,|HE,|JR|D0",_forgeTuning)==null,"Reject duplicates and cross-hero saves");
        OpenRoster(true);ChooseRole(0);StageRoster();
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
            void Click(float x,float y,string shot){
                pendingClick=mode;clickPosition=new Vector2(x*sc,(H-y)*sc);WildShot(shot);
            }
            WildShot("01-roster");
            Click(RosterLeft+536,cy+374,"01a-no-switch");
            WildAssert(!_forgeClassic&&!_forgePanel&&!_elementPanel&&!ElementEditable,"Old toggle cannot switch loadouts");
            Click(W-RosterLeft-DetailsWidth+91,cy+374,"02-open");
            WildAssert(_forgePanel&&!_elementPanel,"Choose forge on the court roster");
            WildAssert(ForgeBase.name=="斩击"&&FEdit.Special(0)=="JQ1"&&FEdit.SpecialCount==4,"Sword original and four independent special slots");
            WildShot("03-board");
            bool fps=_showFps;var meter=_frameRate;
            try{
                ShowFps(true);
                for(int sample=0;sample<144;sample++)_frameRate.Sample(1f/144);
                WildShot("46-fps-layout");
            }finally{_showFps=fps;_frameRate=meter;}
            void Hit(float x,float y,string shot){
                pendingClick=mode;clickPosition=ForgeScreenPoint(x,y);WildShot(shot);
            }
            void Confirm(string shot){
                var point=ForgeAccept(ForgeDialogRect()).center;Hit(point.x,point.y,shot);
            }
            Hit(965,82,"43-ranger");WildAssert(_forgeHero==1&&ForgeBase.name=="箭矢"&&FEdit.Special(0)=="RQ1"&&FEdit.Special(2)=="","Ranger original arrow and optional ice slot");
            Hit(1179,79,"44-dawn");WildAssert(_forgeHero==2&&ForgeBase.name=="重锤"&&FEdit.Special(1)=="HE3","Dawn original hammer and shock zone");
            Hit(716,78,"45-oni");WildAssert(_forgeHero==0&&FEdit.Has(0,"JQ1A"),"Returning to the sword keeps its sockets");
            Hit(1143,173,"10-horizontal");
            WildAssert(_forgeAcross,"Horizontal arrangement via toolbar");
            Hit(206,657,"47-original-h");WildAssert(_forgeHole==-1&&ForgeCurrentId=="JR"&&ForgeBase.name=="无敌斩","Horizontal original is independent of seal");
            Hit(453,657,"48-slot-h");WildAssert(_forgeDialog==ForgeDialog.Main&&_forgeOffers.Count==2,"Horizontal blue cell offers exactly two ultimate effects");
            ForgePanelKey(KeyCode.Escape);
            Hit(1230,173,"11-columns");WildAssert(!_forgeAcross,"Vertical arrangement via toolbar");
            Hit(205,564,"49-extra");WildAssert(_forgeHole==1&&ForgeCurrentId=="JQ1A","First yellow slot is still sword split");
            Hit(1500,880,"03a-replace");WildAssert(_forgeDialog==ForgeDialog.Equip,"Replace shows compatible effects");
            Hit(48,930,"03b-dismiss");WildAssert(_forgeDialog==ForgeDialog.None&&FEdit.Has(0,"JQ1A"),"Outside tap dismisses without equipping");
            Hit(957,173,"03c-overview");WildAssert(_forgeDialog==ForgeDialog.Quota,"Open the skill selector");
            ForgePanelKey(KeyCode.Escape);
            Hit(823,303,"04-mark-select");
            Hit(1500,880,"50-read-only");
            WildAssert(_forgeHole==-1&&ForgeCurrentId=="JR"&&_forgeDialog==ForgeDialog.Details,"Top illustration opens the original description");
            ForgePanelKey(KeyCode.Escape);
            Hit(1741,880,"51-overview");
            WildAssert(_forgeDialog==ForgeDialog.Overview&&ForgeChoiceCount==2,"Equipped overview lists blue and yellow separately");
            ForgePanelKey(KeyCode.Escape);
            Hit(823,477,"04a-main");
            WildAssert(ForgeRow[0]=="JR2"&&_forgeDialog==ForgeDialog.Main&&_forgeOffers.TrueForAll(item=>item.kind==1),"Only special modifiers appear in the blue slot");
            Confirm("05-mark");
            WildAssert(ForgeBase.name=="无敌斩"&&FEdit.Special(2)=="JR1","Switch from seal to mark keeps original ability");
            Hit(842,639,"06-add");
            WildAssert(_forgeDialog==ForgeDialog.Open&&ForgeRow.Count==2,"Opening requires confirmation");
            Confirm("07-socket");
            WildAssert(_forgeHole==2&&FEdit.row[2].Count==3&&_forgeDialog==ForgeDialog.Equip,"Free socket opens");
            Confirm("08-equipped");
            WildAssert(FEdit.Has(2,"JR1A"),"Exclusive plus general in yellow sockets");
            void Command(Rect area,string shot)=>Hit(area.center.x,area.center.y,shot);
            Command(FsPlans,"09-preset");WildAssert(_forgeDialog==ForgeDialog.Preset,"Quick builds available");
            ForgePanelKey(KeyCode.Escape);Command(FsHelp,"09a-guide");
            WildAssert(_forgeDialog==ForgeDialog.Help,"Open help from the title");ForgePanelKey(KeyCode.H);
            Command(FsReset,"09b-reset");WildAssert(_forgeDialog==ForgeDialog.Reset,"Reset still asks for confirmation");
            ForgePanelKey(KeyCode.Escape);
            var buddy=_forgeWithBuddy;
            Command(FsBuddy,"09c-buddy");WildAssert(_forgeWithBuddy!=buddy,"Toggle companion");
            Command(FsUndo,"09d-undo");WildAssert(_forgeWithBuddy==buddy,"Undo companion toggle");
            Command(FsSave,"12-apply");WildShot("13-ready");
            WildAssert(mode==Mode.Roster&&!_forgePanel,"Save and stay on roster");
            ForgeOpen();Command(FsBack,"13a-back");
            WildAssert(mode==Mode.Roster&&!_forgePanel,"Back returns to roster");
            Click(W-RosterLeft-165,cy+380,"14-start");
        }else{
            ForgeOpen();ForgeChooseSlot(2,0);ForgePut("JR1");ForgeChooseSlot(2,2,true);
            ForgePut("JR1A");ForgeClose(true);Deploy();
        }
        WildAssert(_forgeActive&&Ft(2,"JR1A")&&spirit==100&&!_elementTrial&&!_elementsActive&&wild==null&&!practice,"Free court starts independently with full energy");
        float hp=h.hp,cdBefore=cd[1]=3.25f;
        ForgeOpen();ForgeFocusHero(1);ForgePreset(2);ForgeClose(false);
        WildAssert(role==0&&h.hp==hp&&Ft(2,"JR1"),"Escape discards the whole edit");
        h.hp=h.max*.47f;spirit=77;
        ForgeOpen();ForgeFocusHero(2);ForgePreset(1);ForgeClose(true);
        WildAssert(role==2&&Abs(h.hp/h.max-.47f)<.0001f&&cd[1]==cdBefore&&spirit==77&&round==1&&mob.Count>0,"Hero change preserves fight");
        ForgeOpen();ForgeChooseSlot(1,1);WildShot("15-hammer");ForgeClose(false);
        ForgeOpen();ForgeFocusHero(1);ForgePreset(1);ForgeChooseSlot(0,2);WildShot("16-bow");ForgeClose(true);
        ForgeOpen();ForgeFocusHero(0);ForgePreset(1);ForgeChooseSlot(0,2);WildShot("17-common");ForgeClose(true);
        for(int i=0;i<80;i++)Sim(1/120f);
        ForgeShot("18-hud");
        for(int r=1;r<=4;r++){round=r;DraftGrowth();WildAssert(_dropKind==AttributePool&&_options.TrueForAll(i=>i>=catalog.Length),"Wave "+r+" uses only attributes");}
        Menu();WildAssert(!_forgeActive&&!_forgePanel&&_forgeForms.Count==0,"Exit removes free court state");
        OpenRoster(false);WildAssert(!ElementRoster,"Expedition roster is isolated");Menu();
        StartPractice(0);WildAssert(practice&&!_forgeActive&&!Has("J02"),"Training unchanged");Menu();
        CheckForgeEditor();
        CheckForgeSkills();
        for(int i=0;i<3;i++)ForgeTrialRun(i);
        Debug.Log("FORGE_PASS");
    }
    void CheckForgeEditor(){
        OpenRoster(true);ChooseRole(0);ForgeOpen();ForgePreset(1);
        var original=FEdit.Code();var bow=SavedForge(1).Code();var hammer=SavedForge(2).Code();
        ForgePickCell(0,-1,false);ForgePanelKey(KeyCode.Delete);ForgePickCell(0,-1,true);
        WildAssert(ForgeCurrentId=="JQ"&&FEdit.Code()==original&&_forgeDialog==ForgeDialog.None,"Base illustration ignores uninstall");
        ForgePickCell(0,0,true);
        WildAssert(_forgeDialog==ForgeDialog.Remove&&FEdit.Code()==original,"Blue slot removal requires confirmation");
        WildShot("52-remove");
        ForgePanelKey(KeyCode.Return);
        WildAssert(ForgeBase.name=="斩击"&&FEdit.Special(0)==""&&ForgeRow.Count==4&&ForgeRow[1]==""&&ForgeRow[2]==""&&ForgeRow[3]=="U04",
            "Empty special reverts to original and keeps compatible yellow modifiers");
        WildShot("53-emptyblue");ForgePanelKey(KeyCode.Z);
        WildAssert(FEdit.Code()==original&&FEdit.Special(0)=="JQ1","Undo restores removed special and its displaced effects");
        ForgeShowDialog(ForgeDialog.Quota);ForgePanelKey(KeyCode.DownArrow);ForgePanelKey(KeyCode.Return);
        WildAssert(_forgeDialog==ForgeDialog.Open&&_forgeSlot==1&&_forgeHole==3,"Quota selects the next eligible slot");
        ForgePanelKey(KeyCode.Escape);ForgePickCell(1,5,false);
        WildAssert(FEdit.Code()==original&&_forgeHole==5,"Locked cells cannot extend a loadout");
        ForgePanelKey(KeyCode.Return);ForgePanelKey(KeyCode.Escape);
        WildAssert(FEdit.Code()==original&&_forgeHole==3,"A locked cell offers the first eligible slot");
        ForgePickCell(0,1,false);ForgeShowDialog(ForgeDialog.Details);WildShot("39-details");
        ForgePanelKey(KeyCode.Return);ForgePanelKey(KeyCode.Return);ForgePanelKey(KeyCode.LeftArrow);
        ForgePanelKey(KeyCode.Return);
        WildAssert(_forgeDialog==ForgeDialog.Equip&&FEdit.Code()==original,"Already equipped choices stay disabled");
        ForgePanelKey(KeyCode.Escape);
        ForgePanelKey(KeyCode.Q);ForgePanelKey(KeyCode.Return);
        WildAssert(_forgeDialog==ForgeDialog.Main&&_forgeOffers[_forgeIndex].id=="JQ2"&&
            ForgeDiff(_forgeOffers[_forgeIndex]).Contains("剑气分裂")&&ForgeDiff(_forgeOffers[_forgeIndex]).Contains("弹道"),
            "Preview every incompatible socket before switching");
        WildShot("40-switch");
        ForgePanelKey(KeyCode.Return);
        WildAssert(ForgeBase.name=="斩击"&&ForgeRow.Count==4&&ForgeRow[0]=="JQ2"&&ForgeRow[1]==""&&ForgeRow[2]==""&&ForgeRow[3]=="U04",
            "Enter swaps the blue special and keeps compatible items and opened holes");
        WildShot("54-draw");
        ForgePanelKey(KeyCode.Z);WildAssert(FEdit.Code()==original,"Undo restores exact pre-swap loadout");
        ForgePanelKey(KeyCode.V);ForgePanelKey(KeyCode.Q);ForgePanelKey(KeyCode.RightArrow);
        WildAssert(_forgeSlot==0&&_forgeHole==1,"Horizontal arrows select sockets");
        ForgePanelKey(KeyCode.DownArrow);WildAssert(_forgeSlot==1&&_forgeHole==1,"Horizontal arrows select skills");
        ForgePanelKey(KeyCode.V);ForgePanelKey(KeyCode.LeftArrow);
        ForgePanelKey(KeyCode.Return);ForgePanelKey(KeyCode.B);
        WildAssert(_forgePanel&&_forgeDialog==ForgeDialog.Equip&&FEdit.Code()==original,"Modals block apply and prevent click-through");
        ForgePanelKey(KeyCode.Return);WildAssert(FEdit.Has(0,"JQ1B"),"Keyboard replaces an exclusive effect");
        ForgePanelKey(KeyCode.Delete);WildAssert(ForgeRow[1]==""&&ForgeRow.Count==4,"Unload does not close a socket");
        ForgePickCell(0,4,false);ForgePanelKey(KeyCode.Return);ForgePanelKey(KeyCode.Escape);
        WildAssert(_forgeHole==4&&ForgeRow.Count==5&&ForgeRow[4]==""&&_forgeDialog==ForgeDialog.None,
            "Cancel after opening leaves a new socket empty");
        WildShot("41-empty");
        ForgeRefund();WildAssert(ForgeRow.Count==4,"Free socket can be refunded");
        ForgePanelKey(KeyCode.Alpha2);ForgePanelKey(KeyCode.P);ForgePanelKey(KeyCode.Alpha2);
        WildAssert(_forgeHero==1&&FEdit.Has(0,"RQ2"),"Number keys select the hero or a preset inside the preset dialogue");
        ForgePanelKey(KeyCode.Alpha3);ForgePreset(2);ForgeShowDialog(ForgeDialog.Reset);WildShot("42-reset");
        ForgePanelKey(KeyCode.Return);
        WildAssert(_forgeHero==2&&_forgeDraft[1].Has(0,"RQ2")&&_forgeDraft[0].row[0][1]==""&&FEdit.Code()==DefaultForge(2).Code(),
            "Reset is limited to the inspected hero");
        ForgePanelKey(KeyCode.Escape);
        WildAssert(!_forgePanel&&SavedForge(1).Code()==bow&&SavedForge(2).Code()==hammer,"Cancel keeps persisted hero kits");
        for(int i=0;i<3;i++){
            var current=SavedForge(i);
            WildAssert(ForgeBoard.Read(i,current.Code(),_forgeTuning).Code()==current.Code(),"Original loadout string round trips "+i);
        }
        CheckForgeBlueSlots();
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null){
            ForgeOpen();ForgeFocusHero(0);
            foreach(var item in ForgeCards)WildAsset(ForgeArt(item.id));
            WildAssert(!_forgeImages.ContainsValue(null),"Every listed action and enhancement has a sprite");
            void WildAsset(string name){if(ForgeTexture(name)==null)throw new System.InvalidOperationException("Missing UI asset "+name);}
            int savedLimit=_forgeTuning.attackSlots;
            _forgeTuning.attackSlots=6;
            var col=ForgeCell(0,6);ForgePanelKey(KeyCode.V);var row=ForgeCell(0,6);
            _forgeTuning.attackSlots=savedLimit;
            WildAssert(col.yMax<904&&row.xMax<1310&&row.xMin>ForgeCell(0,0).xMax,"Six yellow sockets fit beside a dedicated special cell");
            ForgePanelKey(KeyCode.V);ForgeClose(false);
        }
        Menu();
    }
    // Exercise the panel itself, including shared dodge modifiers and the
    // single-choice ultimates. Never touch the player's persisted loadouts.
    void CheckForgeBlueSlots(){
        var shortcuts=new[]{KeyCode.Q,KeyCode.E,KeyCode.R,KeyCode.Space};
        var seen=new HashSet<string>();
        ForgeOpen();
        for(int hero=0;hero<3;hero++){
            ForgeFocusHero(hero);
            ForgePreset(0);
            for(int s=0;s<4;s++){
                var original=ForgeOriginal(hero,s);
                ForgePanelKey(shortcuts[s]);
                ForgePanelKey(_forgeAcross?KeyCode.LeftArrow:KeyCode.UpArrow);
                ForgePanelKey(KeyCode.Delete);
                WildAssert(_forgeHole==-1&&_forgeSlot==s&&ForgeCurrentId==original.id&&FEdit.SpecialCount==0,
                    $"Immutable header for hero {hero}, skill {s}");
                ForgePanelKey(shortcuts[s]);ForgeConfirm();
                WildAssert(_forgeDialog==ForgeDialog.Main&&ForgeChoiceCount>0&&
                    _forgeOffers.TrueForAll(v=>v.kind==1&&v.IsMain(hero,s)),
                    $"Blue slot only offers matching special effects for hero {hero}, skill {s}");
                var options=_forgeOffers.ToArray();
                foreach(var choice in options){
                    if(_forgeDialog==ForgeDialog.None)ForgeConfirm();
                    _forgeIndex=_forgeOffers.IndexOf(choice);ForgeConfirm();
                    WildAssert(ForgeBase.id==original.id&&FEdit.Special(s)==choice.id&&FEdit.SpecialCount==1&&
                        ForgeRow[0]==choice.id&&!FEdit.Put(s,0,"U04"),$"Only one special above yellow sockets {choice.id}");
                    seen.Add(choice.id);
                    if(ForgeRow.Count==1)ForgeChooseSlot(s,1,true);
                    ForgeFocus(s,1);ForgeConfirm();
                    WildAssert(_forgeDialog==ForgeDialog.Equip&&_forgeOffers.Exists(v=>v.kind==2)&&
                        _forgeOffers.Exists(v=>v.kind==3)&&_forgeOffers.TrueForAll(v=>v.kind>=2&&v.Fits(choice.id))&&
                        !FEdit.Put(s,1,choice.id),$"Dedicated and universal choices share yellow sockets {choice.id}");
                    ForgePanelKey(KeyCode.Escape);
                    ForgeFocus(s,0);ForgeConfirm();
                    _forgeIndex=_forgeOffers.IndexOf(choice);ForgeConfirm();
                    WildAssert(_forgeDialog==ForgeDialog.Remove&&FEdit.Special(s)==choice.id,
                        $"Re-selecting the active special previews removal {choice.id}");
                    ForgeConfirm();
                    WildAssert(ForgeRow[0]==original.id&&FEdit.SpecialCount==0&&ForgeRow.Count>1,
                        $"Removing a special preserves its original and socket {choice.id}");
                }
            }
            ForgePanelKey(KeyCode.V);
        }
        ForgePanelKey(KeyCode.V);
        WildAssert(seen.Count==23,"All 23 different special effects exercised from the blue slot");
        ForgeClose(false);
    }
    // Five live stages at ordinary health/cooldowns. Drive the same held keys, button
    // edges, aim and pickup interaction as a local player. No refill or health commands.
    void ForgeTrialRun(int who){
        UnityEngine.Random.InitState(8317+who);
        _forgeBuddy=false;_forgeSaved[who]=DefaultForge(who);
        OpenRoster(true);ChooseRole(who);Deploy();
        string starting=_forge.Code();int rewards=0,previous=0;
        int Dirs(V d)=>(d.x>.4f?2:d.x<-.4f?1:0)|(d.z>.4f?4:d.z<-.4f?8:0);
        bool pictured=false,bossPictured=false;
        for(int i=0;i<420*120&&(mode==Mode.Fight||mode==Mode.Pick);i++){
            clock+=ForgeDt;
            if(mode==Mode.Pick){
                if(!WithinReach){ApproachDrop(ForgeDt,Dirs(-h.p.normalized));continue;}
                InteractDrop();
                ForgeExpect(_rewardOpen&&_dropKind==AttributePool&&_options.TrueForAll(k=>k>=catalog.Length),"Live "+who+" wave "+round+" attribute pickup");
                if(who==0&&round==1)ForgeShot("32-reward");
                int choice=0,best=-1;
                for(int k=0;k<_options.Count;k++){
                    int index=_options[k]-catalog.Length;
                    string id=index>=stats.Length?"":stats[index].id;
                    int score=id switch{"ATK"=>9,"ALL"=>8,"HP"=>7,"DR"=>6,"CR"=>5,"AS"=>4,"LS"=>3,_=>1};
                    if(score>best){best=score;choice=k;}
                }
                Pick(choice);previous=0;rewards++;
                ForgeExpect(mode==Mode.Fight&&_forge.Code()==starting&&got.Count==rewards&&owned.Count==0,"Live "+who+" preserves slots at wave "+round);
                continue;
            }
            int keys=0;
            var a=Nearest(h.p);V point=a?.p??h.p;
            if(a!=null&&finale<=0&&h.act!=6&&h.dash<=0){
                V dir=(a.p-h.p).normalized;float dist=Dist(h.p,a.p);
                int advance=Dirs(dir);
                if(dist>(who==1?6.4f:who==2?2.45f:2.1f)&&!high)keys=advance;
                Unit danger=null;
                if(cd[3]<=0&&zone==null)foreach(var e in mob){
                    if(!Live(e)||e.act<=0||e.fired||e.kind==2)continue;
                    if(high&&e.kind<3)continue;
                    float left=(ImpactTime(e)-e.phase)*e.duration;
                    if(left>0&&left<.16f&&Dist(h.p,e.move==1||e.move==2?e.target:e.p)<ImpactRadius(e)+.23f){danger=e;break;}
                }
                bool incoming=false;
                if(cd[3]<=0&&zone==null&&h.iframe<=0)foreach(var j in jobs){
                    if(j.kind==4&&j.delay<=.15f&&Dist(h.p,j.p)<j.r+.15f||
                        j.kind==3&&Dist(h.p+Y*.86f,j.p+j.d*.5f)<.69f){incoming=true;break;}
                }
                if(danger!=null||incoming){
                    var move=(h.p-(danger??a).p).normalized;
                    if(incoming||Dist(ClampArena(h.p+move*4),h.p)<2)move=Turn(dir,90);
                    keys=FD|Dirs(move);
                }
                else if(h.act==0&&spirit>=100&&!high&&dist<7.9f&&(round==5||mob.Count>3||a.kind==3))keys=FR;
                else if(h.act==0&&cd[1]<=0&&dist<(who==1?10:3.9f))keys=FE;
                else if(who==1){
                    if(h.act==0&&dist<11||Drawing&&h.act==1&&h.phase<.999f)keys|=FL;
                    if(!high&&dist<2.8f&&h.act!=5)keys=keys&~15|Dirs(Turn(dir,118));
                }else if(who==2){
                    if(h.act==0&&dist<3.58f||h.act==2&&a.kind>=3&&h.phase<.999f)keys|=FQ;
                }else if(dist<3||zone==null&&h.act==0&&dist<6)keys|=FQ;
            }
            ApplyCombat(new CombatInput{keys=keys,pressed=keys&~previous,point=point});previous=keys;
            Sim(ForgeDt);
            if(!pictured&&round==2&&waveKills>=3&&h.act!=0){
                pictured=true;ForgeShot("33-court-"+who);
            }
            if(!bossPictured&&round==5&&Live(boss)&&boss.hp<boss.max*.81f){
                bossPictured=true;ForgeShot("34-boss-"+who);
            }
            // The headless run has no Render loop to retire expired particles.
            if(i%12==0)fx.Clear();
        }
        Debug.Log($"FORGE_RUN hero={who} seed={8317+who} result={mode} stage={round} kills={kills} duration={timer:F2} hp={h.hp:F1} ults={uses[2]} rewards={rewards} bossHP={boss?.hp}");
        ForgeExpect(mode==Mode.Won&&round==5&&rewards==4&&kills>=160&&uses[2]>0&&ForgeHealthScale==1,"Four waves and boss defeated with hero "+who);
        ForgeShot("35-result-"+who);Menu();
    }
    void ForgeShot(string name){
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        View(1);h.rig.Pose(h,timer,high?highAge:-1);
        foreach(var e in mob)if(e.wait<=0)e.rig.Pose(e,timer);
        DrawFX(0);WildShot(name);
    }
}
