// Offline orthographic sprite baker. Run with BakeSword.ps1. No Unity or DCC dependency.
// Model space: X forward, Y to the knight's right, Z up. Units match DUYE's field.
using System;
using System.IO;
using System.IO.Compression;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Numerics;
using static System.MathF;
using P=System.Numerics.Vector3;

public sealed partial class SwordBake {
    const float deg=PI/180;
#if COUNCIL
    // Lower, closer camera for the full-body portraits at the round table.
    const float pitch=.38f, rise=.9249865f, density=2.65f;
    const int AA=2, size=1024, W=size*AA, mid=W/2;
#else
    const float pitch=.68f, rise=.7332121f, density=1.35f;
    const int AA=2, size=608, W=size*AA, mid=W/2;
#endif
    const byte Iron=1, Steel=2, Rim=3, Bronze=4, Gold=5, Hide=6, Black=7, Red=8, Fold=9, Silk=10, Hair=11, Pearl=12, Blade=13, Blue=14, Dark=15, Edge=16;
    static readonly int[] colors={0,0x37353b,0x777575,0xbdb19f,0x775136,0xd8ae68,0x442f25,0x211e22,0x892030,0x401521,0xac4042,0xc8b99e,0xeee0ce,0xc2ced4,0x708491,0x231e23,0xfff5da};
    static readonly P X=P.UnitX,Y=P.UnitY,Z=P.UnitZ;
    static P F(float a)=>new P(Cos(a*deg),Sin(a*deg),0);
    static P Rot(P v,float a)=>F(a)*v.X+F(a+90)*v.Y+Z*v.Z;
    static float Sat(float v)=>Math.Clamp(v,0,1);
    static float Mix(float a,float b,float t)=>a+(b-a)*t;
    static P N(P v)=>v.LengthSquared()<1e-8f?Z:P.Normalize(v);
    static P Cross(P a,P b)=>P.Cross(a,b);
    static P Normal(P a,P b)=>N(Cross(a,b));
    static P Mix(P a,P b,float t)=>P.Lerp(a,b,t);
    static P Col(int rgb)=>new P(rgb>>16,(rgb>>8)&255,rgb&255);
    static float Smooth(float x){x=Sat(x);return x*x*(3-2*x);}
    static float Weight(float t,float start,float end)=>Smooth((t-start)/(end-start));
    static P Dir(float az,float slope)=>F(az)*Cos(slope*deg)+Z*Sin(slope*deg);
    static byte Byte(float v)=>(byte)Math.Clamp(v+.5f,0,255);

