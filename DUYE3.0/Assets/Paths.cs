using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    readonly bool[] walk=new bool[Side*Side],vault=new bool[Side*Side];
    bool[] Floor=>Final?vault:walk;
    readonly int[] seenAt=new int[Side*Side],closedAt=new int[Side*Side],parentCell=new int[Side*Side],costs=new int[Side*Side];
    readonly List<(int cell,int cost)> frontier=new List<(int,int)>(4096);
    static readonly int[] steps={1,-1,Side,-Side,Side+1,Side-1,1-Side,-Side-1};
    int epoch;
    void PrepareGrid(){
        for(int i=0;i<walk.Length;i++){
            V p=Cell(i);
            walk[i]=terrain[i].floor;
            foreach(V center in spansAt){
                V d=p-center;
                if(Abs(d.y)<205&&Abs(d.x)>255&&Abs(d.x)<605)walk[i]=false;
            }
            vault[i]=(Abs(p.x)<1900&&Abs(p.y)<860)||(Abs(p.x)<715&&Abs(p.y)<1300);
        }
        foreach(var prop in structures){
            if(prop.solid==V.zero)continue;
            V r=prop.solid+new V(18,18);
            for(int y=G(prop.p.y-r.y);y<=G(prop.p.y+r.y);y++)
            for(int x=G(prop.p.x-r.x);x<=G(prop.p.x+r.x);x++)
                (prop.final?vault:walk)[Index(x,y)]=false;
        }
    }
    bool OpenAt(V p)=>Abs(p.x)<19000&&Abs(p.y)<19000&&Floor[Id(p)];
    V Stand(V p){
        if(OpenAt(p))return p;
        for(int r=1;r<=60;r++)for(int i=0;i<r*8;i++){
            V sample=Cell(Id(p+Dir(i*PI/(r*4))*Pitch*r));
            if(OpenAt(sample))return sample;
        }
        return Final?V.zero:points["P"].Pos;
    }
    bool Visible(V a,V b){
        // Walk every crossed cell. Fixed-distance samples missed thin slices of a
        // corner, so auto-aim could see a target that the actual projectile could not.
        if(!OpenAt(a)||!OpenAt(b))return false;
        int x=G(a.x),y=G(a.y),ex=G(b.x),ey=G(b.y);
        int sx=x<ex?1:-1,sy=y<ey?1:-1;
        float dx=Abs(b.x-a.x),dy=Abs(b.y-a.y);
        float tx=((x-Half)*Pitch+sx*Pitch*.5f-a.x)*sx*dy;
        float ty=((y-Half)*Pitch+sy*Pitch*.5f-a.y)*sy*dx;
        var floor=Floor;
        while(x!=ex||y!=ey){
            if(x!=ex&&y!=ey&&tx==ty){
                if(!floor[Index(x+sx,y)]||!floor[Index(x,y+sy)])return false;
                x+=sx;y+=sy;tx+=Pitch*dy;ty+=Pitch*dx;
            }else if(x!=ex&&(y==ey||tx<ty)){
                x+=sx;tx+=Pitch*dy;
            }else{
                y+=sy;ty+=Pitch*dx;
            }
            if(!floor[Index(x,y)])return false;
        }
        return true;
    }
    bool CanHit(Enemy e)=>!onBridge&&Visible(hero,e.p);
    bool Pass(V p,V q,bool top){
        if(top)return Abs(q.y-SpanCenter.y)<141&&Abs(q.x-SpanCenter.x)<1630;
        return OpenAt(q)&&Abs(Surface(q)-Surface(p))<38;
    }
    V Slide(V p,V delta,bool top=false){
        int n=Max(1,CeilToInt(delta.magnitude/18));
        delta/=n;
        for(int j=0;j<n;j++){
            if(Pass(p,p+delta,top))p+=delta;
            else {
                V side=new V(delta.x,0);
                if(Pass(p,p+side,top))p+=side;
                side=new V(0,delta.y);
                if(Pass(p,p+side,top))p+=side;
            }
        }
        return p;
    }
    void Travel(V delta){
        if(!Final&&!onBridge)for(int k=0;k<spansAt.Length;k++){
            V d=hero-spansAt[k];
            if(Abs(d.x)<1460||Abs(d.x)>1550||Abs(d.y)>=130||d.x*delta.x>=0)continue;
            spanIndex=k;onBridge=true;navRefresh=0;break;
        }
        hero=Slide(hero,delta,onBridge);
        if(onBridge){
            float lane=Lerp(42,140,Smooth((Abs(hero.x-SpanCenter.x)-930)/530));
            hero.y=Clamp(hero.y,SpanCenter.y-lane,SpanCenter.y+lane);
        }
        if(onBridge&&Abs(hero.x-SpanCenter.x)>1540&&(hero.x-SpanCenter.x)*delta.x>0){
            onBridge=false;navRefresh=0;
        }
    }
    void Push(int cell,int cost){
        int i=frontier.Count;frontier.Add((cell,cost));
        while(i>0){
            int p=(i-1)/2;if(frontier[p].cost<=cost)break;
            frontier[i]=frontier[p];i=p;
        }
        frontier[i]=(cell,cost);
    }
    int Pop(){
        int c=frontier[0].cell,n=frontier.Count-1;
        var tail=frontier[n];frontier.RemoveAt(n);if(n==0)return c;
        int i=0;
        while(i*2+1<n){
            int k=i*2+1;if(k+1<n&&frontier[k+1].cost<frontier[k].cost)k++;
            if(frontier[k].cost>=tail.cost)break;
            frontier[i]=frontier[k];i=k;
        }
        frontier[i]=tail;return c;
    }
    // Same passability for route previews, enemy pathing and player movement.
    bool Path(V a,V b,List<V> line){
        line.Clear();if(!OpenAt(a)||!OpenAt(b))return false;
        if(Visible(a,b)){line.Add(b);return true;}
        int start=Id(a),end=Id(b);var open=Floor;
        epoch++;frontier.Clear();Push(start,0);costs[start]=0;seenAt[start]=epoch;
        while(frontier.Count>0){
            int cur=Pop();if(closedAt[cur]==epoch)continue;
            closedAt[cur]=epoch;
            if(cur==end){
                for(int c=end;c!=start;c=parentCell[c])line.Add(Cell(c));
                line.Reverse();line.Add(b);
                int write=0;
                for(int i=0;i<line.Count;){
                    int j=i;
                    while(j+1<line.Count&&j-i<18&&Visible(a,line[j+1]))j++;
                    a=line[j];line[write++]=a;i=j+1;
                }
                line.RemoveRange(write,line.Count-write);return true;
            }
            for(int k=0;k<8;k++){
                int n=cur+steps[k];
                if(!open[n]||closedAt[n]==epoch)continue;
                if(k>=4){
                    int sx=n%Side-cur%Side;
                    if(!open[cur+sx]||!open[n-sx])continue;
                }
                int price=costs[cur]+(k<4?10:14);
                if(!Final&&terrain[n].paving<.2f)price+=2;
                if(seenAt[n]==epoch&&costs[n]<=price)continue;
                parentCell[n]=cur;costs[n]=price;seenAt[n]=epoch;
                int dx=Abs(n%Side-end%Side),dy=Abs(n/Side-end/Side);
                Push(n,price+10*Max(dx,dy)+4*Min(dx,dy));
            }
        }
        return false;
    }
    static float PathLength(V a,List<V> line){
        float d=0;foreach(var q in line){d+=(q-a).magnitude;a=q;}return d;
    }
    V Next(V a,V b,List<V> line){
        if(Visible(a,b))return b;
        while(line.Count>0&&(line[0]-a).sqrMagnitude<26*26)line.RemoveAt(0);
        if(line.Count==0||(line[line.Count-1]-b).sqrMagnitude>310*310||!Visible(a,line[0]))Path(a,b,line);
        if(line.Count>1&&Visible(a,line[1]))line.RemoveAt(0);
        return line.Count>0?line[0]:a;
    }
    readonly List<V> marchLine=new List<V>();
    bool Directions(V start,V end,bool fromDeck,List<V> line){
        if(!fromDeck)return Path(start,end,line);
        V exit=SpanCenter+V.right*(end.x<SpanCenter.x?-1600:1600);
        if(!Path(exit,end,line))return false;
        line.Insert(0,exit);return true;
    }
    V aimPoint;
    float navRefresh;
    // Early arrivals can use the remaining daylight. Keep player pins and the storm arrow intact.
    Site sideTrip;
    int tripSeconds;
    float reviewAt;
    readonly List<V> tripLine=new List<V>();
    bool ArriveSafely(V start,V end,ref float t){
        if(!Path(start,end,tripLine))return false;
        foreach(var p in tripLine){
            t+=(p-start).magnitude/RunSpeed;
            if(t+12>=ClosingTime(p))return false;
            start=p;
        }
        return true;
    }
    string _detourReason;
    string DetourResult=>marker!=null?"pin":health<=life*.45f?"low_hp":sideTrip!=null?sideTrip.key:_detourReason;
    void SuggestStop(){
        if(quick||onBridge||elapsed<SettledAt||clock<40||(hero-focus).sqrMagnitude>2600*2600||Outside(hero)){
            _detourReason=quick?"short":onBridge?"bridge":elapsed<SettledAt?"early":clock<40?"late":Outside(hero)?"rain":"far";
            sideTrip=null;return;
        }
        if(sideTrip!=null&&(sideTrip.done||Outside(sideTrip.p)||clock<tripSeconds+8)){sideTrip=null;_detourReason="expired";}
        if(elapsed<reviewAt)return;
        reviewAt=elapsed+2.5f;sideTrip=null;
        int considered=0,late=0,outbound=0,back=0;
        float best=float.MaxValue;
        foreach(var s in sites){
            if(s.done||Outside(s.p)||s.type==Altar)continue;
            considered++;
            float travel=((s.Goal-hero).magnitude+(s.Goal-focus).magnitude)/RunSpeed;
            if(travel+s.Budget+12>clock){late++;continue;}
            float time=elapsed;
            if(!ArriveSafely(hero,s.Goal,ref time)){outbound++;continue;}
            time+=s.Budget;
            if(time+12>=ClosingTime(s.Goal)||!ArriveSafely(s.Goal,focus,ref time)){back++;continue;}
            float score=time-elapsed-PathPriority(s);
            if(time-elapsed+12>=clock){late++;continue;}
            if(score>=best)continue;
            best=score;sideTrip=s;tripSeconds=CeilToInt(time-elapsed);
        }
        _detourReason=considered==0?"no_open_site":back>0?"return_unsafe":outbound>0?"outbound_unsafe":late>0?"budget":"none";
    }
    void Guide(float dt){
        navRefresh-=dt;
        if(navRefresh>0)return;
        navRefresh=.27f;
        SuggestStop();
        var site=Target();
        bool retreat=Outside(hero)||Second>0;
        if(RoadHint(site,out var routeGoal)){
            aimPoint=routeGoal;
            Directions(hero,aimPoint,onBridge,marchLine);
            return;
        }
        if(!retreat&&marker==null&&(site==null||!site.active&&!GrowthSite(site))){
            marchLine.Clear();aimPoint=hero;return;
        }
        aimPoint=retreat||site==null?focus:site.Goal;
        if(!onBridge&&site!=null&&site.active&&aimPoint!=focus&&(hero-site.Goal).sqrMagnitude<1800*1800){
            float closest=float.MaxValue;
            foreach(var e in mobs)if(e.site==site&&e.objective&&e.hp>0){
                float d=(hero-e.p).sqrMagnitude;
                if(d<closest){closest=d;aimPoint=e.p;}
            }
        }
        Directions(hero,aimPoint,onBridge,marchLine);
    }
}
