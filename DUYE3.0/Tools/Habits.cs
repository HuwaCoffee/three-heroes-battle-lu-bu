// Heads built from brow, nose, cheek and jaw sections. The traveller mesh is joint 2.
public sealed partial class SwordBake {
    void Human(int id,P p,P f,P s,P u,float wind){
        bool bard=id==Bard;
        byte hair=bard?Sable:Bone;
        float width=bard?9.35f:8.98f;
        P Face(float x,float t){
            float a=(x-.5f)*2*PI,r=Sin(PI*t);
            float cheeks=.86f+.14f*Smooth(t*3.5f);
            float dy=Sin(a)*width*Pow(Max(.0001f,r),.43f)*cheeks;
            float z=-12.5f+t*26;
            float cheek=PowBand(Abs(dy)-5.4f,3.7f)*PowBand(z+1.8f,3.6f);
            float socket=PowBand(Abs(dy)-4,2.85f)*PowBand(z-1.33f,2);
            float line=PowBand(z-3.2f,1.43f)*.77f+PowBand(z+8.8f,2.61f)*1.04f;
            return p+u*z+s*dy+f*(Cos(a)*(10.26f*Pow(Max(r,0),.31f)+.65f*cheek-.8f*socket+line)+1.6f*(1-t));
        }
        SkinGrid(36,20,Face,Skin,true);
        P chin=p+f*9.47f-u*8.4f;
        P nose=p+f*13.76f-u*2.67f;
        for(int k=-1;k<=1;k+=2){
            P d=s*k;
            P eye=p+f*10.09f+d*4.12f+u*.84f;
            Ball(eye,f,s,u,1.03f,2.01f,.65f,Linen,10);
            Ball(eye+f*.89f,.69f,Night);Ball(eye+f*1.39f+u*.18f-d*.21f,.23f,Pearl);
            P low=eye-d*2.14f+f*.98f,high=eye+d*2.18f+u*.4f-f*.79f;
            Cord(t=>Bez(low,eye+u*1.13f+f*1.65f,high,t),Sable,.26f,.31f,5);
            Cord(t=>Bez(low+u*1.36f,eye+f*1.72f+u*3.82f,high+u*2.12f,t),InkHair,bard?.83f:.46f,.2f,6);
            P brow=p+f*10.83f+u*3.1f;
            P wing=p+f*11.17f+d*1.89f-u*3.14f;
            Tri(nose,brow,wing,Skin);Tri(nose,wing,nose-f*2.61f-u*1.14f,Lip);
            Ball(wing,.62f,Skin);
            P lip=p+f*11.24f-u*5.87f;
            Rod(lip,lip+d*3.11f-f*.77f-u*.21f,.44f,.19f,Lip);
            Ball(p+d*9.12f-u*.91f,f,s,u,1.63f,1.25f,3.27f,Skin,10);
            Rod(p+d*9.43f-u*3.66f,p+d*9.65f-u*7.38f,.35f,.42f,OldGold);
            Ball(p+d*9.65f-u*7.46f,1.01f,OldGold);
            if(!bard){
                Cord(t=>p+u*(5.05f+2.9f*t)+f*(11.74f-5.94f*t*t)+d*8.45f*t,Latten,.47f,.66f,9);
                Cord(t=>eye-u*(1.32f+t*3.53f)+f*(.25f-t*.52f)+d*(1.6f+.63f*t),Fold,.47f,.13f,5);
            }
            if(bard){
                for(int j=0;j<9;j++){
                    float t=j/8f;
                    P root=chin+d*(7.9f*t)-f*(5.3f*t*t)+u*(1.77f+4.45f*t);
                    Lock(root,root+f*2.87f-u*4,chin+d*(7*t)-u*(6.9f-4*t+Noise1(j)),d,f,1.68f,j%3==0?Pelt:Sable,Umber);
                }
                Lock(lip+u*1.44f,lip+d*2.49f+u*1.38f+f*1.43f,lip+d*4.91f-u*1.55f-f*.73f,u,f,1.28f,Umber,Sable);
            }
        }
        if(!bard)Jewel(p+u*5.74f+f*11.92f,f,s,u,1.77f,2.66f,Azure);
        Ball(p-f*3+u*4,f,s,u,9.44f,11,10.36f,hair,18);
        for(int j=-12;j<=12;j++){
            float a=j/12f*PI*.65f;
            P d=-f*Cos(a)+s*Sin(a),t=Normal(d,u);
            float l=(bard?21:34)+4*Noise1(j);
            P root=p+u*10+d*7;
            Lock(root,p+d*(14+Noise1(j))+u*1.3f,p+d*10.6f-u*(l-12)-f*(5+wind*1.3f)+t*Noise1(j+1)*3,
                t,d,2.41f,j%3==0?(bard?Pelt:Hair):hair,j%4==1?(bard?Umber:Rim):hair,7);
        }
        if(!bard)for(int k=-1;k<=1;k+=2)for(int i=0;i<4;i++){
            P d=s*k;
            Lock(p+f*8+d*(1+i)+u*10,p+f*(13-i)+d*10+u*5,p+f*(7-i)+d*(10+i)-u*(16+Noise1(i)*5),d,f,1.78f,i%2==0?Rim:Hair,Bone,8);
        }
    }
    void Hood(int id,P p,P f,P s,P u){
        bool rogue=id==Rogue;
        // The skirt of the cowl flares over the shoulders. A recessed opening protects the face.
        P Shell(float x,float t){
            float a=(x-.5f)*2*PI;
            float lower=Sat(-Cos(a));
            float cusp=PowBand(Abs(a),.67f);
            float w=Sin(PI*t);
            float y=Sin(a)*(13.38f+2.55f*t+1.7f*w+3.6f*lower+Cos(9*a+t*.9f)*.82f);
            float z=Cos(a)*(16.3f+.91f*w)-lower*(6+5*t)+cusp*(rogue?-3.95f:1.76f)*(1-t);
            float drop=t*(rogue?28:24);
            return p+s*y+u*(z+1.6f*Sin(PI*t)-2.3f*t*t)+f*((rogue?17:12.53f)-drop-6*Abs(Sin(a))-3*lower+.87f*Cos(7*a+t));
        }
        SkinGrid(44,10,Shell,Red,true);
        P end=p-f*(rogue?28:22)+u*(rogue?8:-6);
        SkinGrid(44,6,(x,t)=>Mix(Shell(x,1),end,t)+u*(3*Sin(PI*t)),Fold,true);
        SkinGrid(44,3,(x,t)=>Mix(Shell(x,0),p+(Shell(x,0)-p)*.83f-f*4.55f,t),Night,true);
        Cord(x=>Shell(x,0),rogue?Oxide:Latten,.81f,.81f,42);
        for(int k=-1;k<=1;k+=2){
            Cord(t=>Shell(.5f+k*t*.42f,.08f),rogue?Trim:Bronze,.37f,.38f,18);
            for(int j=1;j<8;j++){
                P q=Shell(.5f+k*.047f*j,.042f);
                Ball(q,.55f,OldGold);
            }
        }
        if(rogue){
            Ball(p+f*2,f,s,u,11.7f,11.57f,14.7f,Night,20);
            for(int k=-1;k<=1;k+=2){
                P q=p+f*13.82f+u*1.73f;
                Rod(q+s*k*2,q+s*k*7+u*1.4f-f*1.57f,.68f,.42f,Edge);
            }
            P Veil(float x,float t){
                float a=(x-.5f)*3.35f;
                return p+f*Cos(a)*(14.82f-2*t+Cos(PI*t*6+a))+
                    s*Sin(a)*(11+t*3)+u*(.95f-t*16-Abs(a)*3+t*t*Cos(a*2)*1.7f);
            }
            SkinGrid(28,14,Veil,Black);
            Cord(x=>Veil(x,0),Bronze,.37f,.38f,16);
        }
    }
    void Hat(P p,P f,P s,P u,float wave){
        P Crown(float x,float t){
            float a=x*2*PI;
            float r=(1-.92f*Pow(t,3))*(1+Sin(PI*t)*.28f)+.035f*Sin(8*a)*Sin(PI*t);
            return p+f*(Cos(a)*14*r-6*t)+s*(Sin(a)*14*r-4*t)+u*(7+12*t+2*Sin(a)+Cos(4*a)*.66f);
        }
        SkinGrid(36,9,Crown,Red,true);
        SkinGrid(36,5,(x,t)=>Crown(x,0)+(s*Sin(x*PI*2)+f*Cos(x*PI*2))*t*4.51f+u*(t*t*5*Sin(2*PI*x+.45f)),Fold,true);
        Cord(x=>Crown(x,.16f),Latten,.98f,.98f,30);
        for(int j=0;j<3;j++){
            P root=p+u*9+s*14;
            P peak=root-f*(39-j*6)+s*(5+j*4)+u*(12+wave*4+j*6);
            P bend=root+u*(23+j*4)-f*12;
            for(int k=-1;k<=1;k+=2)for(int i=1;i<11;i++){
                P q=Bez(root,bend,peak,i/12f);
                Lock(q,q-f*2+u*k*2,q-f*6+u*(k*4*Sin(i*PI/12)),f+u*.21f,s,1.6f,j==1?OldGold:Iron,j==0?Trim:Red,2);
            }
            Cord(t=>Bez(root,bend,peak,t),Bone,.67f,.25f,10);
        }
        Jewel(p+u*11+s*16+f*3,s,f,u,3,4,Red);
    }
    void Wolf(P p,P f,P s,P u){
        Ball(p-f*2,f,s,u,13.42f,12.13f,14.31f,Smoked,20);
        Ball(p+f*3-u*3,f,s,u,11,11,12.62f,Night,18);
        for(int k=-1;k<=1;k+=2){
            P d=s*k;
            P ear=p-f*7+d*9+u*8;
            P cap=ear+u*16-f*5+d*4.6f;
            Tri(ear-d*5,ear+d*5-u*4,cap,Umber);
            Tri(ear-d*5-f*4,ear+d*5-u*4,cap,Iron);
            Rod(ear-d*5,cap,2.2f,.07f,Latten);Rod(ear+d*5-u*4,cap,2.37f,.08f,Steel);
            P eye=p+f*13.09f+d*4+u*2;
            Rod(eye,eye+d*5+u*2-f*3,1.26f,.43f,Edge);
            Lock(eye+u,eye+u*4+d*5,ear+d*5,u,d,2.84f,Steel,Latten);
            for(int j=0;j<5;j++){
                P jaw=p+u*(7-j*2.8f)+d*11;
                Lock(jaw+f*7,jaw+d*5,jaw-f*(14-j)+d*(7.5f-j*.65f)-u*(4+j*1.21f),u,d,3,Iron,Steel);
            }
            P muzzle=p+f*23-u*2;
            Tri(muzzle,p+f*9-u*4+d*11,p+u*7+f*11,Smoked);
            Quad(muzzle,p+f*9-u*4+d*11,p+f*5-u*11+d*8,muzzle-u*3,Iron);
            Rod(muzzle-u*2,p+f*9-u*6+d*10,.94f,1,Latten);
            Rod(muzzle,p+u*9+f*6+d*5,1.42f,.53f,Bronze);
            for(int j=0;j<4;j++){
                P fang=muzzle+d*(2+j*2)-u*(3.4f+j*.91f)-f*(3+j*3);
                Rod(fang,fang-u*(j==0?7:3.44f)-f,1.65f,.08f,Bone,7);
            }
        }
        Ball(p+f*23-u*3,f,s,u,2.68f,4,2.24f,Night,10);
        for(int i=-6;i<=6;i++){
            P a=p+u*11+s*i*1.38f;
            Lock(a+f*5,a+u*6-f*4,a-f*23-u*(4+Noise1(i)*4),s,u,1.9f,Umber,Pelt);
        }
    }
    void Collar(P chest,P f,P s,P u,float wind){
        for(int j=0;j<3;j++)for(int i=0;i<32;i++){
            float a=(i+j*.48f)*2*PI/32;
            P d=f*Cos(a)+s*Sin(a),side=Normal(d,u);
            float q=Noise1(i+j*23);
            P root=chest+f*Cos(a)*(10+1.86f*j)+s*Sin(a)*(13+j*6.4f)+u*(9-3.4f*j);
            P end=root+d*(8+q*3)-u*(j*2+6+q*5)-f*(6+wind);
            Lock(root,root+d*9+u*5,end,side,d+u*.3f,3.93f,q<-.23f?Marrow:Pelt,q>.47f?Sable:Umber);
        }
    }
}

