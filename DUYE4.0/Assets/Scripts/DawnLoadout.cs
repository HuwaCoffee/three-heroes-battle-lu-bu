using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Expedition equipment is owned by one voyage, never by PlayerPrefs, a scene object or a peer's UI.
public partial class Ash
{
    [Serializable] sealed class DawnItem {
        public string id,name,desc,tag,valid,parent,grey,link,play;
        public int kind,hero,slot,price,icon,rank,value;
        public bool Tool=>kind==3;
        public char Family=>id[0];
        public DawnItem Next=>Universal&&rank>0&&rank<3?Token(id.Substring(0,1)+"_"+(rank+1)):null;
        public bool Allows(DawnItem gem)=>gem!=null&&!gem.Tool&&(gem.Universal?valid.IndexOf(gem.Family)>=0:gem.parent==id);
        public float cd,life,reach,radius,cast,power,energy,wave;
        [NonSerialized] public byte code;
        // Old voyage records keep their original IDs. No legacy offers or new grants.
        public bool Archived=>id=="q3"||id=="d1"||parent=="q3"||parent=="d1"||Universal&&rank==0;
        public bool Core=>kind==1;
        public bool Universal=>kind==0;
    }
    [Serializable] sealed class DawnBook {
        public DawnItem[] items;
        public StockRules stock;
        public int start,elite,forge,commander,priest,beast,night1,night2,raid;
        public int[] courtSolo,courtTeam;
        [NonSerialized] public Dictionary<string,DawnItem> byId;
        [NonSerialized] public byte[,] basic;
        public void Index(){
            byId=new();basic=new byte[3,4];
            if(items==null||items.Length>254)throw new InvalidDataException("配装目录异常");
            if(stock==null||!stock.Valid()||start<0||courtSolo?.Length!=soloCounts.Length||courtTeam?.Length!=Party.Rounds.Length||
                Array.Exists(courtSolo,p=>p<0)||Array.Exists(courtTeam,p=>p<0))throw new InvalidDataException("铸庭赏金表异常");
            for(int i=0;i<items.Length;i++){
                var a=items[i];a.code=(byte)(i+1);byId.Add(a.id,a);
                if(a.Tool&&a.price<=0||a.rank>0&&(!a.Universal||a.value<=0||a.rank>3))throw new InvalidDataException("行商物品属性无效");
                if(a.Core&&a.price==0&&!a.Archived){
                    if(basic[a.hero,a.slot]!=0)throw new InvalidDataException("起始招式重复");
                    basic[a.hero,a.slot]=a.code;
                }
            }
            foreach(byte key in basic)if(key==0)throw new InvalidDataException("缺少起始招式");
            foreach(string name in new[]{"awl","mallet"})
                if(!byId.TryGetValue(name,out var t)||!t.Tool||t.hero!=-1||t.slot!=-1)throw new InvalidDataException("缺少个人锻具");
            foreach(string family in PlainFamilies){
                int last=0,prior=0;
                for(int r=1;r<=3;r++){
                    string key=r==1?family:family+"_"+r;
                    if(!byId.TryGetValue(key,out var item)||!item.Universal||item.rank!=r||item.value<=last||item.price<=prior)
                        throw new InvalidDataException("通用宝石档位异常 "+key);
                    last=item.value;prior=item.price;
                }
            }
        }
    }
    static DawnBook _dawnBook;
    static DawnBook DB {
        get{
            if(_dawnBook==null){
                var asset=Resources.Load<TextAsset>("DawnMarket");
                if(!asset)throw new InvalidDataException("缺少 DawnMarket.json");
                _dawnBook=JsonUtility.FromJson<DawnBook>(asset.text);_dawnBook.Index();
            }
            return _dawnBook;
        }
    }
    static DawnItem Token(int code)=>code>0&&code<=DB.items.Length?DB.items[code-1]:null;
    static DawnItem Token(string id)=>DB.byId[id];
    static readonly string[] DawnLines={"普攻","技能","大招","冲刺"};
    static readonly string[] DawnKeys={"Q","E","R","空格"};
    const int DawnGroundMax=48;
    sealed class DawnStone {
        public ushort serial;
        public byte item,owner;
        public V from,at;
        public float born;
        public bool sounded;
    }
    sealed class DawnKit {
        public int cash=DB.start,earned,paid,stamp;
        public bool mold;
        public byte wish, wishRow;
        public float wishNext;
        public readonly byte[] pack=new byte[256];
        public readonly byte[] cores=new byte[4],open={1,1,1,1},socket=new byte[16];
        public readonly HashSet<ushort> sold=new();
        public readonly int[,] bonus=new int[4,26],effects=new int[4,26];
        public readonly HashSet<string> active=new();
        public readonly Dictionary<string,Reward> legacy=new();
        public readonly bool[] lit=new bool[16];
        public DawnKit(int hero){for(int i=0;i<4;i++)cores[i]=DB.basic[hero,i];}
        public DawnItem Row(int i)=>Token(cores[i]);
        public int Spare(int row){
            for(int s=row*4;s<row*4+open[row];s++)if(socket[s]==0)return s;
            return -1;
        }
        public int Count(int row,int item,int stop){
            int n=0;
            var key=Token(item);
            for(int s=row*4;s<stop;s++){
                var gem=Token(socket[s]);
                if(gem!=null&&(gem==key||key.Universal&&gem.Universal&&gem.Family==key.Family))n++;
            }
            return n;
        }
        public bool Carries(int code){
            if(pack[code]>0)return true;
            return Array.IndexOf(cores,(byte)code)>=0||Array.IndexOf(socket,(byte)code)>=0;
        }
        public int Installed{
            get{int count=0;foreach(bool live in lit)if(live)count++;return count;}
        }
        public string Reason(int row,DawnItem item,int stop=-1){
            if(item==null||row<0||row>3)return "";
            var core=Row(row);
            if(item.Tool)return "工具在背包使用，不占宝石孔。";
            if(item.Core)return item.hero!=core.hero?"仅"+Titles[item.hero]+"可用":item.slot!=row?"放入"+DawnLines[item.slot]+"核心格":"";
            if(!item.Universal&&item.parent!=core.id)return "仅「"+Token(item.parent).name+"」生效";
            if(item.Universal&&!core.Allows(item))return item.grey;
            int end=row*4+open[row];
            if(stop<0)stop=end;
            if(Count(row,item.code,stop)>=(item.Universal?2:1))return item.Universal?"同类通用宝石不分品质，每行最多生效两颗。":"同一专属只能生效一颗。";
            if(item.id=="q14"&&Count(row,Token("n").code,end)==0)return "先在本行镶嵌弹道宝石，让侧边剑气出现。";
            return "";
        }
        public void Rebuild(){
            Array.Clear(bonus,0,bonus.Length);Array.Clear(effects,0,effects.Length);active.Clear();legacy.Clear();Array.Clear(lit,0,16);
            void Include(DawnItem a){
                active.Add(a.id);
                if(!string.IsNullOrEmpty(a.link)){
                    foreach(var r in catalog)if(r.id==a.link){legacy[r.id]=r;break;}
                }
            }
            for(int i=0;i<4;i++){
                Include(Row(i));
                for(int j=i*4;j<i*4+open[i];j++){
                    var item=Token(socket[j]);
                    if(item==null||Reason(i,item,j)!="")continue;
                    lit[j]=true;
                    if(item.Universal){
                        int k=item.Family-'a';
                        bonus[i,k]++;effects[i,k]+=item.value;
                    }else Include(item);
                }
            }
        }
    }
    DawnKit Gear=>Market==null||wh==null?null:_dawnSchool&&_sampleKit!=null?_sampleKit:wh.gear;
    Ash WorldDawn=>_audioOwner??this;
    bool Art(string id)=>Gear!=null&&Gear.active.Contains(id);
    int Gem(int line,char code)=>Gear==null?0:code=='n'?Gear.effects[line,code-'a']:Gear.bonus[line,code-'a'];
    int GemPoints(int line,char code)=>Gear==null?0:Gear.effects[line,code-'a'];
    float SizeD(int i)=>1+.01f*GemPoints(i,'a');
    float ReachD(int i)=>1+.01f*GemPoints(i,'l');
    float TimeD(int i)=>1+.01f*GemPoints(i,'t');
    float VelocityD(int i)=>1+.3f*Gem(i,'v');
    float SpeedD(int i)=>1+.15f*Gem(i,'s');
    float CoolD(float baseTime)=>baseTime*(1-Min(.5f,S("CD")*.01f+.01f*GemPoints(1,'c')));
    float DashD()=>Gear==null?cap[3]:Max(.8f,Gear.Row(3).cd*(1-.01f*GemPoints(3,'c')));
    void DawnInit(){
        ResetReward();wh.source=-1;
        DawnRefit(true);
        Tell("带着 "+Gear.cash+" C 出发   ·   F 逛商店    P 配装",2,4);
    }
    void DawnRefit(bool first=false,bool remote=false){
        if(Gear==null)return;
        Gear.Rebuild();
        var form=forms[role==1?5:role==2?4:Art("q2")?3:Art("q4")?2:Art("q3")?1:0];
        if(!remote&&form!=basicForm){swordStep=0;reverseNext=false;_dawn.holdCharge=0;_dawn.stride=0;}
        basicForm=form;if(first||h.act==0)swing=basicForm;
        if(first)_dawn.stride=Art("q3")?3:0;
        if(!remote){
            h.max=LifeCap(S("HP"));h.hp=Min(h.hp,h.max);
            cap[3]=DashD();
            if(cd[1]<=0)cap[1]=CoolD(Gear.Row(1).cd);
        }
    }
    bool DawnBusy=>h.act!=0||h.dash>0||shots.Count>0||zone!=null||high||hammerState!=0||
        _hammerRepeats.Count>0||_dawn.Casting||_dawn.mark>0||_dawn.field>0||_dawn.returnAt>0||
        _dawn.focus>0||_dawn.repeat>0||_dawn.frost>0||_dawn.fissure>0||_dawn.dashing;
    int DawnPrice(DawnItem a)=>Max(0,a.price-(DawnDiscount(a)?10:0));
    bool DawnDiscount(DawnItem a)=>wh.port.held==Relic.Mold&&!Gear.mold&&a.kind==2;
    // Day, road and stock selection live in DawnStock.
    V DawnSite(int i){
        if(InCourt)return CourtCart;
        if(i==0)return Isles[0].p+X*2.52f+Z*4.97f;
        V p=i>=32?wild.drops[i]:Isles[i].p;
        if(p==V.zero&&i>=32)p=Isles[wild.guard].p;
        return Reach41(p,p+(i>=32?X*2.65f:Z*-3.65f+X*1.6f));
    }
    int DawnNear(){
        if(Gear==null||h==null||h.hp<=0)return -1;
        if(_dawnSchool)return 0;
        if(InCourt)return CourtStall&&Dist(h.p,CourtCart)<=CourtShopReach?CourtStock:-1;
        int best=-1;float nearest=wild.phase==0&&Dist(h.p,Isles[0].p)<3.5f?7.65f:5.65f;
        foreach(int k in DawnLocations){
            if(!DawnOpen(k))continue;
            var pos=DawnSite(k);float d=Dist(h.p,pos);
            if(d>nearest||!WildPickupClear(h.p,pos))continue;
            best=k;nearest=d;
        }
        return best;
    }
    int DawnBounty(int id){
        if(id==WildFirst)return DB.night1;
        if(id==WildSecond)return DB.night2;
        if(IsRaid(id))return DB.raid;
        return Isles[id].type switch{
            "elite"=>DB.elite,"forge"=>DB.forge,"fort"=>DB.commander,"beast"=>DB.beast,"altar"=>DB.priest,_=>0
        };
    }
    void DawnCredit(int id,int prize){
        if(prize<=0||id<0||id>WildSecond)return;
        if(IsRaid(id)){
            if(HasWildBit(wh.paidRaids,id))return;
            wh.paidRaids|=1u<<id;
        }else{
            if((wh.paidSites&(1UL<<id))!=0)return;
            wh.paidSites|=1UL<<id;
        }
        Gear.cash+=prize;Gear.earned+=prize;
        Popup(h.p+Y*2.9f,"+"+prize+" C",gold,true);
        Play("CoinPay",.58f,1.16f);
    }

