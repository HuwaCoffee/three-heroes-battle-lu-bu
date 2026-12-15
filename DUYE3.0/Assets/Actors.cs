using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    Texture2D strideAtlas,swings,movesAtlas,guards,regentMoves,nemesis;
    float gait,cast,recoil,ghostTimer;
    int heading=1;
    void LoadPoses(){
        strideAtlas=Resources.Load<Texture2D>("Stride");
        swings=Resources.Load<Texture2D>("Melee");
        movesAtlas=Resources.Load<Texture2D>("Motion");
        guards=Resources.Load<Texture2D>("GuardAction");
        regentMoves=Resources.Load<Texture2D>("RegentAction");
        nemesis=Resources.Load<Texture2D>("Nemesis");
    }

    // Each frame has a ground pivot and a fixed scale. The torso, stride, cape and
    // silhouette come from successive drawings, never from stretching the previous pose.
    readonly struct Pose {
        public readonly Rect frame;
        public readonly V feet,grip;
        public Pose(int x,int y,int w,int h,int footX,int footY,int handX=0,int handY=0){
            frame=new Rect(x,y,w,h);feet=new V(footX,footY);grip=new V(handX,handY);
        }
    }
    static readonly Pose[] runFrames={
        new(2,2,443,431,246,424,381,137),new(449,2,428,431,708,424,839,149),
        new(897,1,410,432,1160,424,1245,187),new(1335,2,429,429,1596,423,1711,151),
        new(2,447,453,428,244,864,376,589),new(459,447,416,428,704,864,819,595),
        new(896,447,419,428,1161,864,1267,606),new(1334,447,432,428,1599,864,1725,587)};
    static readonly Pose[] attacks={
        new(4,1,330,356,217,352,122,69),new(369,1,326,355,572,352,610,107),
        new(732,4,351,352,922,351,1059,117),new(1089,2,338,353,1294,351,1370,156),
        new(5,365,331,347,209,705,110,595),new(372,363,323,349,560,705,650,481),
        new(733,363,342,347,926,705,1041,400),new(1092,363,340,347,1290,705,1350,473),
        new(5,717,337,365,200,1077,168,743),new(361,715,347,367,550,1077,543,740),
        new(712,716,352,365,918,1077,1009,929),new(1078,718,361,363,1298,1077,1400,991)};
    static readonly Pose[] motions={
        new(2,18,364,366,168,368),new(412,5,381,370,621,366),new(811,17,441,363,1046,359),
        new(11,407,346,395,237,789),new(422,403,354,395,632,789),new(810,395,407,406,1067,789),
        new(6,812,351,414,184,1208),new(379,809,432,420,577,1208),new(824,820,395,408,1066,1208)};
    static readonly Pose[] guardsAtlas={
        new(64,2,257,338,199,332),new(403,2,273,338,539,332),new(742,2,263,337,877,332),new(1053,2,390,338,1200,332),
        new(65,346,263,334,196,670),new(402,345,274,335,536,670),new(741,343,262,338,875,670),new(1044,343,399,337,1207,670),
        new(24,683,302,401,195,1073),new(388,685,301,399,534,1073),new(702,685,299,399,865,1073),new(1006,687,435,395,1195,1073)};
    static readonly Pose[] bosses={
        new(2,1,376,369,222,366),new(414,1,456,367,594,366),new(878,4,368,363,1074,366),
        new(7,374,350,409,206,770),new(362,386,504,400,613,770),new(872,391,379,402,1084,770),
        new(1,788,363,460,206,1222),new(376,787,540,461,643,1222),new(920,816,331,427,1108,1222)};
    static readonly Pose[] rivals={
        new(3,1,389,431,247,430),new(426,1,441,428,662,429),
        new(881,5,503,428,1102,430),new(1392,4,377,429,1582,429),
        new(20,437,362,445,225,865),new(422,433,413,449,640,865),
        new(841,446,515,436,1090,865),new(1361,463,401,419,1577,865)};
    V DrawPose(Texture2D tex,Pose pose,V p,float pixels,float h,Color color){
        V axis=new V(pixels*h,pixels);
        Rect r=pose.frame;
        Picture(tex,p+(r.position-pose.feet)*axis,r.width*axis.x,r.height*axis.y,
            new Rect(r.x/tex.width,r.y/tex.height,r.width/tex.width,r.height/tex.height),color);
        return p+(pose.grip-pose.feet)*axis;
    }
    static int PhaseFrame(float phase,int count)=>Clamp((int)(phase*count),0,count-1);
    int AttackFrame(int a){
        float u=(attackTime-starts[a])/sweeps[a];
        int k=u<-.37f?0:u<.20f?1:u<.88f?2:3;
        if(a==3)return k==0?4:k==1?5:k==2?2:3;
        return a*4+k;
    }
    void Fighter(V p){
        int a=attack;
        int h=heading;
        V x=V.right*h,y=V.up;
        V root=p-y*1.2f*Sin(runTime*3);
        Oval(p,33,10,A(Black,.78f));
        Circle(p,30,1.35f,A(inv>0?Ivory:Gold,.56f));
        Glow(root-y*52,55,72,A(Gold,.17f));
        if(cast>0&&(a>=0||dash>0)){
            int echoFrame=3+PhaseFrame(1-cast/.255f,3);
            DrawPose(movesAtlas,motions[echoFrame],root-y*(16*(1-cast/.255f)),.356f,h,A(Gold,.43f*Clamp01(cast*8)));
        }
        V grip;
        if(dash>0){
            DrawPose(movesAtlas,motions[PhaseFrame(1-dash/.156f,3)],root,.30f,h,Color.white);
            return;
        }
        if(a>=0){
            int n=AttackFrame(a);
            float thrust=Sin(PI*Clamp01(attackTime/ends[a]));
            root+=x*(thrust*(a>=2?10:5));
            grip=DrawPose(swings,attacks[n],root,.313f,h,Color.white);
        }else if(cast>0||recoil>0){
            int n=cast>0?3+PhaseFrame(1-cast/.255f,3):6+PhaseFrame(1-recoil/.18f,3);
            DrawPose(movesAtlas,motions[n],root,.299f,h,cast>0?Ivory:Color.white);
            return;
        }else if(walking){
            int i=((int)gait)%8;
            grip=DrawPose(strideAtlas,runFrames[i],root-y*(2+Sin(PI*.5f*gait)*2.4f),.246f,h,Color.white);
        }else{
            SpriteAt(retinue,root-x*9+y*3,new Rect(6,1,541,607),1220,1289,108,h,Color.white);
            grip=root+x*18-y*50;
        }
        Gem(root-y*120,5,7,Gold);Gem(root-y*120,3,4,Ink);
        V tip=grip+x*47+y*27;
        if(a<0&&walking)tip+=y*(Sin(gait*PI/4)*8);
        if(a>=0){
            float u=Clamp01((attackTime-starts[a])/sweeps[a]);
            float recover=Clamp01((attackTime-starts[a]-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
            V hub=p-y*35;
            float radius=Range(a);
            V end=hub+Proj(Dir(ArcAt(a,u)))*radius;
            float reach=Clamp01(attackTime/starts[a]);
            tip=V.Lerp(grip+Unit(end-grip,x)*69,end,reach*(1-recover*recover));
            Color c=a==2?Gold:a==3?Mint:Ivory;
            if(u>.1f&&u<1)Glow(end,23,21,A(c,.65f));
            const int slices=25;
            for(int i=0;i<slices;i++){
                float q=i/(float)slices,prev=u-q*.72f;
                if(prev<=0)break;
                float from=ArcAt(a,prev),to=ArcAt(a,Max(0,prev-.72f/slices));
                float alpha=(1-q)*(1-recover);
                Arc(hub,radius,from,to,radius*.77f,A(c,alpha*.3f),Y,2);
                Arc(hub,radius,from,to,(a>=2?20:12)*(1-q),A(c,alpha),Y,2);
                Arc(hub,radius-1,from,to,4*(1-q),A(Ivory,1-recover),Y,2);
                Arc(hub,radius*.76f,from,to,1.8f,A(Gold,alpha),Y,2);
            }
        }
        if(cast>0)Glow(p-y*61,55,75,A(Gold,cast*2.7f));
        V dir=Unit(tip-grip,x),cross=Turn(dir),guard=grip+dir*6;
        Line(grip-dir*11,guard,4,Deep);Line(grip-dir*10,guard,1.4f,Gold);Gem(grip-dir*10,2.5f,3,Gold);
        Line(guard-cross*8,guard+cross*8,2.7f,Gold);
        Tri(guard-cross*3,guard+cross*3,tip,Steel);
        Tri(guard,guard-cross*3,tip,Ivory);
    }
    void EnemyArt(Enemy e){
        V p=ScreenPos(e.p);
        if(p.x< -190||p.x>1470||p.y< -60||p.y>1000)return;
        float side=e.facing;
        float h=e.boss?(e.type>=5?189:164):e.captain?130:e.type==2?103:87;
        bool marching=e.wind<=0&&e.rest<=0&&e.charge<=0&&e.stun<=0;
        float bob=marching?Abs(Sin(e.age*8))*4:0;
        V at=p+new V(side*(e.charge>0?13:e.wind>0?-5:0),-bob+2);
        Oval(p,h*.31f,h*.086f,A(Black,.78f));
        if(e.boss||e.captain){
            Glow(p-V.up*h*.52f,h*.72f,h*.89f,A(e.type==4||e.type==7?Blue:Coral,.21f));
            Arc(at-V.up*h*.75f,h*.32f,0,PI*2,1.2f,A(Gold,.8f),1,48);
        }
        Color tone=e.flash>.035f?new Color(1,0,1,1):Color.white;
        int action=e.wind>0?1:e.charge>0||e.rest>.38f?2:e.rest>.14f||e.stun>0?3:0;
        if(e.type>=6){
            DrawPose(nemesis,rivals[(e.type-6)*4+action],at,h/435,side,tone);
        }else if(e.boss&&action>0){
            DrawPose(regentMoves,bosses[(e.type-3)*3+action-1],at,h/(e.type==5?425:385),side,tone);
        }else if(e.boss){
            Rect r=e.type switch{3=>new Rect(2,1,480,884),4=>new Rect(540,1,596,874),_=>new Rect(1144,1,628,883)};
            SpriteAt(lords,at-V.right*side*h*.054f,r,1774,887,h,side,tone);
        }else{
            int frame=action==1?2:action==2?3:((int)(e.age*8))%2;
            if(action==3||marching&&Sin(e.age*8)>.65f){
                Rect r=e.type switch{0=>new Rect(651,2,543,606),1=>new Rect(0,616,552,672),_=>new Rect(633,615,572,673)};
                SpriteAt(retinue,at,r,1220,1289,h,side,tone);
            }else DrawPose(guards,guardsAtlas[e.type*4+frame],at,h/(e.type==2?390:325),side,tone);
            float w=e.captain?75:42;
            Box(p.x-w/2-1,p.y+9,w+2,5,Black);
            Box(p.x-w/2,p.y+10,w*Clamp01(e.hp/e.max),3,e.captain?Gold:Red);
        }
        if(e.wind>0)Glow(at-V.up*(h*.57f),h*.24f,h*.28f,A(Red,1-e.wind/e.total));
        if(e.fracture>0)Gem(p+new V(0,19),4,6,Gold);
        if(e.type==6&&e.ward>0){
            for(int i=0;i<e.ward;i++){
                float angle=i*PI/3+e.age*.45f;
                Arc(p,78,angle,angle+.83f,3,Blue,Y,14);
                Gem(p+Proj(Dir(angle+.41f))*78,3,6,Blue);
            }
        }
    }
}
