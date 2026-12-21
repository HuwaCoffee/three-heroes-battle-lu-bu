using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Decorative lights and weather are deterministic. No simulation randomness or
    // extra colliders, and every ground mark is below warning shapes and combatants.
    float DuskLight=>night?1:Smooth((elapsed/TimeLimit-.37f)/.63f);
    static Color YardLight(Yard y)=>y switch{
        Yard.Foundry=>Hex(0xff984c),Yard.Cloister=>Hex(0xffefbe),Yard.Quay=>Hex(0x9cd3ee),
        Yard.Marsh=>Hex(0xa1efcf),Yard.Heath=>Hex(0xe6c08d),Yard.Ferry=>Hex(0xbddfdb),_=>Hex(0xf3bd78)
    };
    void WorldFloor(){
        if(night){
            Color c=day==1?Gold:day==2?Blue:hunt==0?Ivory:hunt==1?Coral:Mint;
            V at=ScreenPos(focus);
            if(_training){
                c=StoneTone(_pattern.stone);
                Inlay(at,455,12,c,.16f);
                Glow(at,385,233,A(Black,.19f));
            }else Inlay(at,455,day==1?8:day==2?12:16,c,.36f);
            for(int i=0;i<8;i++){
                V p=ScreenPos(focus+Dir(i*PI/4)*540);
                Glow(p,171,120,A(c,.15f+.055f*Sin(elapsed*1.8f+i)));
            }
        }else foreach(var s in sites){
            if((s.p-cam).sqrMagnitude>1950*1950)continue;
            V at=ScreenPos(s.p);
            if(!s.combat){
                if(!s.done||s.type==Altar)Inlay(at,137,8,s.type==Altar?Gold:Mint,.46f);
                continue;
            }
            var y=camps[s.key].ground;
            bool keep=s.type==Keep;
            float r=keep?386:198;
            var accent=YardLight(y);
            if(y==Yard.Cloister||y==Yard.Square||y==Yard.Foundry||keep)
                Inlay(at,r,keep?12:6,accent,s.done?.12f:s.active?.48f:.28f);
            if(y==Yard.Foundry)ForgeFloor(s,at,r);
            if(y==Yard.Quay||y==Yard.Marsh||y==Yard.Ferry){
                for(int j=0;j<16;j++){
                    int k=j*13+7;
                    V p=ScreenPos(s.p+Dir(j*2.4f)*(r*(.84f+Hash(k)*2.7f)));
                    float u=Repeat(visual*.51f+Hash(k+6),1);
                    Arc(p,7+u*36,0,PI*2,1.9f,A(accent,Sin(u*PI)*.35f),.39f,24);
                    Glow(p,76,21,A(accent,.067f));
                }
            }
            if(s.ready){
                for(int i=0;i<5;i++){
                    float a=i*2*PI/5+visual*.38f;
                    Gem(at+Proj(Dir(a))*75,3,6,Gold);
                }
            }
        }
        foreach(var prop in visible)if(prop.art==17||prop.art==Smithy||prop.art==7){
            V foot=ScreenPos(prop.p);
            float t=1+.09f*Sin(visual*5+prop.p.x)+.035f*Sin(visual*13);
            float w=(prop.art==Smithy?272:137)*t;
            Glow(foot,w,w*.52f,A(Hex(0xfab85e),.13f+.21f*DuskLight));
        }
    }
    static void Inlay(V p,float r,int sides,Color color,float opacity){
        Color c=A(color,opacity);
        Circle(p,r,2.3f,c);Circle(p,r*.975f,1.2f,c);Circle(p,r*.64f,1.6f,c);
        for(int i=0;i<sides;i++){
            float u=i*PI*2/sides,s=PI/sides;
            V tip=p+Proj(Dir(u))*r*.956f;
            V root=p+Proj(Dir(u))*r*.357f;
            for(int k=-1;k<=1;k+=2){
                V q=p+Proj(Dir(u+s*k*.63f))*r*.72f;
                Line(tip,q,2,c);Line(root,q,1.5f,c);
            }
            Gem(p+Proj(Dir(u+s))*r*.84f,3,5,c);
            Arc(p,r*.946f,u-s*.48f,u+s*.48f,4,c,Y,8);
        }
    }
    void ForgeFloor(Site s,V p,float radius){
        float heat=s.done?.22f:s.active?1:.62f;
        for(int i=0;i<10;i++){
            float angle=i*PI/5;
            V a=p+Proj(Dir(angle))*(radius*.89f),b=p+Proj(Dir(angle))*(radius*1.48f);
            V step=Proj(Turn(Dir(angle)))*10;
            float t=.71f+.20f*Sin(visual*2+i*5);
            V lip=V.Lerp(a,b,.71f);
            Color brass=A(Gold,.12f+.28f*heat);
            Quad(a+step,lip+step*.65f,lip-step*.65f,a-step,A(Deep,.39f));
            Tri(lip+step*.65f,b,lip-step*.65f,A(Deep,.36f));
            for(int k=-1;k<=1;k+=2){
                V hinge=lip+step*(k*.63f);
                Line(a+step*k,hinge,1.6f,brass);Line(hinge,b,1.2f,brass);
            }
            Line(a,b,8,A(Coral,.58f*t*heat));Line(a,lip,3,A(Gold,t*heat));
            for(int j=1;j<7;j++){
                V q=V.Lerp(a,lip,j/7f),w=step*(1-j*.05f);
                Line(q-w,q+w,3,A(Ink,.46f));
                Line(q-w-V.up,q+w-V.up,1.2f,brass);
                float phase=Repeat(visual*.67f+Hash(j+10*i),1);
                if(j%3==0)Gem(q+new V(phase*12,-phase*57),2,4,A(Gold,(1-phase)*heat));
            }
            Glow((a+b)*.5f,83,48,A(Coral,.45f*heat*t));
        }
    }
    void WorldAir(){
        // Thin parallax banks of cold mist with sparse copper cinders.
        for(int i=0;i<14;i++){
            float x=Repeat(Hash(i*23)*2130-cam.x*.29f+visual*(i%2==0?16:-11),2600)-620;
            float h=Repeat(Hash(172-i)*1580-cam.y*.13f+visual*2,1420)-357;
            float veil=Smooth(Abs(h-HeroScreen.y)/255);
            Glow(new V(x,h),385+Hash(i)*232,76+57*Hash(i+2),A(night?Hex(0x89a2c2):Hex(0xb0bcca),.094f*veil));
        }
        for(int i=0;i<48;i++){
            float t=Repeat(visual*(.06f+.1f*Hash(i))+Hash(i+17),1);
            V p=new V(Repeat(Hash(i+33)*2020+35*Sin(i+t*7)-cam.x*.26f,2020)-370,Repeat(1420*(1-t)-cam.y*.17f,1420)-335);
            float a=Sin(PI*t)*Smooth((p-HeroScreen).magnitude/248);
            Glow(p,9,11,A(Coral,a*.32f));Gem(p,.8f,1.6f,A(Gold,a*.86f));
        }
        Yard y=night?Final?hunt switch{0=>Yard.Cloister,1=>Yard.Foundry,_=>Yard.Quay}:day==1?Yard.Square:Yard.Cloister:Yard.Heath;
        float weight=night?1:.53f;
        if(!night){
            float best=0;
            foreach(var s in sites)if(s.combat){
                float w=1-Smooth((V.Distance(hero,s.p)-(s.type==Keep?910:535))/625);
                if(w<=best)continue;
                best=w;y=camps[s.key].ground;
                weight=w*(s.done?.46f:1);
            }
        }
        Color c=YardLight(y);
        for(int i=0;i<74;i++){
            float size=Hash(i*17+1),speed=35+size*62;
            bool rising=y==Yard.Foundry||y==Yard.Marsh;
            bool rain=y==Yard.Quay;
            float drift=rain?-90:rising?17:-39;
            float x=Repeat(Hash(i*13)*2240+visual*drift-cam.x*.16f,2240)-470;
            float v=Repeat(Hash(713+i)*1540+visual*speed*(rain?4.6f:rising?-1:.62f)-cam.y*.11f,1540)-410;
            float flutter=Sin(visual*1.43f+3*i);
            V p=new V(x+(rain?0:flutter*22),v);
            float alpha=(.27f+size*.4f)*weight*Smooth((p-HeroScreen).magnitude/182);
            if(rain){Line(p,p+new V(-3,12+size*10),1.4f,A(c,alpha*.68f));continue;}
            if(y==Yard.Foundry||y==Yard.Marsh||y==Yard.Square){
                Glow(p,13,13,A(c,alpha*.48f));Gem(p,1+size*1.5f,1.9f+3*size,A(c,alpha));
            }else{
                V d=Dir(i+visual*1.57f)*(3+size*5),side=Turn(d)*flutter*.4f;
                Quad(p-d,p-side,p+d,p+side,A(c,alpha));
            }
        }
        if(y==Yard.Cloister||y==Yard.Ferry||y==Yard.Marsh){
            for(int i=0;i<3;i++){
                V top=new V(510*i+Sin(visual*.15f)*70,-320);
                V end=top+new V(-390,1250);
                for(int j=0;j<5;j++){
                    float w=20+21*j;
                    Quad(top+V.right*w,top-V.right*w,end-V.right*w*2,end+V.right*w*2,A(c,.0125f*weight));
                }
            }
        }
    }
}
