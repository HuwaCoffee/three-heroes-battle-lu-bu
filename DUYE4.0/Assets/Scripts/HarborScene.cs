using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    static readonly string[] PortTabs={"归港","信物匣","赐福图鉴","航海志","送灯航线"};
    static readonly XY[] PortAnchors={
        new(.080f,.725f),new(.352f,.790f),new(.598f,.575f),
        new(.141f,.325f),new(.631f,.335f),new(.393f,.105f)
    };
    static readonly XY[] PortLabels={
        new(.158f,.617f),new(.379f,.674f),new(.555f,.678f),
        new(.153f,.416f),new(.605f,.430f),new(.391f,.262f)
    };
    float PortWidth=>Min(W,1740);
    float PortLeft=>cx-PortWidth*.5f+41;
    float PortRight=>cx+PortWidth*.5f-41;
    float PortPanel=>PortRight-442;
    float PortTop=>cy-331;
    float PortSpan=>PortPanel-PortLeft-36;
    XY PortPoint(XY uv){
        float height=PortWidth*941f/1672f;
        return new XY(cx+(uv.x-.5f)*PortWidth,cy+18+(uv.y-.5f)*height);
    }
    XY PortLabelAt(int i){
        var at=PortPoint(PortLabels[i]);
        at.x=Min(at.x,PortPanel-104);
        return at;
    }
    void PortLandscape(){
        var corner=PortPoint(Vector2.zero);
        float width=PortWidth,height=width*941f/1672f;
        if(!_portSky)_portSky=Resources.Load<Texture2D>("WhiteSail");
        Box(0,0,W,H,Ink(0x050b12));
        if(_portSky)RectTex(corner.x,corner.y,width,height,Color.white,_portSky,0,0,1,1);
        Fade(corner.x,corner.y,width,128,Ink(0x050b12),A(wBlack,0),true);
        Fade(corner.x,corner.y+height-180,width,180,A(wBlack,0),Ink(0x050b12),true);
        if(corner.x>0){
            Fade(corner.x,corner.y,108,height,Ink(0x050b12),A(wBlack,0));
            Fade(corner.x+width-108,corner.y,108,height,A(wBlack,0),Ink(0x050b12));
        }
        Box(0,0,W,H,A(wBlack,_portTab==0?.12f:.71f));
        Fade(0,0,W,cy-234,Ink(0x050b12,.94f),A(wBlack,0),true);
        Fade(0,cy+168,W,H-cy-168,A(wBlack,0),Ink(0x050b12,.97f),true);
        Fade(PortPanel-123,0,W-PortPanel+123,H,A(wBlack,0),Ink(0x040910,.82f));
        if(_portTab!=0)return;
        WBegin();
        for(int i=0;i<6;i++){
            Relic item=(Relic)(i+1);
            if(!PortHas(_port.lights,item))continue;
            var p=PortPoint(PortAnchors[i]);
            float pulse=.79f+.14f*Sin(clock*2+i)+.05f*Sin(clock*7+i);
            if(i==5){
                float y=Sin(clock*.32f)*56+40;
                var reach=new XY(PortPanel-p.x+95,y);
                WVertex(p+XY.up*3,A(gold,.55f));WVertex(p+reach-XY.up*68,A(gold,0));
                WVertex(p+reach+XY.up*68,A(gold,0));WVertex(p-XY.up*3,A(gold,.55f));
            }
            WGlow(p,89+6*pulse,A(Ink(0xff9b42),pulse*.62f));
            WGlow(p,26,A(gold,.85f));
            WStar(p,19*pulse,33*pulse,paper);
            WStar(p,6,10,wWhite);
            if(!PortHas(_port.Letters,item))continue;
            for(int j=0;j<10;j++){
                float life=Repeat(.203f*j+clock*(.088f+j*.004f),1);
                var d=new XY(44*Sin(6*j+2*life+i),-life*78);
                WStar(p+d,2.5f,3.8f,A(gold,Sin(PI*life)*.9f));
            }
        }
        // The final page of the harbour story is visible on the landscape.
        if(_port.Letters==PortAll){
            for(int j=0;j<27;j++){
                var p=PortPoint(new XY(.05f+.60f*Repeat(.273f*j,1),.11f+Repeat(j*.71f,.61f)));
                float u=Repeat(clock*(.03f+j%4*.008f)+j*.068f,1);
                p.y+=64-116*u;p.x+=19*Sin(j+u*PI);
                WGlow(p,14,A(gold,.4f*Sin(PI*u)));WStar(p,2.6f,5,A(paper,Sin(PI*u)));
            }
        }
        GL.End();
    }
    void PortScreen(){
        if(_port==null)return;
        if(_portDawn){PortDawnScreen();return;}
        PortLandscape();
        float left=PortLeft,right=PortRight,top=cy-431;
        WOneLine("白帆渡",left,top,232,74,48,ivory,1,true);
        WOneLine($"港灯  {PortCount(_port.lights)} / 6    ·    回信  {PortCount(_port.Letters)} / 6",left+183,top+16,335,51,20,wWarm,1);
        for(int i=0;i<PortTabs.Length;i++){
            float x=right-(PortTabs.Length-i)*151;
            bool hot=Hot(x,top+8,148,65),on=i==_portTab;
            if(on||hot){
                Fade(x+4,top+10,140,59,A(wWarm,0),A(wWarm,on?.16f:.09f),true);
                Box(x+4,top+68,140,2,on?wWarm:wSoft);
                Diamond(x+74,top+69,8,on?wWarm:wSoft);
            }
            WOneLine(PortTabs[i],x+3,top+8,142,60,23,on?wWarm:hot?wWhite:wSilver,0,on);
            if(i==4&&_port.Letters!=0&&_port.banners==0&&!on)Diamond(x+134,top+24,9,wWarm);
            if(Tap(hot))PortPage(i);
        }
        Fade(left,top+79,right-left,1.2f,A(wWarm,.55f),A(wEdge,.38f));
        switch(_portTab){
            case 0:PortDocks();PortStoryPane();break;
            case 1:PortCase();PortStoryPane();break;
            case 2:PortCodex();break;
            case 3:PortJournal();break;
            case 4:PortShipping();break;
        }
        PortFooter();
    }
    void PortDocks(){
        for(int i=0;i<6;i++){
            var item=(Relic)(i+1);var data=Story(item);
            var at=PortLabelAt(i);var anchor=PortPoint(PortAnchors[i]);
            bool owned=PortHas(_port.lights,item),on=item==_portSelected;
            bool fresh=PortHas(_port.unread,item);
            bool hot=Hot(at.x-86,at.y-26,172,52)||Hot(anchor.x-38,anchor.y-35,76,70);
            var tone=on||hot?wWarm:owned?data.tint:wSilver;
            WBegin();
            WEdge(anchor,at,3.5f,A(wBlack,.86f));WEdge(anchor,at,1.2f,A(tone,.82f));
            WGlow(anchor,24,A(tone,on?.62f:.31f));
            WArc(anchor,8,1.3f,tone);WStar(anchor,4,6,owned?gold:wWhite);
            if(on){WArc(anchor,13+Repeat(clock*.57f,1)*15,1.6f,A(tone,1-Repeat(clock*.57f,1)));}
            GL.End();
            float x=at.x-81,y=at.y-22;
            Box(x-2,y-2,166,49,A(wBlack,.73f));Box(x,y,162,45,on?Ink(0x553c28,.97f):A(wPanel,.93f));
            Frame(x,y,162,45,A(tone,on||hot?1:.67f),on?2:1);
            if(on)Box(x+4,y+4,2,37,gold);
            if(PortTask()==item&&!owned)Pin(x+146,y+23,12,wGlow);
            if(owned)PortIcon(item,x+26,y+22,34);
            else WOneLine("0"+(i+1),x+9,y+1,40,43,17,tone,0,true);
            WOneLine(data.place,x+47,y,98,45,21,tone,1,true);
            if(fresh){Diamond(x+155,y+1,15,coal);Diamond(x+155,y+1,10,gold);}
            if(owned&&PortCarried==item)Pin(x+146,y+23,13,wWarm);
            if(Tap(hot))PortSelect(item);
        }
        float x0=PortLeft,y0=cy+258;
        Fade(x0-18,y0-20,PortSpan+24,98,A(wBlack,.85f),A(wBlack,0));
        string goal=_port.quiet?"指引已隐藏，仍可完成委托":PortOrderFocus?"送灯  ·  "+PortOrder.name:
            _port.want>0?"追踪赐福  ·  "+RewardName(PortRewardIndex(_port.want)):
            _port.lights==PortAll?PortClosing(_port.Seals,_port.Letters):
            "下一盏  ·  "+Story(PortTask()).quest;
        bool quilt=_port.banners!=0;
        WOneLine(goal,x0+5,y0-5,PortSpan-(quilt?441:224),40,22,wWarm,1,true);
        if(quilt&&Btn(PortFinished?"天亮那班船    C":"百家帆  "+PortWoven+"/6    C",
            x0+PortSpan-424,y0-7,216,PortFinished&&!_port.patchwork,44))PortOpenDawn();
        bool hotGuide=Hot(x0+PortSpan-203,y0-8,197,41);
        WOneLine(_port.quiet?"H   开启指引":"H   隐藏指引",x0+PortSpan-201,y0-5,191,40,18,hotGuide?wWarm:wSilver,2);
        if(Tap(hotGuide))PortGuideToggle();
        string tip=PortOrderFocus?"去"+Isles[PortOrder.load].name+"领奖接灯。两处目的地任选一处，按 V 交灯。":
            _port.Letters!=0?"每封回信开启一条送灯航线。选一个目的地，把帆纹带回码头。":
            _port.lights==PortAll?"完成任意一件信物的回信要求，即可接取对应航单。":"同一局内完成委托就能点灯。所有委托同时生效，战败也保留。";
        WOneLine(tip,x0+5,y0+33,PortSpan-20,30,17,wSilver,1);
    }
    void PortCase(){
        float l=PortLeft,top=PortTop,w=PortSpan;
        WOneLine("每位英雄可带一件信物",l,top,w,53,30,wWhite,1,true);
        bool reserve=PortInField&&_inRoom&&PortCarried==Relic.None&&_port.Equipped(_portHero)!=Relic.None;
        WOneLine(reserve?"中途补位，本局空手。已选信物留到下次出征。":PortInField?"本局信物已锁定，回港后可以更换。":"信物不会消耗，随时可以在出征前更换。",l,top+52,w,31,18,wSilver,1);
        float cell=(w-32)/3;
        for(int i=0;i<6;i++){
            float x=l+i%3*(cell+16),y=top+105+(i/3)*264,mid=x+cell*.5f;
            var item=(Relic)(i+1);var d=Story(item);
            bool hot=Hot(x,y,cell,246),on=item==_portSelected,have=PortHas(_port.lights,item);
            bool wearing=PortCarried==item;
            Color tone=have?d.tint:wSoft;
            WPaper(x,y,cell,246,on?wWarm:hot?wSilver:have?A(tone,.79f):wEdge,on);
            WBegin();WGlow(new XY(mid,y+92),98,A(tone,have?.27f:.10f));GL.End();
            PortIcon(item,mid,y+87,128,have?1:.52f);
            WOneLine("0"+(i+1),x+13,y+10,42,30,15,tone,1);
            if(PortHas(_port.unread,item))Pin(x+cell-24,y+24,14,wWarm);
            WOneLine(d.name,x+8,y+155,cell-16,43,24,have?wWhite:wSilver,0,true);
            string sub=!have?d.place+"  ·  未点灯":wearing?Titles[_portHero]+"  ·  携带中":
                PortHas(_port.letters[_portHero],item)?"已留印记":PortInField?"归港后可带":"可携带";
            WOneLine(sub,x+6,y+197,cell-12,33,17,wearing?gold:tone);
            if(wearing)Box(x+6,y+240,cell-12,3,gold);
            if(Tap(hot))PortSelect(item);
        }
        WOneLine("数字键 1 至 6 选择    ·    "+(PortInField?"L 返回远征":"E 携带或卸下")+"    ·    Tab 切换页面",l,top+633,w,32,16,wSoft,1);
    }
    // Balance short Chinese paragraphs. The shared label renderer otherwise
    // leaves closing punctuation alone on a line at 720p and some DPI scales.
    void PortParagraph(string message,float x,float y,float width,float height,int size,Color tone){
        float weight=0;
        float UnitWidth(char ch)=>ch<=127?.53f:1;
        foreach(char ch in message)weight+=UnitWidth(ch);
        int lines=Clamp(CeilToInt(weight*size/(width-5)),1,Max(1,RoundToInt(height/(1.38f*size))));
        float line=Min(height/lines,size*1.43f);
        int start=0;
        for(int n=0;n<lines;n++){
            int stop=message.Length;
            if(n+1<lines){
                float aim=weight/(lines-n),best=float.MaxValue,cur=0;
                for(int j=start;j<message.Length-1;j++){
                    cur+=UnitWidth(message[j]);
                    if(cur>aim+3)break;
                    if("，。、”！？%）".IndexOf(message[j+1])>=0||"“（".IndexOf(message[j])>=0)continue;
                    float error=Abs(aim-cur);
                    if("，。！？".IndexOf(message[j])>=0)error-=1.7f;
                    if(message[j]<128&&message[j+1]<128&&message[j]!=' ')error+=3;
                    if(cur*size>width)error+=2;
                    if(error<best){stop=j+1;best=error;}
                }
            }
            var row=message.Substring(start,stop-start).Trim();
            WOneLine(row,x,y+(height-lines*line)*.5f+n*line,width,line,size,tone,1);
            for(int i=start;i<stop;i++)weight-=UnitWidth(message[i]);
            start=stop;
        }
    }
    string PortProgress(Relic focus){
        var t=wh.port;
        return focus switch{
            Relic.Mold=>"本局还没有领取普通营地的补给。",
            Relic.Compass=>(t.Has(PortFact.Tower)?"已瞭望":"未瞭望")+"    /    "+(t.Has(PortFact.Shrine)?"已领取赐福":"未领取神殿赐福"),
            Relic.Flask=>$"已到不同教堂补给  {PortCount(t.churches)} / 2",
            Relic.Clasp=>(t.Has(PortFact.Opening)?"已命中破绽":"未命中破绽")+"    /    "+(t.Has(PortFact.Elite)?"已领奖":"未领精英或要塞补给"),
            Relic.Bell=>wild.phase>1?"本局首夜已过，下次出征可再试。":t.Has(PortFact.FirstStrike)?"已命中，守住这一夜。":"尚未命中首夜首领。",
            _=>t.Has(PortFact.FinalStrike)?"已命中，打赢决战。":"尚未命中最终首领。"
        };
    }
    string PortMasteryLine(){
        var t=wh.port;
        if(t.Mastered)return "本局已达成回信要求。";
        return t.held switch{
            Relic.Mold=>t.Has(PortFact.Flipped)?"已用铸模，还需在工坊领取补给。":"买任一专属宝石时自动抵扣 10 C。",
            Relic.Compass=>(t.Has(PortFact.Flipped)?"已借潮":"未借潮")+"    /    "+(t.Has(PortFact.Double)?"已取双重":"未取双重"),
            Relic.Bell=>$"已回响 {t.procs} 次    /    "+(t.Has(PortFact.NightUse)?"夜间已触发":"还需夜间触发"),
            Relic.Lantern=>$"折返治疗 {t.procs} 次，守夜或决战中还需一次。",
            _=>$"已触发 {t.procs} / 2 次"
        };
    }
    void PortStoryPane(){
        var k=_portSelected;
        var d=Story(k);
        bool have=PortHas(_port.lights,k),marked=PortHas(_port.letters[_portHero],k);
        bool worn=PortCarried==k;
        float x=PortPanel,y=PortTop,mid=x+221;
        Color tone=d.tint;
        WPaper(x,y,442,662,have?tone:wEdge);
        WOneLine(d.place+"   /   "+(have?"已点灯":"等待点灯"),x+30,y+20,380,33,19,have?tone:wSilver,0,true);
        XY p=new(mid,y+125);
        WBegin();WGlow(p,113,A(tone,.28f));
        WArc(p,72,1,A(tone,.46f));WArc(p,77,1,A(tone,.63f),.17f,PI-.34f);
        WArc(p,77,1,A(tone,.63f),PI+.17f,PI-.34f);
        for(int i=-1;i<=1;i+=2)WStar(p+XY.right*(77*i),8,4,tone);
        GL.End();
        PortIcon(k,mid,y+124,131);
        WOneLine(d.name,x+19,y+204,404,51,32,wWhite,0,true);
        PortParagraph(d.rule,x+32,y+256,378,80,19,wSilver);
        Ornament(mid,y+346,386,A(tone,.75f));
        string title=!have?"委托  ·  "+d.quest:marked?"来信  ·  "+d.place:"回信  ·  "+Titles[_portHero];
        WOneLine(title,x+32,y+360,378,38,22,wWarm,1,true);
        PortParagraph(have?marked?d.reply:d.challenge:d.instruction,x+32,y+402,378,83,19,wWhite);
        if(!have)PortParagraph(PortInField?PortProgress(k):d.intro,x+32,y+486,378,78,17,PortInField?wGlow:wSilver);
        else{
            PortParagraph(PortInField&&worn?PortMasteryLine():PortHeroTip(k,_portHero),x+32,y+485,378,58,17,wSilver);
            for(int i=0;i<3;i++){
                bool earned=PortHas(_port.letters[i],k);
                Pin(x+44+i*126,y+563,11,earned?tone:wEdge);
                WOneLine(PortSigils[i]+(earned?"  已留印":"  未留印"),x+60+i*126,y+548,100,30,16,earned?wWarm:wSoft,1);
            }
        }
        string action=have?PortInField?worn?"本局携带中":"归港后可更换":PortLocked?"已准备，已锁定":worn?"卸下信物    E":"带上信物    E":
            _port.guide==(int)k?"恢复自动指引    E":"追踪委托    E";
        bool ship=have&&PortHas(_port.Letters,k);
        if(Btn(action,x+31,y+589,ship?213:380,have&&!worn&&!PortLocked&&!PortInField||!have&&_port.guide!=(int)k,51))PortAction();
        if(ship&&Btn("查看航线",x+254,y+589,157,worn&&!PortInField,51)){
            _portSailing=(int)k;_portDistant=_port.order==(int)k&&_port.planFar;PortPage(4);
        }
    }
    void PortFooter(){
        float x=PortLeft,y=cy+356,w=PortRight-PortLeft;
        Fade(x,y-7,w,1.5f,A(wWarm,.58f),A(wEdge,.7f));
        if(Btn(_portDetailed?"列表   Esc":"返回   Esc",x,y+14,157,false,54)){
            if(_portDawn)PortCloseDawn();else if(_portDetailed)_portDetailed=false;else ClosePort();return;
        }
        float left=x+187;
        if(_inRoom||PortInField)WOneLine("我的英雄    "+Titles[_portHero],left,y+14,287,54,20,ivory,1,true);
        else for(int i=0;i<3;i++){
            float u=left+i*122;
            bool hover=Hot(u,y+14,120,54),on=i==_portHero;
            WOneLine(Titles[i],u,y+13,119,54,20,on?gold:hover?ivory:wSoft,0,on);
            if(on)Ornament(u+60,y+64,105,ochre);
            if(Tap(hover))_portHero=i;
        }
        float a=left+(_inRoom||PortInField?270:384),span=PortRight-a-308;
        string label=PortCarried==Relic.None?"未携带信物":"已携带  ·  "+PortName(PortCarried);
        if(_portPreview)label=(_portDawn?"单人预览  ·  不存档":"单人预览  ·  不存档    /    C   看百家帆");
        if(PortInField&&_inRoom)label="联机不会暂停    /    "+label;
        bool alert=_portStore.status!="";
        if(alert)label=_portStore.status;
        else if(clock<_portHintUntil&&_portHint!="")label=_portHint;
        WOneLine(label,a,y+15,span,51,19,alert?wWarm:wGlow,1);
        string start=PortInField?"返回远征":_inRoom?"返回队伍":mode==Mode.Title?"前往选角":mode==Mode.Roster?"出征":"再次出征";
        if(Btn(start+"    Enter",PortRight-286,y+11,286,true,60))PortStart();
    }
}
