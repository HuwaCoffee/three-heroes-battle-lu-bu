using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // Cut granite, verdigris and bog oak. Only live coals are emissive.
        static readonly Color Spire42=Ink(0x56575a), Carving42=Ink(0x888783), Soot42=Ink(0x302f30),
            VotiveBrass42=Ink(0x665740), Bone42=Ink(0xb2a48c), Rag42=Ink(0x5a2722), Trunk42=Ink(0x443c37);
        readonly System.Random _abbey42=new System.Random(14523);
        float Wear42(float a,float b)=>Lerp(a,b,(float)_abbey42.NextDouble());
        Color Weather42(Color c,float min=.74f,float max=1.17f){
            float f=Wear42(min,max);
            return new Color(c.r*f,c.g*f,c.b*f,1);
        }
        // Fractured capstones lie level with the floor, never affecting traversal.
        void Shard42(V p,V u,float w,float d,Color c){
            var g=G(p);
            V x=u*w*.5f,z=V.Cross(u,Y)*d*.5f;
            V a=p-x-z,b=p+x*.65f-z,k=p+x-z*.57f,l=p+x+z,m=p-x*Wear42(.47f,1)+z;
            g.Quad(a,b,k,l,c);g.Tri(a,l,m,c);
        }
        void Talus42(V p,int n,float radius,Color c){
            var g=G(p);
            for(int i=0;i<n;i++){
                V d=Dir(Wear42(0,PI*2));
                float t=Wear42(.12f,1),size=Wear42(.07f,.44f)*(1.31f-t);
                V q=p+d*(t*radius),a=Dir(Wear42(0,PI))*size,b=V.Cross(Y,a)*.62f;
                V k=q+a*.15f+Y*size*Wear42(.29f,.94f);
                Color col=Weather42(c);
                g.Tri(q-a,q+b,k,col);g.Tri(q+b,q+a,k,col);g.Tri(q+a,q-b,k,col);g.Tri(q-b,q-a,k,col);
                if(i%4==0)for(int j=0;j<5;j++){
                    V leaf=Dir(j*2.4f),basePt=q+b*.56f+leaf*.09f;
                    g.Tri(basePt-a*.17f,basePt+a*.17f,basePt+leaf*Wear42(.07f,.27f)+Y*Wear42(.13f,.48f),Weather42(Ink(0x695e3f)));
                }
            }
        }
        void Shroud42(V p,V u,float w,float h,Color c){
            V n=V.Cross(u,Y);
            var g=G(p);
            Pole(p-u*w*.57f,p+u*w*.57f,.046f,.046f,VotiveBrass42,5);
            V Edge(int j,float t)=>p+u*(w*(j/10f-.5f))-Y*(h*t)+n*(.073f*Sin(j*1.75f)+.21f*t*t)-u*(.21f*t*t);
            for(int i=0;i<10;i++){
                var col=i==0||i==9?VotiveBrass42:Weather42(c,.74f,1.16f);
                g.Quad(Edge(i,0),Edge(i+1,0),Edge(i+1,.55f),Edge(i,.55f),col);
                float length=Wear42(.58f,1f);
                g.Quad(Edge(i,.55f),Edge(i+1,.55f),Edge(i+1,length),Edge(i,length+.085f),col);
            }
        }
        void Fetters42(V a,V b,float fall){
            int steps=Clamp(RoundToInt(V.Distance(a,b)/.27f),6,43);
            V last=a;
            for(int j=1;j<=steps;j++){
                float t=j/(float)steps;
                V next=V.Lerp(a,b,t)-Y*(4*t*(1-t)*fall);
                Pole(last,next,j%2==0?.052f:.07f,j%2==0?.055f:.07f,j%2==0?Soot42:VotiveBrass42,4);
                last=next;
            }
        }
        void Lamp42(V p,float size,Color flame){
            // A caged, suspended brazier, above head height.
            V d=Y*size;
            Pole(p-d*.25f,p,.19f*size,.43f*size,Soot42,8);
            Pole(p,p+d*.064f,.44f*size,.435f*size,VotiveBrass42,8);
            for(int i=0;i<4;i++){
                V u=Dir(PI*i*.5f)*size;
                Pole(p+u*.42f,p+d*.72f+u*.25f,.036f,.027f,Soot42,4);
            }
            Pole(p+d*.72f,p+d*.94f,.38f*size,.07f,Soot42,8);
            lamps.Add((p+d*.12f,.56f*size,flame));
        }
        // The densest growth catches on the broken cornices, then runs down
        // the shady face of the stone in thinner and thinner strands.
        void Ivy42(V p,float width,float height){
            var g=G(p);
            Color leaf=Ink(0x49503b);
            for(int k=0;k<5;k++){
                V a=p+X*((k-2)*.18f*width);
                float h=Wear42(.28f,1)*height;
                for(int j=0;j<6;j++){
                    float t=(j+1)/6f;
                    V b=a-Y*(h/6)+X*Wear42(-.059f,.059f);
                    g.Quad(a-X*.018f,a+X*.018f,b+X*.014f,b-X*.014f,Trunk42);
                    foreach(int s in sides){
                        V basePt=V.Lerp(a,b,Wear42(.09f,.8f));
                        float size=Wear42(.09f,.21f)*(1.31f-.8f*t);
                        V u=X*(size*s)-Z*size*.57f,d=-Y*size;
                        g.Quad(basePt,basePt+u+d*.17f,basePt+u*1.15f+d*1.56f,basePt+d,Weather42(leaf,.66f,1.34f));
                    }
                    a=b;
                }
            }
        }
        // A pointed arch assembled in separate tapered voussoirs. When an upper
        // bay has fallen, both short ends remain keyed to surviving piers.
        void Vault42(V a,V b,float rise,float thickness,bool broken){
            V u=b-a,n=V.Cross(u.normalized,Y)*thickness*.61f;
            var g=G(a);
            foreach(int k in sides){
                V P(float t){
                    float f=(1-Cos(t*PI*.5f))*.5f;
                    return (k<0?a+u*f:b-u*f)+Y*(rise*(.64f*Sin(t*PI*.5f)+.36f*t));
                }
                int count=broken?(k<0?3:2):8;
                for(int j=0;j<count;j++){
                    float t=j*.125f;
                    V q=P(t),r=P(t+.123f);
                    V up=V.Cross(r-q,n).normalized*k;
                    float depth=thickness*(j==0?1.22f:Wear42(.96f,1.04f));
                    V m=q+up*depth,l=r+up*depth;
                    Color tint=Weather42(j==7?Carving42:Spire42);
                    g.Quad(q-n,r-n,l-n,m-n,tint);g.Quad(q+n,r+n,l+n,m+n,tint);
                    g.Quad(m-n,l-n,l+n,m+n,tint);g.Quad(q+n,r+n,r-n,q-n,tint);
                    g.Quad(r-n,r+n,l+n,l-n,tint);g.Quad(q-n,m-n,m+n,q+n,tint);
                    Pole(q-n,r-n,.066f,.066f,Carving42,4);
                }
            }
            if(!broken){
                V keystone=(a+b)*.5f+Y*rise;
                Pole(keystone-Y*.25f,keystone+Y*(thickness*1.41f),thickness*.33f,thickness*.87f,Carving42,5);
            }
        }
        void Pier42(V p,float h,float r,bool finial=true){
            Box(p,r*2.12f,.41f,r*2.12f,Soot42);
            Box(p+Y*.37f,r*2.25f,.134f,r*2.25f,Carving42);
            int courses=CeilToInt((h-.5f)/.53f);
            float unit=(h-.5f)/courses;
            for(int i=0;i<courses;i++){
                float w=r*Wear42(1.39f,1.48f);
                Box(p+Y*(.51f+i*unit),w,unit*.984f,w,Weather42(Spire42),Wear42(-.032f,.032f));
            }
            foreach(int k in sides)foreach(int j in sides){
                V f=p+(X*k+Z*j)*r*.71f;
                Pole(f+Y*.47f,f+Y*h,r*.235f,r*.18f,Carving42,5);
            }
            V q=p+Y*h;
            Box(q-Y*.24f,r*1.93f,.21f,r*1.93f,VotiveBrass42);
            Box(q-Y*.051f,r*2.16f,.22f,r*2.16f,Carving42);
            if(finial){
                Pole(q+Y*.17f,q+Y*(r*2.05f),r*.99f,r*.45f,Spire42,8);
                Pole(q+Y*(r*1.93f),q+Y*(r*3.8f),r*.59f,0,Carving42,5);
            }
            Talus42(p,17,2.22f,Spire42);
        }
        // The painted road has a soft shoulder about four metres across. Test
        // against its travelled core and keep the entire wet bank unobstructed.
        bool PierFree42(V p,float r){
            if(Reserved41(p)||Relief41(p)>.01f||paint[Pixel(p)].r>184)return false;
            for(int i=0;i<8;i++){
                var mask=paint[Pixel(p+Dir(i*PI/4)*(r+.57f))];
                if(mask.b>21)return false;
            }
            for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++){
                var row=At(p+(X*j+Z*k)*Cell);
                if(row==null)continue;
                foreach(var t in row)if(Dist(p,t.p)<t.r+r+.95f)return false;
            }
            return true;
        }
        void Votive42(V p){
            for(int i=0;i<5;i++){
                V a=p+Dir(i*2.4f)*Wear42(.09f,.43f);
                Candle(a,Wear42(.14f,.54f));
            }
        }
        // A collapsed nave with deep, unroofed side aisles. In the central
        // night refuge the colonnade has fallen, leaving the floor clear.
        void Nave42(V p,int id){
            bool intact=id!=14;
            foreach(int k in sides){
                V last=V.zero;
                int loss=id==2?(k<0?4:3):(k<0?2:4);
                for(int i=0;i<5;i++){
                    V q=p+X*(k*(id==2?9.88f:11.38f))+Z*(i*5.11f-10.22f);
                    V a=q-X*(k*4.1f);
                    Votive42(a);
                    for(int j=0;j<3;j++){
                        V slab=a+X*(k*(j+1)*1.11f)+Y*(.013f+j*.003f);
                        Shard42(slab,Z,3.05f,1.05f,Weather42(Spire42,.82f,1.23f));
                        if(j==1)Box(slab+Y*.008f,.53f,.038f,1.58f,Weather42(Carving42,.64f,.87f));
                    }
                    if(intact&&!PierFree42(q,.65f)){
                        for(int j=0;j<12;j++){
                            V a2=q+Z*((j%2==0?1:-1)*(1+j/4)*.87f)+X*(k*(j%4<2?1.22f:0));
                            if(PierFree42(a2,.65f)){q=a2;break;}
                        }
                    }
                    if(!intact||!PierFree42(q,.65f)){
                        last=V.zero;Talus42(q,19,1.72f,Spire42);
                        if(!intact){
                            for(int j=0;j<4;j++){
                                V d=q+Dir(j*1.7f)*1.26f;
                                Box(d,1.28f,Wear42(.066f,.16f),.88f,Weather42(Spire42),Wear42(-.4f,.4f));
                            }
                        }
                        continue;
                    }
                    Block(q,.65f);
                    if(i==loss){Pier42(q,1.22f,.61f,false);last=V.zero;continue;}
                    float h=id==2?3.76f:4.61f;
                    Pier42(q,h,.61f);
                    if(i%2==1)Ivy42(q+Y*(h+.19f)-Z*.68f,1.24f,h*.79f);
                    if(last!=V.zero&&Dist(q,last)>2.72f){
                        V lintel=(last+q)*.5f+Y*h;
                        Vault42(last+Y*h,q+Y*h,2.68f,.62f,false);
                        Fetters42(lintel+Y*2.53f,lintel+Y*.33f,0);
                        Lamp42(lintel-Y*.46f,.85f,Ember);
                    }
                    if(i==0||i==3){
                        for(int j=0;j<10;j++){
                            V gate=q+X*(k*(5.28f+j%3*.61f))+Z*((j%2==0?1:-1)*(j/2)*.62f);
                            if(!PierFree42(gate,.72f))continue;
                            Block(gate,.72f);Pier42(gate,h,.72f);
                            Vault42(q+Y*h,gate+Y*h,3.14f,.75f,i==3&&k<0);
                            V apex=(q+gate)*.5f+Y*(h+3.08f);
                            if(i==0){
                                Fetters42(apex,apex-Y*1.47f,0);
                                Lamp42(apex-Y*2.49f,1.12f,Ember);
                            }
                            Ivy42(gate+Y*(h+.19f)-Z*.73f,1.4f,h*.82f);break;
                        }
                    }
                    if(i%2==0)Shroud42(q+Y*(h-.23f)-Z*.58f,X,1.14f,h*.59f,id==2?Ink(0x38484b):Rag42);
                    last=q;
                }
                for(int i=0;i<22;i++){
                    V at=p+X*(k*Wear42(2.17f,4.7f))+Z*Wear42(-12,12);
                    if(Abs(at.z-p.z)<2.71f)continue;
                    Shard42(at+Y*.016f,X,Wear42(.41f,1.71f),Wear42(.13f,.61f),Weather42(Spire42));
                }
                Votive42(p+X*k*2.8f+Z*7.61f);
            }
        }
        void Bramble42(V p,V u,float h,bool needles){
            V n=V.Cross(u,Y);
            V fork=p+Y*(h*.52f)+u*.19f;
            Pole(p,fork,h*.088f,h*.051f,Trunk42,7);
            for(int i=0;i<6;i++){
                V d=Dir(i*2.4f);
                Pole(p+Y*.35f,p+d*Wear42(.67f,1.24f),.21f,.041f,Trunk42,5);
            }
            for(int i=0;i<5;i++){
                V d=u*(i%2==0?1:-1)*Wear42(.31f,1.24f)+n*Wear42(-.75f,.75f);
                V a=fork+d*.63f+Y*(i*.43f),b=a+d*.87f+Y*Wear42(.36f,1.17f);
                Pole(fork,a,.156f,.099f,Trunk42,5);
                Pole(a,b,.093f,0,Trunk42,4);
                Pole(a,a+Y*.95f-d*.22f,.071f,0,Trunk42,4);
                Pole(V.Lerp(a,b,.47f),b+d*.57f-Y*.51f,.048f,0,Trunk42,4);
                if(needles&&i%2==0){
                    V anchor=V.Lerp(a,b,.6f);
                    Pole(anchor,anchor-Y*Wear42(.4f,1.03f),.07f,0,Ink(0xa4b8bd),5);
                }
            }
        }
        void Sigil42(V p,int id,Color c){
            // Each cult works in a different material. The tiny signal light
            // is separated from the walkable heart of the shrine.
            V n=p+Y*.53f;
            Box(p,1.26f,.27f,1.26f,Soot42);Box(p+Y*.25f,1.05f,.27f,1.05f,Carving42);
            switch(id){
                case 4:
                    Pole(n,n+Y*3.71f,.31f,.077f,VotiveBrass42,7);
                    for(int j=0;j<3;j++)foreach(int k in sides){
                        V root=n+Y*(1.41f+j*.67f),tip=root+X*(k*(1.1f-.23f*j))+Y*.45f;
                        Pole(root,tip,.13f,.099f,Soot42,5);Pole(tip,tip+Y*1.11f,.12f,0,VotiveBrass42,5);
                    }
                    lamps.Add((n+Y*3.6f,.49f,c));
                    break;
                case 7:
                    for(int j=0;j<10;j++){
                        V d=Dir(j*2.4f);
                        V root=n+d*Wear42(.04f,.49f),tip=n+Y*Wear42(1.25f,3.81f)+d*Wear42(.05f,1.09f);
                        Pole(root,V.Lerp(root,tip,.7f),.23f,.165f,Weather42(Ink(0x5d717d)),5);
                        Pole(V.Lerp(root,tip,.7f),tip,.165f,0,Weather42(Ink(0x8a9faa)),5);
                    }
                    lamps.Add((n+Y*1.23f,.54f,c));
                    break;
                case 11:
                    V hilt=n+Y*2.76f+X*.27f;
                    Box(n,.48f,2.83f,.14f,Carving42);
                    Box(n-Z*.081f,.069f,2.83f,.019f,Soot42);
                    Pole(hilt-X*1.18f,hilt+X*.63f,.121f,.121f,VotiveBrass42);
                    Pole(hilt-X*.27f,hilt-X*.27f+Y*.97f,.16f,.09f,Trunk42);
                    Shroud42(hilt-X*.91f,X,.37f,1.96f,Rag42);
                    Votive42(p-Z*.47f);
                    break;
                case 18:
                    V hub=n+Y*1.47f;
                    Pole(n,hub+Y*1.6f,.18f,.18f,Trunk42);
                    Pole(hub+Z*.13f,hub-Z*.05f,1.13f,1.16f,VotiveBrass42,12);
                    Pole(hub-Z*.05f,hub-Z*.22f,1.02f,.47f,Ink(0x344943),12);
                    Pole(hub-Z*.23f,hub-Z*.46f,.34f,.08f,Carving42,8);
                    for(int i=0;i<8;i++){
                        V d=X*Cos(i*PI*.25f)+Y*Sin(i*PI*.25f);
                        Pole(hub+d*.39f-Z*.26f,hub+d*1.07f-Z*.1f,.061f,.046f,VotiveBrass42,4);
                    }
                    lamps.Add((hub-Z*.55f,.35f,c));break;
                case 24:
                    Pole(n,n+Y*2.17f,.46f,.34f,Soot42,8);
                    for(int j=0;j<7;j++){
                        V u=Dir(j*.9f);
                        Pole(n+u*.32f,n+Y*Wear42(2.63f,3.52f)+u*.82f,.142f,0,VotiveBrass42,5);
                    }
                    Beacon(n+Y*2.13f,1.27f,Ember);break;
                case 27:
                    Bramble42(n,X,4.1f,false);
                    Pole(n+Y*2.86f,n+Y*2.63f+X*1.45f,.09f,.07f,Trunk42,5);
                    V light=n+Y*1.13f+X*1.45f;
                    Fetters42(light+Y*.67f,light+Y*1.51f,0);Lamp42(light,.86f,c);
                    break;
            }
        }
        void Reliquary42(V p,int id,Color c){
            foreach(int hand in sides){
                V focus=V.zero;
                for(int j=0;j<44;j++){
                    float a=PI*.62f*hand+((j+1)/2)*(j%2==0?1:-1)*.072f;
                    V q=p+Dir(a)*(j<20?9.13f:8.4f);
                    if(!PierFree42(q,.82f))continue;
                    focus=q;Block(q,.82f);break;
                }
                if(focus==V.zero)continue;
                V d=(focus-p).normalized,u=V.Cross(Y,d);
                Pole(focus,focus+Y*.27f,1.45f,1.34f,Soot42,8);
                Pole(focus+Y*.26f,focus+Y*.46f,1.24f,1.13f,Carving42,8);
                Pole(focus+Y*.44f,focus+Y*1.31f,1.01f,.87f,Spire42,8);
                Pole(focus+Y*1.26f,focus+Y*1.46f,1.09f,1.18f,VotiveBrass42,8);
                for(int k=0;k<8;k++){
                    V v=Dir(k*PI/4);
                    Pole(focus+v*1.03f+Y*.38f,focus+v*.91f+Y*1.29f,.116f,.071f,Carving42);
                }
                Sigil42(focus+Y*1.46f,id,c);
                Talus42(focus,35,2.57f,Spire42);
                // A corbelled canopy frames the relic without blocking the path.
                Color cloth=id==18?Ink(0x36473c):id==7?Ink(0x47525e):id==27?Ink(0x4e5040):Rag42;
                foreach(int k in sides){
                    V root=focus+X*(k*.76f)+Z*.48f+Y*.82f;
                    V crook=root+X*(k*.97f)+Y*2.34f;
                    V peak=crook+Y*(id==27?1.36f:2.51f);
                    Pole(root,crook,.248f,.17f,Spire42,5);
                    Pole(crook,peak,.18f,.112f,Carving42,5);
                    Pole(peak,peak+Y*.94f,.18f,0,VotiveBrass42);
                    if(id==7){
                        for(int j=0;j<5;j++){
                            V a=V.Lerp(crook,peak,j*.22f);
                            Pole(a,a+X*k*Wear42(.39f,.93f)-Y*Wear42(.55f,1.53f),.14f,0,Ink(0x95a1a6),6);
                        }
                    }else if(id==24||id==4){
                        V tip=peak+X*(k*.46f)+Y*.84f;
                        Pole(crook,tip,.145f,0,Soot42,5);
                        lamps.Add((tip,.54f,c));
                    }else{
                        Shroud42(peak+X*k*.49f,X,1.01f,2.68f,cloth);
                        Ivy42(peak-Z*.16f,.74f,2.14f);
                    }
                }
                if(id==18||id==11){
                    V o=focus+Z*.48f+Y*5.67f;
                    Vault42(o-X*1.73f,o+X*1.73f,1.62f,.38f,false);
                }
                for(int j=0;j<6;j++){
                    V at=focus-d*(1.47f+j*.96f)+Y*.02f;
                    Shard42(at,u,Wear42(1.61f,2.23f),.89f,Weather42(Spire42));
                    if(j==1||j==4)Votive42(at+u*1.34f);
                }
                if(id==7||id==27){
                    V q=focus+u*3.68f;
                    if(PierFree42(q,.47f)){
                        Block(q,.47f);Bramble42(q,u,5.17f,id==7);
                    }
                }
            }
        }
        void Gear42(V p,float r){
            var g=G(p);
            for(int i=0;i<24;i++){
                V u=Dir(i*PI/12),v=Dir((i+1)*PI/12);
                if(i>4&&i<9)continue;
                V a=p+u*r,b=p+v*r,up=Y*.13f;
                g.Quad(a,b,b+up,a+up,Soot42);
                g.Quad(a+up,b+up,p+v*r*.72f+up,p+u*r*.72f+up,Weather42(VotiveBrass42));
                if(i%2==0)Box(a,r*.17f,.136f,.49f,Soot42,i*PI/12);
                if(i%4==0)Pole(p+up*.45f,a+up*.46f,.117f,.117f,VotiveBrass42,4);
            }
            Pole(p,p+Y*.22f,r*.22f,r*.2f,Soot42,10);
            Pole(p+Y*.21f,p+Y*.28f,r*.135f,r*.116f,VotiveBrass42,8);
        }
        // The gatehouse feet are set on the shoulder above the southern
        // approach. The eye reads the opening from a distance, even at 48°.
        void Gatehouse42(V p,int id){
            bool tower=id==5||id==12||id==21;
            foreach(int k in sides){
                V a=V.zero,b=V.zero;
                for(int j=0;j<46;j++){
                    float angle=k*(2.41f+((j+1)/2)*(j%2==0?1:-1)*.046f);
                    V q=p+Dir(angle)*16.99f;
                    if(!PierFree42(q,.79f))continue;
                    if(a==V.zero){a=q;continue;}
                    if(Dist(a,q)>4.63f&&Dist(a,q)<8.46f){b=q;break;}
                }
                if(a==V.zero)continue;
                float h=id==9?5.1f:id==14?4.28f:4.83f;
                Block(a,.79f);Pier42(a,h,.79f,!tower);
                if(b!=V.zero){Block(b,.79f);Pier42(b,h,.79f,!tower);}
                V cap=a+Y*h,end=b+Y*h,mid=(cap+end)*.5f;
                if(!tower){
                    if(b==V.zero)continue;
                    Vault42(cap,end,3.32f,.81f,id==9&&k<0);
                    Ivy42(cap-Z*.94f,1.65f,2.53f);
                    Ivy42(end-Z*.94f,1.65f,3.03f);
                    if(id==15){
                        Bell(mid+Y*.76f,1.36f);
                        Pole(mid+Y*2.68f,mid+Y*3.39f,.14f,.14f,Soot42);
                    }else if(id==9){
                        Fetters42(cap,end,1.27f);
                        foreach(int sign in sides)
                            Shroud42((sign==1?cap:end)-Z*.83f,X,1.32f,3.38f,Rag42);
                    }else{
                        Lamp42(mid-Y*.63f,1.31f,Ember);
                        Fetters42(mid+Y*.57f,mid+Y*3.37f,0);
                    }
                    continue;
                }
                V u=b==V.zero?X:(b-a).normalized,n=V.Cross(u,Y);
                if(n.z>0)n=-n;
                float width=b==V.zero?3.74f:Dist(b,a)+2.58f;
                V deck=b==V.zero?cap:mid;
                int boards=RoundToInt(width/.41f);
                float yaw=Atan2(-u.z,u.x);
                foreach(int side in sides){
                    V x=deck+n*side*1.25f;
                    Pole(x-u*width*.5f,x+u*width*.5f,.19f,.19f,Trunk42,4);
                    for(int j=0;j<4;j++){
                        V post=x+u*(j/3f-.5f)*(width-.33f);
                        Pole(post,post+Y*1.64f,.115f,.113f,Trunk42,4);
                    }
                    Pole(x+Y*1.44f-u*width*.5f,x+Y*1.44f+u*width*.5f,.106f,.106f,Trunk42,4);
                }
                for(int j=0;j<boards;j++)
                    Box(deck+Y*.19f+u*((j+.5f)/boards-.5f)*width,width/boards-.021f,.18f,Wear42(3.1f,3.53f),Weather42(Trunk42),yaw);
                foreach(int side in sides){
                    Pole(cap-Y*1.86f,cap+n*1.27f*side,.16f,.16f,Trunk42,4);
                    if(b!=V.zero)Pole(end-Y*1.86f,end+n*1.27f*side,.16f,.16f,Trunk42,4);
                }
                Shroud42(deck+n*1.39f+Y*1.46f,u,1.84f,2.77f,id==5?Ink(0x38443b):Rag42);
                if(id==21)Beacon(deck+Y*.36f,2.09f,Ember);
                else{
                    V top=cap+Y*(id==12?3.14f:2.62f);
                    for(int j=0;j<4;j++){
                        V d=Dir(j*PI*.5f+PI*.25f)*1.27f;
                        Pole(cap+d,top+d,.127f,.12f,Trunk42,4);
                        Pole(top+d-Y*.83f,top+d*.21f,.083f,.083f,Trunk42,4);
                    }
                    for(int j=0;j<5;j++){
                        V q=top+Y*.46f*j;
                        Pole(q,q+Y*.51f,2.32f-j*.44f,1.84f-j*.44f,Weather42(Ink(0x343941)),8);
                    }
                    Pole(top+Y*2.11f,top+Y*3.46f,.19f,0,VotiveBrass42);
                    Lamp42(top-Y*1.09f,1.16f,Ember);
                    if(id==5)Ivy42(deck+n*1.31f-u*1.21f,2.16f,3.74f);
                    else if(b!=V.zero)Beacon(end+Y*.36f,1.71f,Ember);
                }
            }
        }
        void Derelict42(V p,int id){
            foreach(int k in sides){
                // A narrow sunken drain with an inset grate and irregular
                // paving. Pieces abut the street instead of ringing the room.
                float x=id==9?11.8f:Wear42(8.81f,11.9f);
                for(int i=0;i<21;i++){
                    V a=p+X*(x*k)+Z*(i-10)*1.12f;
                    if(Wear42(0,1)<.18f)continue;
                    Shard42(a+Y*.013f,Z,1.09f,.63f,Weather42(Spire42));
                    Shard42(a+X*k*.96f+Y*.014f,Z,1.09f,.63f,Weather42(Spire42));
                    Box(a+X*k*.48f,.33f,.019f,1.108f,Soot42);
                    for(int j=0;j<4;j++)Box(a+X*k*.48f+Z*(j*.26f-.39f),.36f,.038f,.045f,VotiveBrass42);
                }
                V q=p+X*k*13.57f-Z*Wear42(3,7);
                if(id==15||id==21)Gear42(q,1.32f);
                if(id==9||id==12){
                    for(int j=0;j<8;j++){
                        V a=q+Dir(j*2.4f)*Wear42(.21f,1.47f);
                        V b=a+Z*Wear42(1.12f,2.27f)+X*Wear42(-2.43f,.47f);
                        Pole(a+Y*.081f,b+Y*.14f,.062f,.051f,Trunk42,5);
                        Pole(b+Y*.14f,b+Y*.12f+(b-a)*.26f,.143f,0,Carving42,4);
                    }
                }
                if(id==5){
                    for(int i=0;i<9;i++){
                        V a=q+Dir(i*1.7f)*Wear42(.31f,1.89f);
                        Pole(a,a+X*k*Wear42(-1.67f,2.29f)+Z*Wear42(.72f,2.39f),.12f,.037f,Trunk42,5);
                    }
                }
                Talus42(q,39,3,Spire42);
                if(id==15||id==9||id==21)Fetters42(q+Y*.09f,q+X*k*1.13f+Z*5.72f+Y*.09f,0);
            }
        }
        // Massive ribs from the collapsed nave fasten to the original perimeter.
        // Only rebuild masonry, leaving beacons, cloth standards and road gaps.
        void Aisles42(V p,int id,float radius){
            bool church=id==2||id==14||id==23;
            bool tower=id==12||id==5||id==21;
            float height=church?4.12f:id==9?4.74f:id==15?5.11f:tower?3.61f:3.23f;
            V previous=V.zero;
            for(int i=0;i<24;i++){
                float angle=2*PI*i/24+.13f;
                V d=Dir(angle),u=V.Cross(Y,d),q=p+d*radius;
                var row=At(q);
                bool found=false;
                if(row!=null)foreach(var o in row)
                    if(Abs(o.r-.93f)<.002f&&(o.p-q).sqrMagnitude<.002f){found=true;break;}
                bool whole=found&&(d.z>-.74f||id==9||church);
                if(!found)continue;
                if(!whole){Talus42(q,22,2.4f,Spire42);continue;}
                bool tree=(id==5||id==27||id==2||id==7)&&i%4==0;
                if(tree){
                    Bramble42(q+Y*.72f,u,5.67f,id==7);previous=V.zero;
                    continue;
                }
                Pier42(q,height,.91f,id!=9&&!tower);
                V top=q+Y*height;
                if((church||id==5||id==27||id==18)&&i%2==0)Ivy42(top-Z*1.01f+Y*.17f,1.87f,height*.87f);
                if(id==9){
                    for(int j=-1;j<=1;j++){
                        V foot=top+u*.64f*j;
                        Pole(foot,foot+Y*1.63f,.13f,.07f,Soot42,4);
                        Pole(foot+Y*1.54f,foot+Y*2.17f,.17f,0,Carving42,5);
                    }
                }else if(tower){
                    for(int j=0;j<4;j++){
                        V arm=Dir(j*PI*.5f);
                        Pole(q+arm*1.06f+Y*1.92f,top+arm*1.57f,.157f,.17f,Trunk42,4);
                    }
                    for(int j=0;j<7;j++)
                        Box(top+Y*.19f+X*((j-3)*.434f),.417f,.17f,Wear42(2.71f,3.39f),Weather42(Trunk42));
                    if(id==21)Beacon(top+Y*.36f,1.4f,Ember);
                    else{
                        Pole(top+X*.72f,top+X*.72f+Y*3.38f,.117f,.077f,Trunk42);
                        Shroud42(top+X*.72f+Y*3.07f,X,1.35f,2.21f,id==5?Ink(0x39433a):Rag42);
                    }
                }
                if(i%3==1)Shroud42(top-d*.97f,u,1.27f,2.26f,church?Ink(0x363a48):Rag42);
                float span=V.Distance(previous,top);
                if(previous!=V.zero&&span<11.16f){
                    bool broken=(i+id)%4==1||span>8.21f;
                    if(church||id==15||id==9){
                        Vault42(previous,top,Min(4.14f,span*.54f),.71f,broken);
                        if(!broken&&id==15)Bell((previous+top)*.5f+Y*.18f,1.16f);
                        if(broken&&id==9)Fetters42(previous,top,1.48f);
                    }else if(tower&&span<7){
                        Pole(previous+Y*.88f,top+Y*.88f,.19f,.19f,Trunk42,4);
                        Pole(previous+Y*.31f,top+Y*.31f,.19f,.19f,Trunk42,4);
                        Pole(previous-Y*1.27f,previous+(top-previous)*.35f+Y*.26f,.12f,.12f,Trunk42,4);
                        Pole(top-Y*1.27f,top+(previous-top)*.35f+Y*.26f,.12f,.12f,Trunk42,4);
                    }else Fetters42(previous,top,.72f);
                }
                previous=top;
            }
        }
        void Ossuary42(V p){
            // The giant rack of horns grows out of old tusk sockets. Floor
            // remains clear for charges and for reading the three claw marks.
            foreach(int k in sides){
                V skull=V.zero;
                for(int j=0;j<10;j++){
                    float angle=PI*2*((k<0?18:6)+(j%2==0?1:-1)*((j+1)/2))/24+.13f;
                    V q=p+Dir(angle)*19.65f;
                    var row=At(q);if(row==null)continue;
                    foreach(var o in row)if(Abs(o.r-.81f)<.002f&&Dist(o.p,q)<.03f)skull=q;
                    if(skull!=V.zero)break;
                }
                if(skull!=V.zero){
                    V jaw=skull+Y*1.21f;
                    Pole(skull,jaw,.71f,1.67f,Bone42,9);
                    Pole(jaw,skull+Y*2.72f,1.67f,.55f,Weather42(Bone42),9);
                    V muzzle=skull-Z*1.54f+Y*.78f;
                    Pole(jaw-Z*.82f,muzzle-Z*.76f,.72f,.51f,Bone42,7);
                    foreach(int s in sides){
                        Pole(muzzle-Z*.81f+X*s*.23f,muzzle-Z*.95f+X*s*.18f,.126f,.082f,Soot42,5);
                        for(int j=0;j<5;j++){
                            V tooth=muzzle-Z*(j*.23f-.22f)+X*(s*.37f);
                            Pole(tooth,tooth-Y*Wear42(.42f,.71f),.13f,.041f,Weather42(Bone42),5);
                        }
                        V brow=jaw+X*(1.12f*s)+Y*.83f,b=brow+X*(s*1.71f)+Y*.66f,c=b+X*(s*.52f)+Y*1.73f;
                        Pole(brow,b,.47f,.39f,Bone42,6);Pole(b,c,.39f,.19f,Bone42);
                        Pole(c,c-X*(s*1.74f)+Y*1.39f,.19f,0,Bone42);
                        V eye=jaw+X*(s*.73f)-Z*1.19f+Y*.34f;
                        Pole(eye,eye-Z*.31f,.51f,.37f,Soot42,7);
                        Pole(eye-Y*.7f,eye-Y*1.31f-Z*.28f,.21f,0,Bone42,5);
                    }
                    Talus42(skull,43,3.28f,Bone42);
                }
                V basePoint=p+X*(k*13.87f)-Z*6;
                V last=basePoint;
                for(int j=0;j<15;j++){
                    V spine=basePoint+X*Sin(j*.39f)+Z*(j*.84f)+Y*.21f;
                    Pole(last,spine,.17f,.19f,Weather42(Bone42),6);
                    Pole(spine,spine+Y*.21f-Z*.16f,.26f,.13f,Weather42(Bone42),5);
                    foreach(int s in sides){
                        float span=(.61f+Sin(j*.204f))*Wear42(.48f,1.73f);
                        V root=spine+X*(s*span*.7f)+Y*.16f;
                        Pole(spine,root,.117f,.093f,Weather42(Bone42));
                        Pole(root,root+X*(s*span*.39f)-Z*1.55f-Y*.22f,.093f,0,Bone42);
                    }
                    last=spine;
                }
                for(int i=0;i<4;i++){
                    V at=p+X*(k*(3.52f+i*.37f))+Z*(k*7.83f)+Y*(.014f+i*.002f);
                    G(at).Tri(at-X*.098f,at+X*.122f,at-Z*k*Wear42(3.14f,6.87f)-X*k*2.34f,Ink(0x352422));
                }
            }
        }
        void Cinders42(V p){
            for(int i=0;i<12;i++){
                V d=Dir(i*PI/6),a=p+d*15.7f,u=V.Cross(Y,d);
                Talus42(a,25,2.16f,Ink(0x433c3b));
                for(int j=0;j<8;j++){
                    V q=a-d*Wear42(1.14f,5.06f)+u*Wear42(-1.54f,1.12f)+Y*Wear42(.011f,.031f);
                    Shard42(q,d,Wear42(.35f,1.32f),Wear42(.31f,.87f),Weather42(Spire42,.47f,.85f));
                }
                if(i%3==0){
                    V q=a-d*1.77f+u*1.6f+Y*.09f;
                    Fetters42(q,q-d*5.57f-u*.81f,0);
                }
            }
        }
        void Cathedral42(){
            V p=WildFinal;
            // Ruins outside the circular combat boundary. Keep the two southern
            // bays open so the camera can see the king and the telegraphs.
            for(int i=0;i<16;i++){
                if(i>=7&&i<=9)continue;
                float angle=PI*i/8;
                V d=Dir(angle),q=p+d*22.47f,top=q+Y*6.1f;
                if(i==0)continue;
                Pier42(q,6.1f,1.14f);
                if(i!=1&&i!=10){
                    V previous=p+Dir(angle-PI/8)*22.47f+Y*6.1f;
                    Vault42(previous,top,4.78f,.94f,i%4==2);
                }
                Shroud42(top-d*1.21f,V.Cross(Y,d),1.83f,Wear42(3.8f,5.29f),i%3==0?Ink(0x433b38):Rag42);
            }
            foreach(int s in sides){
                for(int j=0;j<3;j++){
                    V at=p+X*(s*Wear42(12.4f,14.5f))+Z*Wear42(-8,8);
                    Talus42(at,35,2.08f,Spire42);
                    if(j==0)Gear42(at,1.03f);
                }
            }
        }
        void Sanctums42(){
            for(int id=0;id<Isles.Length;id++){
                WildSite site=Isles[id];V p=site.p;
                switch(site.type){
                    case "church":Nave42(p,id);break;
                    case "tower":case "bell":case "fort":Derelict42(p,id);break;
                    case "shrine":Reliquary42(p,id,Hue(site));break;
                    case "altar":Cinders42(p);break;
                    case "beast":Ossuary42(p);continue;
                    default:continue;
                }
                if(site.type=="tower"||site.type=="bell"||site.type=="fort"||id==14)Gatehouse42(p,id);
                Aisles42(p,id,Clearing(site.type)+1.35f);
            }
            Cathedral42();
        }
    }
}
