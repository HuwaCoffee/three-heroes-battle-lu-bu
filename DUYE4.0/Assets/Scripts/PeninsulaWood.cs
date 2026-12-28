using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

// A cutaway lumber store. Local coordinates below are relative to the north yard.
// Leave the central lane, the carrier's side door and the west trail unobstructed.
public partial class Ash
{
    sealed partial class Wildland
    {
        static readonly Color Wood41Heart = Ink(0x975433), Wood41Edge = Ink(0xd39454),
            Wood41Bark = Ink(0x6b3b28), Wood41End = Ink(0xe7ab67),
            Wood41Rail = Ink(0x583129), Wood41Strap = Ink(0x48404a), Wood41Bolt = Ink(0xad9785);

        // A squared timber between two points, including diagonal braces and rafters.
        void Wood41Beam(V a, V b, float w, float h, Color shade)
        {
            var g = G(a);
            V d = (b-a).normalized;
            V u = V.Cross(Abs(d.y)>.997f ? Z : Y,d).normalized;
            V v = V.Cross(d,u)*(.5f*h);
            u *= .5f*w;
            g.Quad(a-u-v,a+u-v,b+u-v,b-u-v,shade);
            g.Quad(a-u-v,a-u+v,b-u+v,b-u-v,shade);
            g.Quad(a+u-v,a+u+v,b+u+v,b+u-v,shade);
            g.Quad(a-u+v,a+u+v,b+u+v,b-u+v,Tone(shade,1.05f,1.15f));
            g.Quad(a-u-v,a+u-v,a+u+v,a-u+v,shade);
            g.Quad(b-u-v,b+u-v,b+u+v,b-u+v,shade);
        }

        // A section of the floor is sunlit through the missing roof boards.
        // Make floor seams real geometry so the wood remains crisp at either zoom.
        void Wood41Floor(V center)
        {
            var g=G(center);
            V P(float x,float z,float h=.039f)=>center+new V(x,h,z);
            g.Quad(P(-7,-8,.012f),P(7,-8,.012f),P(7,8,.012f),P(-7,8,.012f),Ink(0x482a20));
            for(int i=0;i<28;i++)
            {
                float x=-7+i*.5f;
                float start=-8;
                while(start<7.99f)
                {
                    float end=start+Rng(3.4f,6.1f);
                    if(end>6.55f)end=8;
                    float left=x+.009f,right=x+.492f;
                    float z=start+.012f,b=end-.009f;
                    float bright=Abs(x+.25f)<3.25f?.875f:.70f;
                    var c=Tone(Ink(0xd09762),.84f*bright,1.08f*bright);
                    g.Quad(P(left,z),P(right,z),P(right,b),P(left,b),c);
                    g.Quad(P(left,z,.041f),P(left+.021f,z,.041f),P(left+.021f,b,.041f),P(left,b,.041f),Tone(c,1.13f,1.19f));
                    float w=Rng(.06f,.37f);
                    g.Tri(P(x+w,z,.042f),P(x+w+.034f,z,.042f),P(x+w+.011f,Lerp(z,b,.69f),.042f),Tone(c,.73f,.84f));
                    if(i%3!=1)
                    {
                        V nail=P(x+.12f,z+.15f,.046f);
                        g.Quad(nail-X*.038f,nail+Z*.04f,nail+X*.038f,nail-Z*.04f,Wood41Strap);
                    }
                    start=end;
                }
            }
            foreach(int sign in sides)
            {
                V foot=P(0,sign*8,.017f);
                Box(foot,7.1f,.048f,.29f,Wood41Heart);
                for(int j=0;j<9;j++)Box(foot+Y*.049f+X*(j-4)*.79f,.068f,.01f,.067f,Wood41Strap);
                // Twin wagon ruts extend out onto the loose earth.
                for(int j=0;j<12;j++)
                {
                    float z=-8.28f-j*.55f;
                    float drift=.27f*Sin(j*.24f)-j*.11f;
                    float t=sign*1.05f+drift;
                    float next=sign*1.05f+.27f*Sin((j+1)*.24f)-(j+1)*.11f;
                    float width=Rng(.089f,.148f)*(1-j*.057f);
                    var tint=Tone(Ink(0x976e48),.90f,1.06f);
                    g.Quad(P(t-width,z,.016f),P(t+width,z,.016f),P(next+width,z-.54f,.016f),P(next-width,z-.54f,.016f),tint);
                }
            }
        }

