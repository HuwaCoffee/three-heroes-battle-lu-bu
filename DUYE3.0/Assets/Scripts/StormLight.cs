using UnityEngine;
using V=UnityEngine.Vector2;
using P=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Presentation only. World positions and lifetime stay on the simulation clock.
    enum StrikeLight { Frost, Cinder, Chime, Venom, Thorn, Glass, Split, Cut }
    struct Aftershock {
        public V pos,dir;
        public float radius,time,power,duration;
        public Color dye;
        public StrikeLight kind;
        public int seed;
        public bool Small=>kind==StrikeLight.Cut;
        public bool Cold=>kind==StrikeLight.Frost;
        public float Wave=>1-.88f*Pow(1-Clamp01((time+.035f)/.35f),3);
    }
    [SerializeField,Range(.25f,1.25f),Tooltip("法阵、弧光与破甲的亮度")] float strikeLight=1;
    readonly Aftershock[] echoes=new Aftershock[16];
    int shockCount,shockSeed;
    Material glass;
    static readonly Color IceBlue=Hex(0x45edff),StormBlue=Hex(0x577aff),HotAmber=Hex(0xff842b);
    void StormInit(){
        var s=Resources.Load<Shader>("StormGlass");
        if(s&&s.isSupported)glass=new Material(s);
    }
    void StepEchoes(float dt){
        for(int i=shockCount-1;i>=0;i--){
            echoes[i].time+=dt;
            if(echoes[i].time>=echoes[i].duration)echoes[i]=echoes[--shockCount];
        }
    }
    void Strike(V pos,StrikeLight kind,float radius,Color dye,float power=1,V dir=default){
        if(!glass)return;
        int heavy=0,small=0;
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            if(q.kind==kind&&q.time<.094f&&(q.pos-pos).sqrMagnitude<Min(68,radius)*Min(68,radius)){
                q.radius=Max(q.radius,radius);q.power=Max(q.power,power);return;
            }
            if(q.Small)small++;
            else if(q.time<.43f)heavy++;
        }
        if(shockCount>=echoes.Length||kind==StrikeLight.Cut&&small>=7)return;
        if(heavy>=3&&kind!=StrikeLight.Glass&&kind!=StrikeLight.Cut)return;
        if(heavy>0)power*=heavy==1?.6f:.4f;
        echoes[shockCount++]=new Aftershock{kind=kind,pos=pos,dir=Unit(dir,face),power=power,radius=radius,dye=dye,
            seed=(++shockSeed&127)*117,duration=kind==StrikeLight.Cut?.225f:kind==StrikeLight.Split?.44f:.89f};
    }
    void StormLights(){
        Vector4 lens=Vector4.zero;
        float best=0;
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            float k=q.power*Pow(1-Clamp01(q.time/.445f),2);
            if(k<=.005f||q.Small)continue;
            V p=ScreenPos(q.pos);
            if(!OnScreenFire(p))continue;
            if(_lampCount<3)LightAt(q.pos,q.dye,q.radius*1.64f,1.07f*k*strikeLight);
            if(k>best){
                best=k;lens=new Vector4(q.pos.x,q.pos.y,q.radius*q.Wave,(_motion==2?5.5f:_motion==1?1.7f:0)*k);
            }
        }
        hillside.SetVector("_ImpactLens",lens);
    }
    void GlassPass(int pass){
        GL.End();
        if(pass<0)mat.SetPass(0);else glass.SetPass(pass);
        GL.Begin(GL.TRIANGLES);
    }
    static void GlassPoint(V p,float x,float y){
        GL.MultiTexCoord2(0,x,y);Pt(p);
    }
    static void GlassBand(V a,V b,V c,V d,float t,float u,float low=0){
        GlassPoint(a,t,low);GlassPoint(b,u,low);GlassPoint(c,u,1);
        GlassPoint(a,t,low);GlassPoint(c,u,1);GlassPoint(d,t,1);
    }
    static void StormDisc(V p,float radius,Color dye,float alpha,float time,float wave,float seal){
        const float ext=1.28f;
        V x=V.right*(radius*ext),y=V.up*(radius*Y*ext);
        GL.Color(A(dye,Clamp01(alpha)));GL.MultiTexCoord3(1,time,wave,seal);
        GlassPoint(p-x-y,-ext,-ext);GlassPoint(p+x-y,ext,-ext);GlassPoint(p+x+y,ext,ext);
        GlassPoint(p-x-y,-ext,-ext);GlassPoint(p+x+y,ext,ext);GlassPoint(p-x+y,-ext,ext);
    }
    static void Beam(V a,V b,float size,Color dye,float alpha){
        V n=Turn(Unit(b-a,V.right))*size;
        GL.Color(A(dye,Clamp01(alpha)));GlassBand(a-n,b-n,b+n,a+n,0,1,-1);
    }
    Color FieldDye=>fieldKind==0?IceBlue:ElementColor(fieldKind);
    void Rune(V p){
        if(!glass)return;
        float life=3-fieldTime;
        float amp=(.62f+.30f*Pow(1-Repeat(life*2,1),3))*Clamp01(fieldTime*6)*FriendlyAlpha(p,118);
        GlassPass(0);StormDisc(p,118,FieldDye,amp*strikeLight,life,1,1);GlassPass(-1);
        for(int j=0;j<15;j++){
            float t=Repeat(life*.87f+Hash(j+7),1);
            V d=Dir(j*2.4f+life*.33f);
            V x=p+Proj(d)*(105-22*t)-V.up*(t*t*69);
            Gem(x,1.8f,4.5f,A(Ivory,amp*Sin(t*PI)));
            Glow(x,8,13,A(FieldDye,amp*Sin(t*PI)*.9f),9);
        }
    }
    // Generate the blade in a tilted cylindrical frame. Inner and outer rails differ in height.
    static void Curl(V origin,float r,float head,float sweep,float height,float lift,float width,float t,Color dye,float alpha,int layer){
        const int parts=34;
        GL.MultiTexCoord3(1,t,0,0);
        V prev=default,lip=default;
        for(int k=0;k<=parts;k++){
            float u=k/(float)parts,a=head-sweep*u;
            float h=height+lift*u*u;
            float bend=lift!=0?.76f+.36f*Sin(2.47f*u)-.43f*u:1-.062f*u;
            float w=width*Pow(Max(0,Sin(u*PI)),.7f)*(.82f+.21f*Sin(u*7+t*8));
            V d=Proj(Dir(a));
            V inner=origin+d*(r*bend-w*.88f)-V.up*h;
            V outer=origin+d*(r*bend+w*.2f)-V.up*(h+.73f*w);
            bool near=Sin(a+sweep*.5f/parts)>0;
            if(k>0&&(layer==0||(layer>0)==near)){
                GL.Color(A(dye,Clamp01(alpha*(1-.55f*u))));
                GlassBand(prev,inner,outer,lip,u-1f/parts,u);
            }
            prev=inner;lip=outer;
        }
    }
    void StormFloor(){
        if(!glass||shockCount==0)return;
        GlassPass(0);
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            if(q.Small||q.time>.55f||q.kind==StrikeLight.Split)continue;
            V p=ScreenPos(q.pos);if(!OnScreenFire(p))continue;
            float k=q.power*strikeLight*(1-Smooth(q.time/.55f))*FriendlyAlpha(p,q.radius);
            StormDisc(p,q.radius,q.dye,k,q.time,q.Wave,q.kind==StrikeLight.Chime?-1:q.kind==StrikeLight.Thorn?-2:0);
        }
        GlassPass(-1);
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            if(q.Small||q.kind==StrikeLight.Split)continue;
            V p=ScreenPos(q.pos);if(!OnScreenFire(p))continue;
            float k=q.power*(1-Smooth(q.time/q.duration))*FriendlyAlpha(p,q.radius);
            // Rooted branching cracks stay in world coordinates when the camera moves.
            if(q.kind==StrikeLight.Chime)continue;
            for(int j=0;j<11;j++){
                int seed=q.seed+j*19;
                V d=Dir(j*2.39996f+Hash(seed)*.41f);
                float len=q.radius*(.51f+.45f*Hash(seed+1));
                V old=p;
                for(int n=1;n<=6;n++){
                    float f=n/6f;if(f>q.Wave+.08f)break;
                    V b=p+Proj(d*f+Turn(d)*(.17f*(Hash(seed+n+4)-.5f)))*len;
                    float w=1-f*.74f;
                    Line(old,b,4.35f*w,A(Ink,k*.73f));
                    Line(old,b,2.68f*w,A(q.dye,k*(1.04f-q.time)));
                    if(n==3||n==5)Line(b,b+Proj(d+Turn(d)*(n==3?1:-1))*len*.15f,1.36f,A(q.dye,k*.76f));
                    old=b;
                }
            }
        }
    }
