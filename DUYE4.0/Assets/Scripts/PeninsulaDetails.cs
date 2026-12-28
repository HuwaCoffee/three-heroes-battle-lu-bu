using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    sealed partial class Wildland
    {
        void Heather41(float x,float z,float size){
            V p=Foot41(x,z);var g=G(p);
            Color green=Ink(0x638045),sunlit=Ink(0xa6ab4f),shade=Ink(0x334d3c);
            for(int i=0;i<24;i++){
                V dir=Dir(i*2.4f),side=V.Cross(Y,dir);
                float spread=Rng(.18f,.94f)*size;
                V b=p+dir*spread*.47f-Y*.034f;
                V tip=b+Y*(size*Rng(.19f,.68f))+dir*spread*.76f;
                V center=V.Lerp(b,tip,.56f)+Y*.112f*size;
                V w=side*(.106f*size);
                g.Quad(b,center-w,tip,center+Y*.035f,Tone(i%4==0?sunlit:green));
                g.Quad(b,center+w,tip,center+Y*.035f,Tone(i%3==0?green:shade));
                if(i%6==0){
                    V bud=tip+Y*.12f*size;
                    Pole(b,bud,.015f,.009f,green,4);
                    Pole(bud,bud+Y*.08f,.069f,.043f,i==0?Cream:Ink(0xf7b93e),5);
                }
            }
        }
        void Details41(){
            // Broken lips and ledges make the two sides of the gorge visually distinct.
            foreach(float xx in new[]{-118f,-114,-104,-100,-98,-95,-92,-90,-79,-76,-71,-68,-62,-58}){
                float h=Relief41(Pt41(xx,14));
                Crag41(new V(xx,-4.66f,13.63f),Rng(1.1f,2.54f),Rng(.89f,1.88f),h+Rng(4.1f,4.88f),false);
                if(xx< -91||xx> -74)Heather41(xx,14.36f,.67f);
                if(xx< -91||xx> -78)Heather41(xx+.45f,3.59f,.61f);
            }
            foreach(var (x,z,r) in new (float,float,float)[]{
                (-94,22,1),(-93,23,.78f),(-96,21.5f,1.3f),(-97,23,1.6f),(-96,24,1.1f),
                (-77,25.4f,1),(-72.5f,23.4f,.9f),(-74.5f,25.3f,.77f),(-71,23,.84f),
                (-102,15.2f,.84f),(-101,15.2f,.83f),(-96,15.2f,.8f),(-100,16,.92f),
                (-90,3,.84f),(-80,3,.68f),(-99,2,.8f),(-72,2,.68f),
                (-98,-83,.9f),(-100,-83,.7f),(-102,-80,.81f),(-104,-77,.56f),
                (-104,-71,1),(-103,-73,1.2f),(-102,-68,1),(-98,-66,1),
                (-94,-82,.83f),(-79,-83,.74f),(-92,-91,1.1f),(-94,-91,.65f),
                (-110,-84,.98f),(-111,-76,.81f),(-115,-81,.7f),(-99,-54,.91f),
                (-63,-84,.75f),(-41,-85,.68f),(-35,-85,1),(-36,-85,1.21f),(-27,-97,.89f)
            }){
                Heather41(x,z,r);
                V p=Foot41(x,z);
                for(int j=0;j<6;j++){
                    V q=p+Dir(j*2.4f)*Rng(.44f,1.71f);q.y=Relief41(q);
                    float size=Rng(.061f,.24f);Rock(q,size,size*Rng(.43f,1.22f),Tone(Cut));
                }
            }
            // Split off smaller scree at the foot of each tall rock face.
            foreach(var (x,z) in new (float,float)[]{(-96,22),(-100,23),(-99,-81),(-101,-80),(-103,-73),(-104,-75),(-112,-74),
                (-112,-82),(-97,-69),(-95,-78),(-99,-83),(-93,23),(-70,24),(-37,-82),(-61,-83),(-53,-96),(-76,-14)}){
                for(int i=0;i<5;i++){
                    V a=Foot41(x+Rng(-1.6f,1.6f),z+Rng(-1.3f,1.3f));
                    if(paint[Pixel(a)].r>125)continue;
                    float radius=Rng(.43f,1.45f);
                    Crag41(a-Y*.11f,radius,radius*.91f,radius*Rng(.66f,1.64f),false);
                }
            }
        }
    }
}
