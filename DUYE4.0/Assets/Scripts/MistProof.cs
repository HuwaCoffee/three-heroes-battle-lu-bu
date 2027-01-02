using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using System.IO;

public partial class Ash
{
    // Deterministic geometry checks. No game RNG calls, sim ticks or rendering.
    void MistGeometryAudit(){
        var w=new WildState();
        int courses=0;
        int[] least={32,32},most={0,0},sum={0,0};
        float fast=0;
        var masks=new System.Collections.Generic.HashSet<uint>();
        for(int n=1;n<=128;n++)foreach(int guard in NightSites)for(int d=0;d<=2;d+=2){
            w.phase=d;w.seed=7919*n;w.guard=guard;
            w.left=d==0?w.tuning.firstDaySeconds:w.tuning.secondDaySeconds;
            w.course.Begin(w);
            var initial=w.mist.goal;
            for(int r=0;r<2;r++){
                int count=0;
                uint mask=0;
                for(int i=0;i<Isles.Length;i++){
                    V point=Isles[i].p;
                    if(r==0&&w.inFog(point))throw new System.Exception("mist on landing "+i);
                    if(w.mist.toSafety(point)>0)continue;
                    count++;mask|=1u<<i;
                }
                if(r==0)masks.Add(mask);
                least[r]=Min(least[r],count);most[r]=Max(most[r],count);sum[r]+=count;
                w.left=Max(0,w.left-w.mist.wait-w.mist.travel-.001f);w.course.Sample(w);
            }
            w.left=w.course.day;w.course.Begin(w);
            if(initial!=w.mist.goal)throw new System.Exception("unstable forecast");
            for(int k=0;k<480;k++){
                float oldR=w.radius;
                V old=w.mist.center;
                var before=w.mist;
                w.left=w.course.day*(479-k)/480;
                w.course.Sample(w);
                float drift=Dist(w.mist.center,old);
                if(drift+w.radius>oldR+.001f||w.inFog(Isles[guard].p)||
                    Dist(w.mist.center,w.mist.goal)+w.mist.goalRadius>w.radius+.001f)
                    throw new System.Exception("ring reversed #"+w.seed+" t="+k);
                if(before.round==w.mist.round&&before.moving&&before.goal!=w.mist.goal)
                    throw new System.Exception("target moved");
                fast=Max(fast,(drift+oldR-w.radius)*480/w.course.day);
            }
            if(w.radius!=WatchRadius||Dist(w.mist.center,Isles[w.guard].p)>.01f)
                throw new System.Exception("last disc missed the watch");
            courses++;
        }
        Debug.Log($"MIST_SAMPLE runs={courses} layouts={masks.Count} accessible1={least[0]}-{most[0]} mean1={sum[0]/(float)courses:F2} accessible2={least[1]}-{most[1]} mean2={sum[1]/(float)courses:F2} fastest={fast:F3}");
        WildAssert(masks.Count>40&&least[0]>most[1]&&least[1]>0,"nested, reproducible and distinct routes for both days and all five watches");
        var defaults=new WildTuning();
        defaults.MigrateTravelAndCombat();
        WildAssert(MistRule.Valid(defaults.mistRounds),"legacy tuning receives three mist rounds");
        defaults.mistRounds[2].moveSeconds=0;
        WildAssert(!MistRule.Valid(defaults.mistRounds),"reject instantaneous changes");
        w.phase=2;w.left=w.tuning.secondDaySeconds=240;w.course.Begin(w);
        WildAssert(w.mist.wait>0&&w.mist.wait<240,"shortened clock scales wait");
        w.left=.01f;w.course.Sample(w);
        WildAssert(w.mist.moving&&w.radius>18&&w.radius<18.1f,"shortened clock ends at the same arena");
    }