        void Wood41Post(V foot,float height)
        {
            Box(foot,.73f,.59f,.73f,Tone(Ink(0x82756c)));
            Box(foot+Y*.59f,.82f,.13f,.82f,Ink(0xb9a68e));
            Box(foot+Y*.72f,.51f,height-.72f,.51f,Tone(Wood41Heart));
            Box(foot+Y*.72f-X*.206f-Z*.259f,.042f,height-.79f,.019f,Wood41Edge);
            Box(foot+Y*height,.55f,.063f,.55f,Wood41End);
            Box(foot+Y*(height+.064f),.39f,.008f,.39f,Wood41Heart);
            foreach(float v in new[]{.74f,height-.65f})
            {
                V q=foot+Y*v;
                Box(q,.56f,.166f,.56f,Wood41Strap);
                foreach(int k in sides)
                    Box(q+X*(k*.168f)+Y*.054f-Z*.285f,.061f,.065f,.028f,Wood41Bolt);
            }
            Block(foot,.37f);
        }

        void Wood41Lantern(V hook)
        {
            V c=hook-Y*.65f;
            Pole(hook,c+Y*.31f,.031f,.03f,Wood41Strap);
            Pole(c+Y*.19f,c+Y*.36f,.36f,.067f,Wood41Rail,4);
            Pole(c+Y*.18f,c+Y*.233f,.369f,.369f,Brass,4);
            Box(c-Y*.218f,.395f,.415f,.395f,Ink(0xffdc73,0));
            Box(c-Y*.274f,.51f,.077f,.51f,Wood41Strap);
            Box(c-Y*.305f,.425f,.045f,.425f,Brass);
            foreach(int i in sides)foreach(int j in sides)
                Box(c-Y*.209f+(X*i+Z*j)*.195f,.052f,.423f,.052f,Wood41Bark);
            Box(c-Y*.21f-Z*.199f,.23f,.362f,.009f,Ink(0xfff6b2,0));
            lamps.Add((c,.71f,Ink(0xff9223,0)));
        }

        // Swallowtail pennant, woven border and three-tier spruce emblem.
        void Wood41Flag(V basePos)
        {
            V t=basePos+Y*3.9f;
            var g=G(basePos);
            Pole(basePos,t+Y*.17f,.072f,.058f,Wood41Rail);
            Pole(t-X,t+X,.072f,.072f,Wood41Edge);
            foreach(int k in sides)
            {
                V q=t+X*k*.935f;
                Pole(q-Y*.09f,q+Y*.09f,.121f,.121f,Brass,6);
                Box(t+X*(k*.57f)-Y*.25f-Z*.064f,.106f,.351f,.056f,Wood41End);
            }
            V Flag(float u,float v)=>t+new V(.78f*u,-.158f-v*(2.21f+.53f*Abs(u)+.17f*Sin(u*20.16f)),-.097f-.113f*v+.067f*Cos(5.4f*u));
            for(int i=0;i<10;i++)
            {
                float a=-1+.2f*i,b=a+.2f;
                Color silk=i==0||i==9?Ink(0xc89f63,.52f):Tone(Ink(0x264365,.52f),.85f,1.27f);
                g.Quad(Flag(a,0),Flag(b,0),Flag(b,1),Flag(a,1),silk);
                g.Quad(Flag(a,.95f)-Z*.01f,Flag(b,.95f)-Z*.01f,Flag(b,1)-Z*.01f,Flag(a,1)-Z*.01f,Brass);
            }
            V Leaf(float x,float h)=>t+X*x-Y*h-Z*(.24f+h*.043f);
            Color gold=Ink(0xd5b775,.52f);
            for(int j=0;j<3;j++)
            {
                float w=.265f+j*.078f,h=.565f+j*.30f;
                g.Tri(Leaf(0,h),Leaf(w,h+.544f),Leaf(-w,h+.544f),gold);
            }
            g.Quad(Leaf(-.065f,1.63f),Leaf(.065f,1.63f),Leaf(.065f,1.99f),Leaf(-.065f,1.99f),gold);
        }

