using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // The first pair is the work station. The last pair marks the stack of
        // supplies on the opposite apron. Both footprints fit between roads,
        // outside the occupied guard posts, inside the existing outer palisade.
        static readonly (int site,float x,float z,float bx,float bz)[] HoldingPlots={
            (3,-7.6f,3.9f,-6,-6.6f), (6,-7.3f,7.3f,8.7f,-6.1f),
            (8,5.6f,-6.5f,-4.5f,7.7f), (10,0,8.6f,7.6f,-4.6f),
            (16,0,8.6f,8.8f,-.5f), (17,7.3f,7.3f,-7,-8),
            (22,7.8f,-3.6f,-8.4f,3), (25,4.3f,-7.4f,-4,-7.9f),
            (26,-1.8f,10.1f,-2.6f,-10.3f), (28,2.3f,10,-4.8f,-9.5f),
            (30,2.9f,8.1f,6.4f,-6.2f), (31,5,6.9f,5.8f,-6.7f)
        };
        static readonly Color
            HSmoke=Ink(0x302c29), HPlank=Ink(0x745745), HBeam=Ink(0x483832),
            HBand=Ink(0x393c3f), HEdge=Ink(0x877e70), HRust=Ink(0x8f5435),
            HGrime=Ink(0x47403a), HRed=Ink(0x672d28), HCord=Ink(0x907355),
            HSlate=Ink(0x575552), HHide=Ink(0x987859), HChar=Ink(0x26232a);
        // Keep detail generation independent of both island and combat seeds.
        readonly System.Random _holdingSeed=new(44709);
        float HR(float lo,float hi)=>Lerp(lo,hi,(float)_holdingSeed.NextDouble());
        Color HM(Color tint,float lo=.76f,float hi=1.17f)=>Color.LerpUnclamped(Color.black,tint,HR(lo,hi));
        void Holdings42(){
            foreach(var (id,x,z,bx,bz) in HoldingPlots){
                V home=Isles[id].p, station=home+X*x+Z*z, stack=home+X*bx+Z*bz;
                HoldFloor(home,station,stack,id);
                switch(id){
                    case 3:  HideStretch(station); HoldRack(stack,false); break;
                    case 6:  HoldPavises(station); HoldRack(stack,true); break;
                    case 8:  HoldWindlass(station,stack); break;
                    case 10: HoldHearth(station,false); HoldAnvil(stack); break;
                    case 16: HoldFisher(station); HoldKegs(stack,false); break;
                    case 17: HoldBallista(station); HoldRack(stack,true); break;
                    case 22: HoldHammer(station); HoldKegs(stack,true); break;
                    case 25: HoldTrolley(station); HoldOre(stack,false); break;
                    case 26: HoldStocks(station); HoldOre(stack,true); break;
                    case 28: HoldBombard(station); HoldKegs(stack,false); break;
                    case 30: HoldHearth(station,true); HoldOre(stack,false); break;
                    case 31: HoldCrane(station); HoldOre(stack,true); break;
                }
                HoldPerimeter(home,station,stack,id);
            }
        }
        void HoldPerimeter(V home,V station,V stack,int id){
            if(id==10||id==22)return;
            bool masonry=id==6||id==26||id==31||id==30;
            int lit=id%2==0?1:-1;
            V pit=home-Dir(PI*.5f-.22f)*(lit*8.24f);
            V brazier=home+Dir(PI*.5f-.22f)*(lit*8.24f);
            // A torn awning cantilevers out over supplies. Its posts sit in the
            // pre-existing supply-stack collider, leaving the apron walkable.
            if(id!=8){
                Color tarp=id switch{
                    3=>Ink(0x967857),6=>Ink(0x784b3d),16=>Ink(0x566563),
                    17=>Ink(0x815648),25=>Ink(0x706451),26=>Ink(0x8d6553),
                    28=>Ink(0x664138),30=>Ink(0x63574a),_=>Ink(0x9a815f)
                };
                float height=(id==3||id==6||id==17)?3.22f:2.65f;
                if(id==31)height=3.41f;
                HoldCanopy(stack,height,tarp,id==6||id==17||id==26,id==30||id==31);
                if(id==16||id==3){
                    HoldRope(stack+Y*height,station+Y*2.7f,.64f);
                    for(int j=1;j<=5;j++){
                        float t=j/7f;
                        V m=V.Lerp(stack+Y*height,station+Y*2.7f,t)-Y*(2.56f*t*(1-t));
                        V side=(station-stack).normalized*.26f;
                        G(m).Tri(m-side,m+side,m-Y*HR(.53f,.95f),HM(j%3==0?HRed:tarp));
                    }
                }
            }
            // Broken walls only replace faces on existing narrow stakes and
            // standard-poles. A single anchor may occur in multiple grid cells.
            float perimeter=Clearing(Isles[id].type)+1.35f;
            var used=new System.Collections.Generic.HashSet<V>();
            for(int iz=FloorToInt((home.z-16)/Cell);iz<=FloorToInt((home.z+16)/Cell);iz++)
            for(int ix=FloorToInt((home.x-16)/Cell);ix<=FloorToInt((home.x+16)/Cell);ix++){
                if(!walls.TryGetValue(Grid(ix,iz),out var row))continue;
                foreach(var o in row){
                    if(o.ext.x>0||o.r>.19f||Abs(Dist(o.p,home)-perimeter)>.003f||!used.Add(o.p))continue;
                    if(o.p.z-home.z>4.5f)continue;
                    V d=(o.p-home).normalized;
                    float yaw=Atan2(d.x,d.z);
                    V s=V.Cross(Y,d);
                    if(masonry){
                        int h=id==31?6:5;
                        for(int k=-2;k<=2;k++){
                            int rows=h-(int)(HR(0,2.99f)+Abs(k)*.86f);
                            for(int j=0;j<rows;j++){
                                V a=o.p+s*(k*.71f+j%2*.17f)+Y*(j*.423f);
                                Box(a,.695f,.412f,HR(.84f,.99f),HM(j==rows-1?HEdge:HSlate),yaw+HR(-.048f,.046f));
                            }
                        }
                        Box(o.p,.92f,2.08f,1.07f,HSlate,yaw);
                        Box(o.p+Y*2.08f,1.1f,.18f,1.22f,HEdge,yaw);
                        if(id==6){
                            V c=o.p+Y*1.68f-d*.49f;
                            Pole(c,c-d*.12f,.55f,.57f,HRed,10);
                            Pole(c-d*.12f,c-d*.23f,.26f,.061f,HEdge,8);
                        }
                    }else{
                        float h=HR(1.74f,2.51f);
                        foreach(int k in sides){
                            V q=o.p+s*(k*.92f);
                            Pole(q,q+Y*h,.174f,.148f,HBeam);
                            Pole(q+Y*h,q+Y*(h+.48f),.18f,0,HPlank);
                            Pole(q+Y*(h-.29f),q+Y*(h-.11f),.19f,.19f,Iron);
                            Pole(q+Y*.27f,o.p+Y*(h-.17f),.091f,.082f,HBeam);
                        }
                        for(int j=0;j<4;j++){
                            V q=o.p+Y*(.32f+.28f*j)-d*.24f;
                            Box(q,HR(2.31f,3.28f),.236f,.17f,HM(HPlank),yaw);
                        }
                    }
                }
            }
            // Foot traffic around the cold fire: a trail of drying boards,
            // masonry, or old cart wheel impressions, broken below the centre.
            V dir=(stack-home).normalized;
            bool timber=id==16||id==3||id==28;
            if(id==16||id==28)dir=Dir(PI*.5f-.22f);
            if(id==25||id==30)dir=Dir(.06f);
            if(id==8)dir=Dir(.94f);
            V sideway=V.Cross(Y,dir);
            int end=timber?28:17;
            float pitch=timber?.42f:.665f;
            for(int j=-end;j<=end;j++){
                V a=home+dir*(pitch*j);
                if(timber){
                    float w=id==16?2.81f:1.85f;
                    if(id==3&&HR(0,1)<.34f)continue;
                    if(id==28&&Abs(j)<6)continue;
                    V left=a-sideway*HR(w*.67f,w)+Y*HR(.015f,.018f);
                    V right=a+sideway*HR(w*.77f,w)+Y*HR(.015f,.018f);
                    G(a).Quad(left-dir*.19f,left+dir*.19f,right+dir*.19f,right-dir*.19f,HM(id==3?HBeam:HPlank,.71f,1.21f));
                    foreach(int k in sides){
                        V v=a+sideway*(k*w*.63f)+Y*.02f;
                        G(a).Quad(v+dir*.055f,v+sideway*.055f,v-dir*.055f,v-sideway*.055f,HBand);
                    }
                }else if(id==30||id==25){
                    foreach(int k in sides){
                        V v=a+sideway*(k*1.76f)+Y*.014f;
                        Ribbon(v-dir*.34f,v+dir*.34f,HR(.08f,.21f),HM(HGrime));
                        if(j%2==0)Ribbon(v+sideway*.13f-dir*.31f,v+sideway*.14f+dir*.31f,.063f,HM(HEdge));
                    }
                }else{
                    int w=id==6||id==31?4:3;
                    for(int k=-w;k<=w;k++){
                        if(HR(0,1)<Abs(k)*.127f+Max(0,Abs(j)-12)*.081f)continue;
                        V v=a+sideway*(k*.91f+j%2*.27f)+Y*HR(.014f,.019f);
                        V u=sideway*.445f,t=dir*.319f;
                        G(v).Quad(v-u-t,v+u-t,v+u+t-sideway*HR(0,.09f),v-u+t,HM(id==26?HGrime:HSlate,.83f,1.33f));
                    }
                }
            }
            if(id==6||id==17||id==26){
                for(int j=-14;j<=11;j++){
                    V a=home-Z*(j*.669f)+Y*.024f;
                    V b=a-Z*.669f;
                    if(HR(0,1)<.083f)continue;
                    G(a).Quad(a-X*.99f,a+X*.99f,b+X*.99f,b-X*.99f,HM(id==17?Ink(0x45494c):HRed,.71f,1.01f));
                    foreach(int k in sides){
                        V s=X*(k*.861f)+Y*.003f;
                        Ribbon(a+s,b+s,.061f,HCord);
                        if(j%2==0){
                            V c=a+s;
                            G(c).Tri(c-X*(k*.21f),c+Z*.14f,c-Z*.14f,HCord);
                        }
                    }
                }
            }
            // Archive the last use of each cold hearth without taking any
            // more walkable ground away from the player and the enemy patrols.
            if(id==16){
                V keel=pit-Z*2.41f;
                V mast=pit+Z*2.18f;
                for(int i=0;i<=11;i++){
                    float x=i/11f;
                    V v=V.Lerp(keel,mast,x)+Y*.11f;
                    V endPt=v+Z*.396f;
                    float span=.26f+3.14f*x*(1-x);
                    G(v).Quad(v-X*span,v+X*span,endPt+X*span,endPt-X*span,HM(HBeam));
                    Pole(v-X*span,v+X*span,.053f,.061f,HCord,4);
                    foreach(int k in sides){
                        V a=v+X*(k*span);
                        Pole(a,a+Y*.38f+X*(k*.17f),.067f,.044f,HPlank,4);
                    }
                }
                Pole(keel+Y*.38f,mast+Y*.38f,.067f,.053f,HBand);
            }else if(id==26||id==28||id==17||id==6){
                foreach(int k in sides){
                    V a=pit+Z*(k*1.63f);
                    for(int j=0;j<3;j++){
                        V b=a+X*(j*.42f-.42f)+Y*(.13f+.066f*j);
                        Pole(b,b+X*1.38f+Z*.54f,.059f,.044f,HPlank,5);
                        Pole(b+X*1.38f+Z*.54f,b+X*1.74f+Z*.67f,.096f,0,HEdge,5);
                    }
                    V top=a+Y*.22f-X*.37f;
                    Pole(top,top+Y*.083f,.64f,.62f,Iron,12);
                    Pole(top+Y*.084f,top+Y*.11f,.547f,.54f,HRed,12);
                    Pole(top+Y*.111f,top+Y*.23f,.237f,.082f,HEdge);
                }
            }else{
                for(int n=0;n<14;n++){
                    V v=pit+Dir(n*2.4f)*HR(1,2.81f);
                    Box(v,HR(.38f,.93f),HR(.093f,.31f),HR(.23f,.57f),HM(masonry?HSlate:HBeam),HR(0,3.14f));
                }
            }
            // Iron spit with a low hanging pot on one surviving fire.
            if(id==3||id==25||id==30||id==8){
                foreach(int k in sides){
                    V t=brazier+X*(k*1.25f);
                    Pole(t,t+Y*1.89f-X*(k*.19f),.08f,.063f,HBeam);
                }
                Pole(brazier-X*1.32f+Y*1.73f,brazier+X*1.32f+Y*1.73f,.072f,.081f,HBand);
                foreach(int k in sides)Pole(brazier+Y*1.73f,brazier+X*(.39f*k)+Y*1.26f,.032f,.03f,HBand,4);
                Pole(brazier+Y*.86f,brazier+Y*1.28f,.32f,.441f,HBand,10);
            }
        }
        void HoldCanopy(V p,float h,Color tarp,bool military,bool wood){
            V y=p+Y*h;
            foreach(int k in sides){
                V a=p+X*(k*.7f)+Z*.29f;
                HoldPost(a,h+.17f,.19f);
                Pole(a+Y*(h-.95f),y+X*(k*1.82f)+Z*.18f,.103f,.093f,HBeam,5);
                Pole(a+Y*(h-1.43f),y-Z*1.11f-Y*.49f+X*(k*.7f),.117f,.091f,HBeam,5);
            }
            Pole(y-X*2.48f+Z*.19f,y+X*2.48f+Z*.19f,.111f,.122f,HPlank);
            var g=G(p);
            foreach(int k in sides){
                V Pt(int i,int j){
                    float u=i/15f,t=j/4f;
                    float bend=wood?0:.183f*Sin(4.14f*u)+.08f*Sin(i*2.61f);
                    return y+X*((u-.5f)*4.79f)+Z*(.19f+t*k*1.65f)-Y*(t*.79f+t*bend);
                }
                for(int i=0;i<15;i++){
                    Color shade=HM(wood?HPlank:military&&i%4==0?HCord:tarp,.82f,1.16f);
                    for(int j=0;j<4;j++){
                        V a=Pt(i,j),b=Pt(i+1,j),c=Pt(i+1,j+1),d=Pt(i,j+1);
                        if(j==3&&i%6==0)continue;
                        g.Quad(a,b,c,d,wood?HM(shade,.95f,1.1f):shade);
                        if(wood||i%4==0)Pole(a,d,.033f,.03f,HBeam,4);
                        if(j==3&&!wood){
                            g.Quad(d,c,c-Y*HR(.12f,.38f),d-Y*HR(.13f,.48f),shade);
                        }
                    }
                }
            }
            V lamp=y-Y*1.19f+X*1.47f-Z*.92f;
            Pole(lamp,lamp+Y*.88f,.026f,.026f,HBand,4);
            Box(lamp-Y*.25f,.31f,.31f,.31f,Ink(0xe89848,0));
            Box(lamp-Y*.31f,.42f,.084f,.42f,HBand);
            Box(lamp+Y*.052f,.42f,.084f,.42f,HBand);
            lamps.Add((lamp-Y*.16f,.38f,Ember));
        }

        // Shattered, inset slabs are deliberately below the combat marks.
        void HoldFloor(V home,V p,V stack,int id){
            V d=((id==8?stack:home)-p).normalized,side=V.Cross(Y,d);
            bool wood=id==8||id==16||id==3||id==28;
            int runs=id==8?CeilToInt((Dist(stack,p)+.98f)/.49f):wood?15:7;
            float stride=id==8?.49f:wood?.37f:.79f;
            if(id==25)return;
            for(int row=0;row<runs;row++){
                V center=p+d*(row*stride-.83f);
                if(id!=8&&Dist(center,home)<3.8f)break;
                int n=wood?1:4;
                float span=(wood?1.93f:2.34f)*(id==8?1:1-.26f*row/runs);
                for(int j=0;j<n;j++){
                    if(!wood&&row>=3&&HR(0,1)<row*.075f)continue;
                    float off=(row%2==0||wood?0:.56f);
                    float l=Lerp(-span,span,(float)j/n)+HR(0,.095f)+off;
                    float r=Lerp(-span,span,(float)(j+1)/n)-HR(0,.08f)+off;
                    float size=stride*.468f;
                    V a=center+side*l+Y*HR(.009f,.013f), b=a+side*(r-l);
                    Color c=HM(wood?HPlank:HSlate,.74f,1.25f);
                    var g=G(a);
                    g.Quad(a-d*size,b-d*size,b+d*size+side*HR(-.1f,.09f),a+d*size+side*HR(-.16f,.16f),c);
                    if(wood){
                        Ribbon(a-d*size+Y*.001f,b-d*size+Y*.001f,.029f,HSmoke);
                        foreach(int k in sides){
                            V q=center+side*(k*span*.81f)+Y*.015f;
                            g.Quad(q+side*.054f,q+d*.054f,q-side*.054f,q-d*.054f,HBand);
                        }
                    }
                }
            }
            for(int j=0;j<39;j++){
                V q=p+Dir(j*2.4f)*HR(1.24f,3.58f);
                float l=HR(.07f,.29f);
                V u=Dir(HR(0,6.28f))*l,v=V.Cross(Y,u)*.42f;
                V h=q+Y*HR(.06f,.16f);
                G(q).Tri(q-u,q+v,h,HM(HGrime));
                G(q).Tri(q+v,q+u,h,HM(HSlate));
                G(q).Tri(q+u,q-v,h,HM(id==30?HChar:HGrime));
                G(q).Tri(q-v,q-u,h,HM(HSlate));
            }
        }
        void HoldWheel(V p,float radius,V axis,int n=16){
            V lateral=V.Cross(Y,axis).normalized;
            Pole(p-axis*.2f,p+axis*.2f,.16f*radius,.16f*radius,HBand,8);
            V a=p+Y*radius;
            for(int i=1;i<=n;i++){
                float t=2*PI*i/n;
                V b=p+radius*(Y*Cos(t)+lateral*Sin(t));
                Pole(a,b,.086f*radius,.086f*radius,HM(HPlank),5);
                Pole(a+(a-p)*.08f,b+(b-p)*.08f,.038f*radius,.038f*radius,HBand,4);
                if(i%2==0)Pole(p,b,.057f*radius,.058f*radius,HBeam,4);
                a=b;
            }
        }
        void HoldPost(V p,float h,float w=.24f){
            Box(p,w,h,w,HM(HBeam));
            foreach(float t in new[]{.13f,h-.29f}){
                Box(p+Y*t,w+.05f,.125f,w+.05f,HBand);
                Box(p+Y*(t+.106f),w+.057f,.019f,w+.057f,HEdge);
            }
        }
        void HoldRope(V a,V b,float slack,float w=.042f){
            V prev=a;
            for(int i=1;i<=9;i++){
                float t=i/9f;
                V v=V.Lerp(a,b,t)-Y*(4*slack*t*(1-t));
                Pole(prev,v,w,w,HCord,4);prev=v;
            }
        }
        void HoldRack(V p,bool blade){
            Wall41(p,1.64f,.82f);
            foreach(int k in sides)HoldPost(p+X*(k*.71f),1.54f,.16f);
            Box(p+Y*1.32f,1.85f,.18f,.21f,HBeam);
            Box(p+Y*.12f,1.66f,.2f,.55f,HPlank);
            for(int j=-2;j<=2;j++){
                V a=p+X*(j*.268f)-Z*.27f+Y*.16f;
                V m=a+Y*HR(1.88f,2.68f)+X*HR(-.17f,.15f)+Z*.24f;
                Pole(a,m,.045f,.043f,HM(HPlank),5);
                Pole(m-Y*.1f,m+Y*.39f,.111f,0,HEdge,5);
                if(blade&&j%2==0){
                    G(m).Quad(m+Y*.05f,m+X*.24f+Y*.18f,m+X*.29f-Y*.2f,m-Y*.1f,Iron);
                    Pole(m+X*.24f+Y*.18f,m+X*.29f-Y*.2f,.019f,.024f,HEdge,4);
                }
            }
        }
        void HideStretch(V p){
            Wall41(p,3.24f,1.31f);
            foreach(int k in sides){
                V t=p+X*(k*1.41f);
                HoldPost(t,3.16f,.2f);
                Pole(t+Z*.66f,t+Y*1.8f,.116f,.096f,HBeam);
                Pole(t-Z*.66f,t+Y*1.8f,.116f,.096f,HPlank);
            }
            Pole(p-X*1.75f+Y*2.84f,p+X*1.75f+Y*2.84f,.114f,.108f,HBeam);
            Pole(p-X*1.5f+Y*.31f,p+X*1.5f+Y*.31f,.08f,.093f,HBeam);
            float[] hide={1.04f,.59f,.72f,.78f,.78f,.72f,.53f,1,.41f,.26f};
            for(int i=0;i<hide.Length;i++){
                V v=p+Y*(.57f+i*.229f)-Z*(.17f+.042f*Cos(i*1.63f));
                foreach(int k in sides){
                    V e=v+X*(k*hide[i]);
                    if(i%2==0)Pole(e,p+X*(k*1.41f)+Y*(v.y+.04f),.025f,.025f,HCord,4);
                    if(i>0){
                        V prev=p+Y*(.57f+(i-1)*.229f)-Z*(.17f+.042f*Cos((i-1)*1.63f));
                        G(p).Quad(v,e,prev+X*(k*hide[i-1]),prev,HM(HHide,.85f,1.04f));
                    }
                    if(i==0||i==9)Pole(e,e+(i==0?-Y:Y)*.29f,.03f,.03f,HCord,4);
                }
            }
            // Bleached antlers tied to the rack, whittled branches and tips.
            foreach(int k in sides){
                V a=p+Y*2.79f-Z*.17f;
                for(int i=1;i<=4;i++){
                    V b=a+X*(k*(.405f-.08f*i))+Y*(.074f+.058f*i);
                    Pole(a,b,.089f-.013f*i,.076f-.014f*i,Cream);
                    Pole(a,a+Y*(.22f+.05f*i)-X*(k*.07f),.056f,0,Cream);
                    a=b;
                }
            }
        }
        void HoldPavises(V p){
            Wall41(p,3.96f,1.15f);
            for(int j=-2;j<=2;j++){
                V at=p+X*(j*.77f)-Z*(.24f+.062f*Abs(j));
                float h=HR(1.46f,1.8f);
                var g=G(at);
                HoldPost(at+Z*.39f,h+.15f,.193f);
                V c=at+Y*h+Z*.25f;
                foreach(int k in sides){
                    V b=at+X*(k*.4f)+Y*.1f+Z*.12f;
                    V t=c+X*(k*.4f)-Y*.17f+Z*.12f;
                    g.Quad(at,b,t,c,HM(j%2==0?HRed:HSlate));
                    Pole(b,t,.046f,.046f,HEdge,4);Pole(t,c,.044f,.044f,HEdge,4);
                    Pole(at,b,.05f,.045f,HBand,4);
                }
                V q=V.Lerp(at,c,.64f);
                Pole(q,q-Z*.19f,.182f,.075f,HEdge,8);
                Pole(c,at,.044f,.035f,HBand,5);
                V a=at+Z*.57f,b2=a+Y*HR(2.34f,3.82f)+X*HR(-.43f,.43f);
                Pole(a,b2,.062f,.046f,Oak,5);Pole(b2,b2+Y*.48f,.142f,0,HEdge,5);
            }
            for(int j=0;j<7;j++){
                V a=p+X*HR(-1.71f,1.71f)+Y*HR(.5f,1.36f)+Z*.3f;
                V b=a-Z*.88f+X*HR(-.31f,.31f)+Y*HR(.02f,.45f);
                Pole(a,b,.029f,.022f,HPlank,4);
                G(a).Tri(b+Y*.08f,b-Y*.08f,V.Lerp(a,b,.67f),Cream);
            }
        }
        void HoldWindlass(V p,V q){
            // The old deck lies flat, spanning the diagonal gap between hoists.
            Wall41(p,2.77f,1.34f);
            Wall41(q,2.55f,.81f);
            V axle=p+Y*1.28f;
            foreach(int k in sides){
                HoldPost(p+X*(k*.94f),2.3f);
                HoldPost(q+X*(k*1.12f),3.22f);
                V a=p+X*(k*.94f);
                Pole(a+Z*.66f,a+Y*1.74f,.128f,.112f,HBeam);
                HoldWheel(axle+X*(k*1.22f),.72f,X);
            }
            Box(q+Y*2.9f,2.68f,.24f,.24f,HBeam);
            Pole(axle-X*1.5f,axle+X*1.5f,.27f,.27f,HBeam,12);
            for(int j=-8;j<=8;j++)
                Pole(axle+X*(.081f*j),axle+X*(.081f*j+.073f),.33f,.33f,HM(HCord),12);
            V d=(q-p).normalized,s=V.Cross(Y,d);
            foreach(int k in sides){
                V a=p+s*(k*1.77f)+d*1.65f;
                float step=(Dist(q,p)-3.99f)*.25f;
                for(int j=0;j<5;j++){
                    V b=a+d*step;
                    float h=j==1&&k==-1?.18f:1.08f;
                    Pole(a,a+Y*h,.103f,.084f,HBeam);
                    if(j<4&&(k!= -1||j>1))HoldRope(a+Y*.86f,b+Y*.86f,.24f);
                    a=b;
                }
                HoldRope(q+Y*2.91f+X*k,q-d*2.34f+s*(k*1.77f)+Y*.81f,.2f);
            }
        }
        void HoldKegs(V p,bool ingots){
            Wall41(p,1.56f,1.08f);
            if(ingots){
                for(int j=0;j<4;j++)for(int k=0;k<5-j;k++){
                    V a=p+Y*(j*.226f)+X*((k-(4-j)*.5f)*.29f);
                    Box(a,.278f,.21f,HR(.98f,1.31f),HM(Iron),HR(-.06f,.06f));
                    Box(a+Y*.205f,.255f,.02f,.92f,HM(HEdge));
                }
                return;
            }
            foreach(int k in sides){
                V a=p+X*(k*.39f)+Z*(k*.16f);
                float h=k==1?1.09f:.87f;
                Pole(a,a+Y*(h*.41f),.315f,.383f,HBeam,11);
                Pole(a+Y*(h*.41f),a+Y*h,.38f,.324f,HPlank,11);
                foreach(float t in new[]{.09f,.48f,.86f}){
                    float w=t==.48f?.394f:.359f;
                    Pole(a+Y*h*t,a+Y*(h*t+.072f),w,w,HBand,11);
                }
                Pole(a+X*.151f+Y*h,a+X*.151f+Y*(h+.04f),.069f,.072f,HSmoke,6);
            }
        }
        void HoldFisher(V p){
            Wall41(p,3.74f,1.36f);
            var g=G(p);
            // A dismantled keelboat, its ribs exposed and a net hung to dry.
            foreach(int k in sides){
                V Hull(int j,int row){
                    float t=(j-5)*.2f;
                    return p+X*(2.34f*t)+Z*(k*(.27f+.11f*row)*(1-t*t))+Y*(.14f+.17f*row+t*t*.43f);
                }
                for(int i=0;i<10;i++)for(int h=0;h<4;h++){
                    if(k<0&&i>=3&&i<=5&&h>1)continue;
                    V a=Hull(i,h),b=Hull(i+1,h);
                    g.Quad(a,b,Hull(i+1,h+1),Hull(i,h+1),HM(HPlank));
                    if(h==3)Pole(Hull(i,h+1),Hull(i+1,h+1),.053f,.05f,HBeam,4);
                }
                for(int j=1;j<10;j++){
                    V a=Hull(j,4);
                    Pole(a,p+X*((j-5)*.47f)+Y*.17f,.063f,.084f,HM(HHide),4);
                }
            }
            Pole(p-X*2.29f+Y*.25f,p+X*2.29f+Y*.25f,.13f,.135f,HBeam);
            V l=p-X*1.68f+Z*.63f,r=p+X*1.47f+Z*.63f;
            HoldPost(l,2.7f,.17f);HoldPost(r,3.21f,.2f);
            V Net(int a,int b){
                float t=a/16f;
                return V.Lerp(l,r,t)+Y*(2.54f+.54f*t-t*(1-t)*1.87f-b*.141f)+Z*(.067f*Cos(a*.81f)+.041f*b);
            }
            for(int a=0;a<16;a++)for(int b=0;b<7;b++){
                if(a<4&&b>a+1||a==11&&b>3)continue;
                V u=Net(a,b),v=Net(a+1,b+1);
                g.Quad(u-X*.014f,u+X*.014f,v+X*.014f,v-X*.014f,HCord);
                u=Net(a+1,b);v=Net(a,b+1);
                g.Quad(u-X*.014f,u+X*.014f,v+X*.014f,v-X*.014f,HHide);
                if(b==0)Pole(Net(a,0),Net(a+1,0),.038f,.035f,HCord,4);
            }
        }
        void HoldHearth(V p,bool clamp){
            if(clamp){
                Block(p,1.62f);
                Pole(p,p+Y*2.72f,1.64f,.37f,HChar,14);
                for(int i=0;i<24;i++){
                    V v=Dir(i*PI/12);
                    if(v.z<-.94f)continue;
                    Pole(p+v*1.58f,p+Y*HR(2.4f,2.88f)+v*.26f,.214f,.092f,HM(HGrime,.42f,1.1f),5);
                }
                Pole(p+Y*2.38f,p+Y*3.47f,.4f,.35f,HChar,10);
                for(int i=0;i<2;i++)Pole(p+Y*(2.83f+i*.49f),p+Y*(2.91f+i*.49f),.41f,.41f,HRust,10);
                p-=Z*1.45f;
                Box(p,.95f,.76f,.3f,Coal);
                Box(p-Z*.17f,.72f,.42f,.04f,Ink(0xff5917,0));
                lamps.Add((p-Z*.21f+Y*.23f,.73f,Ink(0xff7732,0)));
                return;
            }
            Wall41(p,3.34f,2.05f);
            Box(p,3.2f,2.76f,1.84f,HChar);
            for(int row=0;row<12;row++){
                float size=row<6?3.35f:row<9?2.46f:1.51f;
                int n=row<6?5:row<9?4:2;
                for(int j=0;j<n;j++){
                    float d=size/n;
                    V a=p+X*((j-(n-1)*.5f)*d)+Y*(row*.457f);
                    Box(a,d-.022f,.446f,HR(1.88f,2.05f)-Max(row-5,0)*.134f,HM(HSlate),HR(-.02f,.02f));
                }
                if(row==5||row==11){
                    Box(p+Y*(row*.457f+.44f),size+.18f,.152f,row==5?2.23f:1.42f,HEdge);
                    Box(p+Y*(row*.457f+.58f),size+.21f,.059f,row==5?2.26f:1.44f,Ink(0xaaaeb1));
                }
            }
            V door=p-Z*1.08f+Y*1.01f;
            Box(door-Y*.93f,1.9f,1.05f,.21f,HChar);
            Pole(door,door-Z*.115f,.961f,.961f,HChar,18);
            for(int j=0;j<11;j++){
                float a=j*PI/11,b=(j+.96f)*PI/11;
                V u=X*Cos(a)+Y*Sin(a),v=X*Cos(b)+Y*Sin(b);
                var g=G(door);
                g.Quad(door+u*.78f-Z*.141f,door+u*1.09f-Z*.141f,door+v*1.09f-Z*.141f,door+v*.78f-Z*.141f,HM(HEdge));
            }
            Box(door-Y*.76f-Z*.13f,1.46f,.76f,.03f,Ink(0xe9591d,0));
            for(int i=-3;i<=3;i++)Box(door+X*(i*.2f)-Y*.85f-Z*.16f,.067f,1.32f,.08f,HBand);
            lamps.Add((door-Y*.42f-Z*.31f,1.07f,Ember));
            foreach(int i in sides)HoldPost(p+X*(1.5f*i)-Z*.98f,2.88f);
        }
        void HoldAnvil(V p,bool freestanding=true){
            if(freestanding)Block(p,.65f);
            Pole(p,p+Y*.71f,.62f,.52f,HBeam,9);
            Pole(p+Y*.5f,p+Y*.61f,.573f,.563f,HBand,9);
            Box(p+Y*.71f,1.06f,.11f,.71f,HBand);
            Box(p+Y*.82f,.63f,.29f,.45f,Iron);
            Box(p+Y*1.11f,1.07f,.22f,.52f,HEdge);
            Pole(p+Y*1.22f+X*.48f,p+Y*1.32f+X*1.11f,.2f,0,Iron);
        }
        void HoldHammer(V p){
            Wall41(p,3.42f,1.73f);
            V h=p-X*.71f;
            HoldAnvil(h,false);
            HoldPost(p+X*.71f+Z*.66f,3.24f,.4f);
            HoldPost(p+X*.71f-Z*.62f,3.24f,.4f);
            V a=p+X*.71f+Y*2.2f;
            Pole(a-Z*1.04f,a+Z*.89f,.173f,.173f,HBand,9);
            HoldWheel(a-Z*.86f,.92f,Z);
            Pole(a+X*.99f+Y*.17f,a-X*1.4f-Y*.25f,.153f,.196f,HBeam,6);
            Box(h+Y*1.59f,.74f,.63f,.79f,HBand);
            Box(h+Y*1.51f,.59f,.12f,.63f,HEdge);
            Box(h+Y*1.34f,.52f,.055f,.18f,Ink(0xff8d3f,0));
            lamps.Add((h+Y*1.31f-Z*.18f,.48f,Ember));
        }
        void HoldBallista(V p){
            Wall41(p,2.26f,2.48f);
            V rail=p+Y*1.47f;
            Box(rail-Y*.09f,.39f,.13f,3.35f,HPlank);
            foreach(int k in sides){
                V t=p+X*(k*.61f);
                Box(t+Y*.14f,.29f,.28f,2.47f,HBeam);
                Pole(t+Z*.9f,t+Y*1.35f,.136f,.145f,HBeam);
                Pole(t-Z*.9f,t+Y*1.35f,.143f,.151f,HBeam);
                Box(rail+X*(k*.18f),.08f,.13f,3.19f,HBeam);
                HoldWheel(t+Y*.6f-Z*.66f+X*(k*.21f),.54f,X);
                V a=rail-Z*.57f;
                for(int j=1;j<=7;j++){
                    float u=j/7f;
                    V b=rail+X*(k*u*2.13f)-Z*(.57f-u*u*.82f);
                    Pole(a,b,.14f-(j-1)*.014f,.14f-j*.014f,j%3==0?HBand:HPlank,6);
                    a=b;
                }
                HoldRope(a,rail+Z*1.38f+Y*.17f,.016f,.035f);
            }
            Box(rail-Y*.18f,1.7f,.18f,.68f,HBeam);
            V bolt=rail+Y*.109f;
            Pole(bolt+Z*1.4f,bolt-Z*1.71f,.082f,.071f,HCord);
            Pole(bolt-Z*1.67f,bolt-Z*2.22f,.164f,0,HEdge);
        }
        void HoldOre(V p,bool ashlar){
            Wall41(p,1.84f,1.34f);
            if(ashlar){
                for(int j=0;j<3;j++){
                    int n=j<2?3:2;
                    for(int k=0;k<n;k++){
                        V a=p+Y*(j*.42f)+X*((k-(n-1)*.5f)*.61f)+Z*HR(-.15f,.15f);
                        Box(a,.59f,.408f,HR(.95f,1.34f),HM(HEdge),HR(-.087f,.09f));
                    }
                }
            }else{
                for(int j=0;j<4;j++){
                    foreach(int k in sides)Box(p+Y*(j*.197f)+Z*(k*.55f),1.8f,.18f,.115f,HM(HPlank));
                    foreach(int k in sides)Box(p+Y*(j*.197f)+X*(k*.84f),.102f,.18f,1.01f,HBeam);
                }
                HoldSlag(p+Y*.65f,.86f,.5f);
            }
        }
        void HoldSlag(V p,float w,float d){
            Box(p,w*1.93f,.111f,d*1.95f,HChar);
            for(int j=0;j<44;j++){
                float x=HR(-.97f,.97f),z=HR(-.95f,.95f);
                V a=p+X*(w*x)+Z*(d*z)+Y*.04f;
                float h=.13f+HR(.11f,.41f)*(1-Max(Abs(x),Abs(z)));
                Pole(a,a+Y*h+X*HR(-.082f,.088f),HR(.114f,.22f),.067f,HM(j%8==0?HEdge:HChar,.74f,1.57f),5);
            }
        }
        void HoldTrolley(V p){
            Wall41(p,1.5f,2.37f);
            // A rail spur leaves the tram, bends into the yard and breaks off.
            V prev=p-Z*2.61f;
            for(int i=0;i<=21;i++){
                float z=(i-5)*.49f;
                V q=p+Z*z-X*(.037f*Max(z-1,0)*Max(z-1,0));
                float yaw=Atan2(q.x-prev.x,q.z-prev.z);
                Box(q,HR(1.9f,2.45f),.029f,.235f,HM(HPlank),yaw+HR(-.051f,.066f));
                foreach(int k in sides){
                    V u=q+X*(k*.671f)+Y*.039f;
                    V v=prev+X*(k*.671f)+Y*.039f;
                    if(i==19&&k==1)continue;
                    Ribbon(v,u,.123f,HBand);
                    Ribbon(v+Y*.006f,u+Y*.006f,.052f,HEdge);
                }
                prev=q;
            }
            foreach(int k in sides){
                foreach(int l in sides)HoldWheel(p+X*(k*.664f)+Y*.346f+Z*(l*.729f),.292f,X,10);
                for(int j=0;j<4;j++){
                    Box(p+X*(k*(.58f+j*.039f))+Y*(.57f+j*.23f),.097f,.219f,2.14f,HM(HPlank));
                    Box(p+Z*(k*1.036f)+Y*(.57f+j*.23f),1.19f+j*.078f,.22f,.122f,HM(HBeam));
                }
                foreach(int l in sides)Box(p+X*(l*.751f)+Y*.44f+Z*(k*.87f),.11f,1.09f,.146f,HBand);
            }
            Box(p+Y*.42f,1.46f,.154f,2.38f,HBand);
            HoldSlag(p+Y*1.36f,.65f,.96f);
            Pole(p+Y*1.41f,p+X*.44f+Z*.69f+Y*2.42f,.052f,.052f,HPlank);
            V head=p+X*.44f+Z*.69f+Y*2.39f;
            foreach(int k in sides)Pole(head,head+X*(k*.47f)-Y*.132f,.112f,0,HEdge);
        }
        void HoldStocks(V p){
            Wall41(p,3.26f,1.51f);
            for(int i=-3;i<=3;i++)Box(p+X*(i*.495f),.47f,.24f,1.66f,HM(HPlank));
            foreach(int k in sides){
                HoldPost(p+X*(1.32f*k),4.14f,.34f);
                Pole(p+X*(1.32f*k)+Y*2.51f,p+X*(.34f*k)+Y*3.75f,.147f,.137f,HBeam,4);
            }
            Box(p+Y*3.72f,3.74f,.31f,.39f,HBeam);
            V t=p+Y*3.76f;
            Pole(t,t-Y*1.23f,.055f,.053f,HBand,5);
            for(int i=0;i<12;i++){
                V v=Dir(PI*i/6);
                V a=p+Y*.74f+v*.71f,b=p+Y*2.39f+v*.61f;
                Pole(a,b,.049f,.041f,HBand,5);
                Pole(b,p+Y*2.76f,.047f,.032f,HBand,5);
            }
            foreach(float t2 in new[]{.71f,.91f,2.23f,2.39f}){
                V a=p+Y*t2;
                float r=t2>2?.65f:.735f;
                for(int j=0;j<12;j++)Pole(a+Dir(j*PI/6)*r,a+Dir((j+1)*PI/6)*r,.064f,.064f,j%4==0?HRust:Iron,4);
            }
            Pole(p+Y*.67f,p+Y*.76f,.74f,.74f,HBand,12);
            HoldRope(t+X*1.31f,t+X*.3f,1.08f);
            lamps.Add((p+X*1.07f+Y*.64f-Z*.52f,.44f,Ember));
            Box(p+X*1.07f+Y*.23f-Z*.52f,.32f,.42f,.32f,HBand);
        }
        void HoldBombard(V p){
            Wall41(p,2.81f,2.51f);
            V d=new V(-.21f,.241f,-1).normalized;
            V s=V.Cross(d,Y).normalized;
            V a=p+Y*1.05f;
            foreach(int k in sides){
                Box(p+X*(k*.61f)+Y*.27f,.28f,.52f,2.18f,HBeam);
                Box(p+X*(k*.64f)+Y*.75f,.28f,.39f,1.37f,HPlank);
                HoldWheel(p+Y*.8f+X*(k*.98f),.725f,X);
                Pole(a+s*(k*.74f),a+s*(k*1.38f),.158f,.153f,HBand,9);
            }
            Box(p+Y*.52f,1.94f,.17f,1.51f,HBeam);
            Pole(a-d*.99f,a+d*1.86f,.487f,.319f,HBand,14);
            for(int i=0;i<7;i++){
                float t=i*.47f-.96f,w=.555f-.024f*i;
                Pole(a+d*t,a+d*(t+.124f),w,w-.009f,i%3==0?HRust:Iron,14);
            }
            Pole(a+d*1.86f,a+d*1.96f,.37f,.37f,HEdge,14);
            Pole(a+d*1.96f,a+d*1.97f,.262f,.262f,Ink(0x0b0b10),14);
            foreach(int k in sides){
                V t=p+X*(k*.872f)+Z*.91f+Y*.81f;
                HoldRope(t,t+X*(k*.6f)-Z*1.06f-Y*.66f,.23f);
            }
        }
        void HoldCrane(V p){
            Wall41(p,3.65f,1.62f);
            V mast=p-X*.76f;
            HoldPost(mast,4.97f,.39f);
            foreach(int k in sides){
                Box(mast+Z*(k*.53f),1.93f,.28f,.29f,HBeam);
                Pole(mast+Z*(k*.53f)-X*.68f,mast+Y*2.62f,.136f,.14f,HBeam);
            }
            V arm=mast+Y*3.28f,top=p+X*1.19f+Y*4.24f;
            Pole(arm-X*.64f-Y*.32f,top,.19f,.167f,HPlank,4);
            Pole(mast+Y*1.81f,top-X*.36f-Y*.17f,.129f,.118f,HBeam,4);
            HoldRope(mast+Y*4.8f,top,.12f,.054f);
            HoldWheel(mast+Y*1.48f-Z*.47f,.982f,Z);
            HoldWheel(top,.253f,Z,10);
            V stone=p+X*1.17f+Y*.62f;
            Box(stone,1.29f,.886f,1.18f,HEdge);
            Box(stone+Y*.862f,1.19f,.068f,1.13f,Cut);
            Pole(top,stone+Y*1.71f,.053f,.053f,HCord);
            foreach(int k in sides)foreach(int l in sides){
                V h=stone+X*(k*.68f)+Z*(l*.32f);
                Pole(h,h+Y*.89f,.044f,.044f,HCord,4);
                Pole(h+Y*.89f,stone+Y*1.71f,.044f,.044f,HCord,4);
                Pole(h,h-X*(k*.68f),.044f,.044f,HCord,4);
            }
        }
    }
}
