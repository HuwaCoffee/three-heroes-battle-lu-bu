using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    void Fighter(V p,float s,bool campfire){
        float time=visual;
        int a=campfire?-1:attack;
        float h=campfire?1:face.x<0?-1:1;
        float stride=!campfire&&walking?Sin(step)*7:0;
        V x=V.right*(h*s),y=V.up*s;
        V root=p-y*(Abs(stride)*.37f);
        V body=root-y*27+x*(campfire?0:dash>0?13:a>=0?5:0);
        V head=body-y*(17+Sin(time*3)*.95f);
        Color cloth=Hex(0x214656),light=Hex(0x599594),scarf=Hex(0xf04e32);
        Color silk=!campfire&&bruise>0?Red:Ivory;
        Oval(p,27*s,9*s,A(Black,.66f));
        if(!campfire){
            Circle(p,26,2,A(inv>0?Ivory:Mint,.84f));
            Gem(p-y*76,5,5,Mint);
        }
        for(int i=-1;i<=1;i+=2){
            V foot=p+x*(i*(9+stride))-y*(i<0?Max(0,stride):Max(0,-stride));
            Line(body,foot-y*2,10*s,Black);Line(foot-y*10,foot-y*5,7*s,light);
            Line(foot-x*4,foot+x*6,5*s,Ink);
        }
        V back=body-y*9;
        for(int k=0;k<2;k++){
            V b=back;
            for(int i=1;i<=18;i++){
                float q=i/18f;
                V z=back-x*q*(k==1?57:83)+y*(Sin(q*7-time*5+k)*q*9+q*(k==1?17:-2));
                Quad(b-y*(5-3*q),b+y*(6-4*q),z+y*(6-5*q),z-y*(5-4*q),k==1?Hex(0xb52e29):scarf);
                if(k==0)Line(b-y*(5-3*q),z-y*(5-4*q),s,Gold);b=z;
            }
        }
        Quad(body-x*12-y*7,body+x*10-y*7,root+x*18-y*8,root-x*25-y*4,Black);
        Tri(body-x*12-y*8,body+x*8-y*6,root-x*22-y*7,cloth);
        Tri(body+x*7-y*8,root+x*15-y*10,root-x*9-y*6,light);
        Tri(body-x*6,body+x*10-y*6,root+x*9-y*8,silk);
        Line(root-x*13-y*19,root+x*12-y*18,5*s,Ink);
        Line(root-x*13-y*19,root+x*12-y*18,1.5f*s,Gold);
        Oval(head,13*s,14*s,Black,10);
        Tri(head+x*5-y*5,head+x*15-y*3,head+x*7+y*9,silk);
        Line(head+x*4,head+x*13-y*2,2*s,Mint);
        Line(body-x*12-y*8,body+x*10-y*6,6*s,scarf);
        V brim=head-y*5;
        Tri(brim-x*28,brim+x*26+y*2,brim-x*3-y*16,Black);
        Tri(brim-x*27-y*2,brim+x*25,brim-x*3-y*17,Hex(0xc39252));
        Tri(brim-x*13-y,brim+x*24,brim-x*3-y*17,Gold);
        Tri(brim+x*8-y,brim+x*24,brim-x*3-y*17,Ivory);
        Line(brim-x*28,brim+x*26+y*2,2.5f*s,Ink);
        Line(brim-x*28-y*3,brim+x*26-y,1.5f*s,Gold);
        Line(brim-x*18,brim-x*18+y*14,s,Gold);Gem(brim-x*18+y*14,2*s,4*s,Coral);
        V hub=p-y*25;
        V d=x*.93f+y*.31f;
        float len=62;
        if(a>=0){
            float frac=Clamp01((attackTime-starts[a])/sweeps[a]);
            float ang=ArcAt(a,frac);
            d=Proj(Dir(ang));len=Range(a);
            float fade=1-Clamp01((attackTime-starts[a]-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
            Color color=a==2?Gold:Mint;
            for(int i=0;i<22;i++){
                float q=i/22f,prev=frac-q*.71f;
                if(prev<=0)break;
                float begin=ArcAt(a,prev),end=ArcAt(a,Max(0,prev-.71f/22));
                Arc(hub,len,begin,end,len*.79f,A(color,(1-q)*.32f*fade),Y,2);
                Arc(hub,len,begin,end,(a>=2?20:12)*(1-q),A(color,(1-q)*fade),Y,2);
                Arc(hub,len-1,begin,end,5*(1-q),A(Ivory,fade),Y,2);
                Arc(hub,len*.77f,begin,end,2,A(Ivory,(1-q)*fade),Y,2);
            }
        }
        V perp=Turn(d);
        V hand=hub+d*19;
        if(!campfire&&a>=0&&attackTime>starts[a]+sweeps[a]){
            float t=Clamp01((attackTime-starts[a]-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
            len=Lerp(len,62,t*t);
        }
        Line(body,hand,8*s,cloth);Line(hub+d*9,hub+d*29,4*s,Black);
        Line(hand+perp*6+d*6,hand-perp*6+d*6,3*s,Gold);
        Tri(hub+d*26,hub+d*26+perp*6,hub+d*len,Blue);
        Line(hub+d*26,hub+d*len,2.4f*s,Ivory);
    }
    void EnemyArt(Enemy e){
        V p=ScreenPos(e.p);
        float s=e.boss?1.8f:e.type==2?1.15f:.94f;
        float side=e.dir.x<0?-1:1;
        V x=V.right*s*side,y=V.up*s;
        V b=p-y*(25+Sin(e.age*6)*2)+x*(e.charge>0?13:e.wind>0?-4:0);
        V head=b-y*12+x*3;
        Color armor=e.flash>0?Ivory:e.type==1?Hex(0x633759):e.type==4?Hex(0x602e5d):Hex(0x783942);
        Color rim=e.flash>0?Ivory:e.type==1?Hex(0xed80a4):Coral;
        Oval(p,23*s,9*s,A(Black,.66f));
        if(e.type==4){
            for(int k=0;k<5;k++){
                V u=Dir(PI*(1.1f+.20f*k)+.06f*Sin(visual*2+k));
                V q=head+u*(49+3*Sin(visual*3+k))*s;
                Line(head+u*32*s,q,1,Gold);
                Glow(q,25,29,A(Coral,.6f));
                Gem(q,8,15,Red);Gem(q,4,10,Ivory);
            }
        }
        if(e.boss){
            Arc(head,39*s,0,PI*2,2,A(Gold,.55f),1);
            for(int j=0;j<12;j++)Gem(head+Dir(j*PI/6+visual*.5f)*39*s,3,6,Gold);
        }
        for(int i=-1;i<=1;i+=2){
            Line(b,p+x*10*i,10*s,Black);
            Tri(b+x*(19*i)-y*8,b-x*9*i-y*11,p+x*24*i,Ink);
            Quad(b+x*(21*i)-y*11,b+x*8*i-y*8,p+x*7*i-y*7,p+x*21*i-y*9,armor);
            Tri(b+x*26*i-y*9,b+x*6*i-y*15,b+x*11*i+y*4,Black);
            Line(b+x*25*i-y*10,b+x*7*i-y*16,2*s,rim);
            if(e.type!=1)Tri(head+x*17*i-y*23,head+x*6*i,head+x*13*i-y*3,e.boss?Gold:rim);
        }
        Gem(b,15*s,17*s,Black);
        if(e.type==1)Gem(head,16*s,22*s,armor);
        else Oval(head,14*s,15*s,armor,8);
        Gem(head+y*3,12*s,12*s,Black);
        Line(head-x*7-y*2,head+x*4+y*2,3*s,Red);
        Line(head+x*4+y*2,head+x*10-y*3,3*s,Gold);
        Gem(head+y*9+x*3,4*s,6*s,rim);
        V grip=b+x*19+y*8;
        if(e.move==1&&e.wind>0||e.type==1){
            Glow(grip,21*s,21*s,Red);Gem(grip,6*s,10*s,Ivory);
        }else{
            V vec=e.wind>0?-y-x*.29f:e.rest>0?x+y*.32f:x*.89f-y*.54f;
            Line(grip-vec*9,grip+vec*26,4*s,Black);
            Tri(grip+vec*9-Turn(vec)*6,grip+vec*40,grip+vec*18+Turn(vec)*5,rim);
            Line(grip+vec*9-Turn(vec)*6,grip+vec*40,2*s,Gold);
        }
        if(!e.boss){
            Box(p.x-20,p.y+10,40,5,Black);
            Box(p.x-19,p.y+11,38*Clamp01(e.hp/e.max),3,Red);
        }
    }
}