        void Wood41Stockade(V a,V b,float h)
        {
            V d=(b-a).normalized;
            V left=V.Cross(Y,d);
            int count=Max(2,CeilToInt((b-a).magnitude/.358f));
            for(int i=0;i<count;i++)
            {
                V p=V.Lerp(a,b,(i+.5f)/count)+left*Rng(-.03f,.03f);
                V top=p+Y*(h+Rng(-.33f,.15f))+d*Rng(-.086f,.086f);
                Pole(p,top,.227f,.196f,Tone(Wood41Bark,.83f,1.3f),7);
                Pole(top,top+Y*Rng(.29f,.56f),.196f,0,Tone(Wood41End,.82f,1.03f),7);
            }
            foreach(float s in new[]{.28f,.78f})
            {
                V rail=Y*(s*h)+left*.21f;
                Wood41Beam(a+rail,b+rail,.13f,.169f,Wood41Heart);
                for(int i=0;i<count;i+=3)
                    Box(V.Lerp(a,b,(i+.5f)/count)+rail+left*.081f-Y*.035f,.064f,.07f,.064f,Wood41Bolt);
            }
            Wall41((a+b)*.5f,Abs(b.x-a.x)+.36f,Abs(b.z-a.z)+.36f);
        }

        void Wood41Wing(V hall,int side,float begin,float end)
        {
            // The east wall is split at the side entrance. Only the outer roof bays remain.
            V north=hall+X*(side*6.88f);
            float len=end-begin;
            V mid=north+Z*((begin+end)*.5f);
            int n=RoundToInt(len/.41f);
            Wall41(mid,.47f,len);
            for(int i=0;i<n;i++)
            {
                V p=north+Z*(begin+len*(i+.5f)/n);
                Box(p,.26f,Rng(2.93f,3.06f),len/n-.014f,Tone(Wood41Bark,.74f,1.24f));
            }
            Box(mid+Y*.28f,.42f,.23f,len,Wood41Rail);
            Box(mid+Y*2.89f,.49f,.28f,len+.16f,Wood41Heart);
            Box(mid+Y*1.35f,.386f,.135f,len,Wood41Heart);
            int posts=CeilToInt(len/4.1f);
            for(int j=0;j<=posts;j++)
            {
                V post=north+Z*Lerp(begin,end,j/(float)posts);
                Box(post,.49f,3.29f,.46f,Tone(Wood41Heart));
                Box(post+Y*2.61f,.55f,.139f,.505f,Wood41Strap);
                if(j!=posts)
                    Wood41Beam(post-X*(.18f*side)+Y*2.89f+Z*1.04f,post-X*(.18f*side)+Y*1.78f,.15f,.197f,Wood41Heart);
            }
            float width=side>0?1.49f:.74f;
            var g=G(mid);
            V Eave(float y,float z)=>north+X*side*(.34f-y*width)+Y*(3.13f+y*width*.76f)+Z*z;
            float start=begin-.25f,finish=end+.25f;
            g.Quad(Eave(0,start),Eave(0,finish),Eave(1,finish),Eave(1,start),Wood41Rail);
            int rows=side>0?5:3;
            for(int row=0;row<rows;row++)
            {
                float t=row/(float)rows,to=t+1f/rows;
                for(float i=start-(row%2)*.285f;i<finish-.04f;i+=.575f)
                {
                    float z=Max(i,start)+.008f,z1=Min(i+.567f,finish);
                    float overhang=Rng(.035f,.065f);
                    V a=Eave(t,z)+Y*overhang,b=Eave(t,z1)+Y*overhang;
                    g.Quad(a,b,Eave(to,z1)+Y*.023f,Eave(to,z)+Y*.023f,Tone(Ink(0xa55640),.74f,1.28f));
                    g.Quad(a,b,b-Y*.05f,a-Y*.05f,Wood41Rail);
                }
            }
            Wood41Beam(Eave(1,start),Eave(1,finish),.18f,.13f,Wood41Edge);
            Wood41Beam(Eave(0,start)-Y*.085f,Eave(0,finish)-Y*.085f,.197f,.22f,Wood41Rail);
            foreach(float z in new[]{start,finish})Wood41Beam(Eave(0,z),Eave(1,z),.18f,.17f,Wood41Heart);
        }

