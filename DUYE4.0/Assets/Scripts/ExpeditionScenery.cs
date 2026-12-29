using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

// Mistbell. Single-layer XZ navigation in metres. Roads, water, clearings and occlusion
// share one map, independent of the battle RNG and of camera visibility.
public partial class Ash
{
    Wildland _island;
    static Wildland _terrain;
    void WildBuild()
    {
        WildClear();
        _terrain=_island=new Wildland(cam);
        _island.Build();
        _island.SetGraphics(_graphicsPreset);
    }
    void WildClear()
    {
        if(cam!=null){cam.orthographic=true;cam.transform.rotation=Quaternion.Euler(48,0,0);}
        if(_island==null)return;
        if(_terrain==_island)_terrain=null;
        _island.Dispose(); _island=null;
    }
    static V WildBound(V pos)
    {
        pos.y=0;
        if(pos.z>290)return WildFinal+V.ClampMagnitude(pos-WildFinal,19);
        pos=Wildland.Mainland(pos);
        if(_terrain==null)return pos;
        return _terrain.Push(pos);
    }
    static bool WildBlocked(V from,V to)=>_terrain!=null&&_terrain.Hit(from,to);
    // Keep melee pursuit on the direct line in open combat. Where a prop
    // obstructs it, test a small fan for the shortest reachable detour.
    static V WildApproach(V at,V goal)
    {
        V d=goal-at;d.y=0;
        float len=d.magnitude;
        if(len<.001f)return V.zero;
        d/=len;
        if(_terrain!=null&&_terrain.Guide41(at,goal,out V steer))return steer;
        float look=Min(3.6f,len);
        if(_terrain==null||!_terrain.Hit(at,at+d*look,.303f))return d;
        V side=V.Cross(Y,d),best=V.zero;
        float reach=Min(look,1.55f),cost=float.MaxValue;
        if(len<=7f){
            // At corners prefer a waypoint visible from both ends, anchored at
            // the destination so approaching it cannot oscillate between sides.
            for(int dist=0;dist<2;dist++){
                float reachAround=dist==0?2.6f:4.6f;
                for(int j=0;j<16;j++){
                    V waypoint=goal+Dir(j*PI/8)*reachAround;
                    float total=Dist(at,waypoint)+reachAround;
                    if(total>=cost||_terrain.Hit(at,waypoint,.29f)||_terrain.Hit(waypoint,goal,.29f))continue;
                    best=(waypoint-at).normalized;cost=total;
                }
                if(best!=V.zero)return best;
            }
        }
        for(int i=1;i<=9;i++){
            float angle=i*PI/12;
            V advance=d*Cos(angle),lateral=side*Sin(angle);
            foreach(int k in sides){
                V dir=advance+lateral*k;
                V p=at+dir*reach;
                if(_terrain.Hit(at,p,.303f))continue;
                float score=Dist(p,goal);
                if(_terrain.Hit(p,goal,.303f))score+=.63f;
                if(score<cost){cost=score;best=dir;}
            }
            if(best!=V.zero&&(i>6||cost<len-.86f))break;
        }
        return best==V.zero?d:best;
    }
    void WildDraw(float dt)
    {
        if(_island==null||wild==null)return;
        V player=h!=null?h.p:V.zero;
        // Project the camera axis onto the gameplay plane independent of zoom or dolly.
        V eye=cam.transform.position,forward=cam.transform.forward;
        if(Abs(forward.y)>.0001f)eye-=forward*(eye.y/forward.y);
        eye.y=0;
        int phase=wild.phase;
        bool finale=eye.z>290;
        float night=phase==1||phase>=3?1f:.13f;
        V center=Isles[Clamp(wild.guard,0,Isles.Length-1)].p;
        float radius=wild.radius;
        _island.Paint(this,eye,player,dt,night,center,radius,finale);
    }
    sealed partial class Wildland
    {
        static readonly Color Ashlar=Ink(0x706b67), Cut=Ink(0x978b76), Coal=Ink(0x2b2c32),
            Roof=Ink(0x36404b), Oak=Ink(0x654438), Wood=Ink(0x956648), Brass=Ink(0xc18a46),
            Iron=Ink(0x4b4e58), Cloth=Ink(0x8f292b), Cream=Ink(0xcdba90), Ember=Ink(0xff9935,0),
            Blue=Ink(0x89dce7,0), Rune=Ink(0xf4be65,0);
        const int Side=1440, Units=2, Half=Side/2, Cell=8;
        GameObject root;
        readonly Dictionary<int,Geometry> sectors=new();
        readonly Dictionary<int,List<Trunk>> walls=new();
        readonly List<(V pos,float size,Color tint)> lamps=new();
        readonly System.Random seed=new(73918);
        static readonly float[] coast={-112,-120,-131,-151,-165,-170,-178,-182,-174,-183,-179,-184,-192,-200,-204,-223,-214,-203,-197,-194,-191,-185,-194,-200,-191,-190,-184,-173,-169,-156,-145};
        internal static float Coast(float x){
            float f=Clamp(15+x*.05f,0,29.999f);int k=(int)f;
            float old=Lerp(coast[k],coast[k+1],f-k);
            float pier=SmoothStep(0,1,InverseLerp(5.6f,7.3f,Abs(x)))*(1-SmoothStep(0,1,InverseLerp(15,21,Abs(x))));
            return Lerp(old,-205.5f+.41f*Cos(.8f*x),pier);
        }
        float Rng(float a=0,float b=1)=>Lerp(a,b,(float)seed.NextDouble());
        Color Tone(Color c,float low=.81f,float high=1.18f){
            float m=Rng(low,high);return new Color(c.r*m,c.g*m,c.b*m,c.a);
        }
        Color32[] paint;
        Texture2D atlas,grain,sites;
        Material land,stone;
        const int SceneryCellSize=12;
        readonly Camera _camera;
        Mesh _fieldMesh;
        Rect _relief;
        GroundSurfaceCache _groundCache;
        internal Wildland(Camera camera){_camera=camera;}
        float dusk=.22f;
        struct Trunk{public V p;public float r;public V ext;public bool ledge;}
        // Obstacles are rounded so that holding a direction slides past an edge.
        static int Grid(int x,int z)=>x+z*16384;
        void Block(V p,float radius){
            p.y=0;
            var tree=new Trunk{p=p,r=radius};
            float rr=radius+.58f;
            for(int z=FloorToInt((p.z-rr)/Cell);z<=FloorToInt((p.z+rr)/Cell);z++)
            for(int x=FloorToInt((p.x-rr)/Cell);x<=FloorToInt((p.x+rr)/Cell);x++){
                int key=Grid(x,z);
                if(!walls.TryGetValue(key,out var row))walls.Add(key,row=new List<Trunk>(4));
                row.Add(tree);
            }
            Brush(p,Max(1.4f,radius*2.3f),3);
        }
        List<Trunk> At(V p){
            walls.TryGetValue(Grid(FloorToInt(p.x/Cell),FloorToInt(p.z/Cell)),out var row);return row;
        }
        internal static V Mainland(V p){
            p.x=Clamp(p.x,-295,295);
            p.z=Clamp(p.z,Coast(p.x)+1.1f,235);
            return p;
        }
        internal V Push(V p){
            // Reproject after resolving a prop, too. A boulder can otherwise push
            // the player out over the shoreline. Open ground takes one pass.
            for(int pass=0;pass<8;pass++){
                var row=At(p);if(row==null)break;
                bool changed=false;
                for(int i=0;i<row.Count;i++){
                    var o=row[i];V v=p-o.p;float r=o.r+.32f;
                    if(o.ext.x>0){
                        float dx=o.ext.x+.32f-Abs(v.x),dz=o.ext.z+.32f-Abs(v.z);
                        if(dx<=0||dz<=0)continue;
                        if(dx<dz)p.x+=Sign(v.x)*(dx+.0001f);else p.z+=Sign(v.z)*(dz+.0001f);
                        changed=true;continue;
                    }
                    if(v.sqrMagnitude>=r*r)continue;
                    p=o.p+(v.sqrMagnitude<.000001f?X:v.normalized)*(r+.0001f);
                    changed=true;
                }
                if(!changed)break;
                p=Mainland(p);
            }
            return p;
        }
        internal bool Hit(V a,V b,float pad=0,bool movement=false){
            a.y=b.y=0;
            V d=b-a;float len=d.magnitude;
            if(len<.0001f)return false;
            // Traverse the exact cells touched by the segment, including long shots.
            int x=FloorToInt(a.x/Cell),z=FloorToInt(a.z/Cell);
            int sx=d.x>0?1:-1,sz=d.z>0?1:-1;
            float tx=Abs(d.x)<.00001f?1e10f:((x+(sx>0?1:0))*Cell-a.x)/d.x;
            float tz=Abs(d.z)<.00001f?1e10f:((z+(sz>0?1:0))*Cell-a.z)/d.z;
            float dx=Cell/Max(.00001f,Abs(d.x)),dz=Cell/Max(.00001f,Abs(d.z));
            float inv=1/(len*len);
            for(int step=0;step<260;step++){
                if(walls.TryGetValue(Grid(x,z),out var row))for(int i=0;i<row.Count;i++){
                    var o=row[i];V v=o.p-a;
                    if(o.ext.x>0){
                        if(o.ledge&&!movement&&pad<=0)continue;
                        float l=0,h=1;
                        if(Slab41(d.x,v.x,o.ext.x+pad,ref l,ref h)&&Slab41(d.z,v.z,o.ext.z+pad,ref l,ref h))return true;
                        continue;
                    }
                    if((v-d*Clamp01(V.Dot(v,d)*inv)).sqrMagnitude<(o.r+pad)*(o.r+pad))return true;
                }
                if(Min(tx,tz)>1)break;
                if(tx<tz){x+=sx;tx+=dx;}else{z+=sz;tz+=dz;}
            }
            return false;
        }
        // The generator visits a sector many times. Store faces in fixed-size
        // pages while placing objects, then expand one sector at a time. This
        // avoids repeatedly doubling three vertex/index lists in every sector.
        sealed partial class Geometry
        {
            const int PageSize=256;
            struct Face {
                public V a,b,c,d;
                public Color32 tint;
                public bool quad;
            }
            readonly List<Face[]> pages=new();
            int count;
            void Write(V a,V b,V c,V d,Color32 tint,bool quad){
                int i=count%PageSize;
                if(i==0)pages.Add(new Face[PageSize]);
                pages[pages.Count-1][i]=new Face{a=a,b=b,c=c,d=d,tint=tint,quad=quad};
                count++;
            }
            internal void Tri(V a,V b,V c,Color tint)=>Write(a,b,c,default,tint,false);
            internal void Quad(V a,V b,V c,V d,Color tint)=>Write(a,b,c,d,tint,true);
            internal void Fill(BakeBuffer buffer){
                var points=buffer.points;var tints=buffer.tints;var triangles=buffer.triangles;
                points.Clear();tints.Clear();triangles.Clear();
                int left=count;
                foreach(var page in pages){
                    int used=Min(left,PageSize);left-=used;
                    for(int i=0;i<used;i++){
                        ref readonly Face f=ref page[i];
                        int n=points.Count;points.Add(f.a);points.Add(f.b);points.Add(f.c);
                        tints.Add(f.tint);tints.Add(f.tint);tints.Add(f.tint);
                        triangles.Add(n);triangles.Add(n+1);triangles.Add(n+2);
                        if(!f.quad)continue;
                        points.Add(f.d);tints.Add(f.tint);
                        triangles.Add(n);triangles.Add(n+2);triangles.Add(n+3);
                    }
                }
            }
        }
        sealed class BakeBuffer
        {
            internal readonly List<V> points=new(8192);
            internal readonly List<Color32> tints=new(8192);
            internal readonly List<int> triangles=new(12288);
            internal Mesh Make(Geometry tile){
                tile.Fill(this);
                Mesh m=new Mesh{name="Island stonework"};
                if(points.Count>=65535)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(points);m.SetColors(tints);m.SetTriangles(triangles,0);
                m.UploadMeshData(true);return m;
            }
        }
        Geometry G(V p){
            int key=Grid(FloorToInt(p.x/SceneryCellSize),FloorToInt(p.z/SceneryCellSize));
            if(!sectors.TryGetValue(key,out var g))sectors.Add(key,g=new Geometry());
            return g;
        }
        MeshRenderer Put(Mesh mesh,Material mat,string name){
            GameObject obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            obj.transform.SetParent(root.transform,false);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;
            var view=obj.GetComponent<MeshRenderer>();view.sharedMaterial=mat;
            view.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;view.receiveShadows=false;return view;
        }
        void Box(V basePos,float w,float height,float depth,Color c,float yaw=0){
            V f=Dir(yaw)*(.5f*depth),s=Dir(yaw+PI*.5f)*(.5f*w),h=Y*height;
            V a=basePos-f-s,b=basePos-f+s,k=basePos+f+s,l=basePos+f-s;
            var g=G(basePos);
            g.Quad(a,b,b+h,a+h,c);g.Quad(b,k,k+h,b+h,c);g.Quad(k,l,l+h,k+h,c);g.Quad(l,a,a+h,l+h,c);
            g.Quad(a+h,b+h,k+h,l+h,c);
        }
        void Pole(V a,V b,float r,float r2,Color c,int faces=6){
            var g=G(a);
            V d=(b-a).normalized;
            V side=Abs(d.y)>.95f?V.Cross(d,Z).normalized:V.Cross(Y,d).normalized;
            V up=V.Cross(side,d);
            V u=side;
            for(int k=1;k<=faces;k++){
                float t=2*PI*k/faces;V v=Cos(t)*side+Sin(t)*up;
                if(r2<.001f)g.Tri(a+r*u,a+r*v,b,c);
                else{
                    g.Quad(a+r*u,a+r*v,b+r2*v,b+r2*u,c);
                    if(d.y>0&&r2>.08f)g.Tri(b,b+r2*v,b+r2*u,c);
                }
                u=v;
            }
        }
        void Band(V p,float radius,float width,Color c,float y=.005f,int n=64){
            var g=G(p);p+=Y*y;
            for(int j=0;j<n;j++){
                V a=Dir(j*2*PI/n),b=Dir((j+1)*2*PI/n);
                g.Quad(p+a*radius,p+b*radius,p+b*(radius+width),p+a*(radius+width),c);
            }
        }
        static int Pixel(V p)=>Clamp(RoundToInt(p.x*Units)+Half,0,Side-1)+Side*Clamp(RoundToInt(p.z*Units)+Half,0,Side-1);
        void Brush(V p,float r,int channel){
            float px=p.x*Units+Half,pz=p.z*Units+Half,rad=r*Units,rr=rad*rad;
            for(int z=Max(0,(int)(pz-rad));z<=Min(Side-1,(int)(pz+rad));z++)
            for(int x=Max(0,(int)(px-rad));x<=Min(Side-1,(int)(px+rad));x++){
                float v=((px-x)*(px-x)+(pz-z)*(pz-z))/rr;if(v>1)continue;
                int idx=x+Side*z;
                byte value=(byte)(255.0f*Clamp01((1-v)*(channel==3?1f:1.16f)));
                var f=paint[idx];
                if(channel==0){if(value>f.r)f.r=value;}
                if(channel==1){if(value>f.g)f.g=value;}
                if(channel==2){if(value>f.b)f.b=value;}
                if(channel==3){if(value>f.a)f.a=value;}
                paint[idx]=f;
            }
        }
        // The original sketch uses canvas coordinates and the vertical axis points south.
        static V Map(float x,float y)=>new V(x-300,0,240-y);
        void River(float width,params V[] line){
            for(int i=1;i<line.Length;i++){
                int n=CeilToInt(Dist(line[i-1],line[i])*2);
                for(int j=0;j<=n;j++){
                    V p=V.Lerp(line[i-1],line[i],j/(float)n);
                    Brush(p,width*(1+.075f*Sin(p.x*.37f+p.z*.29f)),2);
                }
            }
        }
        void Causeway(V p,V dir,float length){
            // Boards are flush with the combat plane so that projected attacks stay visible.
            var g=G(p);
            V side=V.Cross(Y,dir);
            int count=CeilToInt(length/.53f);
            V start=p-dir*length*.5f;
            for(int i=0;i<count;i++){
                V a=start+dir*(length*i/count)+Y*.003f,b=a+dir*(length/count-.019f);
                V w=side*Rng(3.15f,3.31f);
                g.Quad(a-w,b-w,b+w,a+w,Tone(Wood,.62f,1.09f));
                if(i%6==0||i==count-1){
                    foreach(int sign in sides){
                        V rail=a+side*(sign*3.11f);
                        Pole(rail,rail+Y*.79f,.133f,.104f,Oak);
                        Pole(rail+Y*.63f,rail+Y*.75f,.15f,.15f,Brass);
                        if(i!=count-1){
                            V next=rail+dir*(length*Min(6,count-1-i)/count);
                            Pole(rail+Y*.53f,next+Y*.53f,.057f,.057f,Wood,4);
                        }
                    }
                }
            }
        }
        static V Route(V a,V b,float bend,float t){
            if(Route41(a,b,t,out V path))return path;
            float offset=bend*Sin(t*PI)*(.8f+.32f*Sin(t*6.28f+.7f));
            return V.Lerp(a,b,t)+V.Cross(Y,(b-a).normalized)*offset;
        }
        static float Clearing(string kind)=>kind switch{
            "tower" or "bell" or "church" or "fort" or "beast" or "altar"=>18.3f,
            "spawn"=>8.4f,
            "elite"=>13.3f,
            _=>10.8f
        };
        void Paths(){
            // The older inland streams are shallow. The forge gorge has explicit banks.
            River(6.8f,Map(318,-20),Map(305,23),Map(312,49),Map(320,68),Map(320,90),Map(312,104),Map(287,119),
                Map(269,130),Map(263,152),Map(266,178),Map(256,212),Map(256,232),Map(269,269),Map(268,290),
                Map(260,314),Map(250,332),Map(254,365),Map(260,392),Map(250,452));
            River(4,Map(256,212),Map(216,184),Map(177,169),Map(146,166),Map(119,173),Map(85,175),Map(59,168),Map(30,151),Map(-16,147));
            foreach(var site in Isles)if(!Custom41(site))Brush(site.p,Clearing(site.type)+2.6f,1);
            Prepare41();
            foreach(var (a,b,bend) in WildRoads){
                V p=Isles[a].p,q=Isles[b].p;
                int n=CeilToInt(Dist(p,q)*1.4f);
                int wet=-1;
                for(int i=0;i<=n;i++){
                    V at=Route(p,q,bend,i/(float)n);
                    Brush(at,4.42f+.17f*Cos(at.z*.38f-at.x*.19f),0);
                    bool stream=paint[Pixel(at)].b>40;
                    if(stream&&wet<0)wet=i;
                    if(wet>=0&&(!stream||i==n)){
                        V origin=Route(p,q,bend,wet/(float)n);
                        Causeway((origin+at)*.5f,(at-origin).normalized,Dist(origin,at)+2.95f);
                        wet=-1;
                    }
                }
            }
            foreach(var (a,b,bend) in WildRoads){
                V p=Isles[a].p,q=Isles[b].p;
                int n=CeilToInt(Dist(p,q));
                float angle=Atan2(q.x-p.x,q.z-p.z);
                for(int i=8;i<n-6;i++){
                    V at=Route(p,q,bend,i/(float)n);
                    V axis=(Route(p,q,bend,(i+1f)/n)-at).normalized;
                    V side=V.Cross(Y,axis);
                    if(Reserved41(at)||paint[Pixel(at)].b>10||paint[Pixel(at)].g>10)continue;
                    if(i%23==7){
                        V stand=at+side*(i%2==0?4.65f:-4.65f);
                        if(CanPlace(stand,.6f)){
                            Box(stand,.63f,1.06f,.51f,Ashlar,angle);
                            Box(stand+Y, .77f,.16f,.63f,Cut,angle);
                            Beacon(stand+Y*1.16f,.59f);
                            Block(stand,.38f);
                        }
                    }
                    float sign=Rng()>.5f?1:-1;
                    V edge=at+side*(sign*Rng(2.35f,2.92f));
                    if(Rng()>.39f)Box(edge,.33f,.082f,Rng(.52f,.93f),Tone(Ashlar,.65f,1.03f),Atan2(axis.x,axis.z)+Rng(-.14f,.14f));
                    if(Rng()>.45f)Tuft(edge+side*sign*.64f,.35f);
                }
            }
        }
        void Beacon(V p,float size,Color? color=null){
            Pole(p,p+Y*(.3f*size),size*.24f,size*.41f,Coal,8);
            Pole(p+Y*(.28f*size),p+Y*(.365f*size),size*.45f,size*.45f,Brass,8);
            for(int i=0;i<4;i++){
                V arm=Dir(i*PI*.5f)*size;
                Pole(p+arm*.28f,p+arm*.44f+Y*(.68f*size),size*.053f,0,Iron,4);
            }
            lamps.Add((p+Y*(size*.36f),size,color??Ember));
        }
        void Pennant(V p,float height,Color c,float yaw=0){
            V a=p+Y*height,s=Dir(yaw+PI*.5f)*height*.165f;
            var g=G(p);
            Pole(p,a,.073f,.047f,Oak);
            Pole(a-s*1.18f,a+s*1.18f,.055f,.055f,Brass);
            Pole(a-Y*.045f,a+Y*.51f,.117f,0,Brass);
            V drop=Y*height*.41f;
            for(int i=0;i<6;i++){
                float u=i/3f-1,v=u+1/3f;
                V b=a+s*u,e=a+s*v;
                V m=b-drop*(1-.21f*Abs(u))+Z*(.133f*Sin(i*1.9f)-.1f);
                V n=e-drop*(1-.21f*Abs(v))+Z*(.133f*Sin((i+1)*1.9f)-.1f);
                g.Quad(b,e,n,m,i==0||i==5?Brass:Tone(c,.86f,1.08f));
            }
            V mid=a-drop*.43f-Z*.26f;
            g.Quad(mid+s*.3f,mid+Y*.37f,mid-s*.3f,mid-Y*.37f,Brass);
            Block(p,.15f);
        }
        void Crate(V p,float scale,float yaw){
            V side=Dir(yaw+PI*.5f)*(.46f*scale);
            Box(p,scale,.86f*scale,scale,Tone(Oak),yaw);
            foreach(int s in sides)Box(p+s*side,.063f*scale,.89f*scale,1.035f*scale,Iron,yaw);
            Pole(p-side+Y*(scale*.874f),p+side+Y*(scale*.874f),.039f,.039f,Wood,4);
        }
        void Tent(V p,float yaw,Color cloth){
            V s=Dir(yaw+PI*.5f),d=Dir(yaw),top=p+Y*2.73f;
            var g=G(p);
            foreach(int side in sides){
                V foot=p+s*(side*2.45f);
                for(int j=0;j<7;j++){
                    V offset=d*(j*.62f-2.17f),next=offset+d*.621f;
                    g.Quad(foot+offset,foot+next,top+next,top+offset,j==0||j==6?Tone(Brass):Tone(cloth,.82f,1.04f));
                }
                V end=p+d*(2.17f*side);
                g.Tri(end+s*2.44f,end-s*2.44f,end+Y*2.72f,side<0?Coal:cloth);
                Pole(end,end+Y*3.31f,.083f,.061f,Wood);
                Pole(end+Y*3.14f,end+Y*3.59f,.128f,0,Brass);
                foreach(int dir in sides)
                    Pole(end+Y*2.8f,end+s*(dir*2.52f),.076f,.062f,Oak,5);
            }
            Pole(top-d*2.55f,top+d*2.55f,.108f,.108f,Oak);
            Block(p,2.25f);
        }
        void Cabin(V p,float yaw,bool church){
            V d=Dir(yaw),s=Dir(yaw+PI*.5f);
            var g=G(p);
            Color tiles=church?Roof:Ink(0x6c3c35);
            float h=church?3.85f:2.74f,peak=church?6.32f:4.88f;
            Box(p,5.85f,h,5.52f,Ashlar,yaw);
            Box(p,6.2f,.42f,5.98f,Coal,yaw);
            Box(p+Y*.38f,6.28f,.21f,6.03f,Cut,yaw);
            foreach(int hand in sides){
                V f=p+d*(hand*2.78f);
                g.Tri(f+s*3+Y*h,f-s*3+Y*h,f+Y*peak,Ashlar);
                Box(f,1.38f,2.25f,.17f,Oak,yaw);
                foreach(int k in sides){
                    V corner=f+s*(k*2.72f);
                    Box(corner,.56f,h+.12f,.54f,Cut,yaw);
                    Box(f+s*(k*1.92f)+Y*1.19f,.48f,1.42f,.18f,Coal,yaw);
                    Box(f+s*(k*1.92f)+Y*1.31f,.21f,1.09f,.21f,Ember,yaw);
                }
                V e=p+s*(3.52f*hand)+Y*(h-.17f),top=p+Y*peak;
                for(int k=0;k<9;k++){
                    V a=V.Lerp(e,top,k/9f),b=V.Lerp(e,top,(k+1f)/9);
                    g.Quad(a-d*3.31f,a+d*3.31f,b+d*3.31f,b-d*3.31f,Tone(tiles));
                    Pole(a-d*3.35f,a+d*3.35f,.051f,.051f,k==0?Cut:Coal,4);
                }
                Pole(e+d*3.34f,top+d*3.34f,.12f,.12f,Brass);
                Pole(e-d*3.34f,top-d*3.34f,.12f,.12f,Brass);
            }
            Pole(p+Y*peak-d*3.6f,p+Y*peak+d*3.6f,.167f,.167f,Brass,8);
            if(church){
                V tip=p+Y*peak;
                Pole(tip,tip+Y*2.13f,.85f,.55f,Cut,8);
                Pole(tip+Y*2.1f,tip+Y*4.33f,.98f,.014f,Roof,8);
                Pole(tip+Y*4.21f,tip+Y*5.21f,.098f,0,Brass);
                lamps.Add((tip+Y*4.82f,.62f,Blue));
            }else{
                V chimney=p+s*2+d*1.26f;
                Box(chimney,1.31f,5.55f,1.26f,Coal,yaw);
                Box(chimney+Y*5.51f,1.54f,.3f,1.54f,Ashlar,yaw);
                Beacon(chimney+Y*5.84f,1.6f);
            }
            foreach(int k in sides)foreach(int j in sides)Block(p+s*(k*1.37f)+d*(j*1.31f),1.96f);
            Block(p,3.23f);
        }
        void Bell(V p,float s){
            Pole(p,p+Y*.24f*s,s*1.19f,s,Brass,16);
            Pole(p+Y*.24f*s,p+Y*.95f*s,s,s*.76f,Ink(0x8c5930),16);
            Pole(p+Y*.94f*s,p+Y*1.41f*s,s*.76f,.54f*s,Brass,16);
            Pole(p+Y*1.4f*s,p+Y*1.63f*s,.55f*s,.16f*s,Coal,16);
            Pole(p,p-Y*.33f*s,.14f*s,.22f*s,Wood);
            Pole(p+Y*.27f*s,p+Y*.36f*s,s*1.02f,s*.98f,Rune,16);
            for(int i=0;i<8;i++){
                V a=Dir(i*PI/4)*s;
                Pole(p+a*.96f+Y*(.37f*s),p+a*.76f+Y*(.98f*s),s*.056f,s*.04f,Brass,4);
            }
        }
        void Belfry(V p,bool bell){
            float h=bell?5.25f:4.43f;
            for(int j=0;j<6;j++)Pole(p+Y*(j*h/6),p+Y*((j+1)*h/6),2.63f-j*.12f,2.52f-j*.12f,Tone(Ashlar),10);
            for(int i=0;i<10;i++){
                V d=Dir(i*.2f*PI);
                Pole(p+d*2.52f,p+d*1.94f+Y*h,.31f,.19f,Cut,5);
                V q=p+Turn(d,18)*2.18f;
                Pole(q+Y*2.22f,q+Y*3.21f,.16f,.102f,Ember,4);
            }
            Pole(p+Y*(h-.24f),p+Y*h,2.13f,2.92f,Coal,10);
            Pole(p+Y*h,p+Y*(h+.22f),2.99f,2.94f,Cut,10);
            for(int i=0;i<6;i++){
                V q=p+Dir(i*PI/3+PI/6)*2.21f+Y*h;
                Pole(q,q+Y*3.08f,.22f,.18f,Oak);
                Pole(q+Y*.28f,q+Y*.49f,.31f,.28f,Brass);
            }
            if(bell)Bell(p+Y*(h+.65f),1.4f);
            else Beacon(p+Y*(h+.23f),1.93f,Blue);
            V roof=p+Y*(h+3.03f);
            for(int i=0;i<5;i++){
                float r=3.55f-i*.65f;
                Pole(roof,roof+Y*.12f,r,r-.05f,i==0?Brass:Coal,10);
                Pole(roof+Y*.11f,roof+Y*.84f,r-.07f,Max(.01f,r-.82f),Tone(Roof),10);
                roof+=Y*.79f;
            }
            Pole(roof-Y*.27f,roof+Y*1.5f,.33f,.02f,Brass);
            lamps.Add((roof+Y*1.39f,.66f,bell?Rune:Blue));
            Block(p,2.7f);
        }
        void Bastion(V p){
            Pole(p,p+Y*5.9f,3.45f,2.65f,Iron,12);
            for(int i=0;i<12;i++){
                float a=i*PI/6;
                V d=Dir(a);
                Box(p+d*2.95f+Y*6,.96f,1.05f,1,Ashlar,a);
                Pole(p+d*3.46f,p+d*2.69f+Y*5.87f,.29f,.25f,Ashlar,5);
                if(i%2==0)Pole(p+d*3.11f+Y*2.82f,p+d*2.89f+Y*4.47f,.12f,.13f,Ember);
            }
            Pole(p+Y*5.37f,p+Y*6.12f,2.67f,3.63f,Cut,12);
            Beacon(p+Y*6.14f,1.95f);
            Block(p,3.46f);
        }
        void Needle(V p,float height,Color sigil){
            float r=height*.19f;
            Pole(p,p+Y*.46f,r*1.6f,r*1.28f,Coal,8);
            Pole(p+Y*.42f,p+Y*(height*.73f),r,r*.71f,Iron,6);
            Pole(p+Y*(height*.73f),p+Y*height,r*.71f,.01f,Cut,6);
            Pole(p+Y*(height*.66f),p+Y*(height*.69f),r*.91f,r*.92f,Brass);
            for(int i=0;i<3;i++){
                V d=Dir((i*2+1)*PI/3);
                Pole(p+d*r*.89f+Y*.51f,p+d*r*.69f+Y*(height*.61f),.087f,.034f,sigil,4);
            }
            Block(p,r*1.06f);
            lamps.Add((p+Y*height,.65f,sigil));
        }
        void StoneArch(V p,float yaw,Color c){
            V side=Dir(yaw+PI*.5f);
            foreach(int k in sides){
                V q=p+side*(k*3.66f);
                for(int i=0;i<6;i++){
                    float w=i%5==0?1.73f:1.39f;
                    Box(q+Y*(i*.82f),w,.79f,w,Tone(Ashlar),yaw);
                }
                Block(q,1.0f);
                Beacon(q+Y*4.94f,1.14f,c);
            }
            for(int i=0;i<13;i++){
                float t=i*PI/13;
                V pos=p+Y*4.28f;
                V a=side*Cos(t)+Y*Sin(t)*.77f,b=side*Cos(t+PI/13)+Y*Sin(t+PI/13)*.77f;
                Pole(pos+a*3.51f,pos+b*3.51f,.62f,.63f,i==6?Brass:Tone(Ashlar),6);
            }
            Bell(p+Y*4.64f,1.03f);
        }
        void Dock(V p){
            // The landing has its own visual silhouette: planked pier, mooring
            // lines, a pair of ivory sails and a single avenue leading north.
            V f=p-Z*2.2f;
            for(int i=0;i<33;i++){
                V q=f+Z*(6-i*.564f);
                Box(q-Y*.113f,Rng(12.79f,13.18f),.117f,.54f,Tone(Wood,.55f,.87f));
                if(i%5==0)foreach(int k in sides){
                    V a=q+X*k*6.32f;
                    Pole(a,a+Y*.91f,.196f,.181f,Oak);
                    Pole(a+Y*.64f,a+Y*.79f,.22f,.22f,Brass);
                    if(i==5||i==25)Beacon(a+Y*.92f,.9f);
                    if(i>0)Pole(a+Y*.53f,a+Y*.53f+Z*2.82f,.053f,.053f,Wood,4);
                    Block(a,.19f);
                }
            }
            foreach(int k in sides){
                V q=p+X*(k*9.4f)-Z*Rng(3.2f,5);
                V along=(Z+X*(k*.17f)).normalized,across=V.Cross(Y,along);
                var g=G(q);
                for(int i=0;i<18;i++){
                    V Rim(float t)=>q+along*(6*Cos(t))+across*(2.14f*Sin(t))+Y*(.54f+.69f*Pow(Abs(Cos(t)),3));
                    V a=Rim(i*PI/9),b=Rim((i+1)*PI/9);
                    g.Quad(a,b,q+(b-q)*.8f-Y*1.47f,q+(a-q)*.8f-Y*1.47f,Tone(Oak));
                    g.Tri(a,b,q+Y*.49f,Wood);
                    Pole(a,b,.089f,.089f,Brass,4);
                }
                // Oak thwarts, coiled rope, lantern and two weathered rowing blades.
                for(int i=1;i<=4;i++){
                    V center=q-along*(i*1.02f)+Y*.99f;
                    V side=across*(1.97f-.146f*i);
                    Pole(center-side,center+side,.18f,.18f,i%2==0?Oak:Wood,4);
                    Pole(center-side,center+side,.091f,.091f,Cut,4);
                }
                foreach(int hand in sides){
                    V row=q-along*2.77f+across*(1.68f*hand)+Y*1.12f;
                    V toe=row-across*(1.04f*hand)-along*1.62f;
                    V heel=row+across*(1.07f*hand)+along*1.08f-Y*.81f;
                    Pole(toe,heel,.057f,.067f,Oak,5);
                    Pole(heel,heel+along*.72f+across*(hand*.48f)-Y*.21f,.118f,.197f,Wood,5);
                    Pole(q+Y*7.22f+across*(2.34f*hand),q-along*4.89f+across*(.87f*hand)+Y*.99f,.025f,.025f,Oak,4);
                }
                V mooring=q-along*4.79f+Y*1.16f;
                for(int n=0;n<4;n++)Band(mooring,.13f+n*.051f,.033f,Brass,.12f,18);
                Beacon(q-along*5.46f+Y*1.12f,.55f);
                V knot=q-across*(k*2.09f)+Y*.87f;
                V tie=p+X*(6.32f*k)-Z*4.22f+Y*.69f;
                V loop=(knot+tie)*.5f-Y*.23f;
                Pole(knot,loop,.041f,.041f,Cream,4);Pole(loop,tie,.041f,.041f,Cream,4);
                Pole(q,q+Y*8,.117f,.066f,Oak);
                Pole(q+Y*7.3f-across*2.67f,q+Y*7.3f+across*2.67f,.077f,.077f,Oak);
                V Sail(float u,float v)=>q+across*((u-.5f)*(4.72f-.6f*v))+Y*(2.35f+4.95f*v+.29f*Sin(u*PI)*(1-v))
                        +along*(1.27f*Sin(PI*v)-.07f*Cos(10*u)+.1f);
                for(int j=0;j<9;j++)for(int i=0;i<10;i++){
                    float u=i*.1f,t=j/9f;
                    g.Quad(Sail(u,t),Sail(u+.1f,t),Sail(u+.1f,t+1/9f),Sail(u,t+1/9f),
                        i==0||i==9||j==0||j==8?Brass:(i==4||i==5)&&j>=3&&j<=5?Cloth:Tone(Cream,.92f,1f));
                }
                Pole(q+along*5.78f+Y*1.15f,q+Y*7.7f,.028f,.028f,Wood,4);
                for(int i=-2;i<=2;i++)Block(q+along*(i*2.11f),2.08f-Abs(i)*.38f);
                for(int i=0;i<4;i++){
                    V crate=p+X*(k*(3.9f+i%2*1.14f))+Z*(1.37f-i/2*1.19f);
                    Crate(crate,1.05f,Rng(-.1f,.1f));Block(crate,.61f);
                }
                V gate=p+X*(5.3f*k)+Z*6.25f;
                Pennant(gate+X*k*1.13f,3.92f,Ink(0x345b65));
                Pole(gate,gate+Y*1.23f,.52f,.46f,Ashlar,8);Beacon(gate+Y*1.23f,1.22f);
                Block(gate,.5f);
            }
        }
        bool CanPlace(V p,float r,bool reserveSite=true){
            if(Reserved41(p)||Abs(p.x)+r>293||p.z-r<Coast(p.x)+2||p.z+r>233)return false;
            bool Obstructed(V at){
                var mask=paint[Pixel(at)];
                return mask.r>52||mask.b>44||reserveSite&&mask.g>32;
            }
            if(Obstructed(p))return false;
            if(r>.31f)for(int i=0;i<6;i++)if(Obstructed(p+Dir(PI/3*i)*r))return false;
            var row=At(p);
            if(row!=null)foreach(var o in row)if(Dist(o.p,p)<r+o.r+1.4f)return false;
            return true;
        }
        void Seal(V p,float span,Color pulse,bool major=false){
            // Flat, non-blocking channel inlays. Keep the centre free for the reward itself.
            float r=major?4.6f:2.68f;
            var g=G(p);
            Band(p,r-.27f,.34f,Coal);
            Band(p,r-.25f,.046f,Brass,.009f);
            Band(p,r+.05f,.058f,Cut,.009f);
            Band(p,r*.48f,.063f,Brass,.008f);
            for(int i=0;i<24;i++){
                V d=Dir(i*PI/12),side=V.Cross(Y,d);
                if(i%3==0){
                    V mid=p+d*(r*.79f)+Y*.009f;
                    g.Quad(mid-d*.66f,mid-side*.27f,mid+d*.58f,mid+side*.27f,Brass);
                    mid+=Y*.003f;
                    g.Quad(mid-d*.41f,mid-side*.17f,mid+d*.38f,mid+side*.17f,Coal);
                }
                V a=p+d*(r-.08f)+Y*.012f;
                g.Quad(a-d*.127f,a+side*.055f,a+d*.11f,a-side*.055f,i%3==0?pulse:Brass);
            }
            if(major){
                Band(p,span-.56f,.069f,Ashlar,.005f,128);
                Band(p,span-.23f,.11f,Cut,.006f,128);
                for(int i=0;i<60;i++){
                    V d=Dir(i*PI/30);
                    Box(p+d*(span-.37f),.17f,.023f,i%5==0?1.28f:.49f,i%5==0?Brass:Coal,i*PI/30);
                }
            }
        }
        static Color Hue(WildSite s)=>s.type switch{
            "church" or "tower"=>Blue,
            "altar" or "fort" or "beast" or "elite"=>Ink(0xff6734,0),
            "shrine"=>s.id switch{
                "c"=>Ink(0x9597ff,0),"f"=>Blue,"ab"=>Ink(0x9edd56,0),
                "r"=>Ink(0x70e3a4,0),"j"=>Ink(0xf47474,0),_=>Ember
            },
            "bell"=>Rune,
            _=>Ember
        };
        void Site(WildSite s){
            V p=s.p;float span=Clearing(s.type);
            string kind=s.type;
            Color c=Hue(s);
            if(kind=="spawn"){
                Dock(p);Seal(p,span,c);return;
            }
            bool big=span>=18;
            // Choose a sector between roads. Leave the entire inner disc playable.
            bool Find(float target,float size,out V result,out float angle){
                for(int i=0;i<48;i++){
                    float a=target+(i%2==0?-1:1)*((i+1)/2)*PI/24;
                    V at=p+Dir(a)*(span+size+.37f);
                    if(!CanPlace(at,size,false))continue;
                    angle=a;result=at;return true;
                }
                result=V.zero;angle=0;return false;
            }
            if(kind=="bell"||kind=="tower"){
                if(Find(PI+.39f,2.92f,out var q,out _))Belfry(q,kind=="bell");
                if(kind=="bell"&&Find(.37f,4.36f,out var arch,out float rot))StoneArch(arch,rot,c);
            }else if(kind=="church"||kind=="forge"){
                if(Find(kind=="church"?PI-.61f:.57f,4.47f,out var q,out float a))Cabin(q,a,kind=="church");
                if(kind=="forge"&&Find(4.43f,2,out q,out _)){
                    Pole(q,q+Y*1.12f,2.06f,1.83f,Ashlar,8);
                    Beacon(q+Y*1.15f,2.05f);
                    Block(q,2);
                }
            }else if(kind=="fort"){
                for(int k=0;k<3;k++)if(Find(PI+k*2.04f,3.61f,out var q,out _))Bastion(q);
            }else if(kind=="camp"||kind=="elite"){
                for(int k=0;k<(kind=="camp"?2:3);k++)if(Find(.53f+k*2.28f,3.1f,out var q,out float a)){
                    Tent(q,a,k==0?Cloth:Ink(0x837051));
                    V pile=q+Dir(a+PI*.5f)*3.72f;
                    if(CanPlace(pile,.92f,false)){Crate(pile,1.23f,a);Crate(pile+Y*1.07f,.88f,a+.22f);Block(pile,.81f);}
                }
            }else if(kind=="shrine"||kind=="altar"){
                if(Find(.31f,4.56f,out V q,out float a))StoneArch(q,a,c);
                for(int k=0;k<3;k++)if(Find(1.97f*k+1.22f,1.53f,out var at,out _))Needle(at,Rng(4.55f,6.62f),c);
            }
            for(int i=0;i<24;i++){
                float a=2*PI*i/24+.13f;
                V d=Dir(a),q=p+d*(span+1.35f);
                if(!CanPlace(q,1,false))continue;
                if(kind=="beast"){
                    V b=q+Y*Rng(2.75f,4.8f)-d*.7f;
                    Pole(q,b,.71f,.49f,Cream);Pole(b,b+Y*1.78f-d*1.92f,.49f,0,Cream);
                    Block(q,.81f);
                }else if(i%5==0)Pennant(q,4.43f,kind=="church"?Roof:Cloth,a);
                else if(i%3==0){
                    Box(q,1.21f,1.24f,1.21f,Coal,a);
                    Box(q+Y*1.19f,1.36f,.26f,1.36f,Cut,a);
                    Beacon(q+Y*1.47f,1.05f,c);Block(q,.79f);
                }else if(kind=="camp"||kind=="elite"){
                    V sdir=V.Cross(Y,d);
                    for(int j=-2;j<=2;j++){
                        V foot=q+sdir*(j*.39f);
                        V top=foot+Y*Rng(1.04f,1.84f)+d*Rng(.03f,.29f);
                        Pole(foot,top,.19f,.152f,Tone(Oak),5);
                        Pole(top,top+Y*.33f,.158f,0,Wood,5);
                        Block(foot,.18f);
                    }
                    Pole(q+Y*.62f-sdir,q+Y*.62f+sdir,.095f,.086f,Wood);
                }else{
                    float height=Rng(.45f,1.72f);
                    for(int j=0;j<3;j++)Box(q+Y*(j*height*.333f),1.88f,height*.326f,1.41f,Tone(Ashlar),a);
                    Block(q,.93f);
                }
            }
            // Worn, flush sections of paving along the outer perimeter of each arena.
            for(int i=0;i<(big?224:79);i++){
                float a=Rng(0,PI*2);V d=Dir(a);
                V q=p+d*Rng(span*.68f,span);
                if(paint[Pixel(q)].r>25)continue;
                float size=Rng(.17f,.71f);
                V side=V.Cross(Y,d)*size;d*=size*.53f;
                q+=Y*Rng(.002f,.007f);
                var shade=Tone(Ashlar,.78f,.98f);
                if(i%3==0||kind=="church"&&Abs(q.x-p.x)<2.71f||kind=="fort"&&Abs(Abs(q.x-p.x)-9.7f)<2.2f)continue;
                G(q).Quad(q-side-d,q+side*.7f-d,q+side+d,q-side*.61f+d,shade);
            }
        }
        void Rock(V p,float w,float h,Color color){
            KeepLayout42(h>1.4f?32:22);
            Shale42(p,w,w,h,color);
        }
        void Pine(V p,float height,bool snow){
            KeepLayout42(2+2*28+2*22+(snow?26:0));
            Fir42(p,height,snow);
            Block(p,.053f*height);
            Brush(p,height*.43f,3);
        }
        void Thorn(V p,float h){
            KeepLayout42(17);
            Snag42(p,h);
            Block(p,h*.103f);
        }
        void Tuft(V p,float h){
            KeepLayout42(p.x>91||p.z>118?18:19);
            Sedges42(p,h);
        }
        void Forest(){
            for(int i=0;i<3800;i++){
                V p=new V(Rng(-293,293),0,Rng(-216,233));
                bool ice=p.x< -106&&p.z>102;
                bool forest=p.x< -80||p.x<75&&p.z< -70;
                if(!CanPlace(p,1.41f))continue;
                float cover=PerlinNoise(p.x*.034f+62,p.z*.034f+19);
                if(cover<(forest?.23f:.51f))continue;
                float height=Rng(3.36f,7.67f);
                if(p.x>97||Rng()<.11f)Thorn(p,height*.79f);
                else Pine(p,height,ice);
                if(cover>.57f){
                    V neighbor=p+Dir(Rng(0,PI*2))*Rng(2.9f,4.83f);
                    if(CanPlace(neighbor,1.4f)&&p.x<84)Pine(neighbor,height*.64f,ice);
                }
            }
            for(int i=0;i<1900;i++){
                V p=new V(Rng(-294,294),0,Rng(-212,235));
                float w=Rng(.61f,2.15f);
                if(!CanPlace(p,w))continue;
                float height=w*Rng(.69f,1.94f);
                Color stoneColor=p.x>100?Ink(0x654638):p.z>93?Ink(0x616877):Ink(0x515451);
                Rock(p,w,height,stoneColor);Block(p,w*.88f);
                for(int j=0;j<2;j++){
                    V q=p+Dir(Rng(0,PI*2))*w;
                    Rock(q,w*.34f,Rng(.18f,.47f),stoneColor);
                }
            }
            for(int i=0;i<14800;i++){
                V p=new V(Rng(-294,294),0,Rng(-216,235));
                if(Reserved41(p)||p.z<Coast(p.x))continue;
                var pix=paint[Pixel(p)];
                if(pix.r>124||pix.b>111||pix.g>80)continue;
                float h=Rng(.29f,.72f);
                Tuft(p,h);
                if(i%3!=0)Tuft(p+Dir(i*5.91f)*.47f,h*.81f);
                if(i%2==0)Tuft(p+Dir(i*2.1f)*.65f,h*.68f);
            }
            for(int i=0;i<980;i++){
                float x=Rng(-301,301);
                V p=i%3==0?new V(x,0,Rng(237,248)):new V(i%3==1?Rng(297,312):Rng(-312,-297),0,Rng(-182,243));
                if(p.z<Coast(p.x))continue;
                float w=Rng(2.3f,5.44f);
                Rock(p,w,Rng(3,10),p.x>83?Ink(0x593934):Ink(0x484750));
                Block(p,w*.88f);
            }
        }
        void Ribbon(V a,V b,float width,Color color){
            V s=V.Cross(Y,b-a).normalized*(width*.5f);
            G(a).Quad(a-s,a+s,b+s,b-s,color);
        }
        void Candle(V p,float h){
            Pole(p,p+Y*h,.085f,.079f,Cream,5);
            Pole(p+Y*h,p+Y*(h+.13f),.051f,.001f,Rune,4);
            lamps.Add((p+Y*(h+.05f),.25f,Ember));
        }
        void DressedCourts(){
            foreach(var s in Isles){
                V p=s.p;
                var g=G(p);float r=Clearing(s.type);
                if(Custom41(s)||s.type=="spawn")continue;
                switch(s.type){
                    case "fort":
                        foreach(int k in sides)foreach(int sign in sides){
                            V q=p+X*(17*k)+Z*(sign*9.8f);
                            if(!CanPlace(q,1,false))continue;
                            Pennant(q,5.73f,Cloth,.21f*k);Beacon(q+X*(k*1.06f),1.14f);
                        }
                        break;
                    case "altar":
                        for(int j=0;j<12;j++){
                            float a=j*PI/6;V d=Dir(a);
                            V at=p+d*15.7f;
                            Rock(at,.84f,.35f,Coal);Beacon(at+Y*.27f,1.3f);
                            for(int n=0;n<6;n++){
                                V b=at+Dir(n*PI/3)*.82f;
                                Pole(b,b+Y*Rng(.37f,1.13f),.24f,0,Iron,5);
                            }
                        }
                        break;
                    case "camp":
                    case "elite":
                        foreach(int side in sides){
                            V q=p+Dir(PI*.5f*side-.22f)*8.24f;
                            for(int k=0;k<9;k++)Rock(q+Dir(.698f*k)*.81f,.28f,.26f,Ashlar);
                            for(int k=0;k<5;k++)Pole(q+Dir(k*.63f)*.62f,q-Dir(k*.63f)*.62f+Y*.32f,.13f,.109f,Oak,5);
                            if(side==(System.Array.IndexOf(Isles,s)%2==0?1:-1))lamps.Add((q+Y*.31f,1.09f,Ember));
                        }
                        break;
                }
                // Small fractured stone fragments and low herbs break up the hard court edge.
                for(int i=0;i<(r>15?187:104);i++){
                    float a=Rng(0,2*PI);
                    V at=p+Dir(a)*r*Rng(.75f,1.16f);
                    if(paint[Pixel(at)].r>132)continue;
                    float scale=Rng(.031f,.191f);
                    V along=Dir(a+.36f)*scale,side=V.Cross(Y,along)*.51f;
                    V peak=at+Y*(scale*.58f);
                    g.Tri(at-along,at+side,peak,Tone(Ashlar));
                    g.Tri(at+side,at+along,peak,Tone(Cut));
                    g.Tri(at+along,at-side,peak,Iron);
                    g.Tri(at-side,at-along,peak,Coal);
                    if(i%4==0)Tuft(at+along,.33f);
                }
            }
        }
        void Throne(){
            V p=WildFinal;
            var g=G(p);
            // The last court is suspended above a glowing flooded vault.
            Band(p,18.62f,.38f,Coal,.007f,160);
            Band(p,18.74f,.054f,Rune,.012f,160);
            Band(p,18.35f,.075f,Brass,.011f,160);
            for(int i=0;i<24;i++){
                float angle=i*PI/12;
                V a=Dir(angle),b=V.Cross(Y,a);
                V q=p+a*20.31f;
                float ht=i%3==0?5.26f:2.08f;
                Pole(q,q+Y*ht,1.03f,.74f,Iron,8);
                Pole(q+Y*(ht-.42f),q+Y*ht,1,1.23f,Cut,8);
                if(i%3==0){
                    Beacon(q+Y*ht,1.46f);
                    V end=p+Dir(angle+PI*.25f)*20.31f+Y*ht;
                    V start=q+Y*ht;
                    for(int k=0;k<21;k++){
                        float u=k/21f,v=(k+1)/21f;
                        Pole(V.Lerp(start,end,u)-Y*(2.03f*Sin(u*PI)),V.Lerp(start,end,v)-Y*(2.03f*Sin(v*PI)),.09f,.09f,k%2==0?Iron:Brass);
                    }
                }else{
                    Pole(q+Y*ht,q+Y*(ht+2.22f),1.05f,0,Coal);
                }
            }
            for(int i=0;i<148;i++){
                V q=p+Dir(i*2.4f)*Rng(24,48);
                Rock(q,Rng(1.3f,4.73f),Rng(1.2f,10),Ink(0x452c35));
            }
            StoneArch(p+Z*22,0,Ember);
        }
        // The local XY channels let the surface shader lay out masonry, tracks
        // and carpets around each landmark without one draw call per decal.
        Texture2D CourtMasks(){
            const int N=720;
            Color32[] px=new Color32[N*N];
            foreach(var s in Isles){
                int theme=s.type switch{
                    "camp" or "elite"=>1, "church"=>2, "tower"=>3, "fort"=>4, "beast"=>5,
                    "altar"=>6, "shrine"=>7, "forge"=>8, "bell"=>9,_=>0};
                if(theme==0)continue;
                int cx=RoundToInt(s.p.x)+N/2,cz=RoundToInt(s.p.z)+N/2;
                int r=CeilToInt(Clearing(s.type))+3;
                for(int z=-r;z<=r;z++)for(int x=-r;x<=r;x++){
                    if(x*x+z*z>r*r)continue;
                    px[cx+x+(cz+z)*N]=new Color32((byte)(128+x*5),(byte)(128+z*5),(byte)theme,(byte)RoundToInt(Clearing(s.type)*10));
                }
            }
            var mask=new Texture2D(N,N,TextureFormat.RGBA32,false,true){
                name="Landmark coordinates",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            mask.SetPixels32(px);mask.Apply(false,true);return mask;
        }
        const int GrainSize=192;
        Color32[] _noise;
        void PlaceIsland(){
            paint=new Color32[Side*Side];
            // Paint the coast first, so clearings and the base of the jetty can sit on it.
            for(int x=0;x<Side;x++){
                float coastZ=Coast((x-Half)/(float)Units)*Units+Half;
                for(int z=0;z<=coastZ+4;z++)paint[z*Side+x].b=(byte)(255*Clamp01((coastZ+3-z)/6));
            }
            Paths();
            foreach(var s in Isles)if(!Custom41(s))Site(s);
            Forest();Throne();DressedCourts();
            BuildHarbor41();BuildWood41();BuildForge41();Highlands41();
            Outposts41();Details41();
            Sanctums42();Holdings42();Kilns42();
            _noise=new Color32[GrainSize*GrainSize];
            for(int i=0;i<_noise.Length;i++)_noise[i]=new Color32((byte)seed.Next(256),(byte)seed.Next(256),(byte)seed.Next(256),(byte)seed.Next(256));
        }
        internal void Build(){
            root=new GameObject("Mistbell  |  雾钟岛");
            sites=CourtMasks();
            atlas=new Texture2D(Side,Side,TextureFormat.RGBA32,false,true){
                name="Mistbell channels",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            // A single tile of RGBA noise is reused at several frequencies, including the sea.
            grain=new Texture2D(GrainSize,GrainSize,TextureFormat.RGBA32,true,true){
                name="Island grain",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Repeat};
            sunMap41=new Texture2D(SunW,SunH,TextureFormat.R8,false,true){
                name="Island occluders",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            _heightField42=new Texture2D(HeightColumns,HeightRows,TextureFormat.R8,false,true){
                name="Actor footing",wrapMode=TextureWrapMode.Clamp};
            if(!ReadIsland()){
                GenerateIsland();
                atlas.SetPixels32(paint);paint=null;
                grain.SetPixels32(_noise);_noise=null;
                sunMap41.LoadRawTextureData(_depth41);_depth41=null;
                _heightField42.LoadRawTextureData(FootingTable());
                var floor=new Geometry();
                _relief=Ground41(floor);
                _fieldMesh=_bakeBuffer.Make(floor);
            }
            atlas.Apply(false,true);grain.Apply(true,true);sunMap41.Apply(false,true);
            land=new Material(Resources.Load<Shader>("ExpScapeLand"));
            stone=new Material(Resources.Load<Shader>("ExpScapeStone"));
            land.SetTexture("_Sites",sites);land.SetTexture("_Atlas",atlas);land.SetTexture("_Dust",grain);
            stone.SetTexture("_Dust",grain);
            Put(_fieldMesh,land,"Shallows · roads · ruins");
            stone.SetTexture("_Sun41",sunMap41);land.SetTexture("_Sun41",sunMap41);
            BindWeather42();BakeHaze();
            Camera.onPreCull+=PrepareScenery;
        }
        Texture2D _hazeLut;
        // Only the screen-space falloff is invariant. Cloud noise and time of day
        // are still evaluated at the original pixel coordinates.
        void BakeHaze(){
            const int size=128;
            var data=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float u=(x+.5f)/size,v=(y+.5f)/size;
                float m=(u-.5f)*(u-.5f)+(v-.5f)*(v-.5f);
                float edge=SmoothStep(0,1,InverseLerp(.05f,.52f,m));
                float far=SmoothStep(0,1,InverseLerp(.55f,1,v));
                float vignette=1-.54f*SmoothStep(0,1,InverseLerp(.04f,.59f,m));
                data[y*size+x]=new Color((.19f*edge+.09f*far)*3,(.23f*edge+.18f*far)*2,vignette,1);
            }
            _hazeLut=new Texture2D(size,size,TextureFormat.RGBA32,false,true){name="Mistbell falloff",wrapMode=TextureWrapMode.Clamp};
            _hazeLut.SetPixels32(data);_hazeLut.Apply(false,true);
            land.SetTexture("_HazeFalloff",_hazeLut);
            stone.SetTexture("_HazeFalloff",_hazeLut);
        }
        const int CrowdEnter=16,CrowdExit=12;
        internal bool Crowded{get;private set;}
        void UpdateCrowd(Ash owner,V eye){
            if(!ReducedMeshes||HeroMeshLevel<2||owner.zoom*owner._viewScale<1||owner.mob.Count<CrowdExit){
                Crowded=false;
                return;
            }
            // Ignore distant groups fighting other seats. Separate thresholds avoid
            // toggling every piece of armour when an enemy enters or leaves the view.
            int threshold=Crowded?CrowdExit:CrowdEnter;
            float halfHeight=_camera.orthographicSize;
            float halfWidth=halfHeight*_camera.aspect;
            float depth=halfHeight/Max(.1f,-_camera.transform.forward.y);
            int nearby=0;
            foreach(var enemy in owner.mob){
                if(enemy.wait>0||enemy.hp<=0||Mathf.Abs(enemy.p.x-eye.x)>halfWidth+enemy.size||
                    Mathf.Abs(enemy.p.z-eye.z)>depth+enemy.size)continue;
                if(++nearby>=threshold){Crowded=true;return;}
            }
            Crowded=false;
        }
        internal bool ReducedMeshes{get;private set;}
        // Keep finer silhouettes in the close camera preset and on larger displays.
        internal short HeroMeshLevel{get;private set;}
        internal void SetGraphics(GraphicsPreset preset){
            ReducedMeshes=preset==GraphicsPreset.Performance;
            void Configure(Material material){
                if(preset==GraphicsPreset.Performance)material.EnableKeyword("DUYE_FAST");
                else material.DisableKeyword("DUYE_FAST");
                if(preset==GraphicsPreset.Balanced)material.EnableKeyword("DUYE_BALANCED");
                else material.DisableKeyword("DUYE_BALANCED");
            }
            Configure(land);Configure(stone);
            if(preset==GraphicsPreset.Performance)
                _groundCache??=GroundSurfaceCache.Create(_camera,_fieldMesh,_relief,land);
            else{
                _groundCache?.Dispose();_groundCache=null;
            }
        }
        internal void Dispose(){
            _groundCache?.Dispose();_groundCache=null;
            Camera.onPreCull-=PrepareScenery;
            DisposeScenery();
            if(root){root.SetActive(false);Destroy(root);}
            if(_fieldMesh)Destroy(_fieldMesh);
            if(sunMap41)Destroy(sunMap41);
            if(_hazeLut)Destroy(_hazeLut);
            if(_heightField42)Destroy(_heightField42);
            Shader.SetGlobalFloat("_Wastes42",0);
            if(land)Destroy(land);if(stone)Destroy(stone);
            if(atlas)Destroy(atlas);if(grain)Destroy(grain);if(sites)Destroy(sites);
        }
        static readonly int StormId=Shader.PropertyToID("_Storm"), PilotId=Shader.PropertyToID("_Pilot"),
            DayId=Shader.PropertyToID("_Dusk"), SecondId=Shader.PropertyToID("_Second"),ThirdId=Shader.PropertyToID("_Third");
        readonly Vector4[] players=new Vector4[3];
        internal void Paint(Ash owner,V eye,V player,float dt,float night,V center,float radius,bool finale){
            PrepareScenery(owner.cam);PreloadScenery();
            HeroMeshLevel=(short)(owner._viewScale<1||owner.cam.pixelHeight>1080?1:2);
            UpdateCrowd(owner,eye);
            float t=owner.clock;
            int phase=owner.wild.phase;
            float active=phase<4&&radius<799&&radius>0?1:0;
            if(phase==0||phase==2)night=Lerp(night,.91f,1-SmoothStep(0,1,owner.wild.left/90f));
            dusk=MoveTowards(dusk,night,dt*.72f);
            Vector4 storm=new Vector4(center.x,center.z,radius,active);
            land.SetFloat(DayId,dusk);stone.SetFloat(DayId,dusk);
            land.SetVector(StormId,storm);stone.SetVector(StormId,storm);
            int count=0;
            players[count++]=new Vector4(player.x,player.z,Floor41(player),0);
            if(owner._inRoom)foreach(var f in owner._fighters){
                if(f==null||f==owner||f.h==null||count>=3)continue;
                players[count++]=new Vector4(f.h.p.x,f.h.p.z,Floor41(f.h.p),0);
            }
            // The horizontal projection is constant per player. The depth pass uses
            // it as a conservative bound before evaluating the full cutaway.
            if(!owner.cam.orthographic){
                var lens=owner.cam.transform.position;
                for(int i=0;i<count;i++)players[i].w=(lens.x-players[i].x)/Max(.1f,lens.y-players[i].z);
            }
            while(count<3)players[count++]=new Vector4(-999,-999,0,0);
            stone.SetVector(PilotId,players[0]);stone.SetVector(SecondId,players[1]);stone.SetVector(ThirdId,players[2]);
            Relight42(eye,t,owner.cam);
            var glow=owner.glow;
            float view=Max(30,owner.cam.orthographicSize*owner.cam.aspect+10);
            for(int i=0;i<lamps.Count;i++){
                var l=lamps[i];
                if(Abs(eye.x-l.pos.x)>view||Abs(eye.z-l.pos.z)>view+8)continue;
                float f=(.93f+.083f*Cos(17*t+i*51)+.061f*Sin(11*t+i*2.13f))*l.size;
                if(finale)f*=.76f;
                var tint=l.tint;
                V q=l.pos; q.y-=Floor41(q);
                V ground=new V(q.x,.027f,q.z);
                glow.Disc(ground,4.88f*f,A(tint,.15f/(1+q.y*.27f)),true);
                glow.Fire(q-Y*.38f*f,q+Y*1.19f*f+X*.19f,.54f*f,A(tint,.98f));
                glow.Disc(q+Y*.26f*f,2.1f*f,A(tint,.28f));
                glow.Disc(q+Y*.23f*f,.45f*f,A(tint,.86f));
                for(int j=0;j<8;j++){
                    float v=Repeat(t*(.43f+j*.043f)+i*.6183f+j*.383f,1);
                    V spark=q+Y*(v*2.31f*f)+Dir(v*4+i+j*2)*v*.62f+X*v*v*.71f;
                    glow.Beam(spark,spark+Y*.11f,.041f,A(tint,1-v));
                }
            }
            // Stable world positions and independent phases avoid flicker on the walk.
            bool firefield=finale||Dist(eye,Isles[20].p)<34;
            V origin=firefield?(finale?WildFinal:Isles[20].p):V.zero;
            if(firefield){
                for(int j=0;j<193;j++){
                    float v=Repeat(t*(.113f+.047f*Sin(j*33))+j*.618f,1);
                    V at=origin+Dir(j*2.40001f)*(3f+15f*Repeat(j*.431f,1));
                    V mote=at+X*(v*3.42f+.63f*Sin(v*5+j))+Y*(v*5.38f)+Z*(Sin(j*37+v*4)*.84f);
                    float m=(.27f+.67f*Repeat(j*.87f,1))*Sin(v*PI);
                    Color spark=j%4==0?Cream:Ember;
                    glow.Beam(mote,mote+(X*.071f+Y*.11f)*m,.037f,A(spark,m),.39f);
                    if(j%3==0)glow.Disc(mote,.18f,A(spark,.21f*m));
                }
            }
            if(!finale){
                for(int i=0;i<Isles.Length;i++){
                    var s=Isles[i];V p=s.p;
                    if(Abs(eye.x-p.x)>view||Abs(eye.z-p.z)>view)continue;
                    bool cleared=(owner.wild.done&(1u<<i))!=0;
                    bool watch=owner.wild.guard==i&&phase<4&&radius<799;
                    if(cleared&&!watch)continue;
                    if(!watch&&(s.type=="camp"||s.type=="elite"||s.type=="beast"||s.type=="spawn"))continue;
                    Color tint=watch?Rune:Hue(s);
                    p+=Y*.031f;
                    float v=Cos(t*2+i)*.12f+.73f;
                    glow.Disc(p,2.22f,A(tint,.19f*v),true);
                    glow.Halo(p,1.23f,.049f,A(tint,.54f*v));
                    for(int j=0;j<8;j++){
                        V d=Dir(j*PI/4+t*.27f);
                        float lift=Repeat(t*.56f+j*.491f,1);
                        V q=p+d*1.18f+Y*lift*1.47f;
                        glow.Beam(q,q+Y*.32f,.039f,A(tint,1-lift),0);
                    }
                    if(watch){
                        glow.Fire(p-Y*2,p+Y*12,1.47f,A(tint,.29f));
                        glow.Beam(p,p+Y*10,.067f,A(tint,.48f),.01f);
                    }
                }
            }
            if(active>0&&Abs(Dist(eye,center)-radius)<view+8){
                Color rim=Ink(0x8198fa);
                int n=Clamp(CeilToInt(radius*3.42f),96,2400);
                // Only visit the arc intersecting the camera's enclosing disc.
                // Preserve absolute segment ids so the moving flame noise is stable.
                V offset=eye-center;
                float d=offset.magnitude,visible=view+5;
                int start=0,segments=n;
                if(d>.001f&&d+radius>visible){
                    float cosine=(radius*radius+d*d-visible*visible)/(2*radius*d);
                    float half=Acos(Clamp(cosine,-1,1));
                    float heading=Atan2(offset.x,offset.z);
                    float step=2*PI/n;
                    start=(FloorToInt((heading-half)/step)-1+2*n)%n;
                    segments=Min(n,CeilToInt(2*half/step)+4);
                }
                for(int k=0;k<segments;k++){
                    int i=(start+k)%n;
                    float a=i*2*PI/n;
                    V p=center+Dir(a)*radius+Y*.082f;
                    if((eye-p).sqrMagnitude>(view+5)*(view+5))continue;
                    V q=center+Dir((i+1)*2*PI/n)*radius+Y*.082f;
                    float v=.42f+.33f*Sin(i*.41f+t*1.69f)+.22f*Cos(i*3.48f+t*3.09f);
                    glow.Beam(p,q,.13f,A(rim,.8f));
                    if(i%2==0)glow.Fire(p-Y*1.01f,p+Y*(1.8f+v*3.96f),.79f,A(rim,.34f),.23f);
                    float drift=Repeat(t*.51f+i*.21f,1);
                    V tail=p+Y*drift*2.8f;
                    glow.Beam(tail,tail+Y*.74f,.038f,A(rim,.49f*(1-drift)),.08f);
                }
            }
            // World-anchored motes use repeated domains, so the air does not slide with the camera.
            bool ash=eye.x>100||finale;
            for(int i=0;i<132;i++){
                float x=Repeat(43.7f*Sin(14*i)+t*.54f-eye.x+32,64)-32;
                float z=Repeat(i*11.809f+t*.26f-eye.z+24,48)-24;
                float y=Repeat(i*.291f+(ash?1:-1)*t*.82f,5.4f);
                float alpha=(1-Cos(y*1.16355f))*.19f;
                V a=eye+new V(x,y,z);
                glow.Beam(a,a+X*.037f+Y*(ash?.131f:-.059f),.028f,A(ash?Ember:Blue,alpha));
            }
        }
    }
}
