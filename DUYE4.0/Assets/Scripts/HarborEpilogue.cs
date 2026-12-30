using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // One cloth per family, not a count of trips. Old saves need no conversion:
    // if the only unlocked landing is the far one, it wins even without a bit.
    static int PortShoreMask(int banners,bool far){
        int mask=0;
        for(int i=0;i<6;i++)if((banners&(1<<(2*i+(far?1:0))))!=0)mask|=1<<i;
        return mask;
    }
    static int PortFamilies(int banners)=>PortShoreMask(banners,false)|PortShoreMask(banners,true);
    static int PortCloth(int flags,int far,int order){
        int pair=(flags>>(2*order-2))&3;
        if(pair==0)return 0;
        return PortSkin(order,pair==2||pair==3&&(far&(1<<(order-1)))!=0);
    }
    int PortCloth(int order)=>PortCloth(_port.banners,_port.farCloth,order);
    int PortWoven=>PortCount(PortFamilies(_port.banners));
    bool PortFinished=>PortFamilies(_port.banners)==PortAll;
    string PortBoatName=>_port.patchwork?"百家帆":PortSkinName(_port.trim);
    bool PortShowEnding=>wh!=null&&wh.port.newSail&&wh.port.reported&&!PortInField;
    Texture2D _portDawnSky;
    bool _portDawn;
    int _portPiece=1;
    static readonly string[] PortDawnLines={
        "教堂还留着最后一块炭。今早，铁匠拿它烤了六张饼，热乎乎地塞进船舱。",
        "桥头传来哒哒的马蹄声。最先过桥的那辆药车，今天载了一车来送行的人。",
        "瞭望手合上了潮汐表。先前挤在港里的十七条小艇，今天排着队往外走。",
        "船匠又把船底削浅了一寸。他想让最小的女儿也看看礁石后面的海。",
        "西塔来人送了一把新叶。船夫舍不得泡茶，把它们夹进了航海志。",
        "冰下开的白花到了港口。药师把第一朵别在了船头，好让风把种子吹得远些。",
        "东塔捎来一张字条。上面只有四个字，晚饭等你。",
        "那支小队也来送船了。第七封回信的落款，原来是六个挤在一起的名字。",
        "钟声响了三下。两岸的窗一扇扇推开，窗台上晾着昨晚洗好的渔网。",
        "两座钟先后响起。守钟人裹着大衣，还在长椅上睡。谁都没叫醒他。",
        "石阶上的脚印一直通到码头。有人带了两双新鞋，一双给你，一双留在船上。",
        "海图外的那条船回来了。认出桅杆上的灯，岸上有人把帽子抛到了天上。"
    };
    void PortOpenDawn(){
        _portDawn=true;_portHint="";_portDetailed=false;pendingClick=null;
        _portPiece=_portTab==4?_portSailing:wh!=null&&wh.port.delivery!=0?PortFamily(wh.port.delivery):
            PortCloth((int)_portSelected)>0?(int)_portSelected:Max(1,(int)PortFirst(PortFamilies(_port.banners)));
    }
    void PortCloseDawn(){
        _portDawn=false;_portHint="";pendingClick=null;click=false;
    }
    bool PortCanRestitch=>!PortInField&&!PortLocked&&((_port.banners>>(2*_portPiece-2))&3)==3;
    void PortStitchAction(){
        int chosen=PortCloth(_portPiece);
        if(!PortCanRestitch){
            // Reviewing a missing piece takes you to its route, never signs it.
            _portSailing=_portPiece;
            _portDistant=_port.order==_portPiece?_port.planFar:chosen>0&&chosen%2==1;
            PortCloseDawn();PortPage(4);return;
        }
        _port.farCloth^=1<<(_portPiece-1);
        PortSave();Play("Choose",.49f,1.04f+.04f*_portPiece);
        PortPrompt("已换成"+PortSkinName(PortCloth(_portPiece))+"，两岸帆纹都保留。");
    }
    void PortWearPatchwork(){
        if(PortInField||PortLocked){PortPrompt("回港并取消准备后可更换。");return;}
        if(!PortFinished){PortPrompt("每条航线至少送达一岸，就能挂上百家帆。");return;}
        _port.patchwork=!_port.patchwork;
        PortSave();PortPrompt("下次出征  ·  "+PortBoatName);Play("Choose",.56f,1.18f);
    }
    void PortDawnInput(){
        if(Key(KeyCode.Escape)||Key(KeyCode.C)||Key(KeyCode.Tab)){PortCloseDawn();return;}
        if(Key(KeyCode.E)){PortStitchAction();return;}
        if(Key(KeyCode.R)){PortWearPatchwork();return;}
        if(Key(KeyCode.RightArrow)||Key(KeyCode.D))_portPiece=1+_portPiece%6;
        if(Key(KeyCode.LeftArrow)||Key(KeyCode.A))_portPiece=1+(_portPiece+4)%6;
        for(int j=0;j<6;j++)if(Key(KeyCode.Alpha1+j))_portPiece=j+1;
    }
    void PortDawnBackdrop(bool finished){
        float w=PortWidth,h=w*941f/1672f,l=cx-w*.5f;
        if(finished&&!_portDawnSky)_portDawnSky=Resources.Load<Texture2D>("HarborMorning");
        if(!finished&&!_portSky)_portSky=Resources.Load<Texture2D>("WhiteSail");
        var art=finished?_portDawnSky:_portSky;
        Box(0,0,W,H,Ink(0x050b12));
        if(art)RectTex(l,cy-h*.5f,w,h,Color.white,art,0,0,1,1);
        if(l>0){
            Fade(l,cy-h*.5f,96,h,Ink(0x050b12),A(wBlack,0));
            Fade(l+w-96,cy-h*.5f,96,h,A(wBlack,0),Ink(0x050b12));
        }
        Fade(l,cy-h*.5f,w,198,Ink(0x050b12,.96f),A(wBlack,0),true);
        Fade(l,cy+24,w,h*.5f-24,A(wBlack,0),Ink(0x050b12),true);
        Fade(PortPanel-128,0,W-PortPanel+128,H,A(wBlack,0),Ink(0x040910,.88f));
        // Drifting flecks are drawn in screen space. No combat RNG or timers.
        WBegin();
        for(int i=0;i<24;i++){
            float t=Repeat(i*.613f+clock*(.04f+.009f*(i%3)),1);
            XY p=new(PortLeft+35+(PortSpan-64)*Repeat(i*.379f,1)+Cos(t*5+i)*27,cy+109-340*t+70*Sin(i*14.7f));
            WGlow(p,11,A(gold,.42f*Sin(PI*t)));
            WStar(p,2,3,A(wWhite,.8f*Sin(PI*t)));
        }
        GL.End();
    }
    // Six stitched panels use the same dyes and hems as the canvas at the pier.
    void PortDawnSail(XY origin,bool finished){
        WBegin();
        XY Cloth(float u,float v)=>origin+new XY(
            (u-.5f)*(260-v*36)+8*Sin(PI*v),-92+170*v+13*Sin(PI*u)*(1f+v*.47f));
        Color line=Ink(0xb99464);
        WEdge(Cloth(-.10f,0),Cloth(1.10f,0),5,Ink(0x785340));
        WEdge(Cloth(-.10f,0)-XY.up,Cloth(1.10f,0)-XY.up,1.5f,line);
        for(int i=0;i<6;i++){
            int part=PortCloth(i+1);
            Color fabric=part>0?PortCanvas(part):wSlate;
            Color hem=part>0?PortThread(part):wEdge;
            float a=i/6f,b=(i+1)/6f;
            for(int j=0;j<10;j++){
                float s=j*.1f,t=(j+1)*.1f;
                WFace(Cloth(a,s),Cloth(b,s),Cloth(b,t),Cloth(a,t),Color.Lerp(fabric,wBlack,.22f*Sin(s*PI)));
                WEdge(Cloth(a,s),Cloth(a,t),1.7f,A(wBlack,.5f));
                WEdge(Cloth(b,s),Cloth(b,t),1.1f,A(hem,.44f));
                if(j%2==0)WEdge(Cloth(a+.014f,s+.02f),Cloth(a+.014f,s+.081f),1.3f,A(hem,.64f));
            }
            WEdge(Cloth(a,.96f),Cloth(b,.96f),2,hem);
            WEdge(Cloth(a,1),Cloth(b,1),2,hem);
            if(part>0)WStar(Cloth((a+b)/2,.86f),5,7,hem);
            if(i+1==_portPiece)WStar(Cloth((a+b)/2,-.063f),6,7,gold);
        }
        if(finished){
            XY p=Cloth(.5f,.424f);
            WArc(p,44,44,A(wBlack,.37f));WArc(p,47,1.6f,gold);WArc(p,44,1.2f,wWhite);
            for(int j=0;j<6;j++){
                float r=PI*j/3-PI*.5f;
                WFace(p,p+WDir(r-.49f)*14,p+WDir(r)*40,p+WDir(r+.49f)*14,j%2==0?wWarm:wWhite);
            }
            WArc(p,7,7,wPanel);WArc(p,4,4,gold);
        }
        GL.End();
    }
    void PortDawnScreen(){
        float x=PortLeft,y=PortTop,span=PortSpan,right=PortPanel;
        bool complete=PortFinished;
        PortDawnBackdrop(complete);
        WOneLine(complete?"白帆渡    /    尾声":"白帆渡    /    缝帆",x,cy-423,422,47,21,wWarm,1,true);
        WOneLine(complete?"天亮那班船":"还差几块帆布",x,cy-378,740,81,49,ivory,1,true);
        if(Btn("收起    C",PortRight-164,cy-410,164,false,49)){PortCloseDawn();return;}
        float lower=cy+94;
        Fade(x-24,lower-21,span+45,277,A(wBlack,0),A(wBlack,.90f),true);
        string first=complete?"往常这个时辰，老船夫要把码头上的人来回数上三遍。":"有人把一块帆布送到了码头。布角绣着你停过的地方。";
        if(_port.banners==0)first="船夫铺开一面旧帆。上面的六处破洞，刚好能补进六家的布。";
        string second=complete?"今天只数了一遍。他把帽子一摘，笑了。“都在。解缆吧。”":"六条航线各送到一岸，天亮就能开船。近岸和远航都算。";
        WOneLine(first,x,lower,span,38,22,ivory,1,true);
        WOneLine(second,x,lower+39,span,40,22,wWhite,1,true);
        float step=span/6;
        for(int i=0;i<6;i++){
            float l=x+step*i,t=lower+102,w=step-7;
            int id=PortCloth(i+1);
            bool selected=i+1==_portPiece,hot=Hot(l,t,w,132);
            Color accent=selected?wWarm:id!=0?wGlow:wSoft;
            Box(l,t,w,132,A(wBlack,.88f));
            Fade(l,t,w,132,A(accent,selected?.28f:hot?.17f:.04f),A(accent,.01f),true);
            if(selected)Frame(l,t,w,132,gold,1.6f);
            WOneLine((i+1).ToString(),l+9,t+7,21,27,15,accent,1);
            var p=new XY(l+w*.5f,t+44);
            if(id>0)PortFlag(id,p,30,true);
            else PortIcon((Relic)(i+1),p.x,p.y,51,.54f);
            WOneLine(Ferries[i].name,l+4,t+75,w-8,28,17,wWhite,0,true);
            WOneLine(id==0?"未缝上":PortSkinName(id),l+4,t+103,w-8,25,16,accent);
            if(Tap(hot))_portPiece=i+1;
        }
        WPaper(right,y,442,662,complete?wWarm:wEdge);
        float a=right+30;
        WOneLine("百家帆",a,y+16,166,53,30,ivory,1,true);
        WOneLine("已缝  "+PortWoven+" / 6"+(_port.patchwork?"   ·   已挂帆":""),a+145,y+23,237,41,18,wWarm,2);
        PortDawnSail(new XY(right+221,y+198),complete);
        int idNow=PortCloth(_portPiece);
        var route=Ferries[_portPiece-1];
        bool ready=PortHas(_port.Letters,(Relic)_portPiece);
        string at=idNow==0?route.name+"   ·   尚未送达":Isles[route.Site(PortGold(idNow))].name+"   ·   "+PortSkinName(idNow);
        WOneLine(at,a,y+311,382,43,23,wWarm,1,true);
        string note=idNow!=0?complete?PortDawnLines[idNow-1]:route.Story(PortGold(idNow)):ready?route.manifest:
            "先收到"+Story((Relic)_portPiece).place+"的回信，就可以接取这条航线。谁收到都算。";
        PortParagraph(note,a,y+359,382,93,19,wWhite);
        WOneLine("1 至 6 选布    ·    两岸都去过就能换布",a,y+451,382,34,17,wSilver,1);
        string act=PortCanRestitch?"换成"+PortSkinName(PortSkin(_portPiece,idNow%2==1))+"    E":"查看这条航线    E";
        if(Btn(act,a,y+497,382,false,50)){PortStitchAction();return;}
        if(!complete)WOneLine("还有 "+(6-PortWoven)+" 家在等灯。每家缝一块。",a,y+577,382,45,18,wSilver);
        else if(PortInField||PortLocked)WOneLine("回港并取消准备后可以换帆。",a,y+577,382,45,18,wSilver);
        else if(Btn(_port.patchwork?"卸下百家帆    R":"挂上百家帆    R",a,y+574,382,true,54))PortWearPatchwork();
        PortFooter();
    }
}
