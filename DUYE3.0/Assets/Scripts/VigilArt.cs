using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // A ribbon is tapered from a translucent tail to a bright moving cutting edge.
    // Its width is in the same projected world units as Range, not screen pixels.
    void SteelArc(V p,float r,float angle,float length,float width,Color ink,float opacity){
        opacity*=FriendlyAlpha(p,r);
        V head=p+Proj(Dir(angle))*r;
        Glow(head,32,20,A(ink,opacity*.31f),16);
        const int segments=28;
        V previous=head,inner=head;
        for(int j=1;j<=segments;j++){
            float f=j/(float)segments,a=angle-length*f;
            float w=width*Pow(1-f,.86f)*Smooth(f*12);
            V d=Proj(Dir(a)),next=p+d*(r*(1-.095f*f)),cut=next-d*w;
            float k=opacity*(1-f);
            Quad(previous,next,cut,inner,A(ink,k*.51f));
            Line(previous,next,5.4f,A(ink,k*.42f));
            Line(previous,next,2.3f,A(Ivory,k*.94f));
            if(j%3==0)Line(cut,cut+Proj(Turn(Dir(a)))*12,1.2f,A(ink,k*.75f));
            previous=next;inner=cut;
        }
    }
    void Facet(V a,V b,float w,Color c,float alpha){
        V n=Turn(Unit(b-a,V.right))*w;
        V u=V.Lerp(a,b,.39f);
        Tri(a,u+n,b,A(Ink,.58f*alpha));Tri(a,u-n,b,A(c,.88f*alpha));
        Tri(a,u+n*.74f,b,A(c,.49f*alpha));
        Line(u-n*.76f,b,1.6f,A(Ivory,.87f*alpha));Line(a,b,1.1f,A(c,alpha));
    }
    void InlaidStar(V p,float r,int rays,float angle,Color tone,float opacity){
        for(int i=0;i<rays;i++){
            V d=Dir(angle+i*PI*2/rays);
            V h=Proj(Turn(d));
            V a=p+Proj(d)*r*.46f,b=p+Proj(d)*r;
            Tri(a+h*r*.064f,b,a-h*r*.071f,A(tone,.51f*opacity));
            Line(a,b,1.4f,A(Ivory,.61f*opacity));
        }
    }
    void DrawStake(Peg t){
        V p=ScreenPos(t.p);
        Color c=PathTint;
        float armed=t.armed>0?.43f:1;
        Glow(p,103,68,A(Black,.64f));Glow(p,71,46,A(c,t.delay<0?.27f:.69f));
        float r=t.delay<0?vigils.trip*.68f:vigils.trip*.78f+39*Clamp01(t.delay/.16f);
        for(int i=0;i<4;i++){
            float a=i*PI*.5f+.35f;
            Arc(p,r,a,a+1.14f,1.6f,A(c,armed*.82f),Y,13);
            V dir=Proj(Dir(a)),q=p+dir*35;
            Line(p,q,6,A(Ink,.90f));Line(p,q,2,A(c,armed));
            Facet(q+dir*5,q-V.up*23-dir*10,5,c,armed);
        }
        V top=p-V.up*21;
        Gem(top,13,17,Ink);Gem(top,10,14,c);Gem(top,7,11,Deep);Gem(top,3,7,t.reserve?Steel:Ivory);
        if(t.delay>=0)InlaidStar(p,r,8,visual,FlameCore,.7f);
    }
    void PaintedFloor(){
        if(!NativePath||onBridge)return;
        Color c=PathTint;
        if(_whirl>0){
            float a=_spinFrom+(_spinTotal-_whirl)*14.8f;
            float o=Clamp01(_whirl/.16f);
            V p=HeroScreen-V.up*28;
            Glow(HeroScreen,BladeReach*1.13f,BladeReach*.72f,A(c,.19f*o));
            if(!glass){
            SteelArc(p,BladeReach,a,3.63f,39,c,o);
            SteelArc(p,BladeReach*.80f,a+2.72f,3.07f,25,c,.93f*o);
            SteelArc(p,BladeReach*1.045f,a-.7f,1.86f,7,Gold,.67f*o);
            }
            for(int i=0;i<20;i++){
                float t=Repeat(i*.641f+visual*.78f,1),b=a-t*5;
                V q=p+Proj(Dir(b))*(BladeReach*(.76f+.37f*Hash(i)));
                q.y-=43*t;
                Line(q,q+Proj(Turn(Dir(b)))*10,2,A(FlameCore,o*(1-t)));
            }
        }
        for(int i=0;i<_pegs.Count;i++){
            var t=_pegs[i];DrawStake(t);
            if(!Learned(PathNode.Echo))continue;
            for(int j=0;j<i;j++){
                var other=_pegs[j];
                if((other.p-t.p).magnitude>340||!Visible(t.p,other.p))continue;
                V a=ScreenPos(t.p),b=ScreenPos(other.p);
                Line(a,b,1.55f,A(c,.72f));Gem(V.Lerp(a,b,Repeat(visual,1)),3,5,FlameCore);
            }
        }
        if(!glass&&job==Job.Mage&&fieldTime>0){
            V z=ScreenPos(fieldAt);float spin=visual*.54f;
            InlaidStar(z,116,8,spin,c,.74f);Circle(z,104,1.8f,A(c,.6f));
        }
        foreach(var e in mobs){
            int n=Marks(e);
            if(n==0||!OnScreenFire(ScreenPos(e.p)))continue;
            V p=ScreenPos(e.p);
            if(job==Job.Mage){
                for(int k=0;k<n*2;k++){
                    float s=PI*k/3+1;
                    V root=p+Proj(Dir(s))*28;
                    Facet(root,root+new V(Cos(s)*11,-(n==3?48:21)*(1+.3f*Sin(k*12))),7,c,.91f);
                }
                Glow(p,56,33,A(c,.36f));
            }else if(job==Job.Bard){
                float angle=visual*2+Hash((int)e.home.x);
                for(int j=0;j<n;j++)Arc(p,34+7*j,angle+2.1f*j,angle+3+2.1f*j,2.7f,A(c,.9f),Y,18);
                for(int j=0;j<n;j++){
                    float phase=angle+j*2*PI/n;
                    V origin=p+Proj(Dir(phase))*45-V.up*(17+8*Sin(phase));
                    Gem(origin,3,6,Ivory);Glow(origin,20,18,A(c,.5f));
                    Line(origin,origin+new V(6,-17),1.4f,c);
                    Facet(origin+new V(6,-17),origin+new V(14,-10),3,c,.95f);
                }
                Glow(p,80,48,A(c,.30f));
            }else if(job==Job.Rogue){
                Glow(p,62,36,A(c,.36f));
                for(int i=0;i<n;i++){
                    V d=Proj(Dir(2*PI*i/MarkCap-PI*.5f));
                    Tri(p+d*23,p+d*45,p+d*32+Turn(d)*7,A(c,.93f));
                    float u=Repeat(visual*1.19f+i*.39f,1);
                    V q=p+d*(39+u*21)-V.up*u*67;
                    Facet(q,q-V.up*12,3.3f,c,Sin(u*PI));
                    Glow(q,13,17,A(c,.37f*Sin(u*PI)));
                }
            }
        }
        foreach(var t in _traces){
            float l=Clamp01(t.life/t.total),u=1-l;
            V p=ScreenPos(t.b);if(!OnScreenFire(p))continue;
            float r=t.width*(1-l*l);
            if(t.type==SealFx.Quiet){
                if(job==Job.Rogue)Line(ScreenPos(t.a),p,2+9*l,A(c,.43f));
                else Circle(p,t.width*Max(l,.2f),2.4f,A(c,.83f));
                continue;
            }
            if(t.type==SealFx.Hawk||t.type==SealFx.Chain||t.type==SealFx.Spark||t.type==SealFx.Blades)continue;
            if(glass&&(t.type==SealFx.Trap||t.type==SealFx.Crystal&&t.width>=126||t.type==SealFx.Toll&&t.width==108))continue;
            Glow(p,r*1.42f,r,A(c,.55f*l));
            if(t.type==SealFx.Toll){
                for(int j=0;j<3;j++)Circle(p,r*(1-.16f*j),4.5f*l,A(c,l));
                InlaidStar(p,r,10,u*1.3f,c,l);
            }else if(t.type==SealFx.Crystal){
                for(int j=0;j<10;j++){
                    V d=Dir(j*PI/5);
                    V q=p+Proj(d)*r;
                    Facet(p+Proj(d)*r*.37f,q-new V(0,Hash(j+6)*44*l),r*.079f,c,l);
                    Gem(q,2,6*l,A(Ivory,l));
                }
                Circle(p,r,2.2f,A(c,.68f*l));
            }else{
                InlaidStar(p,r,t.type==SealFx.Trap?12:6,.5f,c,l);
                SteelArc(p,r,u*4,3,.18f*r,c,l);SteelArc(p,r,u*4+PI,3,.16f*r,c,l);
            }
        }
    }
    void PaintedAir(){
        if(!NativePath||onBridge)return;
        Color c=PathTint;
        foreach(var b in _edges){
            if(b.delay>0)continue;
            V p=ScreenPos(b.p)-V.up*29;
            if(!OnScreenFire(p))continue;
            V d=Proj(b.d);
            if(b.type==Missile.Crest){
                V hub=p-d*b.radius;float angle=Angle(b.d);
                for(int j=-1;j<=1;j+=2)SteelArc(hub,b.radius*1.17f,angle,1.46f*j,b.radius*.42f,c,.95f);
                InlaidStar(p,19,4,angle,c,.8f);
                for(int k=-1;k<=1;k++){
                    V q=p+Proj(Turn(b.d))*(k*b.radius*.74f);
                    Line(q-d*94,q,2,A(c,.54f));
                }
            }else{
                V tail=p-d*(b.type==Missile.Steel?56:83);
                Line(tail,p,9,A(c,.21f));Line(tail,p,2.3f,A(c,.82f));
                Facet(p-d*46,p+d*12,b.type==Missile.Ice?8:5,c,1);
                Glow(p,20,18,A(c,.5f));
            }
        }
        foreach(var t in _traces){
            float l=Clamp01(t.life/t.total),u=1-l;
            V from=ScreenPos(t.a)-V.up*31,to=ScreenPos(t.b)-V.up*39;
            if(!OnScreenFire(to))continue;
            if(t.type==SealFx.Hawk||t.type==SealFx.Chain){
                float height=t.type==SealFx.Hawk?58:24;
                V prev=from;
                for(int k=1;k<=16;k++){
                    float q=k/16f;
                    V next=V.Lerp(from,to,q)-V.up*Sin(q*PI)*height;
                    Line(prev,next,6*l,A(c,.21f*l));Line(prev,next,2*l,A(Ivory,.85f*l));prev=next;
                }
                V moth=V.Lerp(from,to,u)-V.up*Sin(u*PI)*height;
                Glow(moth,36,30,A(c,.63f));Gem(moth,3,9,c);
                for(int j=-1;j<=1;j+=2)Facet(moth,moth+new V(15*j,-Sin(u*PI*5)*17),4,c,.91f);
            }else if(t.type==SealFx.Blades){
                if(job==Job.Mage){
                    Facet(from,to+Unit(to-from,face)*44,13*l+2,c,l);
                    Facet(to-new V(-21,142),to+V.up*36,18*l,c,l);
                }else{
                    V d=Unit(to-from,V.right);
                    for(int i=-1;i<=1;i+=2){
                        V n=Turn(d)*i;
                        Facet(from-d*24+n*32,to+d*33-n*26,9*l,c,l);
                        SteelArc(to,t.width*(1.2f-l*.4f),Angle(d)+i*1.4f,-i*1.9f,16,c,l);
                    }
                }
            }else if(t.type==SealFx.Spark||t.type==SealFx.Trap||t.type==SealFx.Toll||t.type==SealFx.Crystal){
                float r=t.type==SealFx.Spark?28:88;
                Glow(to,r*1.1f,r*.94f,A(c,l*.31f));
                for(int k=0;k<8;k++){
                    V d=Dir(k*2.41f);
                    V tip=to+d*(r*(.78f+.4f*Hash(k+14))*u)-V.up*(r*Sin(u*PI)*.42f);
                    Line(tip,tip-d*16*l,1.85f,A(Ivory,l));
                    Gem(tip,2*l,4*l,A(c,l));
                }
            }
        }
        foreach(var e in mobs){
            int n=Marks(e);
            if(n==0)continue;
            V top=ScreenPos(e.p)-V.up*(EnemyHeight(e)+15);
            if(!OnScreenFire(top))continue;
            for(int k=0;k<n;k++){
                V p=top+V.right*((k-(n-1)*.5f)*9);
                Gem(p,5,7,Ink);Gem(p,3.6f,5.6f,c);
                if(n==MarkCap)Gem(p,2,3,Ivory);
            }
        }
    }
}
