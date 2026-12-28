using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    sealed partial class Wildland
    {
        static V Foot41(float x,float z){V p=Pt41(x,z);p.y=Relief41(p);return p;}
        void Crag41(V p,float w,float d,float h,bool solid=true){
            // Preserve the original dimensions, collision footprint and placement stream.
            KeepLayout42(3);
            Color rock=Tone(Ink(0x81808a),.82f,1.13f);
            // Nine ring samples (five draws), eight faces (seven draws), four optional edges.
            KeepLayout42(9*5+8*7+(h>2?4:0));
            Shale42(p,w,d,h,rock,true);
            if(!solid)return;
            Wall41(p,1.6f*w,1.63f*d);
            Brush(p,w*1.46f,3);
            for(int j=0;j<9;j++){
                V r=p+Dir(j*2.4f)*w*Rng(.84f,1.23f);r.y=Relief41(r);
                if(Rng()>.52f)Rock(r,Rng(.19f,.7f),Rng(.17f,.66f),rock);else Tuft(r,Rng(.34f,.79f));
            }
        }
        void Copse41(float x,float z,float h,int n=3){
            for(int k=0;k<n;k++){
                V p=Foot41(x,z)+Dir(2.4f*k+x)*Sqrt(k)*2.27f;p.y=Relief41(p);
                if(paint[Pixel(p)].r>115||p.z<Coast(p.x)||Abs(p.x+85)<15&&p.z> -4.3f&&p.z<5)continue;
                // The conifer's trunk must not sprout through a solid outcrop.
                if((Push(Pt41(p.x,p.z))-Pt41(p.x,p.z)).sqrMagnitude>.36f)continue;
                Pine(p,h*Rng(.73f,1.15f),false);
                for(int j=0;j<8;j++){
                    V q=p+Dir(j*2.4f)*Rng(.5f,2.43f);q.y=Relief41(q);Tuft(q,Rng(.18f,.62f));
                }
            }
        }
        void Gorge41(){
            // No playable level under either bridge. Lip collisions stop a running
            // player even when the stone parapet is missing on the repaired side.
            Wall41(Pt41(-117.55f,9),10.9f,9.8f,true);
            Wall41(Pt41(-96.95f,9),18f,9.8f,true);
            Wall41(Pt41(-68.5f,9),27,9.8f,true);
            foreach(int sign in sides){
                float z=9+5*sign;
                for(float x=-123;x< -55;x+=1.53f){
                    V p=Foot41(x,z);
                    var g=G(p);
                    V next=Foot41(x+1.65f,z);
                    g.Quad(p,next,new V(next.x,-4.65f,z),new V(x,-4.65f,z),Tone(Ink(0x45465b)));
                    float high=Rng(.08f,.68f);
                    V bottom=new V(x,-4.69f,z-sign*(.1f+.6f*PerlinNoise(x*.42f,5)));
                    Crag41(bottom,Rng(1.27f,3.32f),Rng(1.17f,2.35f),p.y+4.67f-Rng(-.06f,1.89f),false);
                    if(Abs(x+85)>4.5f&&Abs(x+109)>4.2f){
                        Rock(p,Rng(.16f,.98f),high,Ink(0x767684));
                        if(Rng()>.48f)Tuft(p+Z*sign*.43f,.45f);
                    }
                    if(Rng()>.44f)Crag41(bottom-Z*sign*Rng(1,2.4f),.74f,.68f,Rng(.38f,1.42f),false);
                }
            }
            for(int x=-123;x<=-55;x+=68){
                G(Pt41(x,9)).Quad(Pt41(x,4),Pt41(x,14),new V(x,-4.57f,14),new V(x,-4.57f,4),Coal);
                Crag41(Foot41(x,9),2.41f,5.74f,4.38f);
            }
            V deck=Foot41(-109,9);
            for(int i=0;i<22;i++){
                V q=deck+Z*(i*.509f-5.34f);
                Box(q-Y*.14f,Rng(6,6.24f),.16f,.49f,Tone(Wood,.8f,1.28f),Rng(-.012f,.012f));
                foreach(int k in sides){
                    V post=q+X*k*2.84f;
                    if(i%3==0){
                        Pole(post-Y*.45f,post+Y*1.19f,.13f,.115f,Oak);
                        Pole(post+Y*.87f,post+Y*.96f,.145f,.145f,Brass);
                        if(i<21)Pole(post+Y*.78f,post+Z*1.527f+Y*.78f,.093f,.093f,Wood);
                    }
                    if(i==0||i==21)Beacon(post+Y*1.15f,.68f);
                }
            }
            V c=Isles[13].p;
            Wall41(c+Pt41(6,-.47f),.15f,6.25f,true);
            Wall41(c+Pt41(10,-1.8f),.16f,3.52f,true);
            Wall41(c+Pt41(11,0),2,.2f,true);
            Wall41(c+Pt41(12,2.5f),.19f,5,true);
            Wall41(c+Pt41(6,3.75f),.17f,2.5f,true);
            Wall41(c+Pt41(9,5),6,.17f,true);
        }
        void Highlands41(){
            Gorge41();
            void Hill(float x,float z,float width,float depth,float height)=>Crag41(Foot41(x,z),width,depth,height);
            // The spine between the sawmill and forest bypass.
            Hill(-99,-78,4.78f,5.8f,7.4f);Hill(-99.8f,-72,4.81f,4.76f,9.6f);
            Hill(-101.7f,-68,2.28f,3.5f,5.7f);Hill(-97.4f,-67.8f,3,3.43f,7.31f);
            Hill(-101.6f,-80.6f,2.55f,2.72f,3.97f);Hill(-96.7f,-81.4f,2.36f,2.34f,3.76f);
            Hill(-114,-76,4.8f,8,7.41f);Hill(-116,-68,5.63f,4.89f,9.2f);
            Copse41(-102,-75,6.9f);Copse41(-112,-83,7.85f,5);Copse41(-101,-81,6.1f,2);
            Copse41(-114,-62,7,3);Copse41(-121,-87,8.3f,6);Copse41(-74,-81,7.44f,4);
            Copse41(-70,-68,6.8f,7);Copse41(-70,-76,5.14f,5);Copse41(-79,-55,6.3f);
            Copse41(-98,-54,7.74f,4);Copse41(-105,-90,5.7f,4);Copse41(-97,-97,5.57f,3);
            for(int s=0;s<8;s++){
                V p=Foot41(-111,-81+s*1.62f);
                for(int k=0;k<3;k++)Box(p+Y*(.42f*k-.32f),.81f,.41f,1.54f,Tone(Ashlar),Rng(-.09f,.08f));
                Block(p,.39f);
            }
            // Two approach ridges break the long sightlines before the workshop.
            Hill(-97,-20,5.9f,7.85f,8.53f);Hill(-100,-9,5.77f,7.6f,6.4f);
            Hill(-96,-9,3.81f,5.21f,5.41f);Hill(-73,-18,5.2f,5.89f,7.23f);
            Hill(-74,-26,3.63f,4.7f,5.7f);
            Copse41(-93,-14,7.21f,5);Copse41(-76,-9,7.4f);Copse41(-75,-33,7.7f,5);
            Copse41(-117,-6,8,4);Copse41(-101,-28,5.9f);Copse41(-102,0,5.4f,4);
            Hill(-99,25,4.6f,4.32f,7.8f);Hill(-101,29,4.69f,4.49f,10);
            Hill(-95,33,5.65f,5.45f,9.7f);Hill(-87,35,6,4.77f,7.79f);
            Hill(-81,34,4.43f,5.2f,8.85f);Hill(-68,29,3.82f,4.29f,6.35f);
            Copse41(-104,25,8.7f);Copse41(-97,28,7.33f,3);
            Copse41(-67,24,6.82f,3);Copse41(-70,2,6.32f,4);Copse41(-116,18,6.4f,4);
            // Pass and small trails near the south and west lookout.
            Hill(-54,-79,6.8f,5.84f,8.92f);Hill(-45,-79,6.34f,5.29f,7.4f);
            Hill(-53,-99,7.61f,4.46f,5.81f);Hill(-37,-101,7.95f,5.32f,8.1f);
            Hill(-42,-104,5.73f,4.24f,7.3f);Hill(-58,-83,2.99f,2.77f,6.13f);
            Copse41(-61,-82,6.7f,5);Copse41(-39,-81,8.2f,6);Copse41(-48,-99,6.47f,4);
            Copse41(-63,-96,5.78f);Copse41(-34,-97,6.1f);Copse41(-25,-88,5.83f,4);
            Hill(-10,-126,3.21f,5.38f,5.98f);Hill(10,-137,5.14f,5.78f,7.42f);
            Hill(-33,-142,6.92f,4.6f,5.85f);Hill(-72,-132,5.3f,5.63f,6.32f);
            Copse41(-12,-123,5.63f);Copse41(8,-145,6.7f);Copse41(-21,-139,6.4f,6);
            Copse41(-82,-117,6.39f,4);Copse41(-101,-111,6.99f,5);
            Hill(-103,31,4.4f,5.7f,8.1f);Hill(-67,32,5.3f,5.8f,8.9f);
            Copse41(-96,31,7.54f);Copse41(-101,23,7.2f);Copse41(-70,31,9.7f,5);
            Copse41(-106,31,9.3f,4);Copse41(-74,32,6.9f,4);
            Copse41(-102,16,5.59f,2);Copse41(-65,15,6.24f,2);
            // Route colour is repeated at eye level: blue pine to the mill, amber to the forge.
            foreach(var pos in new[]{Pt41(-34,-92),Pt41(-62,-85),Pt41(-82,-93),Pt41(-93,-103)}){
                V a=Foot41(pos.x,pos.z);Pennant(a,3.95f,Ink(0x245790));
            }
            foreach(var pos in new[]{Pt41(-92,-45),Pt41(-79,-39),Pt41(-88,-22),Pt41(-106,-14),Pt41(-103,17),Pt41(-68,22)}){
                V a=Foot41(pos.x,pos.z);Pennant(a,3.82f,Ink(0xb95224));
            }
            for(int j=0;j<4400;j++){
                V p=Foot41(Rng(-127,7),Rng(-158,33));var f=paint[Pixel(p)];
                if(f.b>60||f.r>143||f.g>82||p.z>3&&p.z<15&&p.x< -55||
                  Abs(p.x+87)<8&&Abs(p.z+74)<10||Abs(p.x+85)<14&&p.z>14&&p.z<31)continue;
                if(j%8==0)Rock(p,.22f,Rng(.08f,.24f),Cut);
                else Tuft(p,Rng(.17f,.51f));
            }
        }
    }
}
