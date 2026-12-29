using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Logical positions stay in the XZ navigation plane, including snapshots.
    // World presentation samples the same single-valued floor on every peer.
    static float Floor41(V p){
        if(p.x> -12||p.x< -130||p.z>36||p.z< -158)return 0;
        float x=p.x+85,z=p.z-20;
        if(x>=6&&x<=12&&z>=-5&&z<=5&&(z>=0||x<=10))
            return Clamp((z+5)*.5f,0,2.5f)+.055f;
        return Relief41(p);
    }
    static float Relief41(V p){
        float x=p.x,z=p.z;
        if(x< -124||x> -12||z< -150||z>31)return 0;
        if(z> -89&&z< -59&&x< -94){
            float u=Clamp01(Min((z+86)/15,(-59-z)/12));
            return 3*u*SmoothStep(0,1,InverseLerp(-119,-111,x))*SmoothStep(0,1,InverseLerp(-94,-103,x));
        }
        // The old west bridge and the eastern mine pass have graded approaches.
        if(z> -15&&z<29&&x< -99)
            return 2.1f*SmoothStep(0,1,Clamp01(Min((x+124)/11,(-99-x)/10)))*SmoothStep(0,1,Clamp01(Min((z+15)/12,(29-z)/9)));
        if(x> -71&&x< -28&&z> -119&&z< -66)
            return 2.8f*SmoothStep(0,1,Clamp01(Min((x+71)/19,(-28-x)/16)))*SmoothStep(0,1,Clamp01(Min((z+119)/15,(-66-z)/12)));
        return 0;
    }
    static V Surface41(V p){if(_terrain!=null)p.y+=Floor41(p);return p;}
    static V Reach41(V from,V to){
        if(_terrain==null)return to;
        from.y=to.y=0;
        if(!_terrain.Hit(from,to,.24f,true))return WildBound(to);
        float lo=0,hi=1;
        for(int i=0;i<10;i++){
            float mid=(lo+hi)*.5f;
            if(_terrain.Hit(from,V.Lerp(from,to,mid),.24f,true))hi=mid;else lo=mid;
        }
        return WildBound(V.Lerp(from,to,lo));
    }
    sealed partial class Wildland
    {
        static bool Custom41(WildSite s)=>s==Isles[0]||s==Isles[1]||s==Isles[13]||s==Isles[29];
        static bool Reserved41(V p)=>Abs(p.x)<23&&p.z< -155||
            p.x> -123&&p.x< -62&&p.z> -92&&p.z< -48||
            p.x> -130&&p.x< -53&&p.z> -10&&p.z<37||
            Abs(p.x+50)<23&&Abs(p.z+92)<28;
        static bool Slab41(float d,float c,float r,ref float lo,ref float hi){
            if(Abs(d)<.00001f)return Abs(c)<r;
            float a=c/d,b=r/Abs(d);lo=Max(lo,a-b);hi=Min(hi,a+b);return lo<hi;
        }
        void Wall41(V center,float width,float depth,bool ledge=false){
            center.y=0;var e=new V(width*.5f,0,depth*.5f);
            var o=new Trunk{p=center,ext=e,ledge=ledge};
            for(int z=FloorToInt((center.z-e.z-1)/Cell);z<=FloorToInt((center.z+e.z+1)/Cell);z++)
            for(int x=FloorToInt((center.x-e.x-1)/Cell);x<=FloorToInt((center.x+e.x+1)/Cell);x++){
                int key=Grid(x,z);if(!walls.TryGetValue(key,out var row))walls.Add(key,row=new List<Trunk>(4));
                row.Add(o);
            }
        }
        static V Pt41(float x,float z)=>new V(x,0,z);
        static V[] Lane41(params float[] a){
            var v=new V[a.Length/2];for(int i=0;i<v.Length;i++)v[i]=Pt41(a[2*i],a[2*i+1]);return v;
        }
        // Roads and the atlas sample the identical centre lines. Extra local turns
        // leave both ends at the old coordinates for existing saves and network IDs.
        static readonly V[][] Lanes41={
            Lane41(0,-211,0,-169),
            Lane41(0,-169,0,-150,-4,-137,0,-113,0,-94),
            Lane41(0,-169,-13,-166,-25,-158,-55,-149,-92,-142),
            Lane41(0,-169,15,-165,34,-152,56,-150,93,-130),
            Lane41(-92,-142,-94,-124,-87,-103,-87,-83,-87,-65,-89,-63),
            Lane41(0,-94,-24,-94,-38,-88,-54,-90,-69,-89,-81,-87,-87,-85,-87,-66,-89,-63),
            Lane41(-89,-63,-89,-48,-82,-35,-83,-21,-85,-8,-85,16,-85,20),
            Lane41(-157,-19,-133,-5,-114,-1,-109,3,-109,15,-104,20,-95,20,-85,20),
            Lane41(-85,20,-82,16,-75,16,-67,19,-58,19,-39,12,-18,10,0,11),
            Lane41(-70,106,-77,85,-76,45,-75,31,-73,26,-72,17,-75,16,-82,16,-85,20),
            Lane41(-85,20,-82,16,-75,16,-69,24,-58,40,-30,66,3,89)
        };
        // A chord between sites can be 15 m off a hairpin. Project onto the
        // actual travelled polyline in either direction before looking ahead.
        internal static bool FollowLane41(V a,V b,V at,out float progress,out V waypoint){
            progress=0;waypoint=b;
            foreach(var line in Lanes41){
                bool reversed=line[0]==b&&line[line.Length-1]==a;
                if(!reversed&&(line[0]!=a||line[line.Length-1]!=b))continue;
                float along=0,total=0,closest=float.MaxValue;
                for(int i=1;i<line.Length;i++){
                    V d=line[i]-line[i-1];
                    float len=d.magnitude;
                    float f=Clamp01(V.Dot(at-line[i-1],d)/(len*len));
                    float gap=(at-line[i-1]-d*f).sqrMagnitude;
                    if(gap<closest){along=total+f*len;closest=gap;}
                    total+=len;
                }
                if(closest>21*21)return false;
                if(reversed)along=total-along;
                progress=along/total;
                float look=closest>32?4.7f:8.2f;
                float next=Clamp01((along+look)/total);
                Route41(line[0],line[line.Length-1],reversed?1-next:next,out waypoint);
                waypoint=Aim41(at,waypoint);
                return true;
            }
            return false;
        }
        internal static bool Route41(V a,V b,float t,out V p){
            foreach(var v in Lanes41){
                if(v[0]!=a||v[v.Length-1]!=b)continue;
                float total=0;for(int i=1;i<v.Length;i++)total+=Dist(v[i-1],v[i]);
                float d=t*total;
                for(int i=1;i<v.Length;i++){
                    float len=Dist(v[i-1],v[i]);
                    if(d<=len||i==v.Length-1){p=V.Lerp(v[i-1],v[i],d/len);return true;}
                    d-=len;
                }
            }
            p=V.zero;return false;
        }
        void Trail41(float width,params V[] points){
            for(int i=1;i<points.Length;i++){
                int n=CeilToInt(Dist(points[i-1],points[i])*2);
                for(int j=0;j<=n;j++)Brush(V.Lerp(points[i-1],points[i],j/(float)n),width,0);
            }
        }
        void Prepare41(){
            Trail41(3.55f,Pt41(-87,-90),Pt41(-99,-86),Pt41(-107,-84),Pt41(-107,-68),Pt41(-105,-63),Pt41(-97,-60),Pt41(-89,-62));
            Trail41(3.9f,Pt41(-88,-49),Pt41(-98,-34),Pt41(-109,-20),Pt41(-109,4));
            Trail41(3.1f,Pt41(-4,-137),Pt41(-16,-130),Pt41(-17,-121),Pt41(-7,-110),Pt41(0,-105));
            for(int x=-9;x<=9;x+=3)for(int z=-5;z<=5;z+=2){
                Brush(Pt41(-85+x,20+z),3,1);Brush(Pt41(-89+x,-62+z),4,0);Brush(Pt41(x,-169+z),4,0);
            }
            for(int z=-21;z< -15;z++)Brush(Pt41(-85,z+20),7,1);
            for(int y=-238;y<=-132;y++)for(int x=-147;x<=-50;x++){
                V at=Pt41(x*.5f,y*.5f);paint[Pixel(at)].b=0;
            }
        }
        // Tessellate only the two local changes in elevation. Water is below both decks.
        Rect Ground41(Geometry g){
            const int west=-132,east=-27,south=-120,north=36;
            void Patch(float x0,float z0,float x1,float z1){
                V Point(float x,float z){V p=Pt41(x,z);p.y=Relief41(p);return p;}
                g.Quad(Point(x0,z0),Point(x1,z0),Point(x1,z1),Point(x0,z1),Color.white);
            }
            Patch(-360,-296,360,south);Patch(-360,north,360,420);
            Patch(-360,south,west,north);Patch(east,south,360,north);
            for(int x=west;x<east;x++)for(int z=south;z<north;z++){
                if(x>=-123&&x< -55&&z>=4&&z<14)continue;
                Patch(x,z,x+1,z+1);
            }
            for(int x=-123;x< -55;x++){
                g.Quad(new V(x,-4.45f,4),new V(x+1,-4.45f,4),new V(x+1,-4.45f,14),new V(x,-4.45f,14),Color.white);
            }
            return Rect.MinMaxRect(west,south,east,north);
        }
    }
}
