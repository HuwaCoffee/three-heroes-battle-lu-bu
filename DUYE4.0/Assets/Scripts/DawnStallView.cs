using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    static readonly Color
        StallGold=Ink(0xffd78c), StallIvory=Ink(0xfff1cd), StallTea=Ink(0xd8bc91),
        StallCopper=Ink(0xae773d), StallOak=Ink(0x321e15), StallHusk=Ink(0x1a100d),
        StallJade=Ink(0x80e5ca), StallCinnabar=Ink(0xff9672);
    static readonly string[] StallFilters={"全摊","普攻","技能","大招","冲刺"};
    const float StallWidth=1440,StallHeight=850;

    // Bevelled lacquer signs and paper price slips, in the same coordinate
    // space as the game's input hit areas, including narrow 4:3 viewports.
    void StallBoard(float x,float y,float w,float ht,Color top,Color bottom,Color border,float cut=6){
        WBegin();
        void Fill(float dx,float dy,float width,float height,float k,Color a,Color b){
            XY p=new XY(dx,dy),u=XY.right*width,v=XY.up*height,s=XY.right*k,t=XY.up*k;
            WVertex(p+s,a);WVertex(p+u-s,a);WVertex(p+u+v-s,b);WVertex(p+v+s,b);
            WVertex(p+s,a);WVertex(p+t,a);WVertex(p+v-t,b);WVertex(p+v+s,b);
            WVertex(p+u-s,a);WVertex(p+u+t,a);WVertex(p+u+v-t,b);WVertex(p+u+v-s,b);
        }
        Fill(x-1,y+2,w+2,ht+2,cut,A(Color.black,.56f),A(Color.black,.69f));
        Fill(x,y,w,ht,cut,border,border);
        Fill(x+1.3f,y+1.3f,w-2.6f,ht-2.6f,cut-.7f,top,bottom);
        WEdge(new XY(x+cut+3,y+2),new XY(x+w-cut-3,y+2),1,A(StallIvory,.25f));
        GL.End();
    }
    bool StallButton(string label,float x,float y,float w,float ht,bool lit=false,bool enabled=true,int px=19,bool always=false){
        enabled&=always||!StallPaying;
        bool hover=enabled&&Hot(x,y,w,ht);
        bool goldFace=lit&&enabled;
        StallBoard(x,y,w,ht,
            goldFace?(hover?Ink(0xffefba):Ink(0xffd789)):hover?Ink(0x68452b):enabled?Ink(0x3c291d):Ink(0x292220),
            goldFace?(hover?Ink(0xf5c37a):Ink(0xdf9f4d)):enabled?Ink(0x23140f):Ink(0x181411),
            goldFace?StallIvory:hover?StallGold:enabled?StallCopper:Ink(0x624a35));
        Color ink=goldFace?Ink(0x2e1708):hover?StallIvory:enabled?StallGold:Ink(0xb8a28a);
        WOneLine(label,x+5,y-.6f,w-10,ht,px,ink,0,goldFace||hover);
        return Tap(hover);
    }
    void StallGlint(XY center,float width,Color color){
        WGlow(center,width*1.85f,A(color,color.a*.68f),16);
        WStar(center,width*.15f,width,color);
        WStar(center,width*.86f,width*.16f,color);
    }
    void StallDecor(float x,float y){
        float t=StallClock;
        WBegin();
        var amber=new XY(x+73,y+178);
        WGlow(amber,108,A(Ink(0xffb32f),.11f+.034f*Sin(t*3.2f)),32);
        XY hand=new XY(x+370,y+345);
        WGlow(hand,55,A(StallJade,.18f+.08f*Sin(t*3)),26);
        StallGlint(hand+new XY(4,-9),6+4*Sin(t*2.7f),A(StallIvory,.89f));
        for(int i=0;i<22;i++){
            float u=Repeat((.09f+.018f*(i%4))*t+.173f*i,1);
            XY p=new XY(x+16+Repeat(i*93.71f,448)+5*Sin(i+t+u*3),y+655-u*555);
            float a=.38f*Sin(u*PI);
            WGlow(p,4,A(StallGold,a),8);WStar(p,.86f,1.53f,A(StallIvory,1.4f*a));
        }
        GL.End();
    }
    void StallHeader(float x,float y){
        string title=InCourt?"铸庭行商":_dawnShop==0?"渡口行商":_dawnShop>=32?"守夜行商":"行脚商人";
        float sx=x+143,sy=y+19;
        WBegin();
        for(int i=0;i<2;i++){
            XY p=new XY(sx+28+i*228,sy+12);
            WEdge(p-XY.up*31,p,5,StallHusk);WEdge(p-XY.up*31,p,2,StallCopper);
        }
        GL.End();
        StallBoard(sx,sy,284,78,Ink(0x44301e),Ink(0x20140d),StallCopper,10);
        Frame(sx+6,sy+6,272,66,A(StallCopper,.53f),1);
        ForgeText(title,sx+23,sy-2,244,79,37,StallIvory,0,6);
        WBegin();
        for(int i=0;i<2;i++){
            XY p=new XY(sx+25+i*234,sy+39);
            WStar(p,7,11,StallCopper);WStar(p,4,7,StallGold);
        }
        GL.End();
        StallBoard(x+499,y+23,501,56,Ink(0x36251b),Ink(0x19100c),StallCopper);
        for(int i=0;i<5;i++){
            float bx=x+506+i*98;bool active=i==_stallFilter+1&&!_stallPunch;
            bool hot=!StallPaying&&Hot(bx,y+25,96,52);
            if(active)StallBoard(bx,y+29,96,44,Ink(0x925924),Ink(0x58300e),StallGold,5);
            else if(i>0&&i!=_stallFilter+2)Box(bx,y+37,1,28,A(StallCopper,.39f));
            WOneLine(StallFilters[i],bx,y+23,96,54,21,active||hot?StallIvory:StallTea,0,active);
            if(Tap(hot)){StallStock(i-1);Play("MarketTick",.35f);}
        }
        if(StallButton("开孔",x+1012,y+23,98,56,_stallPunch,DawnSubject==this,21)){
            _stallPunch=!_stallPunch;
            if(_stallPunch&&Gear.open[_dawnRow]>=4)
                for(int k=0;k<4;k++)if(Gear.open[k]<4){_dawnRow=k;break;}
            Play("MarketTick",.37f);
        }
        StallBoard(x+1122,y+23,153,56,Ink(0x382719),StallHusk,StallCopper);
        DawnIcon(151,x+1132,y+32,37);
        int value=Gear.cash;
        var buy=_stallOrder;
        if(buy!=null&&!buy.pending)value+=RoundToInt(buy.price*(1-SmoothStep(0,1,(StallClock-buy.at)/.37f)));
        WOneLine(value+" C",x+1173,y+22,90,56,24,StallGold,0,true);
        if(StallButton("离开  Esc",x+1287,y+23,129,56,false,true,18,true)){
            wildPage=0;_dawnShop=-1;return;
        }
    }

    void StallShelfLabel(float x,float baseY,int shelf,int page,int pages){
        float top=baseY-128;
        Color tint=shelf==2?StallJade:StallGold;
        string names=shelf==1&&_stallFamilies.Count>0?_stallFamilies[_stallFamily].name:"";
        StallBoard(x+6,top+4,106,115,Ink(0x422b1b),Ink(0x1b130e),Ink(0xa5733d));
        if(pages<2){
            WBegin();
            for(int j=-1;j<=1;j+=2){
                XY p=new XY(x+59,top+62+j*34);
                WEdge(p-XY.right*31,p+XY.right*31,1,A(StallCopper,.47f));
                WStar(p,7,4,StallCopper);WStar(p,3,2,StallGold);
            }
            GL.End();
        }
        ForgeText(DawnShelves[shelf],x+7,top+(names!=""?6:pages>1?13:31),104,43,24,tint,0,2);
        if(names!="")WOneLine(names,x+10,top+44,98,29,16,DawnTint(_stallFamilies[_stallFamily]),0,true);
        if(pages>1){
            for(int side=-1;side<=1;side+=2){
                XY arrow=new XY(x+59+side*35,top+93);
                bool over=!StallPaying&&Hot(arrow.x-19,arrow.y-22,38,45);
                StallBoard(arrow.x-15,arrow.y-18,30,36,over?Ink(0x734325):Ink(0x4a2b14),StallHusk,over?StallGold:StallCopper,4);
                WBegin();
                for(int j=-1;j<=1;j+=2)WEdge(arrow+new XY(-side*3,j*7),arrow+new XY(side*4,0),2.5f,over?StallIvory:StallGold);
                GL.End();
                if(Tap(over))StallFlip(shelf,side,pages);
            }
            WOneLine((page+1)+"/"+pages,x+39,top+77,40,35,15,StallIvory);
        }else if(names!=""){
            WBegin();WStar(new XY(x+59,top+93),5,7,StallCopper);GL.End();
        }
    }
    void StallTicket(float center,float baseY,DawnItem a,bool on,bool hot,bool sold,bool have){
        int price=DawnPrice(a);
        bool outOfStock=sold||have;
        float x=center-45,y=baseY-4;
        bool afford=Gear.cash>=price;
        Color face=outOfStock?Ink(0x564638):on||hot?Ink(0xffe3a6):afford?Ink(0xe1bf88):Ink(0xe5a382);
        Color edge=outOfStock?Ink(0x997655):hot||on?StallIvory:Ink(0x9c6c36);
        Color ink=outOfStock?Ink(0xf0d9ad):afford?Ink(0x2c1607):Ink(0x480906);
        WBegin();
        for(int j=-1;j<=1;j+=2){
            XY p=new XY(center+j*29,y+4);
            WEdge(p-XY.up*11,p,2.7f,StallHusk);
            WEdge(p-XY.up*10,p,1,StallCopper);
        }
        GL.End();
        StallBoard(x,y,90,31,face,outOfStock?StallOak:Color.Lerp(face,StallCopper,.28f),edge,4);
        WBegin();
        for(int j=-1;j<=1;j+=2){
            XY hole=new XY(center+j*38,y+6);
            WStar(hole,1.8f,2,StallOak);
            WEdge(hole-XY.up*10,hole,1.4f,StallCopper);
        }
        GL.End();
        if(outOfStock)WOneLine(sold?"售罄":"已持有",x+3,y-2,84,33,17,ink,0,true);
        else{
            DawnIcon(151,x+10,y+5,21);
            WOneLine(price+" C",x+31,y-2,53,33,17,ink,0,true);
        }
    }
    void StallOffer(float x,float y,float center,float baseY,float width,DawnItem a,int idx){
        bool sold=StallSold(a),have=StallOwns(a);
        bool hot=!StallPaying&&Hot(x+center-width*.5f+2,y+baseY-136,width-4,166);
        if(hot){
            _stallHover=a;
            if(Tap(true)){StallSelect(a);Play("MarketTick",.43f,1+.038f*(idx%4));}
        }
        bool current=!_stallPunch&&_dawnSelected==a.code;
        if(current)_stallSelection=new XY(center,baseY-79);
        float delta=StallClock-_stallSelectAt;
        float bob=hot?5:current?2.3f+Sin(StallClock*3)*1.9f:0;
        if(current&&delta<.28f)bob+=4*Sin(delta/.28f*PI);
        float mid=x+center,feet=y+baseY,sz=(a.Core?90:82)+(hot?5:0);
        var p=new XY(mid,feet-80-bob);
        Color accent=DawnTint(a);
        bool dim=sold||have;
        WBegin();
        WGlow(p,hot||current?84:63,A(accent,dim?.07f:hot?.43f:current?.35f:.17f),28);
        XY tray=new XY(mid,feet-31);
        WStar(tray,55,6,A(Color.black,.71f));
        WStar(tray,40,1.6f,A(current?StallGold:accent,dim?.18f:.72f));
        if(current||hot){
            Color frame=current?StallGold:StallTea;
            WArc(p,sz*.54f,1.35f,A(frame,.68f),0,2*PI,36);
            for(int j=-1;j<=1;j+=2){
                WStar(p+XY.right*(j*sz*.56f),5,7,frame);
                WStar(p+XY.up*(j*sz*.54f),4,5.5f,frame);
            }
        }
        GL.End();
        DawnIcon(a.icon,p.x-sz*.5f,p.y-sz*.5f,sz,dim?.42f:1);
        if(DawnSubject.Gear.wish==a.code||DawnDesired(a)||current&&!dim||hot){
            WBegin();
            if(current&&!dim||hot)StallGlint(p+new XY(sz*.34f,-sz*.32f),6+3*Cos(StallClock*3.5f),StallIvory);
            if(DawnSubject.Gear.wish==a.code||DawnDesired(a)){
                XY badge=p-new XY(sz*.44f,sz*.37f);
                WStar(badge,11,13,StallHusk);WStar(badge,8,10,DawnSubject.Gear.wish==a.code?StallJade:StallGold);
            }
            GL.End();
        }
        WOneLine(a.name,mid-width*.5f+2,feet-34,width-4,29,19,dim?StallTea:current||hot?StallGold:StallIvory,0,current||hot);
        StallTicket(mid,feet,a,current,hot,sold,have);
    }
    void StallShelf(float x,float y,int line){
        float baseY=line==0?246:line==1?418:612;
        var goods=line==0?_stallCores:line==1?_stallExtras:_stallCommon;
        int page=line==0?_stallCorePage:line==1?_stallFamily:_stallCommonPage;
        int size=line==0?StallCoreCount:StallCommonCount;
        int pages=line==1?_stallFamilies.Count:(goods.Count+size-1)/size;
        StallShelfLabel(x+498,y+baseY,line,page,pages);
        int from=line==1?0:page*size,n=Min(size,goods.Count-from);
        if(n<=0){
            string lane=_stallFilter>=0?DawnLines[_stallFilter]:"";
            string note=line==0?(InCourt?"第一波后到货":"南望塔或工坊有售")+"   ·   这里暂缺"+lane+"核心":
                "本摊暂无"+lane+"专属宝石，可以看看通用一栏";
            if(_stallFilter>=0&&line==0){
                var equipped=DawnSubject.Gear.Row(_stallFilter);
                DawnIcon(equipped.icon,x+701,y+baseY-111,88,.87f);
                WOneLine("已装备「"+equipped.name+"」",x+817,y+baseY-113,550,46,22,StallIvory,1,true);
                WOneLine(note,x+817,y+baseY-65,550,36,18,StallTea,1);
            }else WOneLine(note,x+635,y+baseY-101,753,63,21,StallTea);
            return;
        }
        float width=Min(221,782f/n);
        for(int i=0;i<n;i++)StallOffer(x,y,1014+(i-(n-1)*.5f)*width,baseY,width,goods[from+i],i);
    }

    void StallKeeper(float x,float y){
        float top=y+516;
        Fade(x+16,top-24,461,56,A(StallHusk,0),A(StallHusk,.85f),true);
        Box(x+16,top+32,461,62,A(StallHusk,.85f));
        Fade(x+16,top+94,461,48,A(StallHusk,.85f),A(StallHusk,0),true);
        var buyer=DawnSubject;
        var bill=_stallOrder;
        bool confirm=bill!=null&&(bill.pending||StallClock-bill.at<2.75f);
        bool note=Time.unscaledTime<_dawnNewsEnd;
        string words=note?_dawnNews:confirm?(bill.pending?"正在核对货款…":bill.receipt+"    −"+bill.price+" C"):
            buyer!=this?"代购先放进你的背包，再放到地上给队友。":
            _stallPunch?"开孔只收本人的钱，换招也会保留。":
            _dawnShop==0?"看中的再买，余钱可以带到下一站。":"每样货限买一件，挑好再付钱。";
        WOneLine(words,x+27,top+3,440,44,19,confirm||note?StallJade:StallIvory,0,confirm);
        if(StallTeam){
            int n=0;
            for(int id=0;id<3;id++){
                var mate=WorldDawn.WildPlayer(id);if(mate?.Gear==null)continue;
                var wish=Token(mate.Gear.wish);
                string label=wish!=null?"P"+(id+1)+" 求"+wish.name:(mate==this?"自己":"P"+(id+1))+" · "+Titles[mate.role];
                if(StallButton(label,x+26+147*n++,top+49,142,44,buyer==mate,true,16)){
                    _dawnNewsEnd=0;StallChangeBuyer(mate,id);
                }
            }
        }else{
            WOneLine("悬停看详情，点选商品后付款",x+36,top+48,421,37,18,StallTea);
        }
        string hint=StallTeam&&!_dawnDrill?(InCourt?"联机中  ·  整备结束前离开":"联机中  ·  "+WTime(wild.left)+"  时间继续"):
            _dawnDrill?"求购后，队友会把货放到地上":InCourt?"按 F 或 Esc 返回铸庭":"按 F 或 Esc 离开";
        WOneLine(hint,x+21,top+102,452,29,16,StallTea);
        if(StallButton("P    我的配装",x+66,y+766,191,52,false,true,19,true))StallPack();
    }
    // Details always identify the previewed object. On leaving a shelf we return
    // to the latched selection. A hover is never accepted as an order.
    string StallFit(DawnItem a,int row,out Color tint){
        tint=StallJade;
        if(DawnSubject!=this){
            tint=StallGold;return DawnPartnerNote(a,row,DawnSubject);
        }
        if(StallSold(a))return "本店已售罄。下一位行商会另备一份。";
        if(StallOwns(a))return Gear.Row(row)==a?"正在使用此核心":"已在背包，按 P 可以换上。";
        if(DawnLocked){tint=StallGold;return "招式尚未结束，买入后先放背包。";}
        if(a.Core){
            int grey=0;
            for(int j=row*4;j<row*4+Gear.open[row];j++){
                var g=Token(Gear.socket[j]);
                if(g!=null&&(g.Universal?!a.valid.Contains(g.id):g.parent!=a.id))grey++;
            }
            string fit="替换「"+Gear.Row(row).name+"」，原核心退回背包";
            if(grey>0){tint=StallGold;fit+="，"+grey+" 颗宝石暂不生效";}
            return fit;
        }
        string reason=Gear.Reason(row,a);
        if(reason!=""){
            tint=StallGold;
            if(!a.Universal&&a.parent!=Gear.Row(row).id)
                return "当前是「"+Gear.Row(row).name+"」，先存入背包，换招后再装。";
            return "先收入背包   ·   "+reason;
        }
        int next=Gear.Spare(row);
        if(next<0){tint=StallGold;return "「"+Gear.Row(row).name+"」暂无空孔，先收入背包。";}
        return "可直接装入「"+Gear.Row(row).name+"」第 "+(next%4+1)+" 孔";
    }
    void StallRows(float x,float y,bool punch=false){
        for(int i=0;i<4;i++){
            var kit=DawnSubject.Gear;
            string label=punch?DawnLines[i]+"  "+kit.open[i]+"/4":DawnLines[i];
            if(StallButton(label,x+i*(punch?136:81),y,punch?126:74,punch?44:33,i==_dawnRow,true,punch?19:16)){
                _dawnRow=i;Play("MarketTick",.36f);
            }
        }
    }
    void StallPunchPanel(float x,float y){
        int row=_dawnRow,n=Gear.open[row],price=n>=4?0:DB.slots[n-1];
        bool enough=Gear.cash>=price;
        DawnIcon(152,x+20,y+34,87);
        ForgeText("开孔",x+126,y+7,111,51,30,StallIvory,1,3);
        WOneLine("只限本人    ·    本局保留，换招不丢失",x+249,y+11,528,43,19,StallGold,1);
        StallRows(x+127,y+66,true);
        WOneLine("当前「"+Gear.Row(_dawnRow).name+"」  ·  "+(n>=4?"四孔已满":"第 "+(n+1)+" 孔需 "+price+" C"+(enough?"，开孔后余 "+(Gear.cash-price)+" C":"，余额不足")),
            x+127,y+119,618,38,18,StallJade,1);
        if(StallButton("返回商品",x+850,y+28,237,46,false,true,18))_stallPunch=false;
        string label=n>=4?"此招已满":enough?"开第 "+(n+1)+" 孔  ·  "+price+" C":"还差 "+(price-Gear.cash)+" C";
        if(StallButton(label,x+850,y+88,237,59,true,enough&&n<4,21))StallPay(null,row,false);
    }
    void StallCounter(float x,float y){
        StallBoard(x,y,1113,169,A(Ink(0x3a271b),.95f),A(Ink(0x17100d),.94f),StallCopper,10);
        Box(x+821,y+17,1,135,A(StallCopper,.63f));
        if(_stallPunch&&_stallHover==null){StallPunchPanel(x,y);return;}
        var a=_stallHover??Token(_dawnSelected);
        if(a==null)return;
        bool preview=_stallPunch||_dawnSelected!=a.code;
        int row=a.Universal?_dawnRow:a.slot;
        bool own=DawnSubject==this;
        int price=DawnPrice(a);
        bool sold=StallSold(a),have=StallOwns(a),direct=StallDirect(a,row);
        bool approved=!preview&&!sold&&!have&&Gear.cash>=price;
        bool wish=StallTeam&&own&&!have;
        bool discount=DawnDiscount(a)&&!sold;
        string kind=a.Core?DawnLines[row]+"核心":a.Universal?"通用宝石":Token(a.parent).name+"专属";
        Color tint=a.id=="q11"?Ink(0xff938c):DawnTint(a);
        WBegin();WGlow(new XY(x+69,y+76),67,A(tint,.23f));GL.End();
        DawnIcon(a.icon,x+24,y+30,89);
        WOneLine(kind,x+4,y+119,129,33,16,tint,0,true);
        ForgeText(a.name,x+144,y+5,174,50,29,StallIvory,1,2);
        if(a.Universal){
            WOneLine(a.tag,x+315,y+13,165,34,17,tint,1);
            if(!preview)StallRows(x+482,y+13);
            else WOneLine("选中后可指定招式",x+479,y+13,309,34,16,StallTea,2);
        }else{
            string header=a.Core?a.tag:a.tag==kind?a.play:a.tag;
            if(string.IsNullOrEmpty(header))header=a.Core?a.play:DawnLines[row]+"   ·   仅对「"+Token(a.parent).name+"」生效";
            WOneLine(header,x+322,y+9,474,44,18,tint,1);
        }
        DawnText(a.desc,x+145,y+53,652,62,19,StallIvory);
        Box(x+144,y+119,651,1,A(StallCopper,.45f));
        string note=StallFit(a,row,out var ink);
        WOneLine(note,x+145,y+123,654,37,17,ink,1);
        if(preview){
            WOneLine(price+" C",x+842,y+20,249,58,30,StallGold,0,true);
            WOneLine("点击货品选中",x+842,y+85,249,45,20,StallTea);
            return;
        }
        float bx=x+841;
        bool stash=approved&&direct;
        if(wish||stash){
            bool wanted=Gear.wish==a.code;
            float len=wish&&stash?119:251;
            if(wish&&StallButton(wanted?"取消求购":"队内求购",bx,y+19,len,44,wanted,true,17)){
                _stallOrder=null;_dawnStamp=Gear.stamp;
                DawnClick(DawnOp.Want,wanted?0:a.code,row);
            }
            if(stash&&StallButton("只放背包",bx+(wish?132:0),y+19,len,44,false,true,17))StallPay(a,row,true);
        }else {
            string hint=have?"已持有":sold?"每人限购一件":own?direct?"购买后直接装上":"支付后存入背包":"代购给 "+Titles[DawnSubject.role];
            WOneLine(hint,bx,y+14,251,45,18,StallTea);
        }
        string button=sold?"本店已售罄":have?"已有该核心":Gear.cash<price?"还差 "+(price-Gear.cash)+" C":
            (own?direct?"购买并装上":"买入背包":"代购入背包")+"   "+price+" C";
        if(_stallOrder!=null&&_stallOrder.pending)button="正在结算…";
        if(StallButton(button,bx,y+74,251,58,true,approved,21))StallPay(a,row,!direct);
        string remaining=sold||have?"可按 P 查看配装":(discount?"已优惠 10 C   ·   ":a.name+"   ·   ")+
            (Gear.cash>=price?"买后余 "+(Gear.cash-price)+" C":"售价 "+price+" C");
        WOneLine(remaining,bx,y+133,251,31,15,discount?StallJade:StallTea);
    }

    static XY StallFlight(XY from,XY to,float t,float lift){
        float q=t*t*(3-2*t);
        return XY.Lerp(from,to,q)-XY.up*(4*t*(1-t)*lift);
    }
    void StallExchange(float x,float y){
        var bill=_stallOrder;if(bill==null||bill.pending)return;
        var a=bill.item;
        float dt=StallClock-bill.at;
        if(dt>=.61f)StallArrive(bill);
        if(dt>1.24f)return;
        XY origin=new XY(x,y),till=origin+new XY(1149,50),hand=origin+new XY(369,351);
        for(int j=0;j<6;j++){
            float step=(dt-.037f*j)/.43f;
            if(step<=0||step>1)continue;
            XY p=StallFlight(till,hand,step,40+12*(j%3));
            float r=15+3*Sin(step*PI);
            WBegin();StallGlint(p,r*1.8f,A(StallGold,.82f));GL.End();
            DawnIcon(151,p.x-r,p.y-r,r*2);
        }
        float travel=Clamp01((dt-.16f)/.56f);
        Color tint=a==null?StallGold:DawnTint(a);
        XY source=origin+bill.origin;
        XY dest=origin+new XY(157,742);
        WBegin();
        float bloom=1-Clamp01(dt/.47f);
        WArc(source,49+(1-bloom)*36,1+bloom*2,A(StallGold,bloom));
        WGlow(source,95,A(tint,.54f*bloom));
        if(travel>0&&travel<1){
            for(int k=0;k<17;k++){
                float t=Max(0,travel-k*.0077f);
                XY p=StallFlight(source,dest,t,145);
                WGlow(p,7+(17-k)*1.85f,A(tint,(17-k)*.031f),16);
                WStar(p+XY.up*(Sin(k*2+dt*5)*15),2,3,A(StallIvory,(17-k)*.05f));
            }
        }
        if(dt>=.64f){
            float t=Clamp01((dt-.64f)/.6f);
            WGlow(dest,117,A(tint,.49f*(1-t)));
            WArc(dest,20+77*t,2.8f*(1-t),A(StallGold,(1-t)*.86f));
            for(int i=0;i<19;i++){
                XY p=dest+WDir(i*.331f)*((35+68*t)*(1+i%3*.21f));
                StallGlint(p,(1-t)*(4+3*(i%3)),A(StallIvory,1-t));
            }
        }
        GL.End();
        if(travel>0&&travel<1){
            XY p=StallFlight(source,dest,travel,145);
            float r=36+11*Sin(travel*PI)-16*travel;
            DawnIcon(a==null?152:a.icon,p.x-r,p.y-r,r*2);
        }
        if(dt<.85f)WOneLine("−"+bill.price+" C",till.x-8,till.y+21+41*dt,103,36,21,A(StallGold,Clamp01((.85f-dt)*4)),0,true);
        float mark=Clamp01((dt-.36f)/.16f);
        if(mark>0&&!StallTeam){
            float bw=190+mark*24;
            float off=y+464-(1-mark)*18;
            StallBoard(x+245-bw*.5f,off,bw,50,Ink(0x7a3015),Ink(0x491908),StallGold,8);
            ForgeText(a==null?"开孔成功":bill.equipped?"已装上":"已入背包",x+143,off,204,50,25,StallIvory,0,5);
        }
    }
    void StallPanel(){
        if(!_stallBackdrop)_stallBackdrop=Resources.Load<Texture2D>("DawnStall");
        float x=cx-StallWidth*.5f,y=cy-StallHeight*.5f;
        if(_stallForHero!=DawnSubject.role)StallStock();
        if(_auditWorld&&_stallAuditPointer.HasValue)mp=_stallAuditPointer.Value+new XY(x,y);
        bool waiting=_stallOrder?.pending==true;
        StallAcknowledge();
        if(Gear.stamp!=_dawnStamp){
            _dawnStamp=Gear.stamp;
            if(!waiting&&noticeT>0&&StallTeam&&_stallOrder==null)DawnSay(notice);
        }
        _stallHover=null;
        Box(0,0,W,H,A(Ink(0x0a0908),.84f));
        Box(x-5,y-5,StallWidth+10,StallHeight+10,A(Color.black,.86f));
        if(_stallBackdrop)RectTex(x,y,StallWidth,StallHeight,Color.white,_stallBackdrop,0,0,1,1);
        else Box(x,y,StallWidth,StallHeight,StallOak);
        Fade(x,y,StallWidth,101,A(Color.black,.45f),A(Color.black,0),true);
        Frame(x,y,StallWidth,StallHeight,StallCopper,1.6f);
        Frame(x+5,y+5,StallWidth-10,StallHeight-10,A(StallGold,.35f),1);
        StallDecor(x,y);
        StallHeader(x,y);if(!AtStall)return;
        StallKeeper(x,y);if(!AtStall)return;
        for(int line=0;line<3;line++)StallShelf(x,y,line);
        StallCounter(x+304,y+657);
        StallExchange(x,y);
        if(_auditWorld&&_stallAuditPointer.HasValue)StallProofCursor();
        float appear=Clamp01((StallClock-_stallEntered)/.18f);
        if(appear<1&&!_auditWorld)Box(x,y,StallWidth,StallHeight,A(StallHusk,.52f*(1-appear)));
    }
}
