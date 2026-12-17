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
    void Medal(float x,float y,int id,Color c){
        V p=new V(x,y);
        Seal(p,41,A(c,.5f));Seal(p,36,A(c,.68f),32,true);
        int n=id<0?4:id/6+5;
        for(int k=0;k<n;k++){
            float t=2*PI*k/n-PI*.5f+(id%2==0?0:PI/n);
            V outer=p+Dir(t)*28;
            Stroke(p+Dir(t+1)*9,outer,2,c);Stroke(p+Dir(t-1)*9,outer,1,c);
        }
        Seal(p,9,c,4);
        if(id>=0){
            for(int i=0;i<=id%6;i++){
                V u=Dir(PI*.5f+(i-id%6*.5f)*.33f);
                Stroke(p+u*33,p+u*42,2,c);
            }
        }
    }
    Site Inspect(V point){
        foreach(var s in sites)if(V.Distance(Point(s.p),point)<16)return s;
        return null;
    }
    void Pin(V point){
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
    void Atlas(){
        Fill(0,0,1280,720,A(Black,.93f));
        float extent=Side*Pitch*MapScale;
        Picture(atlasMap,MapOrigin-V.one*extent*.5f,extent,extent,new Rect(0,0,1,1),Color.white);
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
        if(marker!=null||Second>0||Outside(hero)){
            V from=hero;
            foreach(var wp in marchLine){Stroke(Point(from),Point(wp),2.65f,Gold);from=wp;}
        }
        var hover=Inspect(MousePoint());
        foreach(var s in sites){
            V z=Point(s.p);
            Color c=SiteColor(s);
            if(s.done&&s.type!=Altar){Center(z.x,z.y,"×",19,Steel);continue;}
            if(s.theme==CounterType)Seal(z,18,Gold,16);
            if(s==marker)Seal(z,22,Gold,4);
            if(s==sideTrip)Seal(z,21,Mint,16,true);
            Fill(z.x-11,z.y-11,22,22,Ink);
            Seal(z,14,hover==s||s==marker?Ivory:c,s.type==Keep?4:8);
            Center(z.x,z.y,s.type==Keep&&s.theme<3?Mark[s.theme]:Mark[s.type],15,c);
            if(s==marker||s.ready)Center(z.x+15,z.y-15,s==marker?"◆":"!",16,Gold);
        }
        V player=Point(hero);
        Seal(player,7,Color.white,14);Fill(player.x-3,player.y-3,6,6,Color.white);
        Txt(796,27,447,30,"第 "+day+" 日    /    行军中    ·    距入夜 "+TimeText(clock),17,Gold);
        Txt(793,61,464,45,"讨伐  ·  "+Quarry[hunt],33,Ivory,false,true);
        Txt(797,108,452,29,Routes[hunt],17,Gold);
        Txt(797,149,466,34,"今夜   "+BossName+"     /     "+groups[CounterType]+" "+school[CounterType]+"/4",17,Steel);
        Txt(797,186,455,28,"白点  自己      蓝圈  安全区      金虚线  下一圈",16,Steel);
        Txt(797,216,455,28,"菱形  大营    金环  契约推荐    !  遗物    ×  已领取",15,Steel);
        for(int i=0;i<7;i++){
            float x=798+i%4*106,y=253+(i/4)*32;
            Txt(x,y,112,29,Mark[i]+"  "+Place[i],15,i<3?Group(i):i==Keep?Coral:Ivory);
        }
        Fill(797,332,405,1,A(Gold,.5f));
        Site shown=hover??Target();
        if(shown!=null){
            Txt(797,344,433,36,shown.Title+"   /   "+shown.status+(shown.combat?" · 目标 "+shown.left:""),18,SiteColor(shown));
            Txt(797,379,443,32,shown.Prize,17,Ivory);
            Txt(797,410,447,25,Outside(shown.p)?"已在灰雨中":"距此处出圈约 "+Max(0,FloorToInt(ClosingTime(shown.p)-elapsed))+" 秒",15,Steel);
        }
        Txt(797,453,445,35,marker==null?"点击地点可标记方位":"标记    "+marker.name+"     /     再点一次取消",18,Gold);
        Txt(797,501,454,35,"可随时改选，领取奖励无需标记",16,Steel);
        Button(depart,"收起行军图     M");
        Txt(797,627,460,32,"地图开启时战斗继续    ·    Esc 收起",15,Steel);
    }
    void Navigate(){
        V p=new V(1154,126);
        Fill(1037,19,228,252,A(Black,.79f));
        const float ratio=93f/Radius;
        float extent=Side*Pitch*ratio;
        Picture(atlasMap,p-V.one*extent*.5f,extent,extent,new Rect(0,0,1,1),A(Color.white,.74f));
        Seal(p,96,A(Steel,.58f),64);
        Seal(p+CenterOfStorm*ratio,Safe*ratio,Blue,62);
        foreach(var s in sites)if(!s.done||s.type==Altar){
            V q=p+s.p*ratio;if(s.theme==CounterType)Seal(q,5,Gold,6);Fill(q.x-2,q.y-2,4,4,SiteColor(s));
        }
        V h=p+hero*ratio;
        if(lost>0)Center(p.x+grave.x*ratio,p.y+grave.y*ratio,"墓",13,Blue);
        Center(p.x+focus.x*ratio,p.y+focus.y*ratio,"钟",13,Coral);
        Site next=Target();
        bool retreat=Outside(hero)||Second>0;
        bool guide=retreat||marker!=null||(next!=null&&next.active);
        V dest=retreat?focus:guide?aimPoint:next!=null?next.p:focus;
        V goal=p+dest*ratio;
        if(guide){V tail=h;foreach(var z in marchLine){Stroke(tail,p+z*ratio,1.6f,Gold);tail=p+z*ratio;}Seal(goal,6,Gold,4);}
        Fill(h.x-3,h.y-3,6,6,Color.white);
        V d=dest-hero;
        string name=retreat||next==null?points[day==1?"N1":"N2"].name:(marker!=null?"标记 · ":"附近 · ")+next.name;
        Center(p.x,245,name+(guide?"   "+CeilToInt((marchLine.Count==0?d.magnitude:PathLength(hero,marchLine))/274)+" 秒":""),15,Gold);
        if(sideTrip!=null&&!sideTrip.done&&marker==null&&health>life*.45f){
            Fill(1037,273,228,53,A(Black,.79f));
            Center(p.x,287,"还可去 "+sideTrip.name+"   ·   M 查看",15,Mint);
            Center(p.x,311,"往返含清剿约 "+tripSeconds+" 秒",14,Ivory);
            Seal(p+sideTrip.p*ratio,7,Mint,12);
        }
        if(guide&&d.magnitude>332){
            V step=dest;
            foreach(var wp in marchLine)if((wp-hero).magnitude>76){step=wp;break;}
            V unit=Proj(step-hero).normalized;V z=HeroScreen+unit*174;
            Arrow(z,unit,Gold,13);
            if(retreat&&next!=null&&marker!=null)
                Arrow(ScreenPos(hero)+Proj(next.p-hero).normalized*144,Proj(next.p-hero),Ivory,9);
        }
    }
}
