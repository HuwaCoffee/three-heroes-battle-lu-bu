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
        new[]{"q1","n","q11","q13","d","e12","r11","l"},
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
        if(at>=0&&!c.DawnBusy){
            var chisel=Token("awl");var hammer=Token("mallet");
            bool Available(DawnItem a)=>c.DawnStock(at,a,c.role)&&!k.sold.Contains(c.DawnSku(at,a.code));
            bool Own(DawnItem a)=>k.pack[a.code]>0;
            bool MakeRoom(int row,int cost){
                if(k.Spare(row)>=0)return true;
                if(k.open[row]>=4)return false;
                if(!Own(chisel)){
                    if(!Available(chisel)||k.cash<cost+c.DawnPrice(chisel))return false;
                    Submit(DawnOp.Store,chisel.code,at<<2);
                }
                if(Own(chisel))Submit(DawnOp.Unlock,row,k.open[row]);
                return k.Spare(row)>=0;
            }
            bool Fit(DawnItem a,int row){
                bool held=Own(a);
                int price=held?0:c.DawnPrice(a);
                if(!held&&(!Available(a)||k.cash<price)||k.Reason(row,a)!="")return false;
                if(a.Core?k.Carries(a.code):!MakeRoom(row,price))return false;
                if(held)Submit(DawnOp.Equip,a.code,Mathf.Max(0,k.Spare(row)));
                else Submit(DawnOp.Buy,a.code,(at<<2)|row);
                return true;
            }
            foreach(string key in DawnShopping[c.role]){
                var a=Token(key);Fit(a,a.Universal?0:a.slot);
            }
            foreach(var a in c.Wares(at,c.role)){
                if(a.Tool||a.Core)continue;
                if(!a.Universal){Fit(a,a.slot);continue;}
                bool usingSpare=false;
                for(int row=0;row<4;row++){
                    if(k.Spare(row)>=0&&Fit(a,row)){usingSpare=true;break;}
                }
                if(!usingSpare)for(int row=0;row<4;row++)if(Fit(a,row))break;
            }
            for(int i=0;i<16;i++){
                var stone=Token(k.socket[i]);
                if(!k.lit[i]||stone?.Next==null||stone.rank!=2)continue;
                if(!Own(hammer)&&Available(hammer)&&k.cash>=hammer.price)Submit(DawnOp.Store,hammer.code,at<<2);
                if(Own(hammer))Submit(DawnOp.Temper,i,stone.code);
                break;
            }
        }
        if(k.paid+k.cash!=k.earned+DB.start||k.cash<0)throw new InvalidOperationException("voyage ledger imbalance");
        if(_dawnBudget&&site==33){
            for(int row=0;row<4;row++){
                string placed="";
                for(int cell=row*4;cell<row*4+k.open[row];cell++){
                    var a=Token(k.socket[cell]);
                    if(a!=null)placed+=(k.lit[cell]?"+":"~")+a.id;
                }
                Debug.Log($"DAWN_FINAL row={row} {k.Row(row).id}{placed} dmg={c.DawnDamage(row):0.##} area={c.SizeD(row):0.##} reach={c.ReachD(row):0.##} duration={c.TimeD(row):0.##} bolts={c.Gem(row,'n')} cd={c.GemPoints(row,'c')}");
            }
        }
        if(_dawnBudget||at>=0||site>=32)Debug.Log($"DAWN_ROUTE seat={seat} role={c.role} p={site} at={at} t={Market.elapsed:f1} charge={k.paid} bounty={k.earned} cash={k.cash} equip={k.Installed} open={k.open[0]} body={c.wh.spent} spells={string.Join(",",k.active)}");
        if(DawnShoppingNow&&site==33&&(k.Installed<2||c.wh.spent<3||k.paid<=0))
            throw new Exception("insufficient shop coverage on expedition");
    }
}
