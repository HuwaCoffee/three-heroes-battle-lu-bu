using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Standalone opt-in. Test the actual field including its height, obstacles and projectiles.
    bool checkFord;
    Site westPost;
    const float FordStep=1f/60;
    Site StartFord(V offset){
        NewRun();hero=market+offset;SnapCamera();inv=10;tipTime=0;
        return sites.Find(s=>s.key=="S1");
    }
    bool CheckWatch(){
        var post=StartFord(new V(0,0));
        var sentries=post.watch.guards;
        bool ok=post.left==5&&sentries.Count==5&&OpenAt(hero);
        foreach(var g in sentries)ok&=OpenAt(g.p)&&Path(hero,g.p,probePath);
        // Both side guards are in range but cannot see the centre through the stock and wagon.
        bool cover=!CanHit(sentries[2])&&!CanHit(sentries[4])&&CanHit(sentries[1]);
        var archer=sentries[0];
        hero=archer.p+V.up*330;Look(archer,V.down);
        bool rear=!WatchDuty(archer,330,FordStep)&&!archer.alert&&archer.watch.notice==0;
        Look(archer,V.up);
        bool notice=!WatchDuty(archer,330,FordStep)&&archer.watch.notice>0;
        Damage(archer,1,V.zero);
        bool sound=archer.alert&&sentries[1].watch.inspect>0&&!sentries[1].alert&&sentries[3].watch.inspect==0;
        // Lose sight behind the east bay. The guard must search the previous location.
        var guard=sentries[2];
        hero=market+new V(451,128);Engage(guard,true);
        V memory=hero;
        hero=market;
        bool search=!CanHit(guard)&&!WatchDuty(guard,(hero-guard.p).magnitude,FordStep)&&guard.watch.lastSeen==memory;
        hero=market+new V(0,1860);
        for(int j=0;j<420;j++)Tick(FordStep,V.zero,V.up,false,false,false);
        bool home=!guard.alert&&!guard.returning&&(guard.p-guard.home).magnitude<2&&!post.active;
        var lancer=sentries[1];lancer.p=market;lancer.dir=V.right;lancer.charge=.23f;
        for(int j=0;j<16&&lancer.charge>0;j++)LancerRush(lancer,FordStep);
        Damage(lancer,1,V.zero);
        bool crash=lancer.stun>=.74f&&OpenAt(lancer.p)&&lancer.p.x-market.x<130;
        shots.Clear();Fire(market,V.right,false,9);
        for(int j=0;j<40;j++)Projectiles(FordStep);
        bool shield=shots.Count==0;
        // A hidden guard inside the radius is not a hit. Lightning must not
        // pull the exposed lancer just outside the radius through this false hit.
        var yard=StartFord(new V(126,-82));
        have.Add(12);order.Add(12);SyncBuild();
        MoveHero(FordStep,V.zero,V.down,true);
        bool pulse=OpenAt(hero)&&yard.watch.guards.TrueForAll(g=>g.hp==g.max&&!g.alert);
        hero=yard.watch.guards[1].home;
        skillCd=0;
        MoveHero(FordStep,V.zero,V.down,true);
        pulse&=yard.watch.guards[1].hp<yard.watch.guards[1].max-51;
        ok&=pulse;
        Debug.Log($"FORD pulseCover={pulse}");
        Debug.Log($"FORD terrain={ok} cover={cover} rear={rear} notice={notice} sound={sound} memory={search} home={home} crash={crash} shield={shield}");
        return ok&&cover&&rear&&notice&&sound&&search&&home&&crash&&shield;
    }
    bool CheckApproach(int route,V target){
        var s=StartFord(new V(0,760));
        int peak=0,alert=0,tight=0,attacks=0;
        float previous=-10,gap=10;
        bool ok=true;
        for(int f=0;f<420;f++){
            V mv=V.ClampMagnitude((market+target-hero)/(274*FordStep),1);
            Tick(FordStep,mv,V.down,false,false,false);
            int front=0,ranged=0,near=0,aware=0,starts=0;
            foreach(var g in s.watch.guards){
                if(g.alert){
                    aware++;
                    if((g.p-hero).sqrMagnitude<145*145)near++;
                }
                if(g.wind>0||g.charge>0){if(g.type==1)ranged++;else front++;}
                starts+=g.seq;
                ok&=OpenAt(g.p);
            }
            if(starts>attacks){gap=Min(gap,runTime-previous);previous=runTime;attacks=starts;}
            if(near>=2)tight++;
            ok&=front<=1&&ranged<=1;peak=Max(peak,ranged+front);alert=Max(alert,aware);
        }
        Debug.Log($"FORD route={route} pos={hero-market} alerts={alert} peak={peak} attacks={attacks} doubles={tight/60f:F2}s gap={gap:F2}s valid={ok}");
        return ok&&gap>=AttackGap-.0001f&&attacks>=3&&alert>=2&&alert<=(route==0?2:3)&&tight<96&&(hero-market-target).sqrMagnitude<4;
    }
    void FordReel(){
        if(frames==0){
            bool ok=CheckWatch();
            ok&=CheckApproach(0,V.zero);
            ok&=CheckApproach(1,new V(415,310));
            ok&=CheckApproach(2,new V(-455,140));
            Debug.Log("FORD pass="+ok);
            if(!ok){waiting=true;Application.Quit(8);return;}
            StartFord(new V(0,760));
        }
        for(int k=0;k<8;k++){
            int f=frames++;
            visual=f/60f;
            if(f==246)StartFord(new V(0,760));
            if(f==540){westPost=StartFord(new V(-455,614));inv=0;}
            if(f<540){
                V target=market+(f>=246?new V(415,310):V.zero);
                V move=V.ClampMagnitude((target-hero)/(274*FordStep),1);
                Tick(FordStep,move,AutoAim(move),false,false,false);
            }else{
                // Enter the western alley under normal damage rules using only movement and combat inputs.
                Enemy closest=null;
                float near=float.MaxValue;
                bool dodge=false;
                foreach(var guard in westPost.watch.guards){
                    if(guard.hp<=0)continue;
                    float d=(guard.p-hero).magnitude;
                    if(guard.wind>0&&guard.wind<.102f&&d<218)dodge=true;
                    if(d<near&&CanHit(guard)){near=d;closest=guard;}
                }
                V aim=closest==null?V.down:Unit(closest.p-hero,face);
                V move=near>76?aim:V.zero;
                Tick(FordStep,move,aim,near<186,dodge,near<128);
            }
            if(recordMotion&&f%2==0)MotionFrame();
            if(recordFrames&&(f==78||f==160||f==425||f==619||f==739)){
                StartCoroutine(Snap(f switch{78=>"yard",160=>"cover",425=>"east",619=>"west",_=>"counter"}));return;
            }
            if(f>=899){
                Debug.Log($"FORD west fight hits={bladeHits} kills={kills} hp={health}");
                if(bladeHits<1){waiting=true;Application.Quit(8);return;}
                if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                waiting=true;RequestExit();return;
            }
        }
    }
}
