using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Shared travel and occlusion for the cut, the shards and the two types of needles.
    enum Missile { Crest, Ice, Venom, Steel }
    enum SealFx { Wave, Hawk, Crystal, Toll, Quiet, Pin, Blades, Trap, Chain, Spark }
    sealed class Volley {
        public readonly HashSet<Enemy> hits=new HashSet<Enemy>();
    }
    sealed class EdgeShot {
        public V p,d;
        public float distance,amount,radius,delay;
        public int through;
        public Missile type;
        public Volley volley;
    }
    sealed class Trace {
        public V a,b;
        public float life,total,width,amount;
        public SealFx type;
    }
    sealed class Peg {
        public V p;
        public float time,armed,delay=-1;
        public bool reserve,forced;
    }
    readonly List<EdgeShot> _edges=new List<EdgeShot>(20);
    readonly List<Trace> _traces=new List<Trace>(30);
    readonly List<Peg> _pegs=new List<Peg>(5);
    float _styleDamage,_whirl,_whirlPulse,_spinFrom,_spinTotal,_chorusBonus,_styleSound,_visualKick;
    int _styleCasts,_force,_extension,_spinHit;
    Enemy _focusMark;
    bool _styleDash;
    bool HasTrait(PathNode tag)=>NativePath&&Learned(tag);
    float BladeReach=>vigils.whirlRadius*(HasTrait(PathNode.Orbit)?1.3f:1);
    int MarkCap=>job==Job.Rogue?(HasTrait(PathNode.Orbit)?7:5):3;
    int StakeCap=>HasTrait(PathNode.Step)?4:3;
    int Marks(Enemy e)=>e!=null&&e.hp>0&&e.verseEnd>runTime?e.verses:0;
    void ClearStyle(){
        _edges.Clear();_traces.Clear();_pegs.Clear();
        _styleDash=false;_focusMark=null;_force=_extension=_spinHit=0;
        _whirl=_whirlPulse=_spinTotal=_chorusBonus=_styleSound=_visualKick=0;
        foreach(var e in mobs)ClearVerse(e);
        foreach(var e in resting)ClearVerse(e);
    }
    static void ClearVerse(Enemy e){
        e.verses=0;e.verseEnd=e.verseTick=0;e.versePassed=false;
    }
    void Stamp(SealFx type,V a,V b,float duration,float width,float after=0){
        // A storm of sparks must never evict a pending echo that still owns a hit.
        if(after<=0&&_traces.Count>=84)return;
        _traces.Add(new Trace{type=type,a=a,b=b,total=duration,life=duration,width=width,amount=after});
    }
    void AccentHit(float power=1){
        _styleCasts++;
        shake=Max(shake,2.6f*power);_visualKick=.24f;
        if(_styleSound<=0){Sound(12+(int)job);_styleSound=.16f;}
    }
    void StyleDamage(Enemy e,float amount,bool impact=true){
        if(e.hp<=0||amount<=0)return;
        float before=e.hp+e.armour,flash=e.flash;
        Damage(e,amount*(1+Tempers*vigils.temperBonus),V.zero,0,true);
        e.flash=Max(flash,impact?.067f:.018f);
        _styleDamage+=Max(0,before-Max(0,e.hp)-e.armour);
        if(impact)Stamp(SealFx.Spark,e.p,e.p,.19f,24);
    }
    static bool InDisc(Enemy e,V origin,float radius){
        float reach=radius+e.r;
        return e.hp>0&&(e.p-origin).sqrMagnitude<=reach*reach;
    }
    bool InReach(Enemy e,V origin,float radius)=>InDisc(e,origin,radius)&&Visible(origin,e.p);
    void BurstAt(V centre,float radius,float power,Enemy skip=null){
        foreach(var e in mobs)if(e!=skip&&InReach(e,centre,radius))StyleDamage(e,power);
    }
    void ShootEdge(Missile kind,V p,V d,float damage,float distance,float radius,int pierce=8,float delay=0,Volley volley=null){
        if(!OpenAt(p)||onBridge)return;
        _edges.Add(new EdgeShot{p=p,d=Unit(d,face),distance=distance,amount=damage,type=kind,
            radius=radius,through=pierce,delay=delay,volley=volley??new Volley()});
    }
    void AdvanceEdges(float dt){
        for(int i=_edges.Count-1;i>=0;i--){
            EdgeShot b=_edges[i];
            if(b.delay>0){b.delay-=dt;continue;}
            float travel=Min(b.distance,dt*(b.type==Missile.Crest?940:1120));
            V end=b.p+b.d*travel;
            bool blocked=!Visible(b.p,end);
            if(!blocked)foreach(var e in mobs){
                if(e.hp<=0||b.volley.hits.Contains(e)||!InDisc(e,b.p,b.radius+travel)||
                    Segment(e.p,b.p,end,out float u)>b.radius+e.r||!Visible(V.Lerp(b.p,end,u),e.p))continue;
                b.volley.hits.Add(e);
                if(b.type==Missile.Venom)AddVerse(e,1);
                if(b.type==Missile.Crest&&HasTrait(PathNode.Finisher)&&b.amount>=vigils.rend*4){
                    Stamp(SealFx.Wave,e.p,e.p,.26f,118);BurstAt(e.p,118,vigils.rend*.55f,e);
                }
                if(b.type==Missile.Crest)_visualKick=.24f;
                StyleDamage(e,b.amount);if(--b.through<=0)break;
            }
            b.p=end;b.distance-=travel;
            if(blocked||b.distance<=0||b.through<=0)_edges.RemoveAt(i);
        }
    }
    void OpenWhirl(){
        if(!NativePath||job!=Job.Knight||onBridge||_whirl>vigils.whirlSeconds-.22f)return;
        NodeUsed(PathNode.Orbit);
        _spinFrom=Angle(face);_spinTotal=_whirl=vigils.whirlSeconds;
        // Starting the spin is not a hit. The main weapon owns hit stop and camera recoil.
        _whirlPulse=0;_extension=_spinHit=0;_styleCasts++;
    }
    void BladeSurge(){
        if(_force==0)return;
        int charges=_force;_force=0;
        float power=vigils.rend*(1+charges*(Learned(PathNode.Finisher)?1.35f:.79f));
        // Additional fronts buy width. The middle blade is visited first by the reverse sweep.
        var fan=new Volley();
        NodeUsed(PathNode.Fork);
        if(Learned(PathNode.Fork))for(int i=-1;i<=1;i+=2)
            ShootEdge(Missile.Crest,hero,Dir(Angle(face)+i*.62f),power*.60f,383,36,8,0,fan);
        ShootEdge(Missile.Crest,hero,face,power,374+56*charges,38+charges*11,8,0,fan);
        if(Learned(PathNode.Echo)&&charges==3)ShootEdge(Missile.Crest,hero,face,power*.7f,526,63,8,.18f);
        Proc("断潮  ·  "+charges+" 势");_styleCasts++;
    }
    void WhirlStep(float dt){
        if(_whirl<=0)return;
        _whirl-=dt;_whirlPulse-=dt;
        if(_whirlPulse>0)return;
        _whirlPulse+=.205f;
        foreach(var e in mobs){
            if(!InReach(e,hero,BladeReach))continue;
            if(Learned(PathNode.Orbit)&&!e.boss&&!e.captain&&e.armour<=0&&e.wind<=0&&e.charge<=0){
                V d=hero-e.p;
                e.p=Slide(e.p,Unit(d,face)*Min(24,Max(0,d.magnitude-62)));
            }
            if(Learned(PathNode.Brand))e.fracture=Max(e.fracture,2);
            StyleDamage(e,vigils.edge);
            _missCount=0; // The spin connected even when the blade passed clear.
            if(_spinHit++==0){
                _visualKick=.24f;
                _force=Min(3,_force+1);
                if(Learned(PathNode.Flow)){dashCd=Max(0,dashCd-.22f);GainEnergy(5);}
            }
            if((e.boss||e.hp<=0)&&Learned(PathNode.Spread)&&_extension<2){
                _extension++;_whirl+=.205f;_spinTotal+=.205f;
            }
        }
    }

    void AddVerse(Enemy e,int n){
        if(e==null||e.hp<=0)return;
        int before=Marks(e);
        bool rogue=job==Job.Rogue,bard=job==Job.Bard;
        if(rogue)NodeUsed(PathNode.Orbit);
        float duration=rogue?vigils.venomSeconds+(Learned(PathNode.Orbit)?1.5f:0):
            bard?vigils.dirgeSeconds+(Learned(PathNode.Brand)?2:0):4;
        e.verses=Min(MarkCap,before+n);e.verseEnd=runTime+duration;
        if(before==0)e.verseTick=runTime+.43f;
        _focusMark=e;
        if(bard&&Learned(PathNode.Brand))e.weaken=Max(e.weaken,duration);
        if(rogue&&e.verses>=5&&Learned(PathNode.Brand))e.fracture=Max(e.fracture,2.2f);
        if(job==Job.Mage&&before<3&&e.verses==3){
            if(!e.boss&&!e.captain&&e.armour<=0){
                e.stun=Max(e.stun,vigils.freeze*(Learned(PathNode.Brand)?1.5f:1));e.wind=e.charge=0;
            }
            Stamp(SealFx.Crystal,e.p,e.p,.44f,69);
        }
    }
    void Sing(V origin,bool fromSkill){
        float r=fromSkill?555:350;
        int hits=0;
        foreach(var e in mobs){
            int n=Marks(e);if(n==0||!InReach(e,origin,r))continue;
            hits++;Stamp(SealFx.Chain,origin,e.p,.26f,24);
            float amount=vigils.chorus*n*(n==3&&Learned(PathNode.Finisher)?1.7f:1)*(1+_chorusBonus);
            Strike(e.p,StrikeLight.Chime,108,RoleColor,.76f);
            StyleDamage(e,amount);Stamp(SealFx.Toll,e.p,e.p,.44f,108);
            if(Learned(PathNode.Echo))Stamp(SealFx.Quiet,e.p,e.p,.32f,89,amount*.6f);
            if(Learned(PathNode.Flow)){skillCd=Max(0,skillCd-.33f);GainEnergy(3);}
            e.verses=1;
        }
        if(hits>0){_chorusBonus=0;Proc("和鸣  ·  "+hits+" 道咒音");AccentHit();}
    }
    void Shatter(Enemy e){
        int n=Marks(e);if(n<(Learned(PathNode.Finisher)?3:2))return;
        float damage=vigils.breakIce*(n==3?(Learned(PathNode.Finisher)?1.9f:1.26f):1);
        NodeUsed(PathNode.Orbit);
        float r=Learned(PathNode.Orbit)?191:126;
        ClearVerse(e);
        Stamp(SealFx.Blades,hero,e.p,.29f,58);
        Strike(e.p,StrikeLight.Frost,r,IceBlue,1);
        Stamp(SealFx.Crystal,e.p,e.p,.38f,r);
        StyleDamage(e,damage);
        foreach(var other in mobs)if(other!=e&&InReach(other,e.p,r)){
            if(Learned(PathNode.Orbit))AddVerse(other,1);
            StyleDamage(other,damage*.48f);
        }
        if(Learned(PathNode.Flow)){mana=Min(MaxMana,mana+2);skillCd=Max(0,skillCd-.6f);}
        if(Learned(PathNode.Echo))Stamp(SealFx.Quiet,hero,e.p,.33f,81,damage*.6f);
        Proc("霜碎  ·  "+n+" 层");AccentHit(1.35f);
    }
    void Extract(Enemy e){
        int n=Marks(e);if(n==0)return;
        float power=vigils.excision*n*(Learned(PathNode.Finisher)&&e.hp<e.max*.5f?1.8f:1);
        Strike(e.p,StrikeLight.Split,82,RoleColor,1,face);
        ClearVerse(e);StyleDamage(e,power);
        if(Learned(PathNode.Flow))skillCd=Max(0,skillCd-.45f*n);
        Stamp(SealFx.Blades,e.p,e.p,.32f,82);AccentHit();Proc("拔毒  ·  "+n+" 层");
    }
    void ReturnCut(V from){
        if(!NativePath||onBridge)return;
        Stamp(SealFx.Blades,from,hero,.28f,41);
        foreach(var e in mobs)if(Marks(e)>0&&Segment(e.p,from,hero,out float u)<e.r+82&&Visible(V.Lerp(from,hero,u),e.p))
            Extract(e);
        if(Learned(PathNode.Echo))Stamp(SealFx.Quiet,from,hero,.31f,68,66);
    }

    void PlantPeg(V p,bool reserve=false){
        if(onBridge||!OpenAt(p))return;
        foreach(var t in _pegs)if((t.p-p).sqrMagnitude<39*39)return;
        if(_pegs.Count>=StakeCap)_pegs.RemoveAt(0);
        _pegs.Add(new Peg{p=p,time=9,armed=vigils.prime*(Learned(PathNode.Flow)?.36f:1),reserve=reserve});
        Stamp(SealFx.Pin,p,p,.31f,72);
    }
    void OrderMine(V a,V b){
        foreach(var t in _pegs){
            if(t.forced||t.armed>0&&!Learned(PathNode.Finisher))continue;
            if(Segment(t.p,a,b,out float u)>184||!Visible(t.p,V.Lerp(a,b,u)))continue;
            t.forced=true;t.delay=t.delay<0?.05f:Min(t.delay,.05f);
        }
    }
    void Detonate(Peg t){
        NodeUsed(PathNode.Orbit);NodeUsed(PathNode.Fork);
        float radius=Learned(PathNode.Orbit)?204:157;
        int count=0;bool boss=false;
        foreach(var e in mobs){
            if(!InReach(e,t.p,radius))continue;
            count++;boss|=e.boss;
            if(Learned(PathNode.Brand))e.exposed=4;
            if(Learned(PathNode.Orbit)&&!e.boss&&!e.captain&&e.charge<=0&&e.wind<=0)e.stun=Max(e.stun,.54f);
            StyleDamage(e,vigils.shrapnel*(t.forced&&Learned(PathNode.Finisher)?1.7f:1));
        }
        Strike(t.p,StrikeLight.Thorn,radius,HotAmber);
        Stamp(SealFx.Trap,t.p,t.p,.38f,radius);
        AccentHit(count>0?1.18f:.28f);
        if(Learned(PathNode.Echo))foreach(var p in _pegs){
            if(p.delay>=0||(p.p-t.p).sqrMagnitude>340*340||!Visible(t.p,p.p))continue;
            p.delay=.16f;p.forced=t.forced;Stamp(SealFx.Chain,t.p,p.p,.18f,7);
        }
        if(Learned(PathNode.Fork)){
            var volley=new Volley();
            for(int i=0;i<6;i++)ShootEdge(Missile.Steel,t.p,Dir(i*PI/3),27,288,14,4,0,volley);
        }
        if(count>0&&Learned(PathNode.Flow)){dashCd=Max(0,dashCd-.19f);skillCd=Max(0,skillCd-.43f);}
        if((count>=2||boss)&&!t.reserve&&Learned(PathNode.Spread))PlantPeg(t.p,true);
    }
    void StepPegs(float dt){
        for(int i=_pegs.Count-1;i>=0;i--){
            var t=_pegs[i];t.time-=dt;t.armed-=dt;
            if(t.time<=0){_pegs.RemoveAt(i);continue;}
            if(t.delay>=0){
                t.delay-=dt;
                if(t.delay<=0){_pegs.RemoveAt(i);Detonate(t);}
            }else if(t.armed<=0){
                foreach(var e in mobs)if(InReach(e,t.p,vigils.trip)){t.delay=.11f;break;}
            }
        }
    }
    void ClassStep(V from){
        if(!_styleDash||!NativePath||onBridge)return;
        _styleDash=false;
        bool clear=Visible(from,hero);
        if(clear&&BladeTide){
            bool hit=false;
            foreach(var e in mobs)if(e.hp>0&&Segment(e.p,from,hero,out float u)<=e.r+36&&Visible(e.p,V.Lerp(from,hero,u))){
                StyleDamage(e,21);hit=true;
            }
            if(hit){skillCd=Max(0,skillCd-.44f);Stamp(SealFx.Blades,from,hero,.23f,30);}
        }
        if(job==Job.Hunter||job==Job.Mage)NodeUsed(PathNode.Step);
        if(job==Job.Hunter){
            PlantPeg(from);if(Learned(PathNode.Step))PlantPeg(hero);
        }else if(job==Job.Mage&&Learned(PathNode.Step)){
            foreach(var p in new[]{from,hero}){
                Stamp(SealFx.Crystal,p,p,.36f,94);
                foreach(var e in mobs)if(InReach(e,p,94))AddVerse(e,1);
            }
        }else if(job==Job.Bard&&Learned(PathNode.Step)){
            int left=3;
            foreach(var e in mobs)if(InReach(e,hero,186)){
                NodeUsed(PathNode.Step);AddVerse(e,1);Stamp(SealFx.Chain,hero,e.p,.29f,25);if(--left==0)break;
            }
        }else if(clear&&(job==Job.Rogue||job==Job.Knight)){
            foreach(var e in mobs)if(e.hp>0&&Segment(e.p,from,hero,out float u)<e.r+31&&Visible(e.p,V.Lerp(from,hero,u))){
                NodeUsed(PathNode.Step);
                if(job==Job.Knight){
                    _force=Min(3,_force+(Learned(PathNode.Step)?2:1));
                    if(Learned(PathNode.Step))OpenWhirl();
                    break;
                }
                if(Learned(PathNode.Step))AddVerse(e,2);
            }
        }
    }
    void ClassSwing(int move){
        if(!NativePath||onBridge||job!=Job.Knight)return;
        if(move==3)OpenWhirl();
        if(move==2)BladeSurge();
    }
    void ClassWeapon(Enemy e,int move,V forward,bool first){
        if(!NativePath||onBridge||job==Job.Knight)return;
        // A lethal opener may still pass its mark on to a neighbour.
        if(job==Job.Bard){
            if(e.hp<=0&&(e.verses==0||e.verseEnd<=runTime)){e.verses=1;e.verseEnd=runTime+1;}
            else AddVerse(e,1);
            if(move==2&&first){
                if(Learned(PathNode.Fork)){
                    int left=2;
                    foreach(var other in mobs)if(other!=e&&InReach(other,e.p,369)){
                        NodeUsed(PathNode.Fork);Stamp(SealFx.Hawk,e.p,other.p,.32f,19);AddVerse(other,1);StyleDamage(other,36);
                        if(--left==0)break;
                    }
                }
                Sing(hero,false);
            }
        }else if(job==Job.Mage){
            AddVerse(e,1+(move==0&&Learned(PathNode.Brand)?1:0));
            if(move==2||move==3)Shatter(e);
            else if(first){
                NodeUsed(PathNode.Fork);
                int n=Learned(PathNode.Fork)?2:1;
                var fan=new Volley();fan.hits.Add(e);
                for(int j=-n;j<=n;j++)ShootEdge(Missile.Ice,e.p,Dir(Angle(forward)+j*.39f),vigils.splinter,254,17,n,0,fan);
            }
        }else if(job==Job.Rogue){
            bool back=Behind(e,hero);
            AddVerse(e,back?(Learned(PathNode.Brand)?3:2):1);
            if(first&&back&&Learned(PathNode.Fork)){
                NodeUsed(PathNode.Fork);
                var fan=new Volley();fan.hits.Add(e);
                for(int i=-1;i<=1;i+=2)ShootEdge(Missile.Venom,e.p,Dir(Angle(forward)+.6f*i),24,258,17,5,0,fan);
            }
            if(move==2&&Marks(e)>=3&&!CanReturn)Extract(e);
        }else if(move==2&&first)OrderMine(e.p,e.p);
    }
    void ClassTechnique(){
        if(!NativePath||onBridge)return;
        if(job==Job.Knight){_force=Min(3,_force+1);OpenWhirl();}
        if(job==Job.Bard){
            foreach(var e in mobs)if(InReach(e,hero,328))AddVerse(e,1);
            Sing(hero,true);
        }
        if(job==Job.Mage){
            foreach(var e in mobs)if(InReach(e,fieldAt,136)){
                if(Learned(PathNode.Finisher))AddVerse(e,1);
                Shatter(e);
            }
        }
    }
    void ClassArt(V centre){
        if(!MasterArt||onBridge)return;
        Stamp(SealFx.Wave,centre,centre,.49f,216);
        if(job==Job.Knight){
            _force=3;Proc("满势  ·  J 重击劈波");
        }else if(job==Job.Bard){
            foreach(var e in mobs)if(InReach(e,centre,315))AddVerse(e,3);
            Sing(centre,true);
        }else if(job==Job.Mage){
            foreach(var e in mobs)if(InReach(e,centre,176)){
                AddVerse(e,3);Shatter(e);
            }
        }else if(job==Job.Rogue){
            foreach(var e in mobs)if(InReach(e,centre,205))Extract(e);
        }else{
            foreach(var peg in _pegs)if((peg.p-centre).sqrMagnitude<304*304&&Visible(peg.p,centre)){
                peg.forced=true;peg.delay=.061f;
            }
            PlantPeg(centre,true);
        }
    }
    void VerseDeath(Enemy e){
        if(e.versePassed||e.verses<=0||e.verseEnd<runTime)return;
        e.versePassed=true;
        if(e.boss)return;
        if(job==Job.Mage&&Learned(PathNode.Spread)){
            var fan=new Volley();
            for(int i=0;i<6;i++)ShootEdge(Missile.Ice,e.p,Dir(i*PI/3),27,242,16,1,0,fan);
            Stamp(SealFx.Crystal,e.p,e.p,.29f,83);
        }
        if(job==Job.Bard||job==Job.Rogue&&Learned(PathNode.Spread)){
            int others=0;
            bool song=job==Job.Bard;
            if(song)NodeUsed(PathNode.Orbit);
            float radius=song?(Learned(PathNode.Orbit)?420:283):170;
            foreach(var g in mobs)if(g!=e&&InReach(g,e.p,radius)){
                AddVerse(g,song?1:2);Stamp(SealFx.Hawk,e.p,g.p,.38f,19);
                others++;
                if(song&&others>=(Learned(PathNode.Orbit)?4:2))break;
            }
            if(song&&Learned(PathNode.Spread)){
                if(others==0)_chorusBonus=.5f;
                Stamp(SealFx.Toll,e.p,e.p,.42f,145);BurstAt(e.p,145,33);
            }
        }
    }
    void StepStyle(float dt){
        if(!NativePath)return;
        if(onBridge){
            if(_styleDash||_whirl>0||_force>0||_edges.Count+_traces.Count+_pegs.Count>0||_focusMark!=null)ClearStyle();
            return;
        }
        _styleSound-=dt;_visualKick-=dt;
        for(int i=_traces.Count-1;i>=0;i--){
            var t=_traces[i];t.life-=dt;
            if(t.life>0)continue;
            _traces.RemoveAt(i);
            if(t.amount<=0)continue;
            if(job==Job.Rogue){
                foreach(var e in mobs)if(e.hp>0&&Segment(e.p,t.a,t.b,out float u)<e.r+t.width&&Visible(V.Lerp(t.a,t.b,u),e.p))StyleDamage(e,t.amount);
            }else BurstAt(t.b,t.width,t.amount);
            Stamp(SealFx.Wave,t.b,t.b,.23f,t.width);
        }
        if(job==Job.Knight)WhirlStep(dt);
        if(job==Job.Hunter)StepPegs(dt);
        AdvanceEdges(dt);
        if(job==Job.Rogue||job==Job.Bard){
            foreach(var e in mobs)if(Marks(e)>0&&e.verseTick<=runTime){
                e.verseTick+=.43f;
                StyleDamage(e,e.verses*(job==Job.Rogue?vigils.venom:vigils.refrain),false);
            }
        }
        foreach(var e in mobs)if(e.hp<=0)VerseDeath(e);
    }
}
