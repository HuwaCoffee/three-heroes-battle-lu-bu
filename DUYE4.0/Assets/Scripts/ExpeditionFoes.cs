using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    string WildBossName(Unit unit){
        int id=unit.wildSite;
        if(IsRaid(id))return "夜袭统领 · "+Isles[id].name;
        return id switch{
            6=>"铁壁卫长",9=>"黑铁军团长",17=>"铸械监军",19=>"吞星巨兽",20=>"熔岩祭司",
            26=>"灰岩监工",28=>"火铳队长",32=>"第一夜 · 断誓骑士",33=>"第二夜 · 烬火司祭",
            34=>"铸钟之王 · 终暮",_=>id>=0&&id<32?Isles[id].name+" · 守卫长":"雾中守卫"
        };
    }
    V WildHome(int site)=>site<32?Isles[site].p:site==WildEnd?WildFinal:Isles[wild.guard].p;
    V WildImpactPoint(Unit e,V goal){
        V home=e.road!=null?e.road.home:WildHome(e.wildSite);
        var point=WildBound(home+V.ClampMagnitude(goal-home,e.wildSite<32?14:16));
        if(OnIce(point)||WildBlocked(e.p,point)){
            V free=e.p;
            for(int n=1;n<=18;n++){
                V p=V.Lerp(e.p,point,n/18f);
                if(OnIce(p)||WildBlocked(free,p))break;
                free=p;
            }
            point=free;
        }
        return point;
    }
    float WildDistance(V point,out Ash nearest){
        float best=float.MaxValue;nearest=null;
        for(int i=0;i<TargetCount;i++){
            var c=Living(i);if(c==null)continue;
            float d=Dist(c.h.p,point);if(d<best){best=d;nearest=c;}
        }
        return best;
    }
    Unit WildSpawn(int site,int kind,V p,int hp,bool lead=false){
        if(mob.Count>=32)return null;
        int count=wild.players;
        int life=RoundToInt(hp*(count==3?enemies[kind].trio:count==2?enemies[kind].duo:1f));
        p=WildBound(p);
        var e=_inRoom?TeamSpawn(kind,p,life,site):Spawn(kind,p);
        if(e==null)return null;
        e.hp=e.max=life;e.wildSite=site;e.wildLead=lead;
        e.wildSkill=lead?3.2f:9;e.cool=1.05f;
        if(site<32){e.post41=p;if(!lead)e.origin=p;}
        if(kind==4){
            boss=e;
            if(site==19)e.speed*=1.34f;
            Ring(p,2.6f,violet,.75f);
        }
        return e;
    }
    void WildGarrison(int site){
        string t=Isles[site].type;
        bool raid=IsRaid(site);
        V anchor=Isles[site].p;
        bool large=t=="fort"||t=="altar"||t=="beast";
        // Keep two of the former opening guards for a flank attack mid-fight.
        int guards=large?5:t=="camp"&&!raid?2:4;
        WildTuning cfg=wild.tuning;
        int hp=raid?cfg.raidHP:t switch{
            "camp"=>site==1?cfg.firstCampHP:cfg.campHP,"forge"=>cfg.forgeHP,
            "elite"=>cfg.eliteHP,"shrine"=>cfg.shrineHP,"fort"=>cfg.fortHP,
            "altar"=>cfg.altarHP,"beast"=>cfg.beastHP,_=>cfg.campHP
        };
        float age=wild.phase==2&&!raid?1.28f:1;
        V post=anchor+Z*(site==13?3.8f:site==29?3:1);
        if(WildSpawn(site,large?4:3,post,RoundToInt(age*hp),true)==null)return;
        wild.active[site]=1;
        for(int j=0;j<guards;j++){
            bool heavy=j==0&&(large||raid||t=="elite");
            int kind=heavy?3:(j%3==1||site==28&&j%2==0)?2:1;
            float a=2*PI*j/guards+site*.47f;
            V p=anchor+Dir(a)*(4.2f+1.4f*(j%2));
            if(site==13)p=anchor+(j switch{0=>new V(-2.4f,0,-4.75f),1=>new V(7.6f,0,1),2=>new V(2.4f,0,-4.75f),_=>new V(-4,0,2.9f)});
            if(site==29&&j<2)p=anchor+new V(j==0?3:-2,0,j==0?-.8f:1);
            if(site==1&&j<2)p=anchor+new V(j==0?-2.6f:2.7f,0,-3);
            WildSpawn(site,kind,p,RoundToInt(enemies[kind].hp*age*(large?1.76f:1.32f)));
        }
        WildVanguard(site,anchor,large);
        if(large||raid)PlayFrom("Warden",post,.53f,.91f);
    }
    // A missed red slam opens melee captains. At ranged sites, taking out the
    // standard bearer instead creates a longer opening without gating the kill.
    static bool WildPunishable(Unit u){
        int i=u.wildSite;
        if(!u.wildLead||i<1||i>=WildFirst)return false;
        string t=Isles[i].type;
        return t=="camp"||t=="forge"||t=="beast"||t=="elite"&&i!=26&&i!=28;
    }
    bool WildCanRush(Unit u,float distance){
        // A single aimed charge after the flank arrives gives ranged players
        // a chance to bait a miss. The starter camp keeps its simple wind-up.
        return u.kind==3&&WildPunishable(u)&&u.wildSite!=1&&!u.wildRushed&&
            wild.active[u.wildSite]>=2&&distance>4.2f&&distance<10.5f&&u.wildOpening<=0;
    }
    float WildOpeningDuration(Unit lead)=>lead.wildSite>=WildFirst?wild.tuning.nightCounterSeconds:
        WildPunishable(lead)?wild.tuning.dodgeOpeningSeconds:wild.tuning.bannerOpeningSeconds;
    void WildExpose(Unit lead){
        if(lead.hp<=0||lead.wildSite<1||lead.wildSite>=WildFirst)return;
        lead.wildOpening=WildOpeningDuration(lead);
        if(WildPunishable(lead)){
            // Repeated clean dodges must not suppress the beast's rune pattern.
            lead.wildSkill=Max(lead.wildSkill,.65f);
        }else{
            lead.wildSkill=Max(lead.wildSkill,lead.wildOpening+.35f);
            lead.act=0;lead.v=V.zero;
            lead.stun=Max(lead.stun,1.25f);lead.cool=Max(lead.cool,1.8f);
        }
        Ring(lead.p,lead.size*1.4f,gold,.52f);
        PlayFrom("GuardBreak",lead.p,.54f,1.04f);
    }
    void WildDrawOpenings(){
        foreach(var u in mob){
            if(u.hp<=0||(h.p-u.p).sqrMagnitude>625)continue;
            if(u.paymaster&&u.wait<=0){
                V foot=u.p+Y*.13f;
                glow.Halo(foot,1.05f,.059f,A(gold,.69f),clock*.8f,PI*.76f,20);
                glow.Halo(foot,1.05f,.059f,A(gold,.69f),clock*.8f+PI,PI*.76f,20);
            }
            if(u.wildOpening<=0)continue;
            float remaining=Clamp01(u.wildOpening/Max(.01f,WildOpeningDuration(u)));
            float radius=u.size*1.06f;
            V feet=u.p+Y*.11f;
            // Gold brackets identify the vulnerable enemy. They drain toward
            // the flanks at the same rate as the opening bar, even when paused.
            float half=remaining*1.33f;
            foreach(int side in sides){
                float angle=side*PI*.5f;
                glow.Halo(feet,radius-.045f,.16f,A(gold,.25f),angle-half,2*half,20);
                glow.Halo(feet,radius,.065f,gold,angle-half,2*half,20);
                V axis=X*side;
                V point=feet+axis*(radius+.085f+.16f*Seg(remaining,.86f,1));
                ThreatChevron(point,-axis,.42f,gold);
                glow.Disc(point,.28f,A(gold,.56f),true);
            }
        }
    }
    void WildFlank(Unit lead,int stage){
        int i=lead.wildSite;
        bool large=lead.kind==4;
        float age=wild.phase==2&&!IsRaid(i)?1.28f:1;
        // Bring them in on opposite sides, within the clearing and off the
        // nearest hero's feet. The bearer moves into melee instead of retreating.
        V home=Isles[i].p;
        WildDistance(lead.p,out var player);
        if(player==null)return;
        V axis=(player.h.p-lead.p).normalized;
        if(axis.sqrMagnitude<.1f)axis=Z;
        V flank=V.Cross(Y,axis)*(stage%2==1?1:-1);
        V center=home+V.ClampMagnitude(lead.p-home,6);
        for(int j=0;j<2;j++){
            bool banner=j==0&&!WildPunishable(lead);
            int kind=j==0||Isles[i].type=="camp"&&!IsRaid(i)?1:2;
            V side=j==0?flank:-flank;
            V point=WildBound(center+side*(j==0?4.6f:6.2f));
            for(int k=0;k<6&&(WildDistance(point,out _)<2.9f||WildBlocked(center,point)||OnIce(point));k++){
                side=Quaternion.AngleAxis(48,Y)*side;
                point=WildBound(center+side*5.6f);
            }
            int life=RoundToInt(enemies[kind].hp*(large?2.3f:1.32f*age)*(banner?1.45f:1));
            if(i==13||i==29||i==1){
                V gate=home+(i==13?new V(j==0?-11.7f:12.7f,0,j==0?.4f:-4.4f):i==29?new V(j==0?-9.7f:9.7f,0,4):new V(j==0?-9.4f:9.4f,0,2));
                if(WildDistance(gate,out _)>3.5f&&Dist(gate,WildBound(gate))<.2f)point=gate;
            }
            var guard=WildSpawn(i,kind,point,life);
            if(guard==null)continue;
            guard.wildBanner=banner;guard.cycle=1;
            guard.speed*=banner?1.18f:kind==1?1.38f:1;
            Ring(point,1.24f,banner?ice:fire,.72f);
        }
    }
    void WildExplore(){
        for(int i=1;i<32;i++){
            if(Facility(i))continue;
            bool cleared=HasWildBit(wild.done,i);
            float distance=WildDistance(Isles[i].p,out _);
            if(wild.active[i]!=0){
                if(distance<39&&(!cleared||wild.elapsed<wild.retry[i]))continue;
                for(int j=mob.Count-1;j>=0;j--){
                    var u=mob[j];if(u.wildSite==i&&u.hp>0)WildRemove(u);
                }
                wild.active[i]=0;
            }else if(!cleared&&distance<((i==13||i==29||i==1)?34:22)&&mob.Count<25)WildGarrison(i);
        }
    }
    void WildKill(Unit e){
        if(e.road!=null){RoadKill(e);return;}
        int i=e.wildSite;if(i<=0||i>WildEnd)return;
        if(!e.wildLead){
            if(i<WildFirst&&e.wildBanner&&!HasWildBit(wild.done,i)){
                foreach(var lead in mob)if(lead.wildSite==i&&lead.wildLead&&lead.hp>0){
                    WildExpose(lead);break;
                }
            }
            if(i>=WildFirst&&e.kind==3&&wild.ward>0){
                wild.ward=0;Ring(e.p,4.4f,gold,1.15f);Play("Shatter0",.55f,.72f);
                for(int j=0;j<TargetCount;j++){
                    var ally=Living(j);if(ally==null)continue;
                    ally.wh.pots=Min(ally.wh.maxPots,ally.wh.pots+1);
                    ally.Tell("护印已破  ·  补充一瓶药",2,2.2f);
                }
            }
            // A small one-time scouting bounty per camp. Re-entering cannot farm XP.
            if(i<32&&!HasWildBit(wild.done,i)&&!HasWildBit(wild.scouted,i)){
                wild.scouted|=1u<<i;
                for(int j=0;j<TargetCount;j++){
                    var ally=WildPlayer(j);if(ally?.h!=null&&Dist(ally.h.p,e.p)<36)ally.WildEarn(6);
                }
            }
            return;
        }
        if(i==WildEnd){wild.pending=WildEnd;return;}
        if(i<32){
            if(HasWildBit(wild.done,i))return;
            wild.done|=1u<<i;wild.retry[i]=wild.elapsed+2.8f;
            wild.history.Mark(wild.phase,i,wild.elapsed,false);
        }else wild.pending=i;
        if(boss==e&&!_inRoom)boss=null;
        V death=WildBound(e.p);
        wild.drops[i]=death;
        int xp=IsRaid(i)?102:i>=32?(i==32?105:135):Isles[i].type switch{
            "camp"=>16,"elite"=>32,"shrine"=>74,"forge"=>65,"fort"=>52,"altar"=>136,"beast"=>158,_=>40
        };
        for(int j=0;j<TargetCount;j++){
            var c=WildPlayer(j);if(c?.h==null||Dist(c.h.p,death)>36)continue;
            int earned=c.WildEarn(xp);
            int pay=c.DawnBounty(i);c.DawnCredit(i,pay);
            string title=i==9?"黑铁要塞已破 · 援军减少":i==20?"熔岩祭坛熄灭 · 落火减弱":
                i==19?"巨兽已陨 · 终战落印减少":i<32?Isles[i].name+" 已攻克":"守夜成功";
            c.Tell(title+WildGain(earned)+(pay>0?"   +"+pay+" C":"")+(c.wh.level/3>c.wh.spent?"   K 锻体":""),2,3.3f);
        }
        Ring(death,e.kind==4?6:3,gold,.83f);Impact(death,ice,.23f);
        Play("Choose",.87f,.88f);
    }
    // Resolve the objective independently of its remaining guards. Lured packs have
    // a home even if a different player is fighting in the next clearing.
    bool WildLeash(Unit u,float dt){
        if(u.wildSite<0)return false;
        if(u.wildSite==0)return RoadGuard41(u,dt);
        if(u.wildOpening>0)u.wildOpening=Max(0,u.wildOpening-dt);
        int i=u.wildSite;
        V center=WildHome(i);
        float near=WildDistance(u.p,out var player);
        bool beaten=HasWildBit(wild.done,i);
        bool posted=i==1||i==29||i==13;
        if(posted&&!beaten&&player!=null&&u.hp>=u.max&&u.act==0&&u.cycle==0&&wild.active[i]==1){
            if(near>(i==13?10f:11.5f)||WildBlocked(u.p,player.h.p)){
                if(u.wait>0){u.wait-=dt;if(u.wait<=0)u.rig.root.gameObject.SetActive(true);}
                u.d=PlanarTurn(u.d,i==13&&u.kind==2?(-X-Z).normalized:-Z,dt*4);
                u.Walk(dt,V.zero);return true;
            }
            u.cycle=1;
        }
        if(i<32&&(beaten||player==null||Dist(player.h.p,center)>20||Dist(u.p,center)>16.8f)){
            u.act=0;u.cool=.83f;u.v=V.zero;
            if(u.wait>0){u.wait-=dt;if(u.wait<=0)u.rig.root.gameObject.SetActive(true);}
            V destination=center+Dir(.64f+u.pace*.1f)*(beaten?10:2.5f);
            if(posted&&!beaten)destination=u.post41;
            V offset=destination-u.p;
            if(near>24)u.hp=Min(u.max,u.hp+dt*u.max*.12f);
            if(offset.magnitude>.75f)u.d=posted?WildApproach(u.p,destination):offset.normalized;
            u.Walk(dt,offset.magnitude>.75f?u.d*3.7f:V.zero);
            u.p=WildBound(u.p);return true;
        }
        // Patrolling soldiers stay on the road-facing apron until they or their
        // leader see a player. A ranged opener immediately alerts its target.
        if(i<32&&u.wait<=0&&!u.wildLead&&u.hp>=u.max&&u.act==0&&u.cycle==0){
            if(near>12&&player!=null&&Dist(center,player.h.p)>13){
                V radius=u.origin-center;
                V patrol=WildBound(center+Quaternion.AngleAxis(32*Sin(wild.elapsed*.44f+radius.x),Y)*radius);
                V dir=patrol-u.p;
                if(dir.sqrMagnitude>.08f)u.d=PlanarTurn(u.d,dir.normalized,dt*5);
                u.Walk(dt,V.ClampMagnitude(dir,1.2f));u.p=WildBound(u.p);
                return true;
            }
            u.cycle=1;
        }
        if(player!=null&&u.wildLead&&u.stun<=0&&u.freeze<=0&&u.wait<=0&&near<17&&(u.wildSkill-=dt)<=0){
            bool raging=u.hp<u.max*.5f;
            u.wildSkill=(i>=32?6.1f:8.3f)*(raging?.78f:1);
            WildCast(u,player.h.p,++u.wildCasts,raging);
        }
        return false;
    }
    void WildCast(Unit u,V target,int n,bool rage){
        int i=u.wildSite;
        bool runes=false,bolts=false;
        V forward=(target-u.p).normalized,across=V.Cross(Y,forward);
        void Rune(V at,float radius,float delay){
            if(jobs.Count>=92)return;
            runes=true;
            jobs.Add(new Job{kind=4,p=WildBound(at),r=radius,delay=delay});
        }
        void Volley(int count,float spread){
            bolts=true;
            for(int j=0;j<count;j++){
                V ray=Quaternion.AngleAxis((j-(count-1)*.5f)*spread,Y)*forward;
                jobs.Add(new Job{kind=3,p=u.p+Y*.86f,d=ray,delay=2.7f});
            }
        }
        void Lance(V p,V d,int count,float size){
            for(int j=0;j<count;j++)Rune(p+d*(2.6f*j),size,.93f+j*.1f);
        }
        void Rain(bool extra){
            for(int j=0;j<TargetCount;j++){
                var c=Living(j);if(c==null||Dist(u.p,c.h.p)>28)continue;
                Rune(c.h.p,2.4f,1.31f);if(extra)Rune(c.h.p+3.1f*c.h.d,1.94f,1.59f);
            }
        }
        switch(i){
            case 9: case 32:
                if(n%2==0)Volley(rage?9:5,14);
                else Lance(target-across*5.2f,across,5,1.7f);
                if(i==32&&!HasWildBit(wild.done,20))Rain(false);
                break;
            case 20: case 33:
                Rain(i==20||!HasWildBit(wild.done,20));
                if(i==33||rage)Volley(rage?9:5,21);
                break;
            case 19:
                Rune(target,3.2f,1.24f);
                for(int j=0;j<8;j++)Rune(target+Dir(j*PI*.25f+n*.2f)*5.2f,1.9f,1.8f);
                break;
            case WildEnd:
                if(n%3==0){Lance(target-across*7.8f,across,7,1.7f);Lance(target-forward*7.8f,forward,7,1.7f);}
                else if(n%3==1){Rain(!HasWildBit(wild.done,19));Volley(rage?11:7,15);}
                else {
                    for(int j=0;j<12;j++)Rune(u.p+Dir(j*PI/6+.1f*n)*7,1.91f,1.18f+j*.08f);
                    Rune(u.p,3.3f,1.3f);
                }
                break;
            case 4: // forked bolts
                Lance(target-forward*2.6f,forward,3,1.62f);
                break;
            case 7: // leave the corridor between two rows of ice
                Lance(target-forward*2.6f-across*2.8f,forward,3,1.64f);
                Lance(target-forward*2.6f+across*2.8f,forward,3,1.64f);
                break;
            case 11:
                if(n%2==1)Lance(target-across*2.6f,across,3,1.7f);
                else Volley(3,24);
                break;
            case 18:
                for(int j=0;j<6;j++)Rune(u.p+Dir(j*PI/3)*4.1f,1.85f,1.4f);
                break;
            case 24:
                Rain(rage);
                break;
            case 27:
                for(int j=0;j<4;j++)Rune(target+Dir(j*1.57f+n)*1.47f,1.9f,1.1f+j*.27f);
                break;
            case 6: case 17: case 26: case 28:
                if(i==28||i==26)Volley(i==28?7:3,12);
                else Lance(u.p,forward,4,1.65f);
                break;
            default:
                if(IsRaid(i))Volley(5,15);
                else if(Isles[i].type=="forge")Rune(u.p,3.8f,1.38f);
                else return;
                break;
        }
        if(runes)PlayFrom("Sigil",u.p,.64f,rage?1.16f:1);
        if(bolts)PlayFrom("Salvo",u.p,runes?.38f:.59f,rage?1.1f:.96f);
    }
    void WildDrawWard(){
        Unit leader=null;
        foreach(var u in mob)if(u.wildSite>=WildFirst&&u.wildLead&&u.hp>0){leader=u;break;}
        if(leader==null)return;
        V heart=leader.p+Y*2.3f;
        float t=clock*2.6f;
        glow.Halo(leader.p+Y*.16f,2.32f,.06f,A(gold,.85f),t,PI*1.5f);
        foreach(var u in mob){
            if(u.hp<=0||u.kind!=3||u.wildSite!=leader.wildSite)continue;
            V mark=u.p+Y*(3.85f+.14f*Sin(t));
            V edge=X*.42f,top=Y*.65f;
            glow.Beam(mark+top,mark+edge,.067f,gold);glow.Beam(mark+edge,mark-top,.067f,gold);
            glow.Beam(mark-top,mark-edge,.067f,gold);glow.Beam(mark-edge,mark+top,.067f,gold);
            glow.Disc(mark,.42f,A(gold,.68f));
            glow.Beam(heart,mark,.06f,A(gold,.77f));glow.Beam(heart,mark,.18f,A(gold,.19f));
            glow.Disc(V.Lerp(mark,heart,Repeat(clock*1.6f,1)),.32f,gold);
            glow.Halo(u.p+Y*.12f,1.35f,.085f,gold);
        }
    }
    void WildRetinue(){
        // Reinforcement thresholds are consumed once per health bar.
        for(int m=mob.Count-1;m>=0;m--){
            var lead=mob[m];if(!lead.wildLead||lead.hp<=0)continue;
            int i=lead.wildSite;
            if(i<WildFirst){
                int wave=wild.active[i];
                bool large=lead.kind==4;
                if(wave<1||wave>(large?2:1)||HasWildBit(wild.done,i))continue;
                float gate=large?(wave==1?.67f:.31f):.62f;
                if(lead.hp>lead.max*gate||mob.Count>30||WildDistance(Isles[i].p,out _)>20)continue;
                wild.active[i]++;
                WildFlank(lead,wave);
                continue;
            }
            if(wild.active[i]>2||lead.hp>lead.max*(wild.active[i]==1?.67f:.31f))continue;
            int stage=wild.active[i]++;
            bool routed=i==WildFirst&&HasWildBit(wild.done,9);
            int total=routed?1:4;
            V center=WildHome(i);
            for(int j=0;j<total;j++){
                bool ward=j==0&&i>=WildFirst&&(!routed||stage==2);
                int k=ward?3:j%2==0?1:2;
                int hp=ward?(i==WildEnd?1260:i==WildSecond?1030:740):RoundToInt(enemies[k].hp*2.3f);
                Unit spawn=WildSpawn(i,k,center+Dir(2*PI*j/total+stage)*8.5f,hp);
                if(!ward||spawn==null)continue;
                wild.ward=wild.tuning.wardSeconds;
                lead.wildOpening=0;
                PlayFrom("Warden",lead.p,.57f,.88f);WildNotice("金线护印  ·  击败持印者可破印补药",2,2.75f);
            }
        }
    }
}
