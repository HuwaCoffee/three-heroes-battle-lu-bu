using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    void Arena(){
        V center=ScreenPos(V.zero);
        Color ground=night?Hex(0x142336):day==1?Hex(0x18393e):Hex(0x283044);
        Box(0,0,1280,720,ground);
        Glow(center,1100,830,A(night?Blue:Mint,.106f));
        float t=visual;
        for(int i=0;i<550;i++){
            V p=ScreenPos(new V(Hash(i+390)*3300-1650,Hash(i-451)*3300-1650));
            if(p.x< -120||p.y< -100||p.x>1400||p.y>820)continue;
            Oval(p,Hash(i-39)*99+29,Hash(i+451)*37+18,A(Ink,.12f),7);
            for(int j=0;j<7;j++){
                V q=p+new V(Hash(i*9-j)*110-55,Hash(i+j*53)*48-24);
                Tri(q,q+new V(4,0),q+new V(7+Sin(t*2+i)*3,-Hash(55*i-j)*14),A(Steel,.22f));
                if(j==1)Gem(q,4,2,A(Gold,.5f));
            }
        }
        foreach(var s in sites){
            V dir=s.p.normalized;
            for(int k=3;k<s.p.magnitude/39-2;k++){
                V p=ScreenPos(dir*k*39+Turn(dir)*(10*Sin(k*.58f)));
                V u=Proj(dir)*17,v=Proj(Turn(dir))*(32+Hash(k+523)*24);
                Quad(p-u-v,p-u+v,p+u+v,p+u-v,A(Steel,.066f));
                Line(p-u-v,p-u+v,1,A(Steel,.19f));
            }
        }
        for(int i=0;i<3;i++)Circle(center,96+i*10,2,A(Gold,.38f));
        for(int j=0;j<12;j++)Gem(center+Proj(Dir(j*PI/6))*106,4,5,Gold);
        for(int j=0;j<8;j++){
            V d=Dir(j*PI/4);
            Tri(center+Proj(d)*87,center+Proj(Turn(d))*14,center-Proj(Turn(d))*14,A(Gold,.14f));
        }
        if(!night)foreach(var s in sites){
            V p=ScreenPos(s.p);
            Color tint=s.done?Steel:Group(s.type);
            Oval(p,128,87,A(Ink,.24f),32);
            Circle(p,129,2,A(tint,.33f));Circle(p,123,1,A(tint,.34f));
            if(!s.done){
                for(int j=0;j<4;j++){
                    float a=j*PI*.5f;
                    Arc(p,128,a-.23f,a+.23f,5,A(tint,.72f));
                    Gem(p+Proj(Dir(a))*128,5,7,tint);
                }
                if(!s.active){
                    Glow(p,118,72,A(tint,.25f));
                    Fade(p.x-5,p.y-187,10,187,A(tint,0),A(tint,.53f));
                    Gem(p-V.up*(42+Sin(t*4)*5),13,21,tint);
                    Gem(p-V.up*(42+Sin(t*4)*5),9,15,Deep);
                    Gem(p-V.up*(42+Sin(t*4)*5),5,9,tint);
                }
            }
        }
        for(int i=0;i<96;i++){
            V d=Dir(i*PI/48);V p=ScreenPos(d*(Radius+53+Hash(i)*76));
            if(p.x< -220||p.x>1500||p.y< -100||p.y>980)continue;
            Oval(p,136,75,A(Ink,.43f),8);
            Pines(p,76+Hash(i+1)*134,Color.Lerp(Deep,Black,Hash(i+12)));
        }
        for(int i=0;i<12;i++){
            V p=ScreenPos(Dir(i*PI/6+.21f)*993);
            Line(p,p-V.up*70,6,Black);Lamp(p-V.up*65,.82f);
        }
        float r=Safe;
        if(r<Radius+5){
            Arc(center,3700,0,2*PI,3700-r,A(Hex(0x490f31),.54f),Y,140);
            Arc(center,r,0,2*PI,3,A(Coral,.84f),Y,140);
            Arc(center,r+14,0,2*PI,9,A(Red,.17f),Y,140);
        }
        foreach(var e in mobs)Warn(e);
        foreach(var f in fx)if(f.kind==3){
            V p=ScreenPos(f.p);
            Tri(p+V.left*18,p+V.right*18,p-V.up*61,A(Mint,.36f*f.life/f.total));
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
        Fighter(ScreenPos(hero),1,false);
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
        Petals(24);
        Fade(0,0,1280,108,A(Black,.75f),A(Black,0));Fade(0,611,1280,109,A(Black,0),A(Black,.84f));
        if(bruise>0){Fade(0,0,1280,172,A(Red,.44f),A(Red,0));Fade(0,548,1280,172,A(Red,0),A(Red,.44f));}
    }
    void Warn(Enemy e){
        V p=ScreenPos(e.p);float a=Angle(e.dir);
        if(e.wind<=0)return;
        float u=1-e.wind/e.total;
        Color warn=Color.Lerp(Red,Gold,u*u);
        if(e.move==0||e.move==3){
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
            int count=e.boss?(day==2?13:9):1;
            for(int i=0;i<count;i++){
                V d=Proj(Dir(a+i*PI*2/count))*(e.boss?305:538);
                Line(p,p+d,4,A(Red,.5f));Line(p,p+d*u,2,warn);
            }
        }
        Gem(p-V.up*(e.boss?117:73),6,12,warn);
    }
}