        void Wood41Gate(V passage,bool rear)
        {
            const float gap=3.83f,lintel=3.81f;
            foreach(int k in sides)
            {
                V foot=passage+X*(k*gap);
                Wood41Post(foot,4.3f);
                V cap=foot+Y*lintel;
                Wood41Beam(cap-Y*1.1f,cap-X*(1.15f*k),.238f,.24f,Wood41Heart);
                Box(cap-Z*.007f-X*(.62f*k)-Y*.22f,.26f,.46f,.494f,Wood41Strap);
                Box(cap-X*(.62f*k)-Z*.262f-Y*.05f,.086f,.091f,.081f,Wood41Bolt);
                // Fitted iron corner plate with three brass studs.
                V plate=cap-Y*.51f-Z*.294f;
                Box(plate-Y*.14f,.436f,.265f,.055f,Wood41Strap);
                for(int rivet=-1;rivet<=1;rivet++)
                {
                    V q=plate+X*(rivet*.142f)-Z*.037f;
                    Box(q-Y*.038f,.072f,.076f,.052f,Wood41End);
                }
                if(!rear)
                {
                    Wood41Stockade(passage+X*(k>0?4.17f:-7.15f),passage+X*(k>0?7.15f:-4.17f),3.21f);
                    Wood41Flag(passage+X*(k*5.54f)-Z*.47f);
                    V hook=foot-X*(k*.63f)+Y*3.01f-Z*.57f;
                    Pole(hook,foot+Y*2.94f,.057f,.053f,Wood41Strap,5);
                    Wood41Lantern(hook);
                    Wood41Fern(foot+X*k*.83f-Z*.71f,.58f);
                    Wood41Fern(foot+X*k*2.97f-Z*.72f,.86f);
                    Wood41Fern(foot+X*k*2.22f-Z*.91f,.42f);
                }
                else
                {
                    V tip=passage+Y*5.37f;
                    Wood41Beam(cap+Y*.25f,tip,.398f,.32f,Wood41Heart);
                    Wood41Beam(cap+Y*.4f,tip+Y*.149f,.401f,.073f,Wood41Edge);
                    V leaf=foot+X*k*1.48f;
                    for(int j=0;j<8;j++)Box(leaf+X*(j-3.5f)*.282f,.27f,3.14f,.21f,Tone(Wood41Heart));
                    Wall41(leaf,2.29f,.3f);
                    Wood41Beam(leaf-X*k*1.11f+Y*2.88f-Z*.131f,leaf+X*k*1.11f+Y*.34f-Z*.131f,.132f,.136f,Wood41Edge);
                    foreach(float y in new[]{.34f,2.88f})Box(leaf+Y*y-Z*.086f,2.32f,.17f,.19f,Wood41Rail);
                    V pull=leaf-X*(k*.774f)+Y*1.41f-Z*.299f;
                    Box(pull-Y*.163f,.281f,.431f,.066f,Wood41Strap);
                    Box(pull+Y*.118f-Z*.062f,.128f,.131f,.135f,Wood41End);
                    V last=pull+Y*.137f-Z*.099f;
                    for(int n=1;n<=10;n++)
                    {
                        float q=n*PI*.2f;
                        V next=pull+(X*Sin(q)+Y*Cos(q))*.137f-Z*.099f;
                        Pole(last,next,.036f,.036f,Wood41End,6);
                        last=next;
                    }
                    foreach(float y in new[]{.43f,2.97f})
                    {
                        V hinge=leaf+X*(k*.73f)+Y*y-Z*.207f;
                        Box(hinge-Y*.072f,.814f,.153f,.081f,Wood41Strap);
                        foreach(int pin in sides)
                            Box(hinge+X*pin*.271f-Y*.038f-Z*.047f,.078f,.077f,.043f,Brass);
                    }
                }
            }
            Box(passage+Y*(lintel-.18f),7.49f,.351f,.435f,Wood41Heart);
            Box(passage+Y*(lintel+.17f),7.49f,.052f,.442f,Wood41Edge);
            if(rear)Box(passage+Y*(lintel+.165f),.244f,1.46f,.24f,Wood41Heart);
            else
            {
                Box(passage+Y*(lintel-.21f),.36f,.47f,.49f,Wood41Strap);
                for(int j=-1;j<=1;j++)
                    Box(passage+Y*(lintel+j*.123f)-Z*.268f,.075f,.08f,.076f,Wood41End);
            }
        }

        void Wood41Log(V p,V forward,float radius,float length)
        {
            V end=p+forward*length;
            Pole(p,end,radius,radius*.954f,Tone(Wood41Bark,.94f,1.46f),9);
            var g=G(p);
            V side=V.Cross(Y,forward);
            foreach(int k in sides)
            {
                V tip=k==1?end:p;
                float r=k==1?radius*.954f:radius;
                V edge=tip+Y*r;
                for(int i=1;i<=9;i++)
                {
                    float a=i*2*PI/9;
                    V next=tip+(Y*Cos(a)+side*Sin(a))*r;
                    g.Tri(tip,next,edge,Wood41End);
                    if(k<0)
                    {
                        V u=V.Lerp(tip,next,.64f)-forward*.005f,v=V.Lerp(tip,edge,.64f)-forward*.005f;
                        g.Quad(u,v,V.Lerp(v,tip,.16f),V.Lerp(u,tip,.16f),Wood41Heart);
                    }
                    edge=next;
                }
            }
            Pole(p+Y*radius*.991f,end+Y*radius*.956f,.017f,.013f,Wood41Edge,4);
        }

