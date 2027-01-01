using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    static readonly Color DawnBloodCore=Ink(0xffb298),DawnSea=Ink(0x28b4cc);
    float WaveHeight(float wing){
        // The blade is cosmetic: do not move its collision path. Keep both
        // outer tips above the floor even with four top-tier quantity stones.
        float rows=Max(1,Ceil(Gem(0,'n')*.5f));
        float step=Min(Art("q14")?.76f:.16f,.66f/rows);
        return .94f+_lift+wing*step;
    }
    void DawnDrawWave(Bolt b){
        // Every crescent is attached to one real swept collider, including the return journey.
        V d=b.d,side=V.Cross(Y,d);
        bool red=Art("q11");float span=.96f*SizeD(0);
        V center=b.p+Y*WaveHeight(b.wing);
        var edge=red?Ink(0xff162f):b.back?DawnGold:DawnBlue;
        var core=red?DawnBloodCore:creamDawn;
        float density=Art("q14")?Max(0,Gem(0,'n')-2):0;
        float light=1/(1+.21f*density);
        float breadth=1/(1+.106f*density);
        const int parts=18;
        V Point(float k)=>center+side*(k*span)-d*(k*k*.84f*span)+Y*(.23f*k+.13f*(1-k*k));
        V before=Point(-1);
        for(int i=1;i<=parts;i++){
            float v=i*2f/parts-1;
            V tip=Point(v);
            float amp=1-Abs(v-.5f/parts);
            float tail=.22f+amp*(b.back?1.58f:1.22f);
            glow.Quad(before,tip,tip-d*tail,before-d*tail,A(edge,.67f*amp*light),A(edge,0));
            dark.Quad(before-d*.015f,tip-d*.015f,tip-d*.29f,before-d*.29f,A(red?Ink(0x780f1f):Ink(0x105677),.55f*amp),A(edge,0));
            glow.Beam(before,tip,(.082f+amp*.17f)*breadth,A(edge,.91f*light));
            glow.Beam(before+d*.061f,tip+d*.061f,(.019f+amp*.035f)*breadth,A(core,.86f*Max(.68f,light)));
            if(b.back)glow.Beam(before-d*.21f,tip-d*.21f,.032f,A(edge,.73f));
            before=tip;
        }
        for(int i=-1;i<=1;i+=2){
            V wind=Point(i*.71f);
            glow.Beam(wind,wind-d*(.67f+.39f*Sin(timer*22+i))-.14f*Y,.071f,A(edge,.7f),0);
            if(Art("q12"))glow.Beam(center+d*.67f,center+side*.44f*i+d*.09f,.082f,A(core,.84f),0);
        }
        glow.Disc(center,.85f,A(edge,.44f*light));
        if(red)for(int k=0;k<6;k++){
            float a=Repeat(timer*3.44f+.28f*k,1);
            V drop=Point(Sin(k*3.99f)*.77f)-d*a*1.36f-Y*a*a*.6f;
            glow.Beam(drop,drop-d*.12f,.059f,A(DawnRed,1-a));
        }
    }
    void DawnDrawBlood(Unit e){
        if(Market==null||e.dawnWound<=Market.elapsed||!Live(e))return;
        float opacity=Clamp01((e.dawnWound-Market.elapsed)*3.2f);
        V at=e.p-Z*.47f*e.size+Y*(1.35f*e.size+.12f*Sin(clock*5));
        for(int i=0;i<3;i++){
            V p=at+X*(i-1)*.119f-Y*Abs(i-1)*.05f;
            glow.Beam(p-X*.11f-Y*.21f,p+X*.165f+Y*.25f,.082f,A(DawnRed,.98f*opacity),.36f);
            float q=Repeat(clock*1.6f+i*.42f,1);
            V drip=p-Y*(.19f+q*q*.72f);
            glow.Beam(drip,drip-Y*.14f,.066f,A(DawnRed,opacity*(1-q)),.31f);
        }
        glow.Halo(e.p+Y*.12f,.59f*e.size,.052f,A(DawnRed,.85f*opacity),clock*3.3f,PI*1.38f,26);
    }
    void DawnTrace(V a,V b,float w,Color c){
        glow.Beam(a,b,w,A(c,.88f));glow.Beam(a+Y*.031f,b+Y*.031f,w*.24f,A(creamDawn,.78f));
    }
    void DawnRune(V p,float r,Color c,float opacity,int points){
        glow.Disc(p,r*1.09f,A(c,.093f*opacity),true);
        glow.Halo(p,r,.055f,A(c,.79f*opacity),0,2*PI,72);
        glow.Halo(p,r-.16f,.024f,A(creamDawn,.67f*opacity),0,2*PI,62);
        for(int j=0;j<points;j++){
            float a=j*(2*PI/points)+timer*.32f;
            var d=Dir(a);
            V tip=p+d*r;
            glow.Halo(p,r-.39f,.037f,A(c,.6f*opacity),a-.51f/points*4,4f/points,16);
            glow.Beam(tip-d*.36f,tip+d*.15f,.12f,A(c,.72f*opacity),.03f);
            glow.Disc(tip,.42f,A(c,.68f*opacity));
        }
    }
    // Eight open, faceted plates leave the silhouette visible at the normal
    // expedition camera distance. The short upper arc counts down the last second.
    void DawnDrawWard(V center,float left){
        float fade=Clamp01(left*4),radius=1.13f+.04f*Sin(timer*5);
        float angle=timer*.72f,step=PI*.25f;
        Color rim=A(ice,.86f*fade),side=A(DawnBlue,.65f*fade);
        Color glass=A(DawnSea,.18f*fade);
        for(int i=0;i<8;i++){
            float a=angle+i*step;
            V d=Dir(a),l=Dir(a-.343f)*radius,r=Dir(a+.343f)*radius;
            V bl=center+l*.91f+Y*.56f,br=center+r*.91f+Y*.56f;
            V tl=center+l+Y*1.48f,tr=center+r+Y*1.48f;
            V top=center+d*radius*1.08f+Y*1.76f;
            V bottom=center+d*radius*.86f+Y*.24f;
            glow.Quad(bl,tl,top,bottom,A(ice,.074f*fade),glass);
            glow.Quad(bottom,top,tr,br,glass,A(DawnSea,.046f*fade));
            glow.Beam(tl,top,.075f,rim);
            glow.Beam(top,tr,.075f,rim);
            glow.Beam(tl,bl,.042f,side,.41f);
            glow.Beam(bl,bottom,.049f,side);
            glow.Beam(bottom,br,.049f,side);
            if((i&1)==0){
                var crest=V.Lerp(top,bottom,.47f);
                glow.Beam(crest-Y*.21f,crest+Y*.21f,.071f,rim);
                glow.Beam(crest+(tl-tr)*.24f,crest+(tr-tl)*.24f,.058f,rim);
                glow.Disc(top,.33f,A(ice,.69f*fade));
            }
        }
        glow.Halo(center+Y*.09f,radius,.061f,A(ice,.91f*fade),angle,PI*2*Clamp01(left),44);
    }
    void DawnDrawCombat(){
        if(Gear==null||h.hp<=0)return;
        var s=_dawn;
        V baseAt=h.p+Y*(_lift+.139f);
        if(s.ward>0)DawnDrawWard(baseAt,s.wardLeft);
        if(s.focus>0){
            for(int j=-1;j<=1;j+=2){
                V point=baseAt+Y*1.42f+j*X*.46f;
                for(int t=0;t<3;t++)glow.Beam(point-Y*t*.12f,point+j*X*(.73f-t*.16f)+Y*(.38f-.11f*t),.095f,A(ice,.87f),0);
            }
        }
        if(s.frost>0){
            var alpha=Clamp01(s.frost*3);
            DawnRune(s.frostA+Y*.079f,2*SizeD(3),ice,alpha,6);
            if(Art("bd21"))DawnRune(s.frostB+Y*.079f,2*SizeD(3),ice,alpha,6);
        }
        if(s.repeat>0)DawnRune(s.epicenter+Y*.099f,6*SizeD(2),gold,Clamp01(s.repeat*2),8);
        if(role!=0)return;
        if(Art("q3")){
            float k=Clamp01(s.stride/DawnStride);
            glow.Halo(baseAt,.77f,.042f,A(k>=.999f?DawnBlue:gold,.91f),timer*.62f,PI*2*k,36);
            if(k>=.999f)glow.Disc(h.rig.tip,.43f+.064f*Sin(timer*10),A(ice,.77f));
        }
        if(Art("q2")&&h.act==1&&strikeIndex==0&&!s.Casting){
            float r=4.5f*SizeD(0);
            SwordSector(baseAt,h.d,r,PI*2/3,.042f,A(gold,.79f));
            if(Art("q23"))glow.Halo(baseAt,r*2/3,.03f,A(gold,.66f),Atan2(h.d.x,h.d.z)-PI/3,2*PI/3,31);
        }
        if(s.cast==1){
            float arc=Art("e22")?PI:2*PI/3;
            float a=Atan2(h.d.x,h.d.z)-arc*.5f;
            Color tint=Art("e21")&&s.castAge<=.2f?gold:ice;
            for(int i=0;i<20;i++){
                V p=baseAt+Dir(a+arc*i/20)*1.39f,q=baseAt+Dir(a+arc*(i+1)/20)*1.39f;
                glow.Quad(p,q,q+Y*1.53f,p+Y*1.53f,A(tint,.13f),A(tint,.015f));
                glow.Beam(p+Y*.74f,q+Y*.74f,.071f,A(tint,.82f));
            }
            glow.Halo(baseAt,1.42f,.086f,tint,a,arc*(1-Clamp01(s.castAge/Max(.01f,s.castMax))));
        }
        if(s.mark>0){
            var reach=SizeD(1);V at=s.markAt+Y*.14f,along=s.markDir*3*reach,across=V.Cross(Y,s.markDir)*.92f*reach;
            glow.Quad(at-along-across,at+along-across,at+along+across,at-along+across,A(DawnBlue,.14f),A(DawnBlue,.065f));
            for(int j=-1;j<=1;j+=2){
                V line=at+across*j;
                glow.Beam(line-along,line+along,.04f,A(DawnBlue,.75f));
                glow.Beam(at+along*j-across,at+along*j+across,.059f,ice);
            }
            DawnTrace(at-along,at+along,.095f,DawnBlue);
            for(int i=0;i<13;i++){
                var p=at+along*(i/6f-1);
                glow.Beam(p,p+Y*(.24f+.16f*Sin(i*1.31f+timer*6))-.085f*s.markDir,.088f,DawnBlue,.03f);
            }
            if(Art("e34"))for(int j=0;j<s.block;j++)glow.Disc(at+s.markDir*(j-1)*.27f+Y*.71f,.18f,creamDawn);
        }
        if(s.cast==2||s.fissure>0){
            V start=(s.cast==2?h.p:s.crack)+Y*.16f,d=s.cast==2?h.d:s.crackDir;
            V end=DawnReach(DawnFlat(start),DawnFlat(start)+d*16*ReachD(2))+Y*.16f;
            V radius=V.Cross(Y,d)*1.5f*SizeD(2);float k=s.cast==2?Clamp01(s.castAge/Max(.01f,s.castMax)):1-s.fissure/.8f;
            var tint=s.cast==2?ice:gold;
            glow.Quad(start-radius,start+radius,end+radius,end-radius,A(tint,.095f),A(tint,.034f));
            for(int j=-1;j<=1;j+=2){
                glow.Beam(start+radius*j,end+radius*j,.05f,A(tint,.84f));
                if(Art("r21"))glow.Beam(start+radius*j/3,end+radius*j/3,.027f,A(gold,.89f));
            }
            DawnTrace(start,V.Lerp(start,end,k),.12f,tint);glow.Disc(h.rig.tip,.52f+.85f*k,A(tint,.63f));
        }
        if(s.field>0){
            V at=s.fieldAt+Y*.097f;float r=5*SizeD(2);
            DawnRune(at,r,DawnBlue,Clamp01(s.field*3),8);
            for(int i=0;i<8;i++){
                V p=at+Dir(i*PI/4)*r,d=V.Cross(Y,Dir(i*PI/4))*.2f;
                DawnTrace(p,p+Y*1.21f,.112f,DawnBlue);
                glow.Beam(p-d+Y,p+d+Y,.062f,gold);
                glow.Beam(p+Y,p+Y*1.47f,.095f,gold,.47f);
                if(Art("r33"))glow.Quad(p,at+Dir((i+1)*PI/4)*r,at+Dir((i+1)*PI/4)*r+Y*1.17f,p+Y*1.17f,A(ice,.065f),A(ice,.012f));
            }
        }
        if(s.returnAt>0){
            V at=s.dashStart+Y*.109f;
            DawnRune(at,Art("d21")?2:.81f,DawnGold,Clamp01(s.returnAt*3),4);
            glow.Beam(at,at+Y+X*.28f,.112f,gold);
            glow.Beam(at+Y*.9f,at+Y*.89f+X*.52f,.079f,ivory);
            for(int j=1;j<=5;j++){
                V p=V.Lerp(at,baseAt,j/6f);
                glow.Beam(p,p+(at-baseAt)*.06f,.041f,A(DawnGold,.67f),0);
            }
        }
    }
}

