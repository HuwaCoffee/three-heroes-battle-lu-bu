using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// A short local sortie. Only the time of day and travel between the three
// clearings are scripted. Combat, shop stock, purchases and drops use the host.
public partial class Ash
{
    bool _dawnDrill;
    int _drillSite,_drillGifts,_drillLastWish,_drillOrderAt,_drillButton;
    readonly int[] _drillProduct=new int[3],_drillThrowAt=new int[3],_drillKeys=new int[3];
    static readonly string[,] DrillCards={
        {"q1","n","q11"},{"bq2","n","bq23"},{"hq2","hq21","hq23"}
    };
    bool DrillClear=>_drillSite==0||HasWildBit(wild.done,_drillSite);
    bool DrillFerry=>_drillSite==0;
    bool DrillPending=>_drillProduct[1]!=0||_drillProduct[2]!=0;
    void DawnTrain(int hero=0){
        if(_inRoom){
            if(!_dawnDrill)return;
            CoopLeave("",true);
        }
        CoopOpen(true);_dawnDrill=true;
        _drillSite=_drillGifts=_drillLastWish=_drillOrderAt=_drillButton=0;
        Array.Clear(_drillProduct,0,3);Array.Clear(_drillKeys,0,3);
        _link=CoopLink.JourneyHost();
        _party=new Party(this);_party.SetExpedition(true);
        for(int i=0;i<3;i++)_party.Occupy(i,true);
        for(int i=0;i<3;i++)_party.Players[i].Kind=(hero+i)%3;
        _stepBank=_tipUntil=0;_pick=0;_awaitUp=true;clean=false;
        _party.Begin();_shownStage=_party.Stage;
        foreach(var c in _fighters){c.wh.port.sailed=false;c.noticeT=0;}
        CoopPose(1/60f);Play("MarketOpen",.61f);
    }
    bool DrillOnGround(int code){
        foreach(var s in wild.stones)if(s.item==code)return true;
        return _drillProduct[1]==code||_drillProduct[2]==code;
    }
    bool DrillPlace(int code,bool requested){
        if(DrillOnGround(code))return false;
        var a=Token(code);
        if(a==null||a.price<=0||!DawnStock(_drillSite,a,role)){
            if(requested)Tell("这里没有这件货，铸坊清场后可再求购",2,2.6f);
            return false;
        }
        int best=-1,rich=-1;bool gathering=false;
        for(int i=1;i<3;i++){
            var c=_fighters[i];
            if(_drillProduct[i]!=0||c.h.hp<=0||c.Gear.sold.Contains(DawnSku(_drillSite,code)))continue;
            if(c.DawnNear()!=_drillSite){gathering=true;continue;}
            if(c.Gear.cash<c.DawnPrice(a)||c.Gear.cash<=rich)continue;
            best=i;rich=c.Gear.cash;
        }
        if(best<0){
            if(requested)Tell(gathering?"等伙伴靠近商人，再按 V":"伙伴钱不够或本店已售罄，换下一家再试",2,2.6f);
            return false;
        }
        var donor=_fighters[best];
        int before=donor.Gear.pack[code];
        WildCommand(best,donor.DawnRequest(DawnOp.Store,code,_drillSite*4+Gear.wishRow),V.zero);
        if(donor.Gear.pack[code]<=before)return false;
        _drillProduct[best]=code;
        _drillThrowAt[best]=_party.Tick+(best==1?30:73);
        return true;
    }
    void DrillCall(){
        if(!DrillClear||h.hp<=0)return;
        if(Gear.wish!=0){
            _drillLastWish=Gear.wish;
            if(DrillOnGround(Gear.wish)){Tell("已安排送货，靠近宝石按 F",2,2);return;}
            DrillPlace(Gear.wish,true);return;
        }
        int sent=0;
        for(int k=1;k<=2;k++){
            int code=Token(DrillCards[role,k]).code;
            if(!Gear.Carries(code)&&DrillPlace(code,false))sent++;
        }
        if(sent>0)Tell("模拟队友已下单   ·   按 X 切换，F 拾取",2,1.75f);
        else Tell(DrillPending||wild.stones.Count>0?"靠近物品按 F 拾取":"在商店选一件货，点击「告诉队友我想要」",2,2.6f);
    }
    void DrillSail(){
        if(!DrillClear||h.hp<=0||_party.Stage!=Party.Fight)return;
        if(DrillPending||wild.stones.Count>0){
            if(wild.stones.Count>0){
                var s=wild.stones[0];WildCommand(0,7,s.at);
                Tell("出发前先收好「"+Token(s.item).name+"」   ·   靠近按 F",2,2.6f);
            }else Tell("伙伴正在放下物品，请先接货",2,2);
            return;
        }
        if(_drillSite==9){CoopLeave("",true);return;}
        if(_party.Players[1].Hp<=0||_party.Players[2].Hp<=0){Tell("还有伙伴倒地，攻击队友可救援",2,2);return;}
        _drillSite=DrillFerry?10:9;
        WildSweep();ClearFX();wildClick=wildPage=0;pendingClick=null;_awaitUp=true;
        Array.Clear(wild.ages,0,3);
        var center=Isles[_drillSite].p;
        for(int i=0;i<3;i++){
            var c=_fighters[i];c.h.d=Z;
            c.h.p=Reach41(center,center-Z*7+X*(i-1)*2.4f);
            c.h.iframe=1.8f;c.high=false;c.ResetCombat();c.DawnRefit(true);
            c._queuedTwinManual=c._repeatTwin=c.hammerHeld=false;
            c.noticeT=0;_drillKeys[i]=0;
            _party.Input(i,default,0,_party.Wave,_party.Cycle);
        }
        focus=h.p;
        WildGarrison(_drillSite);_drillLastWish=0;
        Play("Far",.57f,.96f);
    }
    void DrillClock(float dt){
        V center=Isles[_drillSite].p;
        // Keep the compact exercise inside the current clearing.
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c.h.hp<=0)continue;
            var v=c.h.p-center;float limit=DrillFerry?10:16;
            if(v.sqrMagnitude>limit*limit)c.h.p=Reach41(c.h.p,center+v.normalized*limit);
        }
        if((wild.sweep-=dt)<=0){wild.sweep=.24f;WildRetinue();}
    }
    CombatInput DrillPartner(int seat){
        var c=_fighters[seat];
        if(c.h.hp<=0)return default;
        if(c.h.hp<c.h.max*.48f&&c.wh.pots>0&&c.wh.drink<=0)WildCommand(seat,2,V.zero);
        var enemy=Nearest(c.h.p);
        if(enemy==null&&!DrillClear){
            // Nearest intentionally ignores obstructed targets. Keep following
            // the last enemies around cover before heading back to the stall.
            float closest=float.MaxValue;
            foreach(var u in mob)if(Live(u)&&u.wildSite==_drillSite){
                float distance=(u.p-c.h.p).sqrMagnitude;
                if(distance<closest){enemy=u;closest=distance;}
            }
        }
        Ash fallen=null;
        for(int k=0;k<3;k++)if(_fighters[k].h.hp<=0){fallen=_fighters[k];break;}
        if(fallen!=null)return MeasureInput(c,fallen.h);
        if(enemy!=null&&!DrillClear)return MeasureInput(c,enemy);
        if(_drillProduct[seat]!=0&&_party.Tick>=_drillThrowAt[seat]){
            int code=_drillProduct[seat];
            WildCommand(seat,c.DawnRequest(DawnOp.Toss,code),V.zero);
            if(c.Gear.pack[code]==0){_drillProduct[seat]=0;_drillGifts++;}
            else _drillThrowAt[seat]=_party.Tick+24;
        }
        if(DrillFerry)return default;
        var destination=DawnSite(_drillSite)+X*(seat==1?-2.52f:2.52f)-Z*.76f;
        if(Dist(c.h.p,destination)<.74f)return default;
        var delta=WildApproach(c.h.p,destination);
        int keys=(delta.x<-.35f?1:delta.x>.35f?2:0)|(delta.z>.35f?4:delta.z<-.35f?8:0);
        return new CombatInput{keys=keys,point=destination};
    }
    void DrillStep(){
        if(_party.Stage!=Party.Fight)return;
        if(Gear.wish==0)_drillLastWish=0;
        if(DrillClear&&Gear.wish!=0&&Gear.wish!=_drillLastWish&&_party.Tick>=_drillOrderAt&&!DrillPending){
            _drillOrderAt=_party.Tick+50;
            DrillCall();
        }
        for(int i=1;i<3;i++){
            var input=DrillPartner(i);
            if(_fighters[i].h.act==0&&(_drillKeys[i]&CombatInput.Skill)!=0)input.keys&=~CombatInput.Skill;
            input.pressed=input.keys&~_drillKeys[i];_drillKeys[i]=input.keys;
            _party.Input(i,input,0,_party.Wave,_party.Cycle);
        }
        _party.Step();_cues.Clear();
    }
    void DrillUpdate(float dt){
        if(!Application.isFocused)return;
        if(Key(KeyCode.F11))FullScreen();
        int press=_drillButton;_drillButton=0;
        bool failed=_party.Stage!=Party.Fight;
        bool modal=!failed&&WildModal;
        if(!modal){
            if(Key(KeyCode.Escape)){CoopLeave("",true);return;}
            if(Key(KeyCode.T)){DawnTrain(role);return;}
            for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i)){DawnTrain(i);return;}
            if(failed)return;
            if(Key(KeyCode.F2))clean=!clean;
            if(Key(KeyCode.F4))SwapView42();
            if((Key(KeyCode.Return)||press==2)&&DrillClear){DrillSail();if(!_dawnDrill)return;}
            else if((Key(KeyCode.V)||press==1)&&DrillClear)DrillCall();
            zoom=Clamp(zoom-Input.mouseScrollDelta.y*.06f,.78f,1.36f);
        }
        if(Input.GetMouseButtonDown(0)){
            pendingClick=mode;clickPosition=Input.mousePosition;
            var screenPoint=new Vector2(clickPosition.x/sc,(Screen.height-clickPosition.y)/sc);
            if(!modal&&!clean&&DrillClear&&
                (new Rect(W-271,90,241,39).Contains(screenPoint)||new Rect(W-271,207,241,41).Contains(screenPoint)))_awaitUp=true;
        }
        int command=WildInput();
        CombatInput input=default;
        if(modal||WildModal){clean=false;_awaitUp=true;}
        else{
            if(!Input.GetMouseButton(0))_awaitUp=false;
            input=SampleCombat(!_awaitUp&&Input.GetMouseButton(0),!_awaitUp&&Input.GetMouseButtonDown(0));
        }
        CoopInput(input,command);
        if(!WildModal||DrillClear){
            _stepBank+=dt;
            while(_stepBank>=1/60f){DrillStep();_stepBank-=1/60f;}
        }
        CoopPose(dt);
    }
    string DrillTip(){
        if(h.hp<=0)return "倒地后朝伙伴爬行，等他们救你";
        if(!DrillClear)return _drillSite==10?"击败铸坊守卫，每人获得 30 C":"击败军团长，每人获得 60 C";
        if(DrillPending)return "伙伴正在送货，靠近物品按 F 拾取";
        if(wild.stones.Count>0)return "靠近宝石按 F 拾取，多件按 X 切换";
        var hero=Token(DrillCards[role,0]);
        var a=Token(DrillCards[role,1]);var b=Token(DrillCards[role,2]);
        if(!DrillFerry&&!WildTaken(_drillSite)&&Gear.open[0]==1&&Gear.cash>=DB.slots[0]&&DawnNear()>=0&&WildNearDrop()<0)return "按 F 找商人，打开普攻第 2 个宝石槽";
        if(DrillFerry&&!Gear.Carries(hero.code)&&Gear.cash>=hero.price)return "按 F 看商店，推荐「"+hero.name+"」  "+hero.price+" C";
        if(Gear.pack[hero.code]>0)return "按 P 在背包换上「"+hero.name+"」";
        if(DrillFerry&&_drillGifts==0)return "按 V 请伙伴送来「"+a.name+"」和「"+b.name+"」";
        if(Gear.Carries(hero.code)&&Gear.Spare(0)>=0){
            if(Gear.pack[a.code]>0||Gear.pack[b.code]>0)return "按 P 选普攻空槽，再点背包里的宝石";
        }
        if(DrillFerry&&Gear.open[0]==1&&_drillGifts>0)return "下一格需 35 C，去铸坊挣取第一笔赏金";
        if(!DrillFerry&&!WildTaken(_drillSite))return "按 F 领取金色补给，再找武器商人";
        if(Gear.open[0]==1&&Gear.cash>=DB.slots[0])return "在商人处按 F，点普攻第 2 格开槽";
        if(wh.spent<wh.level/3)return "按 P 选角色本体，可以免费锻体";
        if(_drillSite==9)return "合练完成，按 T 重开或 Esc 退出";
        return Gear.Installed>=2?"两颗宝石已生效，去要塞试试":"可换装或求购，准备好就出发";
    }
    void DrillHUD(){
        if(_party.Stage!=Party.Fight){
            Box(0,0,W,H,A(wBlack,.62f));
            Fade(cx-358,cy-113,716,226,DawnPanelDeep,DawnBlock);
            Frame(cx-358,cy-113,716,226,wWarm);
            WOneLine("队伍倒下了",cx-320,cy-88,640,62,31,wWarm,0,true);
            WOneLine("试试 G 喝药。队友倒地时，挥刀或射箭都能救人。",cx-320,cy-14,640,40,19,wSilver);
            WOneLine("T    重新合练                 Esc    回到主菜单",cx-320,cy+42,640,40,20,DawnActive);
            return;
        }
        var lead=WEnemyBars(out _);DrawNumbers();WHealth();DawnHUD();
        if(h.hp>0){
            string prompt=WildPrompt();
            if(!string.IsNullOrEmpty(prompt))WMessage(prompt,H-259,20,wWhite);
        }
        WVeil(cx,39,334,99);
        string title=DrillFerry?"白帆渡":_drillSite==10?"北铸坊":"黑铁要塞";
        string stage=DrillFerry?"一":_drillSite==10?"二":"三";
        WOneLine("渡口合练    ·    "+stage+"   /   "+title,cx-252,8,504,43,24,wWarm,0,true);
        if(lead!=null){
            WGlassBar(cx-193,58,386,10,lead.hp/Max(1,lead.max),wBlood);
            WOneLine(DrillTip(),cx-320,72,640,36,18,wSilver);
        }else{
            WOneLine(DrillTip(),cx-305,48,610,40,18,DawnActive);
        }
        if(WHasNotice)WMessage(notice,lead==null?97:118,18,noticeColor==2?wWarm:wSilver);
        float x=W-320;
        Fade(x-53,13,380,250,A(wBlack,0),A(wBlack,.88f));
        WOneLine("模拟队友    ·    不记入航海志",x,17,290,35,17,wSilver,2);
        WOneLine("P2    "+_fighters[1].Gear.cash+" C      P3    "+_fighters[2].Gear.cash+" C",x,54,290,32,18,wWarm,2,true);
        if(DrillClear){
            if(DawnButton("V    请队友代购",x+49,90,241,39,DawnActive,false,!DrillPending,17))_drillButton=1;
        }else WOneLine("G   喝药     攻击队友可救援",x,91,290,34,17,DawnActive,2,true);
        WOneLine("1 / 2 / 3    换人重开",x,129,290,32,17,wSilver,2);
        WOneLine("T    重开     Esc    离开",x,163,290,32,17,wSilver,2);
        if(DrillClear){
            bool ready=!DrillPending&&wild.stones.Count==0;
            string next=DrillFerry?"前往北铸坊":_drillSite==10?"前往黑铁要塞":"完成合练";
            if(DawnButton("Enter     "+next,x+49,207,241,41,wWarm,ready,ready,18))_drillButton=2;
        }
    }
}
