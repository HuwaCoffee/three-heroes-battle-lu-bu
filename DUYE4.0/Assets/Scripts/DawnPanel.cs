using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;
using V=UnityEngine.Vector3;

public partial class Ash
{
    int _dawnShop=-1,_dawnRow,_dawnTab,_dawnShelf,_dawnPage,_dawnSelected,_dawnSlot=-1,_dawnInspect=-1;
    int _dawnStamp;
    int _dawnPendingInspect=-1,_dawnPendingCode;
    float _dawnRemovalAt;
    string _dawnNews="";
    float _dawnNewsEnd;
    static Texture2D _dawnAtlas;
    readonly List<int> _dawnGoods=new();
    static readonly Color[] DawnHues={Ink(0xffba6c),Ink(0x77cdff),Ink(0xd1a4ff),Ink(0x9ee4ac)};
    static readonly Color DawnPanelBase=Ink(0x0b151c),DawnPanelDeep=Ink(0x081217),DawnPanelEdge=Ink(0x395463),
        DawnMuted=Ink(0x9cb2bb),DawnActive=Ink(0x63e6d3),DawnNo=Ink(0xff9a84),DawnBlock=Ink(0x162b36);
    static Color DawnTint(DawnItem item)=>item==null?wEdge:item.Universal?DawnActive:item.id=="q11"?DawnRed:DawnHues[item.slot];
    static readonly string[] DawnTabs={"试装","背包","锻体","图鉴"};
    static readonly string[] DawnShelves={"核心","专属","通用"};
    static readonly int[] DawnStats={0,1,2,3,5,6,7,8,9,10,12};
    bool DawnLocked=>_inRoom&&_link!=null&&!_link.Host?_dawnRemoteBusy:DawnBusy;
    void DawnIcon(int icon,float x,float y,float size,float dim=1){
        if(icon==160||icon==161){
            var accent=icon==160?DawnHues[0]:DawnHues[3];
            var center=new XY(x+size*.5f,y+size*.5f);
            WBegin();WArc(center,size*.46f,size*.46f,A(accent,.29f*dim),DawnPanelDeep,0,2*PI,28);
            WArc(center,size*.46f,Max(1,size*.028f),A(accent,.86f*dim),0,2*PI,28);
            WArc(center,size*.41f,1,A(accent,.33f*dim),0,2*PI,28);GL.End();
            ForgePicture(icon==160?"art5":"art9",x+size*.025f,y,size*.95f,size,dim);
            return;
        }
        if(!_dawnAtlas)_dawnAtlas=Resources.Load<Texture2D>("DawnSigils");
        if(!_dawnAtlas||icon<0)return;
        RectTex(x,y,size,size,new Color(dim,dim,dim,1),_dawnAtlas,(icon%16)/16f,1-(icon/16+1)/16f,1/16f,1/16f);
    }
    void DawnResetView(){
        DropComparison();StallReset();
        _dawnStage=_dawnSchool?2:0;_dawnFor=-1;_dawnShop=-1;_dawnRow=_dawnPage=_dawnTab=_dawnShelf=_dawnSelected=0;_dawnSlot=_dawnInspect=-1;
        _dawnPendingInspect=-1;_dawnNews="";_dawnNewsEnd=0;_dawnStamp=0;_dawnIncoming=_dawnPinned=0;
    }
    int DawnTrialSlot(int row)=>_dawnSlot>=0&&_dawnSlot/4==row?_dawnSlot:Gear.Spare(row);
    void DawnPage(int shop){
        if(h==null||h.hp<=0||Gear==null)return;
        if(_dawnSchool){
            bool half=_sampleKit!=null;
            _priorDamage=-1;_sampleKit=null;
            if(half||DawnBusy)DawnStudyReset();
            if(half)Tell("对照结束，已还原完整配装",2,2.2f);
        }
        DawnLoadPlan();
        _dawnFor=-1;_dawnRow=Clamp(_dawnRow,0,3);_dawnShop=shop;
        wildPage=4;pendingClick=null;wildClick=0;_dawnNewsEnd=0;_dawnStamp=Gear.stamp;
        DawnTab(shop<0?1:0);
        if(AtStall)StallEnter();
        if(shop<0){
            _dawnShelf=-1;
            if(DawnPackCount()==0)_dawnInspect=16+_dawnRow;
            else if(_dawnIncoming>0&&Gear.pack[_dawnIncoming]>0){
                var stone=Token(_dawnIncoming);
                if(!stone.Universal&&stone.hero==role)_dawnRow=stone.slot;
                DawnList();_dawnSelected=_dawnIncoming;_dawnPage=Max(0,_dawnGoods.IndexOf(_dawnIncoming)/6);
                _dawnIncoming=0;
            }
        }
        Play("MarketOpen",.73f,shop>=0?1:1.12f);
    }
    void DawnTab(int tab){
        _dawnPendingInspect=-1;_dawnConfirm=0;_dawnTab=tab;_dawnPage=_dawnSelected=0;_dawnShelf=tab==1?-1:0;
        _dawnInspect=-1;_dawnSlot=-1;
    }
    int DawnPackCount(){
        int count=0;foreach(byte num in Gear.pack)count+=num;return count;
    }
    void DawnSay(string words,bool failed=false){
        _dawnNews=words;_dawnNewsEnd=Time.unscaledTime+2.7f;if(failed)Play("MarketFail",.63f);
    }
    bool DawnButton(string title,float x,float y,float width,float height,Color accent,bool selected=false,bool available=true,int font=18){
        bool hot=available&&Hot(x,y,width,height);
        var c=selected?accent:hot?Color.Lerp(accent,wWhite,.39f):available?wSilver:DawnMuted;
        if(selected&&available){
            Fade(x,y,width,height,Color.Lerp(accent,wWhite,hot?.43f:.15f),Color.Lerp(accent,DawnBlock,.18f),true);
            Box(x+2,y+2,width-4,1,A(wWhite,.49f));
            c=DawnPanelDeep;
        }else{
            Box(x,y,width,height,available?(hot?Color.Lerp(DawnBlock,accent,.16f):DawnBlock):DawnPanelDeep);
            Frame(x,y,width,height,hot?accent:available?DawnPanelEdge:A(DawnPanelEdge,.57f),hot?1.6f:1);
        }
        WOneLine(title,x+7,y-1,width-14,height,font,c,0,selected);
        return Tap(hot);
    }
    void DawnBadge(string label,float x,float y,float w,Color color,int size=15){
        Box(x,y,w,25,A(color,.11f));Frame(x,y,w,25,A(color,.29f),1);
        WOneLine(label,x+4,y-1,w-8,25,size,color);
    }
    string DawnCoreMetric(DawnItem core){
        if(core.slot==3)return "冷却 "+DashD().ToString("0.##")+" 秒";
        if(core.slot==2)return "100 能量";
        if(core.slot==1)return "冷却 "+CoolD(core.cd).ToString("0.##")+" 秒";
        if(Art("q0"))return "间隔 "+(1/(basicForm.rate*(1+BonusSpeed()*.01f))).ToString("0.##")+" 秒";
        if(Art("q3"))return "走满 "+DawnStride+" 米";
        if(Art("q1"))return (1+Gem(0,'n'))+" 道剑气";
        if(Art("q4"))return "第三刀跳劈";
        if(Art("q2"))return "蓄力 "+(.55f/(1+BonusSpeed()*.01f)).ToString("0.##")+" 秒";
        if(role==1)return (Gem(0,'n')+(Has("R05")?2:Has("R01")?3:1))+" 支箭";
        return Art("hq2")?"按住蓄力":Art("hq3")?"两段命中":"正面挥击";
    }
    void DawnFocusRow(int row,int pos){
        if(_dawnRow!=row){_dawnPage=0;if(_dawnTab==0&&_dawnShelf!=2||_dawnTab==3)_dawnSelected=0;}
        _dawnRow=row;_dawnSlot=pos;
        if(_dawnTab==2||_dawnTab==4)DawnTab(_dawnShop>=0?0:1);
    }
    void DawnLoadoutRow(int row,float x,float y){
        bool current=row==_dawnRow&&_dawnTab!=2;var tint=DawnHues[row];
        var core=Gear.Row(row);float width=740;
        bool hover=Hot(x,y,274,103);
        Fade(x,y,width,103,current?Color.Lerp(DawnBlock,tint,.11f):hover?DawnBlock:Ink(0x14242d),DawnPanelDeep);
        Frame(x,y,width,103,current?A(tint,.81f):A(DawnPanelEdge,.73f),current?1.6f:1);
        Box(x+1,y+1,4,101,current?tint:A(tint,.58f));
        WOneLine(DawnLines[row],x+9,y+16,57,33,20,wWhite,0,true);
        WKey(DawnKeys[row],x+38,y+69,row==3?49:32,tint);
        Box(x+72,y+13,1,77,A(tint,.29f));
        DawnIcon(core.icon,x+81,y+18,65);
        WOneLine(core.name,x+151,y+15,115,37,21,hover?creamDawn:tint,1,true);
        WOneLine(DawnCoreMetric(core),x+152,y+52,114,32,16,wSilver,1);
        if(Tap(hover)){
            bool same=_dawnRow==row;
            DawnFocusRow(row,-1);
            if(_dawnTab==1||_dawnTab==3&&DawnSubject==this||same&&_dawnInspect!=16+row&&DawnSubject==this)_dawnInspect=16+row;
            else{_dawnInspect=-1;if(_dawnTab==0)_dawnShelf=0;_dawnPage=_dawnSelected=0;}
        }
        for(int k=0;k<4;k++){
            float left=x+278+k*114;int at=row*4+k;
            bool open=k<Gear.open[row],next=k==Gear.open[row];
            var gem=Token(Gear.socket[at]);
            bool focus=_dawnSlot==at&&current||_dawnInspect==at;
            bool hot=Hot(left,y+7,108,89);
            bool dormant=gem!=null&&!Gear.lit[at];
            Color edge=dormant?DawnNo:gem!=null?DawnTint(gem):open?DawnActive:next?wWarm:wEdge;
            Box(left-6,y+51,6,1.5f,A(edge,.54f));
            Box(left,y+7,108,89,hot||focus?Color.Lerp(DawnBlock,edge,.16f):open?Ink(0x0a1921):DawnPanelDeep);
            Frame(left,y+7,108,89,A(edge,focus||hot?.96f:open?.43f:.18f),focus?1.8f:1);
            if(gem!=null){
                DawnIcon(gem.icon,left+30,y+10,48,dormant?.39f:1);
                WOneLine(gem.name,left+6,y+58,96,31,17,dormant?DawnMuted:wWhite);
                if(dormant){
                    Box(left+53,y+10,50,21,Ink(0x56302e));
                    WOneLine("未生效",left+55,y+9,46,22,14,DawnNo);
                }
            }else{
                if(open){
                    WBegin();XY point=new XY(left+54,y+36);
                    WArc(point,17,1.7f,A(edge,hot?.9f:.49f),0,2*PI,6);
                    WEdge(point-XY.up*7,point+XY.up*7,2.6f,edge);
                    WEdge(point-XY.right*7,point+XY.right*7,2.6f,edge);GL.End();
                }else DawnIcon(152,left+36,y+19,36,next?.78f:.39f);
                string label=open?"空槽":next?"开槽 "+DB.slots[k-1]+" C":"未开启";
                WOneLine(label,left+4,y+58,100,29,16,open?DawnActive:next?wWarm:wEdge);
            }
            if(Tap(hot)){
                DawnFocusRow(row,at);_dawnSlot=at;
                if(!open){_dawnInspect=row*4+Gear.open[row];continue;}
                if(gem!=null)_dawnInspect=at;
                else {
                    _dawnInspect=-1;
                    if(_dawnTab==0&&_dawnShelf==0){_dawnShelf=2;_dawnPage=_dawnSelected=0;}
                    if(_dawnTab==1&&DawnPackCount()==0)DawnSay(_dawnShop>=0?"去商店挑一颗宝石":"背包空了，靠近商人按 F 可购买");
                }
            }
        }
    }
    void DawnBodyRow(float x,float y){
        int free=wh.level/3-wh.spent;bool hot=Hot(x,y,740,101);
        var color=free>0?wWarm:DawnActive;
        Box(x,y,740,101,_dawnTab==2||hot?DawnBlock:Ink(0x10232b));
        Frame(x,y,740,101,_dawnTab==2?color:DawnPanelEdge,1.4f);
        DawnIcon(157,x+16,y+19,62);
        WOneLine("角色本体",x+91,y+14,130,37,21,color,1,true);
        WOneLine(free>0?"可锻体 "+free+" 次":"已锻体 "+wh.spent+" / 5",x+91,y+49,135,33,17,wSilver,1);
        int n=0;
        foreach(int r in got)if(r>=catalog.Length&&r<catalog.Length+stats.Length&&n<5){
            var a=stats[r-catalog.Length];float left=x+239+n*99;
            DawnIcon(138+r-catalog.Length,left+25,y+11,47);
            WOneLine(a.name,left,y+60,96,28,16,wWhite);n++;
        }
        for(;n<5;n++){
            float left=x+239+n*99;
            bool ready=(n+1)*3<=wh.level;
            WBegin();WStar(new XY(left+48,y+37),17,19,ready?wWarm:DawnPanelEdge);
            WStar(new XY(left+48,y+37),13,15,DawnPanelBase);
            WStar(new XY(left+48,y+37),6,9,ready?wWarm:DawnPanelEdge);GL.End();
            WOneLine(ready?"可分配":"Lv. "+(n+1)*3,left,y+60,96,28,16,ready?wWarm:DawnMuted);
        }
        if(Tap(hot))DawnTab(2);
    }