    void TideAudit(){
        MistGeometryAudit();
        UnityEngine.Random.InitState(81741);role=0;StartRun(false,true);
        var w=wild;
        bool Press(KeyCode k){
            _auditTap=k;
            try{MenuInput();return PauseForJournal();}
            finally{_auditTap=null;}
        }
        void TimeLeft(float left){
            w.left=left;w.course.Sample(w);
            Debug.Log($"MIST_PHASE seed={w.seed} phase={w.phase} left={left:F2} guard={w.guard} round={w.mist.round} center={w.fogCenter} r={w.radius:F2} target={w.mist.goal} to={w.mist.goalRadius:F1} wait={w.mist.wait:F2} move={w.mist.travel:F2}");
        }
        void ShowMap(string file){
            if(wildPage!=1)VisitPage(Leaf.Map);
            WildShot(file);
        }
        WildAssert(w.left==480&&w.mist.round==1&&w.mist.wait==75&&!WGuard,"first forecast immediately available, watch hidden");
        WildShot("00-shore");
        WildAssert(Press(KeyCode.Tab)&&!Press(KeyCode.M)&&MovingAtlas,"Tab pauses, M resumes, attack input stays captured");
        TimeLeft(480);WildShot("01-open");
        WildAssert(Press(KeyCode.Escape)&&CurrentLeaf==Leaf.Blessings,"Esc restores the paused journal page");
        Press(KeyCode.Escape);
        WildAssert(!Press(KeyCode.M)&&MovingAtlas,"quick map is live");
        var mapKeys=AtlasWalk(4|CombatInput.LeftMouse|CombatInput.Roll|CombatInput.Skill);
        WildAssert(mapKeys.keys==4&&mapKeys.pressed==0,"map accepts walking without an action");
        int risk=1;
        for(int i=2;i<32;i++)if(w.mist.toSafety(Isles[i].p)>w.mist.toSafety(Isles[risk].p))risk=i;
        V edge=Isles[risk].p;
        float crossing=w.mist.arrival(edge,w.radius);
        Debug.Log($"MIST_SIGN site={risk} name={Isles[risk].name} arrives={crossing:F2}");
        WildAssert(crossing>75&&crossing<180&&float.IsPositiveInfinity(w.mist.arrival(Isles[w.guard].p,w.radius)),
            "future edge has a deadline, watch has none");
        var mouse=WLand(edge);UIClick(mouse.x,mouse.y);
        WildAssert(!PauseForJournal()&&WFlag(0)&&Dist(w.pins[0],edge)<1&&!mouseAim&&!_attackPressed,"map click marks a real destination without attacking");
        WildShot("02-pin");
        TimeLeft(406);float radius=w.radius,age=w.ages[0];
        for(int tick=0;tick<240;tick++){
            if(PauseForJournal())throw new System.Exception("map halted simulation");
            Sim(1/60f);clock+=1/60f;
        }
        WildAssert(MovingAtlas&&w.mist.moving&&w.left<402.1f&&w.radius<radius-2&&w.ages[0]<age-3.9f,
            "one open map ticks through warning, shrink, and pin expiry clock");
        TimeLeft(345);WildShot("03-approach");
        TimeLeft(320);WildShot("04-drift");
        using(var stream=new MemoryStream()){
            var cursor=new BinaryWriter(stream);w.mist.Write(cursor);cursor.Flush();stream.Position=0;
            var other=MistFront.Read(new BinaryReader(stream),w.radius);
            WildAssert(other.center==w.fogCenter&&other.goal==w.mist.goal&&other.goalRadius==w.mist.goalRadius&&
                other.round==w.mist.round&&other.countdown==w.mist.countdown&&other.damage==w.mist.damage&&
                other.arrival(edge,w.radius)==w.mist.arrival(edge,w.radius),"late join reconstructs both edges and site ETA");
        }
        TimeLeft(480-crossing+.25f);
        h.p=edge;w.bleed=0;w.sweep=99;h.iframe=0;
        float hp=h.hp;
        WildStep(.02f);
        WildAssert(h.hp==hp&&!w.inFog(edge)&&w.mist.toSafety(edge)>0,"no damage on the unsafe side of the forecast alone");
        WildShot("05-edge-map");
        PreviousPage();noticeT=0;WildShot("06-edge-ground");
        VisitPage(Leaf.Map);w.bleed=0;WildStep(.5f);CheckMapDanger();
        WildAssert(w.inFog(edge)&&h.hp<hp&&MovingAtlas,"edge crossing matches timer and mist ticks allow map access");
        WildShot("07-outside-map");
        PreviousPage();noticeT=0;WildShot("08-outside-ground");
        h.p=Isles[12].p;h.iframe=0;VisitPage(Leaf.Map);
        Hurt(3,h.p);CheckMapDanger();
        WildAssert(wildPage==0&&_trailCount==0,"enemy damage returns directly to combat without a stale page");
        WildCommand(0,ClearFieldPin,V.zero);h.hp=h.max;h.iframe=0;ClearFX();
        TimeLeft(300);
        WildAssert(!WGuard&&w.mist.round==2&&w.mist.wait==75&&w.radius==244,"first stop is visible before watch reveal");
        WildInteract();
        WildAssert(WGuard&&HasWildBit(w.towers,12),"tower can still reveal the watch early");
        ShowMap("09-hold");PreviousPage();
        w.reveal=false;TimeLeft(240.03f);WildStep(.05f);
        WildAssert(w.reveal,"automatic half-day reveal");
        TimeLeft(170);ShowMap("10-second");
        TimeLeft(130);ShowMap("11-final");
        h.p=Isles[7].p;WildShot("11b-return");
        UIClick(cx-720+66+845+48+196,cy-425+102+611);
        WildAssert(wildClick==7&&wildPoint==Isles[w.guard].p,"last round offers the real watch instead of an unsafe automatic errand");
        WildCommand(0,WildInput(),wildPoint);
        h.p=Isles[w.guard].p+Z*4;
        TimeLeft(40);ShowMap("12-last");
        TimeLeft(1);ShowMap("13-join");
        int first=w.guard,stock=wh.pots;
        h.p=Isles[first].p+X*17.9f;
        V rim=h.p;
        WildStep(1.01f);
        WildAssert(wh.pots==stock&&h.p==rim,"standing on the safe rim keeps the potion and position");
        WildAssert(w.phase==1&&w.radius==18&&w.mist.round==0&&w.fogCenter==Isles[first].p&&!WFlag(0)&&wildPage==0,
            "night only at zero clears preview and pins");
        ShowMap("14-night");
        WildAssert(!MovingAtlas&&PauseForJournal(),"night map remains paused in solo");
        PreviousPage();WildAdvance(WildFirst);
        WildAssert(w.phase==2&&w.left==480&&w.guard!=first&&w.mist.round==1&&w.radius==ShoreRadius&&!w.reveal,"second day opens a new route");
        TimeLeft(480);ShowMap("15-morning");
        TimeLeft(208);ShowMap("16-road");
        h.p=Isles[w.guard].p+X*19;stock=wh.pots;
        TimeLeft(.01f);WildStep(.02f);
        WildAssert(wh.pots==stock-1&&!w.inFog(h.p),"missed watch recalls once at a cost of one potion");
        WildAssert(w.phase==3&&wildPage==0&&w.fogCenter==Isles[w.guard].p,"second night uses its own watch");
        WildAdvance(WildSecond);
        WildAssert(w.phase==4&&w.mist.round==0&&!w.inFog(edge)&&w.left==45,"no daylight forecast in final preparation");
        w.left=.01f;WildStep(.02f);
        WildAssert(w.phase==5&&w.radius==19&&w.fogCenter==WildFinal&&!w.inFog(h.p),"finale arena preserved");
        Menu();StartRun(false,true);
        WildAssert(wild!=w&&wild.phase==0&&wild.mist.round==1&&!WFlag(0)&&wildPage==0&&!wild.reveal,"clean restart");
        Menu();
    }

