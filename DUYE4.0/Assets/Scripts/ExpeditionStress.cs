using System;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine;
using V=UnityEngine.Vector3;
using Watch=System.Diagnostics.Stopwatch;

public partial class Ash
{
    // Only the batch audit creates synthetic encounters. Normal spawn limits,
    // simulation steps, and network snapshots stay unchanged.
    const float StressSpacing=2.399963f;
    void RefillThreats(int total,int rings,V center,ref int next){
        while(jobs.Count<total){
            int n=next++;
            V d=Dir(n*StressSpacing);
            bool mark=rings>0 && n%Mathf.Max(1,total/rings)==0;
            float age=(n*47%251)/251f;
            if(mark)jobs.Add(new Job{kind=4,p=center+d*(3+6*age),delay=.15f+age*.84f,r=1.43f});
            else jobs.Add(new Job{kind=3,p=center+d*(2.35f+8*age)+Y*.86f,d=-d,delay=2.2f});
        }
    }
    void SetupStressEncounter(int foes,int site){
        WildSweep();ClearFX();UnityEngine.Random.InitState(81741);
        wild.phase=site==WildEnd?5:0;wild.left=300;wild.sweep=1000;wild.radius=800;
        h.p=WildHome(site);h.d=Z;focus=h.p+Z*.8f;h.hp=h.max;h.iframe=3;
        clock=timer=shake=shakeZoom=flash=hold=flare=0;
        for(int i=0;i<foes;i++){
            int k=i%9==4?3:i%3==0?2:1;
            V p=WildBound(h.p+Dir(i*StressSpacing)*(3f+7f*((i*37)%71)/71f));
            var u=new Unit(k,p){wildSite=site,cycle=1,hp=5000,max=5000,d=(h.p-p).normalized,cool=(i%24)*.049f};
            mob.Add(u);
        }
    }

    void WildStress(Action flush){
        h.p=Isles[9].p-Z*6;
        SampleEncounter(flush,"fort",live:true);
        WildNight(true);boss.hp=boss.max*.28f;
        SampleEncounter(flush,"retinue",live:true);
        SampleEncounter(flush,"empty");
        SampleEncounter(flush,"crowd",32);
        SampleEncounter(flush,"arrows",0,128);
        SampleEncounter(flush,"mix",32,128);
        SampleEncounter(flush,"runic",32,128,12);
        SampleEncounter(flush,"bridge",32,128,site:13);
        SampleEncounter(flush,"barrage",0,1024);
        SampleEncounter(flush,"volleys",32,512);
        SampleEncounter(flush,"twice",64,512);
        SampleEncounter(flush,"extreme",128,1024);
    }

    void SampleEncounter(Action flush,string label,int foes=0,int threats=0,int rings=0,int site=WildEnd,bool live=false){
        if(!live)SetupStressEncounter(foes,site);
        const int warmup=48,samples=240;
        const float frame=1f/60;
        int next=0,units=0,active=0,collections=0;
        long sim=0,view=0,pose=0,effects=0,start=0;
        var cpu=new double[samples];
        double msPerTick=1000.0/Watch.Frequency;
        for(int i=-warmup;i<samples;i++){
            if(i==0){
                flush();collections=GC.CollectionCount(0);
                start=Watch.GetTimestamp();
            }
            if(!live)RefillThreats(threats,rings,h.p,ref next);
            h.iframe=3;clock+=frame;
            long begin=Watch.GetTimestamp();
            Sim(frame/2);Sim(frame/2);
            long afterSim=Watch.GetTimestamp();
            WildView(frame);
            long afterView=Watch.GetTimestamp();
            h.rig.Pose(h,timer);
            foreach(var u in mob)if(u.wait<=0)u.rig.Pose(u,timer);
            long afterPose=Watch.GetTimestamp();
            DrawFX(frame);
            long end=Watch.GetTimestamp();
            cam.Render();
            if(i<0)continue;
            units+=mob.Count;active+=jobs.Count;
            sim+=afterSim-begin;view+=afterView-afterSim;
            pose+=afterPose-afterView;effects+=end-afterPose;
            cpu[i]=(end-begin)*msPerTick;
        }
        flush();
        double scale=msPerTick/samples;
        double mean=(Watch.GetTimestamp()-start)*scale;
        collections=GC.CollectionCount(0)-collections;
        Array.Sort(cpu);
        long signature=0;
        unchecked{
            foreach(var e in mob)signature=signature*31+e.p.GetHashCode()+e.phase.GetHashCode()+e.act;
            foreach(var j in jobs)signature=signature*31+j.p.GetHashCode()+j.delay.GetHashCode()+j.kind;
        }
        Debug.Log($"STRESS {label} enemies={units/(float)samples:F1} jobs={active/(float)samples:F1} ms={mean:F3} "+
            $"sim={sim*scale:F3} view={view*scale:F3} pose={pose*scale:F3} fx={effects*scale:F3} "+
            $"prepareP95={cpu[samples*95/100-1]:F3} gc={collections} hash={signature:X}");
    }

