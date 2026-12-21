// Compiled with the existing orthographic baker. Shapes and palettes are rebuilt at each pose.
// Officers 0-2 keep the three soldiers' attack timings. 3 is the smith, 4-8 are the five keeps.
public sealed partial class SwordBake {
    int rank=-1;
    int[] dyes=null;
    const byte Skin=17,Wood=18,InkHair=19,Trim=20;
    static int[] Dye(int cloth,int dark,int seam,int armor,int light,int accent,int edge){
        return new[]{0,armor,light,0xd8e2df,0x98633b,0xf2c677,0x684330,0x211c24,cloth,dark,seam,
            0xbd9270,0xffeed1,0xc6dde8,accent,0x241e28,edge,0xd4996c,0xd89b51,0x44292a,seam};
    }
    static readonly int[][] Officers={
        Dye(0x873040,0x4a1627,0xcf6544,0x423340,0x947675,0x80594a,0xffe497),
        Dye(0x40317b,0x2c2447,0xc694d0,0x372d43,0x9485ae,0x694cab,0xffb5fd),
        Dye(0x9b4224,0x44231f,0xe3823b,0x374249,0x8d8782,0x638191,0xffe49e),
        Dye(0xa64e21,0x392121,0xe78132,0x393737,0x726663,0xae5229,0xff8921),
        Dye(0x166365,0x182f36,0x43b1a0,0x263944,0x808e86,0x267871,0x8bffff),
        Dye(0x8c2333,0x3a152c,0xd95358,0x2c2537,0x69627a,0x7a2747,0xff6866),
        Dye(0xe0cfaa,0x66607e,0xffebd0,0x64667a,0xd4cbbf,0xac80bf,0xfff4bd),
        Dye(0x286198,0x18294c,0x66bfc8,0x263a50,0x94adbf,0x31678f,0x8afffa),
        Dye(0xad4729,0x553223,0xf2b947,0x434036,0xb69458,0x916738,0xffe685)
    };
    void Officer(P chest,P up,P front,P side,float yaw,float lean){
        bool lord=rank>=4;
        P p=chest+up*18+front*4;
        P f=Dir(yaw*.31f,-lean*.44f),s=F(yaw*.31f+90),u=Normal(f,s);
        Ball(p,f,s,u,13,13,15,Iron,18);
        Tube(p-u*9,p+u*1,f,11,11,15,14,Black,12);
        Tube(p+u,p+u*9,f,15,15,12,13,Steel,12,.1f);
        Rod(p+u,p+u*2,15.2f,15.1f,Gold,16);
        for(int sign=-1;sign<=1;sign+=2){
            P ear=p+s*sign*12;
            Rod(p+f*14-u*4+s*sign,p+f*12-u*2+s*sign*8,1.4f,1,Edge);
            Rod(ear-u*6,p+f*14-u*12,2.4f,2,Gold);
            P shoulder=chest+side*sign*23;
            // Projecting fins and gilded, articulated pauldrons.
            for(int j=0;j<(lord?4:2);j++){
                P baseP=shoulder+side*sign*(5+j*3)-up*(j*2-2);
                P cap=baseP+up*(lord?18+2*j:12)+side*sign*(5+j*2);
                Tube(baseP-up*5,cap,front,10-j,5,1,.45f,j%2==1?Bronze:Steel,6);
                Rod(baseP+front*(10-j),cap,1.4f,.5f,Gold);
            }
            P sash=chest+front*16-up*4;
            Rod(shoulder+front*12+up*7,sash,2.5f,1.25f,Gold);
            Ball(sash+front*2,3.5f,Edge);
            if(rank==0||rank==3||rank==4){
                P bend=ear+s*sign*10+u*6;
                Rod(ear,bend,5,4,Bronze);Rod(bend,bend+u*(lord?28:16)+s*sign*4,4,.1f,rank==3?Edge:Blade);
            }else if(rank==5||rank==7||rank==2){
                for(int j=0;j<3;j++){
                    P wing=ear+s*sign*(12+j*3)+u*(28-j*8)-f*(12+2*j);
                    Tube(ear-u*j,wing,f,6,3,.2f,.3f,j==1?Gold:Steel,5);
                    Rod(ear+f*4,wing,1,.2f,Gold);
                }
            }else if(rank==6||rank==1){
                // The open halo behind the mask stays legible from the back.
                P center=p-f*13+u*9;
                for(int i=0;i<12;i++){
                    P ray(float a)=>s*sign*Sin(a*PI/12)+u*Cos(a*PI/12);
                    Rod(center+ray(i)*24,center+ray(i+1)*24,1.9f,1.9f,Gold);
                    if(i%3==0)Rod(center+ray(i)*24,center+ray(i)*34,2.8f,.15f,Edge);
                }
            }
        }
        if(rank==3){
            Tube(p-u*6+f*13,p-u*18+f*12,s,10,4,9,3,Steel,8);
            for(int i=-2;i<=2;i++)Rod(p+f*17+s*i*3-u*8,p+f*15+s*i*3-u*16,.85f,.7f,Edge);
        }else if(lord){
            Tube(p+u*7,p+u*14,f,13,13,15,15,Bronze,12,.09f);
            for(int i=0;i<8;i++){
                P axis=f*Cos(i*PI/4)+s*Sin(i*PI/4);
                P at=p+u*12+axis*14;
                Rod(at,at+u*(i%2==0?17:10)+axis*4,4,.17f,Gold,5);
                Ball(at+axis*3,1.9f,Edge);
            }
            if(rank==8)for(int i=-3;i<=3;i++){
                P a=p+u*17+s*i*3;
                Rod(a,a+u*(25-Abs(i)*4)-f*13,4,3,Red);
                Rod(a+u*(25-Abs(i)*4)-f*13,a+u*15-f*26,3,.5f,Silk);
            }
        }else {
            for(int i=-2;i<=2;i++)Rod(p+u*11+f*i*4,p+u*(25-Abs(i)*3)-f*(10-i*3),4,2,Silk);
        }
    }
    void CommandWeapon(P palm,P d,float strike){
        hand=palm;
        P s=Normal(d,Z),u=Normal(s,d),h=palm+d*82;
        Rod(palm-d*48,h,2.9f,2.6f,Hide);
        for(int i=0;i<5;i++)Rod(palm+d*(44+i*6),palm+d*(47+i*6),3.4f,3.2f,Bronze);
        Rod(palm-d*52,palm-d*44,4,4,Gold);
        Rod(h-d*10,h+d*10,6,6,Bronze);
        tip=h+d*39;
        if(rank==3||rank==4){
            // Forge mallet and bifurcated furnace axe.
            Tube(h-u*22,h+u*22,d,13,9,13,9,Iron,8);
            foreach(int k in new[]{-1,1}){
                P q=h+u*k*20;
                Tube(q,q+u*k*7,d,15,11,17,13,Steel,8);
                Tube(q+u*k*5,q+u*k*7,d,17.3f,13,17.3f,13,Edge,8);
                if(rank==4)Tube(q,q+u*k*17,d,16,6,25,.3f,Blade,6);
            }
            Rod(h,h+d*24,7,.1f,Gold);tip=h+d*24;
        }else{
            Tube(h,tip,u,10,5,.16f,.08f,Blade,5);
            for(int k=-1;k<=1;k+=2){
                P a=h+u*k*19-d*3;
                Rod(h,a,4,2.8f,Gold);
                if(rank==7)Rod(a,a+d*32,3.9f,.09f,Blade);
                else if(rank==6){
                    Rod(a,h+d*22,2,1,Gold);Ball(h+s*6,5,Edge);
                }else{
                    P end=h+u*k*23+d*(rank==8?14:28);
                    Tri(a,end,h+d*7,Steel);Rod(a,end,2,1,Edge);
                    Rod(a,a-d*12,3,.2f,Bronze);
                }
            }
        }
        P tail=h-d*12;
        Tri(tail,tail-Z*18,tail-d*43-Z*(20-strike*15),Red);
    }

