using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // White Sail ferry. The centre line and all three exits from the north
        // yard are kept clear. All props use the island's existing mesh pages.
        static readonly Color HbrBeam=Ink(0x663c2c), HbrOak=Ink(0x9b6040),
            HbrEdge=Ink(0xbe8550), HbrPitch=Ink(0x392a29), HbrRope=Ink(0xd39e5c),
            HbrBrass=Ink(0xe4ac56), HbrCobalt=Ink(0x226280), HbrBlue=Ink(0x183954),
            HbrTin=Ink(0x495161), HbrWhite=Ink(0xf7e8c1), HbrFire=Ink(0xffbb37,0);
        void HbrLine(V a,V b,float slack,float size,Color c,int steps=6){
            V prev=a;
            for(int i=1;i<=steps;i++){
                float t=i/(float)steps;
                V next=V.Lerp(a,b,t)-Y*(4*t*(1-t)*slack);
                Pole(prev,next,size,size,c,4);
                prev=next;
            }
        }
        void HbrLamp(V foot,float s=1){
            V At(float h)=>foot+Y*(h*s);
            Pole(At(0),At(.085f),.285f*s,.28f*s,HbrPitch,8);
            Pole(At(.085f),At(.13f),.26f*s,.25f*s,HbrBrass,8);
            Pole(At(.13f),At(.58f),.205f*s,.23f*s,HbrFire,8);
            for(int j=0;j<5;j++){
                V side=Dir(j*PI*.4f)*s;
                Pole(At(.12f)+side*.2f,At(.59f)+side*.23f,.024f*s,.024f*s,HbrPitch,4);
            }
            Pole(At(.58f),At(.64f),.32f*s,.31f*s,HbrBrass,8);
            Pole(At(.64f),At(.86f),.31f*s,.05f*s,HbrBeam,8);
            Pole(At(.85f),At(.94f),.06f*s,.06f*s,HbrBrass);
            lamps.Add((At(.24f),s*.28f,Ember));
        }
        void HbrPost(V p,float h,float r,bool block=true){
            Box(p,r*2,h,2*r,Tone(HbrBeam));
            foreach(float dy in new[]{.25f,h-.3f}){
                Box(p+Y*dy,r*2.16f,.145f,2.16f*r,HbrTin);
                Box(p+Y*(dy+.14f),r*2.22f,.027f,2.22f*r,Brass);
            }
            Box(p+Y*h,2*r+.05f,.05f,2*r+.05f,HbrEdge);
            if(block)Block(p,r*1.12f);
        }
        void HbrBanner(V p,float s){
            // Cut swallowtail cloth and a two-sail gilt port device.
            V B(float x,float h,float push=0)=>p+(X*x+Y*h-Z*(.018f+push+.07f*h))*s;
            var g=G(p);
            Pole(B(-.9f,.04f),B(.9f,.04f),.057f*s,.057f*s,HbrBrass);
            foreach(int sign in sides){
                float k=sign*.685f;
                g.Quad(B(0,0),B(k,0),B(k,-2.17f),B(0,-1.6f),sign<0?HbrCobalt:Ink(0x245577));
                Pole(B(k,0),B(k,-2.17f),s*.02f,s*.02f,HbrBrass,4);
                Pole(B(k,-2.17f),B(0,-1.6f),s*.024f,s*.024f,HbrBrass,4);
                Pole(B(k*.76f,-.17f),B(k*.76f,.12f),s*.055f,s*.055f,HbrRope,5);
            }
            g.Tri(B(-.045f,-.26f,.04f),B(-.47f,-1,.04f),B(-.045f,-1,.04f),HbrWhite);
            g.Tri(B(.025f,-.51f,.04f),B(.39f,-1,.04f),B(.025f,-1,.04f),HbrWhite);
            g.Quad(B(-.5f,-1.08f,.04f),B(.48f,-1.08f,.04f),B(.25f,-1.31f,.04f),B(-.26f,-1.31f,.04f),HbrBrass);
        }
        void HbrCrate(V p,float s,float yaw=0){
            V f=Dir(yaw),r=V.Cross(Y,f);
            V Q(float x,float y,float z)=>p+(x*r+y*Y+z*f)*s;
            Box(p,s*.95f,.95f*s,.95f*s,HbrPitch,yaw);
            for(int i=-2;i<=2;i++){
                float t=i*.184f;
                Box(Q(t,0,0),s*.178f,s*.966f,s*.959f,Tone(HbrOak,.85f,1.1f),yaw);
            }
            foreach(int k in sides){
                Box(Q(.445f*k,0,0),.125f*s,s,1.02f*s,HbrEdge,yaw);
                foreach(float h in new[]{0f,.88f}){
                    Box(Q(0,h,.46f*k),1.01f*s,.128f*s,.12f*s,HbrEdge,yaw);
                    foreach(int j in sides)Box(Q(.42f*j,h+.035f,.525f*k),.053f*s,.055f*s,.013f*s,HbrPitch,yaw);
                }
            }
            Pole(Q(-.4f,.12f,-.498f),Q(.4f,.89f,-.498f),s*.079f,s*.079f,HbrEdge,4);
            Pole(Q(-.4f,.975f,-.39f),Q(.4f,.975f,.39f),s*.065f,s*.065f,HbrEdge,4);
        }
        void HbrBarrel(V p,float s,bool block=true){
            var g=G(p);
            V Point(float a,float h)=>p+s*(Dir(a)*(.39f+.22f*Min(h,1.21f-h))+Y*h);
            for(int i=0;i<12;i++){
                float u=PI*i/6,v=u+PI/6;
                Color c=Tone(HbrOak,.7f,1.1f);
                g.Quad(Point(u,0),Point(v,0),Point(v,.6f),Point(u,.6f),c);
                g.Quad(Point(u,.6f),Point(v,.6f),Point(v,1.21f),Point(u,1.21f),c);
                g.Tri(Point(u,1.21f),Point(v,1.21f),p+Y*(1.21f*s),HbrEdge);
            }
            foreach(float h in new[]{.04f,.29f,.9f,1.15f}){
                float r=.413f+.22f*Min(h,1.16f-h);
                Pole(p+Y*s*h,p+Y*s*(h+.071f),s*r,s*r,HbrTin,12);
            }
            Band(p,s*.345f,.06f*s,HbrBeam,1.227f*s,12);
            for(int k=-1;k<=1;k++){
                V c=p+Y*(1.214f*s)+X*(.176f*s*k);
                Ribbon(c-Z*.31f*s,c+Z*.31f*s,.016f*s,HbrBeam);
            }
            if(block)Block(p,.49f*s);
        }
        void HbrCargo(V p,int hand,float scale=1){
            HbrCrate(p,1.31f*scale,.055f*hand);
            HbrCrate(p+X*(1.31f*hand*scale),1.19f*scale,.055f);
            HbrCrate(p+X*(.11f*hand*scale)+Y*1.32f*scale,.97f*scale,-.13f*hand);
            HbrBarrel(p+X*(1.02f*hand*scale)-Z*1.19f*scale,scale);
            Wall41(p+X*(.62f*hand*scale),2.51f*scale,1.3f*scale);
        }
        void HbrCoil(V p,float s){
            V previous=p+X*(.13f*s);
            for(int i=1;i<=62;i++){
                float u=i/62f;
                V next=p+s*(Dir(PI*.5f+u*PI*7)*(.13f+.235f*u)+Y*(u*.061f));
                Pole(previous,next,.035f*s,.035f*s,HbrRope,4);
                previous=next;
            }
        }
        void HbrBoat(V center,float angle,float size,int hand){
            V f=Dir(angle),r=V.Cross(Y,f);
            V B(float x,float y,float z)=>center+(x*r+y*Y+z*f)*size;
            var g=G(center);
            // Clinker hull profile, waterline to raised gunwale.
            float[] widths={1.12f,1.95f,2.43f,2.64f,2.69f,2.65f,2.51f,2.25f,1.89f,1.36f,.77f,0};
            float[] heights={1.77f,1.51f,1.17f,1.01f,.91f,.9f,.93f,1,1.12f,1.35f,1.67f,2.01f};
            V Hull(int i,int sign,float t)=>B(widths[i]*sign*(.78f+t*.22f),Lerp(-.2f,heights[i],t),(i-5.5f)*1.32f);
            foreach(int sign in sides){
                for(int i=0;i<11;i++){
                    for(int j=0;j<4;j++){
                        float low=j/4f,up=low+.25f;
                        g.Quad(Hull(i,sign,low),Hull(i+1,sign,low),Hull(i+1,sign,up),Hull(i,sign,up),
                            j==2?HbrCobalt:Tone(j==3?HbrEdge:HbrBeam));
                    }
                    V a=Hull(i,sign,1),b=Hull(i+1,sign,1);
                    V c=B(0,.82f,(i-5.5f)*1.32f),d=c+f*(1.32f*size);
                    g.Quad(a,b,d,c,Tone(HbrOak,.7f,1.1f));
                    Pole(a,b,.093f*size,.093f*size,HbrBrass,5);
                    Pole(Hull(i,sign,.49f),Hull(i+1,sign,.49f),.052f*size,.052f*size,HbrRope,4);
                    if(i>0&&i<10&&i%2==0)Pole(a,a+Y*(.34f*size),.105f*size,.105f*size,HbrPitch,5);
                }
                HbrLine(B(0,9.3f,.25f),Hull(2,sign,1),.12f,.034f,HbrRope);
                HbrLine(B(0,9.3f,.25f),Hull(8,sign,1),.09f,.032f,HbrRope);
            }
            g.Quad(Hull(0,-1,0),Hull(0,1,0),Hull(0,1,1),Hull(0,-1,1),HbrBeam);
            Pole(Hull(0,-1,1),Hull(0,1,1),.12f,.12f,HbrEdge);
            for(int j=0;j<4;j++){
                V c=B(0,1.05f+j*.045f,-1.7f-j*1.17f);
                Box(c,size*(4.64f-j*.26f),.12f*size,.54f*size,HbrEdge,angle);
            }
            HbrCoil(B(.4f,1.29f,-5.1f),size);
            HbrCrate(B(-.29f,1.27f,-6.23f),.78f*size,angle);
            HbrBarrel(B(.95f,.9f,3.37f),size*.9f,false);
            HbrLamp(B(0,1.91f,6.96f),size*.9f);
            Pole(B(0,.98f,5.3f),B(0,2.9f,8.45f),size*.18f,size*.091f,HbrBeam);
            HbrLine(B(0,2.9f,8.45f),B(0,9.7f,.25f),.12f,.037f,HbrRope);
            Pole(B(0,.8f,.25f),B(0,10.69f,.25f),.219f*size,.09f*size,HbrBeam,8);
            Pole(B(-3.71f,8.6f,.18f),B(3.71f,8.6f,.18f),.104f*size,.104f*size,HbrEdge,8);
            Pole(B(0,10.48f,.25f),B(0,10.79f,.25f),.15f*size,.07f*size,HbrBrass);
            foreach(int k in sides){
                Pole(B(k*3.46f,8.59f,.18f),B(0,10.13f,.25f),.037f,.037f,HbrRope,4);
                HbrLine(B(k*3.45f,8.6f,.18f),Hull(3,k,1),.21f,.033f,HbrPitch);
            }
            g.Quad(B(0,10.46f,.25f),B(hand*1.18f,10.32f,.34f),B(hand*1.19f,9.43f,.32f),B(0,9.62f,.25f),Ink(0xc9492a));
            g.Tri(B(hand*1.18f,10.32f,.34f),B(hand*2.63f,9.96f,.1f),B(hand*1.19f,9.43f,.32f),Ink(0xdc6335));
            // Bent canvas is stitched from vertical gores. A compass star is
            // laid on that same parametric surface, not a facing billboard.
            V Sail(float u,float v,float front=0)=>B((u-.5f)*(6.7f-v*.46f),
                2.48f+6.05f*v+Sin(PI*u)*.38f*(1-v),.1f-Sin(PI*v)*(1.21f+.46f*Sin(PI*u))-.047f*Cos(PI*16*u)-front);
            for(int i=0;i<16;i++)for(int j=0;j<12;j++){
                float u=i/16f,v=j/12f,x=(i+1)/16f,y=(j+1)/12f;
                Color c=j==0||i==0||i==15?HbrCobalt:j==1||j==11?HbrRope:Tone(HbrWhite,.93f,1.02f);
                g.Quad(Sail(u,v),Sail(x,v),Sail(x,y),Sail(u,y),c);
            }
            for(int k=0;k<=8;k++){
                V d=Sail(k/8f,1);
                Pole(d,d+Y*.21f*size,.042f,.042f,HbrPitch,4);
            }
            V Star(float angle2,float r2)=>Sail(.5f+r2*Cos(angle2),.53f+r2*1.04f*Sin(angle2),.134f);
            for(int i=0;i<8;i++){
                float t=i*PI/4;
                V tip=Star(t,(i%2==0?.253f:.156f)),hub=Star(t,0);
                g.Tri(hub,Star(t-PI/8,.089f),tip,HbrCobalt);
                g.Tri(hub,tip,Star(t+PI/8,.089f),HbrBlue);
            }
            V dock=new V(6.28f*hand,.62f,-217f);
            HbrLine(Hull(4,-hand,1),dock,.26f,.054f,HbrRope);
            HbrLine(Hull(8,-hand,1),dock+Z*6,.22f,.044f,HbrRope);
            for(int i=1;i<10;i+=2)Block(B(0,0,(i-5.5f)*1.32f),widths[i]*size*.94f);
        }
        void HbrPier(V p){
            // The planks sit just above the sea plane. Inset nail heads,
            // end caps and staggered joints stay flat under spell warnings.
            var g=G(p);
            Color deck=Ink(0xb98154);
            Box(p-Z*2.75f-Y*.197f,12.94f,.2f,19.52f,HbrPitch);
            for(int j=0;j<39;j++){
                float z=j*.5f-12.25f;
                float cut=Rng(-2.91f,2.91f);
                for(int half=0;half<2;half++){
                    float l=half==0?-6.47f:cut+.013f,r=half==0?cut-.013f:6.47f;
                    V c=p+Z*z+X*((l+r)/2);
                    Box(c+Y*.003f,r-l,.01f,.478f,Tone(deck,.71f,1.07f));
                    if(j%3==0){
                        V a=c+Y*.014f+Z*Rng(-.16f,.16f);
                        g.Tri(a-X*((r-l)*.38f),a+X*((r-l)*.36f),a+Z*.035f,HbrOak);
                    }
                    foreach(float x in new[]{l+.11f,r-.11f}){
                        V bolt=p+X*x+Z*z+Y*.017f;
                        g.Quad(bolt-X*.039f,bolt+Z*.047f,bolt+X*.039f,bolt-Z*.047f,HbrPitch);
                    }
                }
            }
            foreach(int k in sides){
                V pos=p+X*(k*6.3f);
                Box(pos-Z*2.75f,.33f,.094f,19.52f,HbrBeam);
                for(int i=-4;i<=2;i++){
                    V q=pos+Z*(i*3);
                    float h=i==-1||i==2?1.47f:1.01f;
                    Pole(q-Y*.18f,q+Y*h,.267f,.235f,HbrBeam,9);
                    Pole(q+Y*(h-.29f),q+Y*(h-.17f),.26f,.261f,HbrTin,9);
                    Pole(q+Y*h,q+Y*(h+.023f),.228f,.228f,HbrEdge,9);
                    for(int j=0;j<3;j++)Pole(q+Y*(.42f+j*.072f),q+Y*(.48f+j*.072f),.274f,.274f,HbrRope,9);
                    if(i<2)HbrLine(q+Y*.63f,q+Z*3+Y*.63f,.21f,.05f,HbrRope);
                    if(i==-1||i==2||i==-4)HbrLamp(q+Y*h,1.02f);
                }
                Wall41(pos-Z*2.75f,.32f,19.5f);
                HbrCargo(p+X*(k*4.12f)+Z*(k==1?2.12f:1.14f),k,.9f);
                HbrBarrel(p+X*k*5.19f-Z*(k==1?4.22f:5.28f),1.06f);
                HbrCoil(p+X*k*4.78f-Z*2.41f+Y*.049f,1.5f);
                HbrBoat(p+X*(k*10.71f)-Z*(k<0?5.76f:6.52f),k*.254f,k<0?1f:.92f,k);
            }
            // Brass inlay of the same wind rose used on the sail.
            Band(p,2.58f,.095f,HbrPitch,.021f);
            Band(p,2.6f,.044f,HbrBrass,.024f);
            Band(p,2.36f,.038f,HbrRope,.019f);
            for(int i=0;i<16;i++){
                float a=i*PI/8;
                V d=Dir(a),n=Dir(a+PI*.5f),o=p+Y*.021f;
                V tip=o+d*(i%4==0?3f:i%2==0?2.58f:2.37f);
                V c=o+d*1.91f;
                g.Tri(tip,c,c+n*.155f,HbrBrass);
                g.Tri(tip,c-n*.155f,c,HbrBeam);
            }
        }
        void HbrAnchor(V p,float s){
            // An iron stock anchor lies against the sea wall.
            V shaft=(X*.22f+Y*.87f+Z*.36f).normalized;
            V cross=V.Cross(shaft,-Z).normalized;
            V q=p+Y*.23f*s,ring=q+shaft*(2.79f*s);
            Pole(q,ring-shaft*.25f*s,.115f*s,.084f*s,HbrTin,7);
            Pole(q+(shaft*2.14f-cross*.84f)*s,q+(shaft*2.14f+cross*.84f)*s,.101f*s,.11f*s,HbrBeam,6);
            for(int i=0;i<12;i++){
                V Point(int j)=>ring+(shaft*Sin(j*PI/6)+cross*Cos(j*PI/6))*.27f*s;
                Pole(Point(i),Point(i+1),.063f*s,.063f*s,HbrTin,5);
            }
            foreach(int i in sides){
                V a=q+s*(shaft*.21f+cross*.69f*i),b=q+s*(shaft*.74f+cross*1.05f*i);
                Pole(q,a,s*.117f,s*.096f,HbrTin);
                Pole(a,b,s*.096f,s*.065f,HbrTin);
                G(q).Tri(b+shaft*.35f*s,b+cross*.26f*s*i-shaft*.09f*s,b-cross*.29f*s*i,HbrTin);
            }
        }
        void HbrDerrick(V p){
            // Capstan, windlass and a braced wooden jib above the wharf.
            V d=(X*.93f-Z*.37f).normalized,side=V.Cross(Y,d);
            Pole(p,p+Y*.69f,1.58f,1.37f,Ashlar,10);
            Pole(p+Y*.68f,p+Y*.83f,1.47f,1.47f,Cut,10);
            Pole(p+Y*.82f,p+Y*.93f,1.32f,1.27f,HbrTin,10);
            Pole(p+Y*.89f,p+Y*7.33f,.45f,.362f,HbrBeam,8);
            foreach(float y in new[]{1.15f,2.65f,4.95f,6.9f}){
                Pole(p+Y*y,p+Y*(y+.23f),.48f,.45f,HbrTin,8);
                Pole(p+Y*(y+.23f),p+Y*(y+.276f),.5f,.49f,HbrBrass,8);
            }
            Block(p,1.43f);
            V end=p+d*5.27f+Y*6.85f;
            foreach(int k in sides){
                V b=side*(k*.27f);
                Pole(p+b-d*2+Y*3.94f,end+b,.272f,.223f,HbrOak,4);
                Pole(p+Y*1.51f+b,end-d*1.24f-Y*.49f+b,.232f,.218f,HbrBeam,4);
                HbrLine(p+b-d*1.8f+Y*3.97f,p+Y*7.35f,.06f,.062f,HbrRope);
                HbrLine(p+Y*7.35f,end+b,.11f,.066f,HbrRope);
            }
            V spool=p+Y*2.1f+d*.51f;
            Pole(spool-side*.79f,spool+side*.79f,.375f,.375f,HbrRope,10);
            foreach(int k in sides){
                Pole(spool+side*(.67f*k),spool+side*(.79f*k),.52f,.52f,HbrPitch,12);
                Pole(end+side*(.12f*k),end+side*(.34f*k),.42f,.42f,HbrTin,10);
            }
            HbrLine(spool+d*.31f,end+Y*.27f,.09f,.046f,HbrRope);
            V hook=end-Y*3f;
            Pole(end,hook,.048f,.048f,HbrRope);
            Pole(hook,hook+Y*.29f,.19f,.16f,HbrTin);
            V box=hook-Y*2.93f;
            HbrCrate(box,1.52f);
            foreach(int a in sides)foreach(int k in sides)
                Pole(hook,box+Y*1.56f+X*(k*.73f)+Z*(a*.73f),.043f,.043f,HbrRope);
            Wall41(box,1.52f,1.52f);
            HbrLamp(p+Y*7.35f,.94f);
            HbrBarrel(p-X*1.38f-Z*1.41f,1.01f);
        }
        void HbrWheel(V hub,V axis,float size){
            V fore=V.Cross(axis,Y).normalized;
            V Rim(float a)=>hub+size*(Y*Cos(a)+fore*Sin(a));
            for(int i=0;i<14;i++){
                V a=Rim(i*PI/7),b=Rim((i+1)*PI/7);
                Pole(a,b,size*.126f,size*.126f,HbrPitch);
                Pole(a+axis*.063f,b+axis*.063f,size*.082f,size*.082f,HbrEdge);
                if(i%2==0)Pole(hub,a,size*.071f,size*.061f,HbrOak,5);
            }
            Pole(hub-axis*.1f,hub+axis*.17f,.18f,.18f,HbrTin,8);
            Pole(hub+axis*.17f,hub+axis*.215f,.107f,.092f,HbrBrass,8);
        }
        void HbrWain(V p,float yaw){
            V d=Dir(yaw),a=V.Cross(Y,d);
            Box(p+Y*.69f,2.24f,.28f,4.33f,HbrBeam,yaw);
            for(int j=-2;j<=2;j++){
                V c=p+a*(j*.389f)+Y*1.28f;
                Pole(c-d*1.91f,c+d*1.93f,.194f,.19f,Tone(HbrOak),8);
                Pole(c-d*1.94f,c-d*1.9f,.16f,.16f,HbrRope,8);
            }
            HbrCrate(p+Y*1.45f-d*.51f,1.1f,yaw+.08f);
            HbrBarrel(p+Y*1.44f+d*.8f,.83f,false);
            foreach(int k in sides){
                V b=p+a*(1.04f*k);
                for(int i=0;i<3;i++)Box(b+Y*(.99f+i*.245f),.11f,.211f,4.22f,Tone(HbrOak),yaw);
                foreach(int j in sides){
                    V c=b+d*(j*1.49f);
                    Box(c+Y*.66f,.16f,1.28f,.15f,HbrBeam,yaw);
                    HbrWheel(c+Y*.717f+a*(k*.25f),a*k,.66f);
                }
                Pole(p+Y*.68f-d*1.92f+a*(k*.68f),p-d*3.79f+a*(k*.68f)+Y*.14f,.09f,.07f,HbrBeam,5);
            }
            for(int i=-1;i<=1;i++)Block(p+d*(i*1.26f),1.21f);
        }
        void HbrRoadWall(V a,V b,float h=1.45f){
            V dir=(b-a).normalized;
            float yaw=Atan2(dir.x,dir.z),len=(b-a).magnitude;
            int count=Max(1,RoundToInt(len/1.34f));
            float unit=len/count;
            for(int row=0;row<=3;row++){
                float y=h*row/3;
                int n=row%2==0?count:count+1;
                for(int i=0;i<n;i++){
                    float lo=Max(0,(row%2==0?i:i-.5f)*unit);
                    float hi=Min(len,(row%2==0?i+1:i+.5f)*unit);
                    V at=a+Y*y+dir*((lo+hi)*.5f);
                    if(row<3)Box(at,.74f,h/3-.016f,hi-lo-.026f,Tone(Ink(0x8d8172)),yaw);
                    else Box(at,.85f,.184f,hi-lo-.028f,Tone(Ink(0xb2a086)),yaw);
                }
            }
            foreach(V end in new[]{a,b}){
                Box(end,1.02f,h+.31f,1.02f,Ashlar,yaw);
                Box(end+Y*(h+.27f),1.18f,.15f,1.18f,Cut,yaw);
                Box(end+Y*(h+.42f),.86f,.08f,.86f,Ink(0xc9b398),yaw);
            }
            if(Abs(a.x-b.x)<.01f||Abs(a.z-b.z)<.01f)
                Wall41((a+b)*.5f,Abs(a.x-b.x)+.84f,Abs(a.z-b.z)+.84f);
            else for(int i=0;i<=count*2;i++)Block(V.Lerp(a,b,i/(2f*count)),.433f);
        }
        void HbrTiles(V ridge,V along,float width,V fall,Color clay,int rows){
            // Different overlaps catch the light along the eaves of each roof.
            var g=G(ridge);
            V Tile(float x,float t)=>ridge+along*x+fall*t;
            g.Quad(Tile(-width/2,0),Tile(width/2,0),Tile(width/2,1),Tile(-width/2,1),HbrPitch);
            int cols=CeilToInt(width/.61f);
            for(int row=0;row<rows;row++){
                for(int i=0;i<cols+row%2;i++){
                    float from=((i-row%2*.5f)/cols-.5f)*width;
                    float l=Max(-width*.5f,from+.012f),r=Min(width*.5f,from+width/cols-.012f);
                    float v=row/(float)rows,u=(row+1.03f)/rows;
                    V a=Tile(l,v)+Y*.018f,b=Tile(r,v)+Y*.018f;
                    V c=Tile(r,u)+Y*.083f,d=Tile(l,u)+Y*.083f;
                    g.Quad(a,b,c,d,Tone(clay,.78f,1.16f));
                    g.Quad(c,d,d-Y*.066f,c-Y*.066f,HbrBeam);
                }
            }
            Pole(ridge+fall-along*width*.51f,ridge+fall+along*width*.51f,.116f,.116f,HbrEdge,4);
        }
        void HbrTower(V p){
            Wall41(p,4.25f,4.25f);
            Box(p,4.18f,.45f,4.18f,Ashlar);
            Box(p+Y*.44f,4.27f,.21f,4.27f,Cut);
            Box(p+Y*.65f,3.64f,3.23f,3.67f,HbrPitch);
            for(int i=-5;i<=5;i++){
                Box(p+X*(i*.33f)-Z*1.85f+Y*.6f,.319f,3.12f,.14f,Tone(HbrOak));
                foreach(int k in sides)Box(p+Z*(i*.33f)+X*(k*1.84f)+Y*.6f,.14f,3.12f,.322f,Tone(HbrBeam));
            }
            foreach(int k in sides){
                foreach(int j in sides){
                    V at=p+X*(k*1.84f)+Z*(j*1.84f);
                    HbrPost(at,4.08f,.19f,false);
                    Pole(at+Y*1.53f,at+Y*3.59f+X*(k*.74f),.157f,.154f,HbrEdge,4);
                    Pole(at+Y*1.53f,at+Y*3.59f+Z*(j*.74f),.157f,.154f,HbrEdge,4);
                }
                V bot=p+Y*.68f-Z*1.98f;
                Pole(bot-X*(k*1.67f),bot+X*(k*1.67f)+Y*3.04f,.149f,.149f,HbrEdge,4);
            }
            V deck=p+Y*3.94f;
            Box(deck-Y*.23f,5.36f,.24f,5.36f,HbrBeam);
            for(int i=-5;i<=5;i++)Box(deck+Z*(i*.474f),5.36f,.13f,.46f,Tone(HbrOak));
            foreach(int k in sides){
                foreach(int j in sides){
                    V at=deck+(k*X+j*Z)*2.19f;
                    HbrPost(at,2.74f,.147f,false);
                    Pole(at+Y*1.76f,at+Y*2.64f-X*k*.85f,.095f,.095f,HbrEdge,4);
                    Pole(at+Y*1.76f,at+Y*2.64f-Z*j*.85f,.095f,.095f,HbrEdge,4);
                }
                for(int j=0;j<3;j++){
                    V c=deck+Y*(.21f+j*.244f);
                    Box(c+X*(k*2.28f),.19f,.23f,4.53f,Tone(HbrOak));
                    Box(c+Z*(k*2.28f),4.53f,.23f,.19f,Tone(HbrOak));
                }
                Box(deck+X*(k*2.28f)+Y*.91f,.29f,.156f,4.83f,HbrEdge);
                Box(deck+Z*(k*2.28f)+Y*.91f,4.83f,.156f,.29f,HbrEdge);
                HbrLamp(deck+X*(k*1.67f)-Z*2.25f+Y*1.06f,1.14f);
                Box(deck+Z*(k*2.19f)+Y*2.55f,4.78f,.26f,.29f,HbrBeam);
                Box(deck+X*(k*2.19f)+Y*2.55f,.29f,.26f,4.78f,HbrBeam);
            }
            HbrBanner(deck-Z*2.55f+Y*.85f,1.18f);
            V ridge=deck+Y*4.18f;
            foreach(int k in sides){
                HbrTiles(ridge,X,5.89f,Z*(k*3.11f)-Y*1.63f,Ink(0xa24e36),6);
                V cap=ridge+X*(k*2.53f);
                G(p).Tri(cap,cap-Z*2.58f-Y*1.42f,cap+Z*2.58f-Y*1.42f,HbrBeam);
            }
            Pole(ridge-X*3.12f+Y*.11f,ridge+X*3.12f+Y*.11f,.145f,.145f,HbrEdge);
            Pole(ridge,ridge+Y*3.29f,.1f,.058f,HbrBeam);
            V tip=ridge+Y*3.22f;
            G(p).Quad(tip,tip+X*1.62f-Y*.29f+Z*.2f,tip+X*1.62f-Y*1.42f+Z*.2f,tip-Y*1.21f,HbrCobalt);
            G(p).Tri(tip+X*1.62f-Y*.29f+Z*.2f,tip+X*3.44f-Y*.56f,tip+X*1.62f-Y*1.42f+Z*.2f,HbrBrass);
        }
        void HbrShed(V p){
            // Facing south, stacked fish barrels in the shade and a fabric awning.
            V ridge=p+Y*5.47f;
            Wall41(p,8.48f,5.62f);
            Box(p,8.34f,.28f,5.5f,Ashlar);
            Box(p+Y*.28f,8.21f,.14f,5.45f,HbrOak);
            for(int i=-11;i<=11;i++)Box(p+X*(i*.362f)+Z*2.55f,.354f,3.89f,.22f,Tone(HbrBeam));
            for(int k=-1;k<=1;k++){
                foreach(int z in sides){
                    V a=p+X*(k*3.98f)+Z*(2.56f*z);
                    HbrPost(a,3.83f,.22f,false);
                    Pole(a+Y*2.61f,a+Y*3.74f-Z*z,.134f,.134f,HbrEdge,4);
                    if(k!=0)Pole(a+Y*2.58f,a+Y*3.7f-X*k*1.06f,.152f,.152f,HbrEdge,4);
                }
            }
            foreach(int k in sides){
                Box(p+Z*(k*2.58f)+Y*3.67f,8.76f,.32f,.37f,HbrBeam);
                Box(p+X*(k*4.08f)+Y*3.67f,.29f,.32f,5.35f,HbrBeam);
                G(p).Tri(ridge+X*(4.06f*k),p+X*(4.06f*k)-Z*2.82f+Y*3.8f,p+X*(4.06f*k)+Z*2.82f+Y*3.8f,HbrBeam);
                HbrTiles(ridge,X,9.24f,Z*(3.24f*k)-Y*1.77f,Ink(0xa75b40),6);
                HbrLamp(p+Y*2.13f+X*(k*3.55f)-Z*2.61f);
                Pole(p+Y*3.08f+X*(k*3.55f)-Z*2.61f,p+Y*3.8f+X*(k*3.55f)-Z*2.61f,.033f,.033f,HbrTin);
            }
            for(int i=-5;i<=5;i++){
                float t=i*.67f;
                V c=p+Y*3.55f-Z*2.91f+X*t;
                V a=c+X*.335f,b=c-X*.335f;
                V slant=-Z*1.16f-Y*.65f;
                Color cloth=i%2==0?HbrWhite:HbrCobalt;
                G(p).Quad(a,b,b+slant,a+slant,cloth);
                G(p).Quad(a+slant,b+slant,b+slant-Y*.24f,a+slant-Y*.24f,cloth);
                G(p).Tri(a+slant-Y*.24f,b+slant-Y*.24f,c+slant-Y*.42f,cloth);
            }
            Pole(ridge-X*4.72f+Y*.089f,ridge+X*4.72f+Y*.089f,.135f,.135f,HbrEdge);
            for(int i=1;i<=3;i++){
                HbrBarrel(p-X*(i*1.06f)-Z*1.7f+Y*.43f,1.02f,false);
                HbrCrate(p+X*(i*1.04f)-Z*1.66f+Y*.43f,.98f);
            }
            HbrCrate(p+X*1.35f-Z*1.65f+Y*1.43f,.9f,.1f);
            HbrCrate(p+X*2.42f-Z*1.64f+Y*1.43f,.81f,-.08f);
        }
        void HbrFence(V from,V to){
            int count=CeilToInt((to-from).magnitude/.41f);
            for(int i=0;i<count;i++){
                V c=V.Lerp(from,to,(i+.5f)/count);
                V e=c+Y*Rng(1.71f,2.45f)+X*Rng(-.11f,.11f);
                Pole(c,e,.226f,.201f,Tone(HbrBeam,.79f,1.21f),6);
                Pole(e,e+Y*.38f,.2f,0,HbrEdge,6);
            }
            for(int j=0;j<2;j++){
                V sh=Y*(.5f+j*.95f)-Z*.206f;
                Pole(from+sh,to+sh,.13f,.129f,HbrOak,4);
            }
            Wall41((from+to)*.5f,Abs(from.x-to.x)+.44f,Abs(from.z-to.z)+.44f);
        }
        void HbrBrazier(V p){
            for(int i=0;i<11;i++){
                V q=p+Dir(i*PI*2/11)*1.04f;
                Rock(q,.345f,Rng(.29f,.51f),Ink(0x88796e));
            }
            for(int i=0;i<6;i++){
                V d=Dir(i*PI/3);
                Pole(p+d*.76f,p-d*.21f+Y*.79f,.175f,.123f,HbrPitch);
            }
            Pole(p,p+Y*.41f,.72f,.32f,HbrFire,7);
            lamps.Add((p+Y*.43f,1.31f,Ember));
            Block(p,1.09f);
        }
        void HbrScrub(V p,float scale){
            for(int i=0;i<7;i++){
                V at=p+Dir(i*2.13f)*scale*Rng(.24f,1.25f);
                Tuft(at,Rng(.29f,.67f));
                if(i%3==0)Rock(at+X*.35f,Rng(.15f,.38f),Rng(.17f,.36f),Ashlar);
                else{
                    V b=at+Y*Rng(.32f,.49f)+Dir(i*3.6f)*.26f;
                    Pole(at,b,.025f,.014f,Ink(0x949545),3);
                    Pole(b,b+Y*.1f,.1f,.037f,Ink(0xfbc347),5);
                }
            }
        }
        void HbrOutcrop(V p,float scale){
            float r=1.82f*scale;
            Rock(p,r,scale*2.85f,Ink(0x77747a));
            Block(p,r*.86f);
            for(int i=0;i<5;i++){
                V a=p+Dir(i*2.31f)*Rng(.98f,1.51f)*r;
                float w=Rng(.31f,.69f)*r;
                Rock(a,w,w*Rng(.83f,1.71f),Ink(0x706e73));
                Block(a,w*.85f);
                HbrScrub(a-X*w,.71f);
            }
        }
        void BuildHarbor41(){
            V P(float x,float z)=>new V(x,0,z);
            // Pontoons, sails, customs warehouse and the starboard hoist.
            HbrPier(Isles[0].p);
            HbrShed(P(-12.03f,-198.81f));
            HbrDerrick(P(9.47f,-205.7f));
            HbrRoadWall(P(-7.54f,-205.03f),P(-16.11f,-205.03f),.83f);
            HbrAnchor(P(-10.5f,-206.17f),1.09f);
            HbrCargo(P(-14.93f,-206.51f),1,1.05f);
            HbrBarrel(P(-8.69f,-206.28f),1.16f);
            HbrCargo(P(11.39f,-199.57f),1,1.13f);
            HbrCoil(P(7.42f,-204.4f)+Y*.041f,1.27f);
            HbrOutcrop(P(-19.54f,-198.87f),.95f);
            HbrOutcrop(P(18.06f,-199.01f),1.18f);
            foreach(int k in sides){
                V post=P(k*5.7f,-202.94f);
                HbrPost(post,4.07f,.23f);
                Box(post,.76f,.7f,.76f,Ashlar);
                Box(post+Y*.69f,.86f,.177f,.86f,Cut);
                Pole(post+Y*3.91f-X*1.11f,post+Y*3.91f+X*1.11f,.083f,.083f,HbrEdge);
                HbrBanner(post+Y*3.84f-Z*.247f,1.19f);
                HbrLamp(post+Y*4.1f,.92f);
                HbrScrub(post-Z*.32f,1.16f);
            }
            // The hard packed lane is framed by two different sets of freight.
            HbrRoadWall(P(7.34f,-200.04f),P(7.34f,-193.45f),.79f);
            HbrLamp(P(7.34f,-193.45f)+Y*1.29f);
            HbrRoadWall(P(-6.18f,-193.32f),P(-6.18f,-187.48f),1.1f);
            HbrLamp(P(-6.18f,-193.32f)+Y*1.6f);
            HbrWain(P(8.92f,-188.86f),-.29f);
            HbrCargo(P(-8.05f,-191.72f),-1,.99f);
            HbrBarrel(P(-7.48f,-190.3f),1.12f);
            HbrOutcrop(P(-12.57f,-185.63f),1.43f);
            HbrOutcrop(P(14.26f,-182.95f),.93f);
            // A broad opening avoids letting a missed slam pin the player.
            foreach(int k in sides){
                V post=P(k*5.75f,-179.22f);
                HbrFence(post,post+X*(k*7.26f));
                HbrPost(post,4.34f,.274f);
                Box(post,.87f,.92f,.87f,Ashlar);
                Box(post+Y*.92f,1f,.22f,1f,Cut);
                Pole(post+Y*3.91f-X*1.12f,post+Y*3.91f+X*1.12f,.116f,.116f,HbrOak,4);
                Pole(post+Y*2.89f,post+Y*3.91f-X*(.89f*k),.083f,.083f,HbrEdge,4);
                HbrLamp(post+Y*2.43f-X*(.91f*k),1.1f);
                Pole(post+Y*3.23f-X*(.91f*k),post+Y*3.86f-X*(.91f*k),.03f,.03f,HbrTin);
                HbrBanner(post+Y*3.88f-Z*.31f+X*(k*.52f),1.14f);
                HbrScrub(post-Z*.41f,.95f);
                HbrScrub(post+X*(k*4.37f)-Z*.41f,.94f);
                for(int j=0;j<20;j++){
                    V a=P(Rng(3.84f,5.68f)*k,Rng(-201.97f,-181.58f));
                    Tuft(a,Rng(.19f,.55f));
                    if(j%6==0)HbrScrub(a,.71f);
                }
            }
            HbrTower(P(11.23f,-174.42f));
            HbrCargo(P(8.11f,-176.68f),-1,.89f);
            HbrBarrel(P(8.51f,-174.93f),1);
            HbrBrazier(P(-9.12f,-171.3f));
            HbrWain(P(-12.63f,-173.77f),.52f);
            HbrCargo(P(-7.72f,-177.45f),-1,1.02f);
            HbrCargo(P(11.01f,-170.3f),1,.97f);
            HbrRoadWall(P(-16.85f,-172.28f),P(-16.85f,-168.02f),.95f);
            HbrLamp(P(-16.85f,-168.02f)+Y*1.45f);
            HbrRoadWall(P(13.61f,-169.37f),P(18.01f,-169.37f),.9f);
            HbrLamp(P(13.61f,-169.37f)+Y*1.4f);
            // The staked corners stop short of the diagonal roads. A banner
            // on each end post leaves the silhouettes of all exits distinct.
            foreach(int k in sides){
                V pt=P(k<0?-8.53f:5.47f,-157.43f);
                HbrFence(pt,pt+X*(k*2.78f));
                HbrPost(pt,3.88f,.184f);
                HbrBanner(pt-Z*.277f+Y*3.76f,.93f);
                HbrLamp(pt+Y*3.93f,.81f);
                HbrScrub(pt-Z*.89f,1.14f);
            }
            HbrBarrel(P(5.39f,-158.74f),.91f);
            HbrBarrel(P(-8.97f,-158.77f),1.1f);
            // Pine silhouettes frame the sites, with breaks to the coast.
            foreach(var (x,z,height) in new (float,float,float)[]{
                (-19.5f,-201.3f,5.21f),(-17.6f,-195.72f,7.31f),(-13,-194.57f,5.25f),
                (-20.61f,-191.21f,8.1f),(-16.51f,-189.92f,7.64f),(-10.72f,-188.76f,5.4f),
                (-7.85f,-185.11f,6.44f),(-15.77f,-182.73f,8.92f),(-19.62f,-180.8f,6.93f),
                (-15.72f,-176.64f,6.2f),(-20.88f,-170.3f,7.66f),(-18.26f,-168.64f,6.9f),
                (18.12f,-203.12f,6.4f),(14.19f,-196.1f,6.7f),(9.88f,-195.12f,5.33f),
                (18.1f,-193.26f,7.73f),(14.13f,-189.12f,8.97f),(18.3f,-186.72f,7.85f),
                (17.13f,-180.44f,7.94f),(21.4f,-175.92f,7.63f),(16.41f,-172.79f,6.42f),
                (18.83f,-168.99f,5.92f),(20.63f,-166.61f,6.2f)}){
                V pos=P(x,z);
                Pine(pos,height,false);
                HbrScrub(pos-Z*1.21f,1.39f);
            }
            // Small loose flagstones, flowers and road-edge ballast.
            for(int i=0;i<102;i++){
                V a=P(Rng(-20,20),Rng(-201,-157));
                if(Abs(a.x)<5||paint[Pixel(a)].r>72||paint[Pixel(a)].a>32)continue;
                if(i%2==0)HbrScrub(a,.71f);
                else Box(a,Rng(.34f,.68f),.041f,Rng(.22f,.63f),Tone(Cut),Rng(0,PI));
            }
        }
    }
}
