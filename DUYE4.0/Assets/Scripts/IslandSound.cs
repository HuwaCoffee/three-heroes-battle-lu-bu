using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Long assets stream from the build. Only the two ends of a transition
    // need to decode together. A returning score resumes at its saved sample.
    static readonly string[] loopKeys={"Title","Traverse","Raid","Crown","Siege","LastKing","Tide","Pines","Embers"};
    const int FirstBed=6, Sea=6, Woods=7, FireBed=8;
    readonly AudioSource[] loops=new AudioSource[loopKeys.Length];
    readonly float[] blends=new float[loopKeys.Length];
    readonly int[] offsets=new int[loopKeys.Length];
    Dictionary<string,AudioClip> clips=new();
    AudioSource[] voices=new AudioSource[16];
    readonly float[] cueLevels=new float[16];
    readonly float[] protectedUntil=new float[16];
    readonly Dictionary<string,float> cueTimes=new();
    int voice,scoreIndex,bedIndex=-1,stepPhase=-1,stepCycle;
    float volume=.72f, scanAt, combatUntil, duckUntil, duckMix, footAt;
    string ActiveScore=>loopKeys[scoreIndex];
    string ActiveBed=>bedIndex<0?null:loopKeys[bedIndex];
    float ScoreLevel{
        get{float peak=0;for(int i=0;i<FirstBed;i++)peak=Max(peak,loops[i].volume);return peak;}
    }
    Ash _audioOwner;
    string _lastCue;
    void ResetTransientSound(){
        if(_audioOwner!=null)return;
        cueTimes.Clear();
        _localRescueSounds=default;
        _distantRescueSounds=default;
        duckUntil=footAt=0;
        stepPhase=-1;
        for(int i=0;i<voices.Length;i++){
            protectedUntil[i]=cueLevels[i]=0;
            if(voices[i]!=null)voices[i].Stop();
        }
    }
    Unit listeningHero;
    V footPosition;
    static readonly string[] stepsWood={"Wood0","Wood1","Wood2","Wood3"};
    static readonly string[] stepsStone={"Stone0","Stone1","Stone2","Stone3"};
    static readonly string[] stepsDirt={"Dirt0","Dirt1","Dirt2","Dirt3"};

    AudioSource NewChannel(bool repeat,int priority){
        var a=gameObject.AddComponent<AudioSource>();
        a.playOnAwake=false;a.loop=repeat;a.volume=0;a.priority=priority;
        a.spatialBlend=0;a.dopplerLevel=0;
        return a;
    }
    void AudioInit(){
        foreach(var clip in Resources.LoadAll<AudioClip>(""))clips[clip.name]=clip;
        // Preserve the original asset GUIDs used by the project.
        clips["Traverse"]=clips["Watch"];clips["Crown"]=clips["Pulse"];clips["Pines"]=clips["Rain"];
        for(int i=0;i<loops.Length;i++){
            loops[i]=NewChannel(true,i<FirstBed?38:140);
            loops[i].clip=clips[loopKeys[i]];
        }
        for(int i=0;i<voices.Length;i++)voices[i]=NewChannel(false,85);
    }
    // Legacy scene transitions request a new evaluation. Seat instances
    // do not own a second listener or start competing loops.
    void Music(string name){
        if(_audioOwner!=null)return;
        scanAt=0;
        if(name=="Title"||name=="Watch")combatUntil=0;
    }
    void SelectLandscape(){
        V p=h.p;
        int site=WNearestSite(p,29);
        bool forge=wild.phase==5||site>=0&&(Isles[site].type=="forge"||site==20||site==30);
        bedIndex=forge?FireBed:site==0||p.z-Wildland.Coast(p.x)<30?Sea:Woods;
        if((wild.phase&1)!=0){scoreIndex=wild.phase==5?5:3;combatUntil=0;return;}
        // Look at the replicated enemies as well as the host simulation.
        // Separate enter and leave radii keep a retreat from pumping the mix.
        float near=scoreIndex==2||scoreIndex==4?16:12;
        for(int j=0;j<mob.Count;j++){
            var e=mob[j];
            if(!Live(e)||HasWildBit(wild.done,e.wildSite)||(e.p-p).sqrMagnitude>near*near)continue;
            if(WildBlocked(p,e.p))continue;
            combatUntil=clock+3.2f;break;
        }
        scoreIndex=clock<combatUntil?(wild.phase>=2?4:2):1;
    }
    void MoveLoop(int i,bool active,float dt,float level){
        var source=loops[i];
        float was=blends[i];
        if(!active&&was==0)return;
        if(active&&was==0){
            source.volume=0;
            if(offsets[i]>0&&i!=0)source.timeSamples=offsets[i];
            source.Play();
        }
        float seconds=i>=FirstBed?1.85f:scoreIndex>=2?.95f:1.7f;
        blends[i]=MoveTowards(was,active?1:0,dt/seconds);
        source.volume=Sin(blends[i]*PI*.5f)*level;
        if(blends[i]==0){
            offsets[i]=Clamp(source.timeSamples,0,source.clip.samples-1);
            source.Stop();
        }
    }
    void SoundStep(float dt){
        AudioListener.volume=muted||auto?0:Clamp01(volume);
        bool fight=_inRoom?InTrial&&_party.Stage==Party.Fight:mode==Mode.Fight;
        bool suspended=_inRoom?InTrial&&_party.Stage==Party.Pick:mode==Mode.Pause||mode==Mode.Pick;
        bool soft=suspended||_overlay!=Overlay.None||fight&&WildModal&&!MovingAtlas;
        if(h!=listeningHero){
            listeningHero=h;combatUntil=scanAt=0;stepPhase=-1;
        }
        if(!suspended){
            if(!fight){
                scoreIndex=0;bedIndex=-1;combatUntil=scanAt=0;
            }else if(wild==null){
                scoreIndex=(_inRoom?_party.Wave==Party.BossWave:round==5)?3:2;
                bedIndex=-1;scanAt=combatUntil=0;
            }else if(h!=null&&clock>=scanAt){
                scanAt=clock+.14f;
                SelectLandscape();
            }
        }
        float target=soft?.66f:clock<duckUntil?.34f:0;
        duckMix=MoveTowards(duckMix,target,dt*(target>duckMix?5.5f:1.3f));
        for(int i=0;i<loops.Length;i++){
            float gain=i<FirstBed?_musicGain*(i==1?.42f:i==0?.56f:.48f):
                _ambienceGain*(scoreIndex>=2?.13f:.245f);
            MoveLoop(i,i==scoreIndex||i==bedIndex,dt,gain*(1-duckMix));
        }
        for(int j=0;j<voices.Length;j++){
            if(cueLevels[j]<=0)continue;
            if(!voices[j].isPlaying){cueLevels[j]=0;continue;}
            voices[j].volume=cueLevels[j]*_effectsGain;
        }
        if(fight&&!soft&&h!=null&&wild!=null)Footfalls();
        else stepPhase=-1;
    }
    void Footfalls(){
        V p=h.p;
        // Leave space between contacts even at maximum overland speed.
        int halfStride=FloorToInt(h.pace/(PI*1.48f));
        float travel=(p-footPosition).sqrMagnitude;
        footPosition=p;
        bool moved=stepPhase>=0&&halfStride!=stepPhase&&travel>.000001f&&travel<3;
        stepPhase=halfStride;
        if(!moved||h.run<.32f||h.hp<=0||h.dash>0||h.act==6||h.act==1&&h.jump&&!h.recoverWalk||clock<footAt)return;
        footAt=clock+.26f;
        bool board=Abs(p.x)<6.47f&&Abs(p.z+213.75f)<9.76f||
            Abs(p.x+87)<7&&Abs(p.z+74)<8||
            Abs(p.z-20)<5&&p.x>=-79&&p.x<=(p.z>=20?-73:-75);
        bool paved=bedIndex==FireBed||Abs(p.x+85)<7&&Abs(p.z)<21||WNearestSite(p,9)>=0;
        var bank=board?stepsWood:paved?stepsStone:stepsDirt;
        // A private sequence avoids consuming any combat or drop RNG.
        int n=stepCycle++&3;
        float level=(scoreIndex>=2?.092f:.19f)*Lerp(.57f,1,h.run)*(n%2==0?1f:.88f);
        MixCue(bank[n],level,.89f+.028f*((n*3)&3),n%2==0?.055f:-.055f,false);
    }
    void Play(string name,float volume=.84f,float pitch=1){
        PlayFrom(name,h==null?V.zero:h.p,volume,pitch,false);
    }
    void PlayFrom(string name,V point,float gain,float pitch,bool world=true){
        if(!clips.ContainsKey(name))return;
        int seat=_inRoom?_seat:-1;
        if(_recording){
            int index=System.Array.IndexOf(CueSounds,name);
            if(index>=0)RecordCue(new Cue{kind=10,value=index,radius=gain,life=pitch,p=point,
                color=new Color32((byte)(seat+1),(byte)(world?1:0),0,0)});
        }
        (_audioOwner??this).ReceiveSound(name,point,gain,pitch,seat,world);
    }
    void ReceiveSound(string name,V point,float gain,float pitch,int seat,bool world){
        if(_proof!=""&&_inRoom&&wild!=null&&wild.phase==2&&name=="WaveSplit"&&seat==0)_dawnSplitHeard=true;
        bool contact=name=="ArrowHit"||name=="Cut0"||name=="Cut1"||name=="Harvest"||name=="ArrowBlast";
        bool remote=_inRoom&&seat>=0&&seat!=MySeat&&(!world||contact);
        // Keep other players' sounds and the wire protocol intact. A local
        // checkout plays the socket/pack cue once when the item touches down.
        if(!remote&&(name=="JadeSet"||name=="ForgeOpen")&&StallDelayCue(name))return;
        if(remote&&(name=="ForgeReady"||name=="StrideReady"||name=="BowReady"||name=="Heal"||name=="Level"||name=="Perfect"||name=="Break"))return;
        float pan=0;
        if((remote||world)&&h!=null){
            V d=point-h.p;
            float near=1-SmoothStep(0,1,InverseLerp(5,26,d.magnitude));
            pan=Clamp(d.x*.048f,-.63f,.63f);
            // A night recall can move the team between the hit and the next
            // snapshot. Keep the team confirmation audible at the new position.
            if(name=="RescueRise"){gain*=Lerp(.66f,1,near);pan*=near;}
            else gain*=(remote?.57f:1)*near;
            if(gain<.012f)return;
        }
        MixCue(name,gain,pitch,pan,remote);
    }
    void MixCue(string name,float gain,float pitch,float pan,bool remote,int rescueSerial=-1){
        if(!clips.TryGetValue(name,out var clip))return;
        bool important=!remote&&(name=="Charge"||name=="Perfect"||name=="Break"||name=="Level"||name=="Far"||name=="RescueRise"||
            name=="Fall"||name=="Sigil"||name=="Salvo"||name=="Warden"||name=="GuardBreak"||
            name=="HammerBurst"||name=="BowBurst"||name=="BladeBurst"||name=="SkyCut"||name=="SteelCatch"||name=="PerfectCatch"||name=="ForgeOpen");
        if(!auto){
            // Constrain bursts from multihit attacks without changing simulation time.
            float gap=name switch {
                "BalmPulse"=>.092f,"WardShatter"=>.13f,"MarkSnap"=>.11f,
                "ShardBreak"=>.19f,"SoulLock"=>.5f,"ArrowFan"=>.14f,"StrideReady"=>.41f,"ForgeReady"=>.34f,
                "RendTick"=>.28f,"StarGuard"=>.32f,"ArrowSkip"=>.09f,"BloodEdge"=>.16f,"StoneEcho"=>.21f,"PinShot"=>.22f,"GalePush"=>.16f,
                "Charge"=>.26f,"Far"=>.75f,"Level"=>.32f,"Click"=>.055f,"Choose"=>.12f,
                "Near"=>.105f,"Shatter0"=>.09f,"Arrow"=>.038f,"Rift"=>.17f,
                "Sigil"=>.28f,"Warden"=>2f,"Salvo"=>.19f,"FoeSwipe"=>.135f,"FoeBolt"=>.13f,
                "RescueRise"=>.24f,"RescueBeat"=>.092f,"RescueHammer"=>.08f,"RescueArrow"=>.064f,"RescueBlade"=>.064f,
                "FoeSlam"=>.095f,"Harvest"=>.22f,"GuardBreak"=>.22f,"ArrowHit"=>.078f,_=>.026f
            };
            if(cueTimes.TryGetValue(name,out float t)&&clock-t<gap)return;
            if(name=="Choose"&&cueTimes.TryGetValue("Level",out t)&&clock-t<.3f)return;
            // A quieter ally who uses the same weapon one tick earlier must
            // not consume the window for the listener's own strike.
            if(remote&&name.StartsWith("Rescue",System.StringComparison.Ordinal)){
                if(cueTimes.TryGetValue("RemoteRescue",out t)&&clock-t<gap)return;
                cueTimes["RemoteRescue"]=clock;
            }else cueTimes[name]=clock;
        }
        if(important)duckUntil=Max(duckUntil,clock+(name=="Far"||name=="Fall"?.66f:.28f));
        int id=voice++%voices.Length;
        if(!auto){
            for(int n=0;n<voices.Length;n++){
                int k=(id+n)%voices.Length;
                if(!voices[k].isPlaying){id=k;break;}
                if(protectedUntil[id]>protectedUntil[k])id=k;
            }
            if(!important&&protectedUntil[id]>clock)return;
        }
        // Advance only an audible contact that passed the cooldown and voice
        // budget. A distant helper cannot take the listener's next full hit.
        if(rescueSerial>=0){
            string take=remote?_distantRescueSounds.Next(rescueSerial):_localRescueSounds.Next(rescueSerial);
            if(clips.TryGetValue(take,out var recording))clip=recording;
            if(_traceEffect!=null)
                Debug.Log($"RESCUE_TAKE tick={rescueSerial} event={name} clip={clip.name} remote={remote}");
        }
        var s=voices[id];
        s.Stop();
        s.clip=clip;_lastCue=clip.name;s.priority=important?18:remote?125:80;
        s.panStereo=pan;s.pitch=Clamp(pitch,.55f,1.85f);
        cueLevels[id]=Clamp01(gain)*(name=="Charge"?.96f:.85f);
        s.volume=cueLevels[id]*_effectsGain;
        protectedUntil[id]=clock+(important?.65f:0);
        s.Play();
        _traceEffect?.Invoke(name,s.pitch,s.volume,s.panStereo);
        _filmCue?.Invoke(name,s.pitch,cueLevels[id],s.panStereo);
        if(_proof!=""&&name.StartsWith("Rescue",System.StringComparison.Ordinal))
            Debug.Log($"COOP_CONTACT seat={MySeat} clip={name} level={s.volume:F3} pitch={s.pitch:F3} pan={s.panStereo:F2} take={clip.name}");
    }
}
