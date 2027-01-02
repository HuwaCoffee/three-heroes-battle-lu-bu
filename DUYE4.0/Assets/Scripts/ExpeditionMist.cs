using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using System.IO;

public partial class Ash
{
    const float ShoreRadius=340, WatchRadius=18, FogClearance=.5f;
    static readonly string[] MistNames={"","第一轮","第二轮","末轮"};

    [System.Serializable]
    sealed class MistRule {
        public int waitSeconds,moveSeconds,radius,damage;
        public static MistRule[] Standard()=>new MistRule[]{
            new(){waitSeconds=75,moveSeconds=105,radius=244,damage=2},
            new(){waitSeconds=75,moveSeconds=95,radius=140,damage=3},
            new(){waitSeconds=40,moveSeconds=90,radius=18,damage=6}
        };
        public static bool Valid(MistRule[] rows){
            if(rows==null||rows.Length!=3)return false;
            foreach(var r in rows)if(r==null||r.waitSeconds<10||r.waitSeconds>480||
                r.moveSeconds<25||r.moveSeconds>480||r.damage<1||r.damage>20)return false;
            return rows[0].radius>=220&&rows[0].radius<=275&&
                rows[1].radius>=110&&rows[1].radius<=175&&rows[2].radius==WatchRadius;
        }
    }

    // Daylight has a single clock. Its readable part travels in every snapshot,
    // including the first packet after a late join. Predictions end at this ring.
    struct MistFront {
        public V center,goal;
        public int round,damage;
        public float goalRadius,wait,travel;
        public bool moving=>wait<=0;
        public float countdown=>moving?travel:wait;
        public float toSafety(V p)=>Max(0,Dist(p,goal)-goalRadius-FogClearance);
        // A point leaves nested discs at most once. Measure from the current
        // edge, not from the start of the day, so this works between snapshots.
        public float arrival(V p,float radius){
            if(round==0)return float.PositiveInfinity;
            if(Dist(p,center)>radius+FogClearance)return 0;
            if(toSafety(p)<=0)return float.PositiveInfinity;
            float lo=0,hi=1;
            for(int i=0;i<13;i++){
                float t=(lo+hi)*.5f;
                if(Dist(p,V.Lerp(center,goal,t))>Lerp(radius,goalRadius,t)+FogClearance)hi=t;
                else lo=t;
            }
            return wait+hi*travel;
        }
        public void Write(BinaryWriter dst){
            dst.Write((byte)round);
            if(round==0)return;
            dst.Write(center.x);dst.Write(center.z);dst.Write(goal.x);dst.Write(goal.z);
            dst.Write(goalRadius);dst.Write(wait);dst.Write(travel);dst.Write((byte)damage);
        }
        public static MistFront Read(BinaryReader src,float radius){
            int n=src.ReadByte();
            if(n==0)return default;
            V Point()=>new V(src.ReadSingle(),0,src.ReadSingle());
            var f=new MistFront{round=n,center=Point(),goal=Point(),goalRadius=src.ReadSingle(),
                wait=src.ReadSingle(),travel=src.ReadSingle(),damage=src.ReadByte()};
            if(!(n<=3&&f.damage>=1&&f.damage<=20&&f.goalRadius>=WatchRadius&&radius<=ShoreRadius&&
                f.wait>=0&&f.travel>=0&&float.IsFinite(f.wait+f.travel)&&f.center.sqrMagnitude<=220*220&&
                Dist(f.center,f.goal)+f.goalRadius<=radius+.01f))
                throw new InvalidDataException("夜雾范围无效");
            return f;
        }
    }