    enum DawnOp { Buy=1,Unlock,Equip,Remove,Toss,Pick,Body,Store,Want,Temper,Swap }
    const int DawnFlag=1<<30;
    // A request fits in the existing reliable input envelope. The stamp is issued by the host.
    int DawnRequest(DawnOp op,int a,int b=0)=>
        DawnFlag|(MarketStamp(op)<<21)|((int)op<<16)|((b&255)<<8)|(a&255);
    void DawnClick(DawnOp op,int a,int b=0)=>WildClick(DawnRequest(op,a,b));
    bool DawnGive(int item){
        if(Token(item)==null||Token(item).Archived||Gear.pack[item]>=254)return false;
        Gear.pack[item]++;return true;
    }
    string DawnEquip(int code,int dest,bool purchasing=false){
        var a=Token(code);
        if(a==null||a.Archived||a.Tool||Gear.pack[code]==0)return "物品已不在背包";
        if(DawnBusy)return purchasing?"已收进背包，招式结束后可装":"等这一招结束后再换装";
        if(a.Core){
            if(role!=a.hero)return "仅"+Titles[a.hero]+"可用";
            if(Gear.cores[a.slot]==code)return "已装上同款核心";
            if(!DawnGive(Gear.cores[a.slot]))return "背包已满";
            Gear.cores[a.slot]=(byte)code;Gear.pack[code]--;
            DawnRefit();Play("JadeSet",.72f,.85f);
            return "已换上「"+a.name+"」";
        }
        if(dest<0||dest>=16||(dest&3)>=Gear.open[dest/4])return "已收进背包";
        int old=Gear.socket[dest];
        if(old==code)return "这一格已有同款";
        if(old!=0&&!DawnGive(old))return "背包已满";
        Gear.socket[dest]=(byte)code;Gear.pack[code]--;
        DawnRefit();Play("JadeSet",.61f,1.02f);
        return a.name+(Gear.lit[dest]?"  ·  已生效":"  ·  已装入，暂未生效");
    }
    string DawnBuy(int code,int row,int shop,bool storeOnly=false){
        int at=DawnNear();
        if(at<0||shop!=at)return "请靠近原来的商人";
        var a=Token(code);
        bool order=a!=null&&storeOnly&&DawnCanOrder(a.hero);
        if(a==null||row<0||row>3||!DawnStock(at,a,order?a.hero:role))return "这件物品不在货架上";
        if(_dawnSchool){
            if(a.Core&&Gear.cores[a.slot]==a.code)return "正在使用同款核心";
            if(Gear.pack[code]==0&&!DawnGive(code))return "背包已满";
            if(storeOnly)return a.name+"已入背包";
            int lane=a.Universal?row:a.slot;
            int next=DawnTrialSlot(lane);
            if(!a.Core&&(next<0||Gear.Reason(lane,a,next)!=""))return a.name+"已入背包，按 P 选择槽位";
            return DawnEquip(code,next,true);
        }
        if(a.id=="awl"&&EnoughChisels)return FullBoard?"本局所有宝石孔已开满":"背包内的刻印凿已足够开满全部孔位";
        if(Gear.sold.Contains(DawnSku(at,code)))return "此处已售罄";
        if(!order&&a.Core&&Gear.Carries(code))return "已经拥有这枚核心";
        int price=DawnPrice(a);
        if(Gear.cash<price)return "还差 "+(price-Gear.cash)+" C";
        if(!DawnGive(code))return "背包已满";
        Gear.cash-=price;Gear.paid+=price;
        DawnDelivered(code);
        Gear.sold.Add(MarketTicket(at,a));
        if(DawnDiscount(a)){Gear.mold=true;wh.port.procs++;wh.port.facts|=PortFact.Flipped;wh.port.impact+=10;}
        Play("CoinPay",.75f);
        if(storeOnly||a.Tool){_dawnIncoming=a.code;return "−"+price+" C    "+a.name+"已入背包";}
        int line=a.Universal?row:a.slot;
        bool fits=a.Core||Gear.Reason(line,a)=="";
        int dest=Gear.Spare(line);
        if(fits&&(a.Core||dest>=0))return "−"+price+" C    "+DawnEquip(code,dest,true);
        _dawnIncoming=a.code;
        return "−"+price+" C    "+a.name+"已入背包"+(fits?"  ·  本行已满":"");
    }
    string DawnUnlock(int row,int expected,int reserved){
        if(row<0||row>3||reserved!=0||Gear.open[row]!=expected||expected<1||expected>=4)return "孔位已变化";
        if(Chisels==0)return "需要刻印凿，可在行商处寻得";
        if(DawnBusy)return "招式结束后才能开孔";
        Gear.pack[Token("awl").code]--;Gear.open[row]++;
        Play("SocketStrike",.76f,1+.035f*expected);Ring(h.p,1.7f,gold,.38f);
        return DawnLines[row]+"已开第 "+(expected+1)+" 孔    ·    消耗刻印凿 ×1";
    }
    string DawnRemove(int pos,int code){
        if(pos>=16||Gear.socket[pos]!=code||code==0)return "槽位已更新";
        if(DawnBusy)return "等这一招结束后再卸下";
        if(!DawnGive(code))return "背包已满";
        Gear.socket[pos]=0;DawnRefit();Play("JadeFree",.54f);
        return Token(code).name+"已卸入背包";
    }
    string DawnThrow(int code,int fromSlot){
        var a=Token(code);
        if(a!=null&&a.Tool)return "锻具绑定本人，无法转交";
        if(a==null||a.Archived||a.price==0)return "起始核心随身保留";
        if(Market.stones.Count>=DawnGroundMax)return "地上物品太多，先拾取一件";
        if(fromSlot!=0){
            int at=fromSlot-1;
            if(at>=16||Gear.socket[at]!=code)return "槽位已更新";
            if(DawnBusy)return "等这一招结束后再卸下";
            Gear.socket[at]=0;DawnRefit();
        }else{
            if(Gear.pack[code]==0)return "物品已不在背包";
            Gear.pack[code]--;
        }
        // Fan out sideways first. A northward toss would disappear behind a tall hero.
        V facing=h.d.sqrMagnitude<.01f?Z:h.d.normalized;
        if(Abs(facing.x)<.61f)facing=(facing*.38f+(_inRoom&&_seat==0?X:-X)).normalized;
        // Keep the actual landing point out from under the cart awning, even if
        // the donor is standing inside it. The rim remains within pickup range.
        V pos=h.p;
        int booth=DawnNear();
        V cart=booth>=0?DawnSite(booth):V.zero;
        for(int k=0;k<27;k++){
            V next=DawnReach(h.p,h.p+Turn(facing,((k&1)==0?1:-1)*((k+1)/2)*40f)*(k<9?1.74f:k<18?2.75f:3.29f));
            if(!WildPickupClear(h.p,next)||Dist(h.p,next)<.72f)continue;
            V local=next-cart;
            if(booth>=0&&Abs(local.x)<2.22f&&local.z>-1.72f&&local.z<3.64f)continue;
            bool free=true;
            for(int id=0;id<TargetCount;id++){
                var ally=WorldDawn.WildPlayer(id);if(ally?.h==null)continue;
                V delta=next-ally.h.p;
                if(Abs(delta.x)<.98f&&delta.z>-.9f&&delta.z<2.56f){free=false;break;}
            }
            foreach(var s in Market.stones)if(Dist(s.at,next)<1.45f){free=false;break;}
            pos=next;if(free)break;
        }
        Market.stones.Add(new DawnStone{serial=++Market.nextStone,item=a.code,owner=(byte)(_inRoom?_seat:0),at=pos,from=h.p,born=Market.elapsed});
        Play("JadeToss",.59f);
        for(int j=0;j<TargetCount;j++){
            var ally=WorldDawn.WildPlayer(j);if(ally==null||ally==this)continue;
            ally.Tell(Titles[role]+"放下了「"+a.name+ (InCourt?"」   ·   靠近按 F":"」   ·   M 看位置    靠近按 F"),2,3.4f);
        }
        return "已放下「"+a.name+"」  ·  "+(_inRoom?"队友可拾取":"靠近按 F 拾取");
    }
    const float DawnArc=.44f;
    int _dawnPinned,_dawnIncoming;
    bool DawnReachable(DawnStone s)=>Market.elapsed>=s.born+DawnArc&&Dist(h.p,s.at)<=3.35f&&WildPickupClear(h.p,s.at);
    int DawnNearbyStones(){
        int n=0;foreach(var item in Market.stones)if(DawnReachable(item))n++;return n;
    }
    void DawnCycle(){
        var now=DawnNearest();
        if(now==null)return;
        int start=Market.stones.IndexOf(now);
        for(int j=1;j<Market.stones.Count;j++){
            var next=Market.stones[(start+j)%Market.stones.Count];
            if(!DawnReachable(next))continue;
            _dawnPinned=next.serial;Play("MarketTick",.58f,1.11f);return;
        }
    }
    DawnStone DawnNearest(){
        if(Gear==null||h==null||h.hp<=0)return null;
        float best=3.35f;DawnStone result=null;
        foreach(var s in Market.stones){
            if(Market.elapsed<s.born+DawnArc)continue;
            if(s.serial==_dawnPinned&&DawnReachable(s))return s;
            float d=Dist(h.p,s.at);
            if(d>best||!WildPickupClear(h.p,s.at))continue;
            best=d;result=s;
        }
        _dawnPinned=0;return result;
    }
    string DawnTake(int serial){
        var stone=Market.stones.Find(s=>s.serial==serial);
        if(stone==null||Market.elapsed+.001f<stone.born+DawnArc||Dist(h.p,stone.at)>3.35f||!WildPickupClear(h.p,stone.at))return "已被拾取或距离太远";
        if(!DawnGive(stone.item))return "背包已满";
        Market.stones.Remove(stone);DawnDelivered(stone.item);_dawnIncoming=stone.item;_dawnPinned=0;var item=Token(stone.item);
        PlayFrom("JadePick",stone.at,.76f,item.Universal?1.12f:.91f);
        Ring(stone.at,.84f,DawnTint(item),.3f);Spray(stone.at+Y*.4f,DawnTint(item),12,3);
        var donor=WorldDawn.WildPlayer(stone.owner);
        if(donor!=null&&donor!=this)donor.Tell(Titles[role]+"拾取了「"+item.name+"」",2,2.5f);
        return item.name+"已入背包   ·   按 P 装配";
    }
    string DawnBody(int index){
        if(wh.level/3<=wh.spent)return "每升至 3 的倍数级获得一次锻体";
        if(Array.IndexOf(DawnStats,index)<0||!CanGrow(stats[index])||!Grant(catalog.Length+index))return "该项已达上限";
        wh.spent++;Play("ForgeBody",.69f);Ring(h.p,1.45f,jade,.48f);
        return "锻体  ·  "+stats[index].name+StatGain(stats[index]);
    }
    string DawnWant(int code,int row){
        if(!_inRoom||row>=4)return "";
        if(code==0){Gear.wish=0;return "已取消求购";}
        var a=Token(code);
        if(a==null||a.Archived||a.Tool||a.price==0||a.hero>=0&&(a.hero!=role||a.slot!=row)||a.Core&&Gear.Carries(code))return "请选择自己需要的物品";
        Gear.wish=a.code;Gear.wishRow=(byte)row;
        if(Market.elapsed>=Gear.wishNext){
            Gear.wishNext=Market.elapsed+4;
            for(int j=0;j<TargetCount;j++){
                var ally=WorldDawn.WildPlayer(j);if(ally==null||ally==this)continue;
                ally.Tell("P"+(_seat+1)+" "+Titles[role]+"想要「"+a.name+"」   ·   商店点选队友查看",2,3.6f);
            }
        }
        Play("MarketTick",.4f,1.2f);
        return "队伍可见   ·   想要「"+a.name+"」   ·   收到后自动取消";
    }
    void DawnDelivered(int code){
        if(Gear.wish==code)Gear.wish=0;
    }
    void DawnAction(int cmd){
        var kit=Gear;
        if(kit==null||h.hp<=0||wh.source!=-1||MarketStamp((DawnOp)(cmd>>16&31))!=((cmd>>21)&511))return;
        int a=cmd&255,b=cmd>>8&255;
        kit.stamp++;
        string msg=(DawnOp)(cmd>>16&31) switch {
            DawnOp.Buy=>DawnBuy(a,b&3,b>>2),
            DawnOp.Store=>DawnBuy(a,b&3,b>>2,true),
            DawnOp.Unlock=>DawnUnlock(a,b&3,b>>2),
            DawnOp.Temper=>DawnTemper(a,b),
            DawnOp.Swap=>DawnSwap(a,b),
            DawnOp.Equip=>DawnEquip(a,b),
            DawnOp.Remove=>DawnRemove(a,b),
            DawnOp.Toss=>DawnThrow(a,b),
            DawnOp.Pick=>DawnTake(a|(b<<8)),
            DawnOp.Body=>DawnBody(a),
            DawnOp.Want=>DawnWant(a,b),
            _=>""
        };
        if(msg!="")Tell(msg,2,2.6f);
    }

    string DawnSwap(int source,int dest){
        if(source>=16||dest>=16||source==dest||Gear.socket[source]==0||
            source%4>=Gear.open[source/4]||dest%4>=Gear.open[dest/4])return "宝石孔已变化";
        if(DawnBusy)return "招式结束后才能移动";
        byte gem=Gear.socket[source];
        Gear.socket[source]=Gear.socket[dest];Gear.socket[dest]=gem;
        DawnRefit();Play("JadeSet",.6f);
        return Token(gem).name+(Gear.lit[dest]?"  ·  已生效":"  ·  占孔，暂未生效");
    }

}