        void Wood41Rack(V p,bool sawn)
        {
            const float half=1.95f;
            Wall41(p,2.38f,half*2+.28f);
            foreach(int side in sides)
            {
                Box(p+Z*side*1.56f,2.61f,.27f,.28f,Wood41Rail);
                Box(p+Z*side*1.56f+Y*.27f,2.67f,.08f,.32f,Wood41Edge);
                foreach(int hand in sides)
                {
                    V peg=p+Z*side*1.56f+X*(hand*1.19f);
                    Box(peg,.13f,1.48f,.16f,Wood41Heart);
                    Box(peg+Y*1.26f,.16f,.109f,.185f,Wood41Strap);
                }
            }
            if(sawn)
            {
                for(int j=0;j<4;j++)
                for(int i=0;i<(j==3?4:5);i++)
                {
                    V beam=p+X*(i-2)*.423f+Y*(.35f+j*.294f)+Z*Rng(-.093f,.171f);
                    Box(beam,.407f,.283f,3.91f,Tone(Wood41Edge,.81f,1.24f));
                    Box(beam-Z*1.957f,.4f,.28f,.017f,Tone(Wood41End));
                }
            }
            else for(int j=0;j<3;j++)
            for(int i=0;i<4-j;i++)
            {
                V start=p+Y*(.626f+j*.453f)+X*((i-1.5f+j*.5f)*.531f)-Z*(half+Rng(-.11f,.127f));
                Wood41Log(start,Z,.269f,Rng(3.84f,4.06f));
            }
        }

        void Wood41Box(V p,float s)
        {
            Box(p,s,s,s,Wood41Bark);
            for(int i=0;i<4;i++)
            {
                Box(p+X*(i-1.5f)*s*.25f+Y*s,s*.232f,.024f,s,Tone(Wood41Heart));
                Box(p+X*(i-1.5f)*s*.25f-Z*s*.5f,s*.232f,s,.023f,Tone(Wood41Heart));
            }
            foreach(int k in sides)
            {
                Box(p+X*k*s*.462f-Y*.019f,s*.091f,s*1.106f,s*1.084f,Wood41Edge);
                Box(p+Y*s*(k>0?.98f:.024f),s*1.05f,s*.09f,s*1.08f,Wood41Edge);
            }
            Wood41Beam(p+Y*s*.11f-Z*s*.515f-X*s*.41f,p+Y*s*.953f-Z*s*.515f+X*s*.41f,.079f,.092f,Wood41Edge);
            Wood41Beam(p+(Y*1.036f-X*.409f-Z*.45f)*s,p+(Y*1.036f+X*.409f+Z*.45f)*s,.089f,.079f,Wood41Edge);
        }

        void Wood41Cask(V p)
        {
            Pole(p,p+Y*.622f,.419f,.52f,Wood41Heart,12);
            Pole(p+Y*.62f,p+Y*1.25f,.52f,.413f,Wood41Heart,12);
            for(int j=0;j<12;j++)
            {
                V d=Dir(j*PI/6);
                Pole(p+d*.417f,p+Y*.62f+d*.52f,.019f,.021f,Wood41Rail,4);
                Pole(p+Y*.62f+d*.52f,p+Y*1.25f+d*.413f,.021f,.019f,Wood41Rail,4);
            }
            foreach(float a in new[]{.11f,.6f,1.09f})
            {
                float r=.553f-Abs(a-.6f)*.141f;
                Pole(p+Y*a,p+Y*(a+.077f),r,r,Wood41Strap,12);
            }
            Band(p,.38f,.06f,Wood41Edge,1.259f,12);
            Block(p,.497f);
        }

