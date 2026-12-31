using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Draw=System.Random;

public partial class Ash
{
    [Serializable] sealed class StockRules {
        public int firstChisel,chisel,thirdSite,core,secondCore;
        public int[] hammer,moon,ember,chiselCount;
        public bool Valid(){
            if(chiselCount?.Length!=4||hammer?.Length!=4||moon?.Length!=4||ember?.Length!=4)return false;
            for(int i=0;i<4;i++)if(chiselCount[i]<1||chiselCount[i]>3||hammer[i]<0||hammer[i]>100||moon[i]<0||ember[i]<0||moon[i]+ember[i]>100)return false;
            return firstChisel>=0&&firstChisel<=100&&chisel>=0&&chisel<=100&&core>=secondCore&&secondCore>=0&&core<=100&&thirdSite>=0&&thirdSite<=100;
        }
    }

    // A single seeded counter. The six places, tiers and tool rolls are fixed across
    // the party. Changing the recipient only translates hero-specific wares. The
    // physical place is spent for the payer, even if a different hero is selected.
    const int ParcelCount=6;
    static readonly string[] PlainFamilies={"n","d","t","a","l","c"};
    static readonly int[] DawnLocations={0,12,13,15,10,22,9,19,20,32,33};
    static readonly int[] MarketRoads={12,13,15,10,22,9,19,20};
    static int StockSeed(int seed,int mark,int site,int branch=0){
        // Decorrelate adjacent sites and recipients. A linear offset into
        // System.Random otherwise couples the first core across the party.
        unchecked{
            uint x=(uint)(seed*155921+mark*7919+site*17189+branch*64919+3211);
            x^=x>>16;x*=0x7feb352d;x^=x>>15;x*=0x846ca68b;x^=x>>16;
            return (int)(x&0x7fffffff);
        }
    }
    static uint TradingPosts(int seed){
        var r=new Draw(StockSeed(seed,8,44));
        int a=MarketRoads[r.Next(3)],b=MarketRoads[3+r.Next(5)];
        uint mask=1u<<a|1u<<b;
        if(r.Next(100)<DB.stock.thirdSite){
            int c=-1,seen=0;
            foreach(int id in MarketRoads){
                if(id==a||id==b||Dist(Isles[id].p,Isles[a].p)<106||Dist(Isles[id].p,Isles[b].p)<106)continue;
                if(r.Next(++seen)==0)c=id;
            }
            if(c>=0)mask|=1u<<c;
        }
        return mask;
    }
    int _postSeed=int.MinValue;
    uint _postMask;
    bool Posted(int id){
        if(wild==null||_dawnSchool||(wild.phase&1)!=0)return false;
        if(WorldDawn._dawnDrill)return WorldDawn._drillSite==id;
        if(id==33)return wild.phase==4;
        if(id==32)return wild.phase==2;
        if(wild.phase==4)return false;
        if(id==0)return true;
        if(wild.seed!=_postSeed){_postMask=TradingPosts(wild.seed);_postSeed=wild.seed;}
        return HasWildBit(_postMask,id);
    }
    bool DawnOpen(int i){
        if(InCourt)return CourtStall&&i==0;
        if(!Posted(i))return false;
        if(i>=32||i==0||i==15)return true;
        if(i==12)return HasWildBit(wild.towers,i);
        return HasWildBit(wild.done,i);
    }
    string PostLabel(int i)=>DawnOpen(i)?"行商营业中":i==12?"瞭望后开摊":"清场后开摊";
    int StockPeriod=>InCourt?Max(0,CourtStock):wild==null?0:wild.phase;
    int StockTier(int site){
        if(InCourt)return _courtMarket.practice?1:site<=0?0:site==1?1:site>=(_inRoom?5:3)?3:2;
        if(site==33||wild.phase==4)return 3;
        if(wild.phase>=2||site==9||site==19||site==20)return 2;
        return site==0?0:1;
    }
    // These two perks require another actual fighter. The solo kiosk can
    // exchange that offer without moving any of the five other seeded places.
    static bool NeedsPartner(DawnItem a)=>a?.id=="r14"||a?.id=="hd21";
    bool SingleShelf=>!WorldDawn._inRoom&&!_dawnSchool&&!WorldDawn._dawnDrill&&!WorldDawn._rescuePractice;
    static void TailorSolo(DawnItem[] lot){
        for(int i=0;i<lot.Length;i++){
            var original=lot[i];if(!NeedsPartner(original))continue;
            DawnItem replacement=null;
            foreach(var offer in DB.items){
                if(offer.kind!=2||offer.hero!=original.hero||offer.Archived||NeedsPartner(offer)||Array.IndexOf(lot,offer)>=0)continue;
                if(offer.parent==original.parent){replacement=offer;break;}
                if(offer.slot==original.slot&&Token(offer.parent).price==0)replacement=offer;
            }
            if(replacement!=null)lot[i]=replacement;
        }
    }
    int _lastMarketSeed=int.MinValue;
    readonly Dictionary<int,DawnItem[]> _displayLots=new();
    DawnItem[] Wares(int site,int hero){
        int seed=Market.seed;
        if(_lastMarketSeed!=seed){_displayLots.Clear();_lastMarketSeed=seed;}
        int tier=StockTier(site);
        bool drill=WorldDawn._dawnDrill;
        int key=(StockPeriod<<16)|(tier<<12)|(drill?2048:0)|(SingleShelf?1024:0)|(site<<3)|hero;
        if(!_displayLots.TryGetValue(key,out var held)){
            held=Deal(seed,StockPeriod,site,tier,hero,drill);
            if(SingleShelf)TailorSolo(held);
            _displayLots[key]=held;
        }
        return held;
    }
    static DawnItem[] Deal(int seed,int period,int site,int tier,int hero,bool drill=false){
        var t=DB.stock;
        var layout=new Draw(StockSeed(seed,period,site));
        var picks=new Draw(StockSeed(seed,period,site,hero+1));
        var goods=new List<DawnItem>(6);
        var families=new List<string>(PlainFamilies);
        void GemOffer(string family,int quality=1){
            goods.Add(Token(family+(quality==1?"":"_"+quality)));families.Remove(family);
        }
        // Reproducible teaching stock only on the F1 training pier. The campaign,
        // the court and the rescue room all use rolled inventory.
        if(drill&&site==0){
            for(int k=0;k<3;k++){
                string id=k==1&&hero!=2?(hero==0?"q12":"bq22"):DrillCards[hero,k];
                goods.Add(Token(id));families.Remove(id);
            }
            goods.Add(Token("awl"));goods.Add(Token("mallet"));GemOffer("n");
            return goods.ToArray();
        }
        bool landing=tier==0;
        int roll=layout.Next(100);
        int forms=landing?1:roll<t.secondCore?2:roll<t.core?1:0;
        var cores=new List<DawnItem>();
        foreach(var a in DB.items)if(a.Core&&!a.Archived&&a.hero==hero&&a.price>0&&(!landing||a.price<=DB.start))cores.Add(a);
        for(int n=0;n<forms;n++){
            int j=picks.Next(cores.Count);
            goods.Add(cores[j]);cores.RemoveAt(j);
        }
        if(layout.Next(100)<(landing?t.firstChisel:t.chisel)||drill&&site==10)goods.Add(Token("awl"));
        if(layout.Next(100)<t.hammer[tier])goods.Add(Token("mallet"));
        // Offer at least one broadly usable stone. Pair other wares with the
        // new move or a starter far more often than a completely blind offer.
        int extras=goods.Count<=2?2:1;
        for(int j=0;j<extras;j++){
            var options=new List<DawnItem>();
            int pool=layout.Next(100);
            foreach(var s in DB.items)if(s.kind==2&&s.hero==hero&&!s.Archived&&!goods.Contains(s)){
                var core=Token(s.parent);
                bool partner=forms>0&&j==0&&pool<70;
                if(partner?core==goods[0]:core.price==0||(!landing&&pool>=73))options.Add(s);
            }
            if(options.Count==0)foreach(var s in DB.items)
                if(s.kind==2&&s.hero==hero&&!s.Archived&&!goods.Contains(s))options.Add(s);
            goods.Add(options[picks.Next(options.Count)]);
        }
        bool broad=true;
        while(goods.Count<ParcelCount){
            string family=broad?new[]{"d","a","c","l"}[layout.Next(4)]:families[layout.Next(families.Count)];
            int chance=layout.Next(100);
            int rank=chance<t.ember[tier]?3:chance<t.ember[tier]+t.moon[tier]?2:1;
            // Even on the rare gold opening, something useful fits the purse.
            if(broad&&landing&&rank==3)rank=2;
            GemOffer(family,rank);broad=false;
        }
        for(int n=goods.Count-1;n>0;n--){
            int j=layout.Next(n+1);var a=goods[n];goods[n]=goods[j];goods[j]=a;
        }
        return goods.ToArray();
    }
    bool DawnStock(int site,DawnItem a,int hero){
        if(a==null||a.Archived||hero<0||hero>2||a.hero>=0&&a.hero!=hero)return false;
        if(_dawnSchool)return !a.Tool;
        if(site<0||site>33||a.price<=0||Market==null)return false;
        return Array.IndexOf(Wares(site,hero),a)>=0;
    }
    ushort DawnSku(int store,int item){
        var a=Token(item);
        int slot=a==null?-1:Array.IndexOf(Wares(store,a.hero>=0?a.hero:role),a);
        return (ushort)((StockPeriod*36+store)*256+(slot>=0?slot+1:item+16));
    }
    // The public slot token still means "sold out". Separate receipt numbers
    // for the extra chisels allow one purchase per click and reject replays.
    int UnitsOffered(int store,DawnItem a)=>a?.id=="awl"?DB.stock.chiselCount[StockTier(store)]:1;
    static ushort UnitSerial(ushort sku,int n)=>(ushort)(n<=1?sku:sku+208+(n-2)*8);
    int UnitsLeft(int store,DawnItem a){
        var sku=DawnSku(store,a.code);
        for(int n=UnitsOffered(store,a);n>0;n--)if(!Gear.sold.Contains(UnitSerial(sku,n)))return n;
        return 0;
    }
    ushort MarketTicket(int store,DawnItem a){
        var sku=DawnSku(store,a.code);
        int n=UnitsOffered(store,a);
        while(n>1&&Gear.sold.Contains(UnitSerial(sku,n)))n--;
        return UnitSerial(sku,n);
    }
    bool EnoughChisels=>Chisels+Gear.open[0]+Gear.open[1]+Gear.open[2]+Gear.open[3]>=16;
    int MarketStamp(DawnOp action)=> (Gear.stamp+((action==DawnOp.Store||action==DawnOp.Buy)?StockPeriod*53:0))&511;
    int Chisels=>Gear.pack[Token("awl").code];
    int Embers=>Gear.pack[Token("mallet").code];
    int NextHole(int row)=>row>=0&&row<4&&Gear.open[row]<4?row*4+Gear.open[row]:-1;
    bool FullBoard=>Gear.open[0]+Gear.open[1]+Gear.open[2]+Gear.open[3]>=16;
    string DawnTemper(int pos,int before){
        if(pos<0||pos>=16||before!=Gear.socket[pos]||pos%4>=Gear.open[pos/4])return "宝石位置已变化";
        var stone=Token(before);
        if(stone==null||stone.Archived||!stone.Universal)return "仅能淬炼已装配的通用宝石";
        var next=stone.Next;
        if(next==null)return "烬金已经是最高品阶";
        if(Embers==0)return "背包中缺少余烬锤";
        if(DawnBusy)return "招式结束后才能淬炼";
        Gear.pack[Token("mallet").code]--;
        Gear.socket[pos]=next.code;DawnRefit();DawnDelivered(next.code);
        Play("EmberSmith",.78f,next.rank==3?.96f:1.07f);
        Ring(h.p,1.5f,DawnTint(next),.39f);Spray(h.p+Y*.7f,DawnTint(next),11,2.3f);
        return stone.name+"  →  "+next.name+"    "+next.tag;
    }
}
