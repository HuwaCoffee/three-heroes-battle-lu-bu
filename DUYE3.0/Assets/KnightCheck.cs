using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    // Included in -duyeFord. No production save or live inputs.
    bool CheckKnight(){
        bool wasQuick=quick;quick=false;
        bool ok=true;
        void Check(bool condition,string label){
            if(!condition){ok=false;Debug.LogError("KNIGHT failed: "+label);}
        }
        void Steps(int count,bool cut=false,bool hold=false){
            for(int i=0;i<count;i++)Tick(FordStep,V.zero,V.right,cut,false,false,false,hold);
        }
        Enemy SetTarget(int type,float range){
            StartFord(new V(-120,587));
            mobs.Clear();
            var e=Spawn(type,hero+V.right*range);
            e.home=e.p;e.max=e.hp=500;
            PostGuard(e,new Watch(),V.right,V.zero);
            return e;
        }
        var ford=StartFord(V.zero);
        var team=ford.watch.guards;
        Check(ford.left==2&&team.Count==5&&team[1].objective&&team[3].objective&&team[1].hp==190&&team[3].hp==135&&team[2].hp==155,"roster");
        team[1].hp=0;Steps(1);Interact();
        Check(ford.left==1&&!ford.ready&&page==Page.Run,"one core still alive");
        team[3].hp=0;Steps(1);Engage(team[0],false);
        Check(ford.ready&&!ford.active&&Nearby()==ford&&team[0].hp>0,"reward with active guard");
        Interact();Check(page==Page.Choice&&ford.done,"offer");
        if(page==Page.Choice)Pick(0);
        int previous=embers;Interact();Check(embers==previous&&order.Count==1,"one claim");
        NewRun();mobs.Clear();
        for(int i=0;i<60;i++)Tick(FordStep,V.down,V.down,false,false,false);
        Check(Sprinting&&TravelSpeed==RunSpeed&&walking,"sprint");
        Steps(1);Check(!Sprinting&&!walking,"stop");
        hero=market;SnapCamera();
        Tick(FordStep,V.zero,V.right,false,false,true,false,false,360);
        Check(action==KnightAction.Free&&skillCd<=0,"solid blocks hook");
        hero=Ford;onBridge=true;
        Tick(FordStep,V.zero,V.right,false,false,true);
        Check(action==KnightAction.Free&&skillCd<=0,"deck blocks hook");
        var light=SetTarget(1,390);V start=hero;
        Check(HookUnderCursor(ScreenPos(light.p)-V.up*65*zoom)==light,"aim at upper body");
        Tick(FordStep,V.zero,V.right,false,false,true,false,false,390);Steps(36);
        Check(action==KnightAction.Free&&hero==start&&V.Distance(hero,light.p)<127&&energy==60&&dashLink>0,"light pull");
        Steps(25,true);Check(attack==2&&linkedHeavy&&energy==70,"slash into heavy");
        var heavy=SetTarget(2,390);start=hero;
        Tick(FordStep,V.zero,V.right,false,false,true);Steps(36);
        Check(hero.x-start.x>230&&V.Distance(hero,heavy.p)<160&&dashLink>0&&energy==60,"heavy approach");
        SetTarget(0,350);mobs.Clear();start=hero;
        Tick(FordStep,V.zero,V.right,false,false,true,false,false,300);Steps(36);
        Check(Abs(hero.x-start.x-300)<1&&energy==50&&dashLink>0,"ground hook");
        Steps(23,true);Check(attack==0&&!linkedHeavy,"miss resets combo");
        var victim=SetTarget(0,120);
        var behind=Spawn(0,hero-V.right*60);
        behind.home=behind.p;PostGuard(behind,new Watch(),V.left,V.zero);
        energy=100;
        Tick(FordStep,V.zero,V.right,false,false,false,true);Steps(20);
        Check(energy==0&&Abs(victim.hp-390)<.1f&&victim.weaken<=0&&behind.hp==behind.max,"tap blast");
        victim=SetTarget(0,120);energy=100;
        Tick(FordStep,V.zero,V.right,false,false,false,true,true);Steps(55,false,true);
        Check(energy==0&&Abs(victim.hp-280)<.1f&&victim.weaken>0&&Outgoing(victim,20)==15,"charged blast");
        SetTarget(0,320);energy=100;
        Tick(FordStep,V.zero,V.right,false,false,false,true,true);
        Tick(FordStep,V.zero,V.right,false,true,false);
        Check(action==KnightAction.Free&&energy==100&&dash>0,"evade cancels charge");
        var near=SetTarget(1,110);
        have.Add(12);have.Add(13);order.Add(12);order.Add(13);SyncBuild();
        Fire(hero,V.right,false,5);
        Tick(FordStep,V.zero,V.right,false,false,true,false,false,110);
        Check(near.hp<near.max-79&&shots.Count==0&&skillCd>0,"close prayer purge");
        var first=SetTarget(0,100);
        var second=Spawn(0,first.p+V.up*29);
        second.home=second.p;PostGuard(second,new Watch(),V.right,V.zero);
        Steps(12,true);
        Check(first.hp<first.max&&second.hp<second.max&&energy==56,"one energy award per swing");
        NewRun();inv=0;health=10;Hurt(12,V.right);Hurt(12,V.right);
        Check(health==1&&!lastStand&&inv>=.75f,"lethal save");
        inv=0;Hurt(2,V.right);Check(health<=0,"no second save");
        NewRun();lastStand=false;hero=sites.Find(s=>s.type==Altar).p;Interact();
        Check(lastStand,"prayer resets save");lastStand=false;Interact();Check(!lastStand,"no shrine farming");
        NewRun();StartNight();inv=0;Hurt(life+1,V.right);
        Check(health<=0&&revive,"candle only at night");
        quick=wasQuick;NewRun();
        Debug.Log("KNIGHT pass="+ok);
        return ok;
    }
}