public partial class Ash
{
    // Use the actual per-target expiry replicated by the host. World effects can
    // disappear behind a large rig. The three cuts remain readable at the bar.
    void DawnWoundBar(Unit e,float x,float y,bool bossBar=false){
        float left=e.dawnWound-Market.elapsed;
        if(!(left>0))return;
        var tint=Color.Lerp(DawnRed,Ink(0xffc2bb),.26f+.09f*Sin(clock*11));
        float r=bossBar?15:11;
        var mid=new UnityEngine.Vector2(x,y);
        WBegin();WStar(mid,r+3,r+3,A(DawnPanelDeep,.93f));
        WArc(mid,r,2.7f,A(wBlack,.82f),0,2*PI,20);
        WArc(mid,r,2.25f,DawnRed,-PI*.5f,2*PI*Clamp01(left/3f),22);
        for(int j=-1;j<=1;j++){
            var slash=mid+new UnityEngine.Vector2(.34f*r*j,0);
            var across=new UnityEngine.Vector2(.17f,-.43f)*r*(j==0?1.19f:.82f);
            WEdge(slash-across,slash+across,bossBar?2.65f:1.94f,tint);
        }
        GL.End();
        if(bossBar)WOneLine("撕裂 "+left.ToString("0.0")+" 秒",x+20,y-15,117,30,16,tint,1,true);
    }
}
