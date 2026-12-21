using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    const float RingSafe=135,RingReach=430,ArrowSpeed=278,ArrowTime=2.5f;
    [SerializeField,Range(.25f,1f),Tooltip("预警与剑浪或焚影相交时，保留的友方光效不透明度。")]
    private float warningOpacity=.65f;
    static bool RingHurts(float distance)=>distance>RingSafe&&distance<RingReach;
    V RayAxis(Enemy e,int i)=>Dir(Angle(e.dir)+i*(2*PI/Rays(e)));
    float ClearRay(V from,V direction){
        float low=0,high=ArrowSpeed*ArrowTime;
        if(Visible(from,from+direction*high))return high;
        // Visibility visits every crossed cell, including corner contacts.
        for(int n=0;n<12;n++){
            float midRange=(low+high)*.5f;
            if(Visible(from,from+direction*midRange))low=midRange;else high=midRange;
        }
        return low;
    }
    struct ArrowLane {
        public V start,axis;
        public float range,fill;
        public bool fan;
    }
    readonly System.Collections.Generic.List<ArrowLane> _lanes=new System.Collections.Generic.List<ArrowLane>(24);
    Enemy _ringWarning;
    void PrepareWarnings(){
        _lanes.Clear();_ringWarning=null;
        foreach(var e in mobs){
            if(e.wind<=0||e.hp<=0)continue;
            if(e.move==4)_ringWarning=e;
            if(e.move!=1)continue;
            for(int i=0;i<Rays(e);i++){
                V dir=RayAxis(e,i);
                _lanes.Add(new ArrowLane{start=e.p,axis=dir,range=ClearRay(e.p,dir),fill=Clamp01(1-e.wind/e.total),fan=e.boss});
            }
        }
    }
    float FriendlyAlpha(V point,float radius){
        if(_ringWarning!=null){
            float distance=(ScreenPos(_ringWarning.p)-point).magnitude;
            if(distance<radius+RingReach&&distance+radius>RingSafe*Y)return warningOpacity;
        }
        foreach(var lane in _lanes){
            V a=ScreenPos(lane.start),b=ScreenPos(lane.start+lane.axis*lane.range);
            if(Segment(point,a,b,out _)<radius+6)return warningOpacity;
        }
        return 1;
    }
    static readonly Color WarningEdge=Hex(0x390d20),WarningCore=Hex(0xffe4a3);
    void WarningInk(V a,V b,float width,Color c){
        float px=1/Max(.72f,zoom);
        Line(a,b,(width+3)*px,WarningEdge);Line(a,b,width*px,c);
    }
    void DrawLane(ArrowLane lane){
        float len=lane.range;
        if(len<2)return;
        V At(float d)=>ScreenPos(lane.start+lane.axis*d);
        V prev=At(0);
        float width=lane.fan?2:3;
        Color c=Color.Lerp(Hex(0xff7767),WarningCore,lane.fill*lane.fill);
        // Subdivide to follow sloped terrain rather than projecting a flat decal through a wall.
        int parts=CeilToInt(len/52);
        for(int i=1;i<=parts;i++){
            V end=At(len*i/parts);
            WarningInk(prev,end,width,i<=parts*lane.fill?c:Hex(0xff7962));
            prev=end;
        }
        if(len<44)return;
        float arrow=len*Lerp(.68f,.96f,lane.fill);
        V tip=At(arrow),normal=Unit(tip-At(arrow-12),lane.axis);
        for(int j=-1;j<=1;j+=2)WarningInk(tip-normal*13+Turn(normal)*(8*j),tip,width,WarningCore);
    }
    void OuterBand(Enemy e,bool outline){
        float u=Clamp01(1-e.wind/e.total);
        const int edges=96;
        V inner=ScreenPos(e.p+V.right*RingSafe),outer=ScreenPos(e.p+V.right*RingReach);
        for(int i=1;i<=edges;i++){
            V dir=Dir(2*PI*i/edges);
            V a=ScreenPos(e.p+dir*RingSafe),b=ScreenPos(e.p+dir*RingReach);
            if(outline){
                WarningInk(inner,a,3.5f,WarningCore);WarningInk(outer,b,2,Coral);
                if(i%4==0){
                    V tip=V.Lerp(a,b,.13f+.085f*(1-u)),axis=Unit(b-a,V.right);
                    for(int j=-1;j<=1;j+=2)WarningInk(tip+axis*12+Turn(axis)*(7*j),tip,2.4f,WarningCore);
                }
            }else{
                Quad(inner,a,b,outer,A(Red,.24f));
                Quad(V.Lerp(outer,inner,u),V.Lerp(b,a,u),b,outer,A(Red,.39f));
            }
            inner=a;outer=b;
        }
    }
    void WarningOverlay(){
        if(_ringWarning!=null)OuterBand(_ringWarning,true);
        foreach(var lane in _lanes)DrawLane(lane);
        if(onBridge)return;
        V p=HeroScreen;
        for(int i=0;i<2;i++){
            float a=i*PI+.36f;
            Arc(p,30,a,a+2.42f,6,A(Black,.86f),Y,18);
            Arc(p,28,a,a+2.42f,2.5f,inv>.1f?Mint:Ivory,Y,18);
        }
    }
}
