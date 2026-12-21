using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    Texture2D regentMoves,nemesis;
    float gait,cast,recoil,ghostTimer;
    int heading=1,depthFacing;
    V strideFacing=V.right;
    bool dashLanded;
    // Advance a stride in eighths of a cycle, using actual movement after collisions.
    const float unitsPerStride=152;
    V cameraLead;
    void Locomotion(V motion,V intent){
        float distance=motion.magnitude;
        walking=distance>.001f;
        if(walking)gait=Repeat(gait+distance*8/(Sprinting?sprintStride:unitsPerStride),8);
        // Keep the last visible heading when stopping after sliding along cover.
        V dir=walking?motion.normalized:intent;
        if(attack<0&&dir.sqrMagnitude>=.000001f){
            face=dir;
            // Movement retires the recovery pose, not the buffered chain or its relic effects.
            if(atkBuf<=0)lastDirection=-1;
        }
        if(attack>=0||cast>0||recoil>0){depthFacing=0;return;}
        if(dir.sqrMagnitude<.000001f)return;
        strideFacing=dir;
        depthFacing=DepthOf(dir);
        if(depthFacing==0&&Abs(dir.x)>.0001f)heading=dir.x<0?-1:1;
    }
    void LoadPoses(){
        LoadSword();LoadFieldArt();
        LoadCompany();
        regentMoves=Resources.Load<Texture2D>("RegentAction");
        nemesis=Resources.Load<Texture2D>("Nemesis");
    }

    // Each frame has a ground pivot and a fixed scale. The torso, stride, cape and
    // silhouette come from successive drawings, never from stretching the previous pose.
    readonly struct Pose {
        public readonly Rect frame;
        public readonly V feet;
        public Pose(int x,int y,int w,int h,int footX,int footY){
            frame=new Rect(x,y,w,h);feet=new V(footX,footY);
        }
    }
    static readonly Pose[] bosses={
        new(2,1,376,369,222,366),new(414,1,456,367,594,366),new(878,4,368,363,1074,366),
        new(7,374,350,409,206,770),new(362,386,504,400,613,770),new(872,391,379,402,1084,770),
        new(1,788,363,460,206,1222),new(376,787,540,461,643,1222),new(920,816,331,427,1108,1222)};
    static readonly Pose[] rivals={
        new(3,1,389,431,247,430),new(426,1,441,428,662,429),
        new(881,5,503,428,1102,430),new(1392,4,377,429,1582,429),
        new(20,437,362,445,225,865),new(422,433,413,449,640,865),
        new(841,446,515,436,1090,865),new(1361,463,401,419,1577,865)};
    void DrawPose(Texture2D tex,Pose pose,V p,float pixels,float h,Color color){
        V axis=new V(pixels*h,pixels);
        Rect r=pose.frame;
        Picture(tex,p+(r.position-pose.feet)*axis,r.width*axis.x,r.height*axis.y,
            new Rect(r.x/tex.width,r.y/tex.height,r.width/tex.width,r.height/tex.height),color);
    }
    static int DepthOf(V v)=>Abs(v.y)>Abs(v.x)*1.45f?(v.y<0?-1:1):0;
    // Support sheet packs one cyclic run followed by dash, cast and stagger. The
    // lengths are recorded by the baker, so there is no second set of frame counts.
    void SupportPose(V p,V direction,int key,Color tint) {
        var sheet=cuts[4];
        var f=sheet.keys[Octant(direction)*sheet.stride+key];
        Picture(sheet.sheet,p+f.offset,f.size.x,f.size.y,f.uv,tint);
    }
    void DashPose(V p,V direction,float phase,Color color){
        if(job!=Job.Knight){
            PoseAt(CompanySheet(Costume(job)),p,Octant(direction),33+RoundToInt(Clamp01(phase)*7),1,color);return;
        }
        var sheet=cuts[4];
        SupportPose(p,direction,sheet.wind+RoundToInt(Clamp01(phase)*(sheet.sweep-1)),color);
    }
    void Fighter(V p){
        ActorPigment(p,114);
        // 1 = enemy, 1.25 = player, 2 = cast shadow. Keep the same sprite and pivot.
        _castFoot.w=1.25f;
        Glow(p,34,10,A(Black,.92f));Glow(p,23,6,A(Black,.86f));
        if(inv>0)Arc(p,32,.22f,PI-.22f,1.55f,A(Ivory,.61f));
        var sheet=cuts[4];
        int firstCast=sheet.wind+sheet.sweep;
        int firstHurt=firstCast+sheet.returning;
        int castKey=firstCast+RoundToInt(Clamp01(1-cast/.255f)*(sheet.returning-1));
        if(job==Job.Knight&&cast>0&&(attack>=0||dash>0))
            SupportPose(p-V.up*(16*(1-cast/.255f)),face,castKey,A(Gold,.43f*Clamp01(cast*8)));
        if(job!=Job.Knight)TravellerPose(p);
        else if(dash>0){
            DashPose(p,dashDir,DashProgress,Color.white);
        }else if(action!=KnightAction.Free){
            KnightPose(p);
        }else if(_whirl>0&&(attack<0||attack==3)){
            // Select successive baked facings through the moving cut, anchored at the actual feet.
            var sweep=cuts[3];
            float swing=(_spinTotal-_whirl)*14.8f;
            int key=sweep.wind+RoundToInt((sweep.sweep-1)*(.31f+.38f*Repeat(swing/PI,1)));
            DrawSwordPose(p,3,Octant(Dir(_spinFrom+swing)),key);
        }else if(attack>=0){
            SwordAttack(p,attack);
        }else if(cast>0||recoil>0){
            int key=firstHurt+RoundToInt(Clamp01(1-recoil/.18f)*(sheet.stride-firstHurt-1));
            SupportPose(p,face,cast>0?castKey:key,cast>0?Ivory:Color.white);
        }else if(dashLanded&&atkBuf>0){
            // Movement ends one logic tick before MoveHero consumes the follow-up.
            DashPose(p,dashDir,1,Color.white);
        }else if(walking&&!(atkBuf>0&&comboWindow>0&&lastSword>=0)){
            int key=RoundToInt(gait*sheet.wind/8)%sheet.wind;
            if(Sprinting)FieldPose(3,p,strideFacing,key,1,Color.white);
            else SupportPose(p,strideFacing,key,Color.white);
        }else{
            SwordGuard(p);
        }
        EndPigment();
        Arc(p,31,.16f,PI-.16f,2.8f,A(Black,.88f));Arc(p,30,.16f,PI-.16f,1.6f,Ivory);
        if(_coal>0)Gem(p-V.up*120,5,7,Gold);
        if(_coal>0)Gem(p-V.up*120,2,3,FlameCore);
    }

    void EnemyArt(Enemy e){
        V p=ScreenPos(e.p);
        if(p.x< -394||p.x>1680||p.y< -241||p.y>1200)return;
        float side=e.facing;
        float h=EnemyHeight(e);
        bool marching=e.wind<=0&&e.rest<=0&&e.charge<=0&&e.stun<=0&&(e.watch==null||e.watch.moving);
        float bob=marching?Abs(Sin(e.age*8))*4:0;
        V at=p+new V(side*(e.charge>0?13:e.wind>0?-5:0),-bob+2);
        ActorPigment(p,h);
        Glow(p,h*.34f,h*.088f,A(Black,.90f));
        Glow(p,h*.19f,h*.051f,A(Black,.72f));
        if(e==hoverHook&&action==KnightAction.Free&&skillCd<=0&&(e.p-hero).sqrMagnitude>=HookMin*HookMin){
            for(int k=0;k<4;k++){
                float a=k*PI*.5f;
                Arc(p,h*.39f,a-.44f,a+.44f,3,Gold);
            }
        }
        if(e.boss||e.captain){
            Glow(p-V.up*h*.52f,h*.72f,h*.89f,A(e.type==4||e.type==7?Blue:Coral,.21f));
            Arc(at-V.up*h*.75f,h*.32f,0,PI*2,1.2f,A(Gold,.8f),1,48);
        }
        // Reveal only the portion overlapping the player. Enemy feet, facing and telegraphs stay in place.
        bool overlap=!onBridge&&e.p.y>hero.y&&p.y-HeroScreen.y<h+28&&Abs(p.x-HeroScreen.x)<h*.6f+54;
        if(overlap)paint.SetVector("_HeroReveal",new Vector4(HeroScreen.x,HeroScreen.y-50,1f/67,1f/90));
        Color tone=e.flash>.035f?new Color(1,0,1,1):Color.white;
        int enemyPose=e.wind>0?1:e.charge>0||e.rest>.38f?2:e.rest>.14f||e.stun>0?3:0;
        if(e.type>=6){
            DrawPose(nemesis,rivals[(e.type-6)*4+enemyPose],at,h/435,side,tone);
        }else if(e.boss&&enemyPose>0){
            DrawPose(regentMoves,bosses[(e.type-3)*3+enemyPose-1],at,h/(e.type==5?425:385),side,tone);
        }else if(e.boss){
            Rect r=e.type switch{3=>new Rect(2,1,480,884),4=>new Rect(540,1,596,874),_=>new Rect(1144,1,628,883)};
            SpriteAt(lords,at-V.right*side*h*.054f,r,1774,887,h,side,tone);
        }else{
            // Only the sprite recoils. Keep the feet, HP strip and collision at the simulated point.
            V recoilOffset=V.zero;
            if(e.weightTime>0){
                float t=1-e.weightTime/.19f;
                recoilOffset=V.up*(7*Sin(PI*Clamp01(t*2.35f)))+Proj(e.weightDir)*(9*Sin(PI*t));
            }
            GuardPose(e,p+recoilOffset,tone);
            bool elite=Officer(e)>=0;
            bool marked=e.objective&&e.site!=null&&e.site.hasCore;
            float w=e.captain?75:elite?57:marked?54:42;
            if(marked){Box(p.x-w/2-2,p.y+8,w+4,7,Gold);Gem(p+new V(w/2+4,11),4,5,Gold);}
            Box(p.x-w/2-1,p.y+9,w+2,5,Black);
            Box(p.x-w/2,p.y+10,w*Clamp01(e.hp/e.max),3,e.captain?Gold:elite?Blue:Red);
            if(e.armour>0){
                Box(p.x-w/2-1,p.y+14,w+2,6,Black);
                Box(p.x-w/2,p.y+15,w*e.armour/e.armourMax,4,Gold);
                Gem(p+new V(-w/2-5,16),4,6,Gold);
            }
        }
        EndPigment();
        if(overlap)paint.SetVector("_HeroReveal",Vector4.zero);
        if(e.objective&&e.site!=null&&e.site.hasCore){
            V badge=p-V.up*(h+34);
            Glow(badge,34,36,A(Coral,.65f));Gem(badge,13,17,Black);
            Gem(badge,10,13,Hex(0xffc454));Gem(badge,5,8,Ivory);
            Line(badge+new V(-16,0),badge+new V(-8,9),2,Gold);
            Line(badge+new V(16,0),badge+new V(8,9),2,Gold);
        }
        if(e.wind>0)Glow(at-V.up*(h*.57f),h*.24f,h*.28f,A(Red,1-e.wind/e.total));
        if(e.watch!=null)WatchMark(e,p,h);
        if(e.exposed>0){
            Circle(p,39,2,Coral);
            for(int i=0;i<4;i++)Gem(p+Proj(Dir(PI*.5f*i))*39,4,6,Gold);
        }
        if(e.bound>0){Circle(p,45,5,Blue);Circle(p-V.up*14,41,3,Ivory);}
        if(e.weaken>0)Gem(p+new V(10,19),4,8,Coral);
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