    readonly float[] depth=new float[W*W];
    readonly P[] normal=new P[W*W];
    readonly byte[] mat=new byte[W*W];
    P screenX,screenY,view;
    int l,r,t,b;
    void Camera(int yaw) {
        Array.Clear(mat,0,mat.Length);
        l=t=W;r=b=0;
        screenX=F(-yaw);
        screenY=F(90-yaw)*pitch-Z*rise;
        view=F(90-yaw)*rise+Z*pitch;
    }
    P Project(P a)=>new P(mid+P.Dot(a,screenX)*density*AA,mid+P.Dot(a,screenY)*density*AA,P.Dot(a,view));
    void Tri(P a,P v,P c,byte m){P n=Normal(v-a,c-a);Tri(a,v,c,n,n,n,m);}
    void Tri(P a,P v,P c,P n,P o,P q,byte m) {
#if COUNCIL_RIG
        if(exporting){Record(a,n,v,o,c,q,m);return;}
#endif
        a=Project(a); v=Project(v)-a; c=Project(c)-a;
        float det=v.X*c.Y-v.Y*c.X;
        if(Abs(det)<.0001f)return;
        int x0=(int)Max(0,a.X+Min(0,Min(v.X,c.X))),x1=(int)Min(W-1,a.X+Max(0,Max(v.X,c.X)));
        int y0=(int)Max(0,a.Y+Min(0,Min(v.Y,c.Y))),y1=(int)Min(W-1,a.Y+Max(0,Max(v.Y,c.Y)));
        float inv=1/det;
        for(int y=y0;y<=y1;y++) {
            float dy=y+.5f-a.Y;
            for(int x=x0;x<=x1;x++){
                float dx=x+.5f-a.X;
                float u=(dx*c.Y-dy*c.X)*inv;
                if(u<-.00001f||u>1.00001f)continue;
                float w=(v.X*dy-v.Y*dx)*inv;
                if(w<-.00001f||u+w>1.00001f)continue;
                float z=a.Z+u*v.Z+w*c.Z;int i=x+y*W;
                if(mat[i]!=0 && depth[i]>z)continue;
                mat[i]=m;depth[i]=z;normal[i]=n*(1-u-w)+o*u+q*w;
                if(x<l)l=x;if(y<t)t=y;if(x>r)r=x;if(y>b)b=y;
            }
        }
    }
    void Quad(P a,P v,P c,P d,byte m){Tri(a,v,c,m);Tri(c,d,a,m);}
    // Two elliptical cross sections, including end faces. Scale independent plate fluting.
    void Tube(P a,P b,P axis,float u,float v,float s,float h,byte m,int steps=12,float flute=0) {
        P z=N(b-a),y=Normal(z,axis),x=Normal(y,z);
        float length=Max(.01f,P.Distance(a,b));
        P p=default,k=default,n=default;
        for(int i=0;i<=steps;i++){
            float ph=2*PI*i/steps,cs=Cos(ph),sn=Sin(ph),f=(i%2==1?1-flute:1);
            P j=a+(x*(u*cs)+y*(v*sn))*f,d=b+(x*(s*cs)+y*(h*sn))*f;
            P nn=N(x*(cs/Max(.1f,u+s))+y*(sn/Max(.1f,v+h)));
            nn=N(nn-z*(P.Dot(nn,d-j)/length));
            if(i>0){
                Tri(p,k,d,n,n,nn,m);Tri(d,j,p,nn,nn,n,m);
                Tri(a,j,p,m);Tri(b,k,d,m);
            }
            p=j;k=d;n=nn;
        }
    }
    void Rod(P a,P b,float u,float v,byte m,int steps=9){
        Tube(a,b,Abs(N(b-a).Z)>.85f?Y:Z,u,u,v,v,m,steps);
    }
    void Ball(P c,float s,byte m){Ball(c,X,Y,Z,s,s,s,m,9);}
    void Ball(P c,P x,P y,P z,float sx,float sy,float sz,byte m,int steps=14){
        for(int j=0;j<6;j++){
            float v=-PI/2+PI*j/6,w=v+PI/6;
            P a=default,b=default,n=default,o=default;
            for(int i=0;i<=steps;i++) {
                float u=i*(2*PI/steps);
                P ring=x*(sx*Cos(u))+y*(sy*Sin(u));
                P nr=x*(Cos(u)/sx)+y*(Sin(u)/sy);
                P p=c+ring*Cos(v)+z*(sz*Sin(v)),q=c+ring*Cos(w)+z*(sz*Sin(w));
                P np=N(nr*Cos(v)+z*(Sin(v)/sz)),nq=N(nr*Cos(w)+z*(Sin(w)/sz));
                if(i>0){Tri(a,b,q,n,o,nq,m);Tri(q,p,a,nq,np,n,m);}
                a=p;b=q;n=np;o=nq;
            }
        }
    }
    // Cast metal, fabric and a thin contact edge. All illumination is locked to the camera.
    static readonly P sun=N(new P(.38f,-.82f,.64f));
    static readonly P glint=N(sun+Z);
    static readonly int[] near={-1,1,-W,W,-3,3,-3*W,3*W};
    static readonly int[] far={-12,12,-12*W,12*W,10+10*W,-10+10*W,10-10*W,-10-10*W};
    P Shade(int i){
        byte m=mat[i]; P nn=N(normal[i]);
        P n=new P(P.Dot(nn,screenX),P.Dot(nn,screenY),P.Dot(nn,view));
        if(n.Z<0)n=-n;
        float lit=Sat(P.Dot(n,sun)),rim=Pow(1-n.Z,3);
        float occlusion=0,edge=0,z=depth[i];
        foreach(int d in near){
            if(mat[i+d]==0||z-depth[i+d]>5)edge++;
            else if(depth[i+d]-z>3)occlusion+=.056f;
        }
        foreach(int d in far)if(mat[i+d]!=0&&depth[i+d]>z+5)occlusion+=.032f;
        // Keep a very dark cavity at overlaps. Narrow reflection bands follow the forged normals.
        float ao=Max(.22f,1-1.43f*occlusion);
        bool metal=IsMetal(m);
        float shine=Sat(P.Dot(n,glint));
        float grain=Sin(.51f*z+1.37f*(i%W)+.61f*(i/W));
        float h=metal?Pow(shine,31)*136+Pow(shine,106)*92:Pow(shine,18)*16;
        float skylight=Sat(.22f-.66f*n.Y+.25f*n.X);
        float light=.34f+.73f*lit+.13f*skylight;
        if(metal){
            float reflected=2*n.Y*n.Z;
            light+=.49f*(1-Smooth((reflected+.30f)*6))-.22f+.089f*Cos(17*reflected);
            h+=PowBand(n.X*1.44f+n.Y*.43f-.46f,.086f)*53;
            h+=PowBand(reflected+.74f,.095f)*30;
            if(m==Mail)h*=.22f;
        }
        float torch=Sat(-n.X*.71f-n.Y*.56f-n.Z*.25f);
        P baseColor=Col(Tint(m));
        float scuff=grain*(metal?5:3);
        if(m==Mail)scuff+=14*Cos((i/W)*2.5f)*Sin((i%W)*2.1f);
        P result=baseColor*light+new P(.91f,.968f,1.06f)*(h+rim*(metal?55:22))+new P(5,5,9);
        result+=new P(94,56,21)*(torch*torch*torch*(metal?1:.58f))+new P(11,19,32)*skylight;
        result=(result+new P(scuff))*ao;
        if(m==Edge||m==Azure)result=Col(Tint(m));
        if(m==Blade||m==Blue)result=P.Max(result,baseColor*.72f);
        if(m==Gold||m==Pearl||m==OldGold)result=P.Max(result,baseColor*.45f);
        float ink=Sat((edge-.4f)*.24f);
        return Mix(result,new P(21,17,23),ink*(m==Edge||m==Blade?.32f:.67f));
    }
    static float PowBand(float a,float w)=>Sat(1-Abs(a)/w);
    sealed class Frame {
        public int x,y,w,h,ax,ay,tx,ty,gx,gy;
        public byte[] rgba;
    }
    P tip,hand;
    Frame Finish() {
#if COUNCIL_RIG
        if(exporting)return null;
#endif
        if(l<16||r>=W-16||t<16||b>=W-16||l>=r)throw new Exception("Sprite outside bake bounds");
        int x0=l/AA-1,y0=t/AA-1,w=r/AA-x0+2,h=b/AA-y0+2;
        var data=new byte[w*h*4];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int covered=0;P sum=default;
            for(int j=0;j<AA;j++) for(int k=0;k<AA;k++) {
                int i=((y+y0)*AA+j)*W+(x+x0)*AA+k;
                if(mat[i]==0)continue;
                sum+=Shade(i);covered++;
            }
            if(covered==0)continue;
            sum/=covered;
            int a=(y*w+x)*4;data[a]=Byte(sum.X);data[a+1]=Byte(sum.Y);data[a+2]=Byte(sum.Z);data[a+3]=Byte(255f*covered/(AA*AA));
        }
        P end=Project(tip),start=Project(hand);
        return new Frame{w=w,h=h,ax=size/2-x0,ay=size/2-y0,tx=(int)Round((end.X-mid)/AA),ty=(int)Round((end.Y-mid)/AA),
            gx=(int)Round((start.X-mid)/AA),gy=(int)Round((start.Y-mid)/AA),rgba=data};
    }
    // Weighted two-bone chains. The bend plane is supplied by the pose.
    static P Joint(P a,P end,P pole,float upper,float lower) {
        P axis=N(end-a);float d=Max(.01f,P.Distance(a,end));
        float u=Math.Clamp((upper*upper-lower*lower+d*d)/(2*d),0,upper);
        return a+axis*u+N(pole-axis*P.Dot(axis,pole))*Sqrt(Max(0,upper*upper-u*u));
    }
    void Leg(P hip,P foot,float yaw,int side) {
        P front=F(yaw),outward=F(yaw+90)*side;
        P ankle=foot+Z*7;
        P knee=Joint(hip,ankle,front+outward*.36f,34,33);
        P u=N(knee-hip),v=N(ankle-knee);
        Ball(foot+Z*3+front*4,front,outward,Z,12,6.4f,3.7f,Hide);
        Tube(foot+Z*1+front*4,foot+Z*2.7f+front*4,front,12,6.7f,12,6.6f,Black);
        for(int i=0;i<4;i++){
            P p=foot+Z*(5.45f-.38f*i)+front*(3.3f*i+1);
            Tube(p-front*1.65f,p+front*1.55f,Z,4.7f-i*.53f,6.1f-i*.42f,3.9f-i*.47f,5.75f-i*.51f,i==3?Steel:Iron);
            Rod(p-outward*(5.45f-i*.45f)+Z*(3.75f-.5f*i),p+outward*(5.45f-i*.45f)+Z*(3.75f-.5f*i),.44f,.44f,i==3?Bronze:Steel);
        }
        Tube(hip,knee,front,10,9.6f,6.8f,6.8f,Black);
        Tube(hip+u*7,knee-u*4,front,10.2f,9,7.8f,7.2f,Iron,14,.065f);
        Rod(hip+u*14,hip+u*16,9.55f,9.22f,Hide);
        Tube(knee,ankle-v*1,front,7.3f,7.7f,5.2f,4.5f,Steel,14,.12f);
        Rod(knee+v*5,knee+v*7,7.85f,7.61f,Bronze);
        Rod(ankle-v*5,ankle-v*2,6.1f,6,Iron);
        Rod(ankle-v*3,ankle-v*2,6.45f,6.45f,Bronze);
        P p1=knee+front*7,p2=ankle+front*5;
        P fin=knee+outward*6+front*5;
        Lock(fin-v*5,fin+front*4+outward*5,fin-v*10+outward*4,front,outward,2.45f,Steel,Latten);
        Rod(p1+outward*3.8f,p2+outward*2,.67f,.39f,Bronze);
        Rod(p1,p2,1.25f,.7f,Rim,6);
        Ball(knee,front,outward,Z,7.54f,7.65f,7.41f,Black,12);
        // The hinged knee plate has an embossed rib over a padded joint.
        P Poleyn(float x,float t){
            float a=(x*2-1)*1.62f,b=Abs(x*2-1);
            return knee+Z*((.5f-t)*(22-11*b)+1-b*2)
                +front*(Cos(a)*(8.8f+Sin(t*PI)*1.95f+1.96f*Exp(-b*6)))
                +outward*(Sin(a)*(8.21f+1.27f*Sin(t*PI)));
        }
        SkinGrid(16,8,Poleyn,Smoked);
        Cord(x=>Poleyn(x,.06f),Latten,.55f,.55f,16);
        Cord(x=>Poleyn(x,.96f),Bronze,.61f,.61f,16);
        Cord(t=>Poleyn(.5f,t)+front*.18f,Steel,.83f,.43f,8);
        Ball(Poleyn(.84f,.52f),1.28f,OldGold);
        for(int j=0;j<2;j++){
            P q=knee+v*(12+9*j);
            Rod(q,q+v*2,7.36f-j*.8f,7.23f-j*.8f,Hide,14);
            Ball(q+v+outward*(7.09f-j*.74f),1.17f,Bronze);
        }
    }
    void Arm(P top,P palm,P front,P side,bool weapon){
        P elbow=Joint(top,palm,-front*.5f+side*.88f-Z*.84f,20.7f,20.8f);
        P u=N(elbow-top),v=N(palm-elbow);
        Rod(top,elbow,7,5.9f,Black);
        for(int j=0;j<3;j++){
            P c=top+u*(6.5f+j*3.6f);
            Rod(c,c+u*3.7f,8.4f-j*.64f,8.1f-j*.64f,j==0?Steel:Iron,12);
            Rod(c+u*3.45f,c+u*4,8.25f-j*.64f,8.24f-j*.64f,j==0?Gold:Steel,12);
        }
        Ball(elbow,6.27f,Smoked);
        Rod(elbow+side*3,elbow+side*6.8f,5.34f,3.8f,Oxide,8);
        Rod(elbow+side*6.78f,elbow+side*9,3.84f,.73f,Latten,8);
#if COUNCIL_RIG
        Part(weapon?4:6,elbow);
#endif
        Rod(elbow,palm,5.7f,4.5f,Hide);
        Vambrace(elbow,palm,side,true);
        Glove(palm,v,side,Steel);
#if COUNCIL_RIG
        Part(weapon?3:5,top);
#endif
        Pauldron(top+side*1.8f,front,side,Z);
    }
    void Body(P hips,P chest,P front,P side,P up){
        Tube(hips, chest, front,12,15,13.8f,19.8f,Black);
        for(int i=0;i<4;i++){
            P p=hips+up*(4+i*4.6f);
            Tube(p,p+up*5.1f,front,13.35f+i*.61f,16+i*.8f,12.9f+i*.61f,15.85f+i*.8f,Iron,16,.052f);
            Tube(p,p+up*.7f,front,13.8f+i*.61f,16.28f+i*.8f,13.78f+i*.61f,16.27f+i*.8f,i==0?Bronze:Steel,16);
        }
        P waist=hips+up*7;
        Tube(waist-up*2,waist+up*2,front,14.9f,17.8f,14.8f,17.8f,Hide,16);
        Tube(waist+up*1.7f,waist+up*2.4f,front,15,18,15,18,Bronze,16);
        Ball(waist+front*15,front,side,up,2.2f,4.4f,3.6f,Gold);
        Ball(waist+front*16,1.87f,Red);
        foreach(int sign in new[]{-1,1}){
            P axis=side*sign;
            for(int j=0;j<3;j++){
                P p=hips+axis*(9+j*1.45f)-up*(2+j*5);
                Tube(p,p-up*5.1f,front,12.6f,8.75f,14,9.4f,j==0?Steel:Iron,14,.08f);
                Tube(p-up*4.5f,p-up*5.45f,front,14,9.45f,14,9.5f,j==2?Bronze:Steel,14);
                Ball(p+front*12+axis*3,1,Gold);
            }
        }
        Ball(chest-up*6,front,side,up,14,18,15,Mail,18);
        Gorget(hips,chest,front,side,up);
        Tube(chest+up*2,chest+up*8,front,15.3f,16.6f,9.9f,11.6f,Red);
        Tube(chest+up*6,chest+up*9,front,12.6f,13.4f,9.6f,11.8f,Fold);
        foreach(int sign in new[]{-1,1}){
            P clasp=chest+front*11.1f+side*sign*12+up*3;
            Ball(clasp,3.32f,Bronze);Ball(clasp+front*1.8f,2.05f,Gold);
        }
    }
    void Helm(P p,float yaw,float nod,float lag,float flow,float bob) {
        P f=Dir(yaw,-nod),s=F(yaw+90),u=Normal(f,s);
        Ball(p-f*.8f,f,s,u,10.98f,10.18f,13.27f,Smoked,20);
        Tube(p-u*13,p-u*4,f,10,11.18f,11.2f,10.5f,Mail,22);
        Visor(p,f,s,u);
        Rod(p+u*12,p+u*16,3.86f,2.94f,Bronze,14);
        Rod(p+u*15,p+u*16,3.56f,3.26f,OldGold,12);
        Plume(p+u*15,yaw,lag,flow,bob,s);
    }
    void Mantle(P neck,float chest,float lag,float sway,float flow,float t)=>BlackBanner(neck,chest,lag,sway,flow,t);
    void Sword(P palm,P dir,P axis){
        P side=Normal(dir,axis),flat=Normal(side,dir);
        hand=palm;
        P guard=palm+dir*8,heel=palm-dir*15,root=guard+dir*3;
        tip=palm+dir*86;
        Rod(heel,guard,1.7f,1.55f,Hide);
        for(int k=0;k<5;k++)Rod(heel+dir*(k*2),heel+dir*(k*2+.75f),1.86f,1.86f,Bronze,7);
        Ball(heel,3.15f,Gold);
        Rod(guard-dir*2,guard+dir*4,3.8f,3.18f,Bronze);
        for(int i=-1;i<=1;i+=2) {
            P end=guard+side*i*14-dir*4.6f;
            Lock(guard+side*i*3,guard+side*i*10+dir*3,guard+side*i*18-dir*7,dir,flat,2.2f,Latten,Steel);
            Rod(root+flat*2*i,root+dir*58+flat*1.6f*i,1,.17f,Smoked);
            Rod(guard,end,2.56f,1.55f,Gold);Ball(end,1.88f,Bronze);
            P a=root+side*(4.62f*i),b=tip-dir*10+side*(2.7f*i);
            Rod(a,b,.67f,.52f,Edge,6);
            Rod(b,tip,.52f,.08f,Edge,6);
            for(int j=-1;j<=1;j+=2){
                P h=root+flat*(1.9f*j),e=tip-dir*10+flat*(1.12f*j);
                Quad(a,b,e,h,i*j>0?Blade:Blue);
                Tri(b,e,tip,i*j>0?Edge:Blade);
                Rod(h,e,.59f,.16f,Rim,6);
                Ball(guard+flat*j*2.7f,1.58f,Red);
            }
        }
        if(Abs(P.Distance(palm,tip)-86)>.002f)throw new Exception("Blade length");
    }
    // Support frames share the attack rig. The stride wraps, dash ends in cut 3's
    // exact entry pose, spell and recoil return to guard without changing the weapon.
    const int steps=24,dodges=10,pulses=12,hits=8;
    // Keep the same guard through rest, running, and the ends of the four cuts.
    // Elevation already tilts the blade upward in the .68-pitch projection.
    const float guardLift=15,guardAngle=2,guardYaw=12,guardArm=-9,guardReach=26;
    static P Foot(float phase,int sign,bool sprint=false){
        float v=phase+(sign<0?.5f:0); v-=Floor(v);
        // The planted foot covers the same distance as the root, in reverse.
        float reach=sprint?27:23,stride=sprint?172:152;
        float x=reach-v*stride,h=0;
        if(v>.34f){
            float f=(v-.34f)/.66f;
            x=Mix(reach-.34f*stride,reach,Smooth(f))-(sprint?18:16)*Sin(f*2*PI);
            h=Sin(PI*f)*(15+8*Cos(PI*f));
        }
        return new P(x,sign*8,h);
    }
    Frame Movement(int yaw,int n,bool sprint=false){
        bool run=n<steps,dodge=!run&&n<steps+dodges;
        bool casting=n>=steps+dodges&&n<steps+dodges+pulses;
        float phase=run?n/(float)steps:dodge?(n-steps)/(float)(dodges-1):
            casting?(n-steps-dodges)/(float)(pulses-1):(n-steps-dodges-pulses)/(float)(hits-1);
        if(!run&&!dodge&&(phase<=0||phase>=1))return Draw(0,yaw,-1);
        if(dodge&&phase==1)return Draw(3,yaw,-1);
        Camera(yaw);
        float beat=Cos(2*PI*phase),bounce=-Cos(4*PI*(phase-.13f));
        float strike=run?0:Sin(PI*Pow(phase,.66f)),d=Smooth(phase);
        float twist=run?8+beat*18:dodge?10-32*strike:casting?10+strike*35:10-strike*25;
        float hipTurn=run?-beat*14:twist*.47f-8;
        float bend=run?(sprint?25:17)+2*bounce:dodge?Mix(22,44,d)+11*strike:6+strike*(casting?7:-21);
        P axis=Dir(twist,90-bend),front=Dir(twist,-bend),side=F(twist+90);
        float z=run?67+bounce*3:dodge?Mix(63,54,d)-6*strike:68-strike*(casting?5:9);
        P hips=new P(dodge?5*strike:run?0:casting?strike*4:-7*strike,6*Sin(hipTurn*deg),z);
        P chest=hips+axis*37;
        foreach(int k in new[]{-1,1}){
            P foot=run?Foot(phase,k,sprint):new P(-k*10,12*k,0);
            if(dodge)foot+=new P((k<0?14:-19)*d,k*(2*strike),k<0?strike*8:0);
            P root=hips+F(hipTurn+90)*9*k;
            float dist=P.Distance(root,foot+Z*7);
            if(dist>66)foot=root+N(foot+Z*7-root)*66-Z*7;
            Leg(root,foot,k*(run?9:19)+hipTurn*.29f,k);
        }
        Body(hips,chest,front,side,axis);
        float lag=run?8+Cos(2*PI*(phase-.18f))*17:twist;
        float wave=run?Sin(2*PI*phase):strike;
        float flow=run?.48f+.08f*bounce:dodge?.75f+.25f*d:.12f+strike*.44f;
        Mantle(chest+axis*4,twist*.63f,lag*.55f,wave*6,flow,wave*.75f);
#if COUNCIL_RIG
        Part(2,chest+Z*8);
#endif
        Helm(chest+Z*18+front*3+axis*2,twist*.32f,run?5+bounce*3:dodge?12:4+strike*(casting?-14:21),lag*.82f,flow,wave*3);
        P right=chest+side*20,left=chest-side*20;
        P other=left+Dir(twist-27,-48)*27;
        P palm=right+Dir(guardArm,-10)*guardReach;
        float angle=guardAngle,slope=guardLift;
        if(run){
            palm=right+Dir(-3,(sprint?-29:-21)-beat*8)*29;
            other=left+Dir(-25,-47+beat*42)*30;
            angle=guardAngle+beat*1.5f;slope=(sprint?9:12)-beat*2;
        }else if(dodge){
            other-=front*26*strike;
            palm=right+Dir(Mix(guardArm,-40,d),Mix(-10,-28,d)-14*strike)*Mix(guardReach,32,d);
            angle=Mix(guardAngle,-63,d);slope=Mix(guardLift,-6,d);
        }else if(casting){
            other=left+Dir(-15,-48+56*strike)*(27+14*strike);
            palm=right+Dir(Mix(guardArm,48,strike),-10+24*strike)*Mix(guardReach,34,strike);
            angle=Mix(guardAngle,70,strike);slope=Mix(guardLift,77,strike);
        }else{
            other+=front*7*strike+Z*14*strike;
            palm+=side*8*strike-front*13*strike;
            angle=Mix(guardAngle,45,strike);slope=Mix(guardLift,-13,strike);
        }
        Arm(left,other,front,-side,false);Arm(right,palm,front,side,true);
        Sword(palm,Dir(angle,slope),Dir(angle,slope+90)*.32f+F(angle+90));
        return Finish();
    }


    // Keys are expressed relative to contact. -1 guard, 0 first sweep, 1 last sweep, 2 guard.
    // Keep a continuous velocity through the middle of the swing.
    static float Keys(float t,float ready,float wind,float center,float follow,float back) {
        if(t<=0)return Mix(ready,wind,Smooth(t+1));
        if(t<=1) {
            float k=Smooth(t);
            return Mix(wind,follow,k)+(center-(wind+follow)*.5f)*4*k*(1-k);
        }
        return Mix(follow,back,Smooth(t-1));
    }
    // The finishing guard of each slash is also the starting guard of the next.
    static float Guard(int a,float t,int property) {
        int from=a==1?1:a==2?2:0,to=a<2?a+1:a==3?2:0;
        int stance=t<.5f?from:to;
        float idle=property==0?guardAngle:property==1?guardLift:property==2?guardYaw:guardArm;
        float angle=stance==1?(property==0?38:property==1?-4:property==2?23:24):
                    stance==2?(property==0?-42:property==1?29:property==2?-42:-42):idle;
        return Mix(angle,idle,Smooth(t-2));
    }
    static float BodyYaw(int a,float t){
        float u=t+.23f*Smooth(t+1)*Smooth(2-t);float start=Guard(a,-1,2),end=Guard(a,Max(t,1),2);
        return a switch{
            0=>Keys(u,start,-68,2,51,end),
            1=>Keys(u,start,51,-19,-80,end),
            2=>Keys(u,start,-61,2,67,end),
            _=>Keys(u,10,-83,-19,53,end)
        };
    }
    Frame Draw(int a,int yaw,float time){
        Camera(yaw);
        bool heavy=a==2,dash=a==3,backhand=a==1;
        float t=time;
        float u=Smooth(t),w=Smooth(t+1),relax=Smooth(t-1);
        float arc=new[]{1.25f,1.51f,2.05f,1.84f}[a]/deg*(backhand?-1:1);
        float angle=t<0?Mix(dash?-63:Guard(a,t,0),-arc,w):t<1?Mix(-arc,arc,u):Mix(arc,Guard(a,t,0),relax);
        float lift=a switch{
            0=>Keys(t,guardLift,39,4,-17,Guard(a,Max(t,1),1)),
            1=>Keys(t,-4,-13,1,27,Guard(a,Max(t,1),1)),
            2=>Keys(t,29,67,4,-15,guardLift),
            _=>Keys(t,-6,-11,1,21,Guard(a,Max(t,1),1))
        };
        float load=w*(1-relax),lead=Weight(t,-.16f,.7f)*(1-Weight(t,1.15f,1.98f));
        float flow=dash?Mix(1,.12f,Smooth((t-.4f)/1.6f)):.12f+load*.15f+lead*.24f;
        float sway=(BodyYaw(a,t-.5f)-BodyYaw(a,t))*load;
        float yawBody=BodyYaw(a,t);
        float yawHip=BodyYaw(a,t+.10f*load)*.63f-8;
        float bend=heavy?Keys(t,6,-9,24,37,6):dash?Keys(t,44,49,35,20,6):Keys(t,6,-5,23,20,6);
        float squat=heavy?Keys(t,0,4,8,14,0):dash?Keys(t,14,16,13,8,0):Keys(t,0,5,6,8,0);
        P hips=new P((heavy?24:22)*lead-9*load,6*Sin(yawHip*deg),68-squat);
        P axis=Dir(yawBody,90-bend),front=Dir(yawBody,-bend),side=F(yawBody+90);
        P chest=hips+axis*37;
        float shift=lead*(dash?17:15);
        float stomp=Sat((t+.85f)/1.03f),drag=Sat((t-.35f)/1.12f);
        float slide=Weight(t,1.25f,2);
        int footSide=backhand?1:-1;
        foreach(int k in new[]{-1,1}){
            bool forward=k==footSide;
            float xx=k*-10+(forward?shift+11*Smooth(stomp)*(1-slide):(-12*load+4*lead));
            float yy=k*(12+load*(heavy?8:4));
            float liftFoot=forward?6*Sin(stomp*PI)+3*Sin(slide*PI):4*Sin(drag*PI);
            if(dash)xx+=(forward?14:-19)*(1-Weight(t,-.1f,1.1f));
            P ankle=new P(xx,yy,liftFoot);
            P root=hips+F(yawHip+90)*9*k;
            if(P.Distance(root,ankle+Z*7)>66)ankle=root+N(ankle+Z*7-root)*66-Z*7;
            Leg(root,ankle,k*Mix(19,forward?9:31,load)+yawHip*.29f,k);
        }
#if COUNCIL_RIG
        Part(1,hips);
#endif
        Body(hips,chest,front,side,axis);
#if COUNCIL_RIG
        Part(8,chest);
#endif
        float delayed=Mix(yawBody,BodyYaw(a,t-.39f),load);
        Mantle(chest+axis*4,Math.Clamp(yawBody*.68f,-50,50),delayed*.55f,sway*.39f,flow,load*t);
        float nod=heavy?Keys(t,4,-21,19,27,4):dash?Keys(t,12,15,12,7,4):4+lead*9;
#if COUNCIL_RIG
        Part(2,chest+Z*8);
#endif
        Helm(chest+Z*18+front*3+axis*2,yawBody*.32f,nod,delayed*.82f,flow,Sin(t*3)*3*load);
        P weaponDir=Dir(angle,lift);
        P rs=chest+side*20,ls=chest-side*20;
        // Right hand leads the cutting edge. The left hand closes on the lower grip on the heavy cut.
        float ext=Keys(t,a==0?guardReach:23,24,40,30,heavy?guardReach:23);
        float off=Keys(t,a==0?-10:-25,-18,-7,-23,heavy?-10:-25);
        float armAngle=Mix(dash&&t<0?-40:Guard(a,t,3),angle*(backhand?.79f:.85f)-9,load);
        if(dash){off=Keys(t,-28,-39,-16,5,-25);ext=Keys(t,32,36,41,38,23);}
        if(backhand)off=Keys(t,-25,-33,3,4,-25);
        // The optional relaxation tail must reach exactly the idle hand, even after a dash.
        ext=Mix(ext,guardReach,Smooth(t-2));off=Mix(off,-10,Smooth(t-2));
        P palm=rs+Dir(armAngle,off)*ext;
        P freeHand=ls+Dir(yawBody-27,-48)*27;
        float balance=load*(backhand?-1:1);
        freeHand-=front*15*lead+side*balance*6;
        if(heavy){
            float closing=Weight(t,-1,-.14f)*(1-Weight(t,1.06f,1.92f));
            P goal=chest+F(yawBody+10)*Keys(t,23,14,32,27,23)+Z*Keys(t,-13,35,-2,-18,-13);
            P center=goal+weaponDir*4;
            for(int j=0;j<3;j++){
                if(P.Distance(rs,center)>41.5f)center=rs+N(center-rs)*41.5f;
                P lt=center-weaponDir*9;
                if(P.Distance(ls,lt)>41.5f)center=ls+N(lt-ls)*41.5f+weaponDir*9;
            }
            palm=Mix(palm,center,closing);
            freeHand=Mix(freeHand,center-weaponDir*9,closing);
        }
#if COUNCIL_RIG
        Part(5,ls);
#endif
        Arm(ls,freeHand,front,-side,false);
#if COUNCIL_RIG
        Part(3,rs);
#endif
        Arm(rs,palm,front,side,true);
#if COUNCIL_RIG
        Part(7,palm);
#endif
        Sword(palm,weaponDir,Dir(angle, lift+90)*.32f+F(angle+90));
        return Finish();
    }
    // Export tightly cropped RGBA sprites, plus their foot, grip and blade markers.
    static readonly int[,] counts={{4,10,10},{5,11,11},{10,15,15},{3,13,13}};
    static void U32(Stream s,uint v) {Span<byte> n=stackalloc byte[4];BinaryPrimitives.WriteUInt32BigEndian(n,v);s.Write(n);}
    static void Chunk(Stream s,string tag,byte[] bytes){
        U32(s,(uint)bytes.Length);uint crc=uint.MaxValue;
        foreach(byte[] a in new[]{System.Text.Encoding.ASCII.GetBytes(tag),bytes}){
            s.Write(a,0,a.Length);
            foreach(byte val in a){crc^=val;for(int k=0;k<8;k++)crc=(crc>>1)^((crc&1)==1?0xedb88320u:0u);}
        }
        U32(s,~crc);
    }
    static void Save(string file,byte[] data,int w,int h){
        using var s=File.Create(file);
        s.Write(new byte[]{137,80,78,71,13,10,26,10});
        using var ih=new MemoryStream();U32(ih,(uint)w);U32(ih,(uint)h);ih.Write(new byte[]{8,6,0,0,0});
        Chunk(s,"IHDR",ih.ToArray());
        using var mem=new MemoryStream();
        using(var compressed=new ZLibStream(mem,CompressionLevel.Fastest,true)){
            for(int y=0;y<h;y++){
                compressed.WriteByte(0);
                compressed.Write(data,y*w*4,w*4);
            }
        }
        Chunk(s,"IDAT",mem.ToArray());Chunk(s,"IEND",Array.Empty<byte>());
    }
    static void Blit(Frame f,int x,int y,byte[] colors,int w){
        for(int k=0;k<f.h;k++)Buffer.BlockCopy(f.rgba,k*f.w*4,colors,((k+y)*w+x)*4,4*f.w);
    }
    static void Sheet(string path,Frame[] frames){
        const int width=4096,gap=6;
        int x=gap,y=gap,high=0;
        foreach(var f in frames.OrderByDescending(j=>j.h)){
            if(x+f.w+gap>width){y+=high+gap;x=gap;high=0;}
            f.x=x;f.y=y;x+=f.w+gap;high=Math.Max(high,f.h);
        }
        int height=(y+high+gap+3)/4*4;
        if(height>4096)throw new Exception("Sheet too high: "+height);
        var rgba=new byte[width*height*4];
        foreach(var f in frames)Blit(f,f.x,f.y,rgba,width);
        Save(path+".png",rgba,width,height);
        Console.WriteLine(Path.GetFileName(path)+" "+frames.Length+" poses "+width+"x"+height);
    }
    static void Contact(string path,Frame[] frames,int cols){
        const int width=394,height=416;
        int w=cols*width,h=height*(frames.Length/cols);
        var rgba=new byte[w*h*4];
        for(int i=0;i<frames.Length;i++){
            Frame f=frames[i];Blit(f,(i%cols)*width+width/2-f.ax,(i/cols)*height+262-f.ay,rgba,w);
        }
        Save(path,rgba,w,h);
    }
    public static void Run(string dir,bool preview){
        Directory.CreateDirectory(dir);
        var settings=new ParallelOptions{MaxDegreeOfParallelism=Math.Min(8,Environment.ProcessorCount)};
        if(preview){
            var samples=new Frame[24];
            Parallel.For(0,24,settings,i=>samples[i]=new SwordBake().Draw(i/6,i%6==1?45:0,new[]{-1f,0,.36f,.58f,.97f,2f}[i%6]));
            Contact(Path.Combine(dir,"preview.png"),samples,6);
            return;
        }
        BakeField(dir,settings);
        using var book=new BinaryWriter(File.Create(Path.Combine(dir,"SwordFrames.bytes")));
        book.Write(0x31535744);book.Write(density);
        for(int a=0;a<5;a++){
            bool support=a==4;
            int wind=support?steps:counts[a,0],cut=support?dodges:counts[a,1],settle=support?pulses:counts[a,2];
            int n=wind+cut+settle+(support?hits:a==2?1:9);
            var all=new Frame[8*n];
            Parallel.For<SwordBake>(0,all.Length,settings,()=>new SwordBake(),(i,_,worker)=>{
                int k=i%n;
                float phase=k<=wind?k/(float)wind-1:k<=wind+cut?(k-wind)/(float)cut:k<=wind+cut+settle?1+(k-wind-cut)/(float)settle:2+(k-wind-cut-settle)/8f;
                all[i]=support?worker.Movement(i/n*45,k):worker.Draw(a,i/n*45,phase);
                return worker;
            },_=>{});
            Sheet(Path.Combine(dir,"Sword"+a),all);
            book.Write(wind);book.Write(cut);book.Write(settle);book.Write(n);
            foreach(var f in all)foreach(int val in new[]{f.x,f.y,f.w,f.h,f.ax,f.ay,f.tx,f.ty,f.gx,f.gy})
                book.Write(checked((short)val));
        }
    }
}
