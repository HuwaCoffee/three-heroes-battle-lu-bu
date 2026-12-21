public sealed partial class SwordBake
{
    // White Salt Ford. X forward, Y right, Z up.
    int role=-1;
    static readonly int[][] swatches={
        new[]{0,0x423c38,0x81766b,0xffd7ad,0xa87344,0xfac583,0x513226,0x211c21,0x832f21,0x331e1c,0xae5632,0xdeb778,0xffbd55,0xd2c1ac,0x917464,0x2b2724,0xffde89},
        new[]{0,0x332e47,0x68597b,0xbfb0cb,0x937049,0xe8c883,0x433044,0x1b1424,0x443358,0x21192c,0x835981,0xc5a3de,0xc1a1ff,0xc7a4ff,0x6a438d,0x1e1826,0xfaddff},
        new[]{0,0x374048,0x727d83,0xc7d1c9,0xa17a42,0xf4cd76,0x513e31,0x221f24,0x766036,0x392c26,0xc49d5c,0xf2cc81,0xffb14c,0xdce3e4,0x698697,0x24252a,0xffcf63}
    };
    int[] Palette=>dyes??(role<0?colors:swatches[role]);
    void Tattered(P p,P f,P s,float len,float wave){
        // Tapered strips with an uneven fringe. Longer on the caster's back.
        P cloth(float a,float t){
            float curl=Cos(a*12+.4f*t);
            float tail=len*(1-.13f*a*a-.075f*Cos(10*a)+.05f*Sin(18*a));
            return p-f*(13+12*t+5*Sin(t*PI)+curl*2+t*t*wave*8)
                   +s*(a*(17+11*t)+6*wave*t*t)-Z*((tail+curl*2)*t);
        }
        for(int k=0;k<20;k++){
            float u=k*.1f-1,v=u+.1f;
            for(int i=0;i<6;i++){
                float a=i/6f,b=(i+1)/6f;
                P c=cloth(u,b),d=cloth(v,b);
                Quad(cloth(u,a),cloth(v,a),d,c,k%5==1?Fold:k%5==0?Silk:Red);
                if(i==5&&k%3!=0)Rod(c,d,.56f,.39f,Bronze,5);
            }
        }
    }
    void Mask(P p,P f,P s){
        P U=Normal(f,s);
        // Shared dark face and a pair of hot eye slits.
        Ball(p,f,s,U,11,11,14,Black);
        for(int k=-1;k<=1;k+=2){
            P cheek=p+f*10+s*k*7-U*3;
            Lock(cheek+s*k*3,cheek+f*4-U*4,cheek-s*k*2-U*15,s*k,f,3.8f,Iron,Smoked);
            Rod(cheek+U*3,cheek-U*9-s*k*3,.74f,.41f,Bronze);
        }
        if(role==0){
            for(int k=-1;k<=1;k+=2){
                P ha=p-f*6+s*k*9+U*6;
                Cord(t=>ha-f*t*12+s*k*12*t+U*18*t*t,Bone,3.32f,.08f,6,7);
            }
            Tube(p+U*2,p+U*12,f,16,15,6,6,Iron,16,.09f);
            Tube(p+U*1,p+U*3,f,17,16,16,15,Bronze,16);
            Tube(p+U*3,p+U*4,f,16.5f,15.5f,16,15,Steel,16);
            Rod(p+U*11,p+U*21,4,0.14f,Bronze);
            for(int i=0;i<5;i++){
                P d=f*Cos(2*PI*i/5)+s*Sin(2*PI*i/5);
                Rod(p+d*9+U*8,p+d*17+U*15,1.7f,.08f,Steel);
            }
            Tube(p-U*10,p-U*3,f,9.8f,11,11.2f,11,Iron,10);
            for(int j=-2;j<=2;j++)Rod(p+f*11+s*j*2-U*3,p+f*10+s*j*2-U*10,.6f,.4f,Bronze,5);
        }else if(role==1){
            Tube(p-U*12-f*4,p+U*6-f*3,f,13.5f,17,13.5f,14.5f,Red,12,.15f);
            Tube(p+U*6-f*3,p+U*16-f*12,f,13.5f,14.5f,7,8,Red,12,.15f);
            Tube(p+U*16-f*12,p+U*19-f*29,s,7,6,0.6f,1,Fold,12);
            Ball(p+f*5-U*2,f,s,U,9.5f,10.8f,12,Black);
            for(int i=-1;i<=1;i+=2){
                P a=p+f*13+U*9,b=p+f*8+s*i*12-U*4,c=p+f*2+s*i*16-U*18;
                Quad(a,b,p-f*6+s*i*12+U*8,p+U*16-f*10,Red);
                Tri(b,c,p-f*6+s*i*14+U*7,Silk);
                Rod(a,b,1.25f,1.5f,Bronze);Rod(b,c,1.5f,.6f,Bronze);
            }
            for(int j=-2;j<=2;j++){
                var tip=p+U*(22+5*(2-Abs(j)))+s*j*8-f*12;
                Rod(p+s*j*6+U*9,tip,2.4f,.11f,Latten,6);
            }
            Ball(p+U*19-f*29,2.1f,Gold);
        }else{
            for(int j=0;j<9;j++){
                var a=p-f*7+s*(j-4)*2.5f+U*15;
                Lock(a,a+U*17-f*7,a-f*(24+5*Noise1(j))+U*12,s,U,2.7f,Red,Fold);
            }
            // Ribbed bell helmet.
            Tube(p+U,p+U*18,f,14,14,10,10,Iron,16,.14f);
            Tube(p+U*18,p+U*20,f,11,11,5,5,Bronze,16);
            Rod(p+U*20,p+U*24,3,4,Gold);
            for(int j=0;j<12;j++){
                P d=f*Cos(j*PI/6)+s*Sin(j*PI/6);
                Rod(p+U+d*14,p+U*18+d*10,.93f,1.1f,j%2==0?Gold:Bronze);
            }
            Tube(p-U*2,p+U*4,f,18,18,14,14,Steel,20);
            Tube(p-U*3,p-U,f,18.3f,18.3f,17.8f,17.8f,Gold,20);
            Tube(p-U*14,p-U*9,f,14,15,13.2f,12,Red);
        }
        float h=role==2?-6:-1;
        for(int i=-1;i<=1;i+=2){
            P a=p+f*(role==1?14.7f:11.2f)+U*h;
            Rod(a+s*i*1.6f,a+s*i*6+U*1.5f,1.28f,.82f,Edge);
        }
    }
    void RoundShield(P center,P n,P s){
        P u=Normal(n,s);
        Tube(center-n*3,center+n*2,s,23,23,24,24,Bronze,16);
        Tube(center+n*2,center+n*5,s,23.7f,23.7f,21.4f,21.4f,Iron,16);
        Tube(center+n*5,center+n*6,s,20.5f,20.5f,20,20,Red,16);
        for(int i=0;i<12;i++){
            P d=s*Sin(PI*i/6)+u*Cos(PI*i/6);
            Ball(center+n*5+d*22,1.25f,Gold);
            if(i%3==0)Rod(center+n*6,center+n*6+d*18,3,.4f,Gold);
        }
        for(int j=0;j<8;j++){
            float a=j*PI/4;
            P d=s*Sin(a)+u*Cos(a),z=Normal(d,n);
            Lock(center+n*6,center+n*9+d*14,center+n*7+d*20,z,n,2.9f,Latten,Smoked);
        }
        Ball(center+n*6,n,s,u,6,9,9,Bronze,12);
        Rod(center+n*10,center+n*18,4,.35f,Rim);
    }
    void Cleaver(P palm,P v,P blade){
        hand=palm;
        P outwards=Normal(v,blade),d=Normal(outwards,v);
        P head=palm+v*44;
        tip=head+d*25;
        Rod(palm-v*13,head+v*11,2.2f,1.6f,Hide);
        Rod(palm-v*13,palm-v*9,3.2f,3.1f,Bronze);
        Rod(head-v*8,head+v*8,4.1f,4.1f,Gold);
        Rod(head-d*5,head-d*16,4,.1f,Steel);
        for(int k=-1;k<=1;k+=2){
            P a=head+v*8+outwards*k*3,b=head-v*7+outwards*k*3;
            P c=head+d*21-v*17+outwards*k*1.45f,e=head+d*20+v*15+outwards*k*1.45f;
            P m=head+d*25;
            Quad(a,b,c,e,Steel);Tri(c,e,m,Blade);
            Tri(a,head+d*23+v*20,e,Blue);
            Rod(c,m,1.1f,1,Blade);Rod(e,m,1,1.1f,Blade);
            Rod(a,e,1.6f,1,Gold);
        }
        Quad(head-v*7+outwards*3,head-v*7-outwards*3,head+d*21-v*17-outwards*1.45f,head+d*21-v*17+outwards*1.45f,Iron);
    }
    void Beacon(P palm,P v,P s,float cast){
        hand=palm;
        P crown=palm+v*44;tip=crown;
        Rod(palm-v*55,crown,1.65f,1.7f,Hide);
        Rod(palm-v*56,palm-v*49,2.3f,2,Bronze);
        Rod(crown-v*16,crown-v*11,3.9f,3.2f,Gold);
        for(int j=-1;j<=1;j+=2){
            P a=crown-v*13,b=crown+s*j*12,c=crown+s*j*10+v*10,d=crown+s*j*4+v*19;
            Rod(a,b,2.3f,2.4f,Bronze);Rod(b,c,2.4f,1.9f,Gold);Rod(c,d,1.9f,.17f,Rim);
            Rod(b,b+s*j*8+v*9,1.8f,.3f,Bronze);
        }
        Ball(crown+v*2,6+2*cast,Blade);
        Ball(crown+v*2+Normal(s,v)*4,3+2*cast,Edge);
    }
    void Spear(P back,P dir,P edge,float move){
        hand=back;
        P baseP=back+dir*81;tip=baseP+dir*33;
        P s=Normal(dir,edge),u=Normal(s,dir);
        Rod(back-dir*48,baseP,2.35f,1.93f,Hide);
        Rod(back-dir*49,back-dir*42,3.75f,3,Bronze);
        Rod(baseP-dir*8,baseP,4,4.5f,Gold);
        for(int i=-1;i<=1;i+=2){
            P outP=baseP+dir*9+u*i*8;
            Rod(outP,tip,.7f,.18f,Blade);
            for(int j=-1;j<=1;j+=2){
                P midP=baseP+dir*10+s*j*4;
                Tri(outP,midP,tip,i*j>0?Blue:Blade);
                Tri(baseP,outP,midP,Iron);
            }
            P end=baseP-dir*4+u*i*14;
            Rod(baseP,end,2,1,Gold);
            Rod(end,end-dir*5,1,.16f,Rim);
        }
        P p=baseP-dir*6,q=p-dir*19-Z*7+s*4,r=q-dir*17-Z*(11-8*move)-s*4;
        Quad(p,p-Z*10,q-Z*10,q,Red);
        Tri(q,q-Z*10,r,Silk);Rod(p,q,.75f,.54f,Gold);
    }
    Frame SentryPose(int id,int yaw,int key){
        role=id;Camera(yaw);
        bool walk=key>=14,hurt=key==13;
        float phase=walk?(key-14)/8f:0,beat=walk?Cos(phase*2*PI):0;
        float wind=(walk||hurt)?0:Weight(key,0,4)*(1-Weight(key,4,7));
        float strike=(walk||hurt)?0:Weight(key,4,7)*(1-Weight(key,8,12));
        float bob=walk?Sin(phase*4*PI)*2:0;
        float twist=(id==0?15-77*wind+55*strike:id==1?12-32*wind+28*strike:30-13*wind-17*strike)+beat*14;
        float hipAngle=twist*.52f-beat*18;
        float lean=hurt?-23:id==2?12+13*wind+21*strike:10-13*wind+16*strike;
        P axis=Dir(twist,90-lean),f=Dir(twist,-lean),s=F(twist+90);
        P hip=new P(-6*wind+strike*10-(hurt?9:0),0,63-6*wind-8*strike+bob-(hurt?9:0));
        P chest=hip+axis*36;
        foreach(int k in new[]{-1,1}){
            P foot=walk?Foot(phase,k):new P(-k*(13+5*wind+6*strike)+5*strike,k*(13+3*wind),0);
            P root=hip+F(hipAngle+90)*k*10;
            if(P.Distance(root,foot+Z*7)>66)foot=root+N(foot+Z*7-root)*66-Z*7;
            Leg(root,foot,k*15+hipAngle*.25f,k);
        }
        Body(hip,chest,f,s,axis);
        Tattered(chest+axis*3,f,s,rank>=4?81:rank>=0?63:id==1?77:id==2?49:35,wind-strike+beat*.51f);
        if(rank<0)Mask(chest+axis*17+f*4,Dir(twist*.31f,-lean*.44f),F(90+twist*.31f));
        else Officer(chest,axis,f,s,twist,lean);
        P rs=chest+s*20,ls=chest-s*20,rp,lp;
        if(id==0){
            rp=rs+Dir(32-79*wind+14*strike, -25+75*wind+22*strike)*(29+4*wind+10*strike);
            lp=ls+Dir(-11-46*wind-28*strike,-19+15*wind-7*strike)*30;
            RoundShield(lp+F(-23)*6,F(-23),F(67));
            Cleaver(rp,Dir(22-59*wind+41*strike,56+55*wind-57*strike),Dir(22-59*wind+41*strike,-34+55*wind-57*strike));
        }else if(id==1){
            rp=rs+Dir(25-26*strike, -24+52*wind+30*strike)*32;
            lp=ls+Dir(-45+26*strike,-41+69*wind+58*strike)*(27+12*strike);
            Beacon(rp,Dir(0,81+20*wind-57*strike),Y,wind);
            if(wind+strike>0)Ball(lp+Z*10+X*7,(wind+strike)*6,Blade);
        }else{
            P dir=Dir(-26+18*strike,32-22*wind-33*strike);
            rp=chest+new P(-8-4*wind+17*strike,22-21*strike,-21-3*wind+6*strike);
            float span=36-8*strike;
            while(span>17&&P.Distance(ls,rp+dir*span)>41)span-=.5f;
            lp=rp+dir*span;
            if(rank<3)Spear(rp,dir,Z,strike);
            else CommandWeapon(rp,dir,strike);
            foreach(int i in new[]{-1,1}){
                P pos=chest+s*21*i;
                for(int j=0;j<3;j++){
                    P a=pos+axis*(j*4-5);
                    Tube(a,a+axis*5,f,17-j,15-j,15-j,13-j,Iron,14,.11f);
                    Tube(a,a+axis*1.5f,f,17-j,15-j,17-j,15-j,j==0?Gold:Steel,14,.11f);
                }
            }
        }
        Arm(rs,rp,f,s,true);Arm(ls,lp,f,-s,false);
        return Finish();
    }

    // The left gauntlet anchors the live chain and the flame. The right hand keeps its sword.
    Frame ArtPose(int yaw,int key){
        Camera(yaw);
        bool hook=key<12;
        float v=hook?key/11f:(key-12)/15f;
        float draw=hook?Weight(v,0,.32f)*(1-Weight(v,.59f,1)):Weight(v,0,.53f)*(1-Weight(v,.53f,.72f));
        float thrust=hook?Weight(v,.08f,.34f)*(1-Weight(v,.61f,1)):Weight(v,.53f,.72f)*(1-Weight(v,.76f,1));
        float tense=Max(draw,thrust);
        float twist=Mix(guardYaw,18,tense)-44*draw+47*thrust,lean=6-14*draw+23*thrust,hip=twist*.63f-8;
        P axis=Dir(twist,90-lean),f=Dir(twist,-lean),s=F(twist+90);
        P hips=new P(-8*draw+16*thrust,6*Sin(hip*deg),68-8*tense);
        P chest=hips+axis*37;
        foreach(int k in new[]{-1,1}){
            P root=hips+F(hip+90)*9*k;
            P foot=new P(-k*(10+12*tense),k*(12+5*tense),0);
            if(P.Distance(root,foot+Z*7)>66)foot=root+N(foot+Z*7-root)*66-Z*7;
            Leg(root,foot,k*19+hip*.29f,k);
        }
        Body(hips,chest,f,s,axis);
        float flow=.12f+tense*.41f;
        Mantle(chest+axis*4,twist*.68f,twist*.55f,thrust*12,flow,v);
        Helm(chest+Z*18+f*3+axis*2,twist*.32f,4+draw*7,twist*.82f,flow,0);
        P rs=chest+s*20,ls=chest-s*20;
        P rp=rs+Dir(Mix(guardArm,79,tense),-10-31*tense)*Mix(guardReach,32,tense);
        P lp=ls+Dir(twist-27,-48)*27;
        lp=Mix(lp,ls+Dir(28,9)*25,draw);
        lp=Mix(lp,ls+Dir(9,-7)*41,thrust);
        Arm(rs,rp,f,s,true);Arm(ls,lp,f,-s,false);
        Rod(lp-X*4,lp+X*5,7.2f,6.1f,Bronze);
        Rod(lp+X*4,lp+X*6,6.4f,6.5f,Gold);
        Ball(lp+X*6,4,hook?Steel:Red);
        float a=Mix(guardAngle,121,tense),h=Mix(guardLift,-4,tense);
        Sword(rp,Dir(a,h),Dir(a,h+90)*.32f+F(a+90));
        hand=lp+X*7;
        return Finish();
    }

    static void BakeField(string dir,ParallelOptions settings){
        using var data=new BinaryWriter(File.Create(Path.Combine(dir,"FieldFrames.bytes")));
        data.Write(0x31464644);data.Write(density);data.Write(172f);
        string[] names={"FordAxe","FordOracle","FordLance","Sprint","KnightArt"};
        for(int i=0;i<names.Length;i++){
            int stride=i<3?22:i==3?steps:28;
            var all=new Frame[stride*8];
            Parallel.For<SwordBake>(0,all.Length,settings,()=>new SwordBake(),(j,_,b)=>{
                int yaw=j/stride*45,k=j%stride;
                all[j]=i<3?b.SentryPose(i,yaw,k):i==3?b.Movement(yaw,k,true):b.ArtPose(yaw,k);
                return b;
            },_=>{});
            Sheet(Path.Combine(dir,names[i]),all);
            data.Write(names[i]);data.Write(stride);
            foreach(var f in all)foreach(int value in new[]{f.x,f.y,f.w,f.h,f.ax,f.ay,f.gx,f.gy})
                data.Write(checked((short)value));
        }
    }
}