    void DawnList(){
        _dawnGoods.Clear();
        if(_dawnTab==2){_dawnGoods.AddRange(DawnStats);return;}
        for(int pass=0;pass<2;pass++)foreach(var a in DB.items){
            if(a.Archived)continue;
            if(_dawnTab==1){
                if(Gear.pack[a.code]==0)continue;
                if(_dawnShelf>=0&&(_dawnShelf==0?!a.Core:_dawnShelf==1?a.kind!=2:!a.Universal))continue;
                if((!a.Universal&&a.slot!=_dawnRow)!=(pass==1))continue;
            }else{
                if(a.hero>=0&&(a.hero!=DawnSubject.role||a.slot!=_dawnRow))continue;
                if(_dawnTab==0&&!DawnStock(_dawnShop,a,DawnSubject.role))continue;
                if(_dawnShelf==0?!a.Core:_dawnShelf==1?a.kind!=2:!a.Universal)continue;
                if((a.kind==2&&a.parent!=DawnSubject.Gear.Row(_dawnRow).id)!=(pass==1))continue;
            }
            _dawnGoods.Add(a.code);
        }
    }
    void DawnCard(float x,float y,int code,bool chosen){
        bool body=_dawnTab==2;
        DawnItem a=body?null:Token(code);
        bool shop=_dawnSchool&&_dawnTab==0;
        bool have=shop&&a.Core&&Gear.cores[a.slot]==a.code;
        bool hot=Hot(x,y,264,80);
        Color c=body?wGlow:DawnTint(a);
        bool cap=body&&!CanGrow(stats[code]);
        var inkColor=have||cap?DawnMuted:c;
        Fade(x,y,264,80,Color.Lerp(DawnBlock,c,chosen?.18f:hot?.1f:.018f),chosen?DawnBlock:Ink(0x0c1c26));
        Frame(x,y,264,80,chosen?c:hot?A(c,.69f):DawnPanelEdge,chosen?1.8f:1);
        if(chosen)Box(x+1,y+12,3,56,c);
        DawnIcon(body?138+code:a.icon,x+9,y+12,56,have||cap?.51f:1);
        if(!body&&(shop||_dawnTab==3)){
            var owner=DawnSubject;
            if(owner.Gear.wish==code||DawnDesired(a)){
                WBegin();WStar(new XY(x+13,y+14),9,11,wBlack);
                WStar(new XY(x+13,y+14),6,8,owner.Gear.wish==code?DawnActive:wWarm);GL.End();
            }
        }
        string name=body?stats[code].name:a.name;
        WOneLine(name,x+74,y+7,shop?120:142,35,19,have||cap?DawnMuted:chosen?wWhite:wSilver,1,true);
        string label="",right="";
        if(body){
            var stat=stats[code];
            label=S(stat.id).ToString("0.##")+stat.unit+"   →   "+NextValue(stat).ToString("0.##")+stat.unit;
            right=cap?"已满":StatGain(stat);
        }else{
            if(shop)right=have?"已持有":"试装";
            else if(_dawnTab==1)right="×"+Gear.pack[code];
            else right=Gear.Carries(code)?"持有":a.price+" C";
            label=a.Core?a.play:a.Universal?a.tag:Token(a.parent).name+"专属";
            if(a.kind==2&&DawnSubject.Gear.Row(_dawnRow).id!=a.parent)label+="  ·  待换";
            if(a.Universal&&DawnSubject.Gear.Reason(_dawnRow,a)!="")label+="  ·  未生效";
        }
        WOneLine(right,x+194,y+8,59,32,17,shop?wWarm:inkColor,2,true);
        WOneLine(label,x+74,y+41,179,30,16,chosen?inkColor:DawnMuted,1);
        if(Tap(hot)){_dawnSelected=body?code+1:code;_dawnInspect=-1;Play("MarketTick",.44f,1+.041f*(code%5));}
    }
    void DawnHeader(float x,float y){
        int firstTab=_dawnSchool?0:1,step=_dawnSchool?136:181;
        for(int i=firstTab;i<4;i++){
            string title=DawnTabs[i];
            if(i==1)title+=" "+DawnPackCount();
            if(i==2&&wh.level/3>wh.spent)title+=" +"+(wh.level/3-wh.spent);
            if(DawnButton(title,x+(i-firstTab)*step,y,step-8,44,DawnActive,_dawnTab==i,i!=0||_dawnShop>=0||DawnNear()>=0,19)){
                if(i==0&&_dawnShop<0)_dawnShop=DawnNear();
                DawnTab(i);
            }
        }
        if(_dawnTab==2||_dawnTab==4)return;
        bool bag=_dawnTab==1;
        string lead=bag?"随身物品":(DawnSubject==this?DawnLines[_dawnRow]:Titles[DawnSubject.role])+"  ·  "+DawnSubject.Gear.Row(_dawnRow).name;
        WOneLine(lead,x,y+53,bag?120:178,36,17,DawnHues[_dawnRow],1,true);
        int first=bag?-1:0;
        for(int i=first;i<3;i++){
            float left=x+(bag?123:204)+(i-first)*(bag?105:112);
            string label=i==-1?"全部":DawnShelves[i];
            if(DawnButton(label,left,y+54,bag?97:103,35,wWarm,_dawnShelf==i,true,16)){
                _dawnShelf=i;_dawnPage=_dawnSelected=0;_dawnInspect=-1;
            }
        }
    }
    void DawnTogglePage(float x,float y,int pages){
        if(pages<=1)return;
        void Flip(int step){_dawnPage=(_dawnPage+step+pages)%pages;_dawnSelected=0;_dawnInspect=-1;}
        if(DawnButton("上一页",x,y,91,33,wSilver,false,true,15))Flip(-1);
        WOneLine((_dawnPage+1)+" / "+pages,x+96,y,58,33,16,wSilver);
        if(DawnButton("下一页",x+159,y,91,33,wSilver,false,true,15))Flip(1);
    }
    void DawnRight(float x,float y){
        DawnHeader(x,y);
        if(_dawnTab==4){DawnPlanCard(x,y);return;}
        DawnList();
        int pages=Max(1,(_dawnGoods.Count+5)/6);
        _dawnPage=Clamp(_dawnPage,0,pages-1);
        int start=_dawnPage*6,end=Min(start+6,_dawnGoods.Count);
        if(_dawnTab==2)WOneLine("锻体只消耗锻体点   ·   每升 3 级获得 1 点",x,y+52,535,39,17,wWarm,1);
        if(start<end){
            bool found=false;
            for(int i=start;i<end;i++)if(_dawnGoods[i]+(_dawnTab==2?1:0)==_dawnSelected)found=true;
            if(!found)_dawnSelected=_dawnGoods[start]+(_dawnTab==2?1:0);
            for(int i=start;i<end;i++){
                int j=i-start,code=_dawnGoods[i];
                DawnCard(x+j%2*272,y+103+j/2*87,code,_dawnInspect<0&&_dawnSelected==code+(_dawnTab==2?1:0));
            }
            DawnRelated(x,y+189,end-start);
        }else{
            _dawnSelected=0;
            DawnIcon(_dawnTab==1?155:156,x+228,y+122,83,.91f);
            bool empty=_dawnTab==1;
            bool filter=empty&&_dawnShelf>=0&&DawnPackCount()>0;
            WOneLine(empty?filter?"这类物品已经用完":"背包暂时空着":"这位行商没有这类货品",x,y+207,536,41,22,wSilver,0,true);
            string tip=empty?filter?"点击「全部」查看其他物品。":"购买、拾取或更换后，物品会留在背包。":InCourt?"第一波后，行商会备齐所有核心和宝石。":"南望塔瞭望后可买齐核心和宝石。";
            WOneLine(tip,x,y+253,536,32,17,DawnMuted);
            if(DawnButton("查阅完整图鉴",x+169,y+302,198,42,wWarm))DawnTab(3);
        }
        var status=_dawnTab==0?"试招场  ·  可以反复试装":
            _dawnTab==2?"剩余 "+(wh.level/3-wh.spent)+" 点   ·   已分配 "+wh.spent:"共 "+_dawnGoods.Count+" 项";
        WOneLine(status,x,y+362,282,33,16,DawnMuted,1);
        DawnTogglePage(x+286,y+362,pages);
        Box(x,y+402,536,1,A(wEdge,.68f));
        float bottom=y+417;
        if(_dawnTab==2&&_dawnSelected>0)DawnBodyDetail(x,bottom,_dawnSelected-1);
        else if(_dawnInspect>=0&&_dawnInspect<16&&_dawnInspect%4>=Gear.open[_dawnInspect/4])DawnSlotDetail(x,bottom);
        else{
            bool equipped=_dawnInspect>=0;
            int code=equipped?(_dawnInspect>=16?Gear.cores[_dawnInspect-16]:Gear.socket[_dawnInspect]):_dawnSelected;
            var item=Token(code);
            if(item==null){item=Gear.Row(_dawnRow);equipped=true;}
            DawnDetail(x,bottom,item,equipped);
        }
    }
    void DawnBodyDetail(float x,float y,int index){
        var st=stats[index];int free=wh.level/3-wh.spent;
        DawnIcon(138+index,x,y,67);
        WOneLine(st.name,x+81,y+1,296,33,24,wWhite,1,true);
        WOneLine("本局生效   ·   分配后不可撤回",x+81,y+36,424,32,17,wGlow,1);
        string effect=st.name+StatGain(st)+"。"+st.rule;
        WOneLine(effect,x,y+83,536,33,19,wSilver,1);
        string now=S(st.id).ToString("0.##")+st.unit,next=NextValue(st).ToString("0.##")+st.unit;
        WOneLine("本体属性    "+now+"    →    "+next,x,y+127,536,34,18,wWarm,1);
        WOneLine("只能自己分配，不占招式格，不花 C。",x,y+165,536,30,17,DawnMuted,1);
        bool ok=free>0&&CanGrow(st);
        string label=ok?"消耗 1 点锻体   ·   "+st.name+StatGain(st):!CanGrow(st)?"已达上限":wh.level>=15?"本局点数已用完":"升至 Lv. "+(wh.level/3+1)*3+" 获得下一点";
        if(DawnButton(label,x,y+215,536,55,wWarm,ok,ok))DawnClick(DawnOp.Body,index);
    }
    void DawnSlotDetail(float x,float y){
        int row=_dawnInspect/4,n=Gear.open[row],cost=DB.slots[n-1];int shop=DawnNear();
        DawnIcon(152,x,y,67);
        WOneLine(DawnLines[row]+"  ·  开启第 "+(n+1)+" 个宝石槽",x+81,y,449,37,24,wWhite,1,true);
        WOneLine("本局保留   ·   仅限本人",x+81,y+35,425,34,17,wWarm,1);
        DawnText("换核心会保留整行的槽位。队友能送宝石，开槽必须花你自己的 C。",x,y+75,536,65,18,wSilver);
        WOneLine("已开 "+n+" / 4 格      花费 "+cost+" C      余额 "+Gear.cash+" C",x,y+151,536,38,18,wWarm,1);
        if(DawnButton("返回",x,y+215,143,55,wSilver))_dawnInspect=-1;
        bool can=shop>=0&&Gear.cash>=cost;
        if(DawnButton(shop<0?"需要靠近商人":can?"去行商处开孔   ·   "+cost+" C":"还差 "+(cost-Gear.cash)+" C",x+153,y+215,383,55,wWarm,can,can)){
            DawnPage(shop);StallStock(row,null,true);
        }
    }

