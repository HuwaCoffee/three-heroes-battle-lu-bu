using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    [System.Serializable]
    sealed class FireTuning {
        [Header("踏火 · 世界距离与秒")]
        [Range(1,6)] public float duration=3;
        [Min(48)] public float radius=116;
        [Min(1)] public float crossing=26, impact=15, pulse=8;
        [Range(.2f,1)] public float interval=.43f;
        [Range(.25f,1)] public float trailLife=.69f;
        [Header("回燃 · 再按冲刺，折返一次")]
        [Range(.25f,.85f)] public float window=.57f;
        [Range(1300,2900)] public float returnSpeed=1850;
        [Range(.05f,.45f)] public float refund=.26f;
        [Range(.27f,.6f),Tooltip("连续冲刺之间的最小间隔，回燃的折返不受此限制。")] public float recovery=.45f;
        [Header("焚影 · 环绕、分裂与收束")]
        [Min(12)] public float orbit=102;
        [Range(1,10)] public float spin=4.4f;
        [Min(1)] public float forkHit=21, echo=26, flare=32, sun=37, resonate=18;
        [Range(.1f,1)] public float temper=.45f;
    }
    [SerializeField,Header("焚影 · 火焰位移")] private FireTuning firePath=new FireTuning();
    enum PathNode { Step, Orbit, Fork, Flow, Echo, Finisher, Brand, Spread }
    const int PathLimit=5;
    static readonly string[] EmberNames={"回燃","炎轮","裂焰","余烬复苏","烈焰回响","烈日坠落","灼心","薪火相传"};
    string EmberRule(PathNode e)=>e switch {
        PathNode.Step=>"冲刺或追击命中后，"+firePath.window.ToString("0.##")+" 秒内\n再按空格，沿原路折返一次",
        PathNode.Orbit=>"新火环绕身旋转，跟随移动\n最多三环，贴身持续灼烧",
        PathNode.Fork=>"每次落地向左右甩出小火轮\n沿途贯穿，适合横扫敌阵",
        PathNode.Flow=>"冲过旧环，冲刺冷却减 "+firePath.refund.ToString("0.##")+" 秒\n同一段位移只返还一次",
        PathNode.Echo=>"穿过旧环，将其依次引爆\n折返也能触发，火环保留",
        PathNode.Finisher=>"J 重击命中，收束附近火环\n向命中点坠落，环越多爆发越强",
        PathNode.Brand=>"火环持续灼烧同一敌人\n每三次灼烧在其身上引爆",
        _=>"在火环中击杀敌人留下余火\n余火独立灼烧，不会再次传火"
    };
    static readonly PathNode[][] NodePools={
        new[]{PathNode.Finisher,PathNode.Fork,PathNode.Echo,PathNode.Brand,PathNode.Step,PathNode.Orbit,PathNode.Flow,PathNode.Spread},
        new[]{PathNode.Step,PathNode.Flow,PathNode.Orbit,PathNode.Echo,PathNode.Fork,PathNode.Finisher,PathNode.Brand,PathNode.Spread},
        new[]{PathNode.Orbit,PathNode.Brand,PathNode.Spread,PathNode.Echo,PathNode.Fork,PathNode.Finisher,PathNode.Step,PathNode.Flow},
        new[]{PathNode.Echo,PathNode.Finisher,PathNode.Flow,PathNode.Step,PathNode.Orbit,PathNode.Fork,PathNode.Brand,PathNode.Spread},
        new[]{PathNode.Step,PathNode.Orbit,PathNode.Fork}
    };
    readonly PathNode[] _pathCards=new PathNode[3],_pathBuild=new PathNode[PathLimit];
    int _pathCount,_pathBits,_pathPicked=-1;
    bool _pathOffer;
    string _rewardSite;
    float _fireDamage;
    int _fireTurns,_fireBursts,_firePeak;
    bool Burning=>_emberRoute&&(Attuned(0,1)||_pathCount>0||forges>0||_forgeBells>0);
    bool Learned(PathNode e)=>(_pathBits&(1<<(int)e))!=0;
    float FireDuration=>firePath.duration+firePath.temper*(Min(forges,2)+_forgeBells);
    void ResetPath(){
        _emberRoute=_chooseEmbers;_practicePath=false;_styleDamage=0;_styleCasts=0;
        _pathBits=_pathCount=_fireTurns=_firePeak=_fireBursts=0;
        _pathOffer=false;_pathPicked=-1;_fireDamage=0;_rewardSite=null;
    }
    void LearnNode(PathNode e){
        if(Learned(e)||_pathCount>=PathLimit)return;
        _pathBuild[_pathCount++]=e;_pathBits|=1<<(int)e;
    }
    // The map, the drop marker and the cards read the same remaining pool.
    bool GrowthSite(Site s)=>s!=null&&!s.done&&s.type<=Keep&&CanGrow;
    PathNode SiteNode(Site s,int index){
        int group=_pathCount==0?4:s==null||s.type==Keep?3:s.type;
        foreach(PathNode e in NodePools[group])if(!Learned(e)&&index--==0)return e;
        throw new System.InvalidOperationException("Incomplete fire pool");
    }
    void OfferNodes(Site s,bool dawnReward=false){
        Offer(s==null?-1:s.theme,dawnReward);
        if(!CanGrow)return;
        _pathOffer=true;
        _rewardSite=s==null?"第一夜凯旋":s.name;
        for(int i=0;i<3;i++)_pathCards[i]=SiteNode(s,i);
    }
    string ConfirmNode(string message){
        if(!_pathOffer||_pathPicked<0)return message;
        PathNode e=_pathCards[_pathPicked];
        int relic=cards[_pathPicked];
        if(_pathCount==0&&!_training){
            _newNode=e;
            _newRelic=relic>=0&&Has(relic)?relic:-1;
        }
        LearnNode(e);
        _pathOffer=false;_pathPicked=-1;
        return "强化「"+NodeName(e)+"」  +  "+message+(MasterArt&&_pathCount==3?"    ·    R 觉醒":"");
    }
    string PathList(){
        if(!OnPath)return "";
        string line=Burning?"踏火":PathTitle;
        for(int i=0;i<_pathCount;i++)line+="  ·  "+NodeName(_pathBuild[i]);
        return line;
    }
    string SitePreview(Site s){
        if(s==null||s.done)return "";
        if(s.type==Forge&&forges<2)return _emberRoute?"火环持续 +"+firePath.temper.ToString("0.##")+" 秒":PathTitle+"  ·  伤害额外 +"+Percent(vigils.temperBonus);
        return GrowthSite(s)?PathTitle+"    "+NodeName(SiteNode(s,0))+"  /  "+NodeName(SiteNode(s,1))+"  /  "+NodeName(SiteNode(s,2)):"";
    }
    // A direct, safe stop near the bell can still improve the current build.
    Site NodeSource(PathNode wanted,bool safe){
        if(Learned(wanted)||_pathCount==0||_pathCount>=PathLimit)return null;
        Site found=null;float best=float.MaxValue;
        foreach(var site in sites){
            if(!GrowthSite(site)||Outside(site.p))continue;
            if(SiteNode(site,0)!=wanted&&SiteNode(site,1)!=wanted&&SiteNode(site,2)!=wanted)continue;
            float seconds=(site.Goal-hero).magnitude/RunSpeed+site.Budget;
            if(seconds>=best)continue;
            if(safe){
                // Share the same obstacle and storm checks as the normal recommended detour.
                float t=elapsed;
                if(!ArriveSafely(hero,site.Goal,ref t))continue;
                t+=site.Budget;
                if(t+12>=ClosingTime(site.Goal)||!ArriveSafely(site.Goal,focus,ref t)||t+12>=TimeLimit)continue;
            }
            found=site;best=seconds;
        }
        return found;
    }
    float PathPriority(Site s){
        if(GrowthSite(s))return Learned(PathNode.Step)&&Learned(PathNode.Orbit)?16:
            SiteNode(s,0)==PathNode.Step||SiteNode(s,0)==PathNode.Orbit?35:18;
        return s.type==Forge&&forges<2?12:0;
    }
}
