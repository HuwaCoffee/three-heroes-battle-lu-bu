// Sculpted sections evaluated in object space before either projection.
// The same geometry is used for live council meshes and all directional pose sheets.
public sealed partial class SwordBake {
    const byte Mail=21,Smoked=22,Latten=23,OldGold=24,Oxide=25,Bone=26,
        Linen=27,Night=28,Pelt=29,Marrow=30,Sable=31,Umber=32,Azure=33,Lip=34,Velvet=35;
    static readonly int[] metals={0x44424a,0x454651,0xa28a68,0xc49d5c,0x534036,0xb3a28a,
        0xc3ad90,0x16131a,0x5d4433,0x927358,0x261c1a,0x463028,0x95e1f8,0x803831,0x511627};
    int Tint(byte m)=>m>=Mail?metals[m-Mail]:Palette[m];
    static bool IsMetal(byte m)=>m<=5||m==Blade||m==Blue||m==Mail||m==Smoked||m==Latten||m==OldGold||m==Oxide;
    static float Noise1(int i)=>Sin(i*33.235f+3.425f)*.57f+Cos(i*19.395f-.7f)*.43f;
    static P Bez(P a,P midP,P b,float t)=>Mix(Mix(a,midP,t),Mix(midP,b,t),t);
#if COUNCIL_RIG || COUNCIL
    const int sides=32,detail=2;
#else
    const int sides=20,detail=1;
#endif
    // Smooth open or periodic parametric surfaces. Use the actual slope of the drape,
    // with duplicate seam normals on the closed sections.
    void SkinGrid(int cols,int rows,Func<float,float,P> point,byte tint,bool wrap=false){
        int stride=cols+1;
        var xyz=new P[stride*(rows+1)];var normals=new P[xyz.Length];
        for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++)
            xyz[i+stride*j]=point(i/(float)cols,j/(float)rows);
        for(int j=0;j<=rows;j++)for(int i=0;i<=cols;i++){
            int k=i+stride*j;
            var x=xyz[k+(i==cols?(wrap?1-cols:0):1)]-xyz[k+(i==0?(wrap?cols-1:0):-1)];
            var y=xyz[j==rows?k:k+stride]-xyz[j==0?k:k-stride];
            normals[k]=Normal(x,y);
        }
        for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){
            int k=i+stride*j,h=k+stride;
            Tri(xyz[k],xyz[k+1],xyz[h+1],normals[k],normals[k+1],normals[h+1],tint);
            Tri(xyz[h+1],xyz[h],xyz[k],normals[h+1],normals[h],normals[k],tint);
        }
    }
    void Cord(Func<float,P> line,byte m,float start,float end,int segments=9,int edges=5){
        P p=line(0);
        for(int j=1;j<=segments;j++){
            float t=j/(float)segments;P q=line(t);
            Rod(p,q,Mix(start,end,(j-1)/(float)segments),Mix(start,end,t),m,edges);p=q;
        }
    }
    void Jewel(P p,P f,P s,P u,float w,float h,byte stone){
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
            P a=p+s*w*i,b=p+u*h*j;
            Tri(a,b,p+f*w*.68f,i==j?stone:Blue);
            Rod(a,b,.46f,.43f,OldGold,5);
        }
    }
    // Curved metal wings, hair and fur use tapered blades with a raised spine.
    void Lock(P a,P m,P b,P side,P outN,float width,byte matA,byte matB,int count=4){
        P left=a,right=a,ridge=a+outN*.24f;
        for(int j=1;j<=count;j++){
            float t=j/(float)count;
            P c=Bez(a,m,b,t);
            float half=width*(.49f+.92f*Sin(PI*t))*(1-t*t);
            P l=c-side*half,r=c+side*half,h=c+outN*half*.65f;
            Quad(left,l,h,ridge,matA);Quad(right,ridge,h,r,matB);
            left=l;right=r;ridge=h;
        }
    }
    void CrestPlate(P center,P f,P s,P u,float width,float height){
        for(int k=-1;k<=1;k+=2){
            P edge=s*k;
            for(int i=0;i<3;i++){
                P a=center-u*(i*height*.21f);
                P b=center+edge*(width*(1-i*.22f))+u*height*(.48f-i*.21f)-f*(width*.29f);
                Lock(a,Mix(a,b,.42f)+u*height*.21f,b,u,f,1.34f-i*.21f,i==0?OldGold:Bronze,Latten);
            }
        }
        Rod(center+u*height*.6f,center-u*height*.8f,1.15f,.25f,OldGold);
        Jewel(center+f*1.22f,f,s,u,1.92f,3.41f,Red);
    }
    void Gorget(P hips,P chest,P f,P s,P u){
        // Deep-bellied Gothic breastplate with a peaked central rib and a stepped plackart.
        P Front(float x,float h){
            float k=(x-.5f)*PI*1.18f;
            float y=h*26-20;
            float a=Sin(h*PI);
            return chest+s*Sin(k)*(15.1f+4.78f*a)+u*y+f*((13.1f+4.51f*a)*Cos(k)
                +1.78f*Pow(1-Abs(x-.5f)*2,9)+.31f*Cos(k*18));
        }
        SkinGrid(sides*2,11,Front,Smoked);
        for(int k=-1;k<=1;k+=2){
            for(int row=0;row<2;row++){
                int j=row;
                Cord(t=>Front(.5f+k*t*.378f,.28f+.17f*t*t+.075f*j)+f*.52f,j==0?Latten:Steel,.72f,.55f,9);
            }
            for(int j=1;j<=3;j++)
                Cord(t=>Front(.5f+k*(.027f*j+.072f*j*t),.04f+t*.31f)+f*.4f,Iron,.43f,.24f,5);
            P a=chest+s*k*13+f*10+u*4;
            Rod(a,a+f*2.5f,3.63f,3.16f,Oxide,12);Rod(a+f*2,a+f*3.3f,2.88f,2.5f,OldGold,12);
            Ball(a+f*3.37f,1.68f,Fold);
        }
        CrestPlate(Front(.5f,.62f),f,s,u,12.3f,8.9f);
        // Hanging panels follow the hips rather than the shins. The central sash has a split hem.
        for(int k=-1;k<=1;k+=2){
            P Drape(float x,float t){
                float w=Sin(t*4.3f+x*7);
                return hips+f*(15+3.7f*t+.9f*w)+s*k*(x*(7+2*t)+.45f+2*t*t)
                    -u*(t*(33-9*x+1.5f*Sin(11*x))-6);
            }
            SkinGrid(8,8,Drape,Red);
            Cord(t=>Drape(.88f,t)+f*.29f,Latten,.51f,.34f,8);
            P chain=hips+f*13+s*k*5+u*7;
            Cord(t=>chain+s*k*13*t-u*(3.7f*Sin(PI*t)+1)-f*9*t*t,OldGold,.68f,.53f,10);
        }
    }
    void Pauldron(P center,P f,P s,P up){
        // Four sliding lames instead of a stack of intersecting spheres.
        for(int layer=0;layer<4;layer++){
            int row=layer;
            P Shell(float x,float t){
                float phi=x*2*PI;
                float a=(row==0?.08f:1.02f+.36f*(row-1))+(row==0?1.13f:.56f)*t;
                float z=Cos(a)*(row==0?11.7f:12.55f)-row*2;
                float r=Sin(a)*(row==0?14.5f:14.45f-row*.68f)*(.985f+.027f*Cos(10*phi));
                return center+up*(z-t*t*(2*Pow(Abs(Cos(phi)),5)))+s*(Sin(phi)*r*.84f+row*.62f)+f*(Cos(phi)*r);
            }
            SkinGrid(sides,layer==0?7:3,Shell,layer==0?Steel:layer==1?Iron:Smoked,true);
            Cord(x=>Shell(x,1),layer==0?OldGold:layer==3?Bronze:Latten,layer==0?.79f:.44f,layer==0?.79f:.44f,20);
            if(layer==0)for(int j=0;j<8;j++){
                float a=j/8f;
                Cord(t=>Shell(a,t)+up*.25f,j%2==0?Latten:Smoked,.38f,.73f,5);
            }
            for(int j=-1;j<=1;j++)Ball(Shell(.25f+j*.135f,.81f)+s*.3f,.78f,OldGold);
        }
        if(role<0){
            P crest=center+up*9.7f-s*5;
            Lock(crest-f*7,crest+up*6,crest+f*8,up,s,1.9f,Latten,Steel);
        }
    }
    void Vambrace(P e,P wrist,P side,bool plate){
        P v=N(wrist-e),x=Normal(v,side),y=Normal(x,v);
        for(int i=0;i<3;i++){
            P q=wrist-v*(6+3.12f*i);
            Tube(q,q-v*3.55f,y,5.63f+i*.65f,5.15f+i*.58f,6.36f+i*.65f,6.03f+i*.58f,plate?Smoked:Umber,14,.065f);
            Rod(q-v*3.45f,q-v*3.95f,6.64f+i*.64f,6.47f+i*.64f,i==2?Latten:Bronze,12);
        }
        for(int j=-1;j<=1;j++){
            P a=wrist-v*5+y*5.39f+x*2.3f*j;
            Rod(a,e+v*2+y*7.2f+x*j*3.1f,.42f,.69f,j==0?OldGold:Oxide);
        }
    }
    void Glove(P palm,P v,P side,byte dye){
        P across=Normal(v,side),n=Normal(across,v);
        Ball(palm,v,n,across,5.1f,4.1f,4.66f,Hide,12);
        for(int i=0;i<4;i++){
            P q=palm+across*(i*2.22f-3.23f)+n*(3.4f-.22f*Abs(i-1.5f));
            Rod(q-v*2.42f,q+v*2,1.29f,1.2f,dye,7);
            Rod(q+v*2,q+v*4.5f-n*2,1.19f,1.04f,dye,7);
            Rod(q+v*4.5f-n*2,q+v*3.9f-n*5.2f,1.07f,.9f,Hide,7);
        }
        Rod(palm-v*2-across*3,palm+v*2-across*4.32f-n*1.3f,2.05f,1.71f,dye,8);
    }
    void Visor(P p,P f,P s,P u){
        P Dome(float x,float t){
            float a=2*PI*x,w=.32f+t*1.25f;
            return p+(f*(12.19f*Cos(a))+s*10.5f*Sin(a))*Cos(w)+u*13.85f*Sin(w)-f*t*1.9f;
        }
        SkinGrid(sides,9,Dome,Steel,true);
        for(int k=-1;k<=1;k+=2){
            P Plate(float x,float t){
                float a=x*1.69f;
                return p+s*(k*Sin(a)*(10.59f+.24f*Sin(t*PI)))+f*(Cos(a)*(15.2f-t*3)+.64f*Cos(PI*x*9)*t)
                    +u*(.47f+2.1f*x-(12.3f-3.4f*x)*t);
            }
            P Brow(float x,float t){
                float a=x*1.79f;
                return p+s*(k*Sin(a)*(11.57f-1.95f*t))+f*Cos(a)*(16.22f-7.1f*t)
                    +u*(3.12f+1.26f*x+t*(6.77f-x));
            }
            SkinGrid(20,6,Plate,Iron);SkinGrid(18,5,Brow,Steel);
            SkinGrid(16,1,(x,t)=>Mix(Plate(x,0),Brow(x,0),t)-f*.66f,Night);
            Cord(x=>Brow(x,0),Latten,.79f,.57f,12);
            Cord(x=>Plate(x,0),Rim,.61f,.39f,12);
            Cord(x=>Plate(x,1),Bronze,.99f,.77f,14);
            Cord(x=>Plate(x,.77f)+f*.6f,Latten,.32f,.34f,12);
            for(int i=0;i<6;i++){
                float x=.105f+.087f*i;
                Cord(t=>Plate(x,.17f+t*(.46f-.037f*i))+f*.41f+s*k*.32f,Night,.53f,.47f,5);
                Ball(Brow(x,.24f)+f*.33f,.48f,OldGold);
            }
            P ear=p+s*k*10.3f+u*2;
            Rod(ear,ear+s*k*1.92f,3.5f,2.84f,Bronze,14);Ball(ear+s*k*1.94f,1.43f,OldGold);
            for(int i=0;i<3;i++)Cord(t=>Dome(k*(.061f+i*.081f),t)+u*.27f,Latten,.52f,.38f,7);
        }
        Rod(p+f*15.33f,p+f*12.25f-u*12,.73f,.51f,Latten);
        Cord(t=>p+f*(16.1f-11.9f*t)+u*(3.6f+10.3f*t+1.9f*Sin(t*PI)),Bronze,1.15f,.67f,8);
    }
    void Plume(P p,float yaw,float lag,float flow,float bob,P s){
        for(int i=-14;i<=14;i++){
            float k=i/14f,q=Noise1(i+7),wave=Noise1(i*17+5);
            P Tail(float t){
                float turn=Mix(yaw,lag,.72f*t);
                return p+Z*((13+wave*5)*Sin(t*PI)-t*t*(23+11*q-flow*17)+k*2+bob*t*t)
                    -F(turn)*(t*(50+12*q-5*k*k))+s*(k*10*Sin(2.6f*t)+k*t*5+7*wave*t+8*Sin(t*PI*1.41f));
            }
            for(int j=0;j<10;j++){
                float a=j*.1f,b=a+.1f;
                float Width(float t)=>2.26f*(1-t*t)*(.83f+.13f*wave);
                P L(float t)=>s*(Width(t)*Cos(k*1.89f+t*1.79f))+Z*(.89f*Width(t)*Sin(k*1.89f+t*1.79f));
                P e=Tail(a),n=Tail(b),r=L(a),v=L(b);
                byte dye=i%7==0?Pearl:i%3==0?Bone:i%2==0?Smoked:Hair;
                Tri(e-r,e+r,n+v,dye);Tri(e-r,n+v,n-v,dye);
                Rod(e,n,.83f*(1-a*a),Max(.03f,.83f*(1-b*b)),dye,5);
            }
        }
    }
    void BlackBanner(P neck,float chest,float lag,float sway,float flow,float phase){
        // The clasp stays fixed. More and more of the previous turn reaches each successive fold.
        P Hem(float x,float t){
            float a=2*x-1,turn=Mix(chest,lag,Smooth(t*1.32f));
            float phi=a*16+2*Sin(t*2.7f+phase*.9f)*(.36f+a*a*.4f);
            float fold=(Cos(phi)+.26f*Cos(phi*2.1f))*(2.13f+1.44f*t);
            float rip=Pow(Sat(t),5)*(6*Sin(a*16+2)+3*Cos(a*31)+6*Pow(Abs(Sin(a*35)),18));
            float drop=(79-flow*29)*(1-.09f*a*a)+1.26f*Sin(phase*3+a*7);
            return neck-F(chest)*10+F(chest+90)*a*17
                -F(turn)*(t*(27+flow*34)+8.2f*Sin(t*PI)+fold+2*t*t*Cos(a*11))
                +F(turn+90)*(t*a*13+t*t*sway+Sin(t*PI)*a*4)
                -Z*(drop*t-3*Sin(PI*t)+t*fold-rip);
        }
        SkinGrid(48+12*detail,15,Hem,Red);
        for(int k=0;k<2;k++){
            float side=k==0?1:-1;
            Cord(t=>Hem(k,t),Fold,.98f,.51f,16);
            Cord(t=>Hem(k+side*.047f,t)-F(chest)*.38f,Latten,.61f,.35f,18);
            for(int i=0;i<5;i++){
                int j=i;
                Cord(t=>Hem(k+side*(.047f+.056f*Sin(PI*t)),.2f+j*.112f+t*.112f)-F(chest)*.2f,
                    Bronze,.47f,.39f,7);
            }
        }
        P Emblem(float x,float y)=>Hem(.5f+x*.26f,.35f+y*.22f)-F(chest)*.7f;
        Cord(t=>Emblem(0,2*t-1),Latten,1.43f,.43f,14);
        for(int k=-1;k<=1;k+=2){
            Cord(t=>Emblem(k*.58f*Sin(PI*t),-1+1.64f*t),OldGold,.68f,.33f,10);
            for(int j=0;j<3;j++){
                int index=j;
                Cord(t=>Emblem(k*(.14f+t*(1-index*.19f)),.12f*index-.31f*t-.18f*Sin(PI*t)),Latten,.99f,.24f,8);
            }
        }
    }
}
