using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Called only by the opt-in camp suite. All assertions run against gameplay code.
    bool CheckTides(){
        int originalBeach=beach;V originalLanding=chosen;var role=job;bool wasQuick=quick;
        bool ok=true;
        void Require(bool condition,string reason){
            if(condition)return;
            ok=false;Debug.LogError("ROADCHECK failed: "+reason);
        }
        void Frames(int n){for(int i=0;i<n;i++)Tick(FordStep,V.zero,V.right,false,false,false);}
        void Take(int index,int option){
            hero=Beacons[index];Interact();
            Require(page==Page.Tide&&_pendingBank==index,"beacon "+index);
            Click(Card(option).center);
            Require(page==Page.Run&&_collected[index],"claim "+index);
        }
        Enemy Dummy(V offset,float hp=300){
            var e=Spawn(0,hero+offset);e.hp=e.max=hp;e.home=e.p;
            PostGuard(e,new Watch(),V.left,V.zero);e.stun=30;
            return e;
        }
        SelectShore(0);quick=false;job=Job.Knight;NewRun();
        Require(mobs.FindAll(g=>g.roadGuard).Count==7&&NearBeacon()==0,"landing");
        Interact();Open(Page.Run);Require(_tier==0&&!_collected[0],"decline");
        Take(0,0);Interact();
        Require(_tier==1&&page==Page.Run&&order.Count==0,"one pickup outside relic inventory");
        foreach(var bankPos in Beacons)Require(OpenAt(bankPos)&&Path(landing,bankPos,probePath),"reach "+bankPos);
        foreach(var g in mobs)if(g.roadGuard){
            Require(g.site==null&&!g.objective&&OpenAt(g.p)&&Visible(g.p,g.watch.patrol),"watch lanes "+g.home);
            if(g.watch.team.guards.Count!=4)continue;
            _jumped.Clear();_jumped.Add(g);
            var relay=NextArc(g.p,true);
            if(relay!=null)_jumped.Add(relay);
            Require(relay!=null&&NextArc(relay.p)!=null,"two hops from "+g.p);
        }
        V corner=new V(-14099.59f,5869.58f),archer=new V(-14326.63f,5708.86f);
        Require(!Visible(corner,archer)&&!Visible(archer,corner)&&Path(corner,archer,probePath)&&probePath.Count>1,"grazing the outpost rock");
        var barrier=new V(-12544,8448);
        hero=barrier-V.right*164;
        Require(!HookLane(hero,hero+V.right*328)&&!Visible(hero,hero+V.right*328),"cover blocks hook and sight");
        shots.Clear();face=V.right;OpenTideStrike(0);
        for(int j=0;j<16;j++)Projectiles(FordStep);
        Require(shots.Count==0,"cover stops sword wave");
        var guard=mobs.Find(g=>g.roadElite);
        guard.charge=.2f;float hp=guard.hp;
        Damage(guard,guard.armour*.5f,V.right);
        Require(guard.armour>0&&guard.hp==hp&&guard.charge>0,"armour absorbs");
        Damage(guard,guard.armour+9,V.right);
        Require(guard.armour==0&&Abs(guard.hp-hp+9)<.01f&&guard.charge==0&&guard.stun>0&&guard.fracture>0,"break and overflow");
        var dead=mobs.Find(g=>g.roadGuard&&!g.roadElite);
        dead.hp=0;Frames(1);StartNight();mobs.Clear();DefeatBoss();Pick(0);
        Require(day==2&&_tier==1&&_collected[0]&&!mobs.Contains(dead)&&mobs.Contains(guard)&&guard.armour==0,"overnight");
        job=Job.Mage;NewRun();Require(_tier==0&&!_collected[0],"new run");
        Take(0,0);mobs.Clear();hero=points["P"].Pos;
        var centre=Dummy(V.right*80);
        Tick(FordStep,V.zero,V.right,true,false,false);Frames(15);
        Require(Abs(centre.hp-277)<.01f&&energy==56&&bladeHits==1&&element==1&&hitStop==0,"three overlapping bolts resolve once");
        Take(1,0);Take(2,0);mobs.Clear();shots.Clear();
        hero=points["P"].Pos;
        var a=Dummy(V.right*70);var b=Dummy(V.right*320);var c=Dummy(V.right*570);
        JumpArc(a.p,a,2,19,Blue);
        Require(a.hp==300&&b.hp==281&&c.hp==281,"distinct, beyond first radius");
        a.hp=0;b.hp=1;StepTides(FordStep);
        Require(b.hp<=0&&c.hp==281,"one generation only");
        job=Job.Knight;NewRun();mobs.Clear();energy=100;
        for(int f=0;f<60;f++)Tick(FordStep,V.zero,V.right,false,false,f==0,f==19,false,300,V.right);
        Require(energy==0,"R survives hook ending");
        NewRun();mobs.Clear();energy=100;
        Tick(FordStep,V.zero,V.right,false,true,false,true,false,300,V.right);Frames(32);
        Require(energy==0,"dash then buffered R");
        for(int i=0;i<5;i++){
            job=(Job)i;NewRun();Take(0,0);Take(1,2);Take(2,1);
            mobs.Clear();hero=points["P"].Pos;face=V.right;OpenTideStrike(2);
            if(job==Job.Mage)CastBolt(2);
            int expected=job==Job.Knight||job==Job.Bard||job==Job.Mage?12:job==Job.Hunter?11:10;
            Require(shots.Count==expected,"stacked "+job);
        }
        bool originalPath=_chooseEmbers;_chooseEmbers=true;
        job=Job.Knight;NewRun();Take(0,1);Take(1,1);Take(2,2);
        _chooseEmbers=originalPath;
        mobs.Clear();hero=points["P"].Pos;var target=Dummy(V.right*208);
        Tick(FordStep,V.zero,V.right,false,true,false);Frames(32);
        Require(target.hp<300&&RingCount==1,"sustained wake");
        Frames(210);Require(RingCount==0,"wake expires");
        skillCd=3;energy=0;
        float before=target.hp;
        var cast=new TideCast();TideContact(cast,target);TideContact(cast,target);
        Require(Abs(before-target.hp-saltRoad.impact)<.1f&&energy==4&&skillCd<3,"one impact and refund");
        NewRun();Take(0,2);mobs.Clear();hero=points["P"].Pos;
        a=Dummy(V.right*60);b=Dummy(V.right*302);TideContact(new TideCast(),a);
        Require((b.p-a.p).magnitude<150&&b.hp<300,"pull");
        job=role;quick=wasQuick;beach=originalBeach;chosen=originalLanding;NewRun();
        Debug.Log("ROADCHECK pass="+ok);
        return ok;
    }
}
