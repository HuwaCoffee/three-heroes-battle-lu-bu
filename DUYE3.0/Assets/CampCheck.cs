using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // -duyeTest <folder> -duyeCamps [-duyeFrames]. Runs only in isolated test mode.
    bool checkCamps;
    int campSlide;

    bool CheckPost(Site s){
        var team=s.watch.guards;
        var posts=camps[s.key].posts;
        bool ok=posts.Length==team.Count&&OpenAt(s.p)&&Path(s.p,s.Goal,probePath);
        int patrols=0,objectives=0,covers=0;
        Enemy listener=null,victim=null;
        for(int i=0;i<team.Count;i++){
            Enemy g=team[i];
            ok&=g.watch.team==s.watch&&g.home==s.p+posts[i].offset&&Path(s.p,g.home,probePath);
            if(g.objective)objectives++;
            if(g.home!=g.watch.patrol){
                patrols++;
                ok&=OpenAt(g.watch.patrol)&&Visible(g.home,g.watch.patrol)&&Path(g.home,g.watch.patrol,probePath);
            }
            foreach(var ally in team)if(ally!=g&&V.Distance(ally.p,g.p)<SoundReach){
                victim=g;listener=ally;
            }
        }
        // Probe opposite sides of each solid at its narrow axis. A failed ray
        // must also stop a real shot and a charge using the baked grid.
        foreach(var prop in structures){
            if(prop.final||prop.solid==V.zero||(prop.p-s.p).sqrMagnitude>900*900)continue;
            V axis=prop.solid.x>prop.solid.y?V.up:V.right;
            V d=axis*(Min(prop.solid.x,prop.solid.y)+97);
            V from=prop.p-d,to=prop.p+d;
            if(!OpenAt(from)||!OpenAt(to)||Visible(from,to))continue;
            var rush=new Enemy{p=from,dir=axis,type=2,watch=new Sentry(),charge=.23f};
            Fire(from,axis,false,1);
            for(int i=0;i<90&&shots.Count>0;i++)Projectiles(FordStep);
            for(int i=0;i<16&&rush.charge>0;i++)LancerRush(rush,FordStep);
            if(shots.Count==0&&rush.stun>0&&OpenAt(rush.p))covers++;
            shots.Clear();
        }
        ok&=objectives==s.left&&s.left==(s.ford?2:s.type==Keep?3:team.Count)&&covers>=2&&patrols>0;
        if(listener==null)return false;
        Damage(victim,1,V.zero);
        bool heard=victim.alert&&listener.watch.inspect>0&&!listener.alert&&listener.watch.interest==victim.p;
        foreach(var g in mobs)if(g.watch.team!=s.watch)heard&=!g.alert&&g.watch.inspect==0;
        Debug.Log($"CAMP {s.key} posts={team.Count} patrols={patrols} cover={covers} isolatedSound={heard} layout={ok}");
        return ok&&heard;
    }

    bool CheckEntry(string key,int side){
        NewRun();
        Site s=sites.Find(x=>x.key==key);
        float width=s.type==Keep?1420:790;
        hero=Stand(s.p+(side==0?new V(0,800):new V(side*width,50)));
        SnapCamera();inv=24;probePath.Clear();
        int attacks=0,peak=0,tight=0;
        int mask=0;float last=-10;
        bool ok=Path(hero,s.Goal,probePath);
        for(int f=0;f<690;f++){
            V step=Next(hero,s.Goal,probePath)-hero;
            V mv=V.ClampMagnitude(step/(WalkSpeed*FordStep),1);
            Tick(FordStep,mv,face,false,false,false);
            int melee=0,ranged=0,total=0,awake=0,near=0,alerts=0,index=0;
            foreach(var g in s.watch.guards){
                if(g.alert){
                    awake++;alerts|=1<<index;
                    if((g.p-hero).sqrMagnitude<145*145)near++;
                }
                index++;
                if(g.wind>0||g.charge>0){if(g.type==1)ranged++;else melee++;}
                total+=g.seq;
                ok&=OpenAt(g.p);
            }
            if(total>attacks){
                ok&=total==attacks+1&&runTime-last>=AttackGap-.0001f;
                last=runTime;attacks=total;
            }
            if(awake>peak){peak=awake;mask=alerts;}
            if(near>=2&&f<420)tight++;
            ok&=melee<=1&&ranged<=1;
        }
        float left=V.Distance(hero,s.Goal);
        ok&=left<20&&attacks>=2&&peak>0&&peak<=(s.type==Keep?5:3)&&tight<96;
        // Leaving the district must stop search and return every surviving guard.
        hero=landing;SnapCamera();
        for(int i=0;i<840;i++)Tick(FordStep,V.zero,V.up,false,false,false);
        foreach(var g in s.watch.guards){
            if(g.alert||g.returning||g.watch.inspect>0){
                Debug.LogError($"CAMP {key} stuck {g.p-s.p} home={g.home-s.p}");
                ok=false;
            }
        }
        ok&=!s.active;
        Debug.Log($"ENTRY {key} side={side} alertPeak={peak} mask={mask} tight={tight} attacks={attacks} remaining={left:F1} ok={ok}");
        return ok;
    }

    // Use normal combat, collision and interaction. Invulnerability isolates
    // reachability and reward rules from the balance of a starting loadout.
    bool ClearCamp(string key){
        NewRun();
        var s=sites.Find(x=>x.key==key);
        hero=Stand(s.p+new V(0,784));SnapCamera();inv=300;
        Enemy previous=null;
        probePath.Clear();
        for(int f=0;f<14400&&!night;f++){
            Enemy target=null;
            float nearest=float.MaxValue;
            foreach(var e in s.watch.guards){
                if(!e.objective||e.hp<=0)continue;
                float distance=V.Distance(hero,e.p);
                if(distance<nearest){target=e;nearest=distance;}
            }
            if(target!=previous){probePath.Clear();previous=target;}
            V goal=target==null?s.p:target.p;
            bool visible=target!=null&&CanHit(target);
            if(s.ready&&Nearby()==s){
                Interact();
                if(page==Page.Choice)Pick(0);
                int balance=embers;
                Interact();
                bool once=s.done&&!s.ready&&cleared==1&&balance==(s.type==Keep?3:1)&&embers==balance;
                Debug.Log($"CLEAR {key} t={runTime:F1} kills={kills} once={once}");
                return once;
            }
            V waypoint=Next(hero,goal,probePath);
            V mv=visible&&nearest<74?V.zero:Unit(waypoint-hero,V.zero);
            Tick(FordStep,mv,Unit(goal-hero,face),visible&&nearest<161,false,visible&&nearest<175);
        }
        Debug.LogError($"CAMP {key} clear failed at {hero-s.p} left={s.left} last={previous?.p-s.p}");
        return false;
    }

    bool CheckAllCamps(){
        bool wasQuick=quick;
        quick=false;
        bool ok=CheckWatch();
        ok&=CheckTraversal();
        ok&=CheckLandings();
        int count=0;
        foreach(string key in camps.Keys){
            NewRun();
            var s=sites.Find(x=>x.key==key);
            ok&=CheckPost(s);
            for(int side=-1;side<=1;side++)ok&=CheckEntry(key,side);
            ok&=ClearCamp(key);
            count++;
        }
        quick=wasQuick;
        NewRun();
        int guards=0;
        foreach(var s in sites)if(s.combat){
            guards+=s.watch.guards.Count;
            var g=s.watch.guards[0];
            g.hp=11;Engage(g,true);
            s.watch.nextStart=runTime+20;
        }
        StartNight();mobs.Clear();DefeatBoss();Pick(0);
        foreach(var s in sites)if(s.combat){
            var g=s.watch.guards[0];
            ok&=!s.active&&s.watch.nextStart==0&&g.hp==11&&mobs.Contains(g)&&g.p==g.home&&!g.alert;
            foreach(var ally in s.watch.guards)ok&=ally.watch.inspect==0&&!ally.returning;
        }
        ok&=count==23&&guards==152&&CheckWorldRules();
        ok&=CheckCompany();
        ok&=CheckTides();
        Debug.Log($"CAMPS pass={ok} sites={count} guards={guards} entries={count*3}");
        return ok;
    }

    void CampReel(){
        if(campSlide==0&&!CheckAllCamps()){waiting=true;Application.Quit(9);return;}
        if(!recordFrames||campSlide>=camps.Count+5){waiting=true;RequestExit();return;}
        NewRun();
        int slide=campSlide++;
        string label;
        if(slide<camps.Count){
            var s=sites.FindAll(x=>x.combat)[slide];label=s.key;
            // Choose an open viewpoint near the centre without overlapping a guard.
            float best=float.MaxValue;
            for(int y=-270;y<=90;y+=30)for(int x=-270;x<=270;x+=30){
                V test=s.p+new V(x,y+(s.type==Keep?-242:0));
                if(!OpenAt(test))continue;
                float score=x*x+(y+25)*(y+25);
                foreach(var e in s.watch.guards){
                    V delta=Proj(e.home-test);
                    score+=Max(0,154*154-delta.sqrMagnitude)*5;
                }
                if(score<best){best=score;hero=test;}
            }
        }else{
            int arena=slide-camps.Count;
            if(arena<2){day=arena+1;hero=focus=NightPoint(day);StartBoss();label="N"+day;}
            else{hunt=arena-2;EnterFinal();label="final"+hunt;}
        }
        tipTime=0;SnapCamera();
        StartCoroutine(Snap(label));
    }
}
