using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // All coordinates use Display's 1440 x 900 minimum canvas.
    static readonly Color wBlack=Ink(0x060b13), wPanel=Ink(0x0c1623),wSlate=Ink(0x25394c),
        wEdge=Ink(0x68849a),wSoft=Ink(0xa5bdcb),wSilver=Ink(0xd0e2ef),wWhite=Ink(0xf2faff),
        wGlow=Ink(0x87ebe6),wWarm=Ink(0xf5d599),wBlood=Ink(0xe85e6b),wLilac=Ink(0xc6b5ff);
    static readonly Color[] wSeatTone={Ink(0x8ce9f6),Ink(0xffd18c),Ink(0xb8f5ac)};
    static XY WDir(float a)=>new XY(Cos(a),Sin(a));
    void WBegin()
    {
        ink.mainTexture=Texture2D.whiteTexture;
        ink.SetPass(0);
        GL.Begin(GL.QUADS);
    }
    static void WVertex(XY p, Color c){GL.Color(c);Vertex(p.x,p.y,0,0);}
    static void WFace(XY a,XY b,XY d,XY e,Color c)
    {
        GL.Color(c);
        Vertex(a.x,a.y,0,0);Vertex(b.x,b.y,0,0);Vertex(d.x,d.y,0,0);Vertex(e.x,e.y,0,0);
    }
    static void WEdge(XY a,XY b,float size,Color c,float end=-1)
    {
        XY n=new XY(a.y-b.y,b.x-a.x).normalized*.5f;
        if(end<0)end=size;
        WFace(a+n*size,b+n*end,b-n*end,a-n*size,c);
    }
    static void WStar(XY p,float x,float y,Color c)
    {
        WFace(p-XY.right*x,p-XY.up*y,p+XY.right*x,p+XY.up*y,c);
    }
    static void WArc(XY p,float r,float thickness,Color inner,Color outer,float start=0,float span=2*PI,int n=48)
    {
        XY d=WDir(start);
        for(int j=1;j<=n;j++){
            XY u=WDir(start+j*span/n);
            WVertex(p+d*r,outer);WVertex(p+u*r,outer);
            WVertex(p+u*(r-thickness),inner);WVertex(p+d*(r-thickness),inner);
            d=u;
        }
    }
    static void WArc(XY p,float r,float thickness,Color c,float start=0,float span=2*PI,int n=48)
        =>WArc(p,r,thickness,c,c,start,span,n);
    static void WGlow(XY p,float r,Color c,int n=40)=>WArc(p,r,r,c,A(c,0),0,2*PI,n);
    static void WSeal(XY p,float radius,Color c,bool raised)
    {
        WArc(p,radius,radius,wPanel,wBlack,0,2*PI,36);
        WArc(p,radius,1.6f,c,0,2*PI,36);
        if(raised){
            WArc(p,radius-4,1,A(c,.48f),0,2*PI,36);
            for(int i=0;i<4;i++)WStar(p+WDir(i*PI*.5f)*radius,3,3,c);
        }
    }
    // A separate glass rim and moving meniscus leave the charge level readable without text.
    void WGlass(XY p,float r,float charge,Color tint,bool big)
    {
        charge=Clamp01(charge);
        bool ready=charge>=1;
        float t=clock*(big?1.65f:2.1f);
        WBegin();
        WGlow(p,r*1.8f,A(wBlack,.88f));
        if(ready)WGlow(p,r*1.68f,A(tint,.65f+.15f*Sin(t*1.8f)));
        WArc(p,r+8,11,wSlate,wBlack);
        WArc(p,r+6,1.2f,wEdge);
        WArc(p,r+4,3,wBlack,ready?tint:wSilver);
        WArc(p,r,r,Ink(0x203951),wBlack);
        int steps=big?72:48;
        float height=r*(1-2*charge);
        float waveSize=r*.047f*Clamp01(10*Min(charge,1-charge));
        XY tide=default,bottom=default;
        Color capColor=Color.Lerp(tint,wWhite,.22f);
        if(charge>0){
            for(int i=0;i<=steps;i++){
                float u=i*2f/steps-1f,limit=Sqrt(Max(0,1-u*u))*r;
                float level=height+waveSize*(Sin(t*2+u*5)+.59f*Sin(u*8-t));
                XY here=p+new XY(u*r,Clamp(level,-limit,limit));
                XY edge=p+new XY(u*r,limit);
                if(i>0){
                    float glare=.13f+.13f*Cos(4.7f*u-.4f*Sin(t));
                    var top=Color.Lerp(tint,wWhite,glare);
                    var deep=Color.Lerp(wBlack,tint,.20f+.35f*(1-u*u));
                    WVertex(bottom,deep);WVertex(edge,deep);WVertex(here,top);WVertex(tide,top);
                    if(!ready&&here.y<edge.y&&tide.y<bottom.y)WEdge(tide,here,2.4f,wWhite);
                }
                tide=here;bottom=edge;
            }
            for(int i=0;i<(big?13:7);i++){
                float a=Repeat(i*.34f+Sin(i*2.9f)*.2f,1)*1.6f-.8f;
                float b=(.85f-1.72f*Repeat(i*.121f+t*(.09f+i*.004f),1));
                if(a*a+b*b<.85f&&b*r>height+3)WStar(p+new XY(a,b)*r,.8f+i%3*.43f,1.65f+i%3*.53f,A(wWhite,.55f));
            }
        }
        WArc(p,r,r*.30f,A(wBlack,0),A(wBlack,.41f));
        WArc(p,r-3,1.35f,A(wWhite,.46f),3.58f,1.19f,20);
        WArc(p,r*.82f,r*.07f,A(wWhite,0),A(wWhite,.37f),3.88f,.56f,12);
        WArc(p,r-2,1,A(capColor,.85f),.8f,1.3f,24);
        WArc(p,r+1,1,ready?wWhite:wEdge);
        for(int i=0;i<2;i++){
            float a=i*PI;
            WArc(p,r+8,1.5f,wSilver,a-.57f,1.13f,12);
            WStar(p+WDir(a)*(r+6),9,4,wSilver);
            WStar(p+WDir(a)*(r+6),5,2,wSlate);
            WStar(p+WDir(a+.58f)*(r+7),2.6f,2.6f,wSilver);
            WStar(p+WDir(a-.58f)*(r+7),2.6f,2.6f,wSilver);
            if(ready)WArc(p,r+10,1.3f,A(tint,.93f),a+t*.38f,.76f,12);
        }
        if(big){
            for(int i=-3;i<=3;i++){
                XY d=WDir(i*.225f-PI*.5f);
                WEdge(p+d*(r+6),p+d*(r+10+5*(3-Abs(i))),i==0?7:4,i==0?wWhite:wSoft,0);
            }
            WStar(p-XY.up*(r+7),6,10,wBlack);
            WStar(p-XY.up*(r+7),4,8,ready?tint:wSilver);
        }
        GL.End();
    }
    void WKey(string word,float x,float y,float width,Color c)
    {
        Box(x-width*.5f,y-13,width,26,wPanel);Frame(x-width*.5f,y-13,width,26,A(c,.72f),1);
        Box(x-width*.5f+2,y+10,width-4,1,A(c,.53f));
        T(word,x-width*.5f,y-14,width,27,16,c,0,true);
    }
    void WGlassBar(float x,float y,float width,float height,float value,Color tint,bool ticks=false)
    {
        float fill=Clamp01(value)*width;
        Box(x-2,y-2,width+4,height+4,wBlack);
        Box(x,y,width,height,wSlate);
        if(fill>0){
            Fade(x,y,fill,height,tint,Color.Lerp(wBlack,tint,.49f),true);
            Box(x,y,fill,1,A(wWhite,.59f));
            Box(x+fill-1,y,1,height,wWhite);
        }
        if(ticks)for(int k=1;k<5;k++)Box(x+width*k*.2f,y,1.25f,height,A(wBlack,.5f));
    }
    void WAbilities()
    {
        XY u=new XY(cx,H-74),e=u+new XY(-107,13);
        bool catchNow=role==2&&(hammerState==1||hammerState==2);
        float ready=catchNow?1:Clamp01(1-cd[1]/Max(.01f,cap[1]));
        WGlass(e,31,ready,catchNow?wWarm:Ink(0x497ca6),false);
        WGlass(u,45,spirit/100,Ink(0x58d3e2),true);
        if(ready>=1)WEngraving(e,31,false);
        else T(Max(0,cd[1]).ToString("0.0"),e.x-49,e.y-22,98,42,21,wWhite,0,true,true);
        WEngraving(u,45,true);
        WKey("E",e.x-24,H-28,26,ready>=1?wSilver:wSoft);
        WKey("R",u.x-36,H-28,26,spirit>=100?wGlow:wSilver);
        string status=high?ultimate.name+"  "+Max(0,highDuration-highAge).ToString("0.0")+" 秒":
            timer<lockUntil?"充能暂停  "+(lockUntil-timer).ToString("0.0")+" 秒":
            NextJump&&!h.jump?"下次跳劈":role==2&&h.act==2?"蓄力  "+RoundToInt(100*h.phase)+"%":
            catchNow&&hammerState==2?"回锤  "+Max(0,returnAt-timer).ToString("0.0")+" 秒":"";
        if(status.Length>0)T(status,cx+79,H-86,206,32,18,wGlow,1,true,true);
    }
    void WVeil(float x,float y,float w,float ht)
    {
        WBegin();
        XY center=new XY(x,y);
        XY Ray(int j)=>new XY(w*Cos(j*PI/18),ht*Sin(j*PI/18));
        XY a=Ray(0);
        for(int j=1;j<=36;j++){
            XY b=Ray(j);
            WFace(center,center+a*.48f,center+b*.48f,center,A(wBlack,.61f));
            WVertex(center+a*.48f,A(wBlack,.61f));WVertex(center+a,A(wBlack,0));
            WVertex(center+b,A(wBlack,0));WVertex(center+b*.48f,A(wBlack,.61f));
            a=b;
        }
        GL.End();
    }
    void WPaper(float x,float y,float w,float ht,Color edge,bool active=false)
    {
        Box(x-5,y-4,w+10,ht+11,A(Color.black,.29f));
        Box(x,y,w,ht,A(wBlack,.97f));
        Fade(x+2,y+2,w-4,ht-4,A(wSlate,active?.91f:.48f),A(wPanel,.33f),true);
        Fade(x+1,y+1,w-2,Min(165,ht*.65f),A(edge,active?.16f:.06f),A(edge,0),true);
        Frame(x,y,w,ht,A(edge,active?.96f:.57f),active?2:1.3f);
        WBegin();
        for(int i=0;i<4;i++){
            XY p=new XY(x+(i%2)*w,y+(i/2)*ht),across=i%2==0?XY.right:XY.left,down=i<2?XY.up:XY.down;
            WEdge(p,p+across*62,2.7f,edge,0);WEdge(p,p+down*46,2.7f,edge,0);
            WEdge(p+down*19+across*5,p+across*19+down*5,1.5f,edge);
            WStar(p+down*6+across*6,2.6f,2.6f,edge);
        }
        GL.End();
    }
}
