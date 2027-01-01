using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Deterministic host checks supplement the separate three-process voyage check.
public partial class Ash
{
    void DawnTeamLab(){
        UnityEngine.Random.InitState(53781);
        var savedProfile=_port;var oldStorage=_portStore;
        _portStore=new PortStorage(null);_port=PortBook.Fresh();role=0;Menu();
        CoopOpen();_link=CoopLink.JourneyHost();
        var team=_party=new Party(this);team.SetExpedition(true);
        for(int i=0;i<3;i++)team.Occupy(i,true);
        team.Begin();
        var a=_fighters[0];var b=_fighters[1];var c=_fighters[2];
        int n=Token("n").code,red=Token("q11").code;
        void Check(bool value,string label)=>WildAssert(value,"team "+label);
        void Do(int seat,DawnOp act,int key,int data=0){
            int cmd=_fighters[seat].DawnRequest(act,key,data);
            WildCommand(seat,cmd,V.zero);
        }
        void Pick(int seat,int serial)=>Do(seat,DawnOp.Pick,serial,serial>>8);
        void Wait(int count){
            for(int i=0;i<count;i++){team.Step();clock+=1/60f;}
        }
        V center=Isles[0].p;Wait(6);
        wild.seed=FindLot("q1","n","q11","awl");
        Check(a==this&&a.role==0&&b.role==1&&c.role==2,"real hero seats");
        WildCommand(0,7,Isles[1].p);WildCommand(1,7,Isles[2].p);
        WildCommand(1,ClearFieldPin,Isles[1].p);
        Check(WFlag(0)&&!WFlag(1)&&wild.pins[0]==Isles[1].p&&wild.pins[1]==V.zero,"cancel only the sender's map pin");
        WildCommand(0,ClearFieldPin,V.zero);
        Do(0,DawnOp.Buy,Token("q1").code);
        Do(0,DawnOp.Want,Token("bq2").code);
        Check(Gear.wish==0,"need must belong to sender's hero");
        Do(0,DawnOp.Want,n);
        Check(Gear.wish==n&&b.Gear.wish==0,"one personal request");
        Do(1,DawnOp.Store,n);
        Check(Gear.cash==10&&b.Gear.cash==60&&b.Gear.pack[n]==1,"independent purses");
        var pending=b.DawnRequest(DawnOp.Toss,n);
        WildCommand(1,pending,V.zero);WildCommand(1,pending,V.zero);
        Check(wild.stones.Count==1&&b.Gear.pack[n]==0,"duplicate toss command cannot copy a gem");
        var gem=wild.stones[0];Pick(0,gem.serial);
        Check(wild.stones.Count==1&&Gear.pack[n]==0,"cannot pick up midair");
        Wait(41);c.h.p=Reach41(center,center+Z*9.2f);Pick(2,gem.serial);
        Check(wild.stones.Count==1&&c.Gear.pack[n]==0,"distant player cannot pick up");
        c.h.p=gem.at+Z*.46f;
        Check(a.DawnReachable(gem)&&c.DawnReachable(gem),"two contenders in reach");
        Pick(0,gem.serial);Pick(2,gem.serial);Pick(0,gem.serial);
        Check(Gear.pack[n]==1&&c.Gear.pack[n]==0&&wild.stones.Count==0&&Gear.wish==0,"one winner for two simultaneous picks, no replay");
        Do(0,DawnOp.Equip,n);Do(1,DawnOp.Store,Token("awl").code);Do(1,DawnOp.Unlock,0,1);
        Check(Gem(0,'n')==1&&b.Gear.cash==25&&b.Gear.open[0]==2&&Gear.open[0]==1,"donor unlock affects donor only");
        Do(0,DawnOp.Unlock,0,1);Check(Gear.cash==10&&Gear.open[0]==1,"gift cannot bypass personal price");
        Do(0,DawnOp.Toss,Token("q0").code);
        Check(wild.stones.Count==0&&Gear.pack[Token("q0").code]==1,"bound starting core cannot be given away");
        c.h.p=center;Do(2,DawnOp.Buy,red);
        Check(c.Gear.cash==100&&c.Gear.pack[red]==0,"cannot equip from another hero shelf");
        Do(2,DawnOp.Store,red);Do(2,DawnOp.Store,red);
        Check(c.Gear.pack[red]==1&&c.Gear.cash==70,"one signature order per shop");
        Do(2,DawnOp.Toss,red);Wait(35);var gift=wild.stones[0];a.h.p=gift.at;
        Pick(0,gift.serial);Do(0,DawnOp.Equip,red,1);
        Check(!Art("q11")&&Gear.pack[red]==1&&Gear.socket[1]==0,"real gem remains in bag at a locked socket");
        int invalid=Gear.stamp;Do(0,DawnOp.Equip,Token("q1").code,3);
        Check(Gear.stamp==invalid+1&&Gear.cash==10&&Gem(0,'n')==1,"unavailable item has no effect");
        team.Occupy(1,false);team.Occupy(1,true);b=_fighters[1];
        Check(b.Gear.cash==25&&b.Gear.Installed==0&&b.Gear.open[0]==1&&b.DawnPackCount()==0,"new occupant cannot recreate spent currency");
        b.h.p=center+Z*1.45f;
        Do(1,DawnOp.Store,n);Check(b.Gear.cash==25&&b.Gear.pack[n]==0,"no credit on seat swap");

        // Exercise actual support checks and correct reacquisition after rescue.
        a.h.p=center;a.h.d=Z;b.h.p=center-Z*2;c.h.p=center+Z*2;
        void Kit(Ash who,string load){
            Array.Clear(who.Gear.socket,0,16);
            int row=0;
            foreach(string k in load.Split(' ')){
                var item=Token(k);
                if(item.Core){row=item.slot;who.Gear.cores[row]=item.code;who.Gear.open[row]=4;}
                else who.Gear.socket[who.Gear.Spare(row)]=item.code;
            }
            who.DawnRefit(true);
        }
        Kit(a,"e2 e24 r3 r31 r32 r33");
        a.h.iframe=0;a.DawnBeginCast(1,.8f);a.DawnParry(true);
        Check(_dawn.ward>0&&b._dawn.ward>0&&c._dawn.ward==0,"parry shield protects rear ally only");
        b._dawn.ward=0;_dawn.ward=0;h.act=0;
        spirit=100;DawnUltimate();
        float defense=1;b.DawnDefence(ref defense);
        Check(Abs(defense-.7f)<.001f&&b.steadyUntil>b.timer,"ally receives guard and poise");
        b.h.p=center-Z*6;defense=1;b.DawnDefence(ref defense);
        Check(Abs(defense-1)<.001f,"guard ends outside circle");
        WildSweep();
        Kit(c,"hd2 hd21 hd22");
        a.h.p=center;c.h.p=center+Z; b.h.p=center+X*6;
        c.DawnStartDash();c.h.dash=0;c.DawnDashStep();
        Check(Abs(c._dawn.ward-c.h.max*.1f)<.01f&&Abs(_dawn.ward-h.max*.1f)<.01f&&b._dawn.ward==0,"aiding ally improves both shields, excludes distant third");
        a.DawnWard(6,2);Check(Abs(_dawn.ward-h.max*.1f)<.01f,"cannot stack or replace stronger guard");
        float before=_dawn.ward,hit=before+6;
        Check(!DawnAbsorb(ref hit)&&Abs(hit-6)<.01f&&_dawn.ward<=0,"overflow damage preserved");
        WildSweep();
        Kit(a,"r1 r11 r14");
        b.h.p=center-X*1.5f;b.h.hp=0;c.h.p=center+X*1.9f;
        Wait(2);
        Check(team.Players[1].CanRescue,"party reported a casualty");
        var lead=team.PlaceFoe(1,center+Z*2,30000,1);lead.wait=0;
        Check(DawnTarget()==b.h,"rescue has priority over nearest foe");
        _dawn.focusEnemy=b.h;
        team.AddRescue(team.Players[1],team.RescueLimit(team.Players[1]));Wait(1);
        Check(b.h.hp>0&&DawnTarget()!=b.h,"revived ally cannot consume remaining omni hits");
        WildSweep();
        a.h.p=center;h.d=Z;b.h.p=center+X*2;c.h.p=center-X*2;
        // Only nearby players earn the convoy bounty. Confirm the three world
        // markers and the captain flag survive an authoritative network frame.
        wild.phase=2;wild.left=wild.tuning.secondDaySeconds;WildRoadDay();
        var convoy=wild.patrols[0];var marker=convoy.home;
        a.h.p=marker-Z*5;b.h.p=marker-Z*6;c.h.p=center;
        var ca=a.Gear.cash;var cb=b.Gear.cash;var cc=c.Gear.cash;
        a.wh.pots=1;b.wh.pots=b.wh.maxPots;c.wh.pots=0;
        wild.sweep=0;Wait(42);
        var captain=mob.Find(u=>u.paymaster&&u.road==convoy);
        Check(captain!=null&&wild.convoys[0]==marker,"host creates marked escort");
        captain.hp=0;Wait(2);
        Check(a.Gear.cash==ca+wild.tuning.convoyCoins&&b.Gear.cash==cb+wild.tuning.convoyCoins&&
            c.Gear.cash==cc&&a.wh.pots==2&&b.wh.pots==b.wh.maxPots&&c.wh.pots==0&&wild.convoys[0]==V.zero,
            "nearby payout, full bottle cap, no distant payout");
        WildSweep();WildRoadDay();
        a.h.p=center;h.d=Z;b.h.p=center+X*2;c.h.p=center-X*2;
        // Stress the full frame including every cosmetic array at transmission limits.
        // Deliberately far above normal match supply. No real profile or server is used.
        Gear.pack[n]=DawnGroundMax+1;
        wild.nextStone=303;
        for(int k=0;k<DawnGroundMax;k++)Do(0,DawnOp.Toss,n);
        Check(wild.stones.Count==DawnGroundMax&&Gear.pack[n]==1,"all 48 drops support 16-bit IDs");
        Do(0,DawnOp.Toss,n);
        Check(Gear.pack[n]==1&&wild.stones.Count==48,"full ground never consumes the next item");
        Wait(39);int serial=wild.stones[17].serial;
        Pick(0,serial);Check(wild.stones.Count==47&&Gear.pack[n]==2,"id over 255 resolves exact object");
        Do(0,DawnOp.Toss,n);
        foreach(var fighter in _fighters){
            var kit=fighter.Gear;
            foreach(var item in DB.items)kit.pack[item.code]=2;
            for(int j=1;j<=44;j++)kit.sold.Add(DawnSku(33,j));
            for(int j=0;j<66;j++)fighter.shots.Add(new Bolt{volley=new Volley(),origin=center,p=center+Z,d=Z,speed=18,left=j<2?2:13,back=(j&1)==0,wing=(j&1)==0?1:-1});
            for(int j=0;j<12;j++)fighter.Field("JS2",center,3,4,.2f);
            for(int j=0;j<16;j++)fighter.embers.Add(new Patch{at=center,radius=2,until=timer+5});
            fighter.Tell("已放下「数量＋1」   ·   队友可拾取",2,6);
        }
        for(int j=0;j<32;j++){
            var enemy=team.PlaceFoe(j%3+1,center+X*(j%10),31000,3);
            enemy.dawnWound=wild.elapsed+3;enemy.move=1;
            enemy.paymaster=j==2;
        }
        jobs.Clear();_cues.Clear();
        for(int j=0;j<128;j++){
            jobs.Add(new Job{kind=3,p=center+Y*.89f,d=Z,delay=1.8f});
            _cues.Add(new Cue{kind=1,p=center,life=.15f,radius=.4f});
        }
        using(var buffer=new MemoryStream()){
            team.Write(new BinaryWriter(buffer));
            int length=(int)buffer.Length;
            Check(length+8<CoopLink.MaxFrame,"fully populated frame fits "+length+" bytes");
            buffer.Position=0;Array.Clear(Gear.pack,0,Gear.pack.Length);wild.stones.Clear();
            Array.Clear(wild.convoys,0,wild.convoys.Length);foreach(var u in mob)u.paymaster=false;
            team.Read(new BinaryReader(buffer));
            Check(Dist(wild.convoys[0],marker)<.023f&&wild.convoys[1]!=V.zero&&wild.convoys[2]!=V.zero&&
                mob.FindAll(u=>u.paymaster).Count==1,"synchronized convoy locations and opponent flag");
            Check(buffer.Position==buffer.Length&&wild.stones.Count==48&&Gear.pack[n]==2&&jobs.Count==128&&mob.Count==32,"round-trip full combat snapshot");
            Check(shots.Count==64&&shots[0].left>12.9f&&shots[0].back&&shots[0].wing==1&&shots[1].wing==-1&&mob[0].dawnWound>wild.elapsed,"projectile direction, wing, wounds round-trip");
            Debug.Log($"DAWN_FRAME bytes={length} max={CoopLink.MaxFrame} ground={wild.stones.Count} mobs={mob.Count} jobs={jobs.Count}");
        }
        CoopLeave("",true);_port=savedProfile;_portStore=oldStorage;
        Check(!_inRoom&&wild==null,"room torn down");
        Debug.Log("DAWN_TEAMLAB_PASS");
    }
}
