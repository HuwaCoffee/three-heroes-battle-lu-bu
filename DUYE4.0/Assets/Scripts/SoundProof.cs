using System.Collections;
using UnityEngine;

public partial class Ash
{
    // Standalone opt-in check. No input, settings writes, network or sound driver required.
    void SetupSoundProof()
    {
        if (Application.isEditor || auto || _auditWorld || _inRoom || _proof != "") return;
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-duyeSoundProof") < 0) return;
        _auditWorld = true;
        Application.runInBackground = true;
        StartCoroutine(RunSoundProof());
    }

    IEnumerator RunSoundProof()
    {
        yield return null;
        try
        {
            var elapsed = System.Diagnostics.Stopwatch.StartNew();
            void Check(bool ok, string detail)
            {
                if (!ok) throw new System.InvalidOperationException("DUYE_SOUND_FAIL " + detail);
            }
            // Advance the real mixer in fixed increments while the world is held still.
            void Settle()
            {
                for (int frame = 0; frame < 120; frame++)
                {
                    clock += 1f / 30;
                    SoundStep(1f / 30);
                }
            }
            float Gain(string name)
            {
                float gain = 0;
                foreach (var source in GetComponentsInChildren<AudioSource>(true))
                    if (source.clip == clips[name]) gain = Mathf.Max(gain, source.volume);
                return gain;
            }
            void Route(string score, string bed = null)
            {
                Settle();
                Debug.Log($"DUYE_SOUND_ROUTE score={ActiveScore} bed={ActiveBed} gain={ScoreLevel:F3}");
                Check(ActiveScore == score && ScoreLevel > 0 && Gain(score) > 0, "expected score " + score);
                if (bed != null) Check(ActiveBed == bed && Gain(bed) > 0, "expected ambience " + bed);
            }

            foreach (string name in new[] {
                "Title", "Traverse", "Raid", "Crown", "Tide", "Embers", "Pines",
                "Dash", "Perfect", "Click", "Heal", "Level", "Weight0", "Arrow",
                "Siege", "LastKing", "Sigil", "Salvo", "Rift", "Warden",
                "RescueBlade", "RescueArrow", "RescueHammer", "RescueBeat", "RescueRise"
            })
                Check(clips.TryGetValue(name, out var clip) && clip != null &&
                    clip.samples > 0 && clip.loadState != AudioDataLoadState.Failed, "missing clip " + name);
            Debug.Log("DUYE_SOUND_BANK count=" + clips.Count);

            volume = .25f;
            muted = false;
            _musicGain = _ambienceGain = _effectsGain = 1;
            Route("Title");
            muted = true;
            Settle();
            Check(AudioListener.volume < .001f, "master mute");
            muted = false;
            _musicGain = 0;
            Settle();
            Check(ScoreLevel < .001f && Mathf.Abs(AudioListener.volume - volume) < .001f, "music mute");
            _musicGain = 1;
            OpenRoster();
            ChooseRole(0);
            Check(Gain("Click") > 0, "roster selection");
            Route("Title");

            StartRun(false, true);
            WildChoose(0);
            Route("Traverse", "Tide");
            _ambienceGain = 0;
            Settle();
            Check(Gain("Tide") < .001f && ScoreLevel > 0, "ambience mute");
            _ambienceGain = 1;
            void StepAt(Vector3 where, string material)
            {
                h.p = where;
                Settle();
                h.run = 1;
                h.pace += Mathf.PI*1.48f;
                h.p += Vector3.forward*.12f;
                SoundStep(.033f);
                Check(Gain(material+"0")+Gain(material+"1")+Gain(material+"2")+Gain(material+"3")>0,
                    "missing footstep on "+material);
            }
            StepAt(Isles[0].p, "Wood");
            StepAt(Isles[5].p+Vector3.right*14, "Dirt");
            StepAt(Isles[13].p, "Stone");
            Debug.Log("DUYE_SOUND_STEP Wood Dirt Stone");
            int stepStart=stepCycle;
            for(int n=0;n<240;n++){
                clock+=1f/60;
                h.Walk(1f/60,Vector3.forward*3);
                SoundStep(1f/60);
            }
            int footsteps=stepCycle-stepStart;
            Debug.Log("DUYE_SOUND_RUN contacts in four seconds="+footsteps);
            Check(footsteps>=10&&footsteps<=13,"running cadence");
            h.run=0;
            h.p = Isles[5].p;
            Route("Traverse", "Pines");
            h.p = Isles[13].p;
            Route("Traverse", "Embers");
            float playing = ScoreLevel;
            Pause();
            Settle();
            Check(ActiveScore == "Traverse" && ScoreLevel < playing, "pause attenuation");
            mode = Mode.Fight;
            Route("Traverse", "Embers");
            // Let the actual garrison spawn and finish its entry animation.
            for (int tick = 0; tick < 90; tick++) Sim(1f / 120);
            Check(wild.active[13] != 0, "forge garrison");
            Route("Raid", "Embers");
            wild.phase=2;
            Route("Siege", "Embers");
            wild.phase=0;
            WildNight(false);
            Route("Crown");
            WildNight(true);
            Route("LastKing", "Embers");
            var king=mob.Find(e=>e.wildLead&&e.wildSite==WildEnd);
            Check(king!=null,"missing last boss");
            h.dodgeCueArmed=true;h.dash=.20f;h.iframe=.29f;
            wild.ward=1;
            Slam(h.p,3,10,false,king);
            Check(king.wildOpening==0,"ward prevents counter");
            wild.ward=0;
            h.dodgeCueArmed=true;
            Slam(h.p,3,10,false,king);
            Check(king.wildOpening>0&&Gain("GuardBreak")>0,"counter feedback");
            float prior=king.hp;
            king.wait=0;
            Hit(king,100,0,h.p,0);
            Check(prior-king.hp==100+wild.tuning.nightCounterPercent,"counter bonus");
            WildLeash(king,king.wildOpening+.01f);
            Check(king.wildOpening==0,"counter expires");
            h.dash=h.iframe=0;
            Debug.Log("DUYE_COUNTER_PASS ward, dodge, counter, expiry");
            WildCast(king,h.p,1,false);
            Check(Gain("Sigil")>0&&Gain("Salvo")>0,"rune and projectile telegraphs");
            EnemyProjectiles(1.4f);
            Check(Gain("Rift")>0,"rune impact");
            Debug.Log("DUYE_SOUND_BOSS Sigil Salvo Rift");
            foreach(string cue in CueSounds)
                Check(clips.ContainsKey(cue)&&clips[cue].samples>0,"missing replicated cue "+cue);
            Menu();StartRun(false,true);WildChoose(0);
            h.p=Isles[1].p-Vector3.forward*12;
            WildGarrison(1);
            var vanguard=mob.FindAll(e=>e.vanguard&&e.wildSite==1);
            var leader=mob.Find(e=>e.wildLead&&e.wildSite==1);
            Check(vanguard.Count>=Mathf.Min(3,wild.tuning.vanguardCount)&&leader!=null,"camp density");
            foreach(var u in mob)u.wait=0;
            float protectedHP=leader.hp;
            int startKills=kills;
            Hit(vanguard[0],160,0,h.p,0);
            Check(kills>startKills+1&&kills<=startKills+4&&leader.hp==protectedHP,"finite group finisher");
            Debug.Log($"DUYE_SWEEP_PASS crowd={mob.Count} one-hit kills={kills-startKills} leader={leader.hp}");

            StartRun();
            Route("Raid");
            _effectsGain = 0;
            Play("Arrow");
            Check(Gain("Arrow") < .001f, "effects mute");
            Play("RescueBlade");
            Check(Gain("RescueBlade") < .001f, "rescue effects mute");
            _effectsGain = 1;
            Play("RescueArrow");
            Check(Gain("RescueArrow") > 0, "rescue effects level");
            MixCue("RescueHammer",.28f,1,0,true);
            MixCue("RescueHammer",.54f,1,0,false);
            Check(Gain("RescueHammer")>.45f, "same weapon ally masked own rescue");
            PlayFrom("RescueRise",h.p+Z*38,.6f,1);
            float farRise=Gain("RescueRise");
            Check(farRise>.33f&&farRise<.35f,"team cue after relocation");
            Debug.Log($"DUYE_RESCUE_AUDIO own={Gain("RescueHammer"):F3} distantRise={farRise:F3}");
            // Route the same input repeatedly and vary the weapon afterwards.
            // The waveform depends on timing, never on weapon or remote traffic.
            ResetTransientSound();
            void CheckTake(int tick,string key,string expected,bool remote=false){
                clock+=.2f;
                int oldVoice=voice;
                MixCue(key,.54f,1,0,remote,tick);
                Check(voice==oldVoice+1&&_lastCue==expected,"rescue take "+key+" at "+tick);
            }
            CheckTake(65500,"RescueHammer","RescueBlade");
            CheckTake(65526,"RescueHammer","RescueArrow");
            CheckTake(2,"RescueBeat","RescueBeat");
            CheckTake(13,"RescueArrow","RescueBlade",true);
            CheckTake(14,"RescueBlade","RescueHammer");
            CheckTake(41,"RescueBlade","RescueBlade");
            CheckTake(68,"RescueBlade","RescueHammer");
            CheckTake(95,"RescueBlade","RescueArrow");
            CheckTake(107,"RescueBeat","RescueBeat");
            CheckTake(119,"RescueBeat","RescueBlade");
            CheckTake(240,"RescueArrow","RescueBlade");
            ResetTransientSound();
            CheckTake(241,"RescueBeat","RescueBlade");
            Debug.Log("DUYE_RESCUE_TAKES_PASS shared, rapid, remote isolation, wrap and reset");
            walk = X;
            Queue(7);
            Player(.01f);
            Check(h.dash > 0 && Gain("Dash") > 0, "dodge trigger");
            float health = h.hp;
            Hurt(1, h.p - X);
            Check(h.hp == health && Gain("Perfect") > 0, "successful dodge trigger");
            Debug.Log("DUYE_SOUND_CUES Click Dash Perfect; master, music, ambience, effects, pause OK");
            Menu();
            Route("Title");
            Debug.Log($"DUYE_SOUND_PASS elapsed={elapsed.Elapsed.TotalSeconds:F2}s");
            Application.Quit(0);
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            Application.Quit(19);
        }
    }
}