    const int Bard=1,Mage=2,Rogue=3,Hunter=4;
    static readonly int[][] Travellers={
        null,
        Dye(0x295359,0x24393c,0xe8ad44,0x375734,0xd4c29f,0x518880,0xffe9a4),
        Dye(0x614c75,0x352a46,0xc38e9b,0x48395b,0xa88aa1,0x4580b5,0x9cefff),
        Dye(0x384d44,0x1d2e30,0x9bb761,0x33443c,0x789579,0x65aaa1,0xb4ffdd),
        Dye(0xa24d2d,0x373b49,0xdd9158,0x424e5d,0x92a7ae,0x709ca7,0xffdd98)
    };
    void TravellerHead(int id,P p,float yaw,float nod,float drift){
        P f=Dir(yaw,-nod),s=F(yaw+90),u=Normal(f,s);
        if(id==Hunter){
            Ball(p,f,s,u,13,12,15,Steel,18);
            Tube(p-u*3,p+u*4,f,13,13,14,13,Black,16);
            Tube(p-u*12,p-u*3,f,10,9,14,13,Steel,12,.12f);
            Rod(p+f*14+u*4,p+u*16,1.6f,2.6f,Gold);
            Rod(p+u*16,p-f*12+u*7,2.6f,1.5f,Bronze);
            for(int k=-1;k<=1;k+=2){
                Rod(p+s*k*10+u*6,p+f*14+u*4,1.4f,1,Gold);
                Rod(p+f*13+s*k*2,p+f*11+s*k*8+u,1.1f,.5f,Edge);
                Ball(p+s*k*12,3.5f,Bronze);
                Rod(p+s*k*12,p+s*k*14+u*11-f*14,3,.3f,Gold);
            }
            return;
        }
        if(id==Rogue){
            Tube(p-u*12,p+u*6,f,15,14,14,14,Red,14,.12f);
            Tube(p+u*6,p+u*25-f*12,s,14,14,.6f,.8f,Fold,10);
            Ball(p+f*7,f,s,u,10,11.2f,12,Black);
            for(int k=-1;k<=1;k+=2){
                P a=p+u*12+f*14,b=p+s*k*13+f*9-u*3;
                Tri(a,b,p-f*12+u*25,Red);Tri(b,p-f*9+s*k*12,p-f*12+u*25,Red);
                Rod(a,b,1.3f,1,Trim);Rod(b,p+s*k*13-u*14,1,.8f,Trim);
                Rod(p+f*17+s*k*2,p+f*15+s*k*7+u*1.2f,1,.65f,Edge);
                Quad(p+f*18-u*2,p+f*15-u*13,p+s*k*12-u*10,b,Fold);
            }
            return;
        }
        byte hair=id==Bard?InkHair:Black;
        Ball(p,f,s,u,10.8f,10,13,Skin,16);
        Ball(p-f*4+u*4,f,s,u,10.7f,12,13,hair,14);
        Ball(p+f*10-u,2.05f,Skin);
        for(int k=-1;k<=1;k+=2){
            Ball(p+s*10*k-u*2,2.6f,Skin);
            Ball(p+s*11*k-u*5,1.5f,Gold);
            P eye=p+f*10+s*(k*4)+u;
            Ball(eye,1.3f,Black);Rod(eye+u*2.2f-s*k*2,eye+u*3+s*k*2,1,.8f,hair);
            for(int i=0;i<4;i++)Ball(p+s*k*9+u*(7-i*3)+f*(8-i*1.8f),3.6f,hair);
        }
        if(id==Bard){
            Ball(p+u*12-s*3-f*2,f,s,u,15,17,9,Iron,16);
            Tube(p+u*8,p+u*10,f,19,16,17,15,Iron,16);
            Tube(p+u*10,p+u*12,f,15,15,15,15,Bronze,16);
            P a=p+u*10+s*14,b=a-f*14+s*7+u*13,c=b-f*14+u*(6+3*drift);
            Ball(a,3.1f,Gold);Rod(a,b,1.1f,.9f,Bronze);
            Quad(a,b-u*5,c,b+u*5,Trim);Rod(b,c,1,.2f,Pearl);
        }else{
            Ball(p+u*11-f*2,f,s,u,11,12,6,hair);
            Rod(p+u*13-f*4,p+u*19-f*5,4,3,Gold);
            Ball(p+u*21-f*6,6,hair);
            Rod(p+u*19-s*11-f*5,p+u*21+s*11-f*5,1.3f,.5f,Gold);
            Rod(p+f*9-u*8,p+f*9-u*21,5,.7f,InkHair);
            for(int k=-1;k<=1;k+=2)Rod(p+s*k*10+f*3+u*4,p+s*k*14+f*6-u*19,1.7f,.7f,Rim);
        }
    }
    void ClothArm(int id,P a,P handP,P f,P outwards){
        P elbow=Joint(a,handP,-f*.42f+outwards*.78f-Z,21,21),v=N(handP-elbow);
        Rod(a,elbow,6.5f,5.4f,Fold);
        Ball(a,8.5f,id==Bard?Trim:Red);
        Tube(a,elbow,f,8.5f,8,id==Mage?9:6,6,id==Bard?Steel:Red,12,.1f);
#if COUNCIL_RIG
        Part(part+1,elbow);
#endif
        Rod(elbow,elbow+v*3,7.3f,7,Gold);
        Rod(elbow+v*3,handP,5.6f,4,id==Bard?Skin:id==Mage?Red:Hide);
        if(id==Mage)Tube(elbow+v*5,handP-v*5,f,7,6,10,10,Red,10,.12f);
        Rod(handP-v*7,handP-v*5,id==Mage?10:5.2f,id==Mage?10:5.2f,Bronze);
        Ball(handP,5,id==Rogue?Hide:Skin);
    }
    void Footwear(P hip,P foot,int k){
        P front=F(k*9),ankle=foot+Z*7,knee=Joint(hip,ankle,front+Y*k*.28f,30,29);
        Rod(hip,knee,8.4f,6.1f,Black);
        Ball(knee,6.3f,Fold);
        P v=N(ankle-knee);
        Tube(knee,ankle,front,6.7f,6.9f,4.7f,5,Hide,12);
        Rod(knee+v*3,knee+v*6,7.3f,6.8f,Bronze);
        Rod(ankle-v*6,ankle-v*4,5.6f,5.5f,Iron);
        Ball(foot+front*4+Z*4,front,Y,Z,12,6,5,Hide);
        Tube(foot+front*4,foot+front*4+Z*2,front,12,6,12,6,Black,12);
        Rod(foot+front*10+Z*7-Y*5,foot+front*10+Z*7+Y*5,1.1f,1.1f,Bronze);
    }
    void Coat(int id,P hip,P chest,P f,P s,P u,float lag){
        Tube(hip,chest,f,12,15,14,19,Red,16,.09f);
        Tube(hip,hip-u*(id==Mage?34:16),f,12,15,19,id==Mage?24:19,Red,16,.13f);
        Tube(hip+u*3,hip+u*8,f,13,16,13.1f,16.2f,Hide,16);
        Ball(hip+u*6+f*13,3.3f,Gold);
        for(int k=-1;k<=1;k+=2){
            P q=chest+s*k*12+f*9;
            Rod(q,hip-s*k*10+f*10+u*6,k==1?2.1f:1.2f,1.5f,k==1?Hide:Bronze);
            Ball(q,2.4f,Gold);
            P edge=hip+s*k*6+f*13;
            Quad(edge,edge+s*k*6,edge+s*k*9-u*(id==Mage?43:18)+f*3,edge-u*(id==Mage?49:23)+f*6,Trim);
            if(id==Mage){
                P collar=chest+s*k*13-f*4;
                Tube(collar-u*6,collar+u*20-f*6+s*k*7,f,10,8,5,1,Silk,7);
                Rod(collar+f*9,collar+u*20-f*6+s*k*7,1.5f,.8f,Gold);
            }
        }
        Ball(hip+s*16-u*2, f,s,u,7,6,9,Hide);
        Tube(chest-u*3,chest+u*5,f,15,21,11,13,id==Bard?Trim:Silk,14,.1f);
        Rod(chest+u*4,chest+u*9,9,8,Fold);
        Tattered(chest+u*2,f,s,id==Mage?73:id==Rogue?42:30,lag);
        if(id==Rogue){
            P from=chest-s*13+u*3;
            for(int i=0;i<2;i++){
                P mid=from-X*31+Y*(lag*12+i*8)-Z*(i*9);
                P end=mid-X*(33-i*8)+Y*(lag*12)-Z*(9-i*6);
                Quad(from,mid,mid-Z*7,from-Z*6,Trim);Tri(mid,mid-Z*7,end,Silk);
            }
        }
        if(id==Bard){
            P q=chest-s*16;
            Quad(q+f*14,q-f*14,q-f*18-u*17-s*8,q+f*13-u*12-s*5,Trim);
            Rod(q+f*14,q+f*13-u*12-s*5,1.6f,1,Gold);
        }
    }
    void Lute(P origin,P f,P axis){
        P u=Normal(f,axis);
        // Four strings run from the bridge over the sound hole to the pegs.
        foreach(int k in new[]{-1,1}){
            P q=origin+axis*(k*9);
            float w=k<0?15:12;
            Tube(q-f*5,q+f*4,axis,13,w,13,w,Hide,18);
            Tube(q+f*4,q+f*5,axis,13,w,13,w,Gold,18);
            Tube(q+f*5,q+f*6,axis,12,w-1,12,w-1,Wood,18);
        }
        Rod(origin+axis*12,origin+axis*54,4.1f,3.2f,Hide,8);
        Rod(origin+axis*50,origin+axis*62,5,5,Wood,6);
        Rod(origin+axis*4+f*6,origin+axis*4+f*6.6f,6,6,Bronze,16);
        Rod(origin+axis*4+f*6.6f,origin+axis*4+f*7,4.9f,4.9f,Black,16);
        Rod(origin-axis*12+u*6+f*7,origin-axis*12-u*6+f*7,1.5f,1.5f,InkHair);
        for(int j=0;j<4;j++){
            float y=j*1.5f-2.25f;
            Rod(origin-axis*12+u*y+f*7.5f,origin+axis*53+u*y+f*4,.34f,.27f,Pearl,5);
            Ball(origin+axis*(53+(j/2)*6)+u*(j%2==0?6:-6),2.1f,Gold);
        }
        for(int i=0;i<6;i++)Rod(origin+axis*(23+i*4)+f*4-u*4,origin+axis*(23+i*4)+f*4+u*4,.5f,.5f,Bronze);
    }
    void Knife(P p,P v,bool shortBlade){
        hand=p;P n=Normal(v,Y),u=Normal(n,v);
        float length=shortBlade?40:78;
        Rod(p-v*11,p+v*8,2,2,Hide);Ball(p-v*11,3,Gold);
        Rod(p+v*7+n*9,p+v*7-n*9,1.9f,2,Gold);
        P last=p+v*8;
        for(int j=1;j<=6;j++){
            float t=j/6f;
            P q=p+v*(8+(length-8)*t)+n*(t*t*(shortBlade?2:12));
            Tube(last,q,n,4.8f-t,1.7f,j==6?.1f:4.6f-t,1.6f,Blade,6);
            Rod(last-n*3.5f,q-n*(j==6?0:3.5f),.7f,.45f,Edge,6);
            last=q;
        }
        tip=last;
    }

