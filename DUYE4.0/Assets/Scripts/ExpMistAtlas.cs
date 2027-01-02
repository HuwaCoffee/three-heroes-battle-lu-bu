using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    static readonly Color MistIce=Ink(0x9bebfa),MistGold=Ink(0xffd283),MistRose=Ink(0xff9686);

    // Keep the roads and pins readable. Ink only the part already swallowed;
    // the forecast has a broken gold rim and never acquires the unsafe wash.
    void WBoundary(){
        if(wild.phase>=4||wild.radius<=0||wild.radius>=799||wild.daylight&&wild.mist.round==0)return;
        XY center=WLand(wild.fogCenter);
        float r=wild.radius*_wScale,hw=300*_wScale,hh=240*_wScale;
        float left=_wOrigin.x-hw,right=_wOrigin.x+hw,top=_wOrigin.y-hh,bottom=_wOrigin.y+hh;
        bool Inside(XY p)=>p.x>=left&&p.x<=right&&p.y>=top&&p.y<=bottom;
        Color wash=Ink(0x1a103c,.64f);
        void Paint(float x,float a,float t,float z,float b,float d){
            if(a>top||b>top)WFace(new XY(x,top),new XY(z,top),new XY(z,b),new XY(x,a),wash);
            if(t<bottom||d<bottom)WFace(new XY(x,t),new XY(z,d),new XY(z,bottom),new XY(x,bottom),wash);
        }
        WBegin();
        // Cosine spacing preserves the vertical tangents even in the last 18 m.
        float x0=left,a0=center.y,b0=center.y;
        int slices=Clamp(CeilToInt(r),64,400);
        for(int i=0;i<=slices;i++){
            float angle=PI*i/slices;
            float x=center.x-Cos(angle)*r;
            if(x<=left)continue;
            x=Min(x,right);
            float dx=x-center.x;
            float span=Sqrt(Max(0,r*r-dx*dx));
            float a=Max(top,center.y-span),b=Min(bottom,center.y+span);
            if(x0==left){
                float edge=left-center.x;
                float side=Sqrt(Max(0,r*r-edge*edge));
                a0=Max(top,center.y-side);b0=Min(bottom,center.y+side);
            }
            Paint(x0,a0,b0,x,a,b);
            x0=x;a0=a;b0=b;
            if(x>=right)break;
        }
        if(x0<right)WFace(new XY(x0,top),new XY(right,top),new XY(right,bottom),new XY(x0,bottom),wash);
        int n=Max(72,CeilToInt(PI*2*r/4));
        XY prev=center+XY.right*r;
        for(int i=1;i<=n;i++){
            XY q=center+WDir(2*PI*i/n)*r;
            if(Inside(prev)&&Inside(q)){
                XY outward=((q+prev)*.5f-center).normalized;
                WEdge(prev,q,7,A(wBlack,.57f));
                WEdge(prev,q,3.1f,MistIce);
                if(Inside(prev+outward*11)&&Inside(q+outward*11)){
                    WVertex(prev+outward*1.4f,A(MistIce,.44f));WVertex(q+outward*1.4f,A(MistIce,.44f));
                    WVertex(q+outward*11,A(wLilac,0));WVertex(prev+outward*11,A(wLilac,0));
                }
            }
            prev=q;
        }
        if(wild.daylight){
            var f=wild.mist;
            XY at=WLand(f.goal);
            float next=f.goalRadius*_wScale;
            int marks=Max(12,RoundToInt(PI*next/36)*4);
            float step=2*PI/marks;
            for(int i=0;i<marks;i++){
                float alpha=step*i;
                XY middle=at+WDir(alpha)*next;
                if(!Inside(middle))continue;
                float visibility=Clamp01((r-(middle-center).magnitude-1)/5);
                if(visibility<=0)continue;
                XY a=at+WDir(alpha-step*.31f)*next,b=at+WDir(alpha+step*.31f)*next;
                if(!Inside(a)||!Inside(b))continue;
                WEdge(a,b,6,A(wBlack,.79f*visibility));
                WEdge(a,b,next<50?2.2f:2.8f,A(MistGold,visibility));
                if(f.round==3&&i%(marks/4)==0&&r-next>9){
                    // Keep the true 18 m contour legible under a party of three.
                    XY ray=WDir(alpha),side=new XY(ray.y,-ray.x);
                    XY tip=middle+ray*3;
                    WEdge(tip+ray*7+side*5,tip,3,MistGold);
                    WEdge(tip+ray*7-side*5,tip,3,MistGold);
                }
                if(i%(marks/4)==0&&next>64){
                    WStar(middle,6,6,wBlack);WStar(middle,4.4f,4.4f,A(MistGold,visibility));
                }
            }
        }
        GL.End();
    }
    void MistMapHeader(float x,float y,float span){
        var f=wild.mist;
        Color c=f.moving?MistIce:MistGold;
        bool last=f.round==3&&f.moving;
        string top=last?"夜雾收拢":"距入夜  "+WTime(wild.left);
        WOneLine(wDays[wild.phase]+"    ·    "+top,x,y+1,span,32,19,wSilver);
        string timing=last?WTime(f.travel)+" 后入夜":f.moving?"收拢中   "+WTime(f.travel):WTime(f.wait)+" 后收拢";
        WOneLine(MistNames[f.round]+"   "+timing,x,y+31,span,48,26,c,0,true);
        float mid=x+span*.5f;
        WBegin();
        for(int i=1;i<=3;i++){
            XY at=new XY(mid+(i-2)*82,y+90);
            Color tone=i==f.round?c:i<f.round?wEdge:wSlate;
            WEdge(at-XY.right*34,at+XY.right*34,1.7f,tone);
            WStar(at,9,7,wBlack);
            WStar(at,6,5,tone);
            if(i==f.round)WStar(at,2.8f,2.4f,wBlack);
        }
        GL.End();
    }
    void MistMapFoot(float x,float y,V focusPoint,string label){
        var f=wild.mist;
        bool unsafeNow=wild.inFog(h.p);
        RuneLine(x+10,y+804,1416,RelicBrass);
        float a=y+826;
        WBegin();
        WArc(new XY(x+45,a),10,2.7f,MistIce,0,2*PI,28);
        for(int i=0;i<8;i++)WArc(new XY(x+197,a),10,2.6f,MistGold,i*PI/4,.5f,4);
        WEdge(new XY(x+332,a-10),new XY(x+332,a+10),1.4f,RelicLine);
        GL.End();
        WOneLine("当前雾界",x+66,y+806,112,40,18,MistIce,1);
        WOneLine(f.round==3?"守夜圈":"下一圈",x+218,y+806,108,40,18,MistGold,1);
        float limit=f.arrival(focusPoint,wild.radius);
        string hint=limit<=0?"已入雾":float.IsPositiveInfinity(limit)?"本轮安全":WTime(limit)+" 后入雾";
        Color tint=limit<=20?MistRose:float.IsPositiveInfinity(limit)?wGlow:MistGold;
        WOneLine(label+"   ·   "+hint,x+355,y+806,462,40,19,tint,1,true);
        WGlassBar(x+842,a-3,108,6,h.hp/Max(1,h.max),unsafeNow?wBlood:wGlow);
        WOneLine(CeilToInt(Max(0,h.hp))+" / "+CeilToInt(h.max),x+961,y+806,121,40,17,unsafeNow?MistRose:wSilver,1);
        WOneLine(unsafeNow?"雾中   ·   WASD  撤离":"实时   ·   WASD  移动",x+1086,y+806,310,40,18,unsafeNow?MistRose:wSilver,2,true);
    }

    bool FogUrgent=>wild.daylight&&wild.mist.round>0&&wild.mist.arrival(h.p,wild.radius)<=24;
    bool FogTimeFor(V pos,float work=20){
        return wild.mist.arrival(pos,wild.radius)>Dist(h.p,pos)/5.5f+work+10;
    }
    void MistObjective(){
        var f=wild.mist;
        float limit=f.arrival(h.p,wild.radius);
        string msg;
        Color c;
        if(limit<=24){
            msg=limit<=0?"夜雾侵蚀":"此处 "+WTime(limit)+" 后入雾";
            msg+="    ·    "+(f.round==3?"赶往"+Isles[wild.guard].name:"向圈内撤离");
            c=limit<=10?MistRose:MistGold;
        }else{
            string target=f.round<3&&TrackingConvoy?"截获军饷":
                WGuard?"守夜  "+Isles[wild.guard].name:"登塔查明守夜点";
            string stage=f.round==3&&f.moving?"收拢中":f.moving?"收拢中  "+WTime(f.travel):WTime(f.wait)+" 后收拢";
            msg=MistNames[f.round]+"  "+stage+"    ·    "+target;
            c=f.moving?MistIce:f.wait<=10?MistGold:wSilver;
        }
        WOneLine(msg,cx-267,47,534,36,19,c,0,true);
    }
    void MistEscapeTag(){
        var f=wild.mist;
        V safe=f.round==3?f.goal:f.goal+(h.p-f.goal).normalized*(f.goalRadius-6);
        WTag(safe,f.round==3?"守夜点":"下一圈",MistGold,false,Aim41(h.p,safe));
    }
}
