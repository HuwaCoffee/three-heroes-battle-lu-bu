using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    int PouchRow(int row,float left,float top,bool study=false){
        var kit=study?DawnSubject.Gear:Gear;
        var core=kit.Row(row);
        bool active=row==_dawnRow,hot=Hot(left+6,top+3,304,99);
        int under=hot?16+row:-1;
        var hand=Token(_dawnSelected);
        bool drag=_pouchDrag>0&&_pouchMoved;
        bool coreFocus=_dawnInspect==16+row||drag&&Token(_pouchDrag).Core&&hot;
        ForgeImage(active?"hFrameLit":"hFrame",left-(active?11:14),top-8,active?934:940,122,active?1:.93f);
        if(hot||coreFocus)Fade(left+2,top+3,296,99,A(RelicBrass,hot?.15f:.11f),A(RelicBrass,0));
        int b=hot?4:0;
        MoveIllustration(core.id,left+10-b,top+5-b,126+b*2,94+b*2);
        ForgeImage("hKey"+row,left+147,top+9,row==3?103:71,24);
        ForgeText(core.name,left+146,top+33,151,38,24,active?RelicLight:RelicText,1,1.4f);
        ForgeText((study?DawnSubject:this).DawnCoreMetric(core),left+147,top+70,156,26,16,RelicAsh,1,.42f);
        ForgeImage("hLine",left+306,top+8,1.3f,87);
        if(!study)PouchPulse(16+row,new XY(left+78,top+46));
        if(hot){
            if(Tap(true)){
                if(study)LexiconRow(row,-1);else PouchTap(16+row);
            }
            if(_dawnInspect!=16+row)_pouchHover=core;
        }
        // Separate metal sockets with visible space between them. Only the next
        // locked socket accepts a chisel. Empty and dark sockets are never alike.
        for(int j=0;j<4;j++){
            int at=row*4+j;
            float x=left+321+j*146,y=top+7,mx=x+67;
            bool open=j<kit.open[row],ready=j==kit.open[row];
            var gem=Token(kit.socket[at]);bool grey=gem!=null&&!kit.lit[at];
            hot=Hot(x+1,y-2,132,95);
            if(hot)under=at;
            bool guided=!study&&hand!=null&&(hand.id=="awl"&&ready||hand.id=="mallet"&&gem?.Next!=null);
            bool selected=(!drag&&(_dawnInspect==at||_dawnSlot==at)||hot&&drag);
            bool aiming=hand!=null&&!study&&!hand.Tool&&!hand.Core&&open&&(!drag||hot);
            bool live=aiming&&kit.Reason(row,hand,at)=="";
            Color accent=guided?RelicLight:aiming&&!live?RelicRed:hot||selected?RelicLight:RelicBrass;
            var p=new XY(mx,y+34);
            bool halo=guided||aiming&&(hot||PouchDestination()==at||live&&gem==null);
            if(halo||hot||selected){
                Fade(x+6,y-1,122,91,A(RelicInk,0),A(accent,hot?.144f:.077f),true);
                RuneLine(x+6,y+90,122,accent,hot?1:.74f);
                WBegin();WGlow(p,55,A(accent,halo?.26f+.044f*Sin(StallClock*4+at*.28f):.13f),24);GL.End();
            }
            if(j>0)Box(x-6,y+18,1,51,A(RelicLine,.38f));
            if(gem!=null){
                Jewel(8,mx-35,y-1,70,grey?.36f:.8f);
                RelicItem(gem,mx-31,y+3,62,grey?.45f:1);
                ForgeText(gem.name,x+1,y+64,133,27,17,grey?RelicSteel:RelicTint(gem),0,.38f);
                if(grey){
                    Box(x+70,y+1,62,22,Ink(0x41211c));
                    ForgeText("未生效",x+71,y+1,59,22,15,RelicRed);
                }
                if(hot&&at!=_dawnInspect)_pouchHover=gem;
            }else if(open){
                Jewel(8,mx-31,y+3,62,hot||selected?1:.84f);
                WBegin();WStar(p,7,8,hot||halo?RelicLight:RelicAsh);GL.End();
                ForgeText("空孔",x,y+64,134,26,16,hot?RelicLight:RelicAsh);
            }else if(ready&&!study){
                bool lit=Chisels>0||hot||selected;
                WBegin();
                for(int k=0;k<6;k++)WArc(p,24,1.5f,A(lit?RelicLight:RelicBrass,lit?.87f:.42f),k*PI/3+.12f,k*PI/3+.91f,7);
                GL.End();
                RelicItem(Token("awl"),mx-21,y+12,43,lit?.99f:.58f);
                ForgeText("开孔",x,y+64,134,26,16,lit?RelicLight:RelicSteel);
            }else{
                // A lock is deliberately smaller than the opening next to it.
                ForgeImage("lock",mx-16,y+29,32,32,hot?.78f:.45f);
            }
            if(halo||selected){
                WBegin();
                WArc(p,36,1.34f,A(accent,.82f),-.37f*PI,1.37f*PI,30);
                WStar(p+new XY(0,-36),3.7f,4,accent);
                GL.End();
            }
            if(!study)PouchPulse(at,p);
            if(Tap(hot)){
                if(study)LexiconRow(row,open?at:-1);
                else if(!open&&!ready)DawnSay("请先开前一孔",true);
                else{PouchTap(at);if(gem!=null)PouchBeginDrag(at,gem.code);}
            }else if(!study&&hot&&gem!=null&&PouchSecondary)PouchRemove(at);
        }
        return under;
    }
    void PouchTurn(int direction,int pages){
        if(PouchWaiting)return;
        _dawnPage=(_dawnPage+direction+pages)%pages;_dawnSelected=0;
        _dawnInspect=-1;_pouchPreview=0;Play("MarketTick",.32f);
    }
    void PouchPages(float x,float y,int pages,bool focus){
        if(pages<=1)return;
        if(RuneButton("上一页",x,y,79,34,false,true,16))PouchTurn(-1,pages);
        ForgeText((_dawnPage+1)+" / "+pages,x+80,y,60,34,17,RelicAsh);
        if(RuneButton("下一页",x+142,y,79,34,false,true,16))PouchTurn(1,pages);
        if(focus&&!_auditWorld&&Abs(Input.mouseScrollDelta.y)>.1f)PouchTurn(Input.mouseScrollDelta.y<0?1:-1,pages);
    }
    void PouchInventory(float x,float y){
        RuneLine(x,y-6,914,RelicBrass);
        ForgeText("背  包",x+7,y,92,44,25,RelicText,1,2);
        ForgeText(DawnPackCount()+" 件",x+95,y,75,43,16,RelicBrass,1);
        for(int j=-1;j<=3;j++){
            if(RuneButton(j<0?"全部":DawnShelves[j],x+163+(j+1)*94,y+4,89,36,_dawnShelf==j,true,17)&&!PouchWaiting){
                _dawnShelf=j;_dawnPage=_dawnSelected=0;
                if(_pouchPreview==1){_dawnInspect=16+_dawnRow;_dawnSlot=-1;}
                _pouchPreview=0;
            }
        }
        DawnList();int pages=Max(1,(_dawnGoods.Count+PouchPageSize-1)/PouchPageSize);
        _dawnPage=Clamp(_dawnPage,0,pages-1);
        PouchPages(x+687,y+4,pages,Hot(x,y,918,237));
        if(pages==1)for(int k=0;k<2;k++){
            float left=x+700+108*k;
            var tool=Token(k==0?"awl":"mallet");
            int have=Gear.pack[tool.code];bool hover=Hot(left,y+2,99,40);
            if(hover)Box(left,y+2,99,40,A(RelicBrass,.12f));
            RelicItem(tool,left+1,y+2,39,have>0||hover?1:.49f);
            ForgeText("× "+have,left+43,y+2,52,39,18,have>0?RelicBrass:RelicSteel);
            if(hover)_pouchHover=tool;
            if(Tap(hover)&&!PouchWaiting){
                if(have>0){_dawnShelf=-1;_dawnPage=0;PouchSelect(-1,tool.code);PouchBeginDrag(-1,tool.code);DawnList();_dawnPage=Max(0,_dawnGoods.IndexOf(tool.code)/PouchPageSize);}
                else DawnSay(tool.name+"可在行商的货物中找到");
            }
        }
        if(_dawnGoods.Count==0){
            Etch(x+1,y+49,908,183,RelicLine,.57f);
            RelicSprite(8,x+181,y+68,131,131,.72f,true);
            ForgeText(_dawnShelf<0?"背包尚空":"未携带这类物品",x+347,y+85,496,45,25,RelicText,1,2);
            ForgeText(_dawnShelf<0?_dawnSchool?"在试装页挑选物品，也可以卸下宝石。":"靠近行商按 F 选购，或拾取队友放下的物品。":"点击「全部」查看其它物品。",x+348,y+137,540,36,18,RelicAsh,1);
            return;
        }
        for(int j=0;j<PouchPageSize;j++){
            float left=x+j%8*114,top=y+45+j/8*97;
            int index=j+_dawnPage*PouchPageSize;
            if(index>=_dawnGoods.Count){
                Box(left,top,108,92,A(Ink(0x0d0e10),.54f));
                Frame(left,top,108,92,A(RelicSteel,.22f));
                WBegin();WStar(new XY(left+54,top+46),3.7f,4.1f,A(RelicLine,.41f));GL.End();
                continue;
            }
            var a=Token(_dawnGoods[index]);int count=Gear.pack[a.code];
            bool hot=Hot(left,top,108,92),sel=_dawnSelected==a.code;
            Color hue=RelicTint(a);
            Etch(left,top,108,92,sel?RelicLight:hot?hue:RelicLine,.88f,sel);
            if(sel||hot){
                WBegin();WGlow(new XY(left+54,top+37),65,A(hue,.13f),20);GL.End();
            }
            float size=hot?65:60;RelicItem(a,left+54-size*.5f,top+33-size*.5f,size,1,a.Core);
            ForgeText(a.name,left+3,top+61,102,27,16,hot?RelicLight:hue,0,.24f);
            if(count>1){
                Box(left+72,top+2,34,22,A(RelicInk,.9f));
                ForgeText("×"+count,left+73,top+1,32,23,16,RelicText);
            }
            if(a.hero>=0&&a.hero!=role)ForgeText(Titles[a.hero],left+1,top+1,51,21,14,RelicFire);
            if(hot&&!sel)_pouchHover=a;
            if(Tap(hot)){
                PouchSelect(-1,a.code);PouchBeginDrag(-1,a.code);
            }else if(hot&&PouchSecondary){
                PouchSelect(-1,a.code);
                if(a.Universal&&!PouchOpen(_dawnSlot))_dawnRow=SuggestedLine(a);
                if(!a.Tool)PouchInstall(a,a.Core?a.slot+16:PouchDestination());
            }
        }
    }
    int PouchDestination()=>PouchOpen(_dawnSlot)&&_dawnSlot/4==_dawnRow?_dawnSlot:Gear.Spare(_dawnRow);
    void PouchTip(DawnItem a,float x,float y){
        float u=Clamp(mp.x-177,x+12,x+615),v=mp.y<y+277?mp.y+46:mp.y-202;
        Box(u-5,v-5,385,181,A(Color.black,.56f));Etch(u,v,375,171,RelicBrass,.99f);
        RelicItem(a,u+15,v+10,58);
        ForgeText(a.name,u+87,v+8,270,37,22,RelicTint(a),1);
        ForgeText(a.tag,u+87,v+42,270,27,16,RelicBrass,1,.55f);
        RuneLine(u+15,v+77,345,RelicLine);
        ForgeText(a.desc,u+20,v+83,335,76,17,RelicText,1,.6f,true,false,1.36f);
    }
    void PouchDraw(float x,float y){
        ForgeText("招 式    /    核 心",x+39,y+78,260,32,16,RelicBrass,1,1);
        for(int j=0;j<4;j++)ForgeText("ⅠⅡⅢⅣ".Substring(j,1),x+341+146*j,y+78,134,32,16,RelicBrass);
        int at=-1;
        for(int i=0;i<4;i++){
            int hit=PouchRow(i,x+20,y+112+i*111);
            if(hit>=0)at=hit;
        }
        PouchInventory(x+20,y+558);
        if(_dawnTab!=1)return;
        PouchDetail(x+967,y+418);
        PouchEndDrag(x,y,at);
    }
    void PouchDetail(float x,float y){
        Fade(x-32,y-102,506,133,A(RelicInk,0),A(RelicInk,.92f),true);
        Etch(x-19,y,476,376,RelicLine,.92f);
        if(_pouchPreview!=0){PouchForge(x,y);return;}
        bool installed=PouchOpenOrCore(_dawnInspect);
        int at=_dawnInspect,row=_dawnRow;
        DawnItem a=Token(installed?PouchAt(at):_dawnSelected);
        if(a==null&&installed&&at<16){
            Jewel(8,x+168,y+38,97,.85f);
            ForgeText(DawnLines[row]+"   ·   第 "+(at%4+1)+" 孔",x,y+153,438,44,28,RelicText);
            ForgeText("已开启，等待镶嵌",x,y+199,438,36,19,RelicBrass);
            ForgeText("将宝石拖到此处",x,y+260,438,48,18,RelicAsh);
            return;
        }
        if(a==null){a=Gear.Row(row);installed=true;at=16+row;}
        Color tone=RelicTint(a);
        RelicItem(a,x+1,y+12,93,1,a.Core&&!installed);
        string cat=ItemCat(a);
        if(!installed&&a.hero>=0&&a.hero!=role)cat=Titles[a.hero]+"  ·  "+cat;
        ForgeText(cat+"    /    "+(installed?"已装配":"背包 ×"+Gear.pack[a.code]),x+111,y+19,322,29,16,RelicAsh,1);
        ForgeText(a.name,x+109,y+47,326,51,30,tone,1,3);
        RuneLine(x,y+109,438,RelicBrass);
        ForgeText(a.kind==2&&a.hero>=0?Titles[a.hero]+"    ·    "+DawnLines[a.slot]+"强化":a.tag,x+3,y+115,433,34,19,RelicBrass,1,.42f);
        ForgeText(a.desc,x+3,y+149,431,84,18,RelicText,1,.65f,true,false,1.39f);
        int dest=a.Core?16+a.slot:PouchDestination();
        string note="";
        bool ok=!DawnLocked&&!PouchWaiting;
        bool foreign=a.hero>=0&&a.hero!=role;
        bool canInstall=ok&&(a.Core?!foreign&&a!=Gear.Row(a.slot):PouchOpen(dest)&&PouchAt(dest)!=a.code);
        string reason=Gear.Reason(row,a,installed?at:dest);
        Color hint=RelicBlue;
        if(a.Tool){
            hint=RelicBrass;
            int n=0;
            foreach(int c in Gear.socket)if(Token(c)?.Next!=null)n++;
            note=a.id=="awl"?FullBoard?"全部宝石孔已开启":"拖至开孔处，松手使用":n==0?"尚未镶嵌可淬炼的通用宝石。":"拖至宝石，松手淬炼";
            if(RuneButton("收起锻具",x,y+305,432,52,false,true))PouchSelect(16+row);
        }else if(installed&&a.Core){
            note=DawnCoreMetric(a)+"    ·    已开 "+Gear.open[row]+" / 4 孔";
            if(RuneButton("背包中的核心",x,y+305,432,52,true)){
                _dawnShelf=0;_dawnPage=0;_dawnSelected=0;_dawnSlot=-1;
            }
        }else if(installed){
            bool ready=Time.unscaledTime>=_dawnRemovalAt;
            note=Gear.lit[at]?"已生效   ·   "+Gear.Row(row).name+"    第 "+(at%4+1)+" 孔":"未生效   ·   "+reason;
            if(!Gear.lit[at])hint=RelicRed;
            if(a.rank==3)note+="   ·   已达烬金";
            if(RuneButton("放到地上",x,y+305,128,52,false,ok&&ready,17))PouchThrow(a,at);
            if(RuneButton("卸回背包",x+135,y+305,a.Next==null?297:126,52,false,ok&&ready,17))PouchRemove(at);
            if(a.Next!=null&&RuneButton("淬炼   ×"+Embers,x+268,y+305,164,52,Embers>0,true,18))PouchTool(at,false);
        }else{
            if(a.Core){
                int grey=0;
                for(int j=4*a.slot;j<4*a.slot+Gear.open[a.slot];j++){
                    var gem=Token(Gear.socket[j]);if(gem!=null&&!a.Allows(gem))grey++;
                }
                note=foreign?"仅"+Titles[a.hero]+"可装备，可放到地上交给队友。":"替换「"+Gear.Row(a.slot).name+"」，旧核心回背包。"+(grey>0?grey+" 颗宝石将不匹配。":"保留已开孔位。");
                if(foreign||grey>0)hint=RelicFire;
            }else if(dest<0){note="这一行已满，点选要替换的孔位。";hint=RelicBrass;}
            else if(reason!=""){note="装入后暂不生效   ·   "+reason;hint=RelicRed;}
            else note=Gear.Row(row).name+"   第 "+(dest%4+1)+" 孔   ·   "+(PouchAt(dest)==0?"可生效":"换下「"+Token(PouchAt(dest)).name+"」");
            if(RuneButton(a.price==0?"初始绑定":"放到地上",x,y+305,159,52,false,a.price>0&&!PouchWaiting,18))PouchThrow(a,-1);
            string place=a.Core?foreign?"仅"+Titles[a.hero]+"可用":"换上核心":dest<0?"请点选目标孔":PouchAt(dest)==a.code?"已装同款":"装入第 "+(dest%4+1)+" 孔"+(reason!=""?" · 灰":"");
            if(RuneButton(DawnLocked?"招式结束后可装配":place,x+167,y+305,265,52,canInstall,canInstall))PouchInstall(a,dest);
        }
        RuneLine(x,y+237,433,RelicLine,.6f);
        ForgeText(note,x+3,y+241,431,58,17,hint,1,.52f,true,false,1.36f);
    }
    string TemperOutcome(int at,DawnItem gem,out bool caution){
        caution=!Gear.lit[at];
        if(caution)return "当前未生效  ·  淬炼后仍需换招或调整孔位";
        int row=at/4,start=GemPoints(row,gem.Family),end=start+gem.Next.value-gem.value;
        if(gem.Family=='c'){
            var original=Gear.Row(row).cd;
            float from=row==1?CoolD(original):DashD();
            float to=row==1?original*(1-Min(.5f,(S("CD")+end)*.01f)):Max(.8f,original*(1-end*.01f));
            caution=Abs(to-from)<.001f;
            if(caution)return "已到冷却下限  ·  本招暂时不会受益";
            return $"本招冷却   {from:0.##} 秒   →   {to:0.##} 秒";
        }
        if(start==gem.value)return "";
        var unit=gem.Family=='n'?"":"%";
        return $"本行同类合计    ＋{start}{unit}    →    ＋{end}{unit}";
    }
    void PouchForge(float x,float y){
        bool hole=_pouchPreview==1;
        int at=_dawnInspect,row=at/4;
        var tool=Token(hole?"awl":"mallet");
        DawnItem gem=Token(_pouchBefore);
        bool valid=at>=0&&at<16&&(hole?at==NextHole(row):gem?.Next!=null&&PouchAt(at)==_pouchBefore);
        if(!valid){_pouchPreview=0;DawnSay("目标已变化，请重新选择");return;}
        int count=Gear.pack[tool.code];
        bool ok=count>0&&!DawnLocked&&!PouchWaiting;
        RelicItem(tool,x-3,y+4,98);
        ForgeText(hole?"刻印开孔":"余烬淬炼",x+110,y+14,315,49,30,RelicText,1,2);
        ForgeText(DawnLines[row]+"   /   "+Gear.Row(row).name+"    第 "+(at%4+1)+" 孔",x+111,y+63,320,30,17,RelicBrass,1);
        RuneLine(x,y+105,434,RelicBrass);
        for(int j=0;j<2;j++){
            float left=x+6+j*245;
            var stone=hole?null:j==0?gem:gem.Next;
            if(hole){
                if(j==0)ForgeImage("lock",left+71,y+131,44,44,.76f);
                else Jewel(8,left+57,y+117,72);
            }
            else RelicItem(stone,left+53,y+110,80);
            ForgeText(hole?(Gear.open[row]+j)+" / 4 孔":stone.name,left,y+189,184,28,18,hole?RelicText:GemColor(stone.rank));
            if(!hole)ForgeText(stone.tag,left,y+216,184,26,16,j==1?RelicLight:RelicAsh);
        }
        ForgeText("→",x+178,y+126,80,58,33,RelicBrass);
        string line=count==0?"缺少"+tool.name+"，在各地行商处寻找。":
            "消耗 "+tool.name+" ×1    ·    持有 "+count+"    →    "+(count-1);
        bool caution=false;
        string feedback=hole?"":TemperOutcome(at,gem,out caution);
        if(feedback!=""){
            ForgeText(feedback,x,y+242,433,28,16,caution?RelicRed:RelicLight);
            ForgeText(line,x,y+270,433,28,16,count==0?RelicRed:RelicBrass);
        }else ForgeText(line,x,y+248,433,40,18,count==0?RelicRed:RelicBrass);
        if(RuneButton("取消",x,y+305,134,52,false,!PouchWaiting))PouchSelect(hole?16+row:at);
        bool near=count==0&&!_dawnSchool&&DawnNear()>=0&&DawnStock(DawnNear(),tool,role)&&!Gear.sold.Contains(DawnSku(DawnNear(),tool.code));
        string button=near?"在行商处查看":count==0?"需要"+tool.name:DawnLocked?"招式结束后可用":hole?"消耗并开孔":"消耗并淬炼";
        if(RuneButton(button,x+141,y+305,291,52,ok||near,ok||near)){
            if(near){VisitPage(Leaf.Stall);if(AtStall)StallStock(row,tool);}
            else if(hole)PouchSend(DawnOp.Unlock,row,at%4,at,0);
            else PouchSend(DawnOp.Temper,at,gem.code,at,gem.Next.code);
        }
    }
}
