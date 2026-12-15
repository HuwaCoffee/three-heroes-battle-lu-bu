using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    static Color Hex(int x)=>new Color32((byte)(x>>16),(byte)(x>>8),(byte)x,255);
    static Color A(Color c,float a){c.a=a;return c;}
    static Color Ink=Hex(0x08141f),Deep=Hex(0x102632),Mint=Hex(0x69f6df),Gold=Hex(0xffcf79),Red=Hex(0xff5b51),
        Ivory=Hex(0xfff4d9),Steel=Hex(0x93baba),Blue=Hex(0x86baff),Coral=Hex(0xff835f),Black=Hex(0x040d16);
    Color Group(int i)=>i==0?Gold:i==1?Mint:Blue;
    Material mat;
    Font font,title;
    float scale=>Min(Screen.width/1280f,Screen.height/720f);
    V offset=>new V((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
    V MousePoint()=>(new V(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-offset)/scale;
    void InitArt(){
        mat=new Material(Resources.Load<Shader>("Ink"));
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},23);
        title=Font.CreateDynamicFontFromOSFont(new[]{"KaiTi","STKaiti","Microsoft YaHei"},64);
    }
    static void Pt(V p)=>GL.Vertex3(p.x,p.y,0);
    static void Tri(V a,V b,V c,Color col){GL.Color(col);Pt(a);Pt(b);Pt(c);}
    static void Quad(V a,V b,V c,V d,Color col){
        GL.Color(col);Pt(a);Pt(b);Pt(c);Pt(a);Pt(c);Pt(d);
    }
    static void Box(float x,float y,float w,float h,Color c)=>Quad(new V(x,y),new V(x+w,y),new V(x+w,y+h),new V(x,y+h),c);
    static void Fade(float x,float y,float w,float h,Color a,Color b){
        V p=new V(x,y),q=new V(x+w,y),r=new V(x+w,y+h),s=new V(x,y+h);
        GL.Color(a);Pt(p);Pt(q);GL.Color(b);Pt(r);Pt(r);Pt(s);GL.Color(a);Pt(p);
    }
    static void Line(V a,V b,float w,Color c){
        V h=Turn((b-a).normalized)*(w*.5f);Quad(a+h,b+h,b-h,a-h,c);
    }
    static void Gem(V p,float x,float y,Color c)=>Quad(p-V.up*y,p+V.right*x,p+V.up*y,p-V.right*x,c);
    static void Oval(V p,float x,float y,Color c,int n=18){
        V b=p+V.right*x;
        for(int i=1;i<=n;i++){
            V d=Dir(i*2*PI/n);V a=p+new V(x*d.x,y*d.y);Tri(p,b,a,c);b=a;
        }
    }
    static void Glow(V p,float x,float y,Color c,int n=24){
        V b=p+V.right*x;
        for(int i=1;i<=n;i++){
            V d=Dir(i*2*PI/n);V a=p+new V(x*d.x,y*d.y);
            GL.Color(c);Pt(p);GL.Color(A(c,0));Pt(b);Pt(a);b=a;
        }
    }
    static void Arc(V p,float r,float from,float to,float width,Color c,float flat=Y,int n=42){
        V b=Dir(from);b.y*=flat;
        for(int i=1;i<=n;i++){
            V a=Dir(Lerp(from,to,i/(float)n));a.y*=flat;
            Quad(p+b*r,p+a*r,p+a*(r-width),p+b*(r-width),c);b=a;
        }
    }
    static void Circle(V p,float r,float w,Color c)=>Arc(p,r,0,PI*2,w,c);
    static float Hash(int i){unchecked{uint n=(uint)(i*16807+37919);n=(n^(n>>13))*1274126177u;return ((n^(n>>16))&65535)/65536f;}}
    void OnPostRender(){
        if(!mat)return;
        GL.PushMatrix();GL.LoadPixelMatrix(-offset.x/scale,1280+offset.x/scale,720+offset.y/scale,-offset.y/scale);
        mat.SetPass(0);GL.Begin(GL.TRIANGLES);
        if(page==Page.Camp)Landscape();else Arena();
        if(offset.x>0){Box(-3000,-1000,3000,3000,Black);Box(1280,-1000,3000,3000,Black);}
        if(offset.y>0){Box(0,-3000,1280,3000,Black);Box(0,720,1280,3000,Black);}
        GL.End();GL.PopMatrix();
    }
    void Pines(V p,float size,Color c){
        V z=p-V.up*size;
        Tri(p+V.left*size*.029f,p+V.right*size*.034f,z,c);
        for(int i=0;i<9;i++){
            float h=i*.084f;V t=z+new V(Sin(i*5)*.021f,h)*size;
            float w=(.065f+h*.24f)*size;
            Tri(t,t+new V(-w,size*.18f),t+new V(w*.7f,size*.147f),c);
            Tri(t,t+new V(w,size*.2f),t+new V(-w*.55f,size*.14f),c);
        }
    }
    void Lamp(V p,float s){
        Glow(p,64*s,72*s,A(Coral,.5f));Glow(p,23*s,40*s,Gold);
        Line(p+V.up*10*s,p+V.up*27*s,2*s,Coral);
        Oval(p,9*s,13*s,Coral,8);Oval(p,7*s,11*s,Gold,8);
        Box(p.x-2*s,p.y-10*s,4*s,20*s,Ivory);
        foreach(int i in new[]{1,-1})Box(p.x-7*s,p.y+i*11*s,14*s,3*s,Ink);
    }
    void Gate(V p,float s,Color c,bool lit){
        V x=V.right*s,y=V.up*s;
        foreach(int i in new[]{-1,1}){
            Line(p+x*(i*67),p+x*(i*57)-y*158,12*s,c);
            Line(p+x*(i*67),p+x*(i*65)-y*33,18*s,c);
            Line(p+x*i*86-y*156,p+x*i*86-y*104,1.5f*s,c);
            if(lit)Lamp(p+x*i*86-y*102,s*.78f);
            Tri(p+x*i*111-y*177,p+x*i*97-y*150,p-y*154,c);
            Line(p+x*i*109-y*175,p-y*161,1.5f*s,lit?Gold:c);
        }
        Line(p-x*99-y*155,p+x*99-y*155,13*s,c);
        Line(p-x*79-y*128,p+x*79-y*128,7*s,c);
        Line(p-y*150,p-y*130,16*s,c);
    }
    void Landscape(){
        Fade(0,0,1280,480,Hex(0x0a2034),Hex(0x77aea0));
        V moon=new V(869,221);
        Glow(moon,414,397,A(Mint,.34f));Oval(moon,156,156,Hex(0xffedbe),88);
        Arc(moon,172,0,2*PI,1,A(Gold,.65f),1,90);
        for(int j=0;j<48;j++){
            float x=Hash(j)*1280,y=Hash(j+555)*382;
            Gem(new V(x,y),20+Hash(j+55)*170,1+Hash(j-10)*3,A(Ivory,.13f));
        }
        for(int j=0;j<4;j++){
            Color c=new[]{Hex(0x70a79c),Hex(0x447d80),Hex(0x255767),Hex(0x153847)}[j];
            V prev=V.zero;
            for(int i=-1;i<=85;i++){
                float x=i*16;
                float h=350+j*43+Sin(i*.18f+j*42)*54-Abs(x-840)*.21f+Sin(i*.45f)*17-Hash(i+j*100)*36;
                V p=new V(x,h);
                Quad(prev,p,new V(x,500),new V(prev.x,500),c);
                Tri(p,prev,p+new V(-35,83),A(Ink,.1f));
                if(j>1)Pines(p,17+Hash(i+323)*41,c);
                prev=p;
            }
            Fade(0,360+j*30,1280,108,A(Ivory,0),A(Mint,.16f));
        }
        for(int i=0;i<9;i++){
            V p=new V(563+Hash(i+17)*229,130+Hash(i+37)*113);
            Tri(p-V.right*11-V.up*5,p+V.up*3,p+V.right*3,Deep);
            Tri(p+V.right*12-V.up*8,p+V.up*3,p-V.right*2,Deep);
        }
        Fade(0,463,1280,257,Hex(0x397179),Ink);
        for(int i=0;i<220;i++){
            float x=Hash(3*i)*1280,y=463+Hash(i+41)*213;
            Gem(new V(x,y),Hash(i+12)*60,1.5f,A(Abs(x-852)<116?Gold:Mint,.21f));
        }
        Gate(new V(1118,486),1.86f,Deep,true);
        for(int i=0;i<11;i++)Pines(new V(1290-Hash(76+i)*115,570),160+Hash(i)*394,Ink);
        for(int i=0;i<9;i++)Pines(new V(551-Hash(56+i)*307,627),128+Hash(i)*390,Ink);
        for(int i=0;i<26;i++){
            float x=515+i*33,y=525+Abs(x-819)*.22f+Hash(100+i)*34;
            Tri(new V(x-130,760),new V(x,y),new V(x+260,734),Ink);
            Gem(new V(x,y),65,12,Hex(0x183942));
            Gem(new V(x-13,y-6),43,4,Hex(0x487072));
            Tri(new V(x-54,y),new V(x+40,y+5),new V(x-75,y+120),Deep);
        }
        Fighter(new V(814,541),3.25f,true);
        for(int i=0;i<50;i++){
            float x=562+Hash(300+i)*720,y=607+Hash(800+i)*116;
            Tri(new V(x-27,y+98),new V(x,y),new V(x-8,y+104),Black);
        }
        Fade(0,565,1280,155,A(Black,0),A(Black,.87f));
        for(int i=0;i<100;i++)Box(i*7,0,7.1f,720,A(Ink,1-Pow(i*.01f,4)));
        Petals(87);
    }
    void Petals(int count){
        for(int i=0;i<count;i++){
            V p=new V(Repeat(1493*Hash(i)-visual*(24+Hash(i+86)*44),1320)-20,Repeat(755*Hash(i-152)+visual*26,755)-15);
            V d=Dir(visual*1.7f+i);
            float s=Hash(244+i)*4+2;
            Tri(p-d*s,p+Turn(d)*(s*.52f),p+d*s,A(i%3==0?Gold:Coral,.69f));
        }
    }
}