    // Three staged shots for the review reel. Only available to the batch audit.
    // Clock, edges, mouse hit tests, exposure and the actual night transition
    // all use the game code. Cuts move the hero between the shore, shrine and tower.
    Vector2? _tidePointer;
    System.Collections.IEnumerator TideShow(){
        bool sample=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-quickShow")>=0;
        const int fps=30,total=1170,cut=318,tower=540;
        int w=Screen.width,ht=Screen.height;
        var saved=cam.targetTexture;var active=RenderTexture.active;
        var target=RenderTexture.GetTemporary(w,ht,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,Max(1,QualitySettings.antiAliasing));
        var tex=new Texture2D(w,ht,TextureFormat.RGB24,false);
        using var track=new StreamWriter(Path.Combine(_auditRoot,"cues.tsv"));
        bool silent=muted;
        cam.targetTexture=target;muted=false;
        _filmCue=(name,pitch,gain,pan)=>track.WriteLine(System.FormattableString.Invariant($"{_filmFrame}\t{name}\t{pitch:F4}\t{gain:F4}\t{pan:F4}"));
        try{
            UnityEngine.Random.InitState(81741);role=0;StartRun(false,true);
            WildView(.016f);cam.Render();
            var wld=wild;
            bool hit=false,escaped=false,arrived=false;
            for(_filmFrame=0;_filmFrame<total;_filmFrame++){
                int f=_filmFrame;clean=f<60;
                if(f==60){VisitPage(Leaf.Map);cam.Render();Play("Click",.46f);}
                if(f>=60&&f<cut){
                    _tidePointer=Vector2.Lerp(WLand(h.p),WLand(Isles[7].p),SmoothStep(0,1,(f-89)/39f));
                    if(f==141){
                        var p=_tidePointer.Value;UIClick(p.x,p.y);
                        int cmd=WildInput();WildCommand(0,cmd,wildPoint);
                        WildAssert(WFlag(0)&&Dist(wld.pins[0],Isles[7].p)<1,"film pin follows the threatened shrine");
                    }
                }
                if(f==cut){
                    PreviousPage();_tidePointer=null;h.p=Isles[7].p;h.d=(X-Z).normalized;
                    focus=Surface41(h.p)+Z*.8f;h.v=V.zero;wld.sweep=12;noticeT=0;
                    Debug.Log($"MIST_TAKE edge={wld.mist.arrival(h.p,wld.radius):F2} at={h.p}");
                }
                if(f==tower){
                    WildAssert(hit&&escaped,"real-time crossing, then escape using movement");
                    h.p=Isles[12].p;h.v=V.zero;h.d=Z;focus=Surface41(h.p)+Z*.8f;
                    WildInteract();VisitPage(Leaf.Map);_tidePointer=new Vector2(-100,-100);
                }
                int speed=f>=120&&f<cut?18:f>=tower&&wld.phase==0?20:1;
                int keys=f>=73&&f<101?4:f>=483&&f<tower?10:0;
                if(f>=60)for(int j=0;j<speed*4;j++){
                    ApplyCombat(MovingAtlas?AtlasWalk(keys):new CombatInput{keys=keys});
                    Sim(1f/120);
                    if(wld.phase!=0&&speed>1){_tidePointer=null;break;}
                }
                clock+=1f/fps;
                if(f>=cut&&f<tower){
                    if(h.hp<h.max&&wld.inFog(h.p))hit=true;
                    if(hit&&!wld.inFog(h.p))escaped=true;
                }
                if(wld.phase==1&&!arrived){arrived=true;Debug.Log("MIST_WATCH frame="+f);}
                if(f%30==0)Debug.Log($"MIST_TAKE frame={f} left={wld.left:F1} round={wld.mist.round} moving={wld.mist.moving} pos={h.p} hp={h.hp} map={MovingAtlas}");
                if(!sample||f%30==0||f==325||f==466||f==535){
                    WildView(1f/fps);h.rig.Pose(h,timer);
                    foreach(var e in mob)if(e.wait<=0)e.rig.Pose(e,timer);
                    DrawFX(1f/fps);cam.Render();
                    RenderTexture.active=target;
                    GL.PushMatrix();
                    GL.LoadPixelMatrix(0,W,H,0);
                    if(f<60){
                        Box(0,0,W,H,A(RelicInk,.58f));
                        RuneLine(cx-319,cy-99,638,RelicBrass);
                        ForgeText("渡夜    /    逐雾",cx-401,cy-88,802,94,48,RelicText,0,4);
                        ForgeText("八分钟白昼    ·    三轮收圈",cx-400,cy+6,800,61,25,RelicLight,0,1.3f);
                        RuneLine(cx-319,cy+83,638,RelicBrass);
                    }else if(MovingAtlas){
                        float l=cx-578,t=cy-310;
                        Box(l,t,164,35,A(RelicInk,.91f));
                        WOneLine(speed>1?"地图   /   "+speed+" 倍速":"地图   /   原速",l,t,164,35,18,RelicLight,0,true);
                        if(f<cut)StallProofCursor();
                    }else{
                        WOneLine(wld.phase==1?"第一夜   /   原速":"冰神殿   /   原速",38,149,250,40,20,RelicLight,1,true);
                    }
                    float edge=Min(Min(f,total-1-f),Min(Abs(f-60),Min(Abs(f-cut),Abs(f-tower))));
                    if(edge<8)Box(0,0,W,H,A(Color.black,1-edge/8f));
                    GL.PopMatrix();
                    tex.ReadPixels(new Rect(0,0,w,ht),0,0);tex.Apply();
                    File.WriteAllBytes(Path.Combine(_auditRoot,$"f{f:D4}.jpg"),tex.EncodeToJPG(96));
                }
                if(f%12==11)yield return null;
            }
            WildAssert(arrived&&wld.phase==1&&!MovingAtlas,"day closes at zero on camera");
            Debug.Log("MIST_SHOW_PASS "+total+" frames");
        }finally{
            _tidePointer=null;_filmCue=null;muted=silent;clean=false;
            cam.targetTexture=saved;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);Destroy(tex);
        }
    }

}
