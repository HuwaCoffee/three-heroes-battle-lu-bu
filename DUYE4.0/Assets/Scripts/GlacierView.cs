using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Only the render rig leaves the ground. The server continues to simulate the same circle.
    const float ShelfHeight=1.36f;
    const float BreakTime=.52f;
    static float ShelfRise(float age)=>SmoothStep(0,1,(age-.046f)/.36f);
    static float ArcherLift(float age){
        float flight=Clamp01(age/.56f);
        return ShelfHeight*ShelfRise(age)+.87f*4*flight*(1-flight);
    }
    IceShelf _shelf;
    float _lift;
    sealed class IceShelf
    {
        readonly GameObject _object;
        readonly Mesh _mesh;
        readonly Material _material;
        public float height,age,end=-1;
        static readonly int AgeId=Shader.PropertyToID("_IceTime");
        static readonly int BreakId=Shader.PropertyToID("_Thaw");

        public IceShelf(){
            _object=new GameObject("Glacier",typeof(MeshFilter),typeof(MeshRenderer));
            _mesh=MakeShelf();
            _object.GetComponent<MeshFilter>().sharedMesh=_mesh;
            _material=new Material(Resources.Load<Shader>("Glacier"));
            var renderer=_object.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=_material;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
        }
        public void Dispose(){
            _object.SetActive(false);
            Destroy(_object);Destroy(_mesh);Destroy(_material);
        }
        public void Show(V center,float radius,float time,float thaw){
            age=time;
            float size=(.28f+.72f*SmoothStep(0,1,time/.34f))*(1-SmoothStep(0,1,thaw));
            height=ShelfHeight*ShelfRise(time)*(1-SmoothStep(0,1,thaw*1.45f));
            _object.transform.position=center;
            _object.transform.localScale=new V(size*radius/3,Max(.001f,height),size*radius/3);
            _object.SetActive(height>.015f);
            _material.SetFloat(AgeId,age);
            _material.SetFloat(BreakId,thaw);
        }

        // Build actual three-dimensional strata with separate face normals.
        // UV.x identifies the lake, broken edge or crystal. UV.y varies each cut.
        static Mesh MakeShelf(){
            var points=new List<V>(4800);
            var data=new List<Vector2>(4800);
            var triangles=new List<int>(4800);
            var random=new System.Random(419);
            float Pick(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
            void Tri(V a,V b,V c,float part,float shade){
                int n=points.Count;
                points.Add(a);points.Add(b);points.Add(c);
                var uv=new Vector2(part,shade);
                data.Add(uv);data.Add(uv);data.Add(uv);
                triangles.Add(n);triangles.Add(n+1);triangles.Add(n+2);
            }
            void Face(V a,V b,V c,V d,float part){
                float shade=Pick(.08f,.88f);
                Tri(a,b,c,part,shade);Tri(c,d,a,part,shade+Pick(-.09f,.09f));
            }
            const int count=44;
            var lip=new V[count];var breakLine=new V[count];var foot=new V[count];
            for(int i=0;i<count;i++){
                float angle=2*PI*i/count;
                lip[i]=Dir(angle)*Pick(2.87f,3.05f)+Y;
                breakLine[i]=Dir(angle+Pick(-.05f,.05f))*Pick(2.93f,3.20f)+Y*Pick(.39f,.83f);
                foot[i]=Dir(angle+Pick(-.04f,.04f))*Pick(2.66f,3.15f)-Y*.06f;
            }
            for(int i=0;i<count;i++){
                int j=(i+1)%count;
                Tri(Y,lip[i],lip[j],0,.5f);
                Face(lip[i],breakLine[i],breakLine[j],lip[j],1);
                Face(breakLine[i],foot[i],foot[j],breakLine[j],1);
            }
            // Asymmetric clusters lean away from the deck. Keep the front low for aiming.
            void Crystal(float angle,float radius,float width,float tall,float tilt){
                V outwards=Dir(angle),side=V.Cross(Y,outwards);
                V basePoint=outwards*radius+Y*Pick(.18f,.57f);
                V axis=Y*tall+outwards*tilt+side*Pick(-.22f,.22f);
                V peak=basePoint+axis+side*width*.43f;
                float ridge=Pick(.66f,.83f);
                V Vertex(int n)=>Dir(angle+n*PI/3)*width;
                for(int k=0;k<6;k++){
                    V a=Vertex(k),b=Vertex(k+1);
                    V p=basePoint+axis*ridge+a*.82f,q=basePoint+axis*ridge+b*.82f;
                    Face(basePoint+a,basePoint+b,q,p,2);
                    Tri(p,q,peak,2,Pick(.69f,1));
                }
            }
            for(int i=0;i<24;i++){
                float a=(i+Pick(-.33f,.33f))*PI/12;
                float back=SmoothStep(0,1,(Cos(a-.24f)+.76f)/1.34f);
                float tall=Pick(.39f,.69f)+back*Pick(.45f,1.28f);
                Crystal(a,Pick(2.58f,2.83f),Pick(.19f,.36f),tall,Pick(.42f,.8f));
                Crystal(a+.094f,Pick(2.71f,2.99f),Pick(.08f,.18f),tall*.72f,.39f);
                if(i%3==0)Crystal(a-.09f,2.73f,.15f,tall*.52f,.54f);
            }
            var mesh=new Mesh{name="Glacier facets"};
            mesh.SetVertices(points);mesh.SetUVs(0,data);mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            return mesh;
        }
    }

    void ClearShelf(){
        _shelf?.Dispose();_shelf=null;_lift=0;
    }
    void UpdateShelf(){
        if(!high&&_shelf==null)return;
        if(h.hp<=0){ClearShelf();return;}
        _shelf??=new IceShelf();
        if(high)_shelf.end=-1;
        else if(_shelf.end<0)_shelf.end=timer;
        float thaw=high?0:Max(0,timer-_shelf.end)/BreakTime;
        if(thaw>=1){ClearShelf();return;}
        _shelf.Show(summit,ultimate.radius,highAge,thaw);
        DrawFrost(ultimate.radius,highAge,thaw);
    }
    float DeckAt(V point){
        if(_shelf==null)return 0;
        return _shelf.height*SmoothStep(1,0,(Dist(point,summit)-ultimate.radius)/.45f);
    }
    void PlaceOnShelf(Ash world){
        float deck=DeckAt(h.p);
        if(world._inRoom)foreach(var friend in world._fighters)
            if(friend!=null&&friend!=this)deck=Max(deck,friend.DeckAt(h.p));
        float previous=_lift;
        _lift=high?Max(deck,ArcherLift(highAge)):deck;
        if(previous>0||_lift>0){
            // The same room snapshot can render more than once. Move the cached weapon
            // points only by the remaining displacement, just like the skinned model.
            V origin=h.p+Y*_lift,delta=origin-h.rig.root.position;
            h.rig.guard+=delta;h.rig.tip+=delta;
            h.rig.root.position=origin;
        }
        if(world._inRoom)glow.Halo(h.p+Y*(_lift+.07f),.84f,.051f,Accents[role]);
        if(deck>0)dark.Disc(h.p+Y*(deck+.03f),.81f,A(Ink(0x031226),.68f),true);
        else dark.Disc(h.p+Y*.025f,.79f,A(Color.black,.94f),true);
    }
    void RenderShelves(){
        if(!_inRoom){UpdateShelf();PlaceOnShelf(this);return;}
        foreach(var c in _fighters)if(c!=null)c.UpdateShelf();
        foreach(var c in _fighters)if(c!=null&&c.h.hp>0)c.PlaceOnShelf(this);
    }

    void DrawFrost(float r,float age,float thaw){
        float reveal=SmoothStep(0,1,age/.38f);
        float hold=reveal*(1-SmoothStep(0,1,thaw*1.8f));
        float burst=1-SmoothStep(0,1,Abs(age-.42f)/.45f+thaw);
        float t=age+thaw*BreakTime;
        V top=summit+Y*(_shelf.height+.043f);
        Color mist=Ink(0xb1e8fe),white=Ink(0xe4fdff);
        dark.Disc(summit+Y*.003f,r*1.45f,A(Ink(0x031121),.89f*hold),true);
        if(age<.75f&&thaw==0){
            float k=age/.75f;
            glow.Halo(summit+Y*.044f,r*(.18f+1.18f*(1-(1-k)*(1-k))),.12f*(1-k),A(frost,.86f*(1-k)),0,PI*2,72);
            glow.Disc(top+Y*.05f,2.36f,A(ice,.64f*burst));
        }
        if(hold>.001f){
            // The thin outer rim is the playable limit. The inner snowflake is a cast motif.
            glow.Halo(top,r,.033f,A(mist,.54f*hold),0,2*PI,96);
            float pulse=(.46f+.13f*Cos(t*3)+.24f*burst)*hold;
            for(int i=0;i<3;i++){
                float width=.035f+i*.063f;
                glow.Halo(top,r*.787f-width*.5f,width,A(ice,pulse*(i==0?.94f:.18f)),0,PI*2,96);
            }
            for(int i=0;i<6;i++){
                float a=i*PI/3+PI/12;
                V d=Dir(a),side=V.Cross(Y,d);
                V head=top+d*r*.743f,basePoint=top+d*r*.28f;
                glow.Beam(basePoint,head,.115f,A(white,.72f*pulse),.22f);
                for(int j=-1;j<=1;j+=2){
                    V elbow=top+d*r*.48f+side*j*r*.10f;
                    V branch=top+Dir(a+j*PI/6)*r*.54f;
                    glow.Beam(head,elbow,.048f,A(white,.93f*pulse),1.55f);
                    glow.Beam(elbow,branch,.062f,A(mist,.81f*pulse),1.75f);
                    glow.Beam(branch,basePoint,.1f,A(white,.88f*pulse),.38f);
                    glow.Beam(top+d*r*.52f,top+d*r*.69f+side*j*r*.177f,.087f,A(white,.86f*pulse),.1f);
                    glow.Quad(head,elbow,basePoint,head,A(white,.05f*pulse),A(mist,.27f*pulse));
                }
            }
            if(high&&Has("V01"))foreach(int side in sides){
                V p=top+X*(2*side);
                glow.Beam(p,p+Y*1.5f,.67f,frost,0);glow.Disc(p+Y,1.1f,A(ice,.4f));
                glow.Beam(p+Y-X*.6f,p+Y+X*.6f,.14f,frost);
            }
        }
        // Layered drifting fog, drifting snow and ballistic shards use no combat RNG.
        for(int i=0;i<36;i++){
            float a=i*2.39996f+t*.09f,q=Repeat(i*.618f+t*.36f,1);
            V d=Dir(a);
            V pos=summit+d*(r*(.93f+q*.28f))+Y*(.27f+q*.93f);
            float vapor=Sin(q*PI)*(.25f+.1f*Sin(i*19+t*3))*(hold+.7f*burst+Sin(thaw*PI));
            dark.Disc(pos,.64f+.56f*q,A(mist,vapor));
            glow.Disc(pos,.85f+q*.61f,A(mist,.21f*vapor));
            float f=Repeat(t*.68f+i*.319f,1);
            V mote=top+d*r*(.60f+.37f*Sin(i*29))+Y*f*1.75f;
            glow.Disc(mote,.088f,A(white,Sin(f*PI)*hold));
            if(thaw==0&&age>.8f)continue;
            float k=thaw>0?thaw:Clamp01((age-.08f)/.72f);
            float decay=Sin(k*PI);
            V chunk=summit+d*(r*(.70f+k*(.36f+.27f*Sin(i*12))))+Y*(.13f+(1-k)*.64f+decay*(.77f+.69f*Sin(i*39)));
            V stem=(Y*.29f+d*.22f)*decay;
            glow.Beam(chunk-stem,chunk,.094f*decay,A(white,.91f*decay),0);
            glow.Disc(chunk,.22f,A(ice,.52f*decay));
        }
    }
}
