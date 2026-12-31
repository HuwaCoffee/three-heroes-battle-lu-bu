using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

// F opens the merchant. P owns equipment, body training, plans and the catalogue.
// A shelf only selects merchandise; every payment goes through the existing host.
public partial class Ash
{
    sealed class StallOrder {
        internal int stamp,paid,price,shop,row,slot,previous,pack;
        internal DawnItem item;
        internal float at;
        internal XY origin;
        internal bool pending,equipped,arrived;
        internal string receipt;
    }
    const int StallCoreCount=5,StallCommonCount=6;
    static Texture2D _stallBackdrop;
    readonly List<DawnItem> _stallCores=new(),_stallFamilies=new(),_stallCommon=new(),_stallExtras=new();
    int _stallFilter=-1,_stallCorePage,_stallCommonPage,_stallFamily,_stallForHero=-1;
    bool _stallPunch;
    DawnItem _stallHover;
    XY _stallSelection;
    StallOrder _stallOrder;
    float _stallEntered,_stallSelectAt;
    float _stallAuditTime=-1;
    float StallClock=>_auditWorld&&_stallAuditTime>=0?_stallAuditTime:Time.unscaledTime;
    bool AtStall=>wildPage==4&&!_dawnSchool&&_dawnTab==0&&_dawnShop>=0;
    bool StallPaying=>_stallOrder!=null&&(_stallOrder.pending||StallClock-_stallOrder.at<.76f);
    bool StallTeam=>_inRoom&&!_rescuePractice;
    void StallReset(){
        _stallOrder=null;_stallForHero=-1;_stallHover=null;_stallPunch=false;
        _stallAuditTime=-1;
    }
    void StallEnter(int row=-1,DawnItem item=null,bool punch=false){
        _stallEntered=StallClock;_stallHover=null;
        _stallOrder=null;_stallSelection=new XY(360,354);
        StallStock(row,item,punch);
    }
    // The common shelf is never filtered by compatibility. Grey gems can still
    // be bought, carried, given to the party and placed manually in a socket.
    void StallStock(int row=-1,DawnItem focus=null,bool punch=false){
        int hero=DawnSubject.role;
        _stallForHero=hero;_stallFilter=row;
        _stallCorePage=_stallCommonPage=_stallFamily=0;
        _stallCores.Clear();_stallFamilies.Clear();_stallCommon.Clear();_stallExtras.Clear();
        foreach(var a in DB.items){
            if(a.Archived||!DawnStock(_dawnShop,a,hero))continue;
            if(a.Universal){_stallCommon.Add(a);continue;}
            if(row>=0&&a.slot!=row)continue;
            if(a.Core)_stallCores.Add(a);
            else {
                var family=Token(a.parent);
                if(!_stallFamilies.Contains(family))_stallFamilies.Add(family);
            }
        }
        if(row>=0)_dawnRow=row;
        if(focus==null)focus=_stallCores.Count>0?_stallCores[0]:null;
        if(focus==null&&_stallFamilies.Count>0){StallFamily(0);if(_stallExtras.Count>0)focus=_stallExtras[0];}
        if(focus==null&&_stallCommon.Count>0){
            focus=_stallCommon[0];
            foreach(var choice in _stallCommon)if(DawnSubject.Gear.Reason(_dawnRow,choice)==""){focus=choice;break;}
        }
        StallSelect(focus);
        if(punch&&DawnSubject==this){_stallPunch=true;_dawnRow=Clamp(row,0,3);}
    }
    void StallFamily(int index){
        _stallFamily=index;_stallExtras.Clear();
        if(index<0||index>=_stallFamilies.Count)return;
        string parent=_stallFamilies[index].id;
        foreach(var a in DB.items)if(a.parent==parent&&DawnStock(_dawnShop,a,_stallForHero))_stallExtras.Add(a);
    }
    void StallSelect(DawnItem a){
        _stallPunch=false;_dawnSelected=a?.code??0;_stallSelectAt=StallClock;
        if(a==null){StallFamily(0);return;}
        _dawnShelf=a.Core?0:a.Universal?2:1;
        if(!a.Universal){
            _dawnRow=a.slot;
            var family=a.Core?a:Token(a.parent);
            StallFamily(Max(0,_stallFamilies.IndexOf(family)));
            int index=_stallCores.IndexOf(family);
            if(index>=0)_stallCorePage=index/StallCoreCount;
        }else{
            _stallCommonPage=Max(0,_stallCommon.IndexOf(a)/StallCommonCount);
            if(_stallExtras.Count==0||_stallExtras[0].hero!=_stallForHero||_stallFamilies.Count==0||
               _stallExtras[0].parent!=_stallFamilies[_stallFamily].id)StallFamily(_stallFamily);
        }
    }
    void StallFlip(int shelf,int step,int pages){
        if(pages<2||StallPaying)return;
        int Next(int current)=>(current+pages+step)%pages;
        if(shelf==0)StallSelect(_stallCores[Next(_stallCorePage)*StallCoreCount]);
        if(shelf==1){StallFamily(Next(_stallFamily));if(_stallExtras.Count>0)StallSelect(_stallExtras[0]);}
        if(shelf==2)StallSelect(_stallCommon[Next(_stallCommonPage)*StallCommonCount]);
        Play("MarketTick",.38f,1.07f);
    }
    void StallPack(){
        // Do not overwrite the selected slot of an active transaction.
        if(_stallOrder!=null&&_stallOrder.pending)return;
        _stallHover=null;
        DawnPage(-1);
    }
    void StallChangeBuyer(Ash buyer,int id){
        _stallOrder=null;
        _dawnFor=buyer==this?-1:id;
        var wanted=Token(buyer.Gear.wish);
        _dawnRow=wanted!=null?Clamp((int)buyer.Gear.wishRow,0,3):0;
        bool stocked=wanted!=null&&DawnStock(_dawnShop,wanted,buyer.role);
        StallStock(-1,stocked?wanted:null);
        if(!stocked&&wanted!=null)DawnSay("这里没进「"+wanted.name+"」，下一站再看看");
        Play("MarketTick",.46f);
    }
    bool StallOwns(DawnItem a)=>a.Core&&DawnSubject==this&&Gear.Carries(a.code);
    bool StallSold(DawnItem a)=>Gear.sold.Contains(DawnSku(_dawnShop,a.code));
    bool StallDirect(DawnItem a,int row)=>DawnSubject==this&&!DawnLocked&&
        (a.Core||Gear.Spare(row)>=0&&Gear.Reason(row,a)=="");
    void StallPay(DawnItem item,int row,bool stash){
        if(StallPaying||!AtStall||DawnNear()!=_dawnShop||row<0||row>3)return;
        int n=Gear.open[row];
        bool punch=item==null;
        if(punch?(n>=4||DawnSubject!=this):StallSold(item)||StallOwns(item)||!DawnStock(_dawnShop,item,DawnSubject.role))return;
        int cost=punch?DB.slots[n-1]:DawnPrice(item);
        if(Gear.cash<cost){DawnSay("还差 "+(cost-Gear.cash)+" C",true);return;}
        _stallOrder=new StallOrder{pending=true,item=item,row=row,price=cost,shop=_dawnShop,
            stamp=Gear.stamp,paid=Gear.paid,previous=n,slot=Gear.Spare(row),pack=punch?0:Gear.pack[item.code],
            at=StallClock,origin=punch?new XY(1050,56):_stallSelection};
        _dawnNewsEnd=0;
        if(punch)DawnClick(DawnOp.Unlock,row,_dawnShop*4+n);
        else DawnClick(stash?DawnOp.Store:DawnOp.Buy,item.code,_dawnShop*4+row);
    }
    void StallAcknowledge(){
        var bill=_stallOrder;if(bill==null||!bill.pending)return;
        var a=bill.item;int row=bill.row;
        if(Gear.stamp==bill.stamp){
            if(StallClock-bill.at<6)return;
            _stallOrder=null;DawnSay("尚未收到成交回执，请核对余额和货架",true);return;
        }
        bool delivered=a==null?Gear.open[row]==bill.previous+1:Gear.sold.Contains(DawnSku(bill.shop,a.code));
        if(!delivered||Gear.paid<bill.paid+bill.price){
            _stallOrder=null;DawnSay(noticeT>0?notice:"货架已变动，请重新选择",true);return;
        }
        bill.pending=false;bill.at=StallClock;
        _dawnNewsEnd=0;
        if(a==null)bill.receipt=DawnLines[row]+"已开第 "+Gear.open[row]+" 孔";
        else{
            bill.equipped=Gear.pack[a.code]<=bill.pack&&(a.Core?Gear.cores[row]==a.code:
                bill.slot>=0&&Gear.socket[bill.slot]==a.code);
            if(!bill.equipped)_dawnIncoming=a.code;
            bill.receipt=bill.equipped?a.name+"已装入"+DawnLines[row]:a.name+"已放入背包";
        }
        // CoinPay is immediate. Local arrival audio follows the visible delivery.
    }
    bool StallDelayCue(string name){
        var bill=_stallOrder;
        return AtStall&&bill!=null&&(bill.pending||StallClock-bill.at<.76f)&&
               (bill.item!=null?name=="JadeSet":name=="ForgeOpen");
    }
    void StallArrive(StallOrder bill){
        if(bill.arrived)return;
        bill.arrived=true;
        if(bill.item==null)MixCue("ForgeOpen",.79f,1+.05f*bill.previous,0,false);
        else if(bill.equipped)MixCue("JadeSet",bill.item.Core?.72f:.61f,bill.item.Core?.85f:1.02f,0,false);
        else MixCue("JadePick",.5f,.97f,0,false);
    }
}
