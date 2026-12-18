using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
using System.Collections.Generic;

public partial class Dusk {
    // The ferry garrison has its own alert and attack budget. No scene-wide broadcast.
    sealed class Watch {
        public readonly List<Enemy> guards=new List<Enemy>(5);
        public float nextStart;
    }
    sealed class Sentry {
        public V forward,patrol,interest,lastSeen;
        public float inspect,notice,callout,crash,pause,steps,pinned,turnAfter;
        public int flank;
        public bool outbound,moving;
    }
    const float FrontSight=450,SideSight=300,RearSight=180,SoundReach=305;
    const float SearchTime=2.65f,WatchLeash=960,AttackGap=.38f,ChargeRunup=195;
    void PostGuard(Enemy e,int i){
        var team=e.site.watch??=new Watch();
        team.guards.Add(e);
        // The western lancer patrols the alley. The two sentries on the quay face out.
        e.watch=new Sentry{
            forward=Unit(new V(i switch{0=>-.35f,1=>.15f,2=>.8f,3=>.25f,_=>-.24f},1),V.up),
            patrol=e.home+(i==4?new V(8,182):V.zero),flank=i%2==0?1:-1
        };
        ResetPost(e);
    }
    void ResetPost(Enemy e){
        var w=e.watch;
        e.p=e.home;e.alert=e.returning=false;e.lostSight=e.wind=e.charge=e.rest=e.stun=0;
        e.push=V.zero;e.path.Clear();
        w.inspect=w.notice=w.callout=w.crash=w.pinned=w.turnAfter=w.steps=0;
        w.outbound=true;w.moving=false;w.pause=.65f;
        Look(e,w.forward);
    }
    static void Look(Enemy e,V toward){
        e.dir=Unit(toward,e.dir);
        if(Abs(e.dir.x)>.09f)e.facing=e.dir.x<0?-1:1;
    }
    static float Sight(V facing,V toward){
        float dot=V.Dot(facing,toward);
        return dot>=.5f?FrontSight:dot>-.5f?SideSight:RearSight;
    }
    void Engage(Enemy e,bool struck){
        var w=e.watch;
        if(!e.alert){
            e.cd=struck?.20f:.31f;
            e.path.Clear();w.callout=.38f;
        }
        e.returning=false;e.alert=true;e.site.RaiseAlarm();
        w.lastSeen=hero;e.lostSight=w.notice=w.inspect=0;
        if(!struck)return;
        // Only the victim's immediate neighbours hear the blow. Never pass a hero pointer.
        foreach(var other in e.site.watch.guards){
            if(other==e||other.hp<=0||other.alert||other.returning||other.watch.inspect>0)continue;
            if((other.p-e.p).sqrMagnitude>SoundReach*SoundReach)continue;
            other.watch.interest=e.p;other.watch.inspect=1.35f;other.path.Clear();
        }
    }
    void ReturnToPost(Enemy e){
        e.alert=false;e.returning=true;e.lostSight=e.wind=e.charge=0;
        e.watch.inspect=e.watch.notice=e.watch.pinned=0;e.path.Clear();
    }
    bool WatchDuty(Enemy e,float dist,float dt){
        var w=e.watch;
        w.callout-=dt;w.crash-=dt;
        var offset=hero-e.p;
        if(e.returning){
            var step=Next(e.p,e.home,e.path)-e.p;
            Look(e,step);e.p=Slide(e.p,V.ClampMagnitude(step,dt*206));
            if((e.p-e.home).sqrMagnitude<10*10&&Visible(e.p,e.home))ResetPost(e);
            return false;
        }
        if(e.alert){
            bool committed=e.charge>0||e.wind>0;
            if(!committed&&(e.p-e.home).sqrMagnitude>WatchLeash*WatchLeash){
                ReturnToPost(e);return false;
            }
            if(dist<=730&&CanHit(e)){
                if(e.lostSight>0)e.path.Clear();
                w.lastSeen=hero;e.lostSight=0;return true;
            }
            // A committed swing keeps its old heading. After sight breaks, pursue only memory.
            e.lostSight+=dt;
            if(committed)return true;
            if(e.lostSight>=SearchTime){ReturnToPost(e);return false;}
            if(e.rest>0||e.stun>0)return false;
            if((e.p-w.lastSeen).sqrMagnitude>22*22){
                V to=Next(e.p,w.lastSeen,e.path)-e.p;
                Look(e,to);e.p=Slide(e.p,V.ClampMagnitude(to,e.speed*dt));
            }
            return false;
        }
        bool visible=dist<=Sight(e.dir,Unit(offset,e.dir))&&CanHit(e);
        if(visible){
            w.notice+=dt;Look(e,offset);
            if(dist<=RearSight||w.notice>=.23f){Engage(e,false);return true;}
            return false;
        }
        w.notice=0;
        if(w.inspect>0){
            w.inspect-=dt;
            V to=Next(e.p,w.interest,e.path)-e.p;
            Look(e,to);e.p=Slide(e.p,V.ClampMagnitude(to,dt*76));
            if(w.inspect<=0)ReturnToPost(e);
            return false;
        }
        if(w.patrol==e.home){Look(e,w.forward);return false;}
        if(w.pause>0){w.pause-=dt;Look(e,w.forward);return false;}
        V goal=w.outbound?w.patrol:e.home;
        Look(e,goal-e.p);Follow(e,goal,62,dt);
        if((e.p-goal).sqrMagnitude<8*8){w.outbound=!w.outbound;w.pause=1.3f;}
        return false;
    }
    bool WatchOpening(Enemy e){
        if(runTime<e.site.watch.nextStart)return false;
        foreach(var ally in e.site.watch.guards){
            if(ally!=e&&ally.hp>0&&(ally.type==1)==(e.type==1)&&(ally.wind>0||ally.charge>0))return false;
        }
        return true;
    }
    // Move around the target without changing sides every tick at a corner.
    bool FlankStep(Enemy e,float radius,float lateral,float dt){
        var w=e.watch;
        V side=Turn(e.dir)*w.flank;
        V anchor=hero-e.dir*radius;
        V goal=anchor+side*lateral;
        bool Free(V p)=>OpenAt(p)&&Visible(e.p,p);
        if(!Free(goal)){
            if(w.turnAfter<=runTime&&Free(anchor-side*lateral)){
                goal=anchor-side*lateral;w.flank=-w.flank;w.turnAfter=runTime+.55f;
            }else goal=anchor;
        }
        V before=e.p;
        e.p=Slide(e.p,V.ClampMagnitude(goal-e.p,dt*e.speed));
        return (e.p-before).sqrMagnitude>.0001f;
    }
    bool WatchFootwork(Enemy e,float dist,float dt){
        var w=e.watch;
        if(e.type==1){
            // Archers step away when rushed, but can be pinned against a wall.
            if(dist<228&&w.pinned<.66f){
                bool moved=FlankStep(e,322,66,dt);
                w.pinned+=moved?dt:.25f;
                return true;
            }
            if(dist>250)w.pinned=0;
            if(dist<372&&!WatchOpening(e)){
                FlankStep(e,322,96,dt*.72f);return true;
            }
            return false;
        }
        if(dist>355){w.pinned=0;return false;}
        foreach(var ally in e.site.watch.guards){
            if(ally==e||ally.hp<=0||ally.type==1||!ally.alert)continue;
            if(ally.wind>0||ally.charge>0||(ally.rest>0&&(ally.p-hero).sqrMagnitude<145*145)){
                FlankStep(e,e.type==2?238:188,60,dt);
                return true;
            }
        }
        if(e.type==2&&dist<ChargeRunup&&w.pinned<1.35f){
            bool moved=FlankStep(e,238,60,dt);
            w.pinned+=moved?dt:dt*3;
            return true;
        }
        if(dist>=ChargeRunup)w.pinned=0;
        if(e.cd>.26f&&dist<145){FlankStep(e,188,60,dt);return true;}
        return false;
    }
    // Stop at the first solid cell instead of sliding along a grazing wall.
    float Lane(Enemy e,float length,bool charge){
        V from=e.p;
        float last=0;
        while(last<length){
            float next=Min(last+12,length);
            V point=e.p+e.dir*next;
            if(charge ? !Pass(from,point,false) : !OpenAt(point))break;
            from=point;last=next;
        }
        return last;
    }
    void LancerRush(Enemy e,float dt){
        float step=Min(dt,e.charge)*(e.length/.23f);
        float moved=Lane(e,step,true);
        e.p+=e.dir*moved;
        if((e.p-hero).magnitude<e.width+10&&CanHit(e))Hurt(14,e.dir);
        e.charge-=dt;
        if(moved<step){
            e.charge=0;e.stun=e.watch.crash=.75f;
            Burst(e.p,Gold,11,195);Ring(e.p,Gold,60,.25f);Sound(4);
        }
        if(e.charge<=0)e.rest=.68f;
    }
    void WatchMark(Enemy e,V p,float h){
        var w=e.watch;
        V mark=p-V.up*(h+10);
        if(w.crash>0){
            for(int i=0;i<3;i++){
                V at=mark+Proj(Dir(visual*7+i*PI*2/3))*13;
                Gem(at,3,5,Gold);
            }
        }else if(w.callout>0){
            Glow(mark,19,24,A(Red,.65f));Gem(mark-V.up*4,4,10,Coral);Gem(mark+V.up*10,3,3,Ivory);
        }else if(w.notice>0||w.inspect>0||e.lostSight>0){
            Color tint=e.alert?Mint:Gold;
            Glow(mark,20,22,A(Black,.88f));
            Arc(mark-V.up*4,7,PI,2*PI+.5f,2.6f,tint,1,15);
            Line(mark+new V(5,-1),mark+V.up*5,2.5f,tint);Gem(mark+V.up*10,2.5f,3,tint);
        }
    }
}