        void Wood41Cart(V p)
        {
            Wall41(p,5.04f,2.42f);
            Box(p+Y*.798f,4.61f,.2f,1.85f,Wood41Rail);
            foreach(int side in sides)
            {
                V axle=p+X*side*1.55f+Y*.693f;
                Pole(axle-Z*1.32f,axle+Z*1.32f,.138f,.138f,Wood41Rail,8);
                Box(p+Z*side*.94f+Y*.93f,4.79f,.24f,.161f,Wood41Heart);
                foreach(int k in sides)
                {
                    V hub=axle+Z*k*1.086f;
                    V rim=hub+Y*.656f;
                    for(int i=1;i<=12;i++)
                    {
                        float a=i*PI/6;
                        V dir=X*Sin(a)+Y*Cos(a);
                        V next=hub+dir*.656f;
                        Wood41Beam(rim,next,.159f,.139f,Wood41Rail);
                        Pole(rim+Z*k*.087f,next+Z*k*.087f,.035f,.035f,Wood41Bolt,5);
                        Pole(hub,next,.051f,.043f,Wood41Edge,5);
                        rim=next;
                    }
                    Pole(hub,hub+Z*k*.238f,.153f,.13f,Brass,9);
                    V peg=p+Z*(k*.859f)+X*(side*1.36f);
                    Box(peg+Y*.91f,.149f,1.36f,.14f,Wood41Heart);
                    Box(peg+Y*2.18f,.17f,.105f,.163f,Wood41Strap);
                }
            }
            for(int j=0;j<2;j++)for(int i=0;i<3-j;i++)
                Wood41Log(p-X*Rng(2.16f,2.37f)+Z*((i-1+j*.5f)*.514f)+Y*(1.26f+j*.452f),X,.258f,4.47f);
            foreach(int k in sides)
            {
                V l=p+X*(k*1.36f)+Y*2.022f;
                Pole(l-Z*.82f,l-Z*.332f+Y*.29f,.047f,.047f,Brass);
                Pole(l-Z*.332f+Y*.29f,l+Z*.332f+Y*.29f,.047f,.047f,Brass);
                Pole(l+Z*.332f+Y*.29f,l+Z*.82f,.047f,.047f,Brass);
            }
        }

        void Wood41Fire(V p)
        {
            Block(p,1.12f);
            Pole(p,p+Y*.124f,1.21f,1.11f,Coal,13);
            for(int i=0;i<14;i++)
            {
                V s=p+Dir(i*PI/7)*1.1f;
                Pole(s,s+Y*Rng(.27f,.46f),.309f,.225f,Tone(Ashlar),6);
                V coals=p+Dir(1.42f*i)*Rng(.27f,.84f)+Y*.131f;
                Pole(coals,coals+Y*.083f,.154f,.112f,Ink(i%2==0?0xfb602b:0xab381e,0),5);
            }
            for(int i=0;i<7;i++)
            {
                V d=Dir(i*PI*2/7);
                Pole(p+d*.939f+Y*.278f,p-d*.13f+Y*1.088f,.161f,.084f,Tone(Wood41Bark),7);
            }
            lamps.Add((p+Y*.451f,1.23f,Ember));
            foreach(int k in sides)
            {
                V s=p+X*(k*.64f)+Z*(k*2.19f);
                Pole(s,s+Y*.55f,.47f,.39f,Wood41Bark,8);
                Pole(s+Y*.548f,s+Y*.598f,.39f,.382f,Wood41End,8);
                Band(s,.241f,.031f,Wood41Heart,.607f,9);
                Block(s,.412f);
            }
        }

        // Old masonry frames the switchback, leaving the entire track to its east.
        void Wood41Ruin(V p)
        {
            V Ground(V v)=>v+Y*Floor41(v);
            var g=G(p);
            foreach(int k in sides)
            {
                V start=Ground(p+X*(k*.968f));
                for(int j=0;j<3;j++)
                    Box(start+Y*(j*.481f),.585f,.462f,.65f,Tone(Ink(0xa59888)));
                for(int j=0;j<5;j++)
                {
                    V foot=Ground(p+X*(k*(1.663f+j*.807f)));
                    int high=j==4?3:j==1?1:2;
                    for(int n=0;n<high;n++)Box(foot+Y*(n*.438f),.774f,.422f,.612f,Tone(Ink(0x928b81)));
                    Box(foot+Y*(high*.438f),.801f,.095f,.691f,Tone(Cut));
                }
                Wall41(start+X*(k*2.03f),4.63f,.641f);
            }
            V top=Ground(p)+Y*1.452f;
            for(int j=0;j<9;j++)
            {
                float a=PI*j/9+.012f,b=PI*(j+1)/9-.012f;
                V d=X*Cos(a)+Y*Sin(a),m=X*Cos(b)+Y*Sin(b);
                float r=j==4?1.33f:1.235f;
                V u=top+d*.686f,v=top+m*.686f,w=top+m*r,t=top+d*r;
                V side=Z*.347f;
                var color=Tone(Ink(0xb9aa94));
                g.Quad(u-side,v-side,w-side,t-side,color);
                g.Quad(u+side,v+side,w+side,t+side,color);
                g.Quad(w-side,t-side,t+side,w+side,color);
                g.Quad(u-side,v-side,v+side,u+side,Ashlar);
                g.Quad(u-side,t-side,t+side,u+side,Ashlar);
                g.Quad(v-side,w-side,w+side,v+side,Ashlar);
            }
        }