    Frame Traveller(int id,int yaw,int sheet,int key){
        Camera(yaw);
        bool stride=sheet==0&&key>0&&key<=32,sprint=stride&&key>=17;
        bool dodge=sheet==0&&key>=33&&key<41,hurt=sheet==0&&key>=41;
        bool attack=sheet==1,spell=sheet==2,ult=spell&&key>=10;
        int cut=attack?key/14:-1;
        float phase=stride?((key-1)%16)/16f:dodge?(key-33)/7f:hurt?(key-41)/4f:
            attack?(key%14)/13f:ult?(key-10)/11f:spell?key/9f:0;
        float beat=stride?Cos(2*PI*phase):0,bob=stride?Sin(4*PI*phase)*2.8f:0;
        float load=stride?0:Sin(PI*phase);
        float progress=Smooth((phase-.25f)/.46f);
        float sweep=(progress*2-1)*(cut==1?-1:1);
        float swing=attack?sweep*load:0;
        float twist=(id==Bard?-4:9)+beat*14+swing*(id==Bard?16:65)+(spell?load*30:0);
        float lean=(id==Rogue?16:7)+(stride?(sprint?17:10):0)+load*(dodge?39:hurt?-28:spell?-9:15);
        float turn=twist*.48f-beat*17;
        P up=Dir(twist,90-lean),front=Dir(twist,-lean),side=F(twist+90);
        P hip=new P((hurt?-12:attack?12:5)*load,0,58+bob-load*(dodge?15:8));
        P chest=hip+up*34;
        foreach(int k in new[]{-1,1}){
            P foot=stride?Foot(phase,k,sprint):new P(-k*(10+load*(dodge?22:13)),k*12,0);
            if(ult&&id==Rogue)foot+=Z*load*(k==1?25:13);
            P root=hip+F(turn+90)*9*k;
            if(P.Distance(root,foot+Z*7)>58)foot=root+N(foot+Z*7-root)*58-Z*7;
            Footwear(root,foot,k);
        }
        float drift=Sin(phase*2*PI)+(sprint?1:0);
#if COUNCIL_RIG
        Part(1,hip);
#endif
        Coat(id,hip,chest,front,side,up,drift);
#if COUNCIL_RIG
        Part(2,chest+up*8);
#endif
        TravellerHead(id,chest+up*19+front*3,twist*.36f,lean*.4f,drift);
        P r=chest+side*18,l=chest-side*18;
        P right=r+Dir(4,-24-beat*12)*25,left=l+Dir(-22,-52+beat*37)*27;
#if COUNCIL_RIG
        Part(7,right);
#endif
        if(id==Bard){
            float strum=attack?Sin(phase*PI*2)*load:spell?Sin(phase*PI*4)*load:0;
            P neck=N(-side+Z*(.49f+.26f*load)+front*.12f);
            P f=N(front+Z*.32f);
            P body=chest+side*10+front*21-up*(12-6*load);
            left=body+neck*35+f*3;
            right=body+f*11+Z*(strum*11)+neck*(2+3*beat);
            Lute(body,f,neck);hand=right;tip=body+neck*62;
        }else if(id==Mage){
            right=r+Dir(12+28*swing,-25+load*51)* (26+9*load);
            left=Mix(left,l+Dir(-16,32)*37,load);
            P wand=Dir(5+35*swing,76-load*(spell?74:62));
            hand=right;tip=right+wand*51;
            Rod(right-wand*40,tip,2.2f,1.6f,Hide);
            Rod(right-wand*42,right-wand*36,2.8f,2.5f,Gold);
            Rod(tip-wand*12,tip-wand*6,3.8f,3.4f,Bronze);
            for(int k=0;k<4;k++){
                P spoke=F(90*k+twist);
                Rod(tip-wand*7,tip+wand*9+spoke*8,2,.5f,Gold);
            }
            Ball(tip+wand*3,6.7f,Blue);Ball(tip+wand*4,5.8f,Edge);
        }else{
            float angle=attack?(id==Rogue?58:79)*swing:spell?(-46+progress*122)*load:2;
            float slope=13+load*(cut==2?56-92*progress:spell?36:10-29*progress);
            right=r+Dir(angle*.66f,-21+load*16-beat*10)*(26+14*load);
            if(id==Rogue&&ult)right+=Z*(12*Sin(phase*PI*4)*load);
            left=Mix(left,l+Dir(-45-(attack?swing*20:0),spell?29:-21)*36,load);
            Knife(right,Dir(angle,slope),id==Rogue);
            if(id==Hunter){
#if COUNCIL_RIG
                Part(1,hip);
#endif
                P tool=hip-side*18+Z*3;
                Rod(tool-X*35-Z*12,tool+X*11+Z*5,3.3f,3.7f,Hide);
                Ball(tool-X*35-Z*12,3.8f,Bronze);
            }
        }
#if COUNCIL_RIG
        pivots[7]=right;pivots[8]=left;
        Part(3,r);
#endif
        ClothArm(id,r,right,front,side);
#if COUNCIL_RIG
        Part(5,l);
#endif
        ClothArm(id,l,left,front,-side);
        return Finish();
    }
    Frame Companion(int yaw,int key){
        Camera(yaw);
        float beat=Sin(key*PI/4);
        hand=tip=default;
        if(key<8){
            Ball(Z*16,X,Y,Z,26-beat*2,25-beat*2,19+beat*3,Blue,18);
            Ball(Z*26+X*3,X,Y,Z,19,17,12+beat*3,Blade);
            for(int i=-1;i<=1;i+=2)Ball(X*23+Y*i*8+Z*19,2.8f,Black);
            Ball(X*9+Y*8+Z*(34+beat*3),3,Edge);
        }else if(key<16){
            P c=Z*(42+beat*5);
            Ball(c,13,Red);Ball(c+X*6,10,Gold);
            for(int i=0;i<7;i++){
                P v=F(i*360/7f+45*key);
                Rod(c+v*10,c+v*14+Z*(28+Sin(i)*9),6,.1f,i%2==0?Gold:Red);
            }
            for(int i=-1;i<=1;i+=2)Ball(c+X*15+Y*i*5,2.5f,Black);
        }else{
            for(int j=0;j<16;j++){
                P a=F(j*22.5f)*28,b=F((j+1)*22.5f)*28;
                Rod(a,b,3.4f,3.4f,Iron);Rod(a,a*.8f+Z*(key==16?4:16),4,.15f,Blade);
            }
            Rod(-X*28,X*28,3,3,Hide);Rod(-Y*28,Y*28,3,3,Hide);
            Rod(Z,Z*5,12,11,Gold);
        }
        return Finish();
    }
    static readonly string[] titles={"Vanguard","Seer","Dragoon","Smith","Kiln","Bell","Abbess","Mast","Marshal",
        "Bard","Mage","Rogue","Hunter","Familiar"};
    public static void BakeCompany(string dir){
        Directory.CreateDirectory(dir);
        var settings=new ParallelOptions{MaxDegreeOfParallelism=Math.Min(7,Environment.ProcessorCount)};
        using var data=new BinaryWriter(File.Create(Path.Combine(dir,"CompanyFrames.bytes")));
        data.Write(0x31435244);data.Write(density);
        for(int id=0;id<titles.Length;id++){
            bool officer=id<9,pet=id==13;
            int sheets=officer||pet?1:3;
            for(int group=0;group<sheets;group++){
                int stride=officer?22:pet?18:group==0?46:group==1?56:22;
                string name=titles[id]+group;
                var all=new Frame[8*stride];
                Parallel.For<SwordBake>(0,all.Length,settings,()=>new SwordBake(),(j,_,b)=>{
                    int yaw=j/stride*45,k=j%stride;
                    b.rank=officer?id:-1;
                    b.dyes=officer?Officers[id]:pet?Travellers[Mage]:Travellers[id-8];
                    all[j]=officer?b.SentryPose(Math.Min(id,2),yaw,k):pet?b.Companion(yaw,k):b.Traveller(id-8,yaw,group,k);
                    return b;
                },_=>{});
                Sheet(Path.Combine(dir,name),all);
                data.Write(name);data.Write(stride);
                foreach(var f in all)foreach(int n in new[]{f.x,f.y,f.w,f.h,f.ax,f.ay,f.tx,f.ty,f.gx,f.gy})data.Write(checked((short)n));
            }
        }
    }
}
