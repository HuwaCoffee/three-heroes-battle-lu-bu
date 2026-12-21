using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    Material _firePaint;
    static readonly Color FlameGold=Hex(0xffba4e),FlameCore=Hex(0xfff2ae),FlameOrange=Hex(0xff7026);
    void FireQuad(V p,float r,float seed,float alpha,float flash=0){
        alpha*=FriendlyAlpha(p,r);
        const float q=1.48f;
        float w=r*q,h=w*Y;
        GL.Color(new Color(Repeat(seed/(2*PI),1),.38f,Clamp01(flash),Clamp01(alpha)));
        UV(p+new V(-w,-h),-q,1+q);UV(p+new V(w,-h),q,1+q);UV(p+new V(w,h),q,1-q);
        UV(p+new V(-w,-h),-q,1+q);UV(p+new V(w,h),q,1-q);UV(p+new V(-w,h),-q,1-q);
    }
    void FireGround(){
        if(!Burning||onBridge)return;
        foreach(var s in _scars){
            float f=Clamp01(s.left/firePath.trailLife);
            V a=ScreenPos(s.a),b=ScreenPos(s.b),normal=Turn(Unit(b-a,V.right));
            if(b.x< -400||b.x>1680||b.y< -350||b.y>1070)continue;
            V midFire=(a+b)*.5f;
            Glow(midFire,73,48,A(FlameOrange,f*.49f),16);
            Line(a,b,34*f,A(FlameOrange,f*.17f));
            Line(a,b,14*f,A(FlameOrange,f*.67f));
            Line(a,b,5*f,A(FlameCore,f*.99f));
            for(int k=0;k<4;k++){
                float seed=Hash(k+FloorToInt(s.a.x+s.a.y));
                V pt=V.Lerp(a,b,seed)+normal*((Hash(k+4)-.5f)*44);
                pt.y-=49*(1-f)*seed;
                V wing=normal*(.8f+4*f);
                Tri(pt-wing,pt+wing,pt+new V(7*Sin(seed*9+_fireTime*16),-(12+seed*30)*f),A(k%2==0?FlameGold:FlameOrange,.75f*f));
            }
        }
        if(_rings.Count!=0&&_firePaint){
            GL.End();
            _firePaint.SetFloat("_FireClock",_fireTime);
            _firePaint.SetPass(0);GL.Begin(GL.TRIANGLES);
            foreach(var w in _rings){
                V p=ScreenPos(w.centre);
                if(!OnScreenFire(p))continue;
                float age=w.total-w.time,fade=Clamp01(w.time/.27f);
                float radius=w.radius*(.64f+.36f*Smooth(age/.13f))*(.78f+.22f*fade);
                FireQuad(p,radius,w.angle,fade*(w.spark?.71f:.96f),w.flash*5);
            }
            GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
        }
        foreach(var w in _rings){
            V p=ScreenPos(w.centre);
            if(!OnScreenFire(p))continue;
            float fade=Clamp01(w.time/.28f),age=w.total-w.time;
            float r=w.radius*(.64f+.36f*Smooth(age/.13f))*(.78f+.22f*fade);
            if(!_firePaint)Circle(p,r,4,A(FlameGold,fade));
            if(w.flash>0)Glow(p,1.4f*r,r,A(FlameOrange,w.flash*1.4f));
            if(w.orbit){
                V hand=ScreenPos(hero);
                Arc(hand,(w.centre-hero).magnitude,Angle(w.centre-hero)-.64f,Angle(w.centre-hero),2,A(FlameGold,fade*.42f),Y,13);
            }
            for(int j=0;j<(w.Main?3:2);j++){
                float a=age*(w.Moving?10:5.7f)+w.angle+j*PI*2/3;
                V end=p+Proj(Dir(a))*r*.91f;
                Glow(end,21,18,A(FlameGold,.57f*fade),13);Gem(end,2.3f,4,A(FlameCore,.93f*fade));
                Arc(p,r*.94f,a-.47f,a,2.4f,A(FlameCore,.82f*fade),Y,9);
                Arc(p,r*1.14f,a-.89f,a-.71f,1.5f,A(FlameGold,.74f*fade),Y,5);
            }
            for(int j=0;j<(w.Main?22:9);j++){
                float u=Repeat(age*(1.25f+Hash(74+j)*.84f)+Hash(j-64),1);
                float a=w.angle+Hash(53+j)*PI*2+u*.66f+age*2;
                V d=Proj(Dir(a));
                V q=p+d*(r*(.86f+.32f*u))-V.up*u*(17+57*Hash(87+j));
                float v=fade*Sin(u*PI);
                Line(q,q+new V(d.x*4,-2-6*Hash(96+j)),1.1f+v,A(j%2==0?FlameGold:FlameCore,v*.94f));
            }
        }
        foreach(var c in _echoFire){
            float u=1-c.left/c.total;
            V a=ScreenPos(c.from),b=ScreenPos(c.to);
            if(!c.sun){Circle(a,c.radius*(1-u*.69f),2.5f,FlameCore);continue;}
            V prev=a;
            for(int k=1;k<=12;k++){
                float v=u*k/12;
                V q=V.Lerp(a,b,Smooth(v))-V.up*(Sin(v*PI)*109);
                Line(prev,q,k*.9f,A(FlameOrange,k/15f));
                Line(prev,q,k*.27f,A(FlameCore,k/12f));prev=q;
            }
            Glow(prev,56,50,A(FlameGold,.84f));Gem(prev,7,10,FlameCore);
        }
        foreach(var f in fx)if(f.kind==15){
            float l=f.life/f.total,r=f.size*(1-l*l);
            V p=ScreenPos(f.p);
            Glow(p,r*1.34f,r,A(FlameGold,.46f*l));
            Circle(p,r,8*l,A(FlameGold,.86f*l));Circle(p,r*.82f,3*l,A(Ivory,l));
            for(int k=0;k<16;k++){
                V d=Dir(PI*k/8+.33f);
                V a=p+Proj(d)*r;
                Tri(a,a-Proj(d)*35*l,a+Proj(Turn(d)*5*l+d*(21+40*Hash(k)))*l,A(k%2==0?FlameOrange:FlameCore,l));
            }
        }
        if(BackReady){
            V to=ScreenPos(_recall),from=ScreenPos(hero);
            float fraction=Clamp01(_backWindow/firePath.window);
            V d=Unit(to-from,V.right);
            for(int i=1;i<=4;i++){
                V p=V.Lerp(from,to,Repeat(i*.21f+_fireTime*2,1));
                Line(p,p-8*d,2,A(FlameCore,.74f));
            }
            Glow(to,48,32,A(FlameGold,.59f));
            Circle(to,37,2,A(FlameGold,.65f));
            Arc(to,38,-PI*.5f,-PI*.5f+PI*2*fraction,4,FlameCore);
            Arrow(to,d,FlameCore,12);
        }
    }
    static bool OnScreenFire(V p)=>p.x>=-330&&p.x<=1610&&p.y>=-275&&p.y<=1050;
}