        // Short evergreen fans and wildflowers are only surface dressing.
        void Wood41Fern(V p,float size)
        {
            var g=G(p);
            for(int i=0;i<27;i++)
            {
                V d=Dir(p.z+i*2.39996f),right=V.Cross(Y,d);
                float spread=(.39f+.6f*Abs(Sin(i*3.78f+p.x)))*size;
                float height=(.35f+.51f*Abs(Cos(i*.64f+p.z)))*size;
                V stem=p+d*(spread*.12f)-Y*.05f;
                V mid=stem+d*(spread*.57f)+Y*(height*.81f);
                V edge=right*size*.139f;
                V outer=mid-Y*size*.133f;
                V tip=stem+d*spread+Y*height;
                Color top=Ink(i%4==0?0xa9ae48:i%4==1?0x709537:i%4==2?0x477040:0x588050);
                Color baseLeaf=Ink(i%3==1?0x2a5442:0x3a653e);
                g.Tri(stem,outer-edge,mid,baseLeaf);
                g.Tri(stem,outer+edge,mid,baseLeaf);
                g.Tri(tip,outer-edge,mid,top);
                g.Tri(tip,outer+edge,mid,baseLeaf);
                if(i%7==2)
                {
                    V flower=tip+Y*.077f;
                    Pole(tip,flower,.014f,.01f,baseLeaf,3);
                    Pole(flower,flower+Y*.083f,.055f,.091f,Ink(0xffc348),5);
                }
            }
        }

        // Uneven split stones have clipped corners, a worn front edge and a
        // recessed foundation. They sit on the same continuous slope as before.
        void Wood41Step(V center,float length,float depth,float angle,float key)
        {
            V u=Dir(PI*.5f+angle),v=Dir(angle);
            float w=length*.5f,h=depth*.5f;
            V P(float x,float z)=>center+u*x+v*z;
            V[] rim={P(-w+.159f,-h),P(w-.113f,-h+.024f),P(w,-h+.099f),
                     P(w-.016f,h-.075f),P(w-.122f,h),P(-w+.114f,h-.023f),
                     P(-w,h-.094f),P(-w+.01f,-h+.076f)};
            Color top=Color.Lerp(Ink(0x776a61),Ink(0xb69d80),key);
            Color lip=Color.Lerp(Ink(0x968470),Ink(0xd6b787),key);
            var g=G(center);
            for(int i=0;i<8;i++)
            {
                V a=rim[i],b=rim[(i+1)%8];
                V c=V.Lerp(a,center,.075f)+Y*.054f,d=V.Lerp(b,center,.075f)+Y*.054f;
                g.Quad(a-Y*.246f,b-Y*.246f,b,a,Ink(0x5d4c45));
                g.Quad(a,b,d,c,i<2||i==7?lip:top);
                g.Tri(c,d,center+Y*.069f,top);
            }
        }

        void Wood41Trail(V yard)
        {
            Wood41Ruin(yard-X*26.2f-Z*22.71f);
            int flight=0;
            foreach(float begin in new[]{-22.83f,-17.61f,-11.83f})
            {
                for(int j=0;j<6;j++)
                {
                    float phase=flight*2.14f+j*.277f;
                    V p=yard-X*(18+.316f*Cos(phase))+Z*(begin+j*.527f);
                    float w=Rng(1.57f,1.92f),seam=Rng(-.637f,.612f);
                    float angle=Rng(-.027f,.024f)+.065f*Sin(phase);
                    float depth=Rng(.475f,.546f),first=Rng(.08f,.98f),second=Rng(.03f,.74f);
                    V axis=Dir(PI*.5f+angle);
                    V c=p+Y*(Floor41(p+Z*.238f)+.017f);
                    if((j+flight)%4==0)
                    {
                        Box(c-Y*.133f,w*2.13f,.231f,.334f,Wood41Bark,angle);
                        Box(c+Y*.099f,w*2.13f,.015f,.23f,Wood41Heart,angle);
                        foreach(int k in sides)
                        {
                            V head=c+axis*(k*w*.853f);
                            Box(head+Y*.087f,.16f,.038f,.35f,Wood41Strap,angle);
                            Box(head+Y*.125f,.062f,.026f,.071f,Brass,angle);
                        }
                    }
                    else
                    {
                        Wood41Step(c+axis*((seam-w)*.5f),w+seam-.013f,depth,angle,first);
                        Wood41Step(c+axis*((seam+w)*.5f)-Y*.012f,w-seam-.02f,depth*.94f,angle,second);
                    }
                    foreach(int k in sides)
                    {
                        V q=p+axis*(k*(w+.134f));
                        q+=Y*Floor41(q);
                        if((j+flight+k+1)%3==0)Wood41Fern(q,.43f+first*.287f);
                        else Pole(q-Y*.05f,q+Y*(.12f+.16f*first),.175f+.145f*second,.153f,Ink(0x867565),6);
                    }
                }
                flight++;
            }
            // The trail bends east just ahead. Set both halves into the hillside
            // before the turn so a player can run straight through the gap.
            V gate=yard-X*17.63f-Z*2.23f;
            foreach(int sign in sides)
            {
                V foot=gate+X*(sign*3.09f);
                V far=gate+X*(sign*5.65f);
                float ground=Min(Floor41(foot),Floor41(far))-.15f;
                foot+=Y*ground;
                far+=Y*ground;
                if(sign<0)Wood41Stockade(far,foot,2.61f);
                else Wood41Stockade(foot,far,2.61f);
                Box(foot,.34f,2.94f,.34f,Wood41Heart);
                Box(foot+Y*2.52f,.396f,.154f,.396f,Wood41Strap);
                Wood41Fern(foot-Z*.59f+Y*.18f,.69f);
                V fall=foot+X*(sign*.22f)-Z*.68f;
                Pole(fall,fall+Y*.71f+X*sign*1.53f,.14f,.16f,Wood41Bark);
                Pole(fall+Y*.71f+X*sign*1.53f,fall+Y*.828f+X*sign*1.82f,.16f,0,Wood41End);
            }
        }

