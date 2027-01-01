using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Road units use site zero for combat, but keep their own identity and HP
    // until nightfall. Streaming out is neither a kill nor a reroll.
    sealed class RoadBand {
        public V home,axis;
        public int count,convoy=-1,dead;
        public bool archer,loaded;
        public readonly V[] posts=new V[6];
        public readonly float[] health=new float[6];
        public bool Cleared=>dead==(1<<count)-1;
        public int Kind(int slot)=>slot==0&&convoy>=0?3:archer&&slot==count-1?2:1;
    }

    // Keep a safe ring around every shop and clearing. Place the three second-day
    // escorts first, one per region, so even a clean sweep has new destinations.
    void WildRoadDay(){
        var w=wild;var cfg=w.tuning;
        w.patrols.Clear();System.Array.Clear(w.convoys,0,w.convoys.Length);
        bool late=w.phase==2;
        int limit=late?cfg.secondPatrols:cfg.firstPatrols;
        var draw=new System.Random(StockSeed(w.seed,57,w.phase));
        var roads=new int[WildRoads.Length-1]; // Leave the landing road open.
        for(int i=0;i<roads.Length;i++){
            int j=draw.Next(i+1);roads[i]=roads[j];roads[j]=i+1;
        }
        var taken=new bool[WildRoads.Length];
        bool Post(int lane,int convoy){
            if(taken[lane])return false;
            float t=.5f+((lane+w.seed)%3-1)*.045f;
            V p=WCurve(lane,t);
            if(convoy>=0&&(p.x< -83?0:p.x>83?2:1)!=convoy)return false;
            if(OnIce(p)||(p-WildBound(p)).sqrMagnitude>.08f)return false;
            foreach(var site in Isles)if((p-site.p).sqrMagnitude<29*29)return false;
            foreach(var other in w.patrols)if((other.home-p).sqrMagnitude<42*42)return false;
            V axis=(WCurve(lane,t+.035f)-WCurve(lane,t-.035f)).normalized;
            if(axis.sqrMagnitude<.9f||WildBlocked(p-axis*3.6f,p+axis*3.6f))return false;
            var b=new RoadBand{home=p,axis=axis,convoy=convoy,
                count=convoy>=0?6:late?5:4,archer=convoy>=0||(lane&1)==0};
            V flank=V.Cross(Y,axis);
            b.posts[0]=p;
            int placed=1;
            for(int k=0;k<18&&placed<b.count;k++){
                int row=k/3;
                V test=p+axis*((row%2==0?1:-1)*(1.86f+row/2*1.42f))+flank*((k%3-1)*1.43f);
                if(OnIce(test)||Abs(Floor41(test)-Floor41(p))>1.1f||
                    (test-WildBound(test)).sqrMagnitude>.08f||WildBlocked(p,test))continue;
                b.posts[placed++]=test;
            }
            if(placed!=b.count)return false;
            if(convoy>=0)w.convoys[convoy]=p;
            w.patrols.Add(b);taken[lane]=true;
            return true;
        }
        if(late)for(int i=0;i<w.convoys.Length;i++)foreach(int lane in roads)if(Post(lane,i))break;
        // Cover each third before filling the other roads; do not cluster at one edge.
        for(int area=0;area<3&&w.patrols.Count<limit;area++){
            int quota=limit/4-(late?1:0);
            foreach(int lane in roads){
                if(quota<=0||w.patrols.Count>=limit)break;
                V p=WCurve(lane,.5f);
                if((p.x< -83?0:p.x>83?2:1)==area&&Post(lane,-1))quota--;
            }
        }
        foreach(int lane in roads){
            if(w.patrols.Count>=limit)break;
            Post(lane,-1);
        }
    }
    void RoadUnload(RoadBand band){
        for(int j=mob.Count-1;j>=0;j--){
            Unit e=mob[j];if(e.road!=band||e.hp<=0)continue;
            band.health[e.roadSlot]=e.hp/e.max;WildRemove(e);
        }
        band.loaded=false;
    }
    void PassPatrol41(){
        foreach(var band in wild.patrols){
            if(band.Cleared)continue;
            float nearest=WildDistance(band.home,out _);
            if(band.loaded){
                if(nearest>36)RoadUnload(band);
                continue;
            }
            // Allow room for simultaneous camps and summons in split parties.
            // Decline new incidental fights while players race back to the circle.
            if(nearest>24||band.convoy<0&&wild.left<80)continue;
            int need=0;
            for(int i=0;i<band.count;i++)if((band.dead&(1<<i))==0)need++;
            if(mob.Count+need>(band.convoy>=0?30:18))continue;
            for(int i=0;i<band.count;i++){
                if((band.dead&(1<<i))!=0)continue;
                bool captain=band.convoy>=0&&i==0;
                int kind=band.Kind(i);
                float scale=band.convoy>=0?1.46f:wild.phase==2?1.12f:.84f;
                var e=WildSpawn(0,kind,band.posts[i],captain?wild.tuning.paymasterHP:RoundToInt(enemies[kind].hp*scale));
                if(e==null){RoadUnload(band);break;}
                band.loaded=true;e.road=band;e.roadSlot=i;e.paymaster=captain;
                e.cool=1.1f+i*.13f;
                if(band.health[i]>0)e.hp=e.max*band.health[i];
            }
        }
    }
    void RoadKill(Unit fallen){
        var band=fallen.road;int slot=fallen.roadSlot;
        if((band.dead&(1<<slot))!=0)return;
        band.dead|=1<<slot;
        bool bounty=fallen.paymaster;
        if(!bounty&&(band.convoy>=0||!band.Cleared))return;
        if(bounty){
            wild.convoys[band.convoy]=V.zero;
            for(int i=0;i<wild.pins.Length;i++)if(wild.ages[i]>0&&Dist(wild.pins[i],band.home)<1){
                wild.ages[i]=0;wild.pins[i]=V.zero;
            }
        }
        int coins=wild.tuning.convoyCoins;
        for(int j=0;j<TargetCount;j++){
            var ally=WildPlayer(j);if(ally?.h==null||Dist(ally.h.p,fallen.p)>36)continue;
            int earned=ally.WildEarn(bounty?42:wild.phase==2?16:10);
            if(!bounty){
                if(earned>0)ally.Popup(fallen.p+Y*2.2f,"+"+earned+" 经验",gold,false);
                continue;
            }
            bool potion=ally.wh.pots<ally.wh.maxPots;
            if(potion)ally.wh.pots++;
            ally.Gear.cash+=coins;ally.Gear.earned+=coins;
            ally.Popup(ally.h.p+Y*2.9f,"+"+coins+" C",gold,true);
            ally.Tell("截获军饷   +"+coins+" C"+(potion?"   药瓶 +1":"")+WildGain(earned),2,2.6f);
        }
        if(!bounty)return;
        Ring(fallen.p,3.2f,gold,.7f);Impact(fallen.p,gold,.23f);
        PlayFrom("CoinPay",fallen.p,.77f,.93f);
    }
    bool RoadGuard41(Unit u,float dt){
        var band=u.road;
        if(band==null||u.wait>0)return false;
        float d=WildDistance(u.p,out var player);
        if(player!=null&&d<(u.cycle==0&&u.hp>=u.max?7.6f:12)&&Dist(player.h.p,band.home)<14&&
           Dist(u.p,band.home)<13&&!WildBlocked(u.p,player.h.p)){
            u.cycle=1;return false;
        }
        if(u.act!=0&&d<12)return false;
        u.act=0;u.cycle=0;u.v=V.zero;
        V goal=u.post41+band.axis*Sin(wild.elapsed*.56f)*3.4f;
        V dir=WildApproach(u.p,goal);
        if(dir.sqrMagnitude>.01f)u.d=PlanarTurn(u.d,dir,dt*5);
        u.Walk(dt,dir*Min(1.7f,Dist(goal,u.p)*3));u.p=WildBound(u.p);
        return true;
    }
}
