using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    const float StallWidth=1440,StallHeight=850;
    static Color StallIvory=>RelicText;
    static readonly XY[] TableMarks={new(609,336),new(913,303),new(1222,331),
        new(508,534),new(839,509),new(1168,529)};
    static XY MerchAt(int i)=>TableMarks[Clamp(i,0,ParcelCount-1)];
    bool ShopControl(string title,float x,float y,float w,float ht,bool on=false,bool ok=true,int px=19)
        =>RuneButton(title,x,y,w,ht,on,ok&&!StallPaying,px);
    void StallHeader(float x,float y){
        string title=InCourt?"铸庭行商":_dawnShop==0?"渡口行商":_dawnShop>=32?"守夜行商":"荒原行商";
        string site=InCourt?_courtMarket.practice?CourtName:"第 "+_courtMarket.next+" 波前":_dawnShop<32?Isles[_dawnShop].name:"钟声余烬";
        string time=InCourt?_courtMarket.practice?"本次练习内限购":"下一波换货":_dawnDrill?"抵达下站换货":wild.phase==4?"最后一批":wild.phase>=2?"入夜收摊":"夜尽换货";
        if(!InCourt&&StallTeam&&!_dawnDrill)time+="  "+WTime(wild.left);
        Fade(x,y,1440,133,A(Color.black,.86f),A(Color.black,0),true);
        ForgeImage("crest",x+27,y+11,65,70);
        ForgeText(title,x+100,y+8,230,67,38,RelicText,1,5);
        RuneLine(x+12,y+79,382,RelicBrass,.68f);
        ForgeText(site+"    /    "+time,x+42,y+82,363,36,18,RelicBrass,1,1);
        int left=0;foreach(var it in _stockView)if(!StallSold(it))left++;
        RelicSprite(7,x+969,y+18,48,46,1,true);
        ForgeText(Gear.cash+" C",x+1028,y+14,125,56,29,RelicLight,1,.3f);
        if(ShopControl("P   背包",x+1160,y+23,113,43)){StallPack();return;}
        if(RuneButton("离开  Esc",x+1284,y+23,121,43,false,_stallOrder?.pending!=true)){
            wildPage=0;_dawnShop=-1;return;
        }
        string label=left>0?"本批还剩 "+left+" 种":"本批已售尽";
        if(StallTeam){
            int count=0;
            for(int seat=0;seat<3;seat++){
                var c=WorldDawn.WildPlayer(seat);if(c?.Gear==null)continue;
                var wish=Token(c.Gear.wish);
                bool own=c==this;
                string word=(own?"自用":"代购 P"+(seat+1))+"  "+(wish==null?Titles[c.role]:"求 "+wish.name);
                if(ShopControl(word,x+409+count*180,y+27,173,43,c==DawnSubject,true,16)){
                    _dawnNewsEnd=0;StallChangeBuyer(c,seat);
                }
                count++;
            }
            ForgeText("代购占用同一货位，买后从背包放到地上",x+390,y+78,576,38,17,RelicText);
        }
        ForgeText(label,x+1069,y+78,331,34,18,RelicText,2);
    }
    void StallKeeper(float x,float y){
        float time=StallClock;
        var lantern=new XY(x+123,y+224);
        WBegin();
        WGlow(lantern,89,A(Ink(0xe68744),.13f+.025f*Sin(10*time)));
        WGlow(new XY(x+395,y+281),32,A(RelicFire,.24f+.06f*Sin(3*time)));
        EmberFlecks(lantern+new XY(5,37),48,166,time,RelicFire,12);
        GL.End();
        var bill=_stallOrder;
        bool active=bill!=null&&(bill.pending||time-bill.at<2.95f);
        bool news=Time.unscaledTime<_dawnNewsEnd;
        string voice=news?_dawnNews:active?(bill.pending?"清点货款中…":bill.receipt+"   −"+bill.price+" C"):
            DawnSubject!=this?"你来付钱，货由你带走。":
            _dawnShop==33?"钟声再响，就没下次了。":
            StockTier(_dawnShop)==0?"雾里来的货，只摆这一回。":"天亮以前，还能再走一程。";
        Fade(x+6,y+466,362,72,A(Color.black,0),A(Color.black,.8f),true);
        Box(x+6,y+538,362,66,A(Color.black,.8f));
        Fade(x+6,y+604,362,58,A(Color.black,.8f),A(Color.black,0),true);
        ForgeText(voice,x+30,y+511,318,86,active||news?20:21,active?RelicLight:RelicText,0,1,true);
        RuneLine(x+42,y+601,289,RelicBrass);
        ForgeText(active&&bill.item.Tool?"按 P 选择使用位置":"悬停查看   ·   点选后付款",x+24,y+608,325,34,17,RelicAsh);
    }
    void StallGoods(float x,float y){
        int over=-1;
        for(int i=0;i<ParcelCount;i++){
            XY p=MerchAt(i);
            if(Hot(x+p.x-121,y+p.y-76,242,i<3?196:203)){over=i;break;}
        }
        if(StallPaying)over=-1;
        if(over>=0){
            var a=_stockView[over];
            _stallHover=a;
            if(over!=_stallLastHover&&!StallSold(a)&&StallClock>_lastInspectCue+.105f){
                MixCue("MarketTick",.18f,1.02f+.034f*over,0,false);_lastInspectCue=StallClock;
            }
            if(Tap(true)){
                _stallOrder=null;_dawnNewsEnd=0;StallSelect(a);
                MixCue("RelicInspect",.38f,a.Tool?.76f:a.rank>=2?1.05f:.92f,0,false);
            }
        }
        _stallLastHover=over;
        for(int i=0;i<ParcelCount;i++){
            XY p=MerchAt(i)+new XY(x,y);
            var a=_stockView[i];
            bool hot=over==i,chosen=a.code==_dawnSelected,sold=StallSold(a),owned=StallOwns(a);
            float stage=_auditWorld&&_stallAuditTime<0?1:Clamp01((StallClock-_stallEntered-.044f*i)/.33f);
            float alpha=SmoothStep(0,1,stage),scale=i>=3?1.07f:.99f;
            var tint=RelicTint(a);
            if(!sold){
                float r=(a.Core?116:a.Tool?137:125)*scale;
                var lead=new XY(p.x,p.y+13);
                WBegin();WGlow(lead,132*scale,A(Color.black,.88f),38);
                WGlow(p,113*scale,A(tint,alpha*((hot||chosen)?.31f:.11f)),30);
                if(a.rank>=2)EmberFlecks(p+XY.up*35,107,129,StallClock+i*.32f,tint,7+3*a.rank);
                GL.End();
                if(!a.Tool&&!a.Core)RelicSprite(8,p.x-62*scale,p.y-18*scale,124*scale,87*scale,.94f,true);
                float shift=9*(1-alpha)-(hot?7:chosen?3:0);
                if(chosen)shift-=5*Sin(Clamp01((StallClock-_stallSelectAt)/.28f)*PI);
                RelicItem(a,p.x-r/2,p.y-r*.58f+shift,r,alpha,true);
                if(chosen||hot){
                    WBegin();
                    for(int k=0;k<2;k++){
                        XY v=p+XY.right*(k==0?-90:90)*scale;
                        WStar(v,4,7,chosen?RelicLight:RelicAsh);
                        WGlow(v,15,A(RelicFire,.25f),12);
                    }
                    GL.End();
                }
            }else{
                RelicSprite(8,p.x-56,p.y-18,112,82,.72f,true);
                ForgeText("售 罄",p.x-85,p.y-45,170,49,22,RelicAsh);
            }
            float ty=p.y+55*scale;
            Fade(p.x-137,ty-4,137,38,A(Color.black,0),A(Color.black,.9f));
            Fade(p.x,ty-4,137,38,A(Color.black,.9f),A(Color.black,0));
            ForgeText(a.name,p.x-131,ty-6,262,41,23,sold?RelicSteel:chosen||hot?RelicLight:tint,0,1.3f);
            if(chosen||hot)RuneLine(p.x-112,ty+31,224,RelicBrass);
            if(!sold){
                bool wanted=DawnSubject.Gear.wish==a.code;
                bool goal=DawnDesired(a);
                if(goal){
                    var mark=new XY(p.x-85*scale,p.y-55*scale);
                    WBegin();WGlow(mark,24,A(RelicFire,.42f),18);WStar(mark,7,12,RelicLight);GL.End();
                }
                string info=owned?"已持有":(wanted?"求购   ":goal?"目标   ":"")+DawnPrice(a)+" C";
                bool multiple=UnitsOffered(_dawnShop,a)>1;
                if(multiple)info=owned?"凿子已足":"单枚 "+DawnPrice(a)+" C   余 "+UnitsLeft(_dawnShop,a);
                var tone=Gear.cash<DawnPrice(a)&&!owned?RelicRed:RelicLight;
                float len=multiple?189:wanted||goal?142:102;
                Box(p.x-len*.5f,ty+36,len,29,A(RelicInk,.82f));
                Box(p.x-len*.5f+5,ty+64,len-10,1,A(RelicBrass,.57f));
                ForgeText(info,p.x-len*.5f+1,ty+33,len-2,33,19,tone,0,.95f);
            }
        }
    }
    string StallFit(DawnItem a,int row,out Color inkColor){
        inkColor=RelicBrass;
        if(StallSold(a))return "这一批已售出。到下一处行商看看。";
        if(a.Tool){
            if(DawnSubject!=this)return "锻具随身绑定，请切回自用购买。";
            if(a.id=="awl")return FullBoard?"四行宝石孔已全部开启。":EnoughChisels?"随身的刻印凿足以开满剩余孔位。":"背包已有 "+Chisels+" 枚    ·    按 P 选「开孔」使用，开孔无需再付钱";
            return "背包已有 "+Embers+" 柄    ·    按 P 选已镶嵌的通用宝石，确认后淬炼";
        }
        if(DawnSubject!=this)return DawnPartnerNote(a,row,DawnSubject);
        if(StallOwns(a))return Gear.Row(row)==a?"已装备该核心":"背包已有该核心，按 P 即可换上。";
        if(DawnLocked)return "招式尚未结束，买入后先放背包。";
        if(a.Core){
            int grey=0;
            for(int j=row*4;j<row*4+Gear.open[row];j++){
                var g=Token(Gear.socket[j]);if(g!=null&&!a.Allows(g))grey++;
            }
            return "替换「"+Gear.Row(row).name+"」，原核心退回背包"+(grey>0?"，"+grey+" 颗宝石会暂时变灰":"");
        }
        string reason=Gear.Reason(row,a);
        if(reason!=""){inkColor=RelicRed;return "暂存背包    ·    "+reason;}
        if(Gear.Spare(row)<0)return "「"+Gear.Row(row).name+"」已满，买后可替换宝石或用刻印凿开孔";
        inkColor=RelicBlue;
        return "可装入「"+Gear.Row(row).name+"」第 "+(Gear.Spare(row)%4+1)+" 孔";
    }
    void StallCounter(float x,float y){
        var a=_stallHover??Token(_dawnSelected);
        if(a==null)return;
        bool preview=a.code!=_dawnSelected,own=DawnSubject==this;
        int row=preview?SuggestedLine(a):_dawnRow;
        var color=RelicTint(a);
        Etch(x,y,1380,168,RelicBrass,.96f);
        RelicItem(a,x+21,y+19,97,1,true);
        ForgeText(ItemCat(a),x+5,y+117,132,38,17,color);
        ForgeText(a.name,x+151,y+10,181,45,29,RelicText,1,1);
        string stat=a.kind==2?DawnLines[row]+"    /    仅对「"+Token(a.parent).name+"」生效":a.tag;
        ForgeText(stat,x+334,y+10,a.Universal?214:682,48,20,color,1,.3f);
        if(a.Universal){
            for(int i=0;i<4;i++){
                bool fits=DawnSubject.Gear.Reason(i,a)=="";
                float ox=x+562+114*i;
                if(!preview&&ShopControl((fits?"":"× ")+DawnLines[i],ox,y+14,105,40,i==row,true,17)){
                    _dawnRow=row=i;
                }
            }
            if(preview)ForgeText("选中后选择装配位置",x+616,y+10,388,44,17,RelicAsh,2);
        }
        ForgeText(a.desc,x+151,y+55,870,60,20,RelicText,1,.6f,true);
        Box(x+151,y+117,869,1,A(RelicLine,.68f));
        string fit=StallFit(a,row,out var inkColor);
        ForgeText(fit,x+151,y+120,869,41,18,inkColor,1,.65f);
        Box(x+1037,y+14,1,140,RelicLine);
        int price=DawnPrice(a);
        bool sold=StallSold(a),have=StallOwns(a),direct=StallDirect(a,row);
        bool bound=a.Tool&&!own,approved=!sold&&!have&&!bound&&Gear.cash>=price;
        if(preview){
            ForgeText(sold?"本批已售罄":price+" C",x+1055,y+21,303,54,28,RelicBrass);
            ForgeText("点击货品选中",x+1055,y+81,303,48,19,RelicAsh);return;
        }
        float bx=x+1056;
        bool wish=StallTeam&&own&&!a.Tool&&!have;
        bool stash=approved&&direct;
        if(wish||stash){
            bool wanted=Gear.wish==a.code;float len=wish&&stash?142:304;
            if(wish&&ShopControl(wanted?"取消求购":"队内求购",bx,y+13,len,41,wanted,true,17)){
                _stallOrder=null;_dawnStamp=Gear.stamp;DawnClick(DawnOp.Want,wanted?0:a.code,row);
            }
            if(stash&&ShopControl("只放背包",bx+(wish?162:0),y+13,len,41,false,true,17))StallPay(a,row,true);
        }else ForgeText(UnitsOffered(_dawnShop,a)>1&&!sold?"本人绑定    ·    余 "+UnitsLeft(_dawnShop,a)+" 枚，逐枚购买":a.Tool?"锻具只能本人使用":own?"每个货位限购一次":"代购给 "+Titles[DawnSubject.role],bx,y+12,304,42,17,RelicAsh);
        string button=sold?"本批已售罄":have?a.Tool?FullBoard?"孔位已满":"刻印凿已足":"已持有该核心":bound?"不可代购":Gear.cash<price?"还差 "+(price-Gear.cash)+" C":
            (own?direct?"购买并装上":"买入背包":"代购入背包")+"    "+price+" C";
        if(_stallOrder?.pending==true)button="清点货款中…";
        if(ShopControl(button,bx,y+66,304,54,approved,approved,22))StallPay(a,row,!direct);
        string remaining=sold||have||bound?"P   查看背包":(DawnDiscount(a)?"优惠 10 C   ·   ":"")+
            (Gear.cash>=price?"买后余 "+(Gear.cash-price)+" C":"售价 "+price+" C");
        ForgeText(remaining,bx,y+122,304,38,17,RelicAsh);
    }
    static XY StallFlight(XY from,XY to,float t,float lift)=>XY.Lerp(from,to,t*t*(3-2*t))-XY.up*(4*t*(1-t)*lift);
    void StallExchange(float x,float y){
        var bill=_stallOrder;if(bill==null||bill.pending)return;
        var a=bill.item;
        float dt=StallClock-bill.at;
        if(dt>=.61f)StallArrive(bill);
        if(dt>1.15f)return;
        XY origin=new XY(x,y),till=origin+new XY(1001,45),hand=origin+new XY(395,284);
        for(int j=0;j<4;j++){
            float step=(dt-.045f*j)/.36f;
            if(step<=0||step>1)continue;
            XY p=StallFlight(till,hand,step,3+9*(j%3));
            WBegin();WGlow(p,27,A(RelicFire,.43f));GL.End();
            RelicSprite(7,p.x-14,p.y-15,28,30);
        }
        float travel=Clamp01((dt-.15f)/.48f);
        Color tint=RelicTint(a);
        XY source=origin+bill.origin,dest=origin+new XY(1217,46);
        WBegin();
        float bloom=1-Clamp01(dt/.54f);
        WArc(source,49+(1-bloom)*36,1+bloom*2,A(RelicBrass,bloom));
        WGlow(source,106,A(tint,.59f*bloom));
        if(travel>0&&travel<1)for(int k=0;k<18;k++){
            float t=Max(0,travel-k*.0077f);
            WGlow(StallFlight(source,dest,t,56),13-k*.55f,A(tint,.39f-k*.021f),12);
        }
        if(travel>=1){
            float pulse=Clamp01((dt-.61f)/.47f);
            WArc(dest,15+pulse*41,1.5f,A(RelicLight,1-pulse));
            WGlow(dest,75,A(tint,.67f*(1-pulse)));
        }
        GL.End();
        if(travel<1){
            XY pos=StallFlight(source,dest,travel,56);
            float size=Lerp(124,32,travel);
            RelicItem(a,pos.x-size/2,pos.y-size/2,size,1,true);
        }
        WOneLine("−"+bill.price+" C",till.x+14,till.y+15+37*dt,93,36,21,A(RelicLight,Clamp01((.85f-dt)*4)),0,true);
    }
    void StallPanel(){
        if(!_stallBackdrop)_stallBackdrop=Resources.Load<Texture2D>("DawnStall");
        float x=cx-StallWidth*.5f,y=cy-StallHeight*.5f;
        if(DawnNear()!=_dawnShop){wildPage=0;_dawnShop=-1;return;}
        if(_stallEpoch!=StockPeriod){
            StallEnter();DawnSay("行商换货了，重新看看这批。");
            click=false;
        }
        if(_stockView==null||_stallForHero!=DawnSubject.role)StallStock();
        if(_auditWorld&&_stallAuditPointer.HasValue)mp=_stallAuditPointer.Value+new XY(x,y);
        bool waiting=_stallOrder?.pending==true;
        StallAcknowledge();
        if(Gear.stamp!=_dawnStamp){
            _dawnStamp=Gear.stamp;
            if(!waiting&&noticeT>0&&StallTeam&&_stallOrder==null)DawnSay(notice);
        }
        _stallHover=null;
        Box(0,0,W,H,A(Ink(0x030507),.92f));
        if(_stallBackdrop)RectTex(x,y,StallWidth,StallHeight,Color.white,_stallBackdrop,0,0,1,1);
        Fade(x,y+627,1440,222,A(Color.black,0),A(Color.black,.94f),true);
        Frame(x,y,1440,850,A(RelicLine,.85f));
        StallHeader(x,y);if(!AtStall)return;
        StallKeeper(x,y);
        StallGoods(x,y);
        StallCounter(x+30,y+668);
        StallExchange(x,y);
        if(_auditWorld&&_stallAuditPointer.HasValue)StallProofCursor();
        float appear=Clamp01((StallClock-_stallEntered)/.22f);
        if(appear<1&&!_auditWorld)Box(x,y,StallWidth,StallHeight,A(RelicInk,.43f*(1-appear)));
    }
}