void PlumeFire(V p,Aftershock q,bool front,float amp){
        float t=q.time,life=Clamp01(t/.47f);
        for(int j=0;j<14;j++){
            int s=q.seed+j*13;
            V d=Dir(2.39996f*j);
            if((d.y>0)!=front)continue;
            float h=Min(q.radius,160)*(.47f+.91f*Hash(s))*(.38f+.62f*Smooth((t+.026f)/.18f));
            float w=q.radius*(.07f+.14f*Hash(s+7))*(1-life*.76f);
            V root=p+Proj(d)*q.radius*(.18f+.46f*Hash(s+1))*q.Wave;
            V a=root,b=root;
            GL.MultiTexCoord3(1,t*3,0,0);
            for(int k=0;k<=17;k++){
                float u=k/17f;
                V at=root-V.up*(u+life*.23f)*h+Proj(d)*(u*h*.24f)
                    +V.right*(w*.58f*Sin(u*7-j-t*16)+w*.23f*Sin(19*u-26*t+s))*u;
                V offset=V.right*Max(.01f,w*(1-u*u)*(.71f+.32f*Sin(13*u+t*17+s)));
                V x=at-offset,y=at+offset;
                if(k>0){
                    Color dye=Color.Lerp(Hex(0xffbd42),Hex(0xf32e0d),u*.94f);
                    GL.Color(A(dye,amp*(.64f-.4f*u)*(front?.68f:1)));
                    GlassBand(a,x,y,b,(k-1)/17f,u);
                }
                a=x;b=y;
            }
        }
    }
    static void HuntingTeeth(V p,Aftershock q,bool front,float amp){
        float t=q.time,life=Clamp01(t/.45f);
        float rise=Sin(PI*Pow(life,.63f));
        for(int j=0;j<12;j++){
            V d=Dir(PI*j/6);
            if((d.y>0)!=front)continue;
            V sideways=Proj(Turn(d));
            V baseP=p+Proj(d)*(q.radius*.77f*q.Wave);
            V spike=baseP-V.up*rise*(28+37*Hash(j))-Proj(d)*rise*(28+life*43);
            V ridge=baseP-Proj(d)*13*rise,flank=sideways*(12*rise);
            Tri(baseP-flank,ridge,spike,A(Hex(0x361d19),amp*.86f));
            Tri(baseP+flank,ridge,spike,A(HotAmber,amp*.81f));
            Line(ridge,spike,2.2f,A(Ivory,amp*.84f));
            Line(baseP-flank,baseP+flank,2,A(Gold,amp*.7f));
            Glow(spike,10,10,A(HotAmber,amp*.72f),11);
        }
    }
    static void Chord(V p,Aftershock q,bool front,float amp){
        float t=q.time;
        for(int j=0;j<5;j++){
            V d=Dir(j*PI*.4f+t*2.4f);
            if((d.y>0)!=front)continue;
            V a=p+Proj(d)*q.radius*q.Wave*.83f-V.up*(7+t*90);
            V b=a+new V(6,-17);
            Glow(a,18,18,A(q.dye,amp*.41f),12);
            Oval(a,4,3,A(Gold,amp),9);Line(a,b,1.55f,A(Ivory,amp));Line(b,b+new V(7,4),2.7f,A(Gold,amp));
        }
    }
    void Slipstream(){
        if(dash<=0||!glass)return;
        V dir=Proj(dashDir),side=Proj(Turn(dashDir));
        float u=Clamp01(DashProgress);
        V start=HeroScreen-V.up*34;
        float k=FriendlyAlpha(start,120)*strikeLight;
        GlassPass(1);
        for(int j=-1;j<=1;j+=2){
            V a=default,b=default;
            GL.MultiTexCoord3(1,u,0,0);
            for(int i=0;i<=18;i++){
                float f=i/18f;
                V x=start-dir*f*(18+u*141)+side*j*(12+18*Sin(f*PI))-V.up*(17*Sin(6*f-5*u+j*.6f)+7*j);
                V y=x+(side*j*.62f-V.up)*Sin(f*PI)*13;
                GL.Color(A(_hotDash?HotAmber:RoleColor,.6f*k*(1-f)));
                if(i>0)GlassBand(a,x,y,b,f-1/18f,f);
                a=x;b=y;
            }
        }
        GlassPass(-1);
    }
    void DrawCharge(V centre,float radius){
        if(!glass)return;
        float k=ChargeFraction,alpha=(.19f+.56f*k)*FriendlyAlpha(centre,radius);
        GlassPass(2);
        for(int j=0;j<22;j++){
            float cycle=Repeat(Hash(j+19)+actionTime*1.82f,1);
            float s=1-cycle;
            V d=Dir(2.4f*j+cycle*1.46f);
            V p=centre+Proj(d)*radius*s-V.up*(15+Sin(cycle*PI)*37);
            Beam(p,p+Proj(d-Turn(d)*s)*24,6,HotAmber,alpha*Sin(PI*cycle));
        }
        GlassPass(-1);
        Glow(centre,72,51,A(HotAmber,alpha*.71f));
        Glow(centre,33,22,A(Ivory,alpha*.89f));
    }
    // The same projected depth test splits orbital bands and debris around the actor layer.
    void StormAir(bool front){
        if(!glass)return;
        bool spin=NativePath&&!onBridge&&_whirl>0;
        if(shockCount==0&&!spin)return;
        int plane=front?1:-1;
        GlassPass(1);
        if(spin){
            float age=_spinTotal-_whirl,head=_spinFrom+age*14.8f;
            float amp=Clamp01(_whirl/.17f)*FriendlyAlpha(HeroScreen,BladeReach)*strikeLight;
            Curl(HeroScreen,BladeReach*.969f,head,3.94f,22,0,36,age,HotAmber,amp,plane);
            Curl(HeroScreen,BladeReach*.785f,head+PI,3.36f,42,0,25,age,Gold,amp*.8f,plane);
        }
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            if(q.Small||q.time>.51f||q.kind==StrikeLight.Glass||q.kind==StrikeLight.Split)continue;
            V p=ScreenPos(q.pos);if(!OnScreenFire(p))continue;
            float t=q.time+.045f,r=q.radius;
            float fade=1-Smooth((t-.11f)/.44f),alpha=q.power*fade*FriendlyAlpha(p,r)*strikeLight;
            float phase=Clamp01(t/.58f),reach=(.21f+.60f*(1-Pow(1-phase,3)))*r;
            if(q.kind==StrikeLight.Cinder){PlumeFire(p,q,front,alpha);continue;}
            if(q.kind==StrikeLight.Thorn||q.kind==StrikeLight.Chime)continue;
            int n=q.Cold?6:4;
            for(int j=0;j<n;j++){
                bool shortArc=(j&1)!=0;
                float a=2*PI*j/n+1.47f+phase*2.57f;
                float height=(shortArc?.64f:1.03f)*Min(r,149)*(.38f+.62f*Smooth(t/.24f));
                Curl(p,reach*(shortArc?1.14f:1),a,2.13f,4,height,(1-phase*.64f)*r*.23f,t,
                     q.Cold&&shortArc?StormBlue:q.dye,alpha*(front?.78f:1),plane);
            }
        }
        GlassPass(-1);
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            V p=ScreenPos(q.pos);if(!OnScreenFire(p))continue;
            float amp=q.power*FriendlyAlpha(p,q.radius);
            float body=amp*(1-Smooth((q.time-.12f)/.33f));
            if(q.kind==StrikeLight.Chime){if(body>.005f)Chord(p,q,front,body);continue;}
            if(q.kind==StrikeLight.Thorn&&body>.005f)HuntingTeeth(p,q,front,body);
            if(!q.Small&&q.kind!=StrikeLight.Split){
                if(!front){
                    float t=q.time;
                    for(int j=0;j<9;j++){
                        V d=Dir(j*2.39996f+q.seed);
                        V h=p+Proj(d)*q.radius*(.19f+.54f*Smooth(t*3.65f))*(.6f+.46f*Hash(j+q.seed))-V.up*t*28;
                        float w=(12+q.radius*.22f)*(.51f+t);
                        Glow(h,w,w*.7f,A(Hex(0x716c79),.28f*amp*Sin(PI*t/q.duration)),13);
                    }
                }
                Slag(p,q,amp,front);
            }
        }
        if(!front)return;
        GlassPass(2);
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            if(q.time>.49f)continue;
            V p=ScreenPos(q.pos);if(!OnScreenFire(p))continue;
            float t=q.time,amp=q.power*FriendlyAlpha(p,q.radius)*strikeLight;
            if(q.Cold&&t<.27f){
                float fade=(1-Smooth(t/.27f))*amp;
                int seed=q.seed+FloorToInt(t*17)*59;
                V root=p-V.up*12;
                for(int n=1;n<=15;n++){
                    float u=n/15f;
                    V b=p+new V(21*Sin(u*14+q.seed)+41*(Hash(n+seed)-.5f)+u*39,-12-u*334);
                    float lastSize=27*(1-.72f*(n-1)/15f),nextSize=27*(1-.72f*u);
                    GL.Color(A(IceBlue,fade*(1-.52f*u)));
                    GlassBand(root-V.right*lastSize,b-V.right*nextSize,b+V.right*nextSize,root+V.right*lastSize,0,1,-1);
                    if(n%2==1){
                        V line=b;float sign=n%4==1?1:-1;
                        for(int j=0;j<5;j++){
                            V next=line+new V(sign*(Hash(seed+n+j)*32-3),-Hash(seed+n+j+22)*27);
                            Beam(line,next,7-j,StormBlue,fade*(.85f-.14f*j));
                            line=next;
                        }
                    }
                    root=b;
                }
            }
            bool cut=q.Small||q.kind==StrikeLight.Split;
            V origin=p-V.up*(cut?43:14);
            float k=amp*(1-Smooth(t/(cut?.16f:.28f)));
            float a=Angle(q.dir);
            if(cut){
                V d=Dir(a+.78f);
                Beam(origin-d*q.radius*.73f,origin+d*q.radius,11,q.dye,k);
                if(!q.Small)Beam(origin-Turn(d)*q.radius,origin+Turn(d)*q.radius,12,q.dye,k);
            }
            int count=q.Small?8:q.kind==StrikeLight.Glass?28:q.Cold?31:19;
            for(int j=0;j<count;j++){
                int seed=q.seed+9*j;
                float life=(.19f+Hash(seed)*.31f)*(q.Small?.44f:1),u=t/life;
                if(u>=1)continue;
                V d=Dir(q.Small?a+(Hash(seed+7)-.5f)*3.1f:j*2.4f);
                V delta=Proj(d)*q.radius*(.53f+.95f*Hash(seed+1))-V.up*(Hash(seed+2)*q.radius*.75f);
                float end=.15f+u*.91f;
                V b=origin+delta*end+V.up*(t*t*416);
                V trail=delta-V.up*(t*life*832);
                Beam(b-trail*(.27f*(1-u)),b,(q.Small?4.4f:7)*(1-.73f*u),
                    j%3==0?Gold:q.dye,amp*(1-u)*1.16f);
            }
        }
        GlassPass(-1);
        for(int i=0;i<shockCount;i++){
            ref Aftershock q=ref echoes[i];
            V p=ScreenPos(q.pos);if(q.time>.31f||!OnScreenFire(p))continue;
            bool cut=q.Small||q.kind==StrikeLight.Split;
            p-=V.up*(cut?43:15);
            float a=q.power*strikeLight*FriendlyAlpha(p,q.radius)*(1-Smooth(q.time/(cut?.148f:.211f)));
            if((p-HeroScreen).sqrMagnitude<76*76)a*=.44f;
            float w=Min(q.radius,154)*(cut?.97f:.84f);
            Glow(p,w,w*.85f,A(q.dye,.69f*a));
            Glow(p,w*.45f,w*.47f,A(Ivory,.86f*a));
            Gem(p,5*a,w*.57f*a,A(Ivory,a));Gem(p,w*.72f*a,3*a,A(Ivory,a));
        }
    }
    static void Slag(V origin,Aftershock q,float amp,bool front){
        bool armour=q.kind==StrikeLight.Glass;
        int count=armour?18:13;
        for(int i=0;i<count;i++){
            int seed=q.seed+i*23;
            float t=q.time+.015f;
            V d=Dir(2.4f*i+q.seed*.3f);
            float speed=(.75f+1.46f*Hash(seed))*q.radius;
            float vz=184+Hash(seed+3)*248,gravity=1470,start=armour?47:2;
            float hit=(vz+Sqrt(vz*vz+2*gravity*start))/gravity;
            float height=start+t*(vz-.5f*gravity*t);
            if(t>=hit){
                float bounce=t-hit,up=(gravity*hit-vz)*.31f;
                height=Max(0,bounce*(up-.5f*gravity*bounce));
            }
            V foot=origin+Proj(d)*speed*(Min(t,hit)+.33f*Min(.17f,Max(0,t-hit)));
            float alpha=Clamp01((q.duration-t)*5)*amp;
            if(!front)Oval(foot,6.2f,2.3f,A(Black,alpha*.51f),7);
            if(front!=(d.y>0))continue;
            V at=foot-V.up*height;
            float a=seed+Min(t,hit+.14f)*(9+Hash(seed+5)*12);
            float size=(armour?6.7f:4.2f)*(1+Hash(seed+4));
            // Project a rotating, four-sided bipyramid. Vary the profile as it tumbles.
            P axis=new P(Cos(a),Sin(a)*Cos(a*.76f),Sin(a)*Sin(a*.76f));
            P side=new P(-Sin(a),Cos(a)*Cos(a*.76f),Cos(a)*Sin(a*.76f));
            P back=P.Cross(axis,side);
            V tip=at+Rock(axis)*size,heel=at-Rock(axis)*size*.81f;
            for(int j=0;j<4;j++){
                P b=j==0?side:j==1?back:j==2?-side:-back;
                P c=j==0?back:j==1?-side:j==2?-back:side;
                V x=at+Rock(b)*size*.54f,y=at+Rock(c)*size*.54f;
                P n=b+c;
                float lit=Clamp01(.12f+.38f*n.z-.22f*n.x+.25f*axis.z);
                Color glint=Color.Lerp(Hex(0x211c27),q.dye,lit*(armour?.94f:.68f));
                if(P.Dot(n+axis*.54f,new P(0,.73f,.68f))>0)Tri(tip,x,y,A(glint,alpha));
                if(P.Dot(n-axis*.67f,new P(0,.73f,.68f))>0)Tri(heel,y,x,A(glint*.66f,alpha));
            }
            Line(tip,at+Rock(side)*size*.54f,1.18f,A(armour?Gold:Ivory,alpha*.79f));
        }
    }
    static V Rock(P v)=>new V(v.x,v.y*Y-v.z*.7332f);
}
