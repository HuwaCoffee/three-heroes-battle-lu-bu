using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
using System.Collections.Generic;

// Logical coordinates increase to the east and south. Height is a separate coordinate.
public partial class Dusk
{
#pragma warning disable 0649
    [System.Serializable] class MarchPoint {
        public string id,name,kind;
        public int height;
        public int[] xy;
        public V Pos=>new V(xy[0],xy[1]);
    }
    [System.Serializable] class LinkData { public int[] via; public string start,end; }
    [System.Serializable] class MarchData { public MarchPoint[] points; public LinkData[] roads; }
#pragma warning restore 0649
    readonly Dictionary<string,MarchPoint> points=new Dictionary<string,MarchPoint>();
    readonly List<(V a,V b)> roads=new List<(V,V)>();
    MarchData province;
    const int Pitch=64,Side=601,Half=300;
    struct Tile {
        public float height,shore,paving,distance;
        public bool floor;
    }
    readonly Tile[] terrain=new Tile[Side*Side];
    static int Index(int x,int y)=>y*Side+x;
    static V Cell(int i)=>new V((i%Side-Half)*Pitch,(i/Side-Half)*Pitch);
    static int G(float x)=>Clamp(Half+RoundToInt(x/Pitch),1,Side-2);
    static int Id(V p)=>Index(G(p.x),G(p.y));
    static float Smooth(float x){x=Clamp01(x);return x*x*(3-2*x);}
    static float Segment(V p,V a,V b,out float k){
        V v=b-a;k=Clamp01(V.Dot(p-a,v)/Max(1,v.sqrMagnitude));
        return (p-(a+v*k)).magnitude;
    }
    V NightPoint(int d)=>points[d==1?"N1":"N2"].Pos;
    static readonly V Ford=new V(-9710,11720);
    readonly V[] spansAt={Ford,V.zero,V.zero};
    readonly string[] crossingNames={"白盐渡","悬钟黑垒","灰桥市集"};
    bool onBridge;
    int spanIndex;
    V SpanCenter=>spansAt[spanIndex];
    static float Ramp(V p,V center)=>Smooth((1600-Abs(p.x-center.x))/980);
    float Deck(V p,V center)=>Lerp(Surface(p),Surface(center)+215,Ramp(p,center));
    bool BesideSpan(V p){
        foreach(V center in spansAt)if(Abs(p.y-center.y)<339&&Abs(p.x-center.x)<1580)return true;
        return false;
    }
    bool Final=>day==3;
    void InitProvince(){
        province=JsonUtility.FromJson<MarchData>(Resources.Load<TextAsset>("March").text);
        foreach(var m in province.points)points.Add(m.id,m);
        spansAt[1]=points["L2"].Pos+new V(-2180,-600);
        spansAt[2]=points["L5"].Pos+new V(0,1100);
        for(int i=0;i<terrain.Length;i++){
            terrain[i].distance=1e6f;terrain[i].shore=2500;
        }
        foreach(var r in province.roads){
            var a=points[r.start];var b=points[r.end];V via=new V(r.via[0],r.via[1]);
            float f=(a.Pos-via).magnitude/((a.Pos-via).magnitude+(b.Pos-via).magnitude);
            float h=Lerp(a.height,b.height,f);
            LayRoad(a.Pos,via,a.height,h,1);LayRoad(via,b.Pos,h,b.height,1);
        }
        foreach(var m in province.points){
            bool big=m.id.StartsWith("L"),arena=m.id.StartsWith("N");
            float width=big?1930:arena?1900:m.id=="P"?1350:1100;
            float depth=big?1390:arena?1410:820;
            for(int y=G(m.Pos.y-depth-500);y<=G(m.Pos.y+depth+500);y++)
            for(int x=G(m.Pos.x-width-500);x<=G(m.Pos.x+width+500);x++){
                int i=Index(x,y);V v=Cell(i)-m.Pos;
                float t=new V(v.x/width,v.y/depth).magnitude;
                ref var c=ref terrain[i];
                c.shore=Min(c.shore,(t-1)*depth-225);
                float w=1-Smooth((t-.74f)/.57f);
                if(c.distance>1500)c.height=m.height;
                float h=m.height;
                if(big) h+= (1-Smooth((v.y+550)/1110))*154-77;
                if(arena&&m.id=="N2")h+=120*Smooth((-v.y-60)/890);
                c.height=Lerp(c.height,h,w);
                c.paving=Max(c.paving,(big||arena?.94f:m.id=="P"?.02f:.48f)*(1-Smooth((t-.45f)/.56f)));
            }
        }
        // The dry stepping stones cross below the aqueduct. The two banks carry the upper road.
        LayRoad(Ford+V.left*1760,Ford+V.right*1760,0,0,0);
        for(int i=0;i<terrain.Length;i++){
            ref var c=ref terrain[i];V p=Cell(i);V v=p-Ford;
            c.shore+=(PerlinNoise(p.x/640+60,p.y/640+60)-.5f)*377;
            c.shore=Max(c.shore,p.magnitude-Radius+70);
            if(Abs(v.x)<1550&&Abs(v.y)<370){ c.height=0;c.shore=Min(-210,c.shore); }
            for(int k=1;k<spansAt.Length;k++){
                V local=p-spansAt[k];
                if(Abs(local.x)>1910||Abs(local.y)>640)continue;
                float border=Max(Abs(local.x)-1800,Abs(local.y)-380);
                c.shore=Min(c.shore,border-68);
                float ground=k==1?440:0;
                c.height=Lerp(c.height,ground,1-Smooth((border+185)/440));
                c.paving=Max(c.paving,1-Smooth((Abs(local.y)-90)/170));
            }
            c.floor=c.shore<-65;
            c.height+=18*(PerlinNoise(p.x/800+70,p.y/800+70)-.5f);
            if(c.shore>0)c.height=Lerp(c.height,-65,Smooth(c.shore/420));
        }
        for(int pass=0;pass<4;pass++){
            for(int i=Side+1;i<terrain.Length-Side-1;i++){
                ref var c=ref terrain[i];if(!c.floor)continue;
                float h=0;int count=0;
                foreach(int delta in cardinal)if(terrain[i+delta].floor){h+=terrain[i+delta].height;count++;}
                c.height=(h+c.height*3)/(count+3);
            }
        }
        BuildPlaces();PrepareGrid();BakeLand();
    }
    static readonly int[] cardinal={-1,1,-Side,Side};
    void LayRoad(V a,V b,float first,float last,int show){
        if(show>0)roads.Add((a,b));
        const float band=2170;
        for(int y=G(Min(a.y,b.y)-band);y<=G(Max(a.y,b.y)+band);y++)
        for(int x=G(Min(a.x,b.x)-band);x<=G(Max(a.x,b.x)+band);x++){
            int i=Index(x,y);V p=Cell(i);
            float d=Segment(p,a,b,out var k);
            ref var c=ref terrain[i];
            float spread=635+PerlinNoise(50+p.x/2120,50+p.y/2120)*1130;
            c.shore=Min(c.shore,d-spread);
            if(d<c.distance){c.distance=d;c.height=Lerp(first,last,k);}
            c.paving=Max(c.paving,1-Smooth((d-170)/210));
        }
    }
    float Surface(V p){
        if(Final)return 120*Smooth((-p.y+230)/1250);
        float x=Clamp(p.x/Pitch+Half,0,Side-1.01f),y=Clamp(p.y/Pitch+Half,0,Side-1.01f);
        int i=Index((int)x,(int)y);x-=(int)x;y-=(int)y;
        return Lerp(Lerp(terrain[i].height,terrain[i+1].height,x),Lerp(terrain[i+Side].height,terrain[i+Side+1].height,x),y);
    }
    float Foot(V p,bool top)=>top?Deck(p,SpanCenter):Surface(p);
    float cameraHeight,zoom=1;
    bool painting;
    V GroundPoint(V p,bool top=false){
        V q=Proj(p-cam);q.y+=cameraHeight-Foot(p,top);
        return mid+(q+shakeVec)*(painting?1:zoom);
    }
    V HeroScreen=>GroundPoint(hero,onBridge);
    V CursorVector(V delta){
        delta/=zoom;
        V hit=hero+new V(delta.x,delta.y/Y);
        for(int i=0;i<4;i++)hit.y=hero.y+(delta.y+Foot(hit,onBridge)-Foot(hero,onBridge))/Y;
        return hit-hero;
    }
    // Pull back at the aqueduct and during the approach to the upper court.
    void ViewTarget(V mv,out V goal,out float scale){
        goal=hero+mv*96+V.down*39;
        scale=1.031f;
        if(_training){
            scale=1.086f;
            goal=hero+V.ClampMagnitude(new V(_solo?-105:90,42)-hero,380)*.72f;
            return;
        }
        if(night){
            scale=.835f;
            if(mobs.Count!=0)goal=hero+V.ClampMagnitude((mobs[0].p-hero)*.39f,356);
            return;
        }
        float crossing=1-Smooth(((hero-Ford).magnitude-578)/830);
        if(crossing>0){
            scale=Lerp(scale,.784f,crossing);
            if(!onBridge)goal+=V.down*(190*crossing);
        }
        if(InsideKeep()){
            scale=.79f;
            V tower=points["L2"].Pos;
            float view=1-Smooth(((hero-tower-new V(0,-660)).magnitude-742)/523);
            scale=Lerp(scale,.685f,view);
            goal+=new V(0,-308*view);
        }
    }
    void SnapCamera(){
        cameraLead=V.zero;ViewTarget(V.zero,out cam,out zoom);cameraHeight=Foot(hero,onBridge);
    }
    void ScrollCamera(float dt,V mv){
        cameraLead=V.Lerp(cameraLead,mv,1-Exp(-4.8f*dt));
        ViewTarget(cameraLead,out var goal,out var scale);
        var rate=1-Exp(-6*dt);
        cam=V.Lerp(cam,goal,rate);cameraHeight=Lerp(cameraHeight,Foot(hero,onBridge),rate);
        zoom=Lerp(zoom,scale,1-Exp(-2.2f*dt));
    }
    bool InsideKeep(){
        foreach(var s in sites)if(s.type==Keep&&(s.p-hero).sqrMagnitude<1950*1950)return true;
        return false;
    }
}
