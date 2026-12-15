using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    readonly System.Collections.Generic.List<(V a,V b)> roads=new System.Collections.Generic.List<(V,V)>();
    void Roadside(){
        // The faint lines on the atlas correspond to these broken cobbled causeways.
        foreach(var road in roads){
            V v=road.b-road.a;
            float near=Clamp01(V.Dot(cam-road.a,v)/v.sqrMagnitude);
            if((road.a+v*near-cam).sqrMagnitude>1000*1000)continue;
            V f=v.normalized,side=Turn(f);
            for(int i=4;i*48<v.magnitude-180;i++){
                V p=ScreenPos(road.a+f*(48*i));
                if(p.x< -150||p.x>1430||p.y< -135||p.y>836)continue;
                V dx=Proj(f)*22,dy=Proj(side);
                float wear=Hash(i+(int)road.a.x);
                if(wear<.12f)continue;
                Quad(p-dx-dy*68,p+dx-dy*68,p+dx+dy*68,p-dx+dy*68,A(Gold,.035f+.067f*wear));
                for(int j=-1;j<=1;j+=2){
                    V q=p+dy*(j*(76+wear*4));
                    Line(q-dx,q+dx,7,A(Ink,.46f));
                    Line(q-dx-V.up*2,q+dx-V.up*2,3,A(Steel,.38f));
                    if((i+j)%8!=0)continue;
                    Oval(q,25,6,A(Black,.52f));
                    Line(q,q-V.up*39,16,Deep);Line(q-V.right*5,q-V.up*38-V.right*5,3,Steel);
                    Gem(q-V.up*39,13,7,Steel);Gem(q-V.up*34,13,6,Ink);
                    Glow(q-V.up*47,28,38,A(Coral,.57f));
                    Gem(q-V.up*46,3,7+Sin(visual*7+i)*2,Gold);
                }
            }
        }
    }
    void Arena(){
        V center=ScreenPos(CenterOfStorm);
        // Mirrored UVs hide seams. World-anchored stains and ash keep movement readable.
        stone.wrapMode=TextureWrapMode.Mirror;
        Picture(stone,V.zero,1280,720,new Rect((cam.x-mid.x-shakeVec.x)/1460,(cam.y-(mid.y+shakeVec.y)/Y)/1460,1280f/1460,720f/(1460*Y)),
            night?Hex(0x8887a3):day==1?Hex(0xbec3c7):Hex(0xc4aba0));
        for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){
            int x=RoundToInt(cam.x/460)+i,y=RoundToInt(cam.y/460)+j,k=x*47+y;
            V p=ScreenPos(new V(x*460+Hash(k)*250,y*460+Hash(k+377)*170));
            Glow(p,300,198,A(k%2==0?Ink:Wine,.21f));
            for(int a=0;a<8;a++){
                V q=p+new V(Hash(k+a)*175,Hash(k-a)*75);
                Line(q,q+new V(9*Hash(k),-4-Hash(k+a)*18),1.6f,A(Steel,.29f));
            }
        }
        if(!night){
            Roadside();
            foreach(Site site in sites){
                V p=ScreenPos(site.p);
                if(p.x< -390||p.x>1670||p.y< -180||p.y>1220)continue;
                Color c=SiteColor(site);
                int monument=site.type switch{Chapel=>0,Forge=>2,Altar=>3,1=>3,2=>0,_=>1};
                float size=site.type==Keep?350:site.type==Altar?164:222;
                Monument(p+new V(12,-68),monument,size,site.done?.55f:1);
                if(site.done&&site.type!=Altar)continue;
                Circle(p,111,1,A(c,.63f));Circle(p,115,2,A(c,.24f));
                for(int j=0;j<8;j++)Gem(p+Proj(Dir(j*PI/4))*112,3,5,A(c,.77f));
                if(site.active)continue;
                Glow(p,97,48,A(c,.45f));
                if(site.ready||!site.combat){
                    Fade(p.x-9,p.y-109,18,109,A(c,0),A(c,.61f));
                    Gem(p-V.up*(34+4*Sin(visual*3)),9,16,c);
                }
            }
            if(lost>0){
                V p=ScreenPos(grave);Glow(p,64,95,A(Blue,.68f));
                Line(p,p-V.up*60,6,Steel);Line(p+new V(-15,-41),p+new V(15,-41),5,Ivory);
            }
            V end=ScreenPos(focus);
            Circle(end,NightRadius,2,A(Gold,.48f));
            for(int i=0;i<12;i++)Gem(end+Proj(Dir(i*PI/6))*NightRadius,6,9,A(Gold,.83f));
        }else{
            Monument(center-new V(329,135),3,253,.85f);
            Monument(center+new V(313,-163),day==3?0:1,305,.85f);
            for(int i=0;i<16;i++){
                V d=Proj(Dir(i*PI/8));
                Gem(center+d*389,6,10,A(Gold,.7f));Line(center+d*271,center+d*370,1,A(Gold,.24f));
            }
            Circle(center,382,2,A(Gold,.5f));Circle(center,279,1,A(Steel,.44f));
        }
        float r=Safe;
        if((cam-CenterOfStorm).magnitude+990>=r){
            Arc(center,15000,0,2*PI,15000-r,A(Hex(0x211229),.73f),Y,300);
            Arc(center,r,0,2*PI,4,A(Blue,.95f),Y,300);
            Arc(center,r+27,0,2*PI,26,A(Blue,.18f),Y,300);
            for(int i=0;i<92;i++){
                V drop=new V(Hash(i)*1330,Repeat(Hash(i+112)*799+visual*420,799));
                V delta=drop-center;delta.y/=Y;
                if(delta.magnitude>r)Line(drop,drop+new V(-13,34),1,A(Blue,.53f));
            }
        }
        foreach(var e in mobs)Warn(e);
        foreach(var f in fx)if(f.kind==3){
            DrawPose(movesAtlas,motions[1],ScreenPos(f.p),.30f,f.size,A(Mint,.49f*f.life/f.total));
        }
        foreach(var e in mobs)EnemyArt(e);
        foreach(var s in shots){
            V p=ScreenPos(s.p)-V.up*15;
            if(s.ally)Arc(p-s.v.normalized*33,44,Angle(s.v)-.8f,Angle(s.v)+.8f,8,Mint,1);
            else{
                Glow(p,42,42,A(Red,.66f));
                Line(p-s.v*.071f,p,8,Red);Oval(p,12,12,Red);Oval(p,7,7,Ivory);
            }
        }
        Fighter(ScreenPos(hero));
        foreach(var f in fx){
            V p=ScreenPos(f.p);float l=f.life/f.total;Color c=A(f.color,l);
            switch(f.kind){
                case 0:
                    p-=V.up*26;
                    Tri(p,p+Turn(f.v.normalized)*f.size*l,p-Proj(f.v)*.075f,c);break;
                case 1:Circle(p,f.size*(1-l*l),9*l,c);break;
                case 4:
                    p-=V.up*32;
                    Gem(p,4,f.size*l,Ivory);Gem(p,f.size*l,4,Ivory);Glow(p,72,52,A(Gold,l*.64f));break;
                case 5:Line(p,p+new V(20,-112),6,c);Line(p+new V(20,-112),p+new V(-11,-103),7,c);Line(p+new V(-11,-103),p+new V(73,-380),5,c);break;
                case 6:Arc(p-V.up*16,f.size,Angle(f.v)-1.26f,Angle(f.v)+1.26f,16*l,c);break;
            }
        }
        Ash(48);
        Fade(0,0,1280,108,A(Black,.75f),A(Black,0));Fade(0,611,1280,109,A(Black,0),A(Black,.84f));
        if(bruise>0){Fade(0,0,1280,172,A(Red,.44f),A(Red,0));Fade(0,548,1280,172,A(Red,0),A(Red,.44f));}
    }
    void Warn(Enemy e){
        V p=ScreenPos(e.p);float a=Angle(e.dir);
        if(e.wind<=0)return;
        float u=1-e.wind/e.total;
        Color warn=Color.Lerp(Red,Gold,u*u);
        if(e.move==5){
            V dest=ScreenPos(focus-Unit(e.p-focus,V.right)*279);
            Circle(dest,92,2,Blue);Circle(dest,90*(1-u),3,Blue);
            Line(p,dest,2,A(Blue,.46f));
        }else if(e.move==4){
            Arc(p,430,0,PI*2,295,A(Red,.24f));
            Arc(p,430,0,PI*2,295*u,A(Red,.39f));Circle(p,135,4,Gold);
        }else if(e.move==0||e.move==3){
            float arc=e.move==0?1.26f:PI;
            Arc(p,e.reach,a-arc,a+arc,e.reach,A(Red,.27f));
            Arc(p,e.reach*u,a-arc,a+arc,e.reach*u,A(Red,.29f));
            Arc(p,e.reach,a-arc,a+arc,4,warn);
            if(e.move==0)for(int j=-1;j<=1;j+=2)Line(p,p+Proj(Dir(a+arc*j))*e.reach,2,warn);
        }else if(e.move==2){
            V d=Proj(e.dir)*e.length,b=Proj(Turn(e.dir))*e.width;
            Quad(p-b,p+b,p+d+b,p+d-b,A(Red,.25f));
            Quad(p-b,p+b,p+d*u+b,p+d*u-b,A(Red,.33f));
            Line(p+b,p+b+d,3,warn);Line(p-b,p-b+d,3,warn);
            for(int j=1;j<=3;j++){
                V q=p+d*(.25f*j+u*.16f);
                Line(q-b*.5f,q+d*.06f,3,warn);Line(q+b*.5f,q+d*.06f,3,warn);
            }
        }else{
            int count=Rays(e);
            for(int i=0;i<count;i++){
                V d=Proj(Dir(a+i*PI*2/count))*(e.boss?305:538);
                Line(p,p+d,4,A(Red,.5f));Line(p,p+d*u,2,warn);
            }
        }
        Gem(p-V.up*(e.boss?196:103),6,12,warn);
    }
}