        void BuildWood41()
        {
            V yard=Isles[29].p,hall=yard+X*2-Z*11;
            Wood41Floor(hall);
            Wood41Wing(hall,-1,-8,8);
            Wood41Wing(hall,1,-8,-2.1f);
            Wood41Wing(hall,1,2.1f,8);
            Wood41Gate(hall-Z*8,false);
            Wood41Gate(hall+Z*8,true);
            foreach(int k in sides)
            {
                foreach(int back in sides)
                {
                    V foot=hall+X*(k*3.83f)+Z*(back*3.76f);
                    Wood41Post(foot,3.84f);
                    V cap=foot+Y*3.43f;
                    Wood41Beam(cap-X*k*.31f,cap+X*k*3.21f,.354f,.318f,Wood41Heart);
                    Wood41Beam(cap-Y*.947f,cap+X*k*1.003f,.206f,.208f,Wood41Heart);
                    Box(cap+X*k*.58f-Y*.191f,.157f,.383f,.411f,Wood41Strap);
                    V hook=cap-X*k*.71f-Z*.21f;
                    Pole(hook,cap,.044f,.044f,Brass,4);
                    Wood41Lantern(hook);
                    if(k<0)
                    {
                        V shelf=cap-X*2.65f-Z*.32f;
                        Pole(shelf,cap-X*2.65f,.047f,.047f,Wood41Rail);
                        Wood41Lantern(shelf);
                    }
                }
            }
            V Frame(float x,float z)=>yard+X*x+Z*z;
            Wood41Rack(Frame(-3.27f,-14.81f),false);
            Wood41Rack(Frame(-3.27f,-6.02f),false);
            Wood41Rack(Frame(7.26f,-15.67f),true);
            Wood41Rack(Frame(7.26f,-6.21f),true);
            Wood41Rack(Frame(10.89f,-16.3f),false);
            V stores=Frame(-3.51f,-10.53f);
            Wood41Box(stores,1.14f);
            Wood41Box(stores+Z*1.17f,.934f);
            Wood41Box(stores+Y*1.236f,.714f);
            Wood41Box(stores+X*1.25f,.993f);
            Wall41(stores+X*.598f+Z*.55f,2.39f,2.19f);
            Wood41Cask(Frame(6.19f,-18.152f));
            Wood41Cask(Frame(10.44f,-6.58f));
            Wood41Stockade(Frame(9.08f,-19),Frame(12.41f,-19),2.52f);
            Wood41Stockade(Frame(12.41f,-19),Frame(12.41f,-14.05f),2.42f);
            Wood41Stockade(Frame(9,-3),Frame(13.29f,-3),2.61f);
            Wood41Stockade(Frame(-11.64f,-2.93f),Frame(-5.28f,-2.93f),2.09f);
            Wood41Cart(Frame(-6.52f,11.76f));
            Wood41Fire(Frame(11.67f,6.61f));
            Wood41Trail(yard);
        }
    }
}
