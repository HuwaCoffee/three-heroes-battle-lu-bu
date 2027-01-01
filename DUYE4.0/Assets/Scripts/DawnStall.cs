using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

// A shop visit is a selection plus an acknowledged payment. Tools are carried home in the pouch.
public partial class Ash
{
    sealed class StallOrder {
        internal int stamp,paid,price,shop,row,slot,previous,pack;
        internal DawnItem item;
        internal ushort ticket;
        internal float at;
        internal XY origin;
        internal bool pending,equipped,arrived;
        internal string receipt;
    }
    static Texture2D _stallBackdrop;
    int _stallForHero=-1,_stallEpoch,_stallLastHover=-1;
    DawnItem[] _stockView;
    float _lastInspectCue;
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
        _stallOrder=null;_stallForHero=-1;_stallHover=null;_stockView=null;_stallLastHover=-1;
        _stallAuditTime=-1;
    }
    void StallEnter(int row=-1,DawnItem item=null){
        _stallEntered=StallClock;_stallHover=null;_stallOrder=null;
        _stallLastHover=-1;_stallEpoch=StockPeriod;StallStock(row,item);
    }
    void StallStock(int row=-1,DawnItem focus=null){
        _stallForHero=DawnSubject.role;_stockView=Wares(_dawnShop,_stallForHero);
        if(row>=0)_dawnRow=row;
        if(focus==null||System.Array.IndexOf(_stockView,focus)<0){
            focus=null;
            foreach(var a in _stockView)if(!StallSold(a)&&!StallOwns(a)&&(row<0||a.slot==row)){
                if(focus==null)focus=a;
                if(a.Core){focus=a;break;}
            }
            focus??=System.Array.Find(_stockView,a=>!StallSold(a))??_stockView[0];
        }
        StallSelect(focus);
    }
    int SuggestedLine(DawnItem a){
        if(a.Tool)return 0;
        if(!a.Universal)return a.slot;
        var kit=DawnSubject.Gear;
        if(kit.Spare(_dawnRow)>=0&&kit.Reason(_dawnRow,a)=="")return _dawnRow;
        for(int i=0;i<4;i++)if(kit.Spare(i)>=0&&kit.Reason(i,a)=="")return i;
        for(int i=0;i<4;i++)if(kit.Reason(i,a)=="")return i;
        return _dawnRow;
    }
    void StallSelect(DawnItem a){
        if(a==null)return;
        _dawnSelected=a.code;_stallSelectAt=StallClock;
        _stallSelection=MerchAt(System.Array.IndexOf(_stockView,a));
        _dawnRow=SuggestedLine(a);
    }
    void StallPack(){
        // Do not overwrite the selected slot of an active transaction.
        if(_stallOrder!=null&&_stallOrder.pending)return;
        _stallHover=null;
        VisitPage(Leaf.Pouch);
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
    bool StallOwns(DawnItem a)=>a.Core&&DawnSubject.Gear.Carries(a.code)||a.id=="awl"&&EnoughChisels;
    bool StallSold(DawnItem a)=>Gear.sold.Contains(DawnSku(_dawnShop,a.code));
    bool StallDirect(DawnItem a,int row)=>!a.Tool&&DawnSubject==this&&!DawnLocked&&
        (a.Core||Gear.Spare(row)>=0&&Gear.Reason(row,a)=="");
    void StallPay(DawnItem item,int row,bool stash){
        if(StallPaying||!AtStall||DawnNear()!=_dawnShop||row<0||row>3)return;
        if(item==null||_stallEpoch!=StockPeriod||item.Tool&&DawnSubject!=this||StallSold(item)||StallOwns(item)||!DawnStock(_dawnShop,item,DawnSubject.role))return;
        int cost=DawnPrice(item);
        if(Gear.cash<cost){DawnSay("还差 "+(cost-Gear.cash)+" C",true);return;}
        _stallOrder=new StallOrder{pending=true,item=item,ticket=MarketTicket(_dawnShop,item),row=row,price=cost,shop=_dawnShop,
            stamp=Gear.stamp,paid=Gear.paid,previous=Gear.open[row],slot=Gear.Spare(row),pack=Gear.pack[item.code],
            at=StallClock,origin=_stallSelection};
        _dawnNewsEnd=0;
        DawnClick(stash||item.Tool||DawnSubject!=this?DawnOp.Store:DawnOp.Buy,item.code,_dawnShop*4+row);
    }
    void StallAcknowledge(){
        var bill=_stallOrder;if(bill==null||!bill.pending)return;
        var a=bill.item;int row=bill.row;
        if(Gear.stamp==bill.stamp){
            if(StallClock-bill.at<6)return;
            _stallOrder=null;DawnSay("尚未收到成交回执，请核对余额和货架",true);return;
        }
        bool delivered=bill.shop==_dawnShop&&_stallEpoch==StockPeriod&&Gear.sold.Contains(bill.ticket);
        if(!delivered||Gear.paid<bill.paid+bill.price){
            _stallOrder=null;DawnSay(noticeT>0?notice:"货架已变动，请重新选择",true);return;
        }
        bill.pending=false;bill.at=StallClock;
        _dawnNewsEnd=0;
        {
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
               name=="JadeSet";
    }
    void StallArrive(StallOrder bill){
        if(bill.arrived)return;
        bill.arrived=true;
        if(bill.equipped)MixCue("JadeSet",bill.item.Core?.72f:.61f,bill.item.Core?.85f:1.02f,0,false);
        else MixCue("JadePick",.5f,.97f,0,false);
    }
}
