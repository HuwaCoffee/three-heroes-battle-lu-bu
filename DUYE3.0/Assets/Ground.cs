using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    void Arena(){
        TerrainPass();Scenery();
        if(!night){
            foreach(var s in sites){
                if(s.done&&s.type!=Altar)continue;
                V p=ScreenPos(s.p);
                if(p.x< -310||p.x>1590||p.y< -240||p.y>1000)continue;
                Color c=SiteColor(s);
                if(s.ready||!s.combat){
                    Glow(p,120,54,A(c,.48f));Circle(p,90,2,A(c,.71f));
                    Fade(p.x-8,p.y-126,16,126,A(c,0),A(c,.67f));
                    Gem(p-V.up*(39+4*Sin(visual*3)),9,16,c);
                }
            }
            if(lost>0){
                V p=ScreenPos(grave);Glow(p,64,95,A(Blue,.68f));
                Line(p,p-V.up*60,6,Steel);Line(p+new V(-15,-41),p+new V(15,-41),5,Ivory);
            }
        }
        if(!Final&&((hero-CenterOfStorm).magnitude+1860>Safe||Outside(hero))){
                for(int i=0;i<200;i++){
                    V a=CenterOfStorm+Dir(i*PI/100)*Safe,b=CenterOfStorm+Dir((i+1)*PI/100)*Safe;
                    V p=ScreenPos(a),q=ScreenPos(b);
                    Quad(p,q,q+Proj((b-CenterOfStorm).normalized)*50000,p+Proj((a-CenterOfStorm).normalized)*50000,A(Hex(0x211935),.60f));
                    Line(p,q,5,Blue);
                }
                for(int i=0;i<133;i++){
                    V drop=new V(Hash(i)*2000-300,Repeat(Hash(i+112)*1399+visual*420,1399)-320);
                    if(Outside(hero))Line(drop,drop+new V(-13,34),1,A(Blue,.69f));
                }
            }
        foreach(var e in mobs)Warn(e);
        foreach(var f in fx)if(f.kind==3){
            DashPose(ScreenPos(f.p),f.v,f.size,A(Mint,.34f*f.life/f.total));
        }
        ActorLayer();
        foreach(var s in shots){
            V p=ScreenPos(s.p)-V.up*15;
            if(s.ally)Arc(p-s.v.normalized*33,44,Angle(s.v)-.8f,Angle(s.v)+.8f,8,Mint,1);
            else{
                Glow(p,42,42,A(Red,.66f));
                Line(p-s.v*.071f,p,8,Red);Oval(p,12,12,Red);Oval(p,7,7,Ivory);
            }
        }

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
        Ash(45);
    }
    void Warn(Enemy e){
        V p=ScreenPos(e.p);float a=Angle(e.dir);
        if(e.wind<=0)return;
        float u=1-e.wind/e.total;
        Color warn=Color.Lerp(Red,Gold,u*u);
        if(e.move==5){
            V dest=ScreenPos(QueenLanding(e));
            Circle(dest,92,2,Blue);Circle(dest,90*(1-u),3,Blue);
            Line(p,dest,2,A(Blue,.46f));
        }else if(e.move==4){
            Arc(p,430,0,PI*2,295,A(Red,.24f));
            Arc(p,430,0,PI*2,295*u,A(Red,.39f));Circle(p,135,4,Gold);
        }else if(e.move==0||e.move==3){
            float arc=e.move==0?1.26f:PI;
            Arc(p,(e.reach+10),a-arc,a+arc,(e.reach+10),A(Red,.27f));
            Arc(p,(e.reach+10)*u,a-arc,a+arc,(e.reach+10)*u,A(Red,.29f));
            Arc(p,(e.reach+10),a-arc,a+arc,4,warn);
            if(e.move==0)for(int j=-1;j<=1;j+=2)Line(p,p+Proj(Dir(a+arc*j))*(e.reach+10),2,warn);
        }else if(e.move==2||e.move==6){
            V d=Proj(e.dir)*(e.watch!=null?Lane(e,e.length,true):e.length),b=Proj(Turn(e.dir))*(e.width+10);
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
                V d=Proj(Dir(a+i*PI*2/count))*(e.watch!=null?Lane(e,538,false):e.boss?305:538);
                Line(p,p+d,4,A(Red,.5f));Line(p,p+d*u,2,warn);
            }
        }
        Gem(p-V.up*(e.boss?196:103),6,12,warn);
    }
}
