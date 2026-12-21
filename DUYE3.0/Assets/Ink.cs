using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    static Color Hex(int x)=>new Color32((byte)(x>>16),(byte)(x>>8),(byte)x,255);
    static Color A(Color c,float a){c.a=a;return c;}
    static Color Ink=Hex(0x100f12),Deep=Hex(0x221f20),Mint=Hex(0xb3c9c5),Gold=Hex(0xe3c28a),Red=Hex(0xf24f38),
        Ivory=Hex(0xfff4d9),Steel=Hex(0xb8b3ac),Blue=Hex(0xabbce2),Coral=Hex(0xf49158),Black=Hex(0x08080b);
    Color Group(int i)=>i==0?Gold:i==1?Mint:Blue;
    Material mat,paint,glyph;
    Texture2D belfry,stone,ruins,lords;
    static Color Wine=Hex(0x823527);
    Color SiteColor(Site s)=>s.done?Steel:s.ready?Gold:s.type<3?Group(s.type):
        s.type==Keep?Coral:s.type==Chapel?Hex(0xb5e5ce):s.type==Forge?Hex(0xefbc8a):Ivory;
    Font font,title;
    float scale=>Min(Screen.width/1280f,Screen.height/720f);
    V offset=>new V((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
    V MousePoint()=>(new V(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-offset)/scale;
    void InitArt(){
        StormInit();
        _nocturne=Resources.Load<Texture2D>("Nocturne");
        mat=new Material(Resources.Load<Shader>("Ink"));
        var flameShader=Resources.Load<Shader>("Firewheel");
        if(flameShader&&flameShader.isSupported)_firePaint=new Material(flameShader);
        glyph=new Material(Resources.Load<Shader>("Letterpress"));
        paint=new Material(Resources.Load<Shader>("Pigment"));
        belfry=Resources.Load<Texture2D>("Belfry");stone=Resources.Load<Texture2D>("Masonry");
        ruins=Resources.Load<Texture2D>("Monuments");
        lords=Resources.Load<Texture2D>("Regents");
        LoadPoses();
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},23);
        title=Font.CreateDynamicFontFromOSFont(new[]{"STZhongsong","SimSun","Microsoft YaHei"},64);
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
        if(page==Page.Table)RenderHall();
        GL.PushMatrix();GL.LoadPixelMatrix(-offset.x/scale,1280+offset.x/scale,720+offset.y/scale,-offset.y/scale);
        mat.SetPass(0);GL.Begin(GL.TRIANGLES);
        if(page==Page.Table)RoundScene();
        else if(AtMenu||page==Page.Refuge||page==Page.Result)Landscape();
        else if(!mapOpen){
            GL.End();GL.PushMatrix();painting=true;BeginPaint();
            GL.MultMatrix(Matrix4x4.TRS(new Vector3(mid.x*(1-zoom),mid.y*(1-zoom),0),Quaternion.identity,new Vector3(zoom,zoom,1)));
            mat.SetPass(0);GL.Begin(GL.TRIANGLES);Arena();GL.End();GL.PopMatrix();
            painting=false;paint.SetVector("_SkyGrade",Vector4.zero);EndPigment();
            mat.SetPass(0);GL.Begin(GL.TRIANGLES);
            FrameShade();
        }
        DrawUI();
        if(offset.x>0){Box(-3000,-1000,3000,3000,Black);Box(1280,-1000,3000,3000,Black);}
        if(offset.y>0){Box(0,-3000,1280,3000,Black);Box(0,720,1280,3000,Black);}
        GL.End();GL.PopMatrix();
    }
    // Atlas rectangles use original pixel coordinates with their origin at the top left.
    static void UV(V p,float u,float v){GL.TexCoord2(u,1-v);Pt(p);}
    void Picture(Texture image,V pos,float width,float height,Rect uv,Color tint){
        GL.End();paint.mainTexture=image;
        if(_castFoot.w>0&&tint.a>.8f&&bookLight.shadows>0){
            var cast=_castFoot;cast.w=2;paint.SetVector("_CastFoot",cast);
            paint.SetPass(0);GL.Begin(GL.TRIANGLES);GL.Color(Color.white);
            V right=pos+V.right*width,bottom=pos+V.up*height,corner=bottom+V.right*width;
            UV(pos,uv.xMin,uv.yMin);UV(right,uv.xMax,uv.yMin);UV(corner,uv.xMax,uv.yMax);
            UV(pos,uv.xMin,uv.yMin);UV(corner,uv.xMax,uv.yMax);UV(bottom,uv.xMin,uv.yMax);GL.End();
        }
        paint.SetVector("_CastFoot",_castFoot);
        paint.SetFloat("_Matte",0);paint.SetPass(0);GL.Begin(GL.TRIANGLES);GL.Color(tint);
        V a=pos,b=pos+V.right*width,c=pos+new V(width,height),d=pos+V.up*height;
        // Keep a visible foot on occluded scenery. Losing the whole sprite
        // would make a solid wall look like an open exit.
        if(tint.a<.99f&&(image==abbey||image==hedges||image==ruins||image==saltMarket)){
            const float cut=.71f;
            V left=V.Lerp(a,d,cut),right=V.Lerp(b,c,cut);
            float v=Lerp(uv.yMin,uv.yMax,cut);
            UV(left,uv.xMin,v);UV(right,uv.xMax,v);
            GL.Color(A(tint,.94f));UV(c,uv.xMax,uv.yMax);UV(c,uv.xMax,uv.yMax);UV(d,uv.xMin,uv.yMax);
            GL.Color(tint);UV(left,uv.xMin,v);
            d=left;c=right;uv.yMax=v;
        }
        UV(a,uv.xMin,uv.yMin);UV(b,uv.xMax,uv.yMin);UV(c,uv.xMax,uv.yMax);
        UV(a,uv.xMin,uv.yMin);UV(c,uv.xMax,uv.yMax);UV(d,uv.xMin,uv.yMax);
        GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
    }
    void SpriteAt(Texture2D image,V foot,Rect src,float texW,float texH,float h,float facing,Color tint){
        float w=h*src.width/src.height*facing;
        Picture(image,foot-new V(w*.5f,h),w,h,
            new Rect(src.x/texW,src.y/texH,src.width/texW,src.height/texH),tint);
    }
    void Monument(V foot,int index,float height,Color tint){
        Rect r=index switch{0=>new Rect(0,1,626,621),1=>new Rect(637,1,623,621),
            2=>new Rect(0,629,627,617),_=>new Rect(633,629,626,617)};
        SpriteAt(ruins,foot+V.up*(height*.07f),r,1261,1247,height,1,tint);
    }
    void Landscape(){
        if(page==Page.Plan||page==Page.Refuge)Picture(belfry,new V(0,-181),2030,1142,new Rect(0,0,1,1),Color.white);
        else Picture(belfry,V.zero,1280,720,new Rect(0,0,1,1),Color.white);
        for(int i=0;i<60;i++)Box(i*11,0,11.2f,720,A(Black,.68f*(1-i/60f)));
        Fade(0,460,1280,260,A(Black,0),A(Black,.81f));
        Ash(90);
    }
    void Ash(int count){
        for(int i=0;i<count;i++){
            V p=new V(Repeat(1493*Hash(i)-visual*(19+Hash(i+86)*35),1320)-20,Repeat(755*Hash(i-152)-visual*16,755)-15);
            float r=Hash(i+43)*1.65f;
            if(i%3==0)Glow(p,6*r,5*r,A(Coral,.29f));
            Gem(p,r*.77f,r,A(i%3==0?Coral:Ivory,.47f));
        }
    }
}
