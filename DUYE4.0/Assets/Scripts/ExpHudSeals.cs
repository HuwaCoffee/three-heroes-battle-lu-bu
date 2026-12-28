using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // Small enamel cameos stay legible at the party frames' minimum size.
    void WCameo(XY p,float r,int hero,Color rim)
    {
        Color tone=hero==0?Ink(0xc94448):hero==1?Ink(0x568cc1):Ink(0xeab867);
        Color high=hero==0?Ink(0xffac78):hero==1?Ink(0xa5d9ff):Ink(0xffeca8);
        Color low=hero==0?Ink(0x581924):hero==1?Ink(0x1a3457):Ink(0x714128);
        XY Q(float x,float y)=>p+new XY(x,y)*r;
        WBegin();
        WGlow(p,r+9,A(wBlack,.71f));
        WArc(p,r,r,Color.Lerp(wPanel,tone,.34f),wBlack,0,2*PI,32);
        WArc(p,r,1.2f,rim,0,2*PI,36);
        for(int i=-1;i<=1;i+=2){
            XY At(float x,float y)=>Q(i*x,y);
            void F(float x,float y,float a,float b,float u,float v,Color tint)=>
                WFace(At(x,y),At(a,b),At(u,v),At(u,v),tint);
            void L(float x,float y,float a,float b,float width,Color tint,float end=0)=>
                WEdge(At(x,y),At(a,b),width*r,tint,end*r);
            // The collar catches a thin edge light on either side of the face.
            F(0,.97f,.82f,.48f,.29f,.24f,low);
            F(0,.97f,.82f,.48f,.31f,.72f,tone);
            L(.03f,.91f,.89f,.36f,.047f,rim);
            if(hero==0){
                F(.02f,-1.08f,.72f,-.3f,0,-.12f,i<0?wSilver:wEdge);
                F(.86f,-.79f,.59f,-.08f,.29f,-.46f,i<0?wWhite:wSoft);
                F(.55f,-1,.46f,-.32f,.16f,-.61f,i>0?wSilver:wSoft);
                L(.58f,-.43f,.78f,.21f,.18f,wSilver);
                L(.68f,-.36f,.8f,-.6f,.115f,wWhite);
                F(0,-.63f,.61f,-.38f,.45f,.35f,tone);
                F(0,-.63f,0,.69f,.5f,.33f,i<0?tone:low);
                F(.04f,.02f,.5f,-.33f,.54f,-.03f,wBlack);
                F(.06f,-.02f,.47f,-.22f,.29f,-.03f,wWhite);
                L(.05f,-.13f,.53f,-.37f,.071f,high);
                F(.43f,.07f,.2f,.49f,.07f,.17f,i<0?high:tone);
                L(.02f,.39f,.44f,.18f,.16f,wBlack);
                L(.28f,.34f,.46f,.04f,.112f,wWhite);
                L(.12f,.29f,.25f,.54f,.083f,wSilver);
                L(.37f,-.42f,.67f,-.92f,.155f,high);
            }else if(hero==1){
                F(0,-1,.83f,-.24f,0,.28f,i<0?tone:low);
                F(.83f,-.26f,.83f,.53f,.19f,.46f,low);
                F(0,-.47f,.49f,-.15f,.34f,.28f,i<0?wSilver:high);
                F(0,-.47f,0,.57f,.39f,.27f,i<0?high:tone);
                F(.24f,-.32f,.49f,-.13f,.5f,.25f,wWhite);
                L(.03f,.06f,.45f,-.11f,.185f,wBlack);
                L(.09f,.056f,.34f,-.046f,.105f,i<0?wGlow:wWhite);
                L(.19f,-.51f,.36f,.09f,.18f,wSilver);
                L(.4f,-.27f,.45f,.71f,.13f,wWhite);
                L(.5f,-.04f,.7f,.59f,.065f,high);
                F(0,-.96f,.58f,-.23f,0,-.49f,i<0?wSlate:low);
                L(.01f,-.5f,.76f,-.18f,.073f,wSilver);
                F(0,.23f,.41f,.13f,0,.62f,wBlack);
                L(.67f,-.36f,.8f,.36f,.077f,tone);
                L(.05f,-.92f,.79f,-.21f,.05f,high);
            }else{
                for(int k=0;k<4;k++){
                    XY d=new XY(i*Sin(.18f+k*.38f),-Cos(.18f+k*.38f));
                    WEdge(p+d*r*.54f,p+d*r*(1.06f-k*.024f),.16f*r,high,0);
                }
                F(0,-.81f,.65f,-.22f,.4f,.33f,i<0?tone:low);
                F(0,-.81f,0,.69f,.45f,.31f,i<0?high:tone);
                F(.01f,-.63f,.51f,-.39f,.1f,-.11f,low);
                L(.18f,-.19f,.81f,-.63f,.26f,high);
                L(.02f,.09f,.47f,-.08f,.19f,wBlack);
                L(.07f,.09f,.32f,-.01f,.11f,wWhite);
                F(.59f,-.2f,.49f,.54f,.34f,.28f,high);
                L(.05f,.38f,.28f,.3f,.075f,low);
                L(.66f,-.06f,.84f,.36f,.12f,tone);
            }
        }
        WStar(Q(0,-.35f),r*.11f,r*.25f,hero==1?wGlow:high);
        WStar(Q(0,-.34f),r*.063f,r*.14f,hero==2?low:wBlack);
        GL.End();
    }
    void WEngraving(XY p,float r,bool ult)
    {
        WBegin();
        WGlow(p,r*.80f,A(wBlack,.76f));
        for(int k=0;k<2;k++){
            XY center=p+new XY(0,k==0?1.35f:0);
            Color silver=k==0?wBlack:wWhite;
            Color edge=k==0?wBlack:wSilver;
            float t=k==0?1.7f:1;
            XY P(float x,float y)=>center+new XY(x,y)*r;
            void Cut(XY a,XY b,float l,float m,Color c)=>WEdge(a,b,l*t*r,c,m*t*r);
            void Arc(float a,float span,float baseR,float shrink,float stroke,Color c){
                XY last=center+WDir(a)*r*baseR;
                for(int i=1;i<=22;i++){
                    float f=i/22f;
                    XY at=center+WDir(a+span*f)*(baseR-shrink*f)*r;
                    Cut(last,at,stroke*Sin((i-1)*PI/22),stroke*Sin(i*PI/22),c);
                    last=at;
                }
            }
            if(role==0&&!ult){
                for(int i=0;i<3;i++){
                    float a=i*2*PI/3;
                    Arc(a,3,.83f,.65f,.13f,silver);
                    Arc(a+.28f,2.05f,.85f,.52f,.042f,edge);
                }
                WStar(p,.08f*r,.08f*r,silver);
            }else if(role==0){
                Cut(P(-.29f,.29f),P(.55f,-.62f),.17f,.045f,silver);
                Cut(P(-.27f,.35f),P(.54f,-.47f),.07f,.06f,edge);
                Cut(P(-.11f,.41f),P(-.46f,.06f),.096f,.034f,silver);
                Cut(P(-.29f,.29f),P(-.55f,.58f),.068f,.08f,silver);
                WStar(P(-.56f,.59f),.08f*r,.08f*r,silver);
                Arc(2.83f,2.02f,.81f,.36f,.064f,silver);
                Arc(.18f,1.93f,.83f,.4f,.076f,silver);
                Arc(.41f,1.47f,.85f,.25f,.025f,edge);
                Arc(3.46f,1.34f,.76f,.31f,.029f,edge);
            }else if(role==1&&!ult){
                for(int i=-1;i<=1;i++){
                    XY a=P(-.30f+.31f*i,-.55f-.1f*i),b=P(.15f+.37f*i,.64f-.1f*i);
                    Cut(a,b,.045f,.064f,silver);
                    Cut(b-(b-a)*.23f,b,.24f,0,silver);
                    Cut(a,a+(b-a)*.15f,.16f,.05f,edge);
                }
            }else if(role==1){
                for(int i=-1;i<=1;i++){
                    XY a=P(.31f*i,.24f),b=P(.63f*i,i==0?-.8f:-.46f);
                    Cut(a,b,.34f,0,edge);Cut(a+XY.right*(.05f*r),b,.17f,0,silver);
                }
                Cut(P(-.67f,.37f),P(.67f,.37f),.06f,.04f,edge);
                Cut(P(0,.6f),P(-.65f,.37f),.13f,0,silver);
                Cut(P(0,.6f),P(.65f,.37f),.13f,0,silver);
            }else if(!ult){
                Cut(P(-.42f,.48f),P(.26f,-.29f),.092f,.12f,silver);
                Cut(P(-.1f,-.54f),P(.53f,.03f),.34f,.34f,silver);
                Arc(.18f,1.86f,.82f,.17f,.093f,edge);
                Arc(3.27f,1.43f,.73f,.22f,.065f,edge);
            }else{
                XY sunCenter=center-XY.up*(.09f*r);
                WArc(sunCenter,r*.27f,r*.19f,silver,0,2*PI,24);
                for(int i=0;i<10;i++){
                    XY dir=WDir(i*PI*.2f);
                    Cut(sunCenter+dir*r*.34f,sunCenter+dir*r*(i%2==0?.71f:.56f),.135f,0,silver);
                }
                Cut(P(0,.63f),P(.65f,.39f),.09f,0,edge);
                Cut(P(0,.63f),P(-.65f,.39f),.09f,0,edge);
            }
        }
        GL.End();
    }
}
