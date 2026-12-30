using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    static readonly Color[] PortDyes={Ink(0xa94d28),Ink(0x187378),Ink(0x43763d),Ink(0x38588a),Ink(0x69488e),Ink(0xab7127)};
    static Color PortDye(int trim)=>PortDyes[PortFamily(trim)-1];
    static int PortRays(int trim)=>PortFamily(trim)+3;
    static bool PortGold(int trim)=>(trim&1)==0;
    static Color PortCanvas(int trim)=>PortGold(trim)?Color.Lerp(PortDye(trim),wBlack,.39f):PortDye(trim);
    static Color PortThread(int trim)=>PortGold(trim)?wWarm:wWhite;
    void PortFlag(int trim,XY at,float side,bool unlocked){
        var baseColor=unlocked?PortCanvas(trim):wSlate;
        var edge=unlocked?PortThread(trim):wEdge;
        WBegin();
        XY P(float u,float v)=>at+new XY(u,v)*side;
        WFace(P(-.82f,-1),P(.82f,-1),P(.82f,.66f),P(0,1),baseColor);
        WFace(P(-.82f,-1),P(0,1),P(-.82f,.66f),P(-.82f,-1),baseColor);
        WFace(P(0,-1),P(.58f,-1),P(.58f,.70f),P(0,1),A(edge,.09f));
        WEdge(P(-.82f,-.97f),P(.82f,-.97f),2,edge);
        WEdge(P(-.82f,.65f),P(0,.99f),1.6f,edge);
        WEdge(P(0,.99f),P(.82f,.65f),1.6f,edge);
        XY c=P(0,-.11f);
        if(PortGold(trim))WArc(c,side*.64f,1.3f,edge);
        for(int i=0;i<PortRays(trim);i++){
            float a=2*PI*i/PortRays(trim)-PI/2;
            WFace(c,c+WDir(a-.37f)*(.26f*side),c+WDir(a)*(.56f*side),c+WDir(a+.37f)*(.26f*side),edge);
        }
        WArc(c,side*.14f,side*.14f,baseColor);GL.End();
    }
    void PortChart(Ferry f,float x,float y,float w){
        const float height=425;
        WPaper(x,y,w,height,wEdge);
        float mid=x+w*.5f;
        WBegin();
        XY Node(int i)=>new(mid+Isles[i].p.x*(w-156)/512f,y+209-Isles[i].p.z*.715f);
        for(int i=1;i<8;i++){
            WEdge(new(x+12,y+i*height/8),new(x+w-12,y+i*height/8),.8f,A(wEdge,.15f));
            WEdge(new(x+i*w/8,y+12),new(x+i*w/8,y+height-12),.8f,A(wEdge,.15f));
        }
        WArc(new(mid,y+206),165,1,A(wEdge,.24f));WArc(new(mid,y+206),118,1,A(wEdge,.15f));
        foreach(var road in WildRoads)WEdge(Node(road.a),Node(road.b),1.5f,A(wEdge,.40f));
        for(int i=0;i<Isles.Length;i++)WStar(Node(i),4,5,A(wSilver,.56f));
        for(int n=0;n<=1;n++){
            bool far=n==1;
            XY first=Node(f.load),last=Node(f.Site(far));
            Color tint=far?wWarm:wGlow;
            XY vec=last-first,bow=new XY(-vec.y,vec.x).normalized*(far?32:-32);
            XY Point(float a)=>first+vec*a+bow*Sin(a*PI);
            for(int i=0;i<26;i++){
                if(i%2!=0&&far!=_portDistant)continue;
                WEdge(Point(i/26f),Point((i+1)/26f),far==_portDistant?2.7f:1.8f,A(tint,.78f));
            }
            if(far==_portDistant){
                XY spark=Point(Repeat(clock*.27f,1));
                WGlow(spark,18,A(tint,.85f));WStar(spark,4,7,wWhite);
            }
        }
        GL.End();
        for(int j=0;j<3;j++){
            int i=j==0?f.load:f.Site(j==2);
            var p=Node(i);
            bool active=j==0||_portDistant==(j==2);
            Color tone=j==0?wWhite:j==1?wGlow:wWarm;
            WBegin();WGlow(p,34,A(tone,.31f));WSeal(p,17,tone,active);WSiteIcon(p,Isles[i].type,10,tone);GL.End();
            float l=p.x-70,t=p.y+(j==0?22:-55);
            if(t+32>y+height-6)t=p.y-55;
            Box(l,t,140,33,A(wBlack,.95f));
            WOneLine((j==0?"接灯":j==1?"近岸":"远航")+"  "+Isles[i].name,l+4,t,132,33,17,tone,0,active);
            if(j!=0&&Tap(Hot(l,Min(t,p.y-18),140,74)))PortPlanShore(j==2);
        }
    }
    void PortShipping(){
        float x=PortLeft,y=PortTop,w=PortSpan,right=PortPanel;
        float list=Min(262,w*.30f);
        WOneLine("选一条送灯航线",x,y,w,51,30,wWhite,1,true);
        WOneLine("帆纹  "+PortCount(_port.banners)+" / 12     船帆  "+PortBoatName,x+248,y+5,w-493,42,19,gold,2);
        if(Btn("百家帆  "+PortWoven+"/6    C",x+w-220,y,220,PortFinished&&!_port.patchwork,48)){PortOpenDawn();return;}
        string prompt=PortInField?"两岸选一处交灯。单人查看时暂停，联机时请找安全位置。":
            _port.order>0?"当前航单  ·  "+PortOrder.name+"      未送达可在下一局重新接灯。":
            "每封回信开启一条航线。每局送一盏灯，选一处靠岸。";
        WOneLine(prompt,x,y+51,w,33,18,wSilver,1);
        for(int i=0;i<6;i++){
            var key=(Relic)(i+1);
            float top=y+103+i*92;
            bool hot=Hot(x,top,list,83),on=_portSailing==i+1;
            bool ready=PortHas(_port.Letters,key);
            Color tint=on?wWarm:hot?wSilver:ready?Story(key).tint:wEdge;
            Box(x,top,list,83,A(wBlack,.85f));
            Fade(x,top,list,83,A(tint,on?.33f:.13f),A(tint,.04f));
            Box(x,top,3,83,tint);
            PortIcon(key,x+37,top+41,54,ready?1:.48f);
            WOneLine(Ferries[i].name,x+74,top+6,list-93,40,21,ready?wWhite:wSoft,1,true);
            string detail=!ready?"等待"+Story(key).place+"回信":_port.order==i+1?"送灯中":"帆纹  "+PortCount((_port.banners>>(i*2))&3)+" / 2";
            WOneLine(detail,x+74,top+43,list-81,32,17,tint,1);
            if(_port.order==i+1)Pin(x+list-19,top+24,14,gold);
            if(Tap(hot)){_portSailing=i+1;_portDistant=_port.order==_portSailing&&_port.planFar;}
        }
        var f=Ferries[_portSailing-1];
        float mx=x+list+20,mw=w-list-20;
        PortChart(f,mx,y+103,mw);
        WOneLine("先到"+Isles[f.load].name+"领取战利品，灯会自动跟上。",mx,y+540,mw,34,19,wWhite,1,true);
        WOneLine("近岸直接交灯，远航需先领当地战利品。白天靠近地标按 V。",mx,y+581,mw,31,17,wSilver,1);
        WOneLine("选岸只改指引，交灯后才定。战败保留已得帆纹。",mx,y+617,mw,31,17,wSilver,1);
        WPaper(right,y,442,662,wEdge);
        float l=right+29;
        WOneLine(f.name,l,y+18,383,53,29,ivory,1,true);
        PortParagraph(f.manifest,l,y+71,382,73,19,wSilver);
        for(int k=0;k<2;k++){
            bool far=k==1,on=far==_portDistant;
            int trim=PortSkin(_portSailing,far);
            bool earned=PortOwnedSkin(trim);
            float top=y+160+k*108;
            bool hot=Hot(l,top,382,96);
            Color tone=far?wWarm:wGlow;
            Box(l,top,382,96,A(tone,on?.17f:hot?.09f:.04f));
            if(on)Frame(l,top,382,96,A(tone,.81f),1.5f);
            PortFlag(trim,new(l+44,top+48),31,earned);
            WOneLine((far?"远航  ·  ":"近岸  ·  ")+Isles[f.Site(far)].name,l+88,top+9,270,39,21,tone,1,true);
            WOneLine(f.Name(far)+"   /   "+(!_port.patchwork&&_port.trim==trim?"已挂帆":earned?"已收藏":"尚未送达"),l+88,top+49,258,32,17,earned?wWhite:wSoft,1);
            if(Tap(hot))PortPlanShore(far);
        }
        int skin=PortSkin(_portSailing,_portDistant);
        bool owned=PortOwnedSkin(skin);
        PortParagraph(owned?f.Story(_portDistant):PortShoreAdvice[skin-1],l,y+378,382,83,18,owned?wWarm:wSilver);
        if(owned&&!PortInField&&!PortLocked){
            if(Btn((!_port.patchwork&&_port.trim==skin?"卸下":"挂上")+PortSkinName(skin)+"    R",l,y+475,382,false,46))PortWearSail(skin);
        }else WOneLine("帆纹会改变码头船帆和随行灯船的颜色。",l,y+475,382,46,17,wSoft);
        bool unlocked=PortHas(_port.Letters,(Relic)_portSailing);
        bool taken=_port.order==_portSailing;
        WOneLine("数字键选航线   ·   左右键选岸   ·   E 确认",l,y+535,382,36,16,wSoft);
        string word=PortInField?taken?"本局航线":"回港后可接单":!unlocked?"查看回信条件    E":taken?"取消航单    E":"接下航单    E";
        if(Btn(word,l,y+587,382,!PortInField&&unlocked&&!taken,51))PortSailingAction();
    }
}
