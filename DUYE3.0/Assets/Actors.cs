using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    void Fighter(V p){
        int a=attack;
        float h=face.x<0?-1:1;
        float stride=walking?Sin(step):0;
        V x=V.right*h,y=V.up;
        V root=p-y*(Abs(stride)*5+Sin(visual*3)*1.25f)+x*(dash>0?11:a>=0?4:0);
        Oval(p,32,10,A(Black,.78f));
        Circle(p,30,1.6f,A(inv>0?Ivory:Gold,.84f));
        Glow(root-y*52,55,72,A(Gold,.17f));
        SpriteAt(retinue,root-x*9+y*3,new Rect(6,1,541,607),1220,1289,108,h,bruise>0?Coral:Color.white);
        // Small sparks and a swaying, broken oath chain mark the player in a crowd.
        V anchor=root-x*13-y*45;
        for(int i=0;i<7;i++){
            V link=anchor+new V(h*(-2+Sin(i*.6f+visual*5)*1.4f),3.2f);
            Line(anchor,link,1,Gold);anchor=link;
        }
        Gem(anchor,2,4,Gold);
        Gem(root-y*120,5,7,Gold);Gem(root-y*120,3,4,Ink);
        V hub=root-y*44+x*4;
        V d=x*.89f+y*.43f;
        float len=73;
        if(a>=0){
            float frac=Clamp01((attackTime-starts[a])/sweeps[a]);
            float ang=ArcAt(a,frac);
            d=Proj(Dir(ang));len=Range(a);
            float fade=1-Clamp01((attackTime-starts[a]-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
            Color color=a==2?Gold:Ivory;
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
        if(a>=0&&attackTime>starts[a]+sweeps[a]){
            float t=Clamp01((attackTime-starts[a]-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
            len=Lerp(len,62,t*t);
        }
        Line(hub,hand,9,Deep);Line(hub-y*2,hand-y*2,3,Steel);Line(hub+d*9,hub+d*29,4,Black);
        Line(hand+perp*6+d*6,hand-perp*6+d*6,3,Gold);
        Tri(hub+d*26,hub+d*26+perp*6,hub+d*len,Blue);
        Line(hub+d*26,hub+d*len,2.4f,Ivory);
    }
    void EnemyArt(Enemy e){
        V p=ScreenPos(e.p);
        if(p.x< -150||p.x>1430||p.y< -50||p.y>980)return;
        float side=e.dir.x<0?-1:1;
        float h=e.boss?(e.type==5?204:168):e.captain?130:e.type==2?103:87;
        float bob=e.wind>0?3:e.rest>0?0:Abs(Sin(e.age*7))*4;
        V at=p+new V(side*(e.charge>0?13:e.wind>0?-6:0),-bob+2);
        Oval(p,h*.31f,h*.086f,A(Black,.78f));
        if(e.boss||e.captain){
            Glow(p-V.up*h*.52f,h*.72f,h*.89f,A(e.type==4?Blue:Coral,.21f));
            Arc(at-V.up*h*.75f,h*.32f,0,PI*2,1.2f,A(Gold,.8f),1,48);
        }
        Color tone=e.flash>0?new Color(1,0,1,1):Color.white;
        if(e.boss){
            Rect r=e.type switch{3=>new Rect(2,1,480,884),4=>new Rect(540,1,596,874),_=>new Rect(1144,1,628,883)};
            SpriteAt(lords,at-V.right*side*h*.054f,r,1774,887,h,side,tone);
        }else{
            Rect r=e.type switch{0=>new Rect(651,2,543,606),1=>new Rect(0,616,552,672),_=>new Rect(633,615,572,673)};
            SpriteAt(retinue,at,r,1220,1289,h,side,tone);
            float w=e.captain?75:42;
            Box(p.x-w/2-1,p.y+9,w+2,5,Black);
            Box(p.x-w/2,p.y+10,w*Clamp01(e.hp/e.max),3,e.captain?Gold:Red);
        }
        if(e.wind>0)Glow(at-V.up*(h*.57f),h*.24f,h*.28f,A(Red,1-e.wind/e.total));
    }
}
