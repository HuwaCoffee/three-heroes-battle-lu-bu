using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // The four stops retain the entire original play circle. Test against
        // the finished physical island, including props from the forest pass.
        bool OutpostSpace41(V p,float r,V home){
            if(Dist(home,p)<19+r || Relief41(p)>.05f || !CanPlace(p,r,false))return false;
            if(p.z<home.z && Dist(home,p+Z*3.7f)<18+r)return false;
            for(int i=0;i<16;i++){
                V edge=p+Dir(i*PI/8)*(r+.64f);
                var mask=paint[Pixel(edge)];
                if(mask.r>0||mask.b>24||Relief41(edge)>.16f)return false;
            }
            float reach=r+2;
            for(int iz=FloorToInt((p.z-reach)/Cell);iz<=FloorToInt((p.z+reach)/Cell);iz++)
            for(int ix=FloorToInt((p.x-reach)/Cell);ix<=FloorToInt((p.x+reach)/Cell);ix++){
                if(!walls.TryGetValue(Grid(ix,iz),out var row))continue;
                foreach(var o in row){
                    float x=Max(0,Abs(o.p.x-p.x)-o.ext.x),z=Max(0,Abs(o.p.z-p.z)-o.ext.z);
                    float min=r+o.r+.75f;
                    if(x*x+z*z<min*min)return false;
                }
            }
            return true;
        }
        void RouteMarker41(V p,bool spruce){
            HbrPost(p,3.71f,.145f);
            Box(p,.73f,.52f,.73f,Ashlar);
            Box(p+Y*.51f,.8f,.16f,.8f,Cut);
            V top=p+Y*3.57f-Z*.19f;
            var g=G(p);
            Color field=spruce?Ink(0x245490):Ink(0xad4521);
            Pole(top-X*.94f,top+X*.94f,.072f,.072f,HbrBrass);
            V F(float x,float y)=>top+X*x-Y*y-Z*.04f;
            g.Quad(F(-.72f,0),F(.72f,0),F(.72f,1.8f),F(-.72f,1.8f),field);
            g.Tri(F(-.72f,1.8f),F(.72f,1.8f),F(0,2.18f),field);
            foreach(int k in sides){
                Pole(F(.72f*k,0),F(.72f*k,1.8f),.024f,.024f,HbrBrass,4);
                Pole(F(.72f*k,1.8f),F(0,2.18f),.024f,.024f,HbrBrass,4);
            }
            V q=F(0,1.1f)-Z*.04f;
            if(spruce){
                for(int i=0;i<3;i++){
                    V a=q-Y*(.3f*i-.24f),w=X*(.3f+i*.061f);
                    g.Tri(a-w,a+w,a+Y*.53f,HbrWhite);
                }
                Pole(q-Y*.23f,q-Y*.59f,.053f,.053f,HbrWhite,4);
            }else{
                Box(q+Y*.18f,1.02f,.22f,.033f,HbrWhite);
                Pole(q+Y*.18f,q-Y*.19f,.43f,.126f,HbrWhite,4);
                Box(q-Y*.26f,.27f,.28f,.034f,HbrWhite);
                Box(q-Y*.39f,.74f,.14f,.034f,HbrWhite);
            }
            // Arrows are set below the lamp, high enough to clear the grass.
            float sign=spruce?-1:1;
            V plank=p+Y*1.19f-Z*.22f;
            Box(plank,1.65f,.37f,.1f,HbrOak);
            V tip=plank+Y*.18f+X*sign*.82f;
            g.Tri(tip+Y*.35f,tip+X*sign*.43f,tip-Y*.35f,HbrEdge);
            HbrLamp(p+Y*3.78f,.8f);
            HbrScrub(p-X*.46f,.63f);
        }
        void AbbeyWalk41(V p){
            var g=G(p);
            // An intact vault springs from two short piers. The third bay
            // has fallen into the grass, exposing a strip of stone flooring.
            for(int row=0;row<3;row++)
            for(int col=0;col<7;col++)
                Box(p+X*(col-3)*.96f+Z*(row-1)*.8f,.932f,.025f,.779f,Tone(Cut,.76f,1));
            for(int i=0;i<3;i++){
                V a=p+X*((i-1)*2.84f);
                int layers=i==2?3:6;
                Box(a,1.11f,.34f,1.11f,Ashlar);
                for(int n=0;n<layers;n++)Box(a+Y*(.35f+n*.42f),.72f,.408f,.72f,Tone(Cut,.84f,1.09f));
                Box(a+Y*(.35f+layers*.42f),.94f,.18f,.94f,Ink(0xcbb893));
                Block(a,.48f);
                HbrScrub(a-X*.47f,.67f);
            }
            V o=p-X*1.42f+Y*3.01f;
            for(int i=0;i<13;i++){
                V D(float a)=>X*Cos(a)+Y*Sin(a);
                V a=D(i*PI/13),b=D((i+.956f)*PI/13);
                V f=o-Z*.34f,h=o+Z*.34f;
                Color c=i==6?HbrBrass:Tone(Cut);
                foreach(V q in new[]{f,h})g.Quad(q+a,q+a*1.78f,q+b*1.78f,q+b,c);
                g.Quad(f+a*1.78f,f+b*1.78f,h+b*1.78f,h+a*1.78f,c);
                g.Quad(f+a,h+a,h+b,f+b,Ashlar);
            }
            Pole(o+Y*1.37f,o+Y*.68f,.03f,.03f,HbrTin);
            HbrLamp(o+Y*.011f,.78f);
            for(int i=0;i<4;i++)Box(p+X*(1.03f+i*.31f)-Z*.75f,.49f,.31f,.42f,Tone(Ashlar),i*.76f);
        }
        void StreetGate41(V p,int hand){
            // Open-sided bell street arcade. Only the pillars block movement.
            V cap=p+Y*3.87f;
            foreach(int side in sides){
                V a=p+X*side*1.46f;
                HbrPost(a,3.36f,.183f);
                Box(a,.73f,.68f,.77f,Ashlar);
                Box(a+Y*.68f,.81f,.14f,.81f,Cut);
                Pole(a+Y*2.13f,a-X*side*.94f+Y*3.21f,.116f,.116f,HbrEdge,4);
                HbrTiles(cap,X,3.89f,Z*(side*1.45f)-Y*.74f,Ink(0xa85833),3);
            }
            Box(p+Y*3.12f,3.91f,.23f,.44f,HbrBeam);
            Pole(cap-X*2,cap+X*2,.122f,.122f,HbrEdge);
            HbrLamp(p+Y*2.13f-Z*.12f,.96f);
            Pole(p+Y*2.94f-Z*.12f,p+Y*3.23f-Z*.12f,.031f,.031f,Iron);
            HbrBanner(p+Y*3.13f+X*hand*1.42f-Z*.43f,.74f);
        }
        void Outposts41(){
            // Search only the intended side of a landmark so the flags keep
            // pointing at the correct road when nearby foliage changes.
            bool Find(int id,float bearing,float arc,float radius,out V at){
                V home=Isles[id].p;
                for(int i=0;i<=20;i++){
                    float angle=bearing+arc*((i+1)/2)*(i%2==0?1:-1)*.1f;
                    for(float r=Max(20.3f,19.3f+radius);r<=26.65f;r+=.94f){
                        at=home+Dir(angle)*r;
                        if(OutpostSpace41(at,radius,home))return true;
                    }
                }
                at=V.zero;return false;
            }
            if(Find(2,-.71f,1.32f,3.53f,out V abbey))AbbeyWalk41(abbey);
            if(Find(2,-.89f,1.32f,1.43f,out V tree))Pine(tree,6.22f,false);
            if(Find(2,.82f,1.32f,1.27f,out V pine))Pine(pine,5.26f,false);
            if(Find(12,-1.92f,.68f,.91f,out V sign))RouteMarker41(sign,true);
            if(Find(12,1.17f,1.65f,3.21f,out V tent)){
                Tent(tent,.12f,Ink(0x426b81));
                Pole(tent+Y*3.12f,tent+X*1.05f+Y*3.83f,.107f,.171f,HbrBrass,8);
                HbrLamp(tent+X*.82f-Z*2.14f,.82f);
            }
            if(Find(5,.79f,.41f,.91f,out V way))RouteMarker41(way,false);
            if(Find(5,1.38f,.87f,1.57f,out V fire)){
                for(int j=0;j<4;j++)Pole(fire+Y*(j*.38f),fire+Y*(j*.38f+.36f),1.23f-j*.12f,1.1f-j*.12f,Tone(Ashlar),8);
                Pole(fire+Y*1.51f,fire+Y*1.74f,1.13f,1.22f,Cut,8);
                Beacon(fire+Y*1.76f,1.87f);Block(fire,1.21f);
            }
            V bell=Isles[15].p;
            foreach(int k in sides){
                bool done=false;
                for(int i=0;i<11&&!done;i++){
                    float x=-22+i*.85f*(i%2==0?1:-1);
                    if(x> -19.8f)continue;
                    for(int n=0;n<6;n++){
                        // The surveyed west street runs from (-39,12) to (0,11).
                        V q=Pt41(x,11-x/39+k*(7.1f+n*.78f));
                        if(!OutpostSpace41(q,2.23f,bell))continue;
                        StreetGate41(q,k);done=true;break;
                    }
                }
            }
        }
    }
}
