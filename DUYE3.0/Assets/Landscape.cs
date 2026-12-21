using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
using System.Collections.Generic;

public partial class Dusk {
    Texture2D abbey,hedges,viaduct,atlasMap;
    Material hillside;
    readonly Color[] relief=new Color[Side*Side];
    readonly List<Landmark> visible=new List<Landmark>(360);
    static int DepthOrder(Landmark a,Landmark b)=>a.p.y.CompareTo(b.p.y);
    readonly Landmark[] wild=new Landmark[1000];
    void BakeLand(){
        abbey=Resources.Load<Texture2D>("Abbey");hedges=Resources.Load<Texture2D>("Hedges");
        viaduct=Resources.Load<Texture2D>("Viaduct");
        saltMarket=Resources.Load<Texture2D>("SaltMarket");
        hillside=new Material(Resources.Load<Shader>("Highlands")){mainTexture=Resources.Load<Texture2D>("Terraces")};
        hillside.SetTexture("_Court",Resources.Load<Texture2D>("Bellcourt"));
        hillside.SetTexture("_Salt",Resources.Load<Texture2D>("Estuary"));
        hillside.SetTexture("_Market",Resources.Load<Texture2D>("Quay"));
        hillside.SetVector("_Quay",new Vector4(market.x,market.y,1,0));
        hillside.SetTexture("_Slate",Resources.Load<Texture2D>("Slate"));
        hillside.SetTexture("_Nave",Resources.Load<Texture2D>("Piazza"));
        hillside.SetTexture("_Masonry",stone);
        atlasMap=new Texture2D(Side,Side,TextureFormat.RGBA32,false);
        var pixels=new Color32[terrain.Length];
        for(int i=Side+1;i<terrain.Length-Side-1;i++){
            var c=terrain[i];
            float h=Clamp01((c.height+65)/597);
            float coast=Clamp01(.52f-c.shore/525);
            float shade=Clamp01(.65f+(terrain[i-Side].height+terrain[i-1].height-terrain[i+Side].height-terrain[i+1].height)/365);
            relief[i]=new Color(c.paving,coast,h,shade);
            Color baseInk=c.floor?Color.Lerp(Hex(0x305d60),Hex(0x9e8052),h):Hex(0x1b303c);
            if(!c.floor&&coast>.12f)baseInk=Hex(0x263637);
            if(!walk[i]&&c.floor)baseInk=Hex(0x142123);
            baseInk*=.82f+shade*.32f;baseInk.a=1;
            pixels[(Side-1-i/Side)*Side+i%Side]=baseInk;
        }
        atlasMap.SetPixels32(pixels);atlasMap.Apply();
        for(int i=0;i<wild.Length;i++)wild[i]=new Landmark();
    }
    void LandVertex(int x,int y){
        int i=Index(x,y);V p=Cell(i);var tile=terrain[i];
        float h=Final?Surface(p):tile.height;
        V q=mid+Proj(p-cam)+shakeVec;q.y+=cameraHeight-h;
        GL.Color(Final?new Color(1,vault[i]?.97f:.32f,.5f,.68f):relief[i]);
        GL.TexCoord2(p.x,p.y);GL.Vertex3(q.x,q.y,0);
    }
    // Blend a short-range surface into the existing province. Wide keeps retain
    // their stair courtyards. Only the active yard suppresses random large trees.
    Vector4 yard;
    void TerrainPass(){
        GL.End();hillside.SetVector("_Hour",new Vector4(visual,day==2?1:0,night?1:0,DuskLight));
        Vector4 courtyard=Vector4.zero;
        yard=Vector4.zero;
        float weight=0;
        if(night){
            Yard floor=Final?hunt switch{0=>Yard.Cloister,1=>Yard.Foundry,_=>Yard.Marsh}
                             :day==1?Yard.Square:Yard.Cloister;
            yard=new Vector4(focus.x,focus.y,1760,(float)floor);
            weight=1;
        }else{
            float best=0;
            foreach(var s in sites){
                if(!s.combat||s.key=="S1")continue;
                float distance=(s.p-cam).magnitude;
                bool keep=s.type==Keep;
                float radius=keep?1600:950;
                float fade=1-Smooth((distance-radius-420)/780);
                if(fade<=0||fade<best)continue;
                best=fade;
                yard=new Vector4(s.p.x,s.p.y,radius,(float)camps[s.key].ground);
                weight=fade*(keep?.66f:1);
                float steps=keep&&s.key!="L4"?(s.key=="L2"||s.key=="L3"?1:.65f):0;
                courtyard=new Vector4(s.p.x,s.p.y,steps*fade,0);
            }
        }
        hillside.SetVector("_Yard",yard);hillside.SetFloat("_Blend",weight);
        hillside.SetVector("_Place",courtyard);
        hillside.SetPass(0);GL.Begin(GL.TRIANGLES);
        int left=G(cam.x-1080),right=G(cam.x+1080),top=G(cam.y-1740),bottom=G(cam.y+1740);
        for(int y=top;y<bottom;y++)
        for(int x=left;x<right;x++){
            LandVertex(x,y);LandVertex(x+1,y);LandVertex(x+1,y+1);
            LandVertex(x,y);LandVertex(x+1,y+1);LandVertex(x,y+1);
        }
        GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
    }
    void Scenery(){
        MarketFloor();
        visible.Clear();
        foreach(var l in structures)if(l.final==Final&&Abs(l.p.x-cam.x)<1510&&Abs(l.p.y-cam.y)<2420)visible.Add(l);
        if(!Final){
            int n=0;int ox=RoundToInt(cam.x/148),oy=RoundToInt(cam.y/148);
            for(int y=oy-9;y<=oy+15;y++)for(int x=ox-9;x<=ox+9;x++){
                int k=x*379+y*13;
                V p=new V((x+Hash(k)-.5f)*148,(y+Hash(k+8)-.5f)*148);
                ref var tile=ref terrain[Id(p)];
                if(tile.shore>80||tile.paving>.43f||tile.distance<303||BesideSpan(p))continue;
                float r=Hash(k+15),z=Hash(k+56),h=tile.height;
                int art;float size;
                if(tile.shore>-54&&h>80){if(r>.30f)continue;art=13;size=99+z*157;}
                else if(tile.shore>-190&&h<84){art=12;size=75+z*114;}
                else if(r<.049f&&tile.paving<.15f){
                    art=h<110?9:h>315?10:11;
                    size=254+z*261;
                }else if(r<.25f){art=r>.18f?14:13;size=74+z*123;}
                else if(r<.57f){art=12;size=43+z*61;}
                else continue;
                // Keep decorative rocks out of the three combat lanes.
                if(art!=12&&Abs(p.x-market.x)<600&&Abs(p.y-market.y)<605)continue;
                if(Abs(p.x-yard.x)<yard.z*.96f&&Abs(p.y-yard.y)<yard.z*.73f)continue;
                var l=wild[n++];l.p=p;l.art=art;l.size=size;
                visible.Add(l);
            }
        }
        visible.Sort(DepthOrder);
        foreach(var l in visible){
            V p=ScreenPos(l.p);
            float h=l.size;
            if(p.x< -345-h*.6f||p.x>1625+h*.6f||p.y< -310||p.y-h>968)continue;
            bool behindHero=l.p.y>hero.y-40&&Abs(l.p.x-hero.x)<h*.48f&&p.y-HeroScreen.y<h+80;
            float fade=behindHero&&h>115?.30f:1;
            if(l.art>=Wagon&&l.art<=Stall){
                float w=l.art==Wagon?158:l.art==Stockade?140:h*.67f;
                Glow(p+new V(9,19),w,w*.48f,A(Black,.74f));
                Glow(p+new V(34,34),w*1.15f,w*.49f,A(Black,.55f));
            }else if(h>165||l.solid!=V.zero){
                V foot=p-V.up*(l.art==6||l.art==13?h*.078f:0);
                Glow(foot,h*.44f,h*.085f,A(Black,.59f*fade));
                Glow(foot+new V(.14f*h,h*.028f),h*.62f,h*.19f,A(Black,.39f*fade));
            }
            if(l.art==17||l.art==1||l.art==7||l.art==Smithy)Glow(p,h*.73f,h*.46f,A(Hex(0xed9036),.20f));
            if(l.solid!=V.zero&&l.art!=Stockade&&l.art!=Wagon)ScatterAt(l,p);
        }
    }
    // Anchor grit, fallen leaves and cinders to solid bases, away from open lanes.
    // Deterministic samples never consume the gameplay random stream.
    void ScatterAt(Landmark l,V p){
        bool heat=l.art==1||l.art==Smithy,wet=l.art==4;
        Color fleck=heat?Hex(0xff9540):wet?Hex(0xadd5cd):Hex(0xd3a059);
        int seed=RoundToInt(l.p.x*13+l.p.y*37);
        float edge=l.solid.x+26;
        for(int j=0;j<26;j++){
            float t=Hash(seed+j*71),r=Hash(seed+j*31+11);
            V v=p+new V((2*t-1)*edge*1.16f,r*r*49+4);
            float size=1.4f+2.9f*Hash(seed+j+32);
            Gem(v+V.up*1.55f,size*1.42f,size*.7f,A(Black,.36f));
            Gem(v,size,size*.49f,A(fleck,.29f+r*.28f));
        }
    }
    void Model(Landmark l){
        V p=ScreenPos(l.p);
        float h=l.size;
        if(p.x< -345-h*.6f||p.x>1625+h*.6f||p.y< -310||p.y-h>968)return;
        int i=l.art%9;
        int tx=i%3,ty=i/3;
        float fade=1;
        // Fade only if the projected silhouette actually covers a character.
        // Low reeds and carts can conceal a health bar as easily as a tall wall.
        float reach=h*(l.art==6?.65f:.46f);
        float Obstruction(V q){
            float dx=Abs(q.x-p.x),dy=p.y-q.y;
            return Smooth((reach+18-dx)/39)*Smooth((h+18-dy)/58);
        }
        if(l.p.y>=hero.y)fade=1-.72f*Obstruction(HeroScreen);
        foreach(var e in crowd){
            if(e.p.y<l.p.y&&Abs(l.p.x-e.p.x)<reach+18)
                fade=Min(fade,1-.64f*Obstruction(ScreenPos(e.p)));
        }
        Color tint=night?Hex(0xbdc9e1):day==2?Hex(0xebf1ff):Color.white;
        int art=l.art;
        if(l.final&&art==5)art=hunt==1?BlackTower:hunt==2?OldChapel:5;
        if(art==1||art==Smithy){
            V hearth=p+new V(h*(art==1?-.16f:-.08f),-h*.18f);
            Glow(hearth,h*.46f,h*.19f,A(Hex(0xff8226),.34f*fade));
            for(int j=0;j<11;j++){
                float u=Repeat(visual*(.4f+.29f*Hash(j))+Hash(j+71),1);
                V spark=hearth+new V(h*(.46f*(Hash(j+13)-.5f)+u*.08f),h*(.31f-.20f*u));
                Gem(spark,1.6f,2.8f,A(Hex(0xffc05a),fade*(1-u)));
            }
        }
        if(art>=OldChapel){Monument(p,art-OldChapel,h,A(tint,fade));return;}
        if(art>=Wagon){MarketModel(l,p,tint);return;}
        if(l.art>=9&&l.art<=14)tint*=.90f;
        float ratio=l.art==6?1.36f:l.art==13?1.17f:1;
        float w=h*ratio;
        if(l.art==12||l.art==9||l.art==10)p.x+=Sin(visual*1.8f+l.p.y*.07f)*1.65f;
        Rect uv=new Rect(tx/3f+.003f,ty/3f+.003f,.328f,.328f);
        if(l.art==6)uv=new Rect(.003f,.70f,.327f,.267f);
        Picture(l.art>=9?hedges:abbey,p-new V(w*.5f,h*.94f),w,h,uv,A(tint,fade));
        if(l.art==17){
            V fire=p-V.up*h*.73f;
            Glow(fire,48,59,A(Hex(0xffb158),.25f+Sin(visual*9+l.p.x)*.07f));
            for(int j=0;j<4;j++){
                float t=Repeat(visual*.6f+Hash(j),1);
                Gem(fire-new V(19*Sin(j+t*6),77*t),1.4f,2.2f,A(Gold,1-t));
            }
        }
    }
    void Aqueduct(V center){
        if(Abs(cam.x-center.x)>3100||Abs(cam.y-center.y)>2060)return;
        V p=ScreenPos(center);
        bool Behind(V pt)=>Abs(pt.x-center.x)<813&&pt.y<center.y+196&&pt.y>center.y-683;
        float fade=!onBridge&&Behind(hero)?.26f:1;
        foreach(var guard in crowd)if(Behind(guard.p)){fade=Min(fade,.36f);break;}
        V Top(V point)=>GroundPoint(point)+V.up*(Surface(point)-Deck(point,center));
        Glow(p+V.up*88,892,170,A(Black,.37f));

        for(int side=-1;side<=1;side+=2){
            V start=center+V.right*(side*716),end=center+V.right*(side*1600);
            // Keep the paving continuous over the slope. Feather the sides and last few steps.
            V local=hero-center;
            float rampOpacity=!onBridge&&side*local.x>695&&side*local.x<1460&&Abs(local.y)<338?.29f:1;
            foreach(var guard in crowd){
                V d=guard.p-center;
                if(side*d.x>742&&side*d.x<1330&&Abs(d.y)<235)rampOpacity=Min(rampOpacity,.45f);
            }
            void Vertex(V foot,float t,float v,float opacity){
                float alpha=Lerp(fade,rampOpacity,Smooth(t/.45f));
                GL.Color(A(Color.white,alpha*opacity*Smooth((1-t)/.21f)));
                UV(foot+V.up*((v-.25f)*650),.06f+.427f*t,v);
            }
            void Strip(V a,V b,float t,float u,float y0,float y1,float alpha){
                Vertex(a,t,y0,1);Vertex(b,u,y0,1);Vertex(b,u,y1,alpha);
                Vertex(a,t,y0,1);Vertex(b,u,y1,alpha);Vertex(a,t,y1,alpha);
            }
            GL.End();paint.mainTexture=viaduct;paint.SetFloat("_Matte",0);paint.SetPass(0);GL.Begin(GL.TRIANGLES);
            for(int k=0;k<20;k++){
                float t=k/20f,u=(k+1)/20f;
                V a=Top(V.Lerp(start,end,t)),b=Top(V.Lerp(start,end,u));
                Strip(a,b,t,u,0,.36f,1);
                Strip(a,b,t,u,.36f,.47f,0);
            }
            GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
        }
        // Dither-free feather along the joint between the deck and its two ramps.
        GL.End();paint.mainTexture=viaduct;paint.SetPass(0);GL.Begin(GL.TRIANGLES);
        for(int k=0;k<44;k++){
            void Edge(int ix,float v){
                float u=ix/44f;
                GL.Color(A(Color.white,fade*Smooth(Min(u,1-u)*17)));
                UV(p+new V(1640*u-820,625*v-368),u,v);
            }
            Edge(k,0);Edge(k+1,0);Edge(k,1);Edge(k+1,0);Edge(k+1,1);Edge(k,1);
        }
        GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
    }
    readonly List<Enemy> crowd=new List<Enemy>();
    void ActorLayer(){
        crowd.Clear();
        foreach(var e in mobs)if((e.p-cam).sqrMagnitude<1900*1900)crowd.Add(e);
        crowd.Sort((a,b)=>a.p.y.CompareTo(b.p.y));
        int i=0;bool shown=false;
        foreach(var e in crowd){
            if(!shown&&!onBridge&&e.p.y>hero.y){
                while(i<visible.Count&&visible[i].p.y<=hero.y)Model(visible[i++]);
                Fighter(HeroScreen);shown=true;
            }
            while(i<visible.Count&&visible[i].p.y<=e.p.y)Model(visible[i++]);
            EnemyArt(e);
        }
        if(!shown&&!onBridge){
            while(i<visible.Count&&visible[i].p.y<=hero.y)Model(visible[i++]);
            Fighter(HeroScreen);
        }
        while(i<visible.Count)Model(visible[i++]);
        if(!Final)foreach(var center in spansAt)Aqueduct(center);
        if(onBridge)Fighter(HeroScreen);
    }
    void FrameShade(){
        Fade(0,0,1280,126,A(Black,.69f),A(Black,0));
        Fade(0,586,1280,134,A(Black,0),A(Black,.77f));
        if(bruise>0){
            Fade(0,0,1280,172,A(Red,.48f),A(Red,0));
            Fade(0,548,1280,172,A(Red,0),A(Red,.48f));
        }
    }
}
