using System.Collections;
using UnityEngine;
public partial class Ash
{
    void UIClick(float x,float y)
    {
        pendingClick=mode;clickPosition=new Vector2(x*sc,Screen.height-y*sc);cam.Render();
    }
    void CheckEnemyThreats(){
        StartRun(true);
        var origin=h.p+X*3+Y*.86f;
        jobs.Add(new Job{kind=3,p=origin,d=Z,delay=.25f});
        jobs.Add(new Job{kind=4,p=h.p-X*6,r=1.4f,delay=.125f});
        EnemyProjectiles(.0625f);
        WildAssert(jobs.Count==2&&jobs[1].delay==.0625f&&
            Vector3.Distance(jobs[0].p,origin+Z*(5.23f*.0625f))<.0001f,"projectile movement and warning countdown");
        EnemyProjectiles(.0625f);
        WildAssert(jobs.Count==1&&jobs[0].delay==.125f,"strike expires without dropping the next projectile");
        EnemyProjectiles(.125f);
        WildAssert(jobs.Count==0,"projectile expires on time");
        Menu();
    }
    void CheckSceneryViews(){
        var island=GameObject.Find("Mistbell  |  雾钟岛");
        var start=h.p;
        System.Collections.Generic.HashSet<Bounds> VisibleAt(Vector3 pos){
            h.p=pos;WildView(0);DrawFX(0);cam.Render();
            var planes=GeometryUtility.CalculateFrustumPlanes(cam);
            var visible=new System.Collections.Generic.HashSet<Bounds>();
            foreach(var view in island.GetComponentsInChildren<MeshRenderer>()){
                if(view.name=="Mistbell"&&view.enabled&&GeometryUtility.TestPlanesAABB(planes,view.bounds))
                    visible.Add(view.bounds);
            }
            return visible;
        }
        var pier=VisibleAt(start);
        var bridge=VisibleAt(Isles[13].p);
        WildAssert(pier.Count>0&&bridge.Count>0&&!pier.Overlaps(bridge),"distant view renders different sectors immediately");
        bool retired=true;
        foreach(var view in island.GetComponentsInChildren<MeshRenderer>()){
            if(view.enabled&&pier.Contains(view.bounds))retired=false;
        }
        WildAssert(retired,"old pier sectors retire at the bridge");
        WildAssert(pier.SetEquals(VisibleAt(start)),"same pier bounds on the first frame back");
    }
    void CheckCrowdViews(){
        SetupStressEncounter(16,WildEnd);
        void Detail(int expected,string scenario){
            WildView(0);DrawFX(0);
            var enemy=mob[0];
            enemy.rig.Pose(enemy,timer);
            foreach(var part in enemy.rig.root.GetComponentsInChildren<MeshRenderer>()){
                var filter=part.GetComponent<MeshFilter>();
                if(!filter||!filter.sharedMesh||filter.sharedMesh.lodCount<3)continue;
                WildAssert(part.forceMeshLod==expected&&part.sharedMaterial.IsKeywordEnabled("DUYE_BALANCED")==(expected==2),scenario);
                return;
            }
            WildAssert(false,"armour with crowd detail");
        }
        int crowded=cam.pixelHeight<=1080?2:1;
        Detail(crowded,"crowd at sixteen");
        mob[0].wildLead=true;Detail(1,"leader keeps standard detail");mob[0].wildLead=false;
        zoom=.9f;Detail(1,"scrolling closer keeps detail");zoom=1;
        SelectGraphics(GraphicsPreset.Original);ApplyGraphics();Detail(0,"original preset restores full detail");
        SelectGraphics(GraphicsPreset.Balanced);ApplyGraphics();Detail(0,"balanced preset restores full detail");
        SelectGraphics(GraphicsPreset.Performance);ApplyGraphics();Detail(crowded,"crowd restored on performance preset");
        for(int i=12;i<16;i++)mob[i].p=Isles[0].p;
        Detail(crowded,"crowd hysteresis at twelve");
        mob[11].p=Isles[0].p;Detail(1,"distant groups no longer reduce local detail");
        mob[11].p=h.p+X;Detail(1,"returning to twelve does not retrigger the crowd");
    }
    void CheckVolleyBuffers(){
        ClearFX();
        var mesh=GameObject.Find("Glow").GetComponent<MeshFilter>().sharedMesh;
        int next=0;
        const int volley=1024,indicesPerBolt=5*6; // Tail, two discs and two direction strokes.
        RefillThreats(volley,0,h.p,ref next);DrawFX(0);
        uint peak=mesh.GetIndexCount(0);
        WildAssert(jobs.Count==volley&&peak>=volley*indicesPerBolt,"full volley survives effect buffer growth");
        jobs.Clear();RefillThreats(1,0,h.p,ref next);DrawFX(0);
        WildAssert(mesh.GetIndexCount(0)>=indicesPerBolt&&mesh.GetIndexCount(0)<peak,"smaller volley drops stale indices");
        ClearFX();
        WildAssert(mesh.GetIndexCount(0)==0&&jobs.Count==0,"clearing a volley leaves no active triangles");
    }
    void GraphicsCheck()
    {
        var meter=new FrameRateMeter();
        for(int i=0;i<5;i++)meter.Sample(.1f);
        WildAssert(meter.FramesPerSecond==10,"slow frames are not clamped to the simulation step");
        for(int i=0;i<72;i++)meter.Sample(1f/144);
        WildAssert(meter.FramesPerSecond==144,"FPS uses the elapsed time of the current sample");
        meter=default;
        meter.Sample(0);meter.Sample(.125f);meter.Sample(.375f);
        WildAssert(meter.FramesPerSecond==4,"variable frame duration and zero delta");
        CheckEnemyThreats();

        void PickGraphics(float offset,int samples){
            UIClick(cx+offset,cy-189);
            if(_graphicsPending)ApplyGraphics();
            WildAssert(QualitySettings.antiAliasing==samples,"MSAA "+samples);
        }
        void CheckMaterials(){
            foreach(string name in new[]{"Shallows · roads · ruins","Mistbell"}){
                var material=GameObject.Find(name).GetComponent<MeshRenderer>().sharedMaterial;
                WildAssert(material.shader.isSupported&&
                    material.IsKeywordEnabled("DUYE_FAST")==(_graphicsPreset==GraphicsPreset.Performance)&&
                    material.IsKeywordEnabled("DUYE_BALANCED")==(_graphicsPreset==GraphicsPreset.Balanced),
                    name+" "+_graphicsPreset);
            }
        }
        Material Ground()=>GameObject.Find("Shallows · roads · ruins").GetComponent<MeshRenderer>().sharedMaterial;
        void CheckOniDetail(int expected){
            foreach(var renderer in h.rig.root.GetComponentsInChildren<SkinnedMeshRenderer>()){
                if(!renderer.enabled||renderer.sharedMesh.lodCount<3)continue;
                WildAssert(renderer.forceMeshLod==expected,"CrimsonOni mesh level "+expected);
                return;
            }
            WildAssert(false,"CrimsonOni mesh has full, close and distant geometry");
        }
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        var last=RenderTexture.active;cam.targetTexture=target;
        try{
            Menu();cam.Render();
            UIClick(MenuX-146,cy+265);WildAssert(_overlay==Overlay.Settings,"open settings");
            WildShot("settings-game");
            UIClick(cx,cy-342);WildAssert(_settingsPage==SettingsPage.Graphics,"graphics tab");
            PickGraphics(-210,0);
            UIClick(cx+170,cy-34);
            WildAssert(_showFps&&Application.targetFrameRate==120,"FPS display independent of cap");
            UIClick(cx+170,cy+49);
            WildAssert(_showFps&&Application.targetFrameRate==144,"cap independent of FPS display");
            WildShot("settings-graphics");
            UIClick(cx+210,cy-342);UIClick(cx-210,cy+181);
            WildAssert(_viewScale==.8f&&zoom==1,"near camera");
            WildShot("settings-camera");
            UIClick(cx-161,cy+315);
            WildAssert(_viewScale==1&&_showFps&&_graphicsPreset==GraphicsPreset.Performance,"reset camera page only");
            UIClick(cx+100,cy+316);
            WildAssert(_overlay==Overlay.None&&_settingsPage==SettingsPage.Game,"return to menu");
            role=0;Random.InitState(81741);StartRun(false,true);MeasureChoose();
            CheckMaterials();
            var island=_island;var hero=h;var at=h.p;
            Pause();UIClick(cx,cy+256);UIClick(cx,cy-342);
            WildAssert(_settingsPage==SettingsPage.Graphics,"graphics from pause");
            PickGraphics(210,4);CheckMaterials();
            UIClick(cx-161,cy+315);
            if(_graphicsPending)ApplyGraphics();
            WildAssert(!_showFps&&_frameRate.Label==null&&_graphicsPreset==DefaultGraphics&&
                Application.targetFrameRate==120&&QualitySettings.antiAliasing==2,"graphics defaults");
            CheckMaterials();
            UIClick(cx+100,cy+316);UIClick(cx+236,cy+324);
            WildAssert(mode==Mode.Fight&&_island==island&&h==hero&&h.p==at,"resume without rebuilding the run");
            foreach(var preset in new[]{GraphicsPreset.Original,GraphicsPreset.Balanced,GraphicsPreset.Performance}){
                SelectGraphics(preset);ApplyGraphics();CheckMaterials();
                WildShot("pier-"+preset);
                if(preset==GraphicsPreset.Performance)continue;
                CheckOniDetail(0);
                WildAssert(!Ground().IsKeywordEnabled("FIELD_READ"),"full ground shading "+preset);
            }
            CheckOniDetail(cam.pixelHeight>1080?1:2);
            _viewScale=.8f;WildShot("pier-near");_viewScale=1;
            CheckOniDetail(1);
            var land=Ground();
            var cache=land.GetTexture("_FieldColours") as RenderTexture;
            if(cache){
                try{
                    cam.aspect=16f/9;cam.Render();
                    WildAssert(cache.IsCreated()&&land.IsKeywordEnabled("FIELD_READ"),"ground cache covers game camera");
                    float size=cam.orthographicSize;
                    cam.orthographicSize=15.25f;cam.Render();
                    WildAssert(cache.width==4096&&cache.height==4096&&land.IsKeywordEnabled("FIELD_READ"),
                        "zoom out expands the surface without lowering texel density");
                    cam.orthographicSize=size;
                    cam.aspect=5;cam.Render();
                    WildAssert(!land.IsKeywordEnabled("FIELD_READ"),"wide view falls back to the world material");
                    cache.Release();cam.aspect=16f/9;cam.Render();
                    WildAssert(cache.IsCreated()&&land.IsKeywordEnabled("FIELD_READ"),"lost surface recovers");
                }finally{cam.ResetAspect();}
            }else WildAssert(!land.IsKeywordEnabled("FIELD_READ"),"uncached rendering on unsupported devices");
            SelectGraphics(GraphicsPreset.Balanced);ApplyGraphics();
            WildAssert(!cache||!cache.IsCreated(),"switching presets releases the surface");
            SelectGraphics(GraphicsPreset.Performance);ApplyGraphics();cam.Render();
            cache=Ground().GetTexture("_FieldColours") as RenderTexture;
            Menu();
            WildAssert(!cache||!cache.IsCreated(),"leaving the island releases the surface");
            StartRun(false,true);MeasureChoose();CheckMaterials();
            CheckSceneryViews();
            CheckCrowdViews();CheckVolleyBuffers();Menu();
        }finally{cam.targetTexture=null;RenderTexture.active=last;RenderTexture.ReleaseTemporary(target);}
    }
    IEnumerator InterfaceCheck()
    {
        var wait=new WaitForEndOfFrame();
        string[] expected={"斩击","剑刃风暴","无敌斩","箭矢","箭雨","冰川","重锤","天惊","天光"};
        Require(Titles[0]=="主宰");
        for(int hero=0;hero<3;hero++){
            for(int slot=0;slot<3;slot++){
                Require(SkillName(hero,slot)==expected[hero*3+slot]);
                Require(SkillBriefs[hero][slot].Length is >0 and <=18);
            }
        }
        int descriptions=0;
        var cards=new System.Collections.Generic.List<string>();
        for(int i=0;i<catalog.Length+stats.Length;i++){
            if(i>=catalog.Length&&stats[i-catalog.Length].limit==0)continue;
            var text=RewardText(i);
            Require(!string.IsNullOrEmpty(text)&&!text.Contains("米"));
            Require(!text.Contains("{")&&!text.Contains("}"));
            if(i<catalog.Length)cards.Add(catalog[i].id+"\t"+text);
            descriptions++;
        }
        System.IO.File.WriteAllLines(System.IO.Path.Combine(logdir,"cards.tsv"),cards);
        Require(descriptions==110);
        Debug.Log($"REWARD TEXT CHECK count={descriptions} passed={!verificationFailed}");
        Shot("home");
        UIClick(MenuX-146,cy+265);Require(_overlay==Overlay.Settings);Shot("settings");
        UIClick(cx+155,cy-342);Require(_settingsPage==SettingsPage.Camera);
        UIClick(cx-161,cy+315);Require(_viewPitch==48&&_classicView41);
        UIClick(cx+170,cy-244);Require(!_classicView41);
        UIClick(cx+272,cy-107);Require(_viewPitch==49);
        UIClick(cx+51,cy+37);Require(Mathf.Abs(_viewScale-.96f)<.001f);
        UIClick(cx-161,cy+315);Require(_viewPitch==48&&_classicView41&&_viewScale==1);
        Shot("lens42");
        UIClick(cx-160,cy-343);Require(_settingsPage==SettingsPage.Game);
        UIClick(cx+170,cy+178);Require(!_numbers);
        UIClick(cx+170,cy+178);Require(_numbers);
        UIClick(cx+100,cy+316);Require(_overlay==Overlay.None);
        UIClick(MenuX,MenuRow(2)+34);yield return wait;
        Require(practice&&role==0);Shot("trial");Require(ActionName(0)==SkillName(role,0));
        UIClick(TrialX+119,27+182+38+15);Require(Has("J01"));
        UIClick(TrialX+130,27+97);yield return wait;
        Require(practice&&role==1&&mob.Count==9);Shot("bow");Require(ActionName(0)==SkillName(role,0)&&ActionName(2)=="冰川");
        UIClick(TrialX+210,27+97);yield return wait;
        Require(practice&&role==2&&mob.Count==7);Shot("hammer");Require(ActionName(0)==SkillName(role,0)&&ActionName(1)=="天惊"&&ActionName(2)=="天光");
        UIClick(TrialX+42,27+97);yield return wait;
        Require(role==0&&Has("J01"));Shot("restored");
        UIClick(TrialX+52,27+576);Require(role==0&&!Has("J01"));
        UIClick(TrialX+203,27+25);Require(_trialFold);Shot("fold");
        UIClick(TrialX+203,27+25);UIClick(TrialX+190,27+576);yield return wait;Require(mode==Mode.Title);
        UIClick(MenuX,MenuRow(1)+34);yield return wait;Require(_inRoom);Shot("online");
        CoopLeave("",true);yield return wait;mode=Mode.Help;yield return wait;Shot("manual");
        Menu();yield return wait;UIClick(MenuX,MenuRow(0)+34);yield return wait;
        Require(mode==Mode.Roster);
        for(int i=0;i<3;i++){
            UIClick(SlotX(i),i==1?cy:cy+221);
            yield return wait;
            Require(role==i&&lineup[i]!=null);
            while(clock-_presentedAt[i]<(i==2?.27f:.54f))yield return wait;
            Shot("pose"+i);
            Require(_detailsHero==i);
            if(i==2){
                while(clock-_presentedAt[i]<.51f)yield return wait;
                Shot("hammerLanding");
                while(clock-_presentedAt[i]<1.04f)yield return wait;
                Shot("hammerReach");
                while(clock-_presentedAt[i]<1.28f)yield return wait;
                Shot("hammerReturn");
            }
            while(clock-_presentedAt[i]<(i==2?1.86f:1.23f))yield return wait;
            Shot(i==0?"roster":"roster"+i);
        }
        UIClick(W-RosterLeft-DetailsWidth+90,cy+372);yield return wait;
        Require(practice&&role==2);
        UIClick(TrialX+190,27+576);Require(mode==Mode.Roster&&role==2&&!practice);
        // The local client is in seat 2. Its hero can differ from the last solo pick.
        Menu();CoopOpen();_link=new CoopLink{Seat=1};_party=new Party(this);
        _party.Occupy(0,true);_party.Occupy(1,true);
        yield return wait;
        Shot("twoSeats");Require(_detailsHero==1&&_onStage[2]==-1);
        _party.Occupy(2,true);yield return wait;
        while(clock-_presentedAt[2]<1.86f)yield return wait;
        Shot("team");
        Require(!_party.CanStart);
        UIClick(W-RosterLeft-155,cy+374);Require(_pick==Party.ReadyOn);
        _party.Input(1,default,_pick,0,0);_pick=0;Require(!_party.CanStart);
        _party.Input(2,default,Party.ReadyOn,0,0);Require(_party.CanStart);
        yield return wait;Shot("ready");
        UIClick(W-RosterLeft-155,cy+374);Require(_pick==Party.ReadyOff);
        _party.Input(1,default,_pick,0,0);_pick=0;Require(!_party.CanStart);
        _party.Input(1,default,Party.ReadyOn,0,0);Require(_party.CanStart);
        UIClick(RosterLeft+156,cy+248);Require(_pick==1);
        _party.Input(MySeat,default,_pick,_party.Wave,_party.Cycle);
        yield return wait;
        Shot("sameHero");Require(!_party.CanStart&&!_party.Players[1].Ready);Require(_detailsHero==0&&_onStage[1]==0&&role==2);
        CoopLeave("",true);yield return wait;
        Require(role==2&&!_inRoom);
        OpenRoster();ChooseRole(0);yield return wait;
        UIClick(W-RosterLeft-160,cy+375);yield return wait;
        Require(mode==Mode.Fight&&role==0&&h!=null);
        for(int i=0;i<50;i++)yield return wait;
        Shot("fight");Pause();Shot("pause");mode=Mode.Fight;
        int[] soloDrops={WeaponPool,ElementPool,AttributePool,WeaponPool};
        for(int wave=1;wave<=soloDrops.Length;wave++){
            foreach(var foe in mob)foe.rig.Dispose();mob.Clear();quota=0;
            Require(round==wave);
            h.p=-Vector3.right*4-Vector3.forward*2;
            Draft();_dropBorn=clock-1;yield return wait;
            Require(ShowDrop&&!_rewardOpen&&_options.Count==3);
            Shot("drop"+wave);
            h.p=Vector3.right*1.6f;yield return wait;
            if(wave==1)Shot("near");
            InteractDrop();Require(_rewardOpen);
            Require(_dropKind==soloDrops[wave-1]);
            Shot(wave==1?"growth":"growth"+wave);
            if(wave<=2){
                // Stable examples for comparing the workbook preview with the rendered cards.
                var original=_options.ToArray();
                var sample=wave==1?new[]{"J13","J04","J03"}:new[]{"W02","F06","I02"};
                for(int i=0;i<sample.Length;i++)_options[i]=IndexOfReward(sample[i]);
                Shot(wave==1?"cardWeapons":"cardBlessings");
                _options.Clear();_options.AddRange(original);
            }
            pickTime=Time.realtimeSinceStartup-1;
            int chosen=(wave-1)%3,index=_options[chosen];
            UIClick(cx+384*(chosen-1),cy+20);
            Require(got.Count==wave&&got[wave-1]==index&&mode==Mode.Fight&&!_rewardOpen);
        }
        Require(hammerCount==2&&godCount==1&&boss!=null);
        Debug.Log("SOLO DROP CHECK weapon, element, stat, weapon, boss passed="+!verificationFailed);
        mode=Mode.Won;Shot("win");
        UIClick(cx+265,cy+324);Require(mode==Mode.Roster&&h==null);
        Deploy();mode=Mode.Lost;UIClick(cx-250,cy+324);Require(mode==Mode.Title&&h==null);
        Debug.Log("MENU SETTINGS READY REMATCH CHECK "+!verificationFailed);
        if(film){
            Time.captureFramerate=30;
            Menu();role=0;OpenRoster();
            for(int i=0;i<150;i++){
                if(i==18)ChooseRole(2);
                if(i==100)ChooseRole(1);
                yield return wait;Shot("frame"+(filmCount++).ToString("D4"));
            }
        }
        yield return GlacierCheck();
        Debug.Log("COURT_UI_PASS "+!verificationFailed);
    }
    IEnumerator GlacierCheck()
    {
        var wait=new WaitForEndOfFrame();
        StartPractice(1);_trialFold=true;mode=Mode.Pause;yield return wait;
        zoom=.87f;
        var ground=h.p;
        for(int i=film?-18:0;i<=266;i++){
            if(i==0)Queue(6);
            if(i==46)Queue(5);
            if(i==99||i==141||i==199)Queue(1);
            if(i==155)walk=Z;
            if(i==165||i==192)walk=Vector3.zero;
            if(i==182)walk=-Z;
            for(int j=0;j<4;j++)Sim(1f/120);
            View(1f/30);h.rig.Pose(h,timer,high?highAge:-1);
            foreach(var enemy in mob)enemy.rig.Pose(enemy,timer);
            DrawFX(1f/30);
            bool sample=i==8||i==26||i==61||i==244||i==266;
            if(sample||film){
                yield return wait;
                mode=Mode.Fight;
                if(film)Shot("frame"+(filmCount++).ToString("D4"));
                if(sample)Shot("glacier"+i);
                mode=Mode.Pause;
            }
            if(i==8)Require(high&&_lift>ShelfHeight&&h.p==ground);
            if(i==26)Require(high&&Mathf.Abs(h.rig.root.position.y-ShelfHeight)<.01f);
            if(i==149)Require(high&&uses[0]>0&&uses[1]>0&&h.p==ground);
        }
        Require(!high&&_lift==0&&_shelf==null&&h.rig.root.position==h.p);
        if(film)Time.captureFramerate=0;
        // The shelf also has to release the rig after walking off, including after a second R press.
        for(int j=0;j<2;j++){
            StartPractice(1);mode=Mode.Pause;
            Queue(6);
            for(int i=0;i<210;i++)Sim(.01f);
            h.rig.Pose(h,timer);DrawFX(.01f);
            Require(high&&_lift==ShelfHeight);
            if(j==1){Queue(6);Sim(.01f);Require(high&&zones.Count==0);}
            h.p+=X*4;
            Sim(.01f);h.rig.Pose(h,timer);DrawFX(.01f);
            Require(!high&&_shelf!=null);
            for(int i=0;i<60;i++)Sim(.01f);
            h.rig.Pose(h,timer);DrawFX(.01f);
            Require(_shelf==null&&_lift==0&&h.rig.root.position==h.p);
        }
        Menu();CoopOpen();_link=new CoopLink{Seat=0};_party=new Party(this);
        for(int i=0;i<3;i++)_party.Occupy(i,true);
        _party.Begin();
        var bow=_fighters[1];
        h.p=bow.h.p-X*1.7f;
        _fighters[2].h.p=bow.h.p+X*4;
        bow.spirit=100;bow.CastUltimate();
        for(int i=0;i<60;i++)_party.Step();
        yield return wait;Shot("teamIce");
        Require(bow.high&&bow._lift==ShelfHeight&&_lift==ShelfHeight&&_fighters[2]._lift==0);
        CoopLeave("",true);
        Require(_shelf==null&&bow._shelf==null);
        CoopOpen();_link=new CoopLink{Seat=0};_party=new Party(this);
        for(int i=0;i<3;i++)_party.Occupy(i,true);
        _party.Begin();
        var casualty=_party.Players[1];
        h.p=casualty.P-X*2;_fighters[2].h.p=casualty.P+X*6;
        casualty.unit.hp=0;
        foreach(var e in mob)e.stun=60;
        for(int i=0;i<60;i++)_party.Step();
        Require(casualty.Rescue==0&&casualty.Hp==0);
        yield return wait;Shot("teamRescuePrompt");
        for(int i=0;i<120;i++){
            _party.Input(0,new CombatInput{keys=CombatInput.Interact},0,_party.Wave,_party.Cycle);
            _party.Step();
        }
        yield return wait;Shot("teamRescue");
        Require(casualty.Rescue==Party.RescueTicks/2&&casualty.Hp==0);
        _party.Input(0,default,0,_party.Wave,_party.Cycle);
        _party.Step();Require(casualty.Rescue==0);
        // Exercise the actual party transitions and render the second weapon and stat offers.
        _party.Begin();
        for(int wave=1;wave<=5;wave++){
            for(int pack=0;pack<_party.Plan.Packs;pack++){
                foreach(var e in mob)e.hp=0;
                _party.Step();
            }
            Require(_party.Stage==Party.Pick&&_party.Wave==wave);
            for(int seat=0;seat<3;seat++){
                var c=_fighters[seat];c.h.p=X*(seat-1);
                _party.Input(seat,new CombatInput{pressed=CombatInput.Interact},0,wave,_party.Cycle);
                Require(c._rewardOpen);
                if(seat==0&&wave>=4){
                    Require(c._dropKind==(wave==4?WeaponPool:AttributePool));
                    yield return wait;Shot("teamReward"+wave);
                }
                _party.Input(seat,default,seat+1,wave,_party.Cycle);
            }
            _party.Step();
        }
        CoopLeave("",true);
        Debug.Log("GLACIER_CHECK "+!verificationFailed);
    }
}