    void DawnDetail(float x,float y,DawnItem a,bool equipped){
        int line=a.Core?a.slot:_dawnRow,selected=_dawnSlot;
        bool slotActive=selected>=0&&selected/4==line&&selected%4<Gear.open[line];
        int to=slotActive?selected:Gear.Spare(line);
        var c=DawnTint(a);
        string where=a.Core?DawnLines[line]+"核心":a.Universal?"通用宝石":"专属宝石";
        string info=equipped?"已装配    "+where:where;
        DawnIcon(a.icon,x,y,70);
        WOneLine(a.name,x+82,y,281,36,24,wWhite,1,true);
        if(_inRoom&&!_rescuePractice&&DawnSubject==this&&!equipped&&a.price>0&&(_dawnTab==0||_dawnTab==3)&&(!a.Core||!Gear.Carries(a.code))){
            bool wanted=Gear.wish==a.code;
            if(DawnButton(wanted?"取消求购":"告诉队友我想要",x+354,y,182,36,DawnActive,wanted,true,16))
                DawnClick(DawnOp.Want,wanted?0:a.code,line);
        }else DawnBadge(info,x+360,y+4,176,c);
        WOneLine(a.tag,x+82,y+35,455,33,17,c,1);
        DawnText(a.desc,x,y+72,536,69,18,wSilver);
        string note="";Color shade=DawnActive;
        bool ownItem=equipped&&_dawnInspect>=0&&_dawnInspect<16;
        int stop=ownItem?_dawnInspect:to;
        string reason=Gear.Reason(line,a,stop);
        bool ordering=!equipped&&DawnSubject!=this;
        if(ordering){
            note=DawnPartnerNote(a,line,DawnSubject);
            shade=DawnSubject.Gear.Reason(line,a)==""?wWarm:DawnNo;
        }else if(reason!=""){
            note="未生效  ·  "+reason;shade=DawnNo;
        }else if(a.Core){
            var current=Gear.Row(line);
            if(equipped||current==a){
                note=a.play+"   ·   已开 "+Gear.open[line]+" 格";
            }else{
                int asleep=0;
                for(int k=line*4;k<line*4+Gear.open[line];k++){
                    var placed=Token(Gear.socket[k]);
                    if(placed!=null&&(placed.Universal?!a.valid.Contains(placed.id):placed.parent!=a.id))asleep++;
                }
                note="替换「"+current.name+"」  ·  "+(asleep>0?asleep+" 颗宝石会变灰，仍占槽":"已开槽位保留，原核心回背包");
                if(asleep>0)shade=wWarm;
            }
        }else if(equipped){
            note="已生效  ·  "+Gear.Row(line).name+"  第 "+(_dawnInspect%4+1)+" 格";
        }else if(_dawnTab==0){
            var row=a.Universal?line:a.slot;
            note=_dawnSchool&&slotActive?"试装到「"+Gear.Row(row).name+"」的第 "+(selected%4+1)+" 格":Gear.Spare(row)<0?(_dawnSchool?"本行已满，先点左侧目标格，再选宝石替换":"本行已满，购买后存入背包"):"生效于「"+Gear.Row(row).name+"」  ·  可直接装入空槽";
        }else if(to<0){note="本行已满，点左侧任一已开宝石槽选择替换位置。";shade=wWarm;}
        else note="可装入「"+Gear.Row(line).name+"」的第 "+(to%4+1)+" 格";
        DawnText(note,x,y+141,536,64,17,shade);
        float action=y+215;
        if(equipped){
            if(ownItem){
                if(DawnButton("放到地上",x,action,181,55,wWarm,false,!DawnLocked)){
                    DawnClick(DawnOp.Toss,a.code,_dawnInspect+1);wildPage=0;return;
                }
                if(DawnButton(DawnLocked?"招式结束后可卸下":"卸回背包",x+192,action,344,55,DawnActive,true,!DawnLocked)&&Time.unscaledTime>=_dawnRemovalAt){
                    DawnClick(DawnOp.Remove,_dawnInspect,a.code);_dawnInspect=-1;_dawnTab=1;_dawnSelected=a.code;_dawnShelf=-1;
                }
            }else{
                if(DawnButton(a.id=="q0"||a.id=="d0"?"查看通用":"查看专属",x,action,206,55,wSilver)){
                    _dawnInspect=-1;_dawnShelf=a.id=="q0"||a.id=="d0"?2:1;_dawnPage=_dawnSelected=0;if(_dawnTab==1)_dawnTab=3;
                }
                bool at=DawnNear()>=0;
                if(DawnButton(at?"去商店换核心":"查看核心图鉴",x+217,action,319,55,DawnActive,true)){
                    if(at){DawnPage(DawnNear());if(AtStall)StallStock(line);}else DawnTab(3);
                }
            }
        }else if(_dawnTab==0&&_dawnSchool){
            bool same=a.Core&&Gear.cores[a.slot]==a.code;
            int available=DawnTrialSlot(line);
            bool direct=!DawnLocked&&(a.Core||available>=0&&Gear.Reason(line,a,available)=="");
            if(!same&&direct&&DawnButton("先放入背包",x,action,167,55,wSilver))
                DawnClick(DawnOp.Store,a.code,line);
            string label=same?"正在使用同款核心":!direct?"放入背包":!a.Core&&available>=0&&Gear.socket[available]>0?
                "试装   ·   替换第 "+(available%4+1)+" 格":"免费试装";
            float gap=!same&&direct?179:0;
            if(DawnButton(label,x+gap,action,536-gap,55,wWarm,!same,!same,20))DawnClick(DawnOp.Buy,a.code,line);
        }else if(_dawnTab==1){
            bool valid=a.Core?role==a.hero&&Gear.cores[a.slot]!=a.code:to>=0;
            if(DawnButton("放到地上",x,action,178,55,wWarm,false,a.price>0)){
                DawnClick(DawnOp.Toss,a.code);wildPage=0;return;
            }
            string pos=a.Core?"换上核心":to<0?"请选一个槽位":Gear.socket[to]==0?"装入第 "+(to%4+1)+" 格":"换下「"+Token(Gear.socket[to]).name+"」";
            if(a.Core&&!valid)pos=a.hero!=role?"仅"+Titles[a.hero]+"可用":"正在使用同款";
            if(DawnLocked)pos="招式结束后可替换";
            bool ok=valid&&!DawnLocked;
            if(DawnButton(pos+(ok&&reason!=""?" · 灰":" "),x+189,action,347,55,reason!=""?wWarm:DawnActive,ok,ok)){
                _dawnPendingCode=a.code;_dawnPendingInspect=a.Core?16+a.slot:to;
                DawnClick(DawnOp.Equip,a.code,a.Core?0:to);_dawnSlot=-1;
            }
        }else{
            if(DawnButton("查看背包",x,action,191,55,wSilver))DawnTab(1);
            bool near=DawnNear()>=0;bool displayed=near&&DawnStock(DawnNear(),a,DawnSubject.role);
            if(DawnButton(_dawnSchool?"前往试装":a.price==0?"自带招式":displayed?"在本店查看":InCourt?(CourtStall?near?"首波结束后有售":"请靠近行商":"整备时有售"):"南望塔或工坊有售",x+202,action,334,55,wWarm,displayed,displayed)){
                DawnBrowse(a,line,0);
            }
        }
    }
    void DawnPanel(){
        if(h.hp<=0){wildPage=0;return;}
        if(_dawnShop<0&&_dawnTab==0)DawnTab(1);
        if(AtStall){StallPanel();return;}
        if(_dawnStamp!=Gear.stamp){
            _dawnStamp=Gear.stamp;
            // Follow the actual socket only after the host confirms. Replacing a gem
            // must not quietly aim a second click at a different item in the pack.
            int where=_dawnPendingInspect;_dawnPendingInspect=-1;
            if(where>=0&&_dawnTab==1&&
                (where>=16?Gear.cores[where-16]:Gear.socket[where])==_dawnPendingCode){
                _dawnRow=where>=16?where-16:where/4;
                _dawnRemovalAt=Time.unscaledTime+.25f;
                _dawnInspect=where;_dawnShelf=-1;_dawnSelected=_dawnPage=0;
            }
            if(noticeT>0)DawnSay(notice);
        }
        float x=cx-680,y=cy-409;
        Box(0,0,W,H,A(wBlack,.77f));
        Box(x-5,y-5,1370,828,A(Color.black,.47f));
        Fade(x,y,1360,818,Ink(0x132730),DawnPanelBase,true);
        Frame(x,y,1360,818,Ink(0x8d8059),1.5f);
        Frame(x+6,y+6,1348,806,A(wEdge,.31f),1);
        for(int i=0;i<4;i++){
            var start=new XY(x+(i%2==1?1354:6),y+(i>1?812:6));XY d=XY.right*(i%2==1?-1:1),u=XY.up*(i>1?-1:1);
            WBegin();WEdge(start,start+45*d,2.5f,gold,0);WEdge(start,start+45*u,2.5f,gold,0);WStar(start,5,5,wWarm);GL.End();
        }
        DawnIcon(Gear.Row(0).icon,x+24,y+15,62);
        WOneLine(Titles[role],x+100,y+11,235,41,28,creamDawn,1,true);
        WOneLine("Lv. "+wh.level+"   ·   "+(InCourt?CourtName:_dawnSchool?"试招场":wild.phase==4?"整备 "+WTime(wild.left):wDays[Clamp(wild.phase,0,5)]),x+101,y+48,238,27,16,DawnMuted,1);
        WOneLine("攻击 "+S("ATK").ToString("0")+"     生命 "+CeilToInt(h.hp)+" / "+CeilToInt(h.max)+"     能量 "+FloorToInt(spirit)+" / 100",x+294,y+24,452,39,19,wSilver,1);
        DawnIcon(_dawnSchool?156:151,x+793,y+23,43);
        WOneLine(_dawnSchool?"免费试装":Gear.cash+" C",x+847,y+20,144,48,26,wWarm,1,true);
        if(DawnButton("属性",x+984,y+24,95,43,wSilver)){wildPage=2;return;}
        if(InCourt){
            int near=DawnNear();
            if(DawnButton("F  行商",x+1090,y+24,95,43,wWarm,false,near>=0)){DawnPage(near);return;}
        }else if(DawnButton("赐福",x+1090,y+24,95,43,wSilver)){wildPage=3;_wBook=0;_wSkill=-1;return;}
        if(DawnButton("关闭   Esc",x+1196,y+24,134,43,wSilver)){wildPage=0;return;}
        Box(x+20,y+87,1320,1,DawnPanelEdge);Box(x+777,y+108,1,682,DawnPanelEdge);
        WOneLine("主动招式",x+29,y+95,126,37,18,wSilver,1,true);
        WOneLine("核心",x+183,y+95,93,37,17,DawnMuted,1);
        WOneLine("宝石槽",x+306,y+95,120,37,18,wSilver,1,true);
        if(DawnButton(_dawnSavedPlan==null?"配装方案":"我的方案",x+438,y+96,152,33,wWarm,_dawnTab==4,true,17)){
            _dawnFor=-1;
            _dawnStyleIndex=_dawnSavedPlan!=null?-1:_dawnSchool?Clamp(_dawnStyle,0,3):0;
            DawnTab(_dawnTab==4?(_dawnShop>=0?0:1):4);
        }
        WOneLine("已生效  "+Gear.Installed+"  颗",x+513,y+95,240,37,17,wGlow,2);
        for(int j=0;j<4;j++)DawnLoadoutRow(j,x+24,y+137+j*111);
        DawnBodyRow(x+24,y+592);
        string tip=_dawnTab==1?"先点左侧目标格，再选背包物品。交给队友时，点「放到地上」。":
            _dawnTab==2?"每升三级可锻体一次。点击右侧属性，确认后本局不能撤回。":
            _dawnTab==3?"切换左侧招式和右侧分类，查看所有核心及专属宝石。":
            "点左侧锁孔开槽。开槽只能自己购买，换核心时保留所有宝石。";
        if(_dawnTab==4)tip=InCourt?"起步从开场货架选购，第一波后全部到货。点图标看详情。":"起步只用渡口货品，成形保留起步所购物品。点击右侧图标看详情。";
        if(_dawnSchool&&_dawnTab==0)tip="试招场已开满全部槽位。先点左侧宝石格，再选右侧物品替换。";
        if(DawnLocked)tip=_inRoom?"招式尚未结束，稍后可换装。买来的物品先放入背包。":"招式尚未结束，先回到战斗。买来的物品会留在背包。";
        if(_inRoom&&!_rescuePractice&&(_dawnTab==0||_dawnTab==3))DawnAudience(x+29,y+701);
        else WOneLine(tip,x+29,y+708,726,32,17,DawnMuted,1);
        bool news=Time.unscaledTime<_dawnNewsEnd;
        Box(x+24,y+748,740,45,A(news?DawnActive:wEdge,.09f));
        string message=InCourt?CourtPanelTip:_inRoom?"联机中时间继续流动    "+WTime(wild.left)+"    ·    请留意周围敌人":"单人配装时暂停    ·    按 P 或 Esc 返回战斗";
        if(!InCourt&&DawnNear()>=0&&!_inRoom)message="F  前往行商    ·    P 或 Esc 返回战斗";
        if(_dawnDrill)message=DrillClear?"渡口合练    ·   选中一件货点求购，模拟队友会代购并放在地上":"合练配装时战斗暂停    ·   正式联机时战斗继续";
        if(_dawnSchool)message="试招场    ·    T  重置战斗    Y  换整套配装    离开后清空";
        WOneLine(news?_dawnNews:message,x+38,y+749,710,42,17,news?wGlow:wWarm,1,news);
        DawnRight(x+795,y+103);
    }
}
