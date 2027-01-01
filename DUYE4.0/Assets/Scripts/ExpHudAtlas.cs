using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // The same peninsula, roads and south coast as ExpeditionScenery.
    static readonly XY[] wRiver={
        new(312,0),new(305,23),new(312,49),new(320,68),new(320,90),new(312,104),new(287,119),
        new(269,130),new(263,152),new(266,178),new(256,212),new(256,232),new(269,269),new(268,290),
        new(260,314),new(250,332),new(254,365),new(260,392),new(254,427)
    };
    static readonly XY[] wCreek={
        new(256,212),new(216,184),new(177,169),new(146,166),new(119,173),new(85,175),new(59,168),new(30,151),new(0,148)
    };
    XY _wOrigin;
    float _wScale;
    XY WLand(V p)=>_wOrigin+new XY(p.x,-p.z)*_wScale;
    V WWorld(XY p)=>new V(p.x-_wOrigin.x,0,_wOrigin.y-p.y)/_wScale;
    V WGround(XY p)
    {
        V v=WWorld(p);
        v.x=Clamp(v.x,-295,295);
        v.z=Clamp(v.z,Wildland.Coast(v.x)+1.1f,235);
        return v;
    }
    static Color WSiteTint(string sort)=>sort switch {
        "camp"=>wSilver,"elite"=>Ink(0xf5aa89),"fort" or "altar" or "beast"=>Ink(0xfc8991),
        "shrine"=>wLilac,"forge"=>wWarm,"tower"=>Ink(0x8acafb),"church" or "bell"=>wGlow,_=>wWhite
    };
    // Each symbol has a distinct silhouette even if the map has been desaturated.
    static void WSiteIcon(XY p,string kind,float size,Color c)
    {
        XY P(float a,float b)=>p+new XY(a,b)*size;
        void L(float x,float y,float a,float b,float t=.23f)=>WEdge(P(x,y),P(a,b),t*size,c);
        switch(kind){
            case "camp":
                L(-1,.77f,.32f,-1);L(1,.77f,-.32f,-1);L(-1,.69f,1,.69f);L(0,.03f,0,.71f);break;
            case "tower":
                L(-.64f,.89f,-.37f,-.23f);L(.64f,.89f,.37f,-.23f);L(-.68f,-.19f,.68f,-.19f);
                L(-.91f,-.72f,.91f,-.72f);L(0,-1.12f,0,-.71f);WStar(P(0,.28f),size*.18f,size*.29f,c);break;
            case "church":
                L(0,-1,0,1,.38f);L(-.79f,-.32f,.79f,-.32f,.36f);break;
            case "shrine":
                WStar(p,size*.76f,size*1.04f,c);WStar(p,size*.41f,size*.65f,wPanel);
                WStar(p,size*.14f,size*.26f,c);break;
            case "forge":
                L(-.72f,.84f,.33f,-.43f,.35f);L(-.28f,-.94f,.94f,.06f,.55f);break;
            case "elite":
                L(-.91f,.91f,.88f,-.88f);L(.91f,.91f,-.88f,-.88f);L(-1,.21f,-.21f,1);L(1,.21f,.21f,1);break;
            case "fort":
                L(-.77f,.85f,-.77f,-.89f,.35f);L(.77f,.85f,.77f,-.89f,.35f);
                L(-.77f,-.31f,.77f,-.31f);L(0,-.34f,0,-1.02f,.36f);L(-.77f,.68f,.77f,.68f);break;
            case "beast":
                L(-1,-.99f,-.81f,-.12f);L(1,-.99f,.81f,-.12f);
                L(-.81f,-.12f,0,.97f,.34f);L(.81f,-.12f,0,.97f,.34f);WStar(P(0,-.17f),size*.43f,size*.64f,c);break;
            case "altar":
                L(-.9f,.9f,.9f,.9f);L(-.85f,-.04f,0,.86f);L(.85f,-.04f,0,.86f);
                WStar(P(0,-.41f),size*.41f,size*.69f,c);break;
            case "bell":
                WArc(P(0,-.16f),size*.67f,size*.24f,c,PI,PI,13);
                L(-.57f,-.2f,-.84f,.48f);L(.57f,-.2f,.84f,.48f);L(-1,.46f,1,.46f);L(0,.55f,0,.97f,.43f);break;
            default:
                L(0,-1,0,.86f);L(-.82f,.1f,-.48f,.75f);L(.82f,.1f,.48f,.75f);
                L(-.51f,.75f,.51f,.75f);L(-.58f,-.4f,.58f,-.4f);break;
        }
    }
    void WTerrain()
    {
        float scale=_wScale;
        XY origin=_wOrigin-new XY(300,240)*scale;
        WBegin();
        // Long irregular strokes mark the shoals. The coastline itself is exact.
        for(int k=-300;k<300;k+=10){
            XY a=WLand(new V(k,0,Wildland.Coast(k))),b=WLand(new V(k+10,0,Wildland.Coast(k+10)));
            XY topA=new XY(a.x,origin.y),topB=new XY(b.x,origin.y);
            Color north=Color.Lerp(Ink(0x334659),Ink(0x48333d),SmoothStep(0,1,(k+68)/188f));
            Color south=Color.Lerp(Ink(0x183137),Ink(0x35333c),SmoothStep(0,1,(k-16)/158f));
            WVertex(topA,north);WVertex(topB,north);WVertex(b,south);WVertex(a,south);
            WEdge(a,b,1.6f,wEdge);
            for(int j=1;j<=4;j++){
                XY offset=XY.up*(3.7f*j*j*.77f);
                if(Max(a.y,b.y)+offset.y<origin.y+477*scale)WEdge(a+offset,b+offset,1,A(wSoft,.4f/j));
            }
        }
        // Small, deterministic contour motifs, independent of loot RNG.
        for(int i=0;i<475;i++){
            float x=Repeat(i*37.22f+31*Sin(1.62f*i),574)-287;
            float z=Repeat(i*60.61f+13*Sin(.75f*i),440)-215;
            XY p=WLand(new V(x,0,z));
            float s=2+2.8f*(1+Sin(i*2.33f));
            if(z<Wildland.Coast(x)-9){
                WEdge(p-XY.right*s,p+XY.right*s,.9f,A(wEdge,.39f));
            }else if(z>Wildland.Coast(x)+10){
                if(x>-35||z>77){
                    WFace(p+new XY(-s,s*.43f),p+new XY(0,-s),p+new XY(1,2),p+new XY(1,2),A(wSilver,.095f));
                    WEdge(p-XY.up*s,p+new XY(s,.43f*s),1.3f,A(wBlack,.34f));
                    WEdge(p-XY.up*s,p+new XY(-s,.43f*s),1.2f,A(wSilver,.22f));
                }else{
                    WEdge(p+XY.up*s*.45f,p-XY.up*s,s,A(wBlack,.29f),0);
                    WEdge(p,p+XY.up*s,1.2f,A(wBlack,.29f));
                }
            }
        }
        void Stream(XY[] line,float r)
        {
            for(int j=1;j<line.Length;j++){
                XY a=origin+scale*line[j-1],b=origin+scale*line[j];
                WEdge(a,b,r*scale,Ink(0x102b3b));
                WEdge(a,b,r*scale*.38f,Ink(0x1c4054));
                WEdge(a,b,1,A(wSoft,.28f));
            }
        }
        Stream(wRiver,10);Stream(wCreek,6);
        for(int k=1;k<10;k++){
            XY a=origin+XY.right*(60*k*scale);
            WEdge(a,a+XY.up*(480*scale),1,A(wSoft,.12f));
        }
        for(int k=1;k<8;k++){
            XY a=origin+XY.up*(60*k*scale);
            WEdge(a,a+XY.right*(600*scale),1,A(wSoft,.12f));
        }
        GL.End();
    }
    // Pin navigation and map preview use separate cursors. Hovering over a different
    // building never changes the next turn of the player's confirmed route.
    sealed class WTrail
    {
        public readonly int[] hop=new int[32];
        public readonly float[] cost=new float[32];
        public int goal=-1,from=-1,next=-1,road=-1;
        public float progress;
        public V point,aim,rejoin;
    }
    readonly WTrail _wPinned=new(),_wPreview=new();
    static V WCurve(int i,float t)
    {
        var (a,b,bend)=WildRoads[i];
        V start=Isles[a].p,end=Isles[b].p;
        if(Wildland.Route41(start,end,t,out V path))return path;
        float offset=bend*Sin(t*PI)*(.8f+.32f*Sin(t*6.28f+.7f));
        return V.Lerp(start,end,t)+V.Cross(Y,(end-start).normalized)*offset;
    }
    static V WAlong(WTrail plan,float t)=>WCurve(plan.road,WildRoads[plan.road].a==plan.from?t:1-t);
    static void WHop(WTrail p,int from,int next)
    {
        p.from=from;p.next=next;p.progress=0;p.road=-1;
        if(from<0||next<0)return;
        for(int i=0;i<WildRoads.Length;i++){
            var edge=WildRoads[i];
            if(edge.a==from&&edge.b==next||edge.b==from&&edge.a==next){p.road=i;return;}
        }
    }
    // Run Dijkstra once from the destination so a detour can rejoin at any junction.
    static void WPlan(WTrail p,V point)
    {
        p.goal=WNearestSite(point,1000);
        p.point=point;
        uint settled=0;
        for(int i=0;i<Isles.Length;i++){p.cost[i]=float.MaxValue;p.hop[i]=-1;}
        p.cost[p.goal]=0;
        for(int j=0;j<Isles.Length;j++){
            int u=-1;
            for(int i=0;i<Isles.Length;i++)if(!WBit(settled,i)&&(u<0||p.cost[i]<p.cost[u]))u=i;
            if(u<0)break;
            settled|=1u<<u;
            foreach(int next in Isles[u].links){
                float cost=p.cost[u]+Dist(Isles[u].p,Isles[next].p);
                if(cost>=p.cost[next])continue;
                p.cost[next]=cost;p.hop[next]=u;
            }
        }
    }
    // Start mid-road when applicable, instead of first walking back to the nearest site.
    static void WRejoin(WTrail p,V at)
    {
        p.rejoin=at;
        int nearest=WNearestSite(at,1000);
        WHop(p,-1,nearest);
        if(Dist(at,Isles[nearest].p)<10)return;
        float best=18*18;
        for(int i=0;i<WildRoads.Length;i++){
            var edge=WildRoads[i];
            V a=Isles[edge.a].p,b=Isles[edge.b].p;
            float t=Clamp01(V.Dot(at-a,b-a)/(b-a).sqrMagnitude);
            if(t<=.01f||t>=.99f)continue;
            V sample=WCurve(i,t);
            float gap=(at-sample).sqrMagnitude;
            if(gap>=best)continue;
            best=gap;
            bool forward=Dist(sample,b)+p.cost[edge.b]<=Dist(sample,a)+p.cost[edge.a];
            p.from=forward?edge.a:edge.b;p.next=forward?edge.b:edge.a;
            p.road=i;p.progress=forward?t:1-t;
        }
    }
    static void WFollow(WTrail plan,V point,V at)
    {
        if(plan.goal<0||(point-plan.point).sqrMagnitude>.01f){
            WPlan(plan,point);
            WRejoin(plan,at);
        }
        plan.aim=point;
        // For a free map pin, leave the road and head to its exact position for the last stretch.
        float distance=Dist(at,point);
        if(distance<22||distance<Dist(point,Isles[plan.goal].p)+7){
            WHop(plan,-1,-1);plan.aim=Aim41(at,point);
            return;
        }
        if(plan.next<0)WRejoin(plan,at);
        for(int turn=0;turn<3&&plan.next>=0;turn++){
            V end=Isles[plan.next].p;
            float gap=Dist(end,at);
            if(gap<=9.5f){
                int arrived=plan.next;
                WHop(plan,arrived,plan.hop[arrived]);
                continue;
            }
            if(plan.road<0){
                plan.aim=end;
                if(Dist(at,plan.rejoin)>24){WRejoin(plan,at);continue;}
                break;
            }
            V start=Isles[plan.from].p;
            if((plan.from==29||plan.next==29)&&Wildland.FollowLane41(start,end,at,out plan.progress,out plan.aim))break;
            float raw=V.Dot(at-start,end-start)/(end-start).sqrMagnitude;
            if(raw>=1&&gap<18){
                int arrived=plan.next;
                WHop(plan,arrived,plan.hop[arrived]);
                continue;
            }
            plan.progress=Clamp01(raw);
            float side=Dist(at,WAlong(plan,plan.progress));
            if(side>21){
                WRejoin(plan,at);
                continue;
            }
            float ahead=(15+side*.34f)/Dist(start,end);
            plan.aim=WAlong(plan,Clamp01(plan.progress+ahead));
            plan.aim=Aim41(at,plan.aim);
            break;
        }
    }
    void WRoads(WTrail plan)
    {
        WBegin();
        for(int i=0;i<WildRoads.Length;i++){
            XY last=WLand(Isles[WildRoads[i].a].p);
            for(int j=1;j<=14;j++){
                XY v=WLand(WCurve(i,j/14f));
                WEdge(last,v,4,A(wBlack,.53f));
                WEdge(last,v,1.65f,A(wSoft,.67f));
                last=v;
            }
        }
        if(plan!=null){
            XY last=WLand(h.p);
            void Trace(XY v){
                WEdge(last,v,5,A(wBlack,.65f));WEdge(last,v,2.65f,wWarm);
                last=v;
            }
            int from=plan.from;
            for(int next=plan.next;next>=0;next=plan.hop[next]){
                if(from<0){Trace(WLand(Isles[next].p));from=next;continue;}
                for(int i=0;i<WildRoads.Length;i++){
                    var edge=WildRoads[i];
                    bool forward=edge.a==from&&edge.b==next;
                    if(!forward&&!(edge.b==from&&edge.a==next))continue;
                    float t0=next==plan.next?plan.progress:0;
                    for(int j=1;j<=16;j++){
                        float t=Lerp(t0,1,j/16f);
                        Trace(WLand(WCurve(i,forward?t:1-t)));
                    }
                    break;
                }
                from=next;
            }
            Trace(WLand(plan.point));
        }
        GL.End();
    }
    void WBoundary()
    {
        if(!WGuard||wild.radius<=0)return;
        XY center=WLand(Isles[wild.guard].p);
        float r=wild.radius*_wScale,top=_wOrigin.y-240*_wScale,bottom=_wOrigin.y+240*_wScale;
        float w=600*_wScale/256;
        WBegin();
        for(int j=0;j<256;j++){
            float x=_wOrigin.x-300*_wScale+w*j;
            float dx=x+w*.5f-center.x;
            float span=Sqrt(Max(0,r*r-dx*dx));
            float a=Max(top,center.y-span),b=Min(bottom,center.y+span);
            WFace(new XY(x,top),new XY(x+w,top),new XY(x+w,a),new XY(x,a),Ink(0x671c42,.47f));
            WFace(new XY(x,b),new XY(x+w,b),new XY(x+w,bottom),new XY(x,bottom),Ink(0x671c42,.47f));
        }
        XY prev=center+XY.right*r;
        for(int i=1;i<=350;i++){
            XY q=center+WDir(i*PI*2/350)*r;
            bool Within(XY v)=>Abs(v.x-_wOrigin.x)<300*_wScale&&Abs(v.y-_wOrigin.y)<240*_wScale;
            if(Within(prev)&&Within(q))WEdge(q,prev,2.25f,wWarm);
            prev=q;
        }
        GL.End();
    }
    int DawnAtlasHit(XY pos){
        foreach(int site in DawnLocations)if(Posted(site)){
            if((pos-DawnMapBadge(site)).sqrMagnitude<=21*21)return site;
        }
        return -1;
    }
    XY DawnMapBadge(int site){
        XY p=WLand(site<32?Isles[site].p:DawnSite(site));
        return p+(site>=32?new XY(38,-20):site==22?new XY(-31,-28):new XY(-32,-26));
    }
    int PostRemaining(int site){
        int n=0;foreach(var a in Wares(site,role))if(!Gear.sold.Contains(DawnSku(site,a.code)))n++;
        return n;
    }
    string PostHint(int site){
        if(!DawnOpen(site))return (site==12?"先到塔下按 F 瞭望。":"先击败据点守卫。")+"行商随后开摊，每批六种，入夜收摊。";
        int n=PostRemaining(site);
        return (n==0?"本批已售罄。":"本批还有 "+n+" 种。靠近按 F，可买宝石、卷轴或锻具。")+
            (site==33?"最后的补给机会。":"重开不换货，天亮换新。");
    }
    void DawnMapShops(){
        int hover=DawnAtlasHit(mp);
        foreach(int i in DawnLocations)if(Posted(i)){
            var p=DawnMapBadge(i);
            bool open=DawnOpen(i),hovering=i==hover,sold=open&&PostRemaining(i)==0;
            var c=sold?RelicSteel:open?RelicLight:RelicBrass;
            WBegin();
            WEdge(p,WLand(i<32?Isles[i].p:DawnSite(i)),1.5f,A(c,.55f),.4f);
            WGlow(p,hovering?45:29,A(RelicFire,hovering?.58f:sold?.07f:.23f),24);
            WArc(p,20,20,RelicInk,0,2*PI,24);
            WArc(p,20,hovering?2:1.3f,A(c,.89f),0,2*PI,24);
            if(open&&!sold)WGlow(p,17,A(RelicFire,.38f),20);
            GL.End();
            DawnIcon(156,p.x-18,p.y-20,37,sold?.35f:open?1:.82f);
            if(!open){
                WBegin();WArc(p+new XY(13,13),10,10,RelicInk,0,2*PI,12);GL.End();
                ForgeImage("lock",p.x+5,p.y+4,16,18);
            }
            if(sold){WBegin();WEdge(p+new XY(-14,14),p+new XY(14,-14),2,RelicSteel);GL.End();}
            if(hovering){
                float l=p.x-64,t=p.y+(p.y<cy-290?25:-60);
                Etch(l,t,132,33,c,.98f);
                ForgeText(sold?"本批售罄":PostLabel(i),l+5,t,122,33,16,c);
            }
        }
    }
    int WSiteHit(XY pointer)
    {
        int target=WNearestSite(WWorld(pointer),22/_wScale);
        if(target>=0)return target;
        for(int j=0;j<Isles.Length;j++){
            XY v=WLand(Isles[j].p);
            if(WSeen(j)&&Abs(pointer.x-v.x)<Isles[j].name.Length*8+6&&pointer.y>v.y+15&&pointer.y<v.y+39)return j;
        }
        return -1;
    }
    XY WGiftMark(int id)
    {
        XY p=WLand(wild.drops[id]);
        // Keep loot visible even while all three players stand on its exact location.
        float shift=p.x<_wOrigin.x?-1:1;
        if(Abs(p.x-_wOrigin.x)>_wScale*269)shift*=-1;
        return p+new XY(21*shift,p.y<_wOrigin.y-210*_wScale?14:-17);
    }
    // These coins are off the main clearings. Offset a badge just enough to
    // avoid a nearby cart, place name or unclaimed drop, and tether it to the road.
    XY ConvoyBadge(V pos){
        XY anchor=WLand(pos);
        for(int j=0;j<17;j++){
            XY p=j==0?anchor:anchor+WDir((j-1)*PI*.25f)*(j<=8?20:36);
            bool free=true;
            foreach(var site in Isles){
                var delta=p-WLand(site.p);
                if(delta.sqrMagnitude<33*33||Abs(delta.x)<site.name.Length*8+20&&delta.y>2&&delta.y<55){free=false;break;}
            }
            if(!free)continue;
            foreach(int i in DawnLocations)if(Posted(i)&&(DawnMapBadge(i)-p).sqrMagnitude<38*38){free=false;break;}
            if(!free)continue;
            for(int i=0;i<wild.drops.Length;i++)if(WGift(i)&&(WGiftMark(i)-p).sqrMagnitude<28*28){free=false;break;}
            if(free)return p;
        }
        return anchor;
    }
    int ConvoyAt(XY pointer){
        if(wild.phase!=2)return -1;
        for(int i=0;i<wild.convoys.Length;i++){
            V pos=wild.convoys[i];
            if(pos!=V.zero&&(ConvoyBadge(pos)-pointer).sqrMagnitude<18*18)return i;
        }
        return -1;
    }
    void ConvoyMap(){
        if(wild.phase!=2)return;
        foreach(V convoy in wild.convoys){
            if(convoy==V.zero)continue;
            XY p=ConvoyBadge(convoy);bool hover=(mp-p).sqrMagnitude<18*18;
            WBegin();
            if((p-WLand(convoy)).sqrMagnitude>1)WEdge(p,WLand(convoy),2,wWarm);
            WGlow(p,hover?38:28,A(wWarm,hover?.6f:.27f),24);
            WArc(p,16,16,Ink(0x391815),0,2*PI,24);
            WArc(p,16,hover?2:1.3f,hover?wWhite:wWarm,0,2*PI,24);
            GL.End();
            RelicSprite(7,p.x-15,p.y-15,30,30);
            WBegin();WStar(p+new XY(8,-9),3.9f,5.6f,RelicLight);GL.End();
        }
    }
    void WPoints(int hover,int target)
    {
        WBegin();
        for(int i=0;i<Isles.Length;i++){
            XY v=WLand(Isles[i].p);
            string group=Isles[i].type;
            bool selected=i==hover||i==target;
            bool guard=WGuard&&i==wild.guard;
            bool raided=WBit(wild.raids,i)&&!WBit(wild.done,i);
            bool taken=group=="tower"?WBit(wild.towers,i):WBit(wild.done,i);
            Color tone=guard?wWarm:raided?wBlood:taken?wEdge:WSiteTint(group);
            if(guard||selected||raided){
                Color ring=guard?wWarm:raided?wBlood:wWhite;
                WGlow(v,48,A(ring,.46f));
                WArc(v,21,2,ring);
                for(int k=0;k<4;k++)WStar(v+WDir(k*PI*.5f)*21,3,3,ring);
            }
            WSeal(v,16,selected?wWhite:tone,false);
            WSiteIcon(v,group,9,selected?wWhite:tone);
            if(taken&&!raided){
                XY q=v+new XY(12,-11);
                WArc(q,7,7,wSlate,0,2*PI,16);
                WEdge(q+new XY(-4,0),q+new XY(-1,3),2,wGlow);
                WEdge(q+new XY(-1,3),q+new XY(4,-3),2,wGlow);
            }
        }
        for(int j=0;j<wild.drops.Length;j++)if(WGift(j)){
            XY p=WGiftMark(j);
            WEdge(WLand(wild.drops[j]),p,1.2f,wGlow);
            WGlow(p,22,A(wGlow,.53f));
            WStar(p,9,13,wBlack);WStar(p,7,11,wGlow);WStar(p,4,7,wSlate);WStar(p,2,4,wWhite);
        }
        GL.End();
        for(int i=0;i<Isles.Length;i++){
            if(!WSeen(i))continue;
            var place=Isles[i];
            XY p=WLand(place.p);
            float half=place.name.Length*8+5;
            Box(p.x-half,p.y+17,half*2,22,A(wBlack,.82f));
            WOneLine(place.name,p.x-half+1,p.y+16,half*2-2,23,15,i==hover||i==target?wWarm:wSilver);
        }
        ConvoyMap();
        for(int i=0;i<3;i++){
            if(!WFlag(i))continue;
            XY p=WLand(wild.pins[i]);
            WBegin();
            WEdge(p,p-XY.up*34,3,wBlack);
            WEdge(p,p-XY.up*34,1.5f,wSeatTone[i]);
            WEdge(p-XY.up*28,p+new XY(20,-28),13,wSeatTone[i],0);
            GL.End();
            T("P"+(i+1),p.x-24,p.y-60,48,25,15,wSeatTone[i],0,true,true);
        }
        for(int i=0;i<3;i++){
            int seat=(WSelf+i+1)%3;
            var c=seat==WSelf?this:_inRoom?_fighters[seat]:null;
            if(c==null||c.h==null)continue;
            XY p=WLand(c.h.p);
            var col=c.h.hp>0?wSeatTone[seat]:wBlood;
            WBegin();
            if(seat==WSelf){
                WGlow(p,33,A(col,.69f));
                WArc(p,16+Repeat(clock,1)*10,1.7f,A(col,1-Repeat(clock,1)));
                XY d=new XY(c.h.d.x,-c.h.d.z);
                WEdge(p+d*10,p+d*23,13,col,0);
            }
            WSeal(p,12,col,false);
            GL.End();
            WOneLine(seat==WSelf?"我":"P"+(seat+1),p.x-20,p.y-13,40,26,14,col,0,true);
        }
    }
    void WMapInfo(float x,float y,float span,float height,int site,int next,V? freePin,int convoy)
    {
        float mid=x+span*.5f;
        T("雾钟半岛",x,y,span,52,36,wWhite,0,true);
        T(wDays[Clamp(wild.phase,0,5)]+"    ·    "+WTime(wild.left>0?wild.left:wild.elapsed),x,y+61,span,30,19,wWarm);
        Ornament(mid,y+108,span,wEdge);
        int post=DawnAtlasHit(mp);
        if(convoy>=0){
            V pos=wild.convoys[convoy];
            RelicSprite(7,x+3,y+126,56,56);
            WOneLine("运饷队",x+72,y+130,span-72,37,25,wWhite,1,true);
            WOneLine("押运官   ·   "+CeilToInt(Dist(h.p,pos))+" 米",x+72,y+170,span-72,26,16,wWarm,1);
            ForgeText("击败押运官，附近队员各得 "+wild.tuning.convoyCoins+" C，补充一瓶药。",x+6,y+201,span-12,87,18,RelicAsh,1,.5f,true);
            string route=!freePin.HasValue?"点击金币标记运饷队":next>=0?"沿路先到    "+WSiteName(next):"直达运饷队";
            WOneLine(route,x+6,y+290,span-12,33,18,wWarm,1);
        }else if(post>=32){
            DawnIcon(156,x+4,y+126,56);
            WOneLine("守夜行商",x+72,y+130,span-72,37,25,wWhite,1,true);
            WOneLine("营业中   ·   "+CeilToInt(Dist(h.p,DawnSite(post)))+" 米",x+72,y+170,span-72,26,16,wWarm,1);
            T(PostHint(post),x+6,y+201,span-12,87,18,wSilver,1);
            WOneLine("点击提灯标记行商",x+6,y+290,span-12,33,18,wWarm,1);
        }else if(freePin.HasValue){
            WBegin();
            XY p=new XY(x+30,y+155);
            WSeal(p,22,wSeatTone[WSelf],true);
            WStar(p,7,13,wSeatTone[WSelf]);
            GL.End();
            WOneLine("我的标记",x+70,y+129,span-71,40,26,wWhite,1,true);
            WOneLine("直线距离   "+CeilToInt(Dist(h.p,freePin.Value))+" 米",x+70,y+169,span-71,26,16,wSilver,1);
            T("返回战场后，跟随双箭头沿路前进。再次点击地图可以更改目的地。",x+6,y+201,span-12,87,18,wSilver,1);
            WOneLine(next>=0?"沿路先到    "+WSiteName(next):"直接前往标记处",x+6,y+290,span-12,33,18,wWarm,1);
        }else if(site>=0){
            var place=Isles[site];
            Color c=WSiteTint(place.type);
            WBegin();WSeal(new XY(x+29,y+153),24,c,true);WSiteIcon(new XY(x+29,y+153),place.type,13,c);GL.End();
            WOneLine(WSiteName(site),x+70,y+129,span-71,40,26,wWhite,1,true);
            string status=WGift(site)?"待领取":WBit(wild.raids,site)&&!WBit(wild.done,site)?"守军反攻":
                WBit(wild.towers,site)?"已揭示":WBit(wild.done,site)?"已攻克":WGuard&&wild.guard==site?"守夜点":WType(place.type);
            if(Posted(site))status+="    ·    "+PostLabel(site);
            WOneLine(status+"    ·    "+RoundToInt(Dist(h.p,place.p))+" 米",x+70,y+169,span-71,26,16,c,1);
            string prize=WildPrize(site,place.type,IsRaid(site));
            string info=WGift(site)?"到发光的掉落处按 F，领取自己的"+prize+"。":
                WBit(wild.raids,site)&&!WBit(wild.done,site)?"击败反攻守军，获得 "+DB.raid+" C 和一次赐福。":
                Posted(site)?PostHint(site):
                !WSeen(site)?"靠近 90 米，或激活所在区域的瞭望塔，查看地名与奖励。":
                place.type=="forge"?"攻克后获得 "+DB.forge+" C 和补给。":
                site==9||site==19||site==20?place.desc+"。得 "+DawnBounty(site)+" C。":
                place.type=="church"?(WildPrayed(site)?"本日已补给。按 K 可随时分配锻体点。":"补满生命与药品，提升本局药品上限。"):
                place.type=="elite"?"击败精英，获得 "+DB.elite+" C、经验和补给。":
                place.type=="camp"?"击败守卫长，获得经验、生命与药品。":place.desc;
            T(info,x+6,y+201,span-12,87,18,wSilver,1);
            if(next>=0&&next!=site)WOneLine("沿路先到    "+WSiteName(next),x+6,y+290,span-12,33,18,wWarm,1);
            else if(WGuard)WOneLine("守夜点    "+Isles[wild.guard].name,x+6,y+290,span-12,33,18,wWarm,1);
        }
        if(convoy<0&&site>=0&&site<32&&PortPair(site)>0&&wh.port.held==Relic.Compass&&!wh.port.Has(PortFact.Flipped)&&!WildTaken(site)){
            string tide=PortCanFlip(site)?"借潮  ·  "+WildSchool(site)+"  ↔  "+WildSchool(PortPair(site)):"借潮  ·  对岸暂无可选赐福";
            WOneLine(tide,x+5,y+319,span-10,25,16,wGlow,1,true);
        }
        Ornament(mid,y+349,span,wEdge);
        for(int i=0;i<wLegend.Length;i++){
            string kind=wLegend[i];
            XY p=new XY(x+16+(i%2)*span*.5f,y+367+(i/2)*32);
            WBegin();WSiteIcon(p,kind,10,WSiteTint(kind));GL.End();
            T(WType(kind),p.x+23,p.y-14,span*.5f-35,28,17,wSilver,1);
        }
        WBegin();WStar(new XY(x+16,y+532),7,10,wGlow);WStar(new XY(x+16,y+532),3,6,wSlate);GL.End();
        WOneLine("奖励",x+36,y+517,67,30,17,wGlow,1);
        DawnIcon(156,x+104,y+518,28);WOneLine("行商",x+142,y+517,65,30,17,wWarm,1);
        if((wild.raids&~wild.done)!=0){
            XY sigil=new XY(x+206,y+532);
            WBegin();WArc(sigil,10,1.5f,wBlood,0,2*PI,20);WStar(sigil,4,6,wBlood);GL.End();
            WOneLine("反攻",sigil.x+19,y+517,49,30,17,wBlood,1);
        }
        if(wild.phase==2)foreach(var p in wild.convoys)if(p!=V.zero){
            RelicSprite(7,x+285,y+517,30,30);WOneLine("运饷队",x+319,y+517,70,30,17,wWarm,1);
            break;
        }
        Ornament(mid,y+550,span,wEdge);
        string mark=WFlag(WSelf)?"我的标记还剩 "+CeilToInt(wild.ages[WSelf])+" 秒":"标记保留 120 秒";
        PortMapGuide(x,y-60,span,mark);
    }
    static readonly string[] wLegend={"camp","elite","shrine","forge","tower","church","fort","altar","beast","bell"};
    void WAtlas()
    {
        float x=cx-720,y=cy-425;
        if(!JournalFrame(x,y))return;
        float height=676,width=height*1.25f,span=393;
        float left=x+66,top=y+102;
        _wScale=height/480;
        _wOrigin=new XY(left+width*.5f,top+height*.5f);
        Etch(left-9,top-9,width+18,height+18,RelicBrass);
        Etch(left+width+31,top-9,span+34,height+18,RelicLine,.93f);
        Box(left,top,width,height,Ink(0x0f2233));
        JournalFoot(x,y);
        if(wild.phase==5||h.p.z>290){
            WBegin();WGlow(_wOrigin,290,A(wBlood,.25f));WArc(_wOrigin,257,2,wWarm);GL.End();
            for(int i=0;i<3;i++){
                var c=i==WSelf?this:_inRoom?_fighters[i]:null;
                if(c==null||c.h==null)continue;
                XY p=_wOrigin+new XY(c.h.p.x-WildFinal.x,WildFinal.z-c.h.p.z)*13.5f;
                T(i==WSelf?"我":"P"+(i+1),p.x-21,p.y-17,42,34,17,wSeatTone[i],0,true);
            }
            T("决战场",left,top+41,width,60,32,wWhite,0,true);
            T("击败最终首领",left+width+52,cy-58,span,46,25,wWhite);
            T("M   返回",left+width+52,cy+8,span,44,20,wSilver);
            if(Tap(Hot(left+width+52,cy+8,span,44)))PreviousPage();
            return;
        }
        WTerrain();
        int group=DawnStackAt(mp);
        int shop=group>=0?-1:DawnAtlasHit(mp);
        int convoy=group>=0||shop>=0?-1:ConvoyAt(mp);
        int hover=group>=0||convoy>=0?-1:shop>=0&&shop<32?shop:WSiteHit(mp);
        if(Tap(Hot(left,top,width,height))){
            V spot=hover>=0?Isles[hover].p:WGround(mp);
            for(int i=0;i<wild.drops.Length;i++)if(WGift(i)&&
                (WGiftMark(i)-mp).sqrMagnitude<132){spot=wild.drops[i];hover=WNearestSite(spot,18);break;}
            if(shop>=0){spot=DawnSite(shop);hover=shop<32?shop:WNearestSite(spot,18);}
            if(convoy>=0){spot=wild.convoys[convoy];hover=-1;}
            if(group>=0){spot=_dawnFirst[group].at;hover=WNearestSite(spot,18);}
            _wFocus=hover;
            WildClick(7,spot);
        }
        if(!WFlag(WSelf)&&wildClick!=7)_wFocus=-1;
        bool marked=wildClick==7||WFlag(WSelf);
        V pin=wildClick==7?wildPoint:wild.pins[WSelf];
        int mark=marked?WNearestSite(pin,18):-1;
        bool showPin=marked&&(hover<0||hover==mark)&&(convoy<0||Dist(wild.convoys[convoy],pin)<1);
        if(showPin&&convoy<0&&mark<0&&shop<0&&group<0)convoy=ConvoyIndex(pin);
        int target=showPin?mark:convoy>=0?-1:hover>=0?hover:_wFocus>=0?_wFocus:WGuard?wild.guard:-1;
        WTrail route=showPin?_wPinned:target>=0?_wPreview:null;
        if(route!=null)WFollow(route,showPin?pin:Isles[target].p,h.p);
        int next=route?.next??-1;
        WRoads(route);
        WBoundary();
        WPoints(hover,target);
        PortMapMarkers();DawnMapShops();
        Frame(left,top,width,height,A(wEdge,.67f),1.2f);
        XY north=new XY(left+44,top+68);
        WBegin();WSeal(north,19,wSoft,false);WStar(north,5,28,wWhite);WStar(north,24,4,wSoft);
        WEdge(north,north+XY.up*26,8,wSlate,0);GL.End();
        T("北",north.x-23,north.y-56,46,28,16,wSilver);
        float leg=_wScale*50;
        Box(left+38,top+height-32,leg,2,wSilver);
        Box(left+38,top+height-38,2,8,wSilver);Box(left+38+leg,top+height-38,2,8,wSilver);
        T("50 米",left+38,top+height-66,leg,26,15,wSilver);
        WMapInfo(left+width+48,top,span,height,target>=0?target:WNearestSite(h.p,1000),next,showPin&&mark<0?pin:(V?)null,convoy);
        DawnMapItems(group);
    }
}
