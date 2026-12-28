using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // All dimensions below are in metres relative to the yard at site 13.
        // The ravine, stair walking surface and platform boundary are in the
        // terrain layer. The masonry and timber here carry no physics bodies.
        static readonly Color
            FStone=Ink(0x958479), FLip=Ink(0xb4a08a), FDark=Ink(0x4d4541),
            FTimber=Ink(0x975c35), FEnd=Ink(0xbd8250), FRail=Ink(0x6a402a),
            FShadow=Ink(0x442b25), FSteel=Ink(0x48424a), FGold=Ink(0xe7ad56),
            FLit=Ink(0xffda68,0), FCoal=Ink(0x2d2424), FScarlet=Ink(0x943023,.52f);

        void BuildForge41()
        {
            V c=Isles[13].p;
            FBridge(c);
            FDeck(c);
            FSmithy(c);
            FFence(c);
            FWeathering(c);
            FTrims(c);
        }

        void FTrims(V c)
        {
            var g=G(c);
            // Anchor the outlying signal flag in a small timber and fieldstone
            // return. Keep the opening immediately south of it unobstructed.
            V previous=c+new V(-9.64f,0,2.837f);
            for(int i=0;i<=4;i++){
                V current=c+new V(-9.64f-i*1.24f,0,2.837f+i*.147f);
                float top=.896f+.19f*Sin(i*4.43f);
                Box(current,.235f,top,.248f,FRail);
                Box(current+Y*top,.244f,.047f,.252f,FEnd);
                if(i>0){
                    FBeam(current+Y*.52f,previous+Y*.48f,.122f,.172f,FTimber);
                    FBeam(current+Y*.57f,previous+Y*.112f,.087f,.124f,FRail);
                }
                V rock=current+new V(.332f,-.08f,.21f);
                FBlock(rock,.51f,.39f+.12f*Sin(1.31f*i),.49f,FStone);
                previous=current;
            }
            Wall41(c+new V(-12.16f,0,3.18f),4.83f,.33f);

            // Continuous carved caps, iron binding straps and post shoes read
            // as raised edges even with the camera directly up the stair axis.
            foreach(int sign in sides){
                V foot=c+new V(8+sign*1.884f,0,-5);
                V first=foot+new V(0,.84f,1.68f);
                V last=foot+new V(0,2.5f,5);
                V edge=X*(sign*.098f);
                FBeam(foot+edge-Y*.088f,last+edge-Y*.088f,.233f,.316f,FRail);
                FBeam(foot+edge+Y*.124f,last+edge+Y*.124f,.182f,.102f,FTimber);
                FBeam(first+Y*.93f,last+Y*.93f,.143f,.042f,Ink(0xe3b376));
                FBeam(first+Y*.346f,last+Y*.346f,.129f,.09f,FRail);
                for(int i=0;i<3;i++){
                    V column=V.Lerp(first,last,i*.5f);
                    Box(column+Y*.128f,.251f,.126f,.259f,FSteel);
                    FBlock(column+Y*1.066f,.301f,.083f,.304f,Ink(0xdba16b),.032f);
                    Box(column+Y*.215f-Z*.127f,.075f,.067f,.016f,FGold);
                }
                V outpost=c+new V(9+sign*2.894f,2.5f,.131f);
                FBeam(outpost+Y*.709f,outpost+Y*.709f+Z*4.74f,.181f,.155f,FTimber);
                FBeam(outpost+Y*.803f,outpost+Y*.803f+Z*4.74f,.158f,.045f,FEnd);
                for(int i=0;i<=3;i++){
                    V post=outpost+Z*(4.74f*i/3);
                    FBlock(post+Y*.987f,.288f,.087f,.291f,Ink(0xe1b17d),.019f);
                    Box(post+Y*.029f,.277f,.112f,.281f,FRail);
                    Box(post+Y*.127f,.278f,.076f,.285f,FSteel);
                }
            }
            for(int i=0;i<15;i++){
                V tread=c+new V(8,(i+1)/6f,-5+i/3f);
                Box(tread-Y*.024f,3.738f,.03f,.041f,Ink(0xd29e65));
                foreach(int side in sides)Box(tread+X*(side*1.63f)+Z*.083f,.045f,.007f,.045f,FSteel);
            }
            V fascia=c+new V(11.03f,2.265f,-.052f);
            Box(fascia,2.13f,.131f,.173f,FTimber);
            Box(fascia+Y*.116f,2.103f,.054f,.189f,FEnd);
            for(int j=0;j<3;j++){
                V cleat=fascia+X*((j-1)*.892f)-Y*.219f;
                Box(cleat,.119f,.441f,.216f,FSteel);
                Box(cleat-Z*.107f+Y*.289f,.06f,.064f,.021f,FGold);
            }

            // The western parapet is unbroken. The eastern cope terminates at
            // the repair instead of running across the replacement planks.
            for(int j=0;j<10;j++)foreach(int hand in sides){
                if(hand==1&&j>1&&j<8)continue;
                V a=c+new V(hand*2.917f,.014f,-15.496f+j);
                FBlock(a,.277f,.066f,.977f,j%3==0?FStone:FLip,.021f);
                // Soft green seams beside the wall; keep the crossing clear.
                if(j%3!=1){
                    V joint=a-X*(hand*.189f)+Z*.434f;
                    V tail=joint-Z*(.29f+.16f*Sin(j*1.78f));
                    g.Tri(joint+X*.065f,joint-X*.061f,tail,Ink(0x747542));
                    g.Tri(joint+Y*.018f,tail,tail+new V(.043f,.128f,-.027f),Ink(0x939244));
                }
                if(hand<0){
                    Box(a-X*.318f+Y*.674f,.434f,.027f,.961f,FLip);
                    Box(a-X*.133f+Y*.503f,.066f,.084f,.923f,FDark);
                }
            }
            foreach(int hand in sides)for(int end=0;end<2;end++){
                V a=c+new V(hand*3.312f,0,-16+end*10);
                FBlock(a+Y*.412f,.877f,.104f,.915f,FDark);
                FBlock(a+Y*.871f,.924f,.106f,.96f,FLip);
                FBlock(a+Y*1.192f,.89f,.062f,.873f,FLip);
                V clasp=a-Z*.455f+Y*.54f;
                Box(clasp,.244f,.288f,.047f,FSteel);
                Box(clasp+Y*.069f-Z*.032f,.109f,.111f,.024f,FGold);
            }
        }

        // Local weathering is deterministic, independent of surrounding scenery.
        void FWeathering(V c)
        {
            // End checks in the wooden treads and a few dark knots in the deck.
            var g=G(c);
            for(int i=0;i<15;i++){
                int sign=i%3==2?1:-1;
                V a=c+new V(8+sign*1.966f,(i+1)/6f+.002f,(i+.51f)/3-5);
                g.Tri(a,a+Z*.032f,a-X*(sign*(.61f+.31f*Sin(i*1.93f))),FRail);
            }
            for(int i=0;i<21;i++){
                V a=c+new V(9+2.12f*Sin(4.74f*i),2.505f,.287f+(i%12)*.41f);
                V b=a+X*(.41f+Sin(i*2.32f)*.226f);
                g.Tri(a-Z*.014f,a+Z*.013f,b,FTimber);
            }
            // Grasses cling to the lip of the gorge, around the mine cart and
            // on the exterior of the cargo sheds. No clutter in the dodge area.
            void Fringe(V origin,int count,float length){
                for(int i=0;i<count;i++){
                    float t=i*6.433f+origin.x;
                    V a=origin+X*(i*length/count)+Z*(.259f*Sin(t*2.37f));
                    float scale=.22f+.122f*Sin(i*1.623f+origin.z);
                    Color blade=i%5==0?Ink(0xcab24f):i%2==1?Ink(0xa29740):Ink(0x839249);
                    for(int k=0;k<5;k++){
                        V d=Dir(k*2.285f+t);
                        V root=a+d*.032f;
                        V tangent=V.Cross(Y,d)*.054f;
                        g.Tri(root-tangent,root+tangent,root+(d*(.48f+k*.097f)+Y*(1.19f-.16f*k))*scale,blade);
                    }
                }
            }
            Fringe(c+new V(-13.5f,0,-5.61f),36,8.52f);
            Fringe(c+new V(5.18f,0,-5.566f),20,5.461f);
            Fringe(c+new V(-10.69f,0,3.167f),14,2.289f);
            Fringe(c+new V(-7.821f,0,4.815f),13,2.331f);
            foreach(int side in sides){
                Fringe(c+new V(6.4f*side-1.84f,0,-16.528f),23,3.949f);
                Fringe(c+new V(12.834f*side-2.364f,0,-16.656f),26,4.622f);
                // Short rail separating the sheds from the southern cliff.
                V last=c+new V(7.56f*side,0,-16.8f);
                for(int i=0;i<4;i++){
                    V q=last+X*(side*1.893f);
                    Box(last,.187f,.844f,.19f,FRail);
                    Box(last+Y*.819f,.192f,.047f,.199f,FEnd);
                    if(i<3)FBeam(last+Y*.601f,q+Y*.584f,.119f,.135f,FTimber);
                    last=q;
                }
            }
        }

        // A square section timber. Unlike a tapered pole the faces remain flat
        // on diagonal braces, plank ends, stair rails and roof framing.
        void FBeam(V a,V b,float w,float h,Color color)
        {
            V axis=(b-a).normalized;
            V u=Abs(axis.y)>.99f?X:V.Cross(Y,axis).normalized;
            V v=V.Cross(axis,u)*(.5f*h);
            u*=w*.5f;
            var g=G(a);
            g.Quad(a-u-v,b-u-v,b+u-v,a+u-v,color);
            g.Quad(a-u+v,b-u+v,b+u+v,a+u+v,color);
            g.Quad(a-u-v,b-u-v,b-u+v,a-u+v,color);
            g.Quad(a+u-v,b+u-v,b+u+v,a+u+v,color);
            g.Quad(a-u-v,a+u-v,a+u+v,a-u+v,color);
            g.Quad(b-u-v,b+u-v,b+u+v,b-u+v,color);
        }

        // Clipped corners and a hand-cut bevel along the lit edge of each stone.
        void FBlock(V basePos,float width,float height,float depth,Color tint,float bevel=.045f)
        {
            var g=G(basePos);
            float x=width*.5f,z=depth*.5f,cut=Min(Min(x,z)*.36f,bevel*1.86f);
            bevel=Min(height*.35f,cut*.66f);
            V crown=basePos+Y*height;
            V Corner(int i){
                float a=(i<2||i>5)?1:-1,b=i<4?1:-1;
                return X*(a*(x-(i%4==0||i%4==3?0:cut)))+
                    Z*(b*(z-(i%4==0||i%4==3?cut:0)));
            }
            V Lower(V p)=>basePos+p+Y*(height-bevel);
            V Upper(V p)=>crown+X*(p.x*(1-bevel/x))+Z*(p.z*(1-bevel/z));
            V u=Corner(7);
            for(int j=0;j<8;j++){
                V v=Corner(j);
                g.Quad(basePos+u,basePos+v,Lower(v),Lower(u),tint);
                g.Quad(Lower(u),Lower(v),Upper(v),Upper(u),tint);
                g.Tri(crown,Upper(u),Upper(v),tint);
                u=v;
            }
        }

        void FLamp(V p,bool flame=true)
        {
            Pole(p,p+Y*.09f,.24f,.21f,FSteel,8);
            Pole(p+Y*.08f,p+Y*.15f,.21f,.24f,FGold,8);
            Pole(p+Y*.14f,p+Y*.53f,.184f,.17f,FLit,8);
            for(int i=0;i<5;i++){
                V offset=Dir(PI*.4f*i)*.19f;
                Pole(p+offset+Y*.11f,p+offset+Y*.55f,.024f,.02f,FShadow,4);
            }
            Pole(p+Y*.515f,p+Y*.57f,.26f,.26f,FGold,8);
            Pole(p+Y*.57f,p+Y*.76f,.27f,.045f,Ink(0xae6727),8);
            Pole(p+Y*.569f,p+Y*.598f,.269f,.229f,Ink(0xffb845,0),8);
            for(int i=0;i<4;i++)
                Pole(p+Y*.572f+Dir(i*PI*.5f)*.262f,p+Y*.746f,.016f,.017f,FGold,4);
            Pole(p+Y*.75f,p+Y*.85f,.047f,.061f,FGold,5);
            if(flame)lamps.Add((p+Y*.32f,.357f,Ink(0xffa432,0)));
        }
        void FBanner(V top,float length,bool staff)
        {
            // Two cloth tails with a gold anvil device; the bar remains horizontal.
            var g=G(top);
            float w=length*.297f;
            if(staff)Pole(new V(top.x,Max(0,top.y-length-1.35f),top.z),top+Y*.27f,.067f,.046f,FRail);
            Pole(top-X*(w+.18f),top+X*(w+.18f),.062f,.062f,FEnd);
            foreach(int side in sides){
                V d=X*side*(w+.15f);
                Pole(top+d-Y*.062f,top+d+Y*.08f,.075f,.065f,FGold);
            }
            for(int i=0;i<10;i++){
                V At(int k,bool bottom){
                    float u=k*.2f-1;
                    return top+X*(u*w)-Z*(.073f+Sin(k*1.26f)*.028f)-
                        Y*(bottom?length*(.69f+Abs(u)*.27f+.065f*Sin(k*4.41f)):.04f);
                }
                g.Quad(At(i,false),At(i+1,false),At(i+1,true),At(i,true),
                    i==0||i==9?Ink(0xc18355,.52f):Tone(FScarlet,.75f,1.07f));
            }
            V c=top-Y*(length*.37f)-Z*.118f;
            V dX=X*w,dY=Y*w;
            Color seal=Ink(0xdbab61,.52f);
            g.Quad(c-dX*.66f+dY*.22f,c+dX*.66f+dY*.22f,c+dX*.29f-dY*.045f,c-dX*.29f-dY*.045f,seal);
            g.Quad(c-dX*.15f,c+dX*.15f,c+dX*.16f-dY*.23f,c-dX*.16f-dY*.23f,seal);
            g.Quad(c-dX*.16f-dY*.21f,c+dX*.16f-dY*.21f,c+dX*.43f-dY*.43f,c-dX*.43f-dY*.43f,seal);
        }

        void FBarrel(V p,float s)
        {
            V at(float y)=>p+Y*(s*y);
            Pole(p,at(.5f),.39f*s,.46f*s,FTimber,10);
            Pole(at(.5f),at(1.09f),.46f*s,.39f*s,FRail,10);
            for(int i=0;i<10;i++){
                V d=Dir(i*.2f*PI)*s;
                Pole(p+d*.39f,at(.5f)+d*.46f,.014f,.019f,FShadow,3);
                Pole(at(.5f)+d*.46f,at(1.09f)+d*.39f,.019f,.014f,FShadow,3);
            }
            for(int k=0;k<3;k++){
                float h=.08f+.436f*k,r=(k==1?.48f:.432f)*s;
                Pole(at(h),at(h+.093f),r,r,FSteel,10);
            }
            Pole(at(1.08f),at(1.098f),s*.34f,s*.34f,FEnd,10);
            for(int i=-1;i<=1;i++)Box(at(1.1f)+Z*(i*.155f*s),s*.55f,.008f,.015f,FRail);
        }
        void FCase(V p,float s)
        {
            Box(p,s*.97f,s*.9f,s*.97f,FTimber);
            for(int i=-1;i<=1;i++){
                Box(p+Y*(.9f*s)+Z*(i*.22f*s),s*.98f,.012f,s*.021f,FShadow);
                Box(p-Z*(.49f*s)+X*(i*.22f*s),s*.021f,s*.9f,.015f,FShadow);
            }
            foreach(int side in sides){
                V x=X*(side*.455f*s),z=Z*(side*.455f*s);
                Box(p+x,s*.106f,s*.95f,s*1.035f,FEnd);
                Box(p+z+Y*(s*.88f),s*.992f,s*.067f,s*.104f,FEnd);
                Box(p+z,s*.992f,s*.09f,s*.104f,FRail);
                Box(p+x+Y*(s*.815f),s*.125f,s*.082f,s*1.049f,FSteel);
            }
            FBeam(p+new V(-.39f,.92f,-.4f)*s,p+new V(.39f,.92f,.4f)*s,s*.11f,s*.045f,FEnd);
            FBeam(p+new V(-.39f,.1f,-.49f)*s,p+new V(.39f,.84f,-.49f)*s,s*.047f,s*.11f,FEnd);
        }

        void FBridge(V c)
        {
            // Segmental stone arch springing from both banks.
            V middle=c-Z*11;
            var g=G(middle);
            V underside(float t)=>middle+Z*(5.03f*Cos(t))+Y*(3.94f*Sin(t)-4.47f);
            for(int k=0;k<24;k++){
                V a=underside(k*PI/24),b=underside((k+1)*PI/24);
                g.Quad(a-X*3.47f,b-X*3.47f,b+X*3.47f,a+X*3.47f,FDark);
                foreach(int side in sides){
                    V x=X*(3.47f*side);
                    V face=a+x,last=b+x;
                    g.Quad(face,last,new V(last.x,-.08f,last.z),new V(face.x,-.08f,face.z),Tone(FDark));
                    V proud=x*.018f;
                    g.Quad(face+proud,last+proud,last+proud+Y*.43f,face+proud+Y*.43f,Tone(FStone));
                }
            }
            Box(middle-Y*.14f,6.96f,.133f,10.45f,FDark);
            for(int j=0;j<14;j++){
                float r=.739f;
                float x=-3.45f;
                while(x<3.44f){
                    float w=Min(3.45f-x,Rng(.86f,1.4f));
                    if(3.45f-x-w<.42f)w=3.45f-x;
                    FBlock(c+new V(x+w*.5f,-.1f,-16.17f+(j+.5f)*r),
                        w-.011f,Rng(.111f,.119f),r-.012f,Tone(FStone,.88f,1.13f),.021f);
                    x+=w;
                }
            }
            foreach(int side in sides){
                V edge=c+X*(side*3.31f);
                // The downstream parapet has failed; its buttresses still stand.
                for(int k=0;k<11;k++){
                    V p=edge+Z*(-15.5f+.9f*k);
                    if(side==1&&k>1&&k<9){
                        if(k==2||k==7||k==8){
                            Box(p,.45f,Rng(.12f,.34f),.72f,Tone(FStone),.18f*k);
                            Pole(p+Z*.37f,p+Z*.34f+Y*Rng(.29f,.59f),.38f,.11f,Tone(FStone),5);
                        }
                        continue;
                    }
                    FBlock(p,.51f,.48f,.89f,Tone(FStone,.77f,.99f));
                    FBlock(p+Y*.462f,.58f,.235f,.895f,Tone(FLip,.86f,1.1f));
                }
                for(int k=0;k<3;k++){
                    if(side==1&&k==1)continue;
                    V p=edge+Z*(-16+k*5);
                    FBlock(p-Y*.29f,.846f,.75f,.89f,Tone(FStone));
                    FBlock(p+Y*.46f,.838f,.47f,.88f,Tone(FStone));
                    FBlock(p+Y*.931f,.99f,.29f,.985f,FLip);
                    if(k==0)FLamp(p+Y*1.221f);
                }
                FBanner(edge+X*(side*1.16f)-Z*16.69f+Y*3.23f,1.92f,true);
            }
            // Worn replacement planks bolted at irregular angles.
            for(int i=0;i<3;i++){
                V at=c+new V(2.15f+i*.364f,.02f,-10.9f);
                Box(at,.345f,.042f,6.12f+.18f*i,Tone(FTimber,.97f,1.24f),-.035f);
            }
            for(int i=0;i<4;i++){
                V at=c+new V(2.17f,.064f,-8.09f-i*1.77f);
                float yaw=i%2==0?.207f:-.29f;
                float w=i==1?2.57f:2.17f;
                Box(at,w,.066f,.312f,Tone(FEnd),yaw);
                foreach(int side in sides){
                    V nail=at+Dir(yaw+PI*.5f)*(w*.38f*side)+Y*.065f;
                    Pole(nail,nail+Y*.027f,.046f,.043f,FSteel,5);
                }
            }
            // Cutaway cargo sheds frame the approach without closing the way in.
            foreach(int side in sides){
                V a=c+X*(11.5f*side)-Z*20.72f;
                for(int i=0;i<13;i++)
                    Box(a+X*(i*.481f-2.88f)-Y*.12f,.467f,.14f,6.22f,Tone(FRail,.82f,1.26f));
                for(int i=0;i<3;i++){
                    V post=a+X*(side*2.75f)+Z*(2.85f-i*2.85f);
                    FBlock(post,.81f,.51f,.81f,FStone);
                    Box(post+Y*.49f,.48f,3.72f,.48f,FTimber);
                    Box(post+Y*3.68f,.52f,.185f,.52f,FSteel);
                }
                V corner=a+X*(side*2.75f)+Z*2.85f;
                FBeam(corner+Y*4.08f,corner+Y*4.08f-Z*6.05f,.42f,.35f,FRail);
                FBeam(corner+Y*4.04f,corner+Y*5.74f+X*(side*4.5f),.44f,.44f,FRail);
                FBeam(corner+Y*2.42f,corner+Y*4.51f+X*(side*1.4f),.24f,.23f,FTimber);
                Box(corner+Y*3.44f-X*(side*.43f),1.18f,.145f,.12f,FRail);
                V lamp=corner+Y*2.37f-X*(side*.91f);
                Pole(lamp+Y*.79f,lamp+Y*1.11f,.03f,.03f,FSteel,5);
                FLamp(lamp);
                FCase(a+new V(-1.68f*side,.03f,1.88f),1.3f);
                FCase(a+new V(-1.48f*side,.03f,.48f),1.06f);
                FCase(a+new V(-1.54f*side,1.28f,1.87f),.86f);
                FBarrel(a+new V(1.63f*side,.02f,2.11f),1.23f);
                FBarrel(a+new V(.67f*side,.02f,1.63f),.91f);
                Wall41(a+X*(2.71f*side),.64f,6.11f);
                Wall41(a+new V(-1.6f*side,0,1.21f),1.38f,2.64f);
                Wall41(a+new V(1.18f*side,0,1.81f),1.88f,1.23f);
            }
        }
        void FDeck(V c)
        {
            V p=c+X*6;
            for(int row=0;row<2;row++){
                for(int i=0;i<3;i++){
                    V post=p+new V(.186f+i*2.814f,0,.19f+row*4.61f);
                    FBlock(post,.67f,.42f,.68f,FStone);
                    Box(post+Y*.39f,.415f,1.96f,.431f,FTimber);
                    Box(post+Y*1.994f,.49f,.17f,.5f,FSteel);
                    if(i<2){
                        FBeam(post+Y*.55f,post+X*2.8f+Y*2.12f,.206f,.225f,FRail);
                        FBeam(post+X*2.8f+Y*.55f,post+Y*2.12f-Z*.12f,.206f,.225f,FRail);
                    }
                    if(i==0||i==2){
                        int sense=row==0?1:-1;
                        FBeam(post+Y*.6f,post+Y*2.25f+Z*(sense*1.92f),.222f,.178f,FTimber);
                    }
                }
                Box(p+X*3+Y*2.055f+Z*(row*4.82f+.08f),6.15f,.29f,.255f,FRail);
            }
            for(int i=0;i<=4;i++)
                Box(p+X*(.1f+1.448f*i)+Y*2.16f+Z*2.5f,.23f,.216f,5.11f,FRail);
            // The shooting ledge is exactly 2.5 m, with a broad open side facing the yard.
            Box(p+X*3+Y*2.24f+Z*2.5f,6.01f,.13f,5,FShadow);
            for(int i=0;i<12;i++){
                V a=p+Y*2.35f+Z*((i+.5f)*5/12);
                float split=Rng(1.1f,4.55f);
                Box(a+X*(split*.5f),split-.018f,.15f,.403f,Tone(FEnd,.75f,1.04f));
                Box(a+X*(3+split*.5f),6.016f-split,.15f,.403f,Tone(FEnd,.75f,1.04f));
                if(i%2==0){
                    foreach(int side in sides)Box(a+X*(3+side*2.81f)+Y*.15f,.062f,.015f,.062f,FSteel);
                }
            }
            void Rail(V a,V b,int count){
                for(int i=0;i<=count;i++){
                    V post=V.Lerp(a,b,i/(float)count);
                    Box(post,.206f,.94f,.206f,FTimber);
                    Box(post+Y*.84f,.231f,.07f,.231f,FSteel);
                    Box(post+Y*.91f,.24f,.087f,.24f,FEnd);
                }
                FBeam(a+Y*.69f,b+Y*.69f,.148f,.162f,FTimber);
                FBeam(a+Y*.275f,b+Y*.275f,.068f,.088f,FRail);
            }
            V a0=p+new V(.12f,2.5f,.12f),b0=a0+X*5.76f;
            Rail(a0,a0+Z*4.76f,3);
            Rail(a0+Z*4.76f,b0+Z*4.76f,3);
            Rail(b0,b0+Z*4.76f,3);
            Rail(a0+X*3.76f,b0,1);
            FBanner(b0+Z*3.24f+Y*3.18f,1.81f,true);
            FLamp(a0+Z*4.76f+Y*1.01f,false);
            FCase(b0+Z*2.28f-X*.77f,.84f);
            V arrows=b0+Z*1.43f-X*.43f;
            Pole(arrows,arrows+Y*.66f,.238f,.26f,FRail,8);
            Pole(arrows+Y*.53f,arrows+Y*.6f,.265f,.27f,FSteel,8);
            for(int i=0;i<9;i++){
                V offset=Dir(i*PI*.22f)*.12f;
                V tip=arrows+Y*Rng(.97f,1.31f)+offset*1.56f;
                Pole(arrows+Y*.47f+offset,tip,.024f,.021f,FEnd,4);
                Pole(tip-Y*.13f,tip,.054f,.042f,Cream,4);
            }

            // Treads visually follow the continuous walking ramp. The first
            // 1.6 m has no rail, so the east road can cut across the foot.
            V bottom=p-Z*5;
            for(int i=0;i<15;i++){
                V a=bottom+Z*((i+.5f)/3)+Y*(i/6f);
                Box(a+X*2-Y*(i/6f),3.8f,(i+.83f)/6f,.33f,FRail);
                Box(a+X*2+Y*.084f,3.99f,.081f,.346f,Tone(FEnd,.84f,1.2f));
                if(i%3==0)foreach(int side in sides)
                    Box(a+X*(2+side*1.72f)+Y*.165f,.058f,.009f,.058f,FSteel);
            }
            for(int i=0;i<2;i++){
                V low=bottom+X*(i==0?.117f:3.88f);
                V mid=low+Z*1.68f+Y*.84f;
                V high=low+Z*5+Y*2.5f;
                FBeam(low,high,.221f,.284f,FRail);
                FBeam(mid+Y*.84f,high+Y*.84f,.181f,.147f,FEnd);
                for(int j=0;j<=2;j++){
                    V post=V.Lerp(mid,high,j*.5f);
                    Box(post,.237f,1.01f,.236f,FTimber);
                    Box(post+Y*.915f,.255f,.082f,.258f,FSteel);
                    Box(post+Y*.998f,.264f,.073f,.263f,FEnd);
                }
                if(i==0)FLamp(mid+Y*1.075f,false);
            }
        }

        // Bellows, anthracite bowls and a large hammered-stone fireplace.
        void FHearth(V c)
        {
            V f=c+X*1.34f+Z*8.03f;
            Box(f+Z*1.395f,4.68f,3.082f,2.48f,FShadow);
            Wall41(f+Z*1.027f,4.77f,3.56f);
            for(int i=0;i<7;i++){
                float width=4.75f-i*.34f;
                float depth=2.85f-i*.172f;
                int blocks=i<3?4:3;
                for(int j=0;j<blocks;j++){
                    V a=f+Y*(3+i*.399f)+Z*1.31f+X*(width*((j+.5f)/blocks-.5f));
                    FBlock(a,width/blocks-.017f,.391f,depth,Tone(FDark,.84f,1.2f));
                }
            }
            for(int i=0;i<4;i++){
                V p=f+Z*1.27f+Y*(5.77f+i*.455f);
                for(int j=0;j<2;j++)FBlock(p+X*(j==0?-.495f:.495f),.973f,.446f,1.57f,Tone(FDark));
            }
            V chimney=f+Z*1.27f+Y*7.59f;
            FBlock(chimney,2.22f,.23f,1.8f,FStone);
            Box(chimney+Y*.231f,1.65f,.018f,1.19f,FCoal);
            Box(chimney+Y*.252f,1.31f,.016f,.873f,Ink(0x672611,0));
            for(int j=-2;j<=2;j++){
                V lintel=chimney+Y*.293f+X*(j*.312f);
                Box(lintel,.054f,.081f,1.21f,Ink(0x252028));
            }
            for(int j=0;j<2;j++){
                V collar=chimney-Y*(.347f+1.108f*j);
                Box(collar,2.051f,.122f,1.647f,FSteel);
                foreach(int side in sides){
                    V fastening=collar+X*(.819f*side)-Z*.832f;
                    Box(fastening-Y*.046f,.166f,.227f,.103f,FSteel);
                    Box(fastening+Y*.024f-Z*.054f,.072f,.075f,.022f,FGold);
                }
            }
            foreach(int side in sides){
                V foot=f+X*(side*1.849f);
                FBlock(foot,.987f,.32f,1.04f,FStone);
                FBlock(foot+Y*.333f,.835f,.462f,.872f,Tone(FStone,.6f,.83f));
                FBlock(foot+Y*.802f,.78f,.394f,.859f,Tone(FStone,.6f,.86f));
            }
            V baseArch=f+Y*1.185f;
            var g=G(f);
            Color hot=Ink(0xff620b,0),amber=Ink(0xff9316,0),heart=Ink(0xffd23c,0);
            G(f).Quad(f-X*1.465f,f+X*1.465f,baseArch+X*1.465f,baseArch-X*1.465f,Ink(0xbb3410,0));
            for(int j=0;j<15;j++){
                V at(float t)=>X*Cos(t)+Y*Sin(t);
                V x=at(j*PI/15),y=at((j+1)*PI/15);
                V r=baseArch-Z*(j==7?.595f:.447f);
                V a=r+x*1.445f,b=r+y*1.445f;
                V h=r+x*(j==7?2.447f:2.237f),k=r+y*(j==7?2.447f:2.237f);
                g.Tri(baseArch,baseArch+x*1.5f,baseArch+y*1.5f,Ink(0x912709,0));
                var col=j==7?Ink(0xa77550):Tone(Ink(0x886550),.78f,1.19f);
                g.Quad(a,b,k,h,col);
                g.Quad(a,b,b+Z*.65f,a+Z*.65f,hot);
                g.Quad(k,h,h+Z*1.31f,k+Z*1.31f,col);
                g.Quad(h,h+Z*1.31f,a+Z*1.31f,a,col);
                g.Quad(k,k+Z*1.31f,b+Z*1.31f,b,col);
                Pole(a,h,.017f,.019f,FRail,4);
                Pole(a,b,.054f,.057f,amber,5);
            }
            FBlock(f-Z*.74f,3.59f,.43f,1.12f,FDark);
            FBlock(f-Z*.74f+Y*.415f,3.81f,.157f,1.18f,FStone);
            for(int i=0;i<7;i++){
                V q=f-Z*1.3f+X*((i-3)*.5f);
                Box(q,.427f,.474f,.163f,Tone(Ink(0x945336)));
            }
            Box(f-Z*.535f+Y*.575f,2.84f,.095f,1.18f,hot);
            for(int i=0;i<42;i++){
                V q=f+Y*.65f+X*Rng(-1.26f,1.26f)-Z*Rng(.15f,1.09f);
                float ht=Rng(.19f,1.34f)*(1-.39f*Abs(q.x-f.x));
                Pole(q,q+new V(Rng(-.2f,.2f),ht,.18f),Rng(.085f,.367f),0,i%3==0?heart:amber,5);
            }
            for(int i=-1;i<=1;i++)
                lamps.Add((f+X*(.754f*i)+Y*.908f-Z*.986f,i==0?1.16f:.71f,Ink(0xff7817,0)));
            // Broken light escaping between the rim stones.
            for(int i=0;i<11;i++){
                V q=f-Z*1.18f+Y*.59f+X*(i*.268f-1.35f);
                Box(q,.21f,.08f,.165f,i%2==0?amber:hot,Rng(-.24f,.24f));
            }
        }

        void FAnvil(V p)
        {
            // Round oak stump, black iron straps, foot plate and overhanging horn.
            Pole(p,p+Y*.52f,.634f,.578f,FRail,13);
            Pole(p+Y*.455f,p+Y*.54f,.583f,.563f,FEnd,13);
            for(int i=0;i<12;i++){
                V d=Dir(i*PI/6);
                Pole(p+d*.634f,p+d*.578f+Y*.485f,.025f,.016f,FShadow,4);
            }
            Pole(p+Y*.13f,p+Y*.212f,.641f,.629f,FSteel,13);
            Box(p+Y*.537f,.951f,.113f,.668f,FSteel);
            Pole(p+Y*.629f,p+Y*.992f,.391f,.232f,FCoal,6);
            Pole(p+Y*.944f,p+Y*1.118f,.245f,.412f,FSteel,6);
            Box(p+Y*1.081f,1.128f,.214f,.565f,Ink(0x65636a));
            Box(p+Y*1.284f,1.14f,.052f,.571f,Ink(0xbfb7a9));
            Pole(p-X*.495f+Y*1.163f,p-X*1.064f+Y*1.287f,.198f,.021f,Ink(0x9b9191),7);
            Box(p+Y*1.349f,.88f,.088f,.169f,Ink(0xff9733,0),.19f);
            Block(p,.585f);
        }
        void FShed(V c)
        {
            // Weathered horizontal plank wall and recessed open-front work bay.
            V rear=c-X*4.91f+Z*10.68f;
            Wall41(rear,6.27f,.32f);
            for(int i=0;i<16;i++)Box(rear+Y*(i*.29f),6.28f,.275f,.274f,Tone(FRail,.66f,.97f));
            for(int i=0;i<9;i++)
                Box(c+new V(-7.82f+i*.73f,0,10.49f),.132f,4.62f,.169f,Tone(FTimber,.81f,1.04f));

            for(int i=0;i<2;i++)for(int j=0;j<2;j++){
                V at=c+new V(i==0?-7.44f:-1.92f,0,j==0?5.65f:10.52f);
                Wall41(at,.737f,.737f);
                FBlock(at,.759f,.49f,.746f,FStone);
                FBlock(at+Y*.498f,.716f,.407f,.746f,Tone(FLip));
                Box(at+Y*.89f,.451f,3.27f,.447f,FTimber);
                Box(at+Y*3.67f,.498f,.179f,.493f,FSteel);
                Box(at+Y*3.86f,.546f,.218f,.542f,FEnd);
                V dx=X*(i==0?1:-1),dz=Z*(j==0?1:-1);
                FBeam(at+Y*2.975f,at+Y*4.031f+dx*1.03f,.204f,.24f,FTimber);
                FBeam(at+Y*2.975f,at+Y*4.031f+dz*1.03f,.208f,.23f,FRail);
                if(j==0){
                    Box(at-Y*.019f-Z*.181f,.119f,3.6f,.102f,FEnd);
                    for(int k=0;k<2;k++)Box(at-Z*.251f+Y*(k*2.07f+1.172f),.063f,.068f,.034f,FGold);
                }
            }
            // Sloped cedar shakes with separate board ends along the eave.
            V corner=c+new V(-8.2f,4.19f,4.98f);
            Box(corner+X*3.39f+Z*.67f-Y*.233f,7.062f,.34f,.392f,FRail);
            Box(corner+X*3.39f+Z*.49f-Y*.21f,6.776f,.164f,.072f,FEnd);
            Box(corner+X*3.39f+Z*5.44f-Y*.17f,7.048f,.34f,.36f,FRail);
            V slope=new V(0,.305f,1);
            for(int i=0;i<=7;i++){
                V a=corner+X*(6.68f*i/7);
                FBeam(a-Y*.12f,a+slope*6.16f-Y*.12f,.19f,.21f,FRail);
                if(i==0||i==7){
                    V e=a+Z*5.56f;
                    FBeam(e-Y*.16f,e+Y*1.66f,.224f,.185f,FRail);
                }
            }
            V end=corner+X*6.68f;
            G(c).Quad(corner,end,end+slope*6.26f,corner+slope*6.26f,FShadow);
            Color roofTerra=Ink(0xad5636);
            for(int i=0;i<10;i++){
                for(int j=0;j<14;j++){
                    V board=corner+X*((j+.5f)*.477f)+slope*(.616f*i);
                    float age=Sin(7.743f*i+4.317f*j);
                    V tail=board+slope*Rng(-.115f,-.013f)+Y*(.158f+.026f*age);
                    V head=board+slope*.616f+Y*.082f;
                    var tile=Tone(roofTerra,.786f,1.11f);
                    FBeam(tail,head,.466f,.116f,tile);
                    // A small kick at each tile end separates the overlapping
                    // rows from above. The leading row has irregular drip edges.
                    V left=tail-X*.226f+Y*.054f;
                    V right=tail+X*.226f+Y*.054f;
                    V tip=tail-Z*(.056f+.021f*age)+Y*.034f;
                    G(tail).Quad(left,right,tip+X*.189f,tip-X*.199f,Ink(0xc97343));
                    G(tail).Quad(tip-X*.199f,tip+X*.189f,tip+X*.184f-Y*.086f,tip-X*.183f-Y*.086f,Ink(0x82412a));
                    if((j+i)%3==0){
                        V v=tail+X*(.127f*age)+Y*.065f;
                        G(tail).Tri(v-X*.014f,v+X*.013f,v+slope*.236f,Ink(0x83412c));
                    }
                }
            }
            foreach(int side in sides){
                V edge=corner+X*(side==1?6.687f:0);
                FBeam(edge-slope*.18f+Y*.143f,edge+slope*6.35f+Y*.144f,.232f,.226f,FTimber);
                for(int k=0;k<5;k++){
                    V nail=edge+slope*(k*1.412f+.21f);
                    FBeam(nail-slope*.073f+Y*.143f,nail+slope*.073f+Y*.143f,.272f,.263f,FSteel);
                    Pole(nail+Y*.272f,nail+Y*.306f,.036f,.031f,FGold,5);
                }
            }
            FBeam(corner-Z*.131f-Y*.084f,end-Z*.131f-Y*.084f,.127f,.221f,FRail);
            FBeam(corner-Z*.221f-Y*.011f,end-Z*.221f-Y*.011f,.079f,.057f,FEnd);
            for(int i=0;i<4;i++){
                V q=corner+X*(.309f+i*2.02f)-Z*.206f;
                Box(q-Y*.282f,.147f,.341f,.187f,FSteel);
                Box(q-Y*.176f-Z*.098f,.064f,.065f,.018f,FGold);
            }
            FBeam(corner+slope*6.28f+Y*.14f,end+slope*6.28f+Y*.14f,.224f,.224f,FTimber);
            FBanner(c+new V(-6.04f,3.909f,5.012f),2.09f,false);
            foreach(int half in sides){
                V anchor=c+new V(half==-1?-7.18f:-2.48f,2.72f,5.236f);
                Pole(anchor+Y*.824f,anchor+Y*1.27f,.025f,.026f,FSteel,5);
                FLamp(anchor);
            }

            // Quenched iron, tongs, a tool rack and work top on the rear wall.
            V bench=c+new V(-4.014f,0,9.29f);
            Wall41(bench,3.44f,1.34f);
            Box(bench+Y*.887f,3.35f,.196f,1.037f,FTimber);
            foreach(int sx in sides)foreach(int sz in sides)
                Box(bench+X*(sx*1.49f)+Z*(sz*.416f),.16f,.903f,.153f,FRail);
            for(int j=0;j<5;j++){
                V tool=bench+X*((j-2)*.546f)+Z*.29f;
                float ht=2.2f+.285f*Sin(j*1.319f);
                Pole(tool+Y*1.072f,tool+Y*ht,.033f,.056f,FEnd,5);
                Box(tool+Y*ht,.347f,.182f,.132f,Tone(Iron),Rng(-.32f,.32f));
                Box(tool+Y*(ht-.13f),.124f,.179f,.146f,Brass);
            }
            Box(bench+Y*1.89f+Z*.142f,3.18f,.117f,.088f,FRail);
            FBarrel(c+new V(-2.61f,0,8.04f),.823f);
            FCase(c+new V(-6.61f,0,9.21f),1.31f);
            FCase(c+new V(-6.64f,1.23f,9.28f),.89f);
            FCase(c+new V(-6.78f,0,7.993f),.953f);
            Wall41(c+new V(-6.63f,0,8.53f),1.48f,2.42f);
            Block(c+new V(-2.61f,0,8.04f),.344f);
            V rack=c+new V(-6.835f,0,5.087f);
            Wall41(rack,1.32f,.469f);
            for(int i=0;i<5;i++){
                V foot=rack+X*((i-2)*.216f);
                V tip=foot+Y*Rng(1.51f,2.22f)+X*((i-2)*.089f)+Z*.074f;
                Pole(foot,tip,.039f,.042f,FTimber,5);
                Pole(tip,tip+Y*.178f,.053f,.094f,FGold,4);
                Pole(tip+Y*.178f,tip+Y*.557f,.11f,.008f,Ink(0xc9bdbc),4);
            }
            Box(rack-Z*.054f+Y*.947f,1.296f,.135f,.096f,FSteel);
            V stove=c+new V(-5.464f,0,5.358f);
            Wall41(stove,1.21f,1.05f);
            Box(stove+Y*.725f,1.246f,.137f,1.067f,FEnd);
            foreach(int sx in sides)foreach(int sz in sides)
                Box(stove+X*(sx*.49f)+Z*(sz*.41f),.116f,.749f,.115f,FRail);
            Pole(stove+Y*.866f,stove+Y*.996f,.298f,.426f,FSteel,8);
            Pole(stove+Y*.995f,stove+Y*1.018f,.337f,.349f,FLit,8);
            lamps.Add((stove+Y*1.033f,.455f,Ink(0xff8d21,0)));
        }

        void FHoist(V c)
        {
            // A cantilevered oak hoist, individual links and a suspended load of steel.
            V p=c+new V(5.155f,0,7.087f);
            Wall41(p,.807f,.815f);
            FBlock(p,.863f,.879f,.832f,FStone);
            Box(p+Y*.864f,.502f,3.991f,.486f,FTimber);
            Box(p+Y*3.96f,.569f,.225f,.555f,FSteel);
            Box(p+Y*4.801f,.543f,.142f,.543f,FEnd);
            V tip=p-X*2.286f-Z*1.162f+Y*4.481f;
            V head=p+X*.414f+Z*.213f+Y*4.481f;
            FBeam(tip,head,.395f,.383f,FEnd);
            FBeam(p+Y*3.076f,V.Lerp(head,tip,.53f),.235f,.245f,FTimber);
            for(int j=0;j<3;j++){
                float t=j==0?.163f:j==1?.747f:.931f;
                FBeam(V.Lerp(head,tip,t-.021f),V.Lerp(head,tip,t+.021f),.445f,.438f,FSteel);
            }
            V ring=V.Lerp(head,tip,.871f)-Y*.236f;
            for(int j=0;j<11;j++){
                V a=ring-Y*(.138f*j);
                V side=(j%2==0?X:Z)*.062f;
                Color col=j%2==0?Ink(0xca9a6c):FSteel;
                Pole(a,a+side-Y*.092f,.022f,.026f,col,4);
                Pole(a,a-side-Y*.092f,.022f,.026f,col,4);
                Pole(a+side-Y*.092f,a-Y*.197f,.022f,.022f,col,4);
                Pole(a-side-Y*.092f,a-Y*.197f,.022f,.022f,col,4);
            }
            V tray=ring-Y*3.217f;
            Box(tray,1.586f,.143f,1.026f,FRail);
            Box(tray+Y*.12f,1.628f,.112f,1.051f,FGold);
            foreach(int b in sides)foreach(int a in sides){
                V end=tray+X*(.751f*a)+Z*(.472f*b);
                Pole(end,ring-Y*1.579f,.027f,.027f,FGold,5);
            }
            for(int i=0;i<3;i++){
                for(int j=0;j<3-i;j++){
                    V ingot=tray+Y*(.229f+.209f*i)+Z*((j-1+i*.5f)*.299f);
                    FBlock(ingot,1.092f,.201f,.285f,Tone(Ink(0xabb0b6)),.053f);
                }
            }
            Wall41(tray,1.49f,1.027f);
            FCase(p-X*.96f-Z*.889f,.984f);
            Block(p-X*.96f-Z*.889f,.476f);
            V pot=p+X*.018f-Z*1.378f;
            Block(pot,.412f);
            Beacon(pot,1.065f,Ink(0xff9630,0));
        }

        void FSmithy(V c)
        {
            FHearth(c);
            FShed(c);
            FHoist(c);
            FAnvil(c+Z*5.785f);
        }

        void FFence(V c)
        {
            // Staggered fence ends frame the west opening. Handrails are kept
            // outside the combat floor and the road that approaches the yard.
            for(int k=0;k<2;k++){
                V previous=V.zero;
                int count=k==0?5:3;
                for(int i=0;i<count;i++){
                    V here=c+new V((k==0?-5.51f:4.969f)+(k==0?-1:1)*(i*2.115f),0,-5.68f+Rng(-.13f,.18f));
                    float h=Rng(.698f,1.304f);
                    Box(here,.218f,h,.229f,Tone(FRail));
                    Box(here+Y*(h-.078f),.223f,.081f,.236f,FEnd);
                    if(i>0){
                        FBeam(previous+Y*.42f,here+Y*.366f,.107f,.15f,FTimber);
                        if(i!=2)FBeam(previous+Y*.751f,here+Y*.715f,.114f,.165f,FRail);
                        if(i==2)FBeam(previous+Y*.843f,here+Y*.239f,.12f,.177f,FRail);
                    }
                    previous=here;
                }
            }
            V standard=c+new V(-9.634f,0,2.701f);
            FBanner(standard+Y*3.39f,1.95f,true);
            Block(standard,.161f);
            FBarrel(c+new V(-8.761f,0,5.519f),.983f);
            Block(c+new V(-8.761f,0,5.519f),.418f);
            // Hand cart of angular ore sacks and a pair of heavy spoked wheels.
            V wagon=c+new V(-9.411f,0,7.347f);
            Wall41(wagon,2.278f,1.648f);
            Box(wagon+Y*.518f,2.072f,.172f,1.442f,FRail);
            for(int j=0;j<3;j++){
                float y=.708f+j*.192f;
                foreach(int side in sides){
                    Box(wagon+Y*y+Z*(.688f*side),2.084f,.179f,.115f,Tone(FTimber));
                    Box(wagon+Y*y+X*(.997f*side),.102f,.18f,1.35f,Tone(FTimber));
                }
            }
            for(int j=0;j<17;j++){
                V q=wagon+X*Rng(-.761f,.761f)+Z*Rng(-.451f,.451f)+Y*Rng(1.06f,1.359f);
                Pole(q,q+Y*Rng(.122f,.42f),.259f,.124f,Tone(Ink(0x808997),.7f,1.35f),5);
            }
            foreach(int side in sides){
                V axis=wagon+Y*.46f+Z*(side*.86f);
                Pole(axis-Z*.16f,axis+Z*.16f,.135f,.135f,FSteel,8);
                for(int i=0;i<10;i++){
                    V radial(int j)=>(X*Cos(j*.2f*PI)+Y*Sin(j*.2f*PI))*.438f;
                    V a=axis+radial(i),b=axis+radial(i+1);
                    Pole(axis,a,.041f,.038f,FEnd,4);
                    Pole(a,b,.084f,.084f,FRail,5);
                }
            }
        }
    }
}
