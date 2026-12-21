using UnityEngine;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Indices 0..16 belong to Foley0..16 in Sound.cs.
    enum BellCue { Swing=17,SwingB,Cut,CutB,Weight,WeightB,Shatter,ShatterB,Arrow,Charge,Outer,Break,Choose,Fall,Far,Near }
    enum Score { Camp,Field,Watch,Silent }
    class Track {
        public AudioSource source;
        public float mix;
    }
    readonly Track _chapel=new Track(),_salt=new Track(),_pulse=new Track(),_rain=new Track(),_watch=new Track();
    AudioSource _alerts,_outer,_bells;
    readonly bool[] _alternate=new bool[4];
    Score _score;
    int _music,_effects,_motion;
    bool _frozen,_farRang;
    float _combatHold,_duckHold,_duck,_quiet,_nextArrow;
    Enemy _ringCaster;
    int _nearCount,_farCount,_cutCount,_breakCount;
    bool LiveAudio=>(!testing||_menuProbe||_mixProbe)&&!exiting;
    int Preference(string key,int initial,int max)=>testing?initial:Clamp(PlayerPrefs.GetInt("duye."+key,initial),0,max);
    AudioSource Channel(int priority){
        var src=gameObject.AddComponent<AudioSource>();
        src.mute=_menuProbe||_mixProbe;
        src.playOnAwake=false;src.priority=priority;src.spatialBlend=0;
        return src;
    }
    AudioClip Instrument(string key){
        var clip=Resources.Load<AudioClip>("BellAudio/"+key);
        if(clip==null)Debug.LogError("Missing BellAudio/"+key);
        return clip;
    }
    void SetupScore(){
        _music=Preference("music",7,10);_effects=Preference("effects",8,10);
        _motion=Preference("motion",2,2);_duck=1;
        for(int i=(int)BellCue.Swing;i<sounds.Length;i++){
            string name=((BellCue)i).ToString();
            if(i<=(int)BellCue.ShatterB)name=name.EndsWith("B")?name.Substring(0,name.Length-1)+"1":name+"0";
            sounds[i]=Instrument(name);
        }
        speaker.mute=_menuProbe||_mixProbe;speaker.priority=120;_alerts=Channel(26);_outer=Channel(4);_bells=Channel(38);
        void Loop(Track track,string key){
            var src=track.source=Channel(68);
            src.clip=Instrument(key);src.loop=true;src.volume=0;
        }
        Loop(_chapel,"Title");Loop(_salt,"Salt");Loop(_watch,"Watch");Loop(_rain,"Rain");Loop(_pulse,"Pulse");
        ApplyMix();
        if(LiveAudio){
            // Start all stems at the same sample time. Crossfades never allocate or restart a loop.
            double start=AudioSettings.dspTime+.12;
            foreach(var t in new[]{_chapel,_salt,_pulse,_rain,_watch})t.source.PlayScheduled(start);
        }
    }
    void ApplyMix(){
        float fx=muted?0:_effects*.1f,music=muted?0:_music*.1f;
        _outer.volume=Gain((int)BellCue.Outer)*fx;
        speaker.volume=fx*_duck;_alerts.volume=_bells.volume=fx;
        _chapel.source.volume=_chapel.mix*music*_duck;
        _salt.source.volume=_salt.mix*music*_duck;
        _pulse.source.volume=_pulse.mix*music*_duck;
        _watch.source.volume=_watch.mix*music*_duck;
        _rain.source.volume=_rain.mix*fx*_duck;
    }
    void ToggleMute(){muted=!muted;ApplyMix();Save();}
    void FreezeMix(bool freeze){
        if(_frozen==freeze)return;
        _frozen=freeze;
        if(!LiveAudio)return;
        foreach(var s in new[]{_chapel.source,_salt.source,_pulse.source,_watch.source,_rain.source,speaker,_outer,_alerts,_bells})
            if(freeze)s.Pause();else s.UnPause();
    }
    void StopScore(){
        foreach(var s in new[]{_chapel.source,_salt.source,_pulse.source,_watch.source,_rain.source,speaker,_outer,_alerts,_bells})
            if(s!=null)s.Stop();
        _ringCaster=null;
    }
    void EnterScore(Score score){
        FreezeMix(false);
        if(score==_score)return;
        _score=score;_combatHold=_nextArrow=_quiet=_duckHold=0;
        EndOuter(false);
        _alerts.Stop();_bells.Stop();
        if(score==Score.Camp||score==Score.Silent)speaker.Stop();
        if(score==Score.Watch){
            _quiet=1.05f;_nearCount++;Cue(BellCue.Near);
        }
    }
    void TravelScore(){
        _farRang=false;
        EnterScore(Score.Field);
    }
    void DistantBell(){
        if(_farRang||clock>10||clock<=0)return;
        _farRang=true;_farCount++;Cue(BellCue.Far);
    }
    void StepScore(float dt){
        if(exiting)return;
        bool browsing=page==Page.Exchange||page==Page.Choice||page==Page.Tide;
        bool freeze=page==Page.Pause||page==Page.Gems;
        FreezeMix(freeze);
        if(freeze)return;
        if(AtMenu||_training||page==Page.Refuge)EnterScore(Score.Camp);
        if(_ringCaster!=null&&(_ringCaster.wind<=0||_ringCaster.hp<=0||_ringCaster.move!=4))EndOuter(false);
        _duckHold-=dt;_nextArrow-=dt;_quiet-=dt;
        _duck=MoveTowards(_duck,_duckHold>0?.631f:1,dt*(_duckHold>0?16:1.476f));
        bool field=_score==Score.Field,watch=_score==Score.Watch,home=_score==Score.Camp;
        if(field){
            _combatHold-=dt;
            foreach(var e in mobs)if(e.alert&&!e.returning&&e.hp>0){_combatHold=3;break;}
        }
        float fade=watch&&_quiet>0?.09f:1;
        // Keep the underlying harmony moving softly during a reward decision.
        _chapel.mix=MoveTowards(_chapel.mix,home?(_training?.23f:.43f):0,dt*.46f);
        _salt.mix=MoveTowards(_salt.mix,field?(browsing?.205f:.365f):0,dt*.41f);
        _pulse.mix=MoveTowards(_pulse.mix,!browsing&&field&&_combatHold>0?.30f:0,dt*.69f);
        _watch.mix=MoveTowards(_watch.mix,watch?(browsing?.20f:.385f)*fade:0,dt*.50f);
        _rain.mix=MoveTowards(_rain.mix,field?.098f:watch?.112f:home?.049f:0,dt*.24f);
        ApplyMix();
    }
    void LateUpdate(){
        if(!testing||_menuProbe||_mixProbe)StepScore(Min(.1f,Time.unscaledDeltaTime));
    }
    void BladeCue(BellCue pair){
        int n=((int)pair-(int)BellCue.Swing)/2;
        Cue((BellCue)((int)pair+(_alternate[n]?1:0)));_alternate[n]=!_alternate[n];
        if(pair==BellCue.Shatter)_breakCount++;
        if(pair==BellCue.Weight||pair==BellCue.Cut)_cutCount++;
    }
    void Cue(BellCue cue)=>Sound((int)cue);
    void WindSound(Enemy e){
        if(e.move==4){
            _ringCaster=e;_duckHold=Max(_duckHold,e.wind);
            _outer.clip=sounds[(int)BellCue.Outer];_outer.pitch=1/Max(.1f,e.total);
            Cue(BellCue.Outer);
        }else if(e.move==2||e.move==6){
            _duckHold=Max(_duckHold,.53f);Cue(BellCue.Charge);
        }else if(e.boss){_duckHold=Max(_duckHold,.33f);Sound(6);}
    }
    void EndOuter(bool interrupted){
        if(_ringCaster!=null&&testing&&recordMotion)StopFilmOuter();
        _outer.Stop();_ringCaster=null;
        if(interrupted){
            _quiet=.68f;_duckHold=.21f;Cue(BellCue.Break);
        }
    }
    void ArrowSound(){
        if(_nextArrow>0)return;
        _nextArrow=.12f;_duckHold=Max(_duckHold,.20f);Cue(BellCue.Arrow);
    }
    static float Gain(int k){
        if(k<(int)BellCue.Swing)return k==4?.54f:k==5?.53f:k==3?.64f:k>=12?.43f:.47f;
        if(k<(int)BellCue.Cut)return .39f;
        if(k<(int)BellCue.Weight)return .49f;
        if(k<(int)BellCue.Arrow)return .66f;
        return (BellCue)k switch {
            BellCue.Far=>.32f,BellCue.Near=>.66f,BellCue.Choose=>.46f,BellCue.Arrow=>.59f,
            BellCue.Outer=>.50f,_=>.64f
        };
    }
    void PlayCue(int k){
        if(!LiveAudio||muted||_effects==0||sounds[k]==null)return;
        if(k==(int)BellCue.Outer){_outer.Play();return;}
        var src=k==6||k>=(int)BellCue.Arrow&&k<=(int)BellCue.Break?_alerts:k>(int)BellCue.Break?_bells:speaker;
        src.PlayOneShot(sounds[k],Gain(k));
    }
}
