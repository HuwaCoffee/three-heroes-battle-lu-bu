using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    V _forgeRainStart,_forgeRainEnd,_forgeSlideDir;
    float _forgeDrawAt,_forgeSlideLeft;
    int ForgeFanCount=>Ft(1,"RE1A")?10:RainCount;
    void ForgeArrowReset(){
        _forgeAssist=null;_forgeSlideLeft=0;_forgeDrawAt=0;
        _forgeRainStart=_forgeRainEnd=V.zero;
    }
    bool ForgePin=>Ft(0,"RQ3A")&&timer+.0001f>=_forgeDrawAt+.3f;
    V ForgePinPoint(){
        V aim=bowManual?(loose?releaseAim:mouseWorld):
            (Live(_forgeAssist)?_forgeAssist:Nearest(h.p))?.p??(h.p+h.d*BowRange(1));
        return ClampArena(h.p+V.ClampMagnitude(aim-h.p,BowRange(1)));
    }
    float ForgeArrowArc(float fraction)=>Ft(0,"RQ2A")&&fraction>=.999f?6:15;
    V ForgeArrowSide(int side,float fraction){
        float angle=ForgeArrowArc(fraction);
        float shift=V.Dot(walk,Turn(h.d,90));
        if(Ft(0,"RQ2B")&&Abs(shift)>.3f)angle=side*shift>0?angle+12:0;
        return Turn(h.d,side*angle);
    }
    V ForgeFan(int i){
        int count=ForgeFanCount;
        float fan=RainArc*ForgeRadius(1);
        if(Ft(1,"RE1"))fan*=.75f;
        if(Ft(1,"RE1B"))fan*=1+InverseLerp(3,count-1,i);
        if(Ft(1,"RE2"))fan*=.22f;
        V axis=h.d;
        if(Ft(1,"RE1A")){
            if(i<6)axis=_forgeRainStart;
            else if(h.fired)axis=_forgeRainEnd;
            if(axis.sqrMagnitude<.01f)axis=h.d;
        }
        V facing=Turn(axis,fan*(.5f-i/(count-1f)));
        if(Ft(1,"RE2B")&&i>=6&&_rainVolley!=null){
            if(Live(_rainVolley.forgeFirst)){
                V target=_rainVolley.forgeFirst.p-h.p;
                if(target.sqrMagnitude>.01f)_rainVolley.forgeCorrection=Clamp(V.SignedAngle(facing,target,Y),-6,6);
            }
            facing=Turn(facing,_rainVolley.forgeCorrection);
        }
        return facing;
    }
    void ForgeBowFire(float fraction){
        var v=new Volley{draw=fraction};
        if(_forgeAssist!=null){
            if(Live(_forgeAssist)&&Dist(h.p,_forgeAssist.p)<=BowRange(fraction)&&(!bowManual||Dist(releaseAim,_forgeRollAim)<.5f))
                Face(true,_forgeAssist.p);
        }
        bool full=fraction>=.999f;
        bool blast=full&&Ft(0,"RQ3"),pin=blast&&ForgePin,back=full&&Ft(0,"RQ1A");
        float reach=BowRange(fraction)*(back?.65f:1);
        if(pin){
            var point=ForgePinPoint();reach=Clamp(Dist(h.p,point),.2f,reach);
            Face(true,point);
        }
        _forgeAssist=null;
        float power=blast?P("R03",2):Lerp(TapPower,basicForm.power,fraction);
        if(Ft(0,"RQ2"))power*=.70f;
        if(back)power*=.65f;
        void Emit(V dir){
            shots.Add(new Bolt{volley=v,origin=h.p,p=h.p,d=dir,left=reach,speed=basicForm.speed,
                factor=power,forgePoint=pin,forgeBlast=blast,forgeReturn=back});
        }
        if(Ft(0,"U03")){Emit(Turn(h.d,-6));Emit(Turn(h.d,6));}
        else{
            if(Ft(0,"RQ2")){Emit(ForgeArrowSide(-1,fraction));Emit(ForgeArrowSide(1,fraction));}
            Emit(h.d);
        }
        Play("Arrow",Lerp(.5f,.74f,fraction),Lerp(1.14f,.93f,fraction));
    }
    void ForgeArrowHit(Bolt b,Unit e){
        var v=b.volley;
        if(!Live(e))return;
        if(b.forgeShard){
            if(!v.counts.ContainsKey(e)){v.counts[e]=1;Extra(e,35*ForgeDamage(0));}
            return;
        }
        v.counts.TryGetValue(e,out int prior);
        float power=b.factor;
        if(b.forgeBack){
            if(v.forgeBack.Add(e))Echo(e,Power(power,0,ForgeDamage(0)));
            return;
        }
        if(v.rain){
            if(prior>=(Ft(1,"RE2")?5:1))return;
            if(prior>0)power*=.25f;
            else if(Ft(1,"RE2A"))power*=1.35f;
            if(v.forgeFirst==null||_rainIndex<=6&&!Live(v.forgeFirst))v.forgeFirst=e;
        }else{
            if(prior>=(Ft(0,"RQ2")?3:1))return;
            if(prior>0)power*=.5f;
            if(Ft(0,"RQ1B")&&b.forgePierced>0)power*=1.15f;
        }
        v.counts[e]=prior+1;
        Direct(e,v.rain?1:0,power,v.rain?special.proc:basicForm.proc,first:!v.connected,volley:v);
        Connect(v);
    }
    void ForgeDetonate(Bolt b,V p){
        float radius=P("R03",1)*ForgeRadius(0)*(Ft(0,"RQ3B")?.8f:1);
        Bright(p,fire,1.25f);Ring(p,radius,fire,.30f);Spray(p+Y*.6f,gold,20,5);
        PlayFrom("ArrowBlast",p,.72f,.98f);
        foreach(var e in Nearby(p,radius))ForgeArrowHit(b,e);
        if(!Ft(0,"RQ3B"))return;
        for(int k=-1;k<=1;k++)shots.Add(new Bolt{volley=b.volley,origin=p,p=p,d=Turn(b.d,19*k),left=4.6f,
            speed=basicForm.speed,factor=35,forgeShard=true});
    }
    bool ForgeArrowStep(Bolt b,float dt){
        float step=Min(b.left,dt*b.speed);
        V origin=b.p,end=b.p+b.d*step;
        b.p=ClampArena(end);b.left-=step;
        float length=Dist(origin,b.p);
        bool done=b.left<.0001f||Dist(end,b.p)>.0001f;
        bool piercing=b.volley.rain?Ft(1,"RE1"):Ft(0,"RQ1");
        // Resolve contacts in sweep order, including simultaneous overlaps. A wider
        // penetrator can pick up a new target on the same segment after the first hit.
        while(!b.forgePoint){
            Unit nearest=null;float atMin=float.MaxValue;
            foreach(var enemy in mob){
                if(!Live(enemy)||b.touched.Contains(enemy)||b.forgeShard&&b.volley.counts.ContainsKey(enemy))continue;
                V offset=enemy.p-origin;
                float t=V.Dot(offset,b.d);
                float r=(!b.volley.rain&&!b.forgeBack&&b.forgePierced>0&&Ft(0,"RQ1B")?.384f:.24f)+.39f*enemy.size;
                if(t<0&&offset.sqrMagnitude>r*r||(offset-b.d*Clamp(t,0,length)).sqrMagnitude>r*r)continue;
                float at=Max(0,t-Sqrt(Max(0,r*r-(offset-b.d*t).sqrMagnitude)));
                if(at<atMin){nearest=enemy;atMin=at;}
            }
            if(nearest==null)break;
            b.touched.Add(nearest);
            if(b.forgeBlast){
                FadeArrow(b,Max(0,length-atMin),true);
                ForgeDetonate(b,nearest.p);return true;
            }
            ForgeArrowHit(b,nearest);b.forgePierced++;
            if(!piercing||b.volley.rain&&b.forgePierced>=3){
                FadeArrow(b,Max(0,length-atMin),true);return true;
            }
        }
        if(!done)return false;
        if(b.forgeReturn&&!b.forgeBack){
            b.forgeBack=true;b.left=Dist(b.p,b.origin);
            b.d=-b.d;b.origin=b.p;b.touched.Clear();b.forgePierced=0;
            Ring(b.p,.42f,jade,.13f);return false;
        }
        FadeArrow(b,0,b.forgeBlast);
        if(b.forgeBlast)ForgeDetonate(b,b.p);
        return true;
    }
    void ForgeBowSlide(float dt){
        if(_forgeSlideLeft<=0)return;
        float d=Min(_forgeSlideLeft,dt*11);
        h.p=ClampArena(h.p+_forgeSlideDir*d);_forgeSlideLeft-=d;
    }
}
