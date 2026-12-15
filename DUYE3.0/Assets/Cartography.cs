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
        foreach(var s in sites)if(V.Distance(Point(s.p),point)<17)return s;
        return null;
    }
    void Pin(V point){
        var s=Inspect(point);if(s==null||s.done&&s.type!=Altar)return;
        if(route.Remove(s))return;
        if(route.Count>=3)route.RemoveAt(2);
        route.Add(s);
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
            float a=Mathf.InverseLerp(.30f,.51f,t),b=Mathf.InverseLerp(.74f,1,t);
            if((p-focus*((a+b)*.5f)).magnitude<=Radius-(Radius-3280)*a-(3280-NightRadius)*b)lo=t;
            else hi=t;
        }
        return lo*TimeLimit;
    }
    string JourneyEstimate(out bool risk){
        V from=hero;float cost=0;string late="";
        foreach(Site s in route){
            cost+=(s.p-from).magnitude/274f;
            if(s.combat&&!s.ready)cost+=(s.waves-s.wave+(s.active?1:0))*(day==1?4f:5f);
            if(late==""&&cost+elapsed>ClosingTime(s.p))late=Place[s.type];
            from=s.p;
        }
        risk=late!="";
        return route.Count==0?"金色双环   /   针对终战的圣物产地":
            "估计 "+CeilToInt(cost)+" 秒（含清剿）   "+(risk?late+" 可能被淹":"预计赶在灰雨前");
    }
    void Atlas(){
        bool council=page==Page.Council;
        Fill(0,0,1280,720,A(Black,.93f));
        Rect land=new Rect(67,43,650,628);
        Picture(stone,land.position,land.width,land.height,new Rect(0,0,1,1),A(Steel,.32f));
        Fill(land.x,land.y,land.width,land.height,A(Ink,.53f));
        Seal(MapOrigin,294,A(Gold,.45f),128);Seal(MapOrigin,291,A(Gold,.3f),128);
        for(int i=0;i<72;i++){
            V d=Dir(i*PI/36);
            Stroke(MapOrigin+d*290,MapOrigin+d*(i%3==0?278:285),1,A(Gold,.62f));
        }
        for(int k=0;k<3;k++){
            float band=MapScale*(1470+1820*k);
            Seal(MapOrigin,band,A(Gold,.2f),128,true);
        }
        foreach(var road in roads)Stroke(Point(road.a),Point(road.b),1.3f,A(Steel,.29f));
        Center(393,62,"北",15,Gold);
        Seal(Point(CenterOfStorm),Safe*MapScale,Blue,110);
        Seal(Point(TowardCircle),(First<1?3280:NightRadius)*MapScale,A(Gold,.86f),92,true);
        V gate=Point(focus);
        Seal(gate,19,Coral,4);Center(gate.x,gate.y,"钟",15,Coral);
        if(lost>0){V q=Point(grave);Center(q.x,q.y,"墓",19,Blue);}
        V previous=Point(hero);
        foreach(var s in route){V z=Point(s.p);Stroke(previous,z,2.6f,Gold);Arrow(z+(previous-z).normalized*17,z-previous,Gold,8);previous=z;}
        var hover=Inspect(MousePoint());
        foreach(var s in sites){
            V z=Point(s.p);
            Color c=SiteColor(s);
            int idx=route.IndexOf(s);
            if(s.done&&s.type!=Altar){Center(z.x,z.y,"×",19,Steel);continue;}
            if(s.type==CounterType)Seal(z,18,Gold,16);
            if(s==pledge)Seal(z,22,Coral,4);
            Fill(z.x-11,z.y-11,22,22,Ink);
            Seal(z,14,hover==s||idx>=0?Ivory:c,s.type==Keep?4:8);
            Center(z.x,z.y,Mark[s.type],15,c);
            if(idx>=0||s.ready)Center(z.x+15,z.y-15,idx>=0?(idx+1).ToString():"!",16,Gold);
        }
        V player=Point(hero);
        Seal(player,7,Color.white,14);Fill(player.x-3,player.y-3,6,6,Color.white);
        Txt(796,27,447,30,council?"第 "+day+" 日    /    落地规划    ·    计时暂停":"第 "+day+" 日    /    行军中    ·    距入夜 "+TimeText(clock),17,Gold);
        Txt(793,61,464,45,"讨伐  ·  "+Quarry[hunt],33,Ivory,false,true);
        Txt(797,108,452,29,Routes[hunt],17,Gold);
        Txt(797,149,466,34,"今夜   "+BossName+"     /     "+groups[CounterType]+" "+school[CounterType]+"/4",17,Steel);
        Txt(797,186,455,28,"白点  自己      蓝圈  安全区      金虚线  下一圈",16,Steel);
        Txt(797,216,455,28,"钟  夜战      !  遗物      ×  已领取      墓  遗失魂灰",15,Steel);
        for(int i=0;i<7;i++){
            float x=798+i%4*106,y=253+(i/4)*32;
            Txt(x,y,112,29,Mark[i]+"  "+Place[i],15,i<3?Group(i):i==Keep?Coral:Ivory);
        }
        Fill(797,332,405,1,A(Gold,.5f));
        Site shown=hover??Target();
        if(shown!=null){
            Txt(797,344,433,36,Place[shown.type]+"   /   "+shown.status+"    ·    "+(Outside(shown.p)?"圈外":shown.combat?shown.waves+" 波守军":"无守军"),18,SiteColor(shown));
            Txt(797,379,443,32,Loot[shown.type],17,Ivory);
            Txt(797,410,447,25,Outside(shown.p)?"已在灰雨中":"距此处出圈约 "+Max(0,FloorToInt(ClosingTime(shown.p)-elapsed))+" 秒",15,Steel);
        }
        Txt(797,442,440,32,"点击地点依次标记，重复点击移除",16,Steel);
        string path="";
        foreach(var s in route)path+=(path==""?"":"    →    ")+Place[s.type];
        Txt(797,476,460,35,path==""?"尚未标记路线   ·   最多三处":path,19,Gold);
        string estimate=JourneyEstimate(out bool risk);
        Txt(797,516,465,30,estimate,15,risk?Coral:Steel);
        Button(depart,council?"出发     Enter":"收起行军图     M");
        string note=route.Count>0&&route[0].done?"该祭坛已使用，无法立晨誓":"首次收圈前完成首站交互，额外获得 "+Bounty+" 魂灰";
        Txt(797,627,460,32,council?note:"地图开启时战斗继续    ·    Esc 收起",15,Steel);
    }
    void Navigate(){
        V p=new V(1154,126);
        Fill(1047,19,214,252,A(Black,.74f));
        const float ratio=93f/Radius;
        Seal(p,96,A(Steel,.58f),64);
        Seal(p+CenterOfStorm*ratio,Safe*ratio,Blue,62);
        foreach(var s in sites)if(!s.done||s.type==Altar){
            V q=p+s.p*ratio;if(s.type==CounterType)Seal(q,5,Gold,6);Fill(q.x-2,q.y-2,4,4,SiteColor(s));
        }
        V h=p+hero*ratio;
        if(lost>0)Center(p.x+grave.x*ratio,p.y+grave.y*ratio,"墓",13,Blue);
        Center(p.x+focus.x*ratio,p.y+focus.y*ratio,"钟",13,Coral);
        Site next=Target();
        bool retreat=Outside(hero)||Second>0;
        V dest=retreat||next==null?focus:next.p;
        V goal=p+dest*ratio;
        Stroke(h,goal,1.4f,Gold);Seal(goal,6,Gold,4);
        Fill(h.x-3,h.y-3,6,6,Color.white);
        V d=dest-hero;
        string name=retreat||next==null?"夜战钟楼":(route.Count>0?"标记 · ":"附近 · ")+Place[next.type];
        Center(p.x,245,name+"   "+CeilToInt(d.magnitude/274)+" 秒",15,Gold);
        if(d.magnitude>332){
            V unit=Proj(d).normalized;V z=ScreenPos(hero)+unit*174;
            Arrow(z,unit,Gold,13);
            if(retreat&&next!=null&&route.Count>0)
                Arrow(ScreenPos(hero)+Proj(next.p-hero).normalized*144,Proj(next.p-hero),Ivory,9);
        }
    }
}
