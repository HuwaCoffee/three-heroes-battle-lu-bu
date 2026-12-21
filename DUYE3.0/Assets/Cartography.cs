using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    static readonly V MapOrigin=new V(393,358);
    const float MapScale=274f/Radius;
    static V Point(V p)=>MapOrigin+p*MapScale;
    void Stroke(V a,V b,float w,Color c){
        Line(a,b,w,c);
    }
    void Seal(V p,float radius,Color c,int sides=48,bool dotted=false){
        for(int i=0;i<sides;i+=dotted?2:1)
            Stroke(p+Dir(2*PI*i/sides)*radius,p+Dir(2*PI*(i+1)/sides)*radius,1.5f,c);
    }
    Site Inspect(V point){
        foreach(var s in sites)if(V.Distance(Point(s.p),point)<16)return s;
        return null;
    }
    void Pin(V point){
        if(RouteTabs&&point.y>=662){LocateNode(point);return;}
        _routeWarningEnd=0;
        var s=Inspect(point);if(s==null||s.done&&s.type!=Altar)return;
        marker=marker==s?null:s;navRefresh=0;Guide(0);
    }
    void Arrow(V pos,V direction,Color color,float size){
        V d=direction.normalized*size;
        Stroke(pos-d-Turn(d)*.6f,pos,3,color);Stroke(pos-d+Turn(d)*.6f,pos,3,color);
    }
    // Compare the planned arrival to the actual moving storm at each stop.
    float ClosingTime(V p){
        float lo=0,hi=1;
        for(int i=0;i<12;i++){
            float t=(lo+hi)*.5f;
            if((p-focus*Front(t*TimeLimit)).magnitude<=Boundary(t*TimeLimit))lo=t;
            else hi=t;
        }
        return lo*TimeLimit;
    }
    void MapDisk(V center,float radius,float extent,float opacity){
        GL.End();paint.mainTexture=atlasMap;paint.SetFloat("_Matte",0);
        paint.SetPass(0);GL.Begin(GL.TRIANGLES);GL.Color(A(Color.white,opacity));
        V a=V.right*radius;
        for(int i=1;i<=96;i++){
            V b=Dir(i*PI/48)*radius;
            UV(center,.5f,.5f);
            UV(center+a,.5f+a.x/extent,.5f+a.y/extent);
            UV(center+b,.5f+b.x/extent,.5f+b.y/extent);
            a=b;
        }
        GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
    }
    void Atlas(){
        Fill(0,0,1280,720,A(Black,.93f));
        float extent=Side*Pitch*MapScale;
        MapDisk(MapOrigin,291,extent,1);
        Seal(MapOrigin,294,A(Gold,.65f),128);Seal(MapOrigin,291,A(Gold,.4f),128);
        for(int i=0;i<72;i++){
            V d=Dir(i*PI/36);
            Stroke(MapOrigin+d*290,MapOrigin+d*(i%3==0?278:285),1,A(Gold,.62f));
        }
        foreach(var road in roads)Stroke(Point(road.a),Point(road.b),1.3f,A(Ivory,.44f));
        Center(393,62,"北",15,Gold);
        Seal(Point(CenterOfStorm),Safe*MapScale,Blue,110);
        Seal(Point(focus),(elapsed<SettledAt?11600:NightRadius)*MapScale,A(Gold,.86f),92,true);
        V gate=Point(focus);
        Seal(gate,19,Coral,4);Center(gate.x,gate.y,"钟",15,Coral);
        if(lost>0){V q=Point(grave);Center(q.x,q.y,"墓",19,Blue);}
        if(marker!=null||_roadHint!=null||Second>0||Outside(hero)){
            V from=hero;
            foreach(var wp in marchLine){Stroke(Point(from),Point(wp),2.65f,Gold);from=wp;}
        }
        for(int i=0;i<Beacons.Length;i++)if(!_collected[i])Gem(Point(Beacons[i]),4,6,Mint);
        V cursor=_checkMapCursor??MousePoint();
        var previewSite=PathPins(cursor,out var inspected);
        var hover=inspected.HasValue?previewSite:Inspect(cursor);
        foreach(var s in sites){
            V z=Point(s.p);
            Color c=SiteColor(s);
            if(s.done&&s.type!=Altar){Center(z.x,z.y,"×",19,Steel);continue;}
            if(s.theme==CounterType)Seal(z,18,Gold,16);
            if(s==marker)Seal(z,22,Gold,4);
            if(s==sideTrip)Seal(z,21,Mint,16,true);
            if(GrowthSite(s))Gem(z+new V(-12,-11),3,5,FlameGold);
            Fill(z.x-11,z.y-11,22,22,Ink);
            Seal(z,14,hover==s||s==marker?Ivory:c,s.type==Keep?4:8);
            Center(z.x,z.y,s.type==Keep&&s.theme<3?Mark[s.theme]:Mark[s.type],15,c);
            if(s==marker||s.ready)Center(z.x+15,z.y-15,s==marker?"◆":"!",16,Gold);
        }
        V player=Point(hero);
        Seal(player,7,Color.white,14);Fill(player.x-3,player.y-3,6,6,Color.white);
        BandUI(741,27,508,658,Gold,.96f);
        Txt(776,60,242,56,"行军图",39,Ivory,false,true);
        Txt(983,64,233,48,"第 "+day+" 日    入夜 "+TimeText(clock),18,Gold,true);
        Txt(776,132,443,35,TonightLine,18,Ivory);
        Rule(777,199,435);
        Site shown=hover??Target();
        if(shown!=null){
            Txt(776,219,443,47,shown.Title+"    "+shown.status,26,SiteColor(shown),false,true);
            Txt(776,278,443,37,shown.type==Chapel&&!shown.done?"圣瓶 +1，立即补满":shown.Prize,19,Ivory);
            string storm=Outside(shown.p)?"已在灰雨中":Max(0,FloorToInt(ClosingTime(shown.p)-elapsed))+" 秒后出圈";
            Txt(776,320,443,32,(shown.combat&&!shown.ready&&!shown.done?"剩余目标 "+shown.left+"     ·     ":"")+storm,16,Steel);
        }
        string nav=_routeWarningEnd>visual?_routeWarning:marker!=null?"已标记   "+marker.name+"     ·    再点取消":"点击地点标记路线";
        Txt(776,371,443,35,nav,17,Gold);
        Rule(777,423,435);
        if(inspected.HasValue){
            var node=inspected.Value;
            Txt(776,437,443,36,NodeName(node)+(previewSite==null?"   ·   圈内暂无":"   ·   点击追踪"),20,PathTint);
            Txt(776,479,440,57,NodeRule(node),17,Ivory);
        }else if(Inspecting){
            Txt(776,430,445,28,ContractLine,15,Gold);
            Txt(776,459,445,27,"蓝圈 安全区    虚线 下一圈    橙菱 强化    青菱 潮印",15,Steel);
            Txt(776,484,445,27,"白点 自己    金环 契约推荐    ! 可领取    × 已领取",15,Steel);
            for(int i=0;i<7;i++)Txt(776+i%4*112,512+(i/4)*24,110,24,Mark[i]+"  "+Place[i],14,i<3?Accent(i):i==Keep?Coral:Ivory);
        }else{
            string preview=SitePreview(shown);
            if(preview.Length>0)Txt(776,446,443,33,preview,17,PathTint);
            Txt(776,503,443,33,"按住 Shift   图例与契约",16,Steel);
        }
        Button(depart,"M    收起行军图");
        Txt(776,634,439,32,"查看地图时战斗继续",15,Steel,true);
    }
    void Navigate(){
        V p=new V(1174,104);
        Oval(p,82,82,A(Black,.76f),64);
        const float ratio=74f/Radius;
        float extent=Side*Pitch*ratio;
        MapDisk(p,76,extent,.85f);
        Seal(p,80,A(Gold,.65f),64);Seal(p,76,A(Steel,.58f),64);
        Gem(p-V.up*80,4,7,Gold);
        Seal(p+CenterOfStorm*ratio,Safe*ratio,Blue,62);
        foreach(var s in sites)if(!s.done||s.type==Altar){
            V q=p+s.p*ratio;if(s.theme==CounterType)Seal(q,5,Gold,6);Fill(q.x-2,q.y-2,4,4,SiteColor(s));
        }
        V h=p+hero*ratio;
        if(lost>0)Center(p.x+grave.x*ratio,p.y+grave.y*ratio,"墓",13,Blue);
        Center(p.x+focus.x*ratio,p.y+focus.y*ratio,"钟",13,Coral);
        Site next=Target();
        bool retreat=Outside(hero)||Second>0;
        bool guide=retreat||_roadHint!=null||marker!=null||(next!=null&&(next.active||GrowthSite(next)));
        V dest=retreat?focus:guide?aimPoint:next!=null?next.p:focus;
        V goal=p+dest*ratio;
        if(guide){V tail=h;foreach(var z in marchLine){Stroke(tail,p+z*ratio,1.6f,Gold);tail=p+z*ratio;}Seal(goal,6,Gold,4);}
        Fill(h.x-3,h.y-3,6,6,Color.white);
        V d=dest-hero;
        string name=retreat||next==null?points[day==1?"N1":"N2"].name:(marker!=null?"标记 · ":"附近 · ")+next.name;
        if(!retreat&&marker==null&&_roadHint!=null)name=_roadHint;
        BandUI(1084,192,180,30,Gold,.8f);
        Txt(1089,192,170,30,_inCombat&&!retreat?"M   行军图":"M    "+name+(guide?"   "+CeilToInt((marchLine.Count==0?d.magnitude:PathLength(hero,marchLine))/TravelSpeed)+" 秒":""),15,Gold,true);
        if(sideTrip!=null&&!sideTrip.done&&marker==null&&health>life*.45f)Seal(p+sideTrip.p*ratio,7,Mint,12);
        if(guide&&d.magnitude>332&&(_roadHint==null||!mobs.Exists(g=>g.roadGuard&&g.alert&&!g.returning))){
            V step=dest;
            foreach(var wp in marchLine)if((wp-hero).magnitude>76){step=wp;break;}
            V unit=Proj(step-hero).normalized;V z=HeroScreen+unit*174;
            Arrow(z,unit,Gold,13);
            if(retreat&&next!=null&&marker!=null)
                Arrow(ScreenPos(hero)+Proj(next.p-hero).normalized*144,Proj(next.p-hero),Ivory,9);
        }
    }
}
