using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // One existing fixed-size cosmetic record drives the strike, the local mixer
    // and the attacker's pose on every screen. It never goes through enemy Hit().
    const int RescueCue=12;
    enum RescueContact : byte { Blade,Arrow,Hammer,Fist,Beat }

    sealed partial class Party
    {
        internal void Contact(Ash helper,Body fallen,V from,RescueContact kind,float before)
        {
            var to=fallen.P;
            V d=to-from;
            if(d.sqrMagnitude<.001f)d=to-helper.h.p;
            d=d.sqrMagnitude<.001f?helper.h.d:d.normalized;
            float ratio=RescueFraction(fallen);
            float force=kind switch {
                RescueContact.Hammer=>1.12f+.19f*helper.h.hammerCharge,
                RescueContact.Blade=>helper.h.jump?1.12f:1,
                RescueContact.Arrow=>.88f, RescueContact.Fist=>.82f,_=>.72f
            };
            // Use the same number of random draws as the old ring on each peer.
            // Further variations are deterministic and don't touch the combat RNG.
            int serial=Tick&65535;
            int seat=helper._seat,target=fallen.fighter._seat;
            world.PresentRescue(to,d,seat,target,kind,ratio,force,serial,before);
            // The unused alpha byte carries the old fraction for a brief afterimage.
            world.RecordCue(new Cue{kind=RescueCue,p=to,b=d,value=serial,radius=ratio,life=force,
                color=new Color32((byte)seat,(byte)target,(byte)kind,(byte)RoundToInt(before*255))});
        }
    }

    // This state belongs to the rendered character and is reset with the seat.
    int _lastAidBeat=-1,_aidAt=-1;
    float _aidBefore,_aidForce;
    float AidAge=>_aidAt<0||_party==null||_party.Tick<_aidAt||_party.Players[_seat].Rescue<=0
        ?10:(_party.Tick-_aidAt)/60f;
    float AidBreath {
        get {
            float t=AidAge;
            if(t>=.235f)return 0;
            // A quick brace then a small inhale. Anchors, aim, movement and
            // camera stay fixed. Consecutive hits replace the pulse, never add.
            float u=Clamp01((t-.045f)/.19f);
            return _aidForce*(.94f*Sin(PI*u)*(1-u)-.42f*Sin(PI*Clamp01(t/.069f)));
        }
    }
    // Keep the original asset names/GUIDs. The three recordings are shared
    // by all weapons. Logical contact names still govern throttling and FX.
    struct RescueSequence
    {
        // Clear attack, delayed bloom, darker attack. No consecutive repeats,
        // including across the wrap. No draws from the combat random stream.
        static readonly string[] Takes={
            "RescueBlade","RescueArrow","RescueHammer",
            "RescueBlade","RescueHammer","RescueArrow"
        };
        const int FullGapTicks=20, RestartTicks=108; // 60 Hz, unsigned 16-bit cue serial.
        int _lastFull,_next;
        public string Next(int serial)
        {
            int elapsed=(serial-_lastFull)&65535;
            if(_next!=0&&elapsed<FullGapTicks)return "RescueBeat";
            if(elapsed>=RestartTicks||_next==Takes.Length)_next=0;
            _lastFull=serial;
            return Takes[_next++];
        }
    }
    RescueSequence _localRescueSounds,_distantRescueSounds;

    // In a three-player party there is at most one strike that involves
    // neither this listener nor their weapon. Hold it until the end of the
    // current step/packet so a second target can be the listener themselves.
    (Ash source,int serial,string clip,float gain,float pitch,float pan) _ambientAid;
    void FlushAmbientAid()
    {
        if(_ambientAid.clip==null)return;
        var a=_ambientAid;_ambientAid=default;
        a.source._lastAidBeat=a.serial;
        MixCue(a.clip,a.gain,a.pitch,a.pan,true,a.serial);
    }
    void PresentRescue(V at,V d,int seat,int target,RescueContact kind,float progress,float force,int serial,float before)
    {
        if(seat>=3||target>=3||seat==target||(byte)kind>(byte)RescueContact.Beat||_party==null)return;
        var helper=_fighters[seat];
        if(helper==null||helper.h==null||_fighters[target]==null)return;
        bool melee=kind==RescueContact.Blade||kind==RescueContact.Hammer;
        bool beat=kind==RescueContact.Beat;
        force=Clamp(force,.62f,1.35f);
        var receiver=_fighters[target];
        bool same=receiver._aidAt==_party.Tick;
        receiver._aidBefore=same?Min(receiver._aidBefore,before):before;
        receiver._aidForce=same?Max(receiver._aidForce,force):force;
        receiver._aidAt=_party.Tick;
        var f=Add(RescueCue,at+receiver.h.d*.18f,beat?.182f:.27f,force,AidWarm);
        f.b=d.normalized;
        f.spin=Repeat(serial*.73f+target*1.3f,2*PI);
        if(melee&&helper.h.act==1&&!helper.h.punch)helper.h.rig.BracedSwing(helper.timer);

        bool own=seat==MySeat,receiving=target==MySeat;
        if(_ambientAid.clip!=null){
            if(receiving&&_ambientAid.source==helper&&_ambientAid.serial==serial)_ambientAid=default;
            else FlushAmbientAid();
        }
        if(helper._lastAidBeat>=0&&((serial-helper._lastAidBeat)&65535)<(beat?6:4))return;
        float dist=Dist(at,h.p);
        float level=own?1:receiving?1.08f:.52f*(1-SmoothStep(0,1,InverseLerp(4,21,dist)));
        if(level<.015f)return;
        string name=kind switch {
            RescueContact.Blade=>"RescueBlade", RescueContact.Arrow=>"RescueArrow",
            RescueContact.Hammer=>"RescueHammer", RescueContact.Fist=>"RescueBeat",_=>"RescueBeat"
        };
        float amount=beat?.35f:.57f;
        float pitch=.962f+.085f*Clamp01(progress)+.009f*Sin(f.spin);
        float pan=receiving?0:Clamp((at.x-h.p.x)*.047f,-.56f,.56f);
        if(!own&&!receiving){
            _ambientAid=(helper,serial,name,level*amount,pitch,pan);
            return;
        }
        helper._lastAidBeat=serial;
        MixCue(name,level*amount,pitch,pan,false,serial);
    }

    // Two curved filaments are drawn towards the chest. No radial streaks,
    // damage flash or expanding target circle at the point of impact.
    void DrawRescueContact(Fx f,float q)
    {
        float t=1-q,s=f.r;
        V heart=f.p+Y*(.59f+.12f*Sin(PI*t))+Eye*.48f;
        float glowAmount=Sin(PI*(.25f+.75f*t));
        glow.Disc(heart,.72f*s,A(AidWarm,.47f*glowAmount));
        glow.Disc(heart,.25f*s,A(ivory,.46f*glowAmount));
        float yaw=.18f*f.b.x+.21f*Cos(f.spin);
        V axis=X*Cos(yaw)+Vup*Sin(yaw);
        V up=Vup*Cos(yaw)-X*Sin(yaw);
        for(int sign=-1;sign<=1;sign+=2){
            V last=default;
            for(int i=0;i<=9;i++){
                float k=i/9f,u=Clamp01((t+k*.38f)*.94f);
                float bend=Sin(PI*u);
                V tip=heart+axis*((1-u)*s*1.06f*sign)+up*((.46f*bend-.29f*(1-u))*s);
                float alpha=k*Min(1,4*q);
                if(i>0)glow.Beam(last,tip,s*(.012f+.038f*k),A(Color.Lerp(AidLilac,AidWarm,k),.8f*alpha));
                if(i==9)glow.Disc(tip,.115f*s,A(AidWarm,.89f*alpha));
                last=tip;
            }
        }
    }

    partial class Rig
    {
        public void BracedSwing(float now)=>player?.Brace(now);
    }

    sealed partial class SwordActor
    {
        float _braceEnd=-1;
        public void Brace(float now)=>_braceEnd=now+.17f;

        // Resist just after blade/hammer contact and catch up over the original
        // follow-through. Simulation time, input windows and crawl are untouched.
        float BracedPhase(Unit u,float now)
        {
            if(now>_braceEnd||u.act!=1||u.phase<u.release||u.duration<=0)return u.phase;
            float after=(u.phase-u.release)*u.duration;
            float span=Min(.15f,(1-u.release)*u.duration*.72f);
            if(after>=span||span<.035f)return u.phase;
            float stop=Min(_role==2?.052f:.033f,span*.42f);
            float lag=Min(stop,after)*.87f*(1-SmoothStep(0,1,InverseLerp(stop,span,after)));
            return u.phase-lag/u.duration;
        }
    }
}
