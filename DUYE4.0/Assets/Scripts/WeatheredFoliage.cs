using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // Previously these four models drew from the island-placement stream.
        // Advance it by the same number of samples so replacing a tree never
        // relocates a trunk or a boulder further along an existing route.
        void KeepLayout42(int draws){
            for(int i=0;i<draws;i++)seed.NextDouble();
        }
        struct Woodland42
        {
            uint _s;
            public Woodland42(V p){
                unchecked {
                    _s=(uint)RoundToInt(p.x*163f)*2147483647u ^
                       (uint)RoundToInt(p.z*173f)*2246822519u ^
                       (uint)RoundToInt(p.y*181f)*374761393u ^ 0xf1239bd3u;
                    _s=(_s^(_s>>16))*3266489917u;
                    if(_s==0)_s=521u;
                }
            }
            public float Roll(float a=0,float b=1){
                _s^=_s<<13;_s^=_s>>17;_s^=_s<<5;
                return a+(b-a)*((_s>>8)*(1f/16777216));
            }
        }
        static Color Patina42(Color c,float value,float tag=1){
            return new Color(value*c.r,value*c.g,value*c.b,tag);
        }
        // The old cones hid the interior completely. Give each bough its own
        // length, lean, fold and broken drooping tips arranged in a spiral.
        void Fir42(V p,float h,bool snow){
            var g=G(p);
            var r=new Woodland42(p);
            float angle=r.Roll(0,PI*2);
            V drift=Dir(angle)*(h*r.Roll(.019f,.087f));
            V knee=p+Y*(h*.43f)+drift*.19f;
            V top=p+Y*(h*.89f)+drift;
            Color bark=Patina42(Ink(0x463a33),r.Roll(.72f,1.25f));
            Pole(p-Y*.12f,knee,h*.051f,h*.032f,bark,6);
            Pole(knee,top,h*.033f,h*.01f,bark,5);
            Pole(top-Y*h*.04f,top+Y*h*.116f,h*.012f,0,bark,4);
            for(int j=0;j<5;j++){
                V d=Dir(angle+j*2.4f);
                g.Tri(p+Y*h*r.Roll(.069f,.17f),p+V.Cross(d,Y)*h*.046f,p+d*h*r.Roll(.072f,.132f)-Y*.055f,bark);
            }
            // Broken, leafless lower whorls.
            for(int i=0;i<6;i++){
                V d=Dir(angle+i*2.4f);
                V q=V.Lerp(p,knee,r.Roll(.22f,.71f));
                V k=q+d*h*r.Roll(.064f,.129f)-Y*h*r.Roll(0,.041f);
                g.Tri(q+Y*h*.012f,q-Y*h*.01f,k,bark);
                g.Tri(V.Lerp(q,k,.55f),V.Lerp(q,k,.76f),k+(V.Cross(Y,d)+Y*.24f)*h*.047f,bark);
            }
            Color baseGreen=Color.Lerp(Ink(0x293d36),Ink(0x556049),r.Roll());
            if(snow)baseGreen=Color.Lerp(baseGreen,Ink(0x72818a),.5f);
            float skirt=h*r.Roll(.23f,.316f);
            float start=r.Roll(.207f,.336f);
            int count=h>5?31:23;
            for(int i=0;i<count;i++){
                float t=i/(count-1f);
                float level=Lerp(start,.964f,t);
                float a=angle+i*2.39996f+r.Roll(-.23f,.23f);
                V outDir=Dir(a),side=V.Cross(Y,outDir);
                float length=skirt*(1.08f-t*.90f)*r.Roll(.76f,1.13f);
                V b=p+Y*h*level+drift*Clamp01((level-.29f)/.56f);
                V end=b+outDir*length+Y*length*(t*.47f-r.Roll(.18f,.51f));
                V crown=b+Y*length*r.Roll(.38f,.64f);
                V crease=V.Lerp(b,end,.54f)+Y*length*r.Roll(.11f,.25f);
                Color tint=Patina42(baseGreen,(.78f+.37f*t)*r.Roll(.84f,1.15f));
                // Dark under-branch is continuous under the thinner sprays.
                g.Tri(b-Y*length*.041f,b+Y*length*.069f,end,Patina42(bark,.91f));
                for(int j=-1;j<=1;j+=2){
                    V offset=side*(j*length*r.Roll(.33f,.49f));
                    V ear=V.Lerp(b,end,r.Roll(.31f,.69f))+offset-Y*length*r.Roll(.055f,.26f);
                    V fork=V.Lerp(ear,end,.52f)+outDir*length*r.Roll(.076f,.218f)-Y*length*r.Roll(.085f,.25f);
                    Color leaf=Patina42(tint,r.Roll(.81f,1.08f),.67f);
                    g.Tri(crown,crease,ear,leaf);
                    g.Tri(crease,ear,end,Patina42(tint,.86f,.67f));
                    g.Tri(crease,fork,V.Lerp(end,ear,.14f),Patina42(tint,1.1f,.67f));
                    if(h>4.4f&&i<count-4){
                        V fringe=V.Lerp(ear,crown,.44f)+offset*.57f-Y*length*.22f;
                        g.Tri(fringe,crease,V.Lerp(crown,ear,.69f),Patina42(tint,.91f,.67f));
                        V tip=end+offset*.36f-Y*length*r.Roll(.12f,.27f);
                        g.Tri(V.Lerp(crease,end,.33f),V.Lerp(end,ear,.32f),tip,leaf);
                    }
                    if(snow&&r.Roll()<.61f){
                        V lift=Y*.025f;
                        g.Tri(crown+lift,crease+lift,V.Lerp(ear,crease,r.Roll(.26f,.63f))+lift,Patina42(Ink(0xb2bebd),r.Roll(.86f,1.06f),.67f));
                    }
                }
            }
        }
        // A gnarled primary limb splits several times. Twigs have two faces
        // seen at grazing angles rather than another cylinder for each tip.
        void Snag42(V p,float h){
            var r=new Woodland42(p);
            var g=G(p);
            Color bark=Patina42(Ink(0x56463e),r.Roll(.76f,1.09f));
            float a=r.Roll(0,2*PI);
            V east=Dir(a);
            V b=p+Y*(h*.29f)+east*(h*.049f);
            V fork=b+Y*(h*.24f)-east*(h*.084f);
            Pole(p-Y*.12f,b,h*.098f,h*.052f,bark,6);
            Pole(b,fork,h*.054f,h*.041f,bark,5);
            for(int j=0;j<6;j++){
                V d=Dir(a+j*2.39996f);
                V q=p+d*h*r.Roll(.106f,.228f)-Y*.056f;
                V knot=V.Lerp(q,p,.42f)+Y*h*r.Roll(.017f,.056f)+V.Cross(d,Y)*h*.026f;
                V tail=p+V.Cross(d,Y)*h*.048f;
                g.Tri(q,knot,tail,bark);
                g.Tri(knot,tail,p+Y*h*.19f,bark);
                g.Tri(q,knot,p+Y*h*.107f,Patina42(bark,.79f));
            }
            for(int j=0;j<6;j++){
                V d=Dir(a+j*2.4f);
                V side=V.Cross(d,Y);
                V from=j<4?V.Lerp(b,fork,j*.29f):fork;
                V joint=from+h*(Y*r.Roll(.08f,.23f)+d*r.Roll(.074f,.235f));
                V end=joint+h*(Y*r.Roll(.09f,.30f)+side*r.Roll(-.07f,.08f)+d*r.Roll(-.07f,.12f));
                Pole(from,joint,h*.032f,h*.019f,bark,4);
                Pole(joint,end,h*.019f,h*.006f,bark,3);
                for(int k=0;k<4;k++){
                    V stem=V.Lerp(joint,end,k*.33f);
                    V radial=d*r.Roll(.031f,.13f)+side*((k%2==0?-1:1)*r.Roll(.061f,.14f));
                    V bend=stem+h*(radial+Y*r.Roll(-.02f,.14f));
                    V tip=bend+h*(Y*r.Roll(.034f,.124f)+side*r.Roll(-.052f,.052f));
                    V spread=V.Cross(bend-stem,Y-Z).normalized*h*.0051f;
                    V taper=V.Cross(tip-bend,Y-Z).normalized*h*.0042f;
                    g.Quad(stem-spread*1.42f,stem+spread*1.42f,bend+spread,bend-spread,bark);
                    g.Tri(bend+taper,bend-taper,tip,bark);
                    V twig=V.Lerp(stem,bend,.63f);
                    g.Tri(twig+spread*.57f,twig-spread*.57f,bend+radial*h*.49f+Y*h*r.Roll(-.06f,.081f),bark);
                }
            }
        }
        void Sedges42(V p,float h){
            var g=G(p);
            var r=new Woodland42(p);
            Color straw=p.x>91?Ink(0x91714f):p.z>118?Ink(0x9d9f8b):r.Roll()>.62f?Ink(0x998556):Ink(0x6b744a);
            float a=r.Roll(0,PI*2);
            V sweep=Dir(.91f)*h*r.Roll(.11f,.54f);
            int count=h>.44f?10:7;
            for(int j=0;j<count;j++){
                V d=Dir(j*2.4f+a);
                V basePoint=p+d*h*r.Roll(.04f,.68f)-Y*.019f;
                V tip=basePoint+Y*h*r.Roll(.41f,1.15f)+d*h*r.Roll(.15f,.72f)+sweep;
                V edge=V.Cross(Y,d)*h*r.Roll(.031f,.078f);
                Color tint=Patina42(straw,r.Roll(.74f,1.23f));
                if(j%3==0&&h>.32f){
                    V bend=V.Lerp(basePoint,tip,.58f)+Y*h*.18f;
                    g.Quad(basePoint-edge,basePoint+edge,bend+edge*.63f,bend-edge*.63f,Patina42(tint,.76f));
                    g.Tri(bend-edge*.63f,bend+edge*.63f,tip,tint);
                }else g.Tri(basePoint-edge,basePoint+edge,tip,tint);
            }
        }

        // Reuse the ring buffers as every rock is baked sequentially.
        readonly V[] _rockLower42=new V[16], _rockUpper42=new V[16], _rockOffset42=new V[16];
        void Shale42(V p,float w,float depth,float h,Color c,bool outcrop=false){
            var r=new Woodland42(p);
            var g=G(p);
            float size=Min(w,depth);
            bool high=outcrop&&h>2.18f;
            int sides=high?15:outcrop?9:h>1.4f?8:6;
            int tiers=high?7:outcrop?4:h>1.4f?3:2;
            float rotation=r.Roll(0,2*PI);
            V slant=Dir(r.Roll(0,2*PI));
            V drift=Dir(rotation)*size*r.Roll(.03f,.19f);
            float split=r.Roll(.31f,.51f);
            Color rock=Color.Lerp(c,Ink(0x636460),high?.56f:.14f);
            bool wet=p.y< -2;
            var lower=_rockLower42;
            var upper=_rockUpper42;
            var arm=_rockOffset42;
            for(int j=0;j<sides;j++){
                V d=Dir(rotation+(j+r.Roll(-.19f,.19f))*(PI*2/sides));
                arm[j]=new V(d.x*w,0,d.z*depth)*r.Roll(.914f,1.072f);
                lower[j]=p+arm[j]-Y*Max(.115f,h*.163f);
            }
            // Beds lean into the face. A narrow recessed band breaks the
            // exposed edge and gives a local shadow beneath each overhang.
            for(int ring=1;ring<tiers;ring++){
                float level,span;
                bool lip=false;
                if(high){
                    switch(ring){
                        case 1:level=split*.56f;span=.95f;break;
                        case 2:level=split;span=.86f;break;
                        case 3:level=split+.054f;span=.93f;lip=true;break;
                        case 4:level=split*.36f+.51f;span=.86f;break;
                        case 5:level=.80f;span=.74f;break;
                        default:level=.92f;span=.62f;break;
                    }
                }else{
                    level=ring/(float)tiers*1.046f;
                    span=1-level*level*.72f;
                }
                for(int j=0;j<sides;j++){
                    float incline=V.Dot(slant,arm[j])/Max(w,depth);
                    float f=level+.115f*incline*(.72f+level*.28f);
                    if(lip){
                        upper[j]=lower[j]+Y*h*r.Roll(.012f,.046f)+arm[j]*r.Roll(-.06f,.117f);
                    }else{
                        float radial=span+r.Roll(-.09f,.083f);
                        float y=p.y+Min(.996f,f+r.Roll(-.057f,.043f))*h;
                        upper[j]=p+arm[j]*radial+drift*level;
                        upper[j].y=Max(lower[j].y+h*.018f,y);
                    }
                }
                for(int j=0;j<sides;j++){
                    int k=j+1==sides?0:j+1;
                    V a=lower[j],b=lower[k],u=upper[j],v=upper[k];
                    float tone=(.75f+.26f*level)*r.Roll(.92f,1.078f);
                    if(wet&&level<.42f)tone*=.76f;
                    if(lip)tone*=.71f;
                    Color face=Patina42(rock,tone,.78f);
                    if(high){
                        // Eroded hard shoulders and vertical seams are shallow
                        // pieces of geometry broken along the natural grain.
                        g.Tri(a,b,u,face);
                        g.Tri(u,v,b,Patina42(rock,tone*r.Roll(.92f,1.07f),.78f));
                        if(!lip&&r.Roll()<.46f){
                            V rise=arm[j].normalized*Min(size*.031f,.13f);
                            V mid=V.Lerp(a,u,r.Roll(.32f,.66f))+rise;
                            V wedge=V.Lerp(u,b,r.Roll(.16f,.57f));
                            g.Tri(a,mid,wedge,Patina42(rock,tone*.78f,.78f));
                            g.Tri(mid,u,wedge,Patina42(rock,tone*1.08f,.78f));
                            g.Tri(a,mid,u,Patina42(rock,tone*.58f,.78f));
                        }
                    }else g.Quad(a,b,v,u,face);
                }
                var swap=lower;lower=upper;upper=swap;
            }
            V peak=p+Y*h+drift;
            for(int j=0;j<sides;j++){
                V a=lower[j],b=lower[(j+1)%sides];
                Color top=Patina42(rock,r.Roll(.97f,1.18f),.78f);
                if(!high){
                    g.Tri(a,b,peak,top);
                    continue;
                }
                // The summit edge breaks into shallow chips and mossy shelves.
                V chip=V.Lerp(peak,V.Lerp(a,b,.37f),r.Roll(.36f,.85f))+Y*Min(.11f,h*.022f);
                g.Tri(peak,a,chip,top);
                g.Tri(chip,peak,b,Patina42(rock,r.Roll(.88f,1.16f),.78f));
                bool lichen=r.Roll()<.29f;
                g.Tri(a,b,chip,lichen?Patina42(Ink(0x616443),r.Roll(.7f,1.13f),.78f):top);
                if(lichen&&!wet&&size>2.7f){
                    V q=V.Lerp(chip,V.Lerp(a,b,.45f),.58f);
                    Sedges42(q,r.Roll(.29f,.64f));
                }
            }
        }
    }
}
