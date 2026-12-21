using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    bool CheckDeparture(){
        Job initial=job;int previousHunt=hunt,oldBeach=beach;bool originalQuick=quick;
        V oldLanding=chosen;
        bool ok=true;
        void Expect(bool value,string note){
            if(!value){ok=false;Debug.LogError("TABLE failed: "+note);}
        }
        Open(Page.Camp);
        Click(shrineLink.center);Expect(page==Page.Shrine,"open shrine");
        Click(returnLink.center);Expect(page==Page.Camp,"return");
        float before=runTime;V oldHero=hero;
        Click(start.center);visual+=.74f;
        Expect(page==Page.Table&&hallStage.figures.Length==5,"table before run");
        var fixedRoots=new Matrix4x4[roles.Length];
        for(int j=0;j<roles.Length;j++)fixedRoots[j]=hallStage.figures[j].root;
        AimHall();float near=hallStage.eye.magnitude;
        for(int i=0;i<roles.Length;i++){
            for(int j=0;j<roles.Length;j++)Expect(SeatAt(JobButton(j).center)==j,"actor hit area");
            Click(JobButton(i).center);visual+=.35f;AimHall();
            if(i!=0)Expect(hallStage.eye.magnitude>near+50,"camera pulls back while orbiting");
            visual+=.58f;AimHall();
            Expect((int)job==i&&SeatFor(i).depth>.999f,"foreground selection");
            Expect(hallStage.eye.magnitude<near+2&&Vector3.Dot(hallStage.radial,HallStage.Anchor(i))>245,"camera focus");
            var guest=hallStage.figures[i];
            guest.Animate(.16f,true,false);var handAtRest=guest.pose[4];
            guest.Animate(1.57f,true,false);
            Expect(guest.pose[4]!=handAtRest&&guest.pose[0]==Matrix4x4.identity,"moving arm, planted boots");
            for(int j=0;j<roles.Length;j++)Expect(hallStage.figures[j].root==fixedRoots[j],"world anchor fixed");
            // Sweep every rig through a full turn and sample the complete idle animation.
            hallStage.Aim(i,1,1);
            float top=720,bottom=0;
            for(int k=0;k<40;k++)for(int step=0;step<16;step++){
                guest.Animate(k*.125f,true,false,step*22.5f);
                V point=hallStage.ScreenPoint(guest.ToolTip);
                top=Min(top,point.y);bottom=Max(bottom,point.y);
            }
            Debug.Log("INSPECT role="+i+" tip="+top+".."+bottom);
            Expect(top>=1&&bottom<=560,"weapon in frame during inspection "+i);
            guest.Animate(visual,true,false);
            hallStage.Aim(Orbit,FocusBlend,0);
        }
        Click(nextSeat.center);visual+=.08f;
        float moving=Orbit;
        Click(previousSeat.center);
        Expect(job==Job.Hunter&&Abs(Orbit-moving)<.01f,"wrap and reverse");
        Click(SeatDot(2).center);visual+=.75f;
        Click(tablePlan.center);Click(QuarryButton(1).center);Click(lengthButton.center);
        Click(beachButton.center);Click(ShorePoint(beaches[3]));
        Expect(page==Page.Plan&&beach==3&&hunt==1&&quick!=originalQuick,"settings");
        Click(planCommit.center);visual+=.72f;
        Expect(page==Page.Table&&job==Job.Mage&&runTime==before&&hero==oldHero,"return without starting");
        MenuBack();Expect(page==Page.Camp,"cancel");
        MenuInput(true,false);visual+=.74f;
        Expect(page==Page.Table&&job==Job.Mage,"reopen");
        Click(commit.center);
        Expect(page==Page.Run&&job==Job.Mage&&hero==beaches[3]&&elapsed==0&&clock==TimeLimit,"confirm");
        Open(Page.Pause);Click(controlsTab.center);Expect(helpTab&&page==Page.Pause,"pause controls");
        Click(overviewTab.center);Expect(!helpTab,"pause overview");Click(resume.center);Expect(page==Page.Run,"resume");
        job=initial;quick=originalQuick;beach=oldBeach;chosen=oldLanding;hunt=previousHunt;
        NewRun();
        Debug.Log("TABLE pass="+ok+" roles="+roles.Length+" meshes="+hallStage.figures.Length);
        return ok;
    }
    // Run with -duyeCamps. Use actual posts, collision, cooldowns and hit detection.
    bool CheckCompany(){
        bool ok=CheckDeparture();
        var selected=job;
        bool wasQuick=quick;
        quick=false;
        void Check(bool result,string label){
            if(!result){ok=false;Debug.LogError("COMPANY failed: "+label);}
        }
        int samples=0;
        for(int i=0;i<company.Length;i++)samples+=CompanySheet(i).keys.Length;
        Check(samples==5696,"pose count");
        NewRun();
        int normal=0,elite=0,forge=0,lord=0,mask=0;
        foreach(var e in mobs){
            if(e.site==null)continue;
            int id=Officer(e);
            if(id<0)normal++;
            else{
                mask|=1<<id;
                if(id<3){elite++;Check(e.type==id&&e.objective&&!e.captain,"elite role");}
                else if(id==3)forge++;
                else lord++;
            }
        }
        Check(normal==134&&elite==10&&forge==3&&lord==5&&mask==511,"all posts and all officer sheets");
        void Steps(int n){for(int i=0;i<n;i++)Tick(FordStep,V.zero,V.right,false,false,false);}
        void Q(float range)=>Tick(FordStep,V.zero,V.right,false,false,true,false,false,range);
        void R(float range)=>Tick(FordStep,V.zero,V.right,false,false,false,true,false,range);
        Enemy Dummy(float distance){
            var g=Spawn(0,hero+V.right*distance);g.home=g.p;g.hp=g.max=2000;
            PostGuard(g,new Watch(),V.left,V.zero);
            Engage(g,false);g.stun=20;return g;
        }
        Enemy Prepare(Job who,float range){
            Open(Page.Camp);Click(start.center);visual+=.8f;
            Click(JobButton((int)who).center);
            Check(job==who,"click "+who);
            StartFord(new V(-120,587));mobs.Clear();
            Check(!lastStand&&action==KnightAction.Free&&quality==0&&element==0&&snares.Count==0,"run reset "+who);
            return Dummy(range);
        }
        var front=Prepare(Job.Bard,70);var rear=Dummy(-64);
        Check(Abs(TravelSpeed-WalkSpeed*1.1f)<.01f,"light feet");
        Q(70);Steps(20);Tick(FordStep,V.zero,V.right,true,false,false);Steps(23);
        Check(inspired>0&&Abs(front.max-front.hp-27.6f)<.01f&&rear.hp==rear.max&&energy==56&&BardReady,"aimed attack and boost");
        Check(Speed(0)<1&&SongHits(V.right,0)&&!SongHits(V.up,0)&&!SongHits(V.left,0),"bard pace and cone");
        Tick(FordStep,V.zero,V.right,true,false,false);Steps(27);
        Check(rear.hp==rear.max&&combo==2,"second attack stays directional");
        Tick(FordStep,V.zero,V.right,true,false,false);Steps(38);
        Check(rear.hp<rear.max&&fullCircle,"earned sweep");
        front=Prepare(Job.Bard,86);rear=Dummy(-70);
        Tick(FordStep,V.zero,V.up,true,false,false);Steps(21);
        Tick(FordStep,V.zero,V.right,true,false,false);Steps(28);
        Tick(FordStep,V.zero,V.right,true,false,false);Steps(38);
        Check(!fullCircle&&front.hp<front.max&&rear.hp==rear.max,"miss loses sweep");
        front=Prepare(Job.Bard,90);energy=100;R(0);Steps(40);R(0);
        Check(!Concert&&front.hp<front.max&&energy==0,"manual finale");
        front=Prepare(Job.Bard,95);energy=100;R(0);Steps(245);
        Check(!Concert&&Abs(front.max-front.hp-travellers.finale)<.01f,"full finale");
        front=Prepare(Job.Bard,245);
        front.p=hero+V.right*245;front.wind=front.total=.8f;energy=100;R(0);Steps(22);
        Check(Concert&&energy==0&&front.wind<=0&&V.Distance(hero,front.p)<190,"concert");
        Tick(FordStep,V.left,V.left,false,true,false);
        Check(!Concert&&dash>0,"concert cancel");

        var mageTarget=Prepare(Job.Mage,260);
        Tick(FordStep,V.zero,V.right,true,false,false);Steps(30);
        Check(mageTarget.hp==mageTarget.max-23&&energy==56&&shots.Count==0,"bolt impact");
        mageTarget=Prepare(Job.Mage,180);
        element=1;Q(180);element=2;
        Check(fieldKind==1&&mana==MaxMana-FieldCost,"snapshot affinity");
        Steps(185);
        Check(Abs(mageTarget.hp-(mageTarget.max-6*travellers.firePulse))<.01f&&mana==MaxMana-FieldCost+2&&fieldTime==0,"six field pulses and regeneration");
        mageTarget=Prepare(Job.Mage,180);
        element=2;Q(180);Steps(20);element=1;
        Tick(FordStep,V.zero,V.right,true,false,false);Steps(28);
        Check(reacted,"fire and poison react");
        float remaining=mageTarget.hp;IgniteField(mageTarget,1);
        Check(mageTarget.hp==remaining,"one reaction per field");
        mageTarget=Prepare(Job.Mage,180);
        mageTarget.stun=0;energy=100;R(145);Steps(25);
        Check(summonHp<55&&summonTime>0&&mageTarget.wind==0&&energy==0,"slime draws attack");
        mageTarget=Prepare(Job.Mage,280);
        element=1;energy=100;R(80);Steps(52);
        Check(Abs(mageTarget.hp-(mageTarget.max-travellers.spirit))<.01f,"fire spirit");
        mageTarget=Prepare(Job.Mage,180);
        element=2;energy=100;R(180);Steps(59);
        Check(Abs(mageTarget.age-.47f)<.01f,"poison slow");
        StartNight();Check(summonTime<=0&&fieldTime<=0&&mana==MaxMana,"night cleanup");

        var victim=Prepare(Job.Rogue,180);V originOfShadow=hero;
        Q(180);Steps(25);
        Check(Behind(victim,hero)&&hero.x>victim.p.x&&face.x<0&&Abs(victim.hp-(victim.max-travellers.shadow*1.3f))<.01f&&energy==60,"shadow strike");
        Q(180);Check(hero==originOfShadow&&!CanReturn&&skillCd>0,"one shadow return with cooldown");
        victim=Prepare(Job.Rogue,180);energy=100;inv=0;R(180);Steps(20);
        Check(inv>0&&waves>0&&energy==0,"airborne");
        Steps(36);Check(waves==6&&Abs(victim.hp-(victim.max-6*travellers.knives))<.01f&&action==KnightAction.Free,"six waves");
        victim=Prepare(Job.Rogue,370);Q(340);
        Check(skillCd<=0&&action==KnightAction.Free,"out of reach");

        var quarry=Prepare(Job.Hunter,153);V origin=hero;
        Q(210);Steps(16);
        Check(Abs(hero.x-origin.x-252)<1&&quarry.exposed>3,"rush and mark");
        quarry.p=hero+V.right*62;energy=100;R(62);Steps(15);
        Check(charges==3&&snares.Count==0&&quarry.bound>1.3f&&quarry.exposed<=0&&Abs(quarry.hp-(quarry.max-travellers.trap*1.25f))<.01f,"trap consumes mark");
        R(160);Check(charges==3,"one second placement interval");
        Steps(55);R(160);Steps(65);R(161);Check(charges==2,"trap spacing");
        R(240);Steps(65);R(300);Check(charges==0&&snares.Count==3&&!MoreTraps,"four placements");
        Steps(64);energy=100;R(10);
        Check(energy==100&&charges==0&&snares.Count==3,"no fifth trap in same window");
        quality=3;Check(Abs(Power-1.15f)<.001f,"weapon quality");
        StartNight();Check(snares.Count==0&&!MoreTraps,"clear traps");
        float probability=travellers.findUpgrade;
        foreach(int guaranteed in new[]{0,1}){
            travellers.findUpgrade=guaranteed;
            var post=StartFord(V.zero);post.ready=true;post.active=false;Interact();
            Check(quality==guaranteed&&page==Page.Choice,"hunter reward "+guaranteed);
            Pick(0);Interact();Check(quality==guaranteed,"no repeat reward");
        }
        travellers.findUpgrade=probability;
        foreach(var role in new[]{Job.Bard,Job.Mage,Job.Rogue,Job.Hunter}){
            var guard=Prepare(role,155);
            Check(HookUnderCursor(ScreenPos(guard.p)-V.up*63*zoom)==guard,"upper body aim "+role);
            onBridge=true;energy=100;Q(155);R(155);
            Check(energy==100&&skillCd<=0&&action==KnightAction.Free,"bridge "+role);
            onBridge=false;inv=0;Hurt(life+1,V.right);Check(health<=0,"knight-only save "+role);
            Fall("test");Check(action==KnightAction.Free&&health==life&&job==role,"respawn "+role);
            StartNight();mobs.Clear();DefeatBoss();Pick(0);
            Check(day==2&&job==role&&page==Page.Run&&!lastStand,"next day "+role);
        }
        job=selected;quick=wasQuick;NewRun();
        Debug.Log($"COMPANY pass={ok} poses={samples} regular={normal} elite={elite} forge={forge} lords={lord}");
        return ok;
    }
}