    // One game step per engine frame. A one-pixel fence keeps this headless
    // camera from queuing a whole encounter before the GPU has caught up.
    IEnumerator WildPace(){
        if(!SystemInfo.supportsAsyncGPUReadback)throw new NotSupportedException("GPU readback required for -wildPace");
        const int warmup=60,samples=240;
        const float step=1f/60;
        double msPerTick=1000.0/Watch.Frequency;
        var intervals=new double[samples];
        var previousTarget=cam.targetTexture;
        var previousSurface=RenderTexture.active;
        int limit=Application.targetFrameRate;
        bool enabledBefore=cam.enabled;
        var target=RentBenchmarkTarget();
        var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
        void Flush(){
            RenderTexture.active=target;
            pixel.ReadPixels(new Rect(0,0,1,1),0,0);
            RenderTexture.active=previousSurface;
        }
        try{
            Application.targetFrameRate=-1;
            cam.targetTexture=target;cam.enabled=false;cam.Render();Flush();
            role=0;_viewPitch=48;_classicView41=true;_viewScale=1;
            UnityEngine.Random.InitState(81741);StartRun(false,true);MeasureChoose();
            Debug.Log($"PACE {SystemInfo.graphicsDeviceName} {target.width}x{target.height} {_graphicsPreset} samples={samples}");
            yield return null;
            foreach(var scene in new (string label,int foes,int bolts,int marks,int site)[]{
                ("arrows",0,128,0,WildEnd),("barrage",0,1024,0,WildEnd),("mix",32,128,0,WildEnd),
                ("runic",32,128,12,WildEnd),("bridge",32,128,0,13),("twice",64,512,0,WildEnd),
                ("extreme",128,1024,0,WildEnd),("barrageAgain",0,1024,0,WildEnd)
            }){
                SetupStressEncounter(scene.foes,scene.site);
                AsyncGPUReadbackRequest last=default;
                int next=0,over=0,collections=0,active=0;
                long start=0;
                for(int i=-warmup;i<samples;i++){
                    if(i==0){Flush();collections=GC.CollectionCount(0);start=Watch.GetTimestamp();}
                    long tick=Watch.GetTimestamp();
                    RefillThreats(scene.bolts,scene.marks,h.p,ref next);
                    h.iframe=3;clock+=step;
                    Sim(step/2);Sim(step/2);WildView(step);h.rig.Pose(h,timer);
                    foreach(var u in mob)if(u.wait<=0)u.rig.Pose(u,timer);
                    DrawFX(step);cam.Render();
                    var request=AsyncGPUReadback.Request(target,0,0,1,0,1,0,1);
                    if(i>-warmup&&!last.done){
                        last.WaitForCompletion();
                        if(last.hasError)throw new InvalidOperationException("GPU readback failed");
                    }
                    last=request;
                    yield return null;
                    if(i<0)continue;
                    if(i==samples-1)Flush();
                    intervals[i]=(Watch.GetTimestamp()-tick)*msPerTick;
                    if(intervals[i]>1000.0/60)over++;
                    active+=jobs.Count;
                }
                double mean=(Watch.GetTimestamp()-start)*msPerTick/samples;
                collections=GC.CollectionCount(0)-collections;
                Array.Sort(intervals);
                Debug.Log($"PACE {scene.label} jobs={active/(float)samples:F1} ms={mean:F3} "+
                    $"p95={intervals[samples*95/100-1]:F3} overBudget={over}/{samples} gc={collections}");
                yield return null;
            }
        }finally{
            cam.enabled=enabledBefore;cam.targetTexture=previousTarget;
            RenderTexture.active=previousSurface;RenderTexture.ReleaseTemporary(target);
            Destroy(pixel);Application.targetFrameRate=limit;
        }
    }
}
