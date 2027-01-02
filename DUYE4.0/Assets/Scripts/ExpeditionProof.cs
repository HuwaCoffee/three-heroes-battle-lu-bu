using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector3;

public partial class Ash
{
    bool _auditWorld;
    string _auditRoot;
    void WildAuditSetup(){
        if(!Application.isBatchMode||auto||_inRoom)return;
        var args=System.Environment.GetCommandLineArgs();
        int j=System.Array.IndexOf(args,"-mistbellAudit");
        if(j<0||j+1>=args.Length)return;
        _auditWorld=true;Application.runInBackground=true;muted=true;
        _auditRoot=args[j+1];Directory.CreateDirectory(_auditRoot);
        StartCoroutine(WildRunAudit());
    }
    IEnumerator WildRunAudit(){
        yield return null;
        IEnumerator paced=null;
        try{
            var args=System.Environment.GetCommandLineArgs();
            int preset=System.Array.IndexOf(args,"-wildQuality");
            if(preset>=0){
                if(preset+1>=args.Length||!System.Enum.TryParse(args[preset+1],true,out GraphicsPreset quality)
                    ||!System.Enum.IsDefined(typeof(GraphicsPreset),quality))
                    throw new System.ArgumentException("-wildQuality Performance | Balanced | Original");
                SelectGraphics(quality);ApplyGraphics();
            }
            int resume=System.Array.IndexOf(args,"-harborReload");
            int route=System.Array.IndexOf(args,"-harborRoute");
            _dawnRoute=System.Array.IndexOf(args,"-dawnRoute")>=0;
            int budget=System.Array.IndexOf(args,"-dawnBudget");
            _convoyRoute=System.Array.IndexOf(args,"-convoyRoute")>=0;
            _defensiveRoute=System.Array.IndexOf(args,"-guardBlessing")>=0;
            int surface=System.Array.IndexOf(args,"-auditPixels");
            if(surface>=0)SurfaceAudit(args,surface);
            else if(System.Array.IndexOf(args,"-fieldCheck")>=0)FieldAudit();
            else if(System.Array.IndexOf(args,"-displayCheck")>=0)paced=DisplayAudit();
            else if(System.Array.IndexOf(args,"-roadCheck")>=0)RoadAudit();
            else if(System.Array.IndexOf(args,"-tideCheck")>=0)TideAudit();
            else if(System.Array.IndexOf(args,"-tideShow")>=0)paced=TideShow();
            else if(System.Array.IndexOf(args,"-stallCheck")>=0)StallProof();
            else if(System.Array.IndexOf(args,"-stallShow")>=0)paced=StallShow();
            else if(System.Array.IndexOf(args,"-courtMarketCheck")>=0)CourtMarketProof();
            else if(System.Array.IndexOf(args,"-courtJourney")>=0)CourtJourney();
            else if(budget>=0)DawnBudgetWalk(args,budget);
            else if(System.Array.IndexOf(args,"-dawnDrill")>=0)paced=DawnTrainProof();
            else if(System.Array.IndexOf(args,"-dawnTeamLab")>=0)DawnTeamLab();
            else if(System.Array.IndexOf(args,"-dawnDrillFilm")>=0)paced=DawnDrillFilm();
            else if(System.Array.IndexOf(args,"-dawnFilm")>=0)paced=DawnFilm();
            else if(System.Array.IndexOf(args,"-dawnMechanics")>=0)paced=DawnMechanics();
            else if(System.Array.IndexOf(args,"-dawnLab")>=0)DawnLab();
            else if(System.Array.IndexOf(args,"-dawnCheck")>=0)DawnProof();
            else if(System.Array.IndexOf(args,"-harborPreviewCheck")>=0)PortPreviewCheck();
            else if(System.Array.IndexOf(args,"-harborStory")>=0)PortStoryAudit();
            else if(route>=0)PortRouteAudit(int.Parse(args[route+1]),int.Parse(args[route+2]));
            else if(resume>=0)PortRestartAudit(args[resume+1]);
            else if(System.Array.IndexOf(args,"-harborCheck")>=0)PortAudit();
            else if(System.Array.IndexOf(args,"-forgeCheck")>=0)CheckCourtForge();
            else if(System.Array.IndexOf(args,"-elementCheck")>=0)CheckCourtElements();
            else if(System.Array.IndexOf(args,"-graphicsCheck")>=0)GraphicsCheck();
            else if(System.Array.IndexOf(args,"-pass41")>=0)PeninsulaAudit41();
            else if(System.Array.IndexOf(args,"-run41")>=0){
                for(int i=0;i<3;i++)WildMeasure(2,true,false,i);
            }else if(System.Array.IndexOf(args,"-wildStress")>=0)WildBench(true);
            else if(System.Array.IndexOf(args,"-wildPace")>=0)paced=WildPace();
            else if(System.Array.IndexOf(args,"-wildBench")>=0)WildBench();
            else if(System.Array.IndexOf(args,"-wildWalkTime")>=0)WildMeasure(0,true);
            else if(System.Array.IndexOf(args,"-wildEast")>=0)WildMeasure(1,true,true);
            else if(System.Array.IndexOf(args,"-wildNorth")>=0)WildMeasure(2,true);
            else if(System.Array.IndexOf(args,"-wildSoloTime")>=0){
                for(int i=0;i<3;i++)WildMeasure(i);
            }else WildAudit();
        }
        catch(System.Exception e){Debug.LogException(e);Application.Quit(12);yield break;}
        while(paced!=null){
            try{if(!paced.MoveNext())break;}
            catch(System.Exception e){Debug.LogException(e);Application.Quit(12);yield break;}
            yield return null;
        }
        Debug.Log("MISTBELL_PASS");Application.Quit();
    }
    void WildAssert(bool result,string text){
        if(!result)throw new System.InvalidOperationException(text);
        Debug.Log("MISTBELL_OK "+text);
    }
    void WildShot(string file){
        if(wild!=null&&h!=null){
            clock+=.6f;focus=h.p+Z*.8f;
            WildView(.25f);h.rig.Pose(h,timer,high?highAge:-1);
            foreach(var u in mob)if(u.wait<=0)u.rig.Pose(u,timer);
            DrawFX(.016f);
        }
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        int w=cam.pixelWidth,ht=cam.pixelHeight;
        var previous=RenderTexture.active;var previousTarget=cam.targetTexture;
        var target=RenderTexture.GetTemporary(w,ht,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,
            Mathf.Max(1,QualitySettings.antiAliasing));
        var tex=new Texture2D(w,ht,TextureFormat.RGB24,false);
        try{
            cam.targetTexture=target;cam.Render();
            RenderTexture.active=target;
            tex.ReadPixels(new Rect(0,0,w,ht),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(_auditRoot,file+".png"),tex.EncodeToPNG());
        }finally{
            cam.targetTexture=previousTarget;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);Destroy(tex);
        }
    }
    static RenderTexture RentBenchmarkTarget()=>RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,
            Mathf.Max(1,QualitySettings.antiAliasing));

    // Offscreen throughput probe. GPU is synchronised at the end of each block,
    // not each frame. This is not an estimate of input latency or desktop FPS.
    void WildBench(bool stress=false){
        if(stress){_viewPitch=48;_classicView41=true;_viewScale=1;}
        var watch=System.Diagnostics.Stopwatch.StartNew();
        role=0;UnityEngine.Random.InitState(81741);StartRun(false,true);MeasureChoose();
        var previous=RenderTexture.active;
        var rt=RentBenchmarkTarget();
        Debug.Log($"BENCH load={watch.Elapsed.TotalMilliseconds:F1}ms {SystemInfo.graphicsDeviceName} {rt.width}x{rt.height} {_graphicsPreset} samples={rt.antiAliasing}");
        var previousTarget=cam.targetTexture;
        var sample=new Texture2D(1,1,TextureFormat.RGB24,false);
        cam.targetTexture=rt;
        void Flush(){RenderTexture.active=rt;sample.ReadPixels(new Rect(0,0,1,1),0,0);RenderTexture.active=previous;}
        void Frame(){
            h.iframe=2;clock+=1/60f;
            Sim(1/120f);Sim(1/120f);
            WildView(1/60f);h.rig.Pose(h,timer);
            foreach(var u in mob)if(u.wait<=0)u.rig.Pose(u,timer);
            DrawFX(1/60f);cam.Render();
        }
        void Sample(string label){
            for(int i=0;i<40;i++)Frame();Flush();watch.Restart();
            for(int i=0;i<180;i++)Frame();
            Flush();watch.Stop();
            Debug.Log($"BENCH {label} {watch.Elapsed.TotalMilliseconds/180:F2}ms mob={mob.Count}");
        }
        try{
            if(stress){WildStress(Flush);return;}
            Sample("pier");
            h.p=Isles[9].p-Z*6;Sample("fortress");
            h.p=Isles[20].p-Z*6;Sample("volcano");
            h.p=Isles[wild.guard].p-Z*6;wild.left=.01f;Sample("night");
            boss.hp=boss.max*.28f;Sample("night-guards");
            WildNight(true);Sample("final");
        }finally{
            cam.targetTexture=previousTarget;RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(rt);Destroy(sample);
        }
    }
    void AuditAttack(Unit enemy,int ticks,int route41=-1,bool kite=false){
        V delta=enemy.p-h.p;float dist=delta.magnitude;
        if(WildBlocked(h.p,enemy.p)||(route41>=0||_portPassage>0)&&PathBlocked41(h.p,enemy.p)){
            // Navigation to a site stops at battle range. Continue around
            // tall ledges before swinging at a captain on the other side.
            V aim=_portPassage>0?Aim41(h.p,enemy.p):enemy.p;
            // Walk around physical cover before shooting. An archer in range
            // otherwise stands still firing into the same obstacle indefinitely.
            delta=WildApproach(h.p,aim)*9;dist=float.PositiveInfinity;
        }
        int keys=0;
        foreach(var u in mob){
            if(!Live(u)||u.act==0||u.fired||cd[3]>0||h.iframe>.1f||zone!=null)continue;
            float wait=(ImpactTime(u)-u.phase)*u.duration;
            if(wait>0&&wait<.2f&&Dist(u.move==1||u.move==2?u.target:u.p,h.p)<=ImpactRadius(u)+.3f)keys|=CombatInput.Roll;
        }
        foreach(var j in jobs)if(j.kind==4&&j.delay<.17f&&Dist(j.p,h.p)<j.r&&cd[3]<=0&&zone==null)keys|=CombatInput.Roll;
        if(kite&&role==1&&dist<6)delta=CourtKite(ticks,delta);
        else if((keys&CombatInput.Roll)!=0)delta=(X*delta.z-Z*delta.x).normalized*8;
        if(delta.magnitude>(role==1?7:1.9f)){
            if(delta.x<-.5f)keys|=1;if(delta.x>.5f)keys|=2;if(delta.z>.5f)keys|=4;if(delta.z<-.5f)keys|=8;
        }
        if(spirit>=100&&dist<=7&&zone==null&&h.act!=6&&ticks%8==0)keys|=CombatInput.Ultra;
        else if(role==1&&Drawing&&h.act==5){
            if(h.phase<1)keys|=CombatInput.Skill;
        }else if(cd[1]<=0&&dist<(role==1?8f:3.6f)&&h.act==0&&ticks%4==0)keys|=CombatInput.Skill;
        else if(dist<(role==1?10:2.65f)){
            if(role==1?(Drawing?h.phase<1:h.act==0&&ticks%2==0):role==2?(!Has("H03")||h.act==0||h.act==2&&h.phase<1):DawnAutoBlade||ticks%8<3)keys|=CombatInput.LeftMouse;
        }
        ApplyCombat(new CombatInput{point=enemy.p,keys=keys,pressed=keys&~_lastAudit});_lastAudit=keys;
    }
    void WildMeasure(int hero,bool journey=false,bool eastern=false,int route41=-1){
        role=hero;UnityEngine.Random.InitState(_portMeasure?_portMeasureSeed:_dawnBudget?_dawnSeed:81741);StartRun(false,true);MeasureChoose();
        // In the eight-sailing story the real seed and its shops determine whether
        // a signature can be bought. Only the isolated discount fixture fixes its lot.
        if(_portMeasure&&_portEpisode==0&&wh.port.held==Relic.Mold)PortTestMold();
        DawnRouteVisit(0,0);
        float travel=0;
        int travelTicks=0;
        bool plan=journey&&(_portEpisode>0||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-mistRoute")>=0);
        void March(V destination,float radius,bool navigate){
            var trail=new WTrail();
            float start=wild.elapsed;
            while(Dist(h.p,destination)>radius&&mode==Mode.Fight){
                if(wild.elapsed>start+150)throw new System.Exception($"Travel timeout {h.p} -> {destination}, via {trail.aim}");
                if(navigate)WFollow(trail,destination,h.p);
                V v=WildApproach(h.p,navigate?trail.aim:destination);
                int keys=0;
                if(v.x<-.38f)keys|=1;if(v.x>.38f)keys|=2;if(v.z>.38f)keys|=4;if(v.z<-.38f)keys|=8;
                V was=h.p;
                ApplyCombat(new CombatInput{keys=keys,point=destination});
                Sim(1/120f);Sim(1/120f);travelTicks++;
                travel+=Dist(h.p,was);clock+=1/60f;
                fx.Clear();nums.Clear();
            }
            ApplyCombat(default);
            if(mode!=Mode.Fight)throw new System.Exception($"Travel failed {h.p} -> {destination}");
        }
        void Reach(int site,float radius){
            if(journey){
                WildCommand(0,7,Isles[site].p);
                March(Isles[site].p,radius,true);
                Debug.Log($"JOURNEY site={site} t={wild.elapsed:F1} phase={wild.phase} left={wild.left:F1} walked={travel:F0} hp={h.hp:F0} level={wh.level} pots={wh.pots}");
            }else h.p=Isles[site].p-Z*(radius>6?7:0);
        }
        void WaitForNext(){
            if(!journey){wild.left=.01f;WildStep(.05f);return;}
            Debug.Log($"JOURNEY regroup phase={wild.phase} guard={wild.guard} left={wild.left:F1} level={wh.level} t={wild.elapsed:F1}");
            int current=wild.phase;
            ApplyCombat(default);
            while(wild.phase==current&&mode==Mode.Fight){Sim(1/60f);clock+=1/60f;fx.Clear();nums.Clear();}
        }
        void StoryLanding(int id){
            if(_portEpisode==0||!PortCargo||PortOrder.Site(_port.planFar)!=id)return;
            if(PortDestination()<0)March(Isles[id].p,5.6f,true);
            WildAssert(PortDeliver(),"voluntary landing on existing itinerary "+id);
        }
        void VisitShop(int id){
            if((_dawnBudget||_portEpisode!=0)&&DawnShoppingNow&&System.Array.IndexOf(DawnLocations,id)>=0&&DawnOpen(id)&&DawnNear()<0){
                March(DawnSite(id),3.45f,true);
                if(DawnNear()<0)throw new System.Exception("cannot reach shop "+id);
            }
            DawnRouteVisit(0,id);
        }
        void Rest(int id){
            Reach(id,4);WildInteract();MeasureChoose();VisitShop(id);
            StoryLanding(id);
            for(int j=0;j<5&&wh.spent<wh.level/3;j++){WildInteract();MeasureChoose();}
            if(_portDeliveryTest&&id==2&&wh.port.delivery==0){
                WildAssert(PortCargo&&PortDeliver(),"voluntary stop at pine church");
            }
        }
        bool Fight(int id){
            if(id<32){
                Reach(id,12);
                if(plan&&id==13&&role==1){
                    var target=Isles[id].p;
                    Debug.Log($"MIST_CLIMB enter={h.p} pathBlocked={PathBlocked41(h.p,target)} shotBlocked={WildBlocked(h.p,target)}");
                    March(target,4.5f,true);
                    Debug.Log($"MIST_CLIMB arrived={h.p} pathBlocked={PathBlocked41(h.p,target)} shotBlocked={WildBlocked(h.p,target)}");
                }
                wild.sweep=0;WildStep(.01f);
            }
            var lead=mob.Find(e=>e.wildLead&&e.wildSite==id);
            if(lead==null){Debug.Log("SOLO missing "+id);return false;}
            int ticks=0,drinks=0,openings=0,isolated=0;
            var previousUses=(int[])uses.Clone();
            var previousDamage=(int[])amount.Clone();
            int lifts=0,cancels=0,readied=0,fullHits=0,partialHits=0,miss=0,interrupt=0;
            bool exposed=false;
            _lastAudit=0;
            while(lead.hp>0&&ticks<60*320&&wild.phase!=4){
                if(id<WildFirst){
                    if(!exposed&&lead.wildOpening>0)openings++;
                    exposed=lead.wildOpening>0;
                    bool escort=false;
                    foreach(var e in mob)if(e.wildSite==id&&!e.wildLead&&e.hp>0){escort=true;break;}
                    isolated=escort?0:isolated+1;
                }
                if(h.hp<h.max*.5f&&wh.pots>0&&wh.drink<=0){WildCommand(0,2,V.zero);drinks++;}
                var target=Nearest(h.p);
                Unit ward=wild.ward>0?mob.Find(e=>e.kind==3&&Live(e)):null;
                int oldAct=h.act,oldStrike=strikeIndex,oldHits=hits[0];float oldCharge=h.hammerCharge;
                AuditAttack(ward??(target!=null&&Dist(target.p,h.p)<4?target:lead),ticks,route41);
                float step=1/60f;if(hold>0){hold-=step;step*=.12f;}
                Sim(step*.5f);if(mode==Mode.Fight)Sim(step*.5f);
                if(_dawnBudget&&Art("hq2")){
                    if(oldAct!=2&&h.act==2)lifts++;
                    if(oldAct==2&&h.act!=2){
                        if(h.act!=1)cancels++;
                        else if(h.hammerCharge>=.999f)readied++;
                    }
                    if(oldAct==1&&oldStrike==0){
                        if(h.act!=1)interrupt++;
                        else if(strikeIndex>0){
                            if(oldHits==hits[0])miss++;
                            else if(oldCharge>=.999f)fullHits++;else partialHits++;
                        }
                    }
                }
                if(h.hp<=0){
                    if(_portMeasure&&_portExpectLoss)throw new PortDefeat(id);
                    throw new System.Exception($"Defeat at site {id} time={ticks/60f:F1} left={lead.hp:F0}");
                }
                if(journey){
                    clock+=step;
                    if(!_dawnBudget&&_portEpisode==0&&(id==9||id==19||id>=32)&&ticks%600==200)
                        WildShot($"journey-{id}-{ticks}");
                }
                fx.Clear();nums.Clear();ticks++;
            }
            Debug.Log($"SOLO role={role} site={id} hp={lead.max} L{wh.level} time={ticks/60f:F1} remain={lead.hp:F1} pot={drinks}");
            if(_dawnBudget){
                string line="";
                for(int i=0;i<4;i++)line+=" "+(uses[i]-previousUses[i])+"/"+(amount[i]-previousDamage[i]);
                if(Art("hq2"))Debug.Log($"DAWN_HAMMER site={id} lifts={lifts} cancels={cancels} full={readied} landedFull={fullHits} partial={partialHits} miss={miss} interrupted={interrupt}");
                Debug.Log($"DAWN_HITS site={id} gear={Gear.Installed} life={h.hp:f0} uses/damage{line}");
            }
            if(id<WildFirst)Debug.Log($"ENCOUNTER site={id} openings={openings} soloTail={isolated/60f:F1} waves={wild.active[id]-1}");
            if(lead.hp>0){Debug.Log($"SOLO_TIMEOUT {role} hp={h.hp} player={h.p} lead={lead.p} dist={Dist(h.p,lead.p)} act={h.act} state={h.phase} energy={spirit} count={uses[0]}/{uses[1]}/{uses[2]} mood={hammerState} active={wild.active[id]} blocked={WildBlocked(h.p,lead.p)} opts={wh.source}");return false;}
            for(int j=0;j<5&&mode==Mode.Fight;j++)Sim(.01f);
            if(id==34)return mode==Mode.Won;
            if(journey)March(wild.drops[id],3,false);else h.p=wild.drops[id];
            if(_portMeasure&&WildNearDrop()!=id){
                Debug.Log($"PORT_APPROACH site={id} player={h.p:F5} drop={wild.drops[id]:F5}");
                March(wild.drops[id],.55f,false);
            }
            WildCommand(0,1,V.zero);MeasureChoose();VisitShop(id);
            if(_portMeasure){
                PortObserve();
                WildAssert(WildTaken(id),"collected while walking "+id);
                StoryLanding(id);
            }
            ApplyCombat(default);
            if(id<32)for(int j=0;j<300&&mode==Mode.Fight;j++){Sim(1/60f);fx.Clear();nums.Clear();}
            return true;
        }
        if(_portMeasure&&_portPassage>0){
            PortSailProof(Fight,Rest,March,()=>travel,WaitForNext);
            Menu();return;
        }
        if(route41>=0){
            WildAssert(Fight(1),"pier departure");
            if(route41==0){
                Rest(12);March(new V(-85,0,-86),2,true);
                March(new V(-87,0,-76),1.5f,false);WildAssert(Fight(29),"warehouse");
                March(new V(-85,0,4),2,true);
            }else if(route41==1){
                Rest(2);March(new V(-88,0,-93),2,true);
                March(new V(-107,0,-84),1.3f,false);
                March(new V(-107,0,-71),1.3f,false);
                WildAssert(Floor41(h.p)>2.5f,"west climb");
                March(new V(-106,0,-63),1.3f,false);
                WildAssert(Fight(29),"west rear yard");
                Rest(5);March(new V(-109,0,10),2,true);
            }else{
                Rest(12);Rest(15);March(new V(-71,0,16),2,true);
                March(new V(-77,0,15),1,false);
                March(new V(-77,0,21),1,false);
                WildAssert(Floor41(h.p)>2.3f,"walk up terrace");
            }
            WildAssert(Fight(13),"forge claim");
            WildAssert(WildTaken(13),"forge supplies collected");
            Debug.Log($"PENINSULA route={route41} walked={travel:F0} time={wild.elapsed:F1} level={wh.level} hp={h.hp}");
            Menu();return;
        }
        // Story runs and the optional itinerary use only the visible forecast, never hidden
        // guards or future rings. The original itinerary remains reproducible.
        bool Divert(int id,float budget){
            if(!plan||FogTimeFor(Isles[id].p,budget))return false;
            if(PortOrderFocus&&PortOrder!=null&&(id==PortOrder.load||id==PortOrder.Site(_port.planFar)))return false;
            Debug.Log($"MIST_DIVERT site={id} guardKnown={WGuard} day={wild.phase/2+1} left={wild.left:F1} limit={wild.mist.arrival(Isles[id].p,wild.radius):F1}");
            return true;
        }
        foreach(int site in eastern?new[]{1,24,25,26,22,27,20,30,18}:new[]{1,3,4,13,11,9,8,17}){
            if(site==27&&Divert(site,35))continue;
            if(site==3)Rest(2);if(site==9)Rest(14);if(journey&&site==13)Rest(5);
            if(eastern&&site==24)Rest(12);if(eastern&&site==27)Rest(23);
            WildAssert(Fight(site),"clear "+site);
        }
        if(eastern)Rest(14);
        if(!journey)wild.reveal=true;Rest(wild.guard);WaitForNext();WildAssert(Fight(32),"survive first night");
        if(journey)Rest(12);
        if(_convoyRoute)WalkToConvoy(March);
        for(int i=1;i<32;i++)if(IsRaid(i))WildAssert(Fight(i),"counterattack "+i);
        Rest(14);
        foreach(int site in eastern?new[]{19,10,7,6,4}:new[]{19,28,20,26}){
            if(journey&&site==26){
                // A close-range campaign build can spend spare daylight on the
                // actual Guard temple. The ordinary timing control stays fixed.
                if((_defensiveRoute||_portEpisode>0)&&role==0&&Art("q0")&&wild.left>184&&!HasWildBit(wild.done,18)){
                    Debug.Log($"JOURNEY detour guard temple left={wild.left:F1}");
                    WildAssert(Fight(18),"guard temple before returning");
                }
                if(!Divert(23,4))Rest(23);
                else if(!WildPrayed(15)&&!Divert(15,3))Rest(15);
            }
            if((site==7||site==6||site==4||site==26)&&Divert(site,28)){
                int alt=site==7?11:site==6?13:site==4?29:FogTimeFor(Isles[16].p,26)?16:29;
                if(!HasWildBit(wild.done,alt)&&!Divert(alt,26))WildAssert(Fight(alt),"inland "+alt);
                continue;
            }
            WildAssert(Fight(site),"clear "+site);
        }
        if(eastern&&!Divert(2,4))Rest(2);
        if(!journey)wild.reveal=true;Rest(wild.guard);WaitForNext();WildAssert(Fight(33),"survive second night");
        Rest(wild.guard);WaitForNext();
        Debug.Log("SOLO_BUILD "+string.Join("/",got.ConvertAll(RewardName)));
        WildAssert(Fight(34),"normal damage finish "+hero);
        if(_portMeasure)PortRouteEnd();
        if(journey&&_portEpisode==0){Debug.Log($"JOURNEY total={wild.elapsed:F1} travel={travel:F0} marchSeconds={travelTicks/60f:F1} level={wh.level} weapon={hammerCount} blessings={godCount} body={wh.spent}");
            if(_dawnBudget){
                Debug.Log($"DAWN_LEDGER paid={Gear.paid} earned={Gear.earned} cash={Gear.cash} equip={Gear.Installed}");
                Menu();return;
            }
            WildShot("journey-won");
            _reviewTrail=true;WildShot("journey-path1");_trailDay=1;WildShot("journey-path2");
        }
        Menu();
    }
    int _lastAudit;
    void WildTempoAudit(){
        const float dt=1f/120;
        for(int hero=2;hero>=0;hero--){
            role=hero;
            UnityEngine.Random.InitState(81741);StartRun(false,true);MeasureChoose();
            float normal=MoveSpeed();
            ApplyCombat(new CombatInput{keys=4,point=Isles[1].p});
            for(int n=0;n<12;n++)Sim(dt);
            WildAssert(Mathf.Abs(MoveSpeed()-normal)<.001f,"tap unchanged "+role);
            for(int n=12;n<120;n++)Sim(dt);
            float road=MoveSpeed();
            WildAssert(Mathf.Abs(road-Mathf.Min(10,normal*wild.tuning.travelSpeedPercent*.01f))<.01f,"road speed "+role);
            ApplyCombat(default);Sim(dt);
            WildAssert(wh.travelRamp==0,"stop clears speed "+role);
            h.p=Isles[1].p-12*Z;wild.sweep=0;
            ApplyCombat(new CombatInput{keys=4,point=Isles[1].p});
            for(int n=0;n<120;n++)Sim(dt);
            WildAssert(wh.travelRamp==0&&MoveSpeed()==normal,"camp speed "+role);
            Debug.Log($"TRAVEL role={role} road={road:F3} battle={MoveSpeed():F3}");
            ApplyCombat(default);
        }
        var captain=mob.Find(e=>e.wildSite==1&&e.wildLead);
        int front=mob.FindAll(e=>e.wildSite==1&&e.vanguard).Count;
        WildAssert(captain!=null&&front>=1&&front<=wild.tuning.vanguardCount&&mob.Count==3+front,"first patrol");
        Debug.Log("FRONTLINE first camp extra="+front);
        void SlamNow(){
            captain.Start(5,1.68f);captain.move=0;captain.phase=.49f;
            Enemy(captain,dt);
        }
        h.p=captain.p-Z;h.iframe=0;float hp=h.hp;
        SlamNow();WildAssert(h.hp<hp&&captain.wildOpening==0,"standing hit gives no opening");
        ApplyCombat(new CombatInput{keys=2|CombatInput.Roll,pressed=CombatInput.Roll});
        Player(dt);SlamNow();
        WildAssert(h.dash>0&&captain.wildOpening>0,"roll through slam");
        float before=captain.hp;Hit(captain,100,0,h.p,0);
        WildAssert(before-captain.hp==100+wild.tuning.openingDamagePercent,"opening damage");
        WildLeash(captain,WildOpeningDuration(captain)+.1f);
        before=captain.hp;Hit(captain,100,0,h.p,0);
        WildAssert(captain.wildOpening==0&&before-captain.hp==100,"opening expires");
        captain.hp=captain.max*.58f;WildRetinue();WildRetinue();
        WildAssert(mob.Count==5+front&&wild.active[1]==2,"single camp flank");
        h.dash=0;ApplyCombat(default);h.p=Isles[3].p-Z*6;wild.sweep=0;
        for(int n=0;n<100;n++)Sim(dt);
        var hunter=mob.Find(e=>e.wildSite==3&&e.wildLead);
        hunter.hp=hunter.max*.6f;hunter.cool=0;WildRetinue();Enemy(hunter,dt);
        WildAssert(hunter.wildRushed&&hunter.move==1&&hunter.act==1,"telegraphed flank charge");
        h.p+=X*4;
        for(int n=0;n<131;n++)Sim(dt);
        WildAssert(hunter.wildOpening>0&&!WildCanRush(hunter,6),"sidestep charge opens once");
        h.p=Isles[4].p-Z*5;wild.sweep=0;ClearFX();
        for(int n=0;n<100;n++)Sim(dt);
        var keeper=mob.Find(e=>e.wildSite==4&&e.wildLead);
        keeper.hp=keeper.max*.6f;WildRetinue();WildRetinue();
        for(int n=0;n<84;n++)Sim(dt);
        var flag=mob.Find(e=>e.wildSite==4&&e.wildBanner);
        WildAssert(Live(flag)&&mob.FindAll(e=>!e.vanguard).Count==7&&keeper.wildOpening==0,"one shrine reserve");
        noticeT=0;
        WildShot("21-banner");
        keeper.Start(5,1.68f);Hit(flag,Mathf.CeilToInt(flag.hp),0,h.p,0);
        Sim(dt);WildAssert(keeper.wildOpening>0&&keeper.act==0&&keeper.stun>0,"standard interrupts slam");
        WildAssert(wild.ward==0&&wild.drops[4]==V.zero,"no premature drop or night ward");
        for(int n=0;n<24;n++)Sim(dt);
        WildShot("22-opening");
        WildNight(false);ApplyCombat(new CombatInput{keys=4});
        for(int n=0;n<120;n++)Sim(dt);
        WildAssert(wh.travelRamp==0&&!WildPunishable(boss)&&boss.wildOpening==0,"night untouched");
        Menu();
    }
    void WildAuditClicks(){
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        var last=RenderTexture.active;cam.targetTexture=target;
        try{
            role=0;Menu();cam.Render();
            ClickMenu(MenuEntry.Expedition);WildAssert(mode==Mode.Roster&&!oldTrial,"roster via menu");
            StageRoster();cam.Render();UIClick(W-RosterLeft-134,cy+374);
            WildAssert(wild!=null&&mode==Mode.Fight&&wh.source==-1&&Gear.Installed==0&&Gear.cash==DB.start,"deploy via button");
            wild.seed=FindLot("q1");_stallAuditTime=10;DawnPage(0);_stallAuditTime+=1;cam.Render();
            void MarketClick(Vector2 at){
                _stallAuditPointer=at;UIClick(cx-720+at.x,cy-425+at.y);
            }
            MarketClick(MerchAt(System.Array.IndexOf(_stockView,Token("q1"))));
            MarketClick(new Vector2(1253,762));WildAssert(wildClick!=0,"select, then buy");
            WildCommand(0,WildInput(),wildPoint);
            _stallAuditTime+=1.2f;cam.Render();_stallAuditTime=-1;_stallAuditPointer=null;
            WildAssert(wh.source==-1&&Art("q1")&&Gear.cash==DB.start-Token("q1").price,"equipped by click");
            wildPage=1;cam.Render();
            var tag=WLand(Isles[13].p);UIClick(tag.x,tag.y);
            int cmd=WildInput();WildCommand(0,cmd,wildPoint);
            WildAssert(cmd==7&&Dist(wild.pins[0],Isles[13].p)<1&&wild.ages[0]==120,"pin via map");
            wildPage=0;Finish(false);cam.Render();
            UIClick(cx+188,cy+226);WildAssert(_reviewTrail,"open trails");
            UIClick(cx+375,cy+311);WildAssert(!_reviewTrail,"close trails");
            UIClick(cx+245,cy+324);
            WildAssert(wild!=null&&wh.source==-1&&got.Count==0&&Art("q0")&&Art("d0")&&Gear.cash==DB.start&&!Gear.Carries(Token("q1").code),"again button");
            Menu();cam.Render();ClickMenu(MenuEntry.Court);StageRoster();
            UIClick(W-RosterLeft-134,cy+374);
            WildAssert(mode==Mode.Fight&&wild==null&&CourtStall&&mob.Count==0&&Gear.cash==DB.start,"court deploy with wallet");
            UIClick(cx+190,H-150);CourtFrame(.016f);
            WildAssert(!CourtStall&&round==1&&mob.Count>0&&Gear.cash==DB.start,"skip first stall without spending");
            Menu();
        }finally{cam.targetTexture=null;RenderTexture.active=last;RenderTexture.ReleaseTemporary(target);}
    }
    void WildAudit(){
        UnityEngine.Random.InitState(81741);
        WildShot("00-title");
        role=0;StartRun(false,true);
        WildAssert(wild!=null&&wh.source==-1&&_options.Count==0&&Art("q0")&&Art("d0"),"arrival");
        WildShot("01-weapons");
        void Select(string id){
            if(wh.source==-1){
                int stat=System.Array.FindIndex(stats,t=>t.id==id);
                if(stat>=0&&wh.spent<wh.level/3)WildCommand(0,DawnRequest(DawnOp.Body,stat),V.zero);
                return;
            }
            int k=_options.FindIndex(n=>n<catalog.Length?catalog[n].id==id:n<catalog.Length+stats.Length&&stats[n-catalog.Length].id==id);
            WildCommand(0,4+Mathf.Max(0,k),V.zero);
            WildAssert(wh.source==-1,"choose "+RewardName(got[got.Count-1]));
        }
        void Go(int id){
            h.p=Isles[id].p-Z*5;h.d=Z;h.act=0;h.iframe=3;wild.sweep=0;
            for(int n=0;n<37;n++)Sim(1/60f);
        }
        void Resolve(int id){
            var e=mob.Find(u=>u.wildSite==id&&u.wildLead);
            WildAssert(e!=null,"lead "+id);
            e.wait=0;Hit(e,Mathf.CeilToInt(e.hp),0,h.p,0);
            for(int k=0;k<5&&mode==Mode.Fight;k++)Sim(1/60f);
            if(id==34)return;
            WildAssert(wild.drops[id]!=V.zero,"drop "+id);
            h.p=wild.drops[id];WildCommand(0,1,V.zero);
        }
        WildAssert(Gear.cash==DB.start,"no forced purchases");WildShot("02-start");
        Pause();WildShot("02-pause");mode=Mode.Fight;
        Go(1);WildShot("03-camp");Resolve(1);int xp0=wh.xp;
        WildCommand(0,1,V.zero);WildAssert(xp0==wh.xp,"no duplicate claim");
        Go(2);WildCommand(0,1,V.zero);WildShot("04-church");
        Go(3);Resolve(3);
        Go(4);WildShot("05-shrine");Resolve(4);
        WildShot("06-bless");
        var stable=_options.ToArray();WildCommand(0,3,V.zero);WildCommand(0,1,V.zero);
        WildAssert(System.Linq.Enumerable.SequenceEqual(stable,_options),"no reroll");Select("L02");
        Go(5);WildCommand(0,1,V.zero);WildAssert(wild.reveal,"tower");WildShot("07-tower");
        wildPage=1;WildShot("08-atlas");wildPage=0;
        bool hasTrader=Posted(13);
        WildAssert(!DawnOpen(13),"forge never trades before a clear");
        Go(13);Resolve(13);
        WildAssert(Gear.earned>=DB.forge&&WildTaken(13)&&wh.source==-1&&DawnOpen(13)==hasTrader,"forge commerce and supplies follow the posted road");
        Go(14);WildCommand(0,1,V.zero);DawnPage(-1);DawnTab(2);WildShot("09-body");wildPage=0;Select("AS");
        Go(11);Resolve(11);Select("W01");
        Go(9);WildShot("10-fort");Resolve(9);
        Go(8);Resolve(8);Go(17);Resolve(17);
        Go(29);
        var deferred=mob.Find(u=>u.wildSite==29&&u.wildLead);
        Hit(deferred,Mathf.CeilToInt(deferred.hp),0,h.p,0);Sim(1/60f);
        V pending=wild.drops[29];
        WildAssert(pending!=V.zero&&!WildTaken(29),"deferred claim");
        // Stream the scenery away and back without advancing combat time.
        var start=h.p;int count=jobs.Count;
        uint done=wild.done;ulong taken=wh.taken;
        var kit=got.ToArray();
        jobs.Add(new Job{kind=3,p=start+Y*.86f,d=X,delay=.25f});
        h.p=Isles[0].p;WildView(0);DrawFX(0);
        h.p=start;WildView(0);DrawFX(0);
        WildAssert(jobs.Count==count+1&&jobs[count].p==start+Y*.86f&&jobs[count].delay==.25f,"streaming preserves a distant projectile");
        jobs.RemoveAt(count);
        WildAssert(wild.done==done&&wh.taken==taken&&wild.drops[29]==pending&&
            System.Linq.Enumerable.SequenceEqual(kit,got),"streaming preserves cleared encounters, gear and unclaimed drops");
        Go(wild.guard);WildCommand(0,1,V.zero);Select("CR");
        wildPage=2;WildShot("11-stats");wildPage=3;WildShot("12-talent");wildPage=0;
        WildAssert(wh.level>=6&&wh.spent==2,"first day growth");
        wild.left=1;WildStep(.2f);WildShot("13-circle");
        WildCommand(0,7,Isles[4].p);wildPage=1;
        wild.left=.001f;WildStep(.02f);
        WildAssert(wildPage==0&&wild.ages[0]==0,"clear travel pins at night");
        WildAssert(wild.phase==1,"first night");Go(wild.guard);WildShot("14-night");
        Hit(boss,Mathf.RoundToInt(boss.max*.35f),0,h.p,0);
        WildRetinue();WildAssert(wild.ward==0&&mob.Count==2,"fort reduces first wave");
        Hit(boss,Mathf.RoundToInt(boss.max*.36f),0,h.p,0);WildRetinue();
        for(int k=0;k<34;k++)Sim(1/60f);
        var escort=mob.Find(u=>u.kind==3&&u.wildSite==32);
        WildAssert(wild.ward>0&&escort!=null,"guardian raised");
        float life=boss.hp;Hit(boss,100,0,h.p,0);
        WildAssert(Mathf.Abs((life-boss.hp)-(100-wild.tuning.wardReductionPercent))<1,"guard damage reduction");
        WildShot("14-ward");
        wh.pots=0;Hit(escort,Mathf.CeilToInt(escort.hp),0,h.p,0);Sim(.016f);
        WildAssert(wild.ward==0&&wh.pots==1,"break guardian and restore");
        Resolve(32);Select("D04");
        WildAssert(wild.phase==2&&wild.raids!=0,"second day invasions");
        WildAssert(!IsRaid(29)&&!WildTaken(29)&&wild.drops[29]==pending,"no raid over old drop");
        wildPage=1;WildShot("15-second");wildPage=0;
        h.p=pending;WildCommand(0,1,V.zero);
        WildAssert(WildTaken(29),"claim on following day");
        for(int j=1;j<32;j++)if(IsRaid(j)){Go(j);Resolve(j);Select("W08");}
        Go(19);WildShot("16-beast");Resolve(19);Select("W10");
        Go(20);WildShot("17-lava");Resolve(20);Select("F03");
        Go(28);Resolve(28);Go(26);Resolve(26);
        Go(23);WildCommand(0,1,V.zero);Select("HP");
        wild.left=.01f;WildStep(.1f);WildAssert(wild.phase==3,"second night");
        Go(wild.guard);Resolve(33);WildAssert(wild.phase==4,"prepare");
        while(wh.spent<wh.level/3){int old=wh.spent;WildCommand(0,1,V.zero);Select("ATK");WildAssert(wh.spent>old,"banked upgrade");}
        WildAssert(S("HP")==NextWildExpected(0)&&S("ATK")==NextWildExpected(1),"stat stacks");
        wild.left=.01f;WildStep(.1f);
        for(int n=0;n<50;n++)Sim(1/60f);
        WildAssert(wild.phase==5&&h.p.z>300,"final crossing");WildShot("18-final");
        Resolve(34);WildAssert(mode==Mode.Won,"finish");WildShot("19-result");
        Menu();WildAssert(wild==null&&h==null,"teardown");
        for(int n=1;n<=2;n++){
            role=n;StartRun(false,true);Select("");Go(1);WildShot("20-hero"+n);
            WildAssert(wh.level==1&&got.Count==0&&Gear.Installed==0&&Gear.paid==0&&Gear.open[0]==1,"clean restart "+n);
            h.iframe=0;Hurt(900,h.p);Sim(.016f);WildAssert(mode==Mode.Lost,"defeat "+n);Menu();
        }
        StartRun();WildAssert(wild==null&&mob.Count>0,"trial remains");Menu();
        if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)WildAuditClicks();
        WildTempoAudit();
        float NextWildExpected(int n)=>stats[n].AtLevel(role,levels[stats[n].id])+(wh.level-1)*(n==0?4:2);
    }
}