public sealed partial class SwordBake {
    void Robe(int id,P hip,P chest,P f,P s,P u,float lag){
        bool mage=id==Mage,hunter=id==Hunter,rogue=id==Rogue;
        P Jacquet(float x,float t){
            float a=2*PI*x;
            float puff=Sin(t*PI*1.09f);
            float fold=Cos(a*9+t*2.8f)*(.33f+.37f*puff);
            return Mix(hip,chest,t)+f*Cos(a)*(12.3f+2.13f*t+fold+.67f*Cos(PI*t*3))
                +s*Sin(a)*(14.8f+t*4.74f+fold);
        }
        SkinGrid(sides,10,Jacquet,hunter?Umber:Red,true);
        P Belt(float x,float t){
            float a=2*PI*x;
            return hip+f*(Cos(a)*14.5f)+s*(Sin(a)*16.83f)+u*(5+6*t+1.84f*Sin(a));
        }
        SkinGrid(sides,2,Belt,Hide,true);Cord(x=>Belt(x,.91f),Latten,.46f,.46f,22);
        P buckle=Belt(0,.48f);
        Rod(buckle,buckle+f*1.4f,3.82f,3.21f,OldGold,10);
        Jewel(buckle+f*1.69f,f,s,u,2.19f,3,Red);
        for(int j=0;j<8;j++){
            P a=Belt(j/8f,.2f);
            Ball(a,1,Latten);
        }
        for(int k=-1;k<=1;k+=2){
            P d=s*k;
            // Stitched doublet, waist cinch, rolled lapels and back vent.
            P Lapel(float t)=>Mix(chest+d*12+f*10,hip+u*10+f*11-d*9,t)+f*5.13f*Sin(t*PI);
            Cord(Lapel,k==1?Umber:Bronze,k==1?2.6f:1.19f,k==1?1.87f:.92f,10);
            Cord(t=>Lapel(t)+f*1.26f+d*1.41f,Latten,.41f,.32f,10);
            Ball(Lapel(.11f)+f*1.6f,1.78f,OldGold);
            float length=mage?57:rogue?23:hunter?30:26;
            P Panel(float x,float t){
                float a=.09f+x*3.18f+.15f*t;
                float flutes=Sin(13*a-.64f*t)*(.37f+1.46f*t);
                float len=length*(1+.051f*Sin(a*14)+.091f*Cos(a*5));
                float delta=(mage?.48f:.9f)*t;
                return hip+u*6-Z*len*t-u*5*t+f*(Cos(a)*(14.67f+flutes+delta*(mage?30:14))-delta*(mage?1:8))
                    +d*Sin(a)*(16+t*(mage?15:9.2f)+flutes)+s*(lag*5*t*t);
            }
            SkinGrid(28,10,Panel,rogue?Black:Red);
            Cord(t=>Panel(.02f,t),hunter?Bronze:Trim,.88f,.61f,10);
            Cord(t=>Panel(.067f,t),Latten,.5f,.42f,10);
            Cord(x=>Panel(x,.965f),Bronze,.56f,.59f,22);
            if(mage){
                for(int i=0;i<5;i++){
                    float a=i*.045f+.04f;
                    Cord(t=>Panel(a+.053f*Sin(t*PI),.73f+t*.22f)+f*.36f,OldGold,.46f,.32f,8);
                }
            }
        }
        // Small purse with a flap and a brass stud.
        P purse=hip+s*16+f*5;
        Ball(purse,f,s,u,6.4f,5.46f,7.91f,Umber,14);
        Tube(purse,purse+u*5,f,7,6.3f,6.3f,4.21f,Hide,14);Ball(purse+s*6,1.42f,OldGold);
        Tube(chest-u*4,chest+u*7,f,15.31f,20.39f,11,12.4f,Fold,24,.066f);
        Rod(chest+u*4,chest+u*10,8.8f,8,Black);
        if(hunter)Collar(chest,f,s,u,lag);
        else for(int j=0;j<3;j++){
            float height=j*2.38f;
            Cord(t=>chest+s*(Sin(t*PI*2)*(21.62f-height))+f*Cos(t*PI*2)*(16.04f-height*.7f)+
                u*(height-2*Cos(t*PI*2)+Sin(t*PI*4)),j==2?Bronze:Fold,j==2?.88f:2.68f,j==2?.89f:2.68f,34,8);
        }
        float len=mage?85:hunter?55:rogue?51:47;
        P Stole(float x,float v){
            float a=2*x-1;
            float pleat=Cos(16*a+1.14f*v+lag*.47f)*2.68f;
            float length=len*(1-.091f*a*a+.029f*Sin(a*17)+.056f*Cos(a*12));
            if(id==Bard)length*=1+.28f*a;
            return chest+u*3-f*(11+pleat+v*(mage?24:18)+v*v*lag*5)
                +s*(a*(19+11*v)+lag*6*v*v)-Z*(v*length+2*Sin(a*21)*v*v);
        }
        SkinGrid(40,12,Stole,rogue||hunter?Fold:Red);
        for(int k=-1;k<=1;k+=2){
            float x=.5f+k*.44f;
            Cord(t=>Stole(x,t),rogue?Iron:Latten,.81f,.49f,14);
            if(mage)Cord(t=>Stole(.5f+k*(.37f+.047f*Sin(t*8*PI)),t)-f*.36f,Trim,.49f,.31f,28);
        }
        if(rogue){
            for(int k=0;k<2;k++){
                int j=k;
                P Scarf(float t)=>chest-s*13+u*4-X*(t*(74-11*j))+Y*(lag*11*t+j*7+6*Sin(t*6))-
                    Z*(t*(14+j*11)+5*Sin(t*5+lag*2+j));
                SkinGrid(4,18,(x,t)=>Scarf(t)+Z*((x-.5f)*8*(1-t*t))+(f+s)*Sin(x*PI),j==0?Red:Trim);
                Cord(Scarf,Bronze,.44f,.17f,12);
            }
        }
        if(id==Bard){
            P q=chest-s*17;
            for(int j=0;j<3;j++){
                P a=q-u*j*4;
                Tube(a,a-u*6,f,12.7f,9.3f,13.4f,10.7f,Red,22,.071f);
                Rod(a-s*10+f*5,a-s*10-f*6,.84f,.82f,OldGold);
            }
        }
        if(hunter){
            P a=hip-s*19-u*4;
            for(int j=0;j<12;j++){
                P c=a-f*j*2.26f-u*(13*Sin(j*PI/12));
                P b=j%2==0?s:f;
                Cord(t=>c+u*(Cos(t*PI*2)*2.66f)+b*(Sin(t*PI*2)*1.78f),Steel,.59f,.59f,9);
            }
            P hub=a-f*15-u*8;
            Cord(t=>hub+(f*Sin(t*2*PI)+u*Cos(t*2*PI))*10,Smoked,1.76f,1.76f,15);
            for(int j=0;j<10;j++){
                P v=f*Sin(j*.2f*PI)+u*Cos(j*.2f*PI);
                Rod(hub+v*10,hub+v*6-s*3,1.7f,.11f,Steel,6);
            }
        }
    }
    void Fiddle(P origin,P f,P axis){
        P u=Normal(f,axis),n=Normal(axis,u);
        // Single pear-shaped resonator bent behind a flat spruce soundboard.
        P EdgeAt(float x){
            float a=2*PI*x;
            return origin+n*6+axis*(24*Cos(a)+1)+u*(16*Sin(a)*(1-.33f*Cos(a)));
        }
        SkinGrid(42,8,(x,t)=>Mix(EdgeAt(x),origin-axis*2-n*9,t*t)-n*Sin(t*PI)*4.7f,Umber,true);
        SkinGrid(42,1,(x,t)=>Mix(EdgeAt(x),origin+n*6.1f,t),Wood,true);
        Cord(EdgeAt,OldGold,.84f,.84f,42);
        Cord(x=>Mix(EdgeAt(x),origin+n*6,.13f)+n*.13f,Sable,.37f,.37f,36);
        P hole=origin+axis*4+n*6;
        Rod(hole,hole+n*.4f,6.2f,6.2f,OldGold,20);
        Rod(hole+n*.4f,hole+n*.7f,5.37f,5.37f,Night,20);
        for(int i=0;i<6;i++){
            P a=axis*Cos(PI*i/6)+u*Sin(PI*i/6);
            Rod(hole+n*.9f-a*5.11f,hole+n*.9f+a*5.11f,.19f,.19f,Bronze,4);
        }
    }
    void FrozenFocus(P peak,P axis,P side,float turn){
        P edge=Normal(axis,side),alt=Normal(axis,edge);
        for(int i=0;i<6;i++){
            float a=i*PI/3+turn*deg;
            P d=edge*Cos(a)+alt*Sin(a);
            P q=peak-axis*9;
            P r=peak+d*(i%2==0?9:8)+axis*2;
            P h=peak+axis*(i%2==0?17:11)+d*5;
            Cord(t=>Bez(q,r+d*7,h,t),i%2==0?Latten:Steel,1.66f,.24f,8);
            Ball(Mix(q,r,.67f),1.5f,OldGold);
        }
        Tube(peak-axis*6,peak+axis*3,edge,.2f,.2f,6.32f,6.32f,Blue,6);
        Tube(peak+axis*3,peak+axis*15,edge,6.36f,6.36f,.14f,.14f,Azure,6);
        for(int i=0;i<3;i++){
            P d=edge*Cos(i*PI*2/3)+alt*Sin(i*PI*2/3);
            Rod(peak+d*6.39f+axis*3,peak+axis*15,.69f,.1f,Pearl,5);
        }
    }
}

