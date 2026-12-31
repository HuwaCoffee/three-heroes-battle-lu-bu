using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // A court has a wallet, a shared ground and a clock. It never owns an island
    // or advances an expedition, its contracts, or its persistent ledger.
    sealed class CourtFloor : DawnFloor {
        internal int next,paid;
        internal bool rest,practice;
    }
    CourtFloor _courtMarket;
    DawnFloor Market=>(DawnFloor)wild??_courtMarket;
    bool InCourt=>_courtMarket!=null;
    bool CourtStall=>InCourt&&(_courtMarket.rest||_courtMarket.practice);
    int CourtStock=>_courtMarket.practice?1:_courtMarket.next-1;
    V CourtCart=>Z*(_courtMarket.practice?4.8f:2.2f);
    float CourtShopReach=>_courtMarket.practice?9:6.4f;
    string CourtName=>_courtMarket.practice?"救援练习":_inRoom?"铸庭 · 三人":"铸庭 · 单人";
    string CourtPanelTip=>_courtMarket.practice?"救起队友得练习赏金    ·    配装仅本次有效    ·    Esc 返回练习":
        _courtMarket.rest?"不购物也可开战    ·    P 或 Esc 收起面板    ·    回车准备":
        _inRoom?"队伍仍在战斗    ·    等当前招式结束再换装":"单人配装时暂停    ·    P 或 Esc 返回战斗";
    V DawnReach(V from,V to)=>InCourt?ClampArena(to):Reach41(from,to);

    void CourtLeave(){
        if(!InCourt)return;
        DawnClearWorld();DawnResetView();WildUIReset();wildClick=0;pendingClick=null;
        _courtMarket=null;wh=null;_dawnRemoteBusy=false;noticeT=0;
    }
    void CourtBoot(bool practice){
        _courtMarket=new CourtFloor{seed=UnityEngine.Random.Range(1,999999),practice=practice,next=1};
        DawnResetView();WildUIReset();wildClick=0;pendingClick=null;clean=false;
    }
    void CourtJoin(int seat,bool remote=false){
        var c=WildPlayer(seat);if(c==null)return;
        bool fresh=c._courtMarket!=_courtMarket||c.wh==null;
        c._courtMarket=_courtMarket;
        if(!fresh)return;
        c.wh=new WildHero(c.role);c._dawnRemoteBusy=false;
        if(remote){c.DawnRefit(true,true);return;}
        if(_courtMarket.reserves[seat]>=0)c.Gear.cash=_courtMarket.reserves[seat];
        c.DawnInit();c.noticeT=0;
        if(_inRoom&&_courtMarket.next>1){
            // Match the level of one living teammate. Only that level transfers.
            for(int i=0;i<3;i++){
                var other=Living(i);
                if(i==seat||other?.wh==null)continue;
                c.WildXP((other.wh.level-1)*100);break;
            }
            c.h.iframe=6;
        }
    }
    void CourtStart(){
        CourtBoot(false);CourtJoin(0);mode=Mode.Fight;finale=0;
        CourtRest(1);
    }
    void CourtRest(int next){
        var floor=_courtMarket;floor.next=next;floor.rest=true;
        CourtClose();ClearFX();
        int done=next-1;
        bool pay=done>floor.paid;
        floor.paid=Max(floor.paid,done);
        for(int seat=0;seat<TargetCount;seat++){
            var c=WildPlayer(seat);if(c==null)continue;
            c.ResetRoom();c.ResetReward();c.ClearThrown();
            c.h.p=new V(_inRoom?(seat-1)*2.6f:0,0,-2.4f);c.h.d=Z;
            c.h.v=V.zero;c.h.run=c.h.dash=c.h.hurt=c.h.stun=c.h.freeze=0;
            c.h.jump=c.h.recoverWalk=false;c.h.act=0;
            c.bufTime=c.hold=c.shake=c.flash=c.flare=c.hitred=c.shakeZoom=c.noticeT=0;
            c.walk=V.zero;c.mouseAim=false;
            System.Array.Clear(c.cd,0,c.cd.Length);
            c.DawnRefit(true);
            if(!pay)continue;
            int cash=(_inRoom?DB.courtTeam:DB.courtSolo)[done-1];
            c.Gear.cash+=cash;c.Gear.earned+=cash;
            // A cleared wave grants a body point until the normal level cap.
            int target=Min(15,done*3);
            c.WildXP(Max(0,target-c.wh.level)*100);c.noticeT=0;
        }
        if(pay)Play("CoinPay",.67f,1.12f);
    }
    void CourtClose(){
        wildPage=0;_dawnShop=-1;wildClick=0;pendingClick=null;
        _awaitUp=true;_attackPressed=mouseAim=false;
        _menuLeftHeld=Input.GetMouseButton(0);
    }
    void CourtLaunch(){
        CourtClose();_courtMarket.rest=false;noticeT=0;
        for(int seat=0;seat<TargetCount;seat++){
            var c=WildPlayer(seat);if(c==null)continue;
            c.h.iframe=.75f;c.h.run=0;c.h.d=Z;
            c.h.p=new V(_inRoom?(seat-1)*2.6f:0,0,-2.4f);
        }
        if(!_inRoom){Next();DawnRefit(true);}
    }
    void DawnLandings(DawnFloor floor,float dt){
        floor.elapsed+=dt;
        foreach(var stone in floor.stones)if(!stone.sounded&&floor.elapsed-stone.born>=DawnArc){
            stone.sounded=true;
            PlayFrom("JadeLand",stone.at,.7f,Token(stone.item).Core?.83f:1.07f);
            Spray(stone.at,DawnTint(Token(stone.item)),9,2.2f);
        }
    }
    const int CourtReady=21,CourtWait=22;
    int CourtChoice=>_inRoom&&_party.Players[MySeat].Choice!=0?CourtWait:CourtReady;
    int CourtInput(){
        if(Gear==null||h==null||h.hp<=0||finale>0){CourtClose();return 0;}
        int cmd=wildClick;wildClick=0;
        if(Key(KeyCode.Escape)){CourtClose();return 0;}
        if(SatchelKeys())return 0;
        if(Key(KeyCode.P)||!_rescuePractice&&Key(KeyCode.B)){
            if(AtStall)StallPack();else if(wildPage==4&&_dawnTab==1)CourtClose();else DawnPage(-1);
            return 0;
        }
        if(Key(KeyCode.Tab)){
            if(wildPage==2)CourtClose();else {wildPage=2;_wBook=0;_wSkill=-1;}
            return 0;
        }
        if(wildPage!=0){
            if(AtStall&&DawnNear()!=_dawnShop){CourtClose();return 0;}
            if(Key(KeyCode.F)){
                if(!AtStall&&DawnNear()>=0)DawnPage(DawnNear());else CourtClose();
                return 0;
            }
            return cmd;
        }
        if(cmd!=0)return cmd;
        if(Key(KeyCode.X))DawnCycle();
        if(Key(KeyCode.F)){
            var s=DawnNearest();if(s!=null)return DawnRequest(DawnOp.Pick,s.serial,s.serial>>8);
            int at=DawnNear();if(at>=0)DawnPage(at);
            else Tell(CourtStall?"走近行商再按 F":"波次结束后行商会回来");
            return 0;
        }
        return _courtMarket.rest&&Key(KeyCode.Return)?CourtChoice:0;
    }
    // Leave the front edge reachable for shopping and handoffs. Resolve
    // only the crossed axis so a diagonal walk slides along the counter.
    void CourtWalk(float dt,int keys){
        V before=h.p-CourtCart;
        ApproachDrop(dt,keys);
        V p=h.p-CourtCart;
        const float side=2.05f,front=-1.44f,back=2.4f;
        if(Abs(p.x)>=side||p.z<=front||p.z>=back)return;
        if(Abs(before.x)>=side)p.x=Sign(before.x)*side;
        else p.z=before.z>=back-.001f?back:front;
        h.p=CourtCart+p;
    }
    bool CourtFrame(float dt){
        bool modal=WildModal;
        int cmd=CourtInput();
        if((cmd&DawnFlag)!=0)DawnAction(cmd);
        if(_courtMarket.rest){
            if(cmd==CourtReady&&!WildModal){CourtLaunch();return true;}
            // Keep handoffs and their landing animation alive while shopping.
            DawnLandings(Market,dt);TickNumbers(dt);noticeT-=dt;
            CourtWalk(dt,WildModal||modal?0:WalkKeys());
        }else if(!WildModal&&!modal)return false;
        View(dt);h.rig.Pose(h,_courtMarket.rest?clock:timer,high?highAge:-1);
        DrawFX(_courtMarket.rest?dt:0);return true;
    }
}
