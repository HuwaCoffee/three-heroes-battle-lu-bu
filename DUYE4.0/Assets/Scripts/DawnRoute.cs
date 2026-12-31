using System;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Optional -dawnRoute with live solo/party journey tests. Orders only go
    // through game commands. No drops, XP, positions or battle timers are set here.
    bool _dawnRoute, _dawnBudget, _dawnPool;
    int _dawnStrategy,_dawnSeed;
    bool DawnShoppingNow=>_dawnRoute&&(_dawnStrategy==0||_dawnStrategy==1&&wild.phase>=2);
    // Identical itinerary, seed & combat logic. No stat changes or clock skips.
    void DawnBudgetWalk(string[] args,int offset){
        int hero=int.Parse(args[offset+1]);
        _dawnStrategy=int.Parse(args[offset+2]); // 0 spend, 1 save until morning, 2 body only.
        _dawnSeed=int.Parse(args[offset+3]);_dawnRoute=_dawnBudget=true;
        Debug.Log($"DAWN_BUDGET hero={hero} seed={_dawnSeed} strategy={_dawnStrategy}");
        WildMeasure(hero,true,hero==1);
        Debug.Log("DAWN_BUDGET_PASS");
    }
    static readonly string[][] DawnShopping={
        new[]{"q1","n","q11","q13","d","e12","r11","d12"},
        new[]{"n","be12","bq11","d","bq12","br11","bd11"},
        new[]{"hq2","hq21","hq22","hq23","d","he12","hr11","hd11"}
    };
    void DawnPool(int tick){
        // The same opening as a live run. Two orders, two throws and two
        // physical pickups. There is no direct transfer or edit to the inventory.
        var b=_fighters[1];var c=_fighters[2];
        int n=Token("n").code,r=Token("q11").code;
        void Send(int id,Ash to,DawnOp op,int code,int arg=0)=>WildCommand(id,to.DawnRequest(op,code,arg),V.zero);
        if(tick==36){
            Send(1,b,DawnOp.Store,n);Send(2,c,DawnOp.Store,r);
        }
        if(tick==78)Send(1,b,DawnOp.Toss,n);
        if(tick==131&&wild.stones.Count>0){
            var gem=wild.stones[0];Send(0,this,DawnOp.Pick,gem.serial,gem.serial>>8);
        }
        if(tick==159)Send(0,this,DawnOp.Equip,n);
        if(tick==186)Send(2,c,DawnOp.Toss,r);
        if(tick==221&&wild.stones.Count>0){
            var gem=wild.stones[0];
            if(!DawnReachable(gem))Debug.Log("DAWN_DONOR move to "+gem.at);
        }
        if(tick>221&&tick<430&&wild.stones.Count>0&&DawnReachable(wild.stones[0])){
            var gem=wild.stones[0];Send(0,this,DawnOp.Pick,gem.serial,gem.serial>>8);
        }
        if(tick==580){
            if(Gear.pack[r]!=1||Gem(0,'n')!=1||Gear.open[0]!=1||Gear.cash!=10||wild.stones.Count!=0)
                throw new Exception("pooling failed to deliver");
            Debug.Log("DAWN_POOL_PASS two real gifts, one active and one stored");
        }
    }
    void DawnRouteVisit(int seat,int site){
        if(!_dawnRoute)return;
        var c=WildPlayer(seat);if(c?.Gear==null||c.h.hp<=0)return;
        var k=c.Gear;
        void Submit(DawnOp op,int a,int b=0){
            int cmd=c.DawnRequest(op,a,b);
            if(InCourt)c.DawnAction(cmd);else WildCommand(seat,cmd,V.zero);
        }
        if(c.wh.source!=-1)return;
        for(int count=0;count<6&&c.wh.spent<c.wh.level/3;count++){
            int before=c.wh.spent;
            foreach(string stat in new[]{"ATK","HP","AS","DR"}){
                int idx=Array.FindIndex(stats,x=>x.id==stat);
                if(idx<0||!c.CanGrow(stats[idx]))continue;
                Submit(DawnOp.Body,idx);break;
            }
            if(c.wh.spent==before)break;
        }
        int at=DawnShoppingNow?c.DawnNear():-1;
        if(_dawnBudget&&(_dawnStrategy==1&&wild.phase<2||_dawnStrategy==2)&&k.paid!=0)throw new Exception("unauthorized spending");
        if(at>=0){
            foreach(string key in DawnShopping[c.role]){
                var a=Token(key);
                bool packed=k.pack[a.code]>0;
                if(!packed&&(!c.DawnStock(at,a,c.role)||k.Carries(a.code)||k.sold.Contains(DawnSku(at,a.code))))continue;
                int row=a.Universal?0:a.slot;
                if(!a.Core&&k.Reason(row,a)!="")continue;
                if(!a.Core&&k.Spare(row)<0){
                    if(k.open[row]>=4)continue;
                    if(k.cash<DB.slots[k.open[row]-1])break;
                    Submit(DawnOp.Unlock,row,(at<<2)|k.open[row]);
                }
                if(packed){
                    if(!c.DawnBusy)Submit(DawnOp.Equip,a.code,Mathf.Max(0,k.Spare(row)));
                    continue;
                }
                if(k.cash<c.DawnPrice(a))break;
                Submit(DawnOp.Buy,a.code,(at<<2)|row);
            }
        }
        if(!c.DawnBusy)foreach(string key in DawnShopping[c.role]){
            var a=Token(key);int row=a.Universal?0:a.slot;
            if(k.pack[a.code]==0||k.Reason(row,a)!="")continue;
            int offset=k.Spare(row);
            if(a.Core||offset>=0)Submit(DawnOp.Equip,a.code,Mathf.Max(0,offset));
        }
        if(k.paid+k.cash!=k.earned+DB.start||k.cash<0)throw new InvalidOperationException("voyage ledger imbalance");
        if(_dawnBudget||at>=0||site>=32)Debug.Log($"DAWN_ROUTE seat={seat} role={c.role} p={site} at={at} t={Market.elapsed:f1} charge={k.paid} bounty={k.earned} cash={k.cash} equip={k.Installed} open={k.open[0]} body={c.wh.spent} spells={string.Join(",",k.active)}");
        if(DawnShoppingNow&&site==33&&(k.Installed<2||c.wh.spent<3||k.open[0]<2))
            throw new Exception("insufficient shop coverage on expedition");
    }
}