    // Generate once, using a stream independent of shops, encounters and combat.
    // A disc strictly contains its successor. Linear motion therefore covers every
    // exposed point only once, even when the next center drifts sideways.
    sealed class MistCourse {
        struct Leg {
            public float start,end,move;
            public float outer,inner;
            public V from,to;
            public int damage;
        }
        readonly Leg[] legs=new Leg[3];
        public float day;
        public void Begin(WildState w){
            var rows=w.tuning.mistRounds;
            day=w.phase==2?w.tuning.secondDaySeconds:w.tuning.firstDaySeconds;
            var random=new System.Random(StockSeed(w.seed,83,w.phase,w.guard));
            float Roll()=>(float)random.NextDouble();
            V watch=Isles[w.guard].p;
            float a=rows[0].radius,b=rows[1].radius;
            V first=V.ClampMagnitude(watch*.24f+Dir(Roll()*2*PI)*Lerp(46,68,Roll()),ShoreRadius-a-12);
            V axis=watch-first;
            float span=axis.magnitude;
            // Limit the sideways deviation by both neighbouring discs. Even the
            // furthest watch is reachable with the smallest allowed first ring.
            float f=(a-b)/(a-WatchRadius);
            float slack=Sqrt(Max(0,(a-WatchRadius)*(a-WatchRadius)-span*span));
            float bend=Min(45,Min(f,1-f)*slack*.8f)*Lerp(.45f,1,Roll())*(Roll()<.5f?1:-1);
            V second=V.Lerp(first,watch,f)+V.Cross(Y,axis.normalized)*bend;
            int budget=0;
            foreach(var r in rows)budget+=r.waitSeconds+r.moveSeconds;
            float left=day;
            for(int i=0;i<3;i++){
                var r=rows[i];
                float start=left-day*r.waitSeconds/budget;
                float move=day*r.moveSeconds/budget;
                left=i==2?0:start-move;
                legs[i]=new Leg{start=start,end=left,move=start-left,
                    from=i==0?V.zero:legs[i-1].to,to=i==0?first:i==1?second:watch,
                    outer=i==0?ShoreRadius:legs[i-1].inner,inner=r.radius,damage=r.damage};
            }
            Sample(w);
        }
        public void Sample(WildState w){
            int index=w.left>legs[0].end?0:w.left>legs[1].end?1:2;
            var l=legs[index];
            float travel=Clamp(w.left-l.end,0,l.move);
            float t=1-travel/l.move;
            w.radius=Lerp(l.outer,l.inner,t);
            w.mist=new MistFront{round=index+1,damage=l.damage,center=V.Lerp(l.from,l.to,t),
                goal=l.to,goalRadius=l.inner,wait=Max(0,w.left-l.start),travel=travel};
        }
    }
    // Every listener keys off a change in the authoritative snapshot. The bell
    // is local and non-spatial, so it survives a dropped cue or a distant host.
    void MistBell(MistFront old,MistFront f,bool revealed){
        if(old.round==0||f.round==0)return;
        void Bell(string name,float gain,float pitch){
            var listener=_audioOwner??this;
            listener.ReceiveSound(name,V.zero,gain,pitch,-1,false);
            if(_proof!=""&&f.moving&&!old.moving&&listener.clips.ContainsKey(name))
                Debug.Log($"MIST_BELL seat={MySeat} round={f.round} sound={name} gain={gain:F2}");
        }
        if(revealed)Bell("Far",.84f,1);
        else if(f.round!=old.round)Bell("Near",.48f,.82f);
        else if(f.moving&&!old.moving)Bell("Far",.76f,.94f);
        else if(old.wait>10&&f.wait<=10)Bell("Near",.53f,.91f);
    }
    void MistStep(float dt){
        var w=wild;
        var old=w.mist;
        float prev=w.left;
        w.left=Max(0,prev-dt);
        if(w.course.day<=0)w.course.Begin(w);
        else w.course.Sample(w);
        var f=w.mist;
        if(w.left<=0){WildNight(false);return;}
        string watch=Isles[w.guard].name;
        bool reveal=!w.reveal&&(w.left<=w.course.day*.5f||f.round==3);
        MistBell(old,f,reveal);
        if(reveal){
            w.reveal=true;
            WildNotice("守夜地已揭晓  ·  "+watch,2,4);
        }else if(f.round!=old.round){
            WildNotice(f.round==3?"末轮雾界已现  ·  前往"+watch:"雾势暂歇  ·  M 查看下一圈",2,3.2f);
        }else if(f.moving&&!old.moving){
            WildNotice(f.round==3?"夜雾收拢  ·  赶往"+watch:MistNames[f.round]+"夜雾开始收拢",1,2.6f);
        }else if(old.wait>10&&f.wait<=10){
            WildNotice(MistNames[f.round]+"夜雾  ·  十秒后收拢",1,2.4f);
        }else if(prev>30&&w.left<=30)WildNotice("还有三十秒入夜  ·  尽快归队",1,3);
    }
}
