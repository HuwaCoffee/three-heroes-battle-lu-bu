using UnityEngine;
using System.Collections.Generic;
using V = UnityEngine.Vector3;

public partial class Ash
{
    // Indices are stable network ids. South is negative Z. Distances are in metres.
    sealed class WildSite {
        public readonly string id,name,type,desc;
        public readonly V p;
        public readonly int[] links;
        public WildSite(string id,string name,string type,string desc,float x,float z,params int[] links){
            this.id=id;this.name=name;this.type=type;this.desc=desc;p=new V(x,0,z);this.links=links;
        }
    }
    static readonly WildSite[] Isles={
        new("s","白帆渡","spawn","渡口行商 · 每趟六件现货",0,-211,1),
        new("p","渡口哨营","camp","近岸巡逻队，经验与药品",0,-169,0,2,12,24),
        new("a","松林教堂","church","药品上限与休整",-92,-142,1,3,29,12),
        new("b","猎户营","camp","木栅与近卫，经验与药品",-185,-139,2,4,5),
        new("c","雷神殿","shrine","雷系赐福，适合高频普攻",-235,-57,3,5,6),
        new("d","西望塔","tower","揭示林地营地与军团长情报",-157,-19,3,4,17,13,29),
        new("e","盾卫营","elite","重盾卫，额外经验",-241,44,4,17,7),
        new("f","冰神殿","shrine","冰系赐福",-236,148,6,8,9),
        new("g","吊桥营","camp","要塞侧门，经验与药品",-155,107,7,17,9,11),
        new("h","黑铁要塞","fort","击败军团长，削减第一夜援军",-124,186,7,8,10,11),
        new("i","北铸坊","forge","清场得赏金，北部绕行点",-27,175,9,11,14,19),
        new("j","战神殿","shrine","战系赐福，暴击与流血",-70,106,8,9,10,13,14),
        new("k","南望塔","tower","揭示内环工坊和两侧道路",0,-94,1,2,29,15,16,24),
        new("l","断桥工坊","forge","清场得赏金，西路和中路交汇",-85,20,5,17,11,29,15,14),
        new("m","石庭教堂","church","补给，提升药品上限",3,89,10,11,13,15,18,30),
        new("n","中央钟楼","bell","补给与守夜候选地",0,11,12,13,14,18,21,16),
        new("o","河湾营","camp","河边巡逻队，经验与药品",76,-40,21,15,26,12,24),
        new("q","军械营","elite","执锤精英，额外经验",-173,41,5,6,8,13),
        new("r","守护神殿","shrine","守护系赐福，护盾与减伤",83,73,14,30,20,21,15),
        new("t","巨兽巢","beast","击败巨兽，削减最终决战的落印",61,187,10,28,30),
        new("u","熔岩祭坛","altar","击败祭司，削弱两夜落火，火系赐福",170,149,28,30,18,27,23),
        new("v","东望塔","tower","揭示矿区和火祭司情报",150,18,18,15,23,16,22),
        new("w","东铸坊","forge","清场得赏金，东线备选",219,-34,21,26,31,23),
        new("x","灰岩教堂","church","补给，提升药品上限",232,64,20,27,21,22),
        new("y","火神殿","shrine","火系赐福，燃烧与爆发",93,-130,1,16,12,26,25),
        new("z","矿工营","camp","矿车巡逻队，经验与药品",192,-151,24,31,26),
        new("aa","监工营","elite","监工与远程守卫，额外经验",162,-77,16,24,25,22,31),
        new("ab","毒神殿","shrine","毒系赐福",247,171,20,23),
        new("ac","火铳营","elite","高地弩手，额外经验",137,207,19,20),
        new("ad","木栅营","camp","林口守军，经验与药品",-89,-63,2,5,12,13),
        new("ae","灰炉营","camp","熔炉小径，经验与药品",91,136,14,19,18,20),
        new("af","石场营","camp","采石场，经验与药品",252,-100,25,26,22),
    };
    static readonly (int a,int b,float bend)[] WildRoads={
        (0,1,1),(1,2,5),(1,12,-5),(1,24,-5),(2,3,-7),(2,29,5),(2,12,-5),
        (3,4,6),(3,5,7),(4,5,-6),(4,6,-8),(5,17,-4),(5,13,-4),(5,29,-3),
        (6,17,-5),(6,7,4),(7,8,3),(7,9,-9),(17,8,-6),(17,13,-6),(8,9,-6),
        (8,11,-4),(9,10,-7),(9,11,5),(10,11,-4),(10,14,5),(10,19,-6),(11,13,7),
        (11,14,-3),(12,29,6),(12,15,8),(29,13,7),(13,15,-6),(13,14,4),(14,15,4),
        (14,18,-4),(14,30,6),(19,28,-6),(19,30,3),(28,20,-4),(30,18,6),(30,20,-4),
        (20,18,7),(20,27,-6),(20,23,-4),(27,23,-6),(18,21,-6),(18,15,-7),(21,15,6),
        (21,23,-4),(21,16,-5),(16,15,-3),(21,22,-7),(16,26,5),(16,12,2),(16,24,5),
        (12,24,-6),(24,26,-3),(24,25,6),(25,31,-4),(26,25,-5),(26,22,2),(26,31,4),
        (31,22,-4),(22,23,4),
    };
    static readonly V WildFinal=new V(0,0,350);
    sealed class WildHero {
        public readonly PortVoyage port=new();
        public readonly DawnKit gear;
        public ulong paidSites;
        public uint paidRaids;
        public WildHero(int hero){port.hero=hero;gear=new DawnKit(hero);}
        public int level=1,xp,pots=3,maxPots=3,spent,source=-1;
        public ulong taken,visited;
        public float drink;
        public float travelRamp;
        public bool travelBlocked;
        public int offerSerial;
        public Dictionary<int,List<int>> drafts=new();
    }
    [System.Serializable] sealed class WildTuning {
        public int firstDaySeconds,secondDaySeconds,preparationSeconds;
        // One row per daylight contraction. Durations scale with each day's clock.
        public MistRule[] mistRounds;
        public int firstCampHP,campHP,forgeHP,eliteHP,shrineHP,fortHP,altarHP,beastHP,raidHP;
        public int knightHP,priestHP,kingHP,soloDamagePercent;
        public int wardSeconds,wardReductionPercent;
        public int travelSpeedPercent,openingDamagePercent;
        public float dodgeOpeningSeconds,bannerOpeningSeconds;
        public int vanguardCount,sweepDamagePercent,nightCounterPercent;
        public int firstPatrols,secondPatrols,paymasterHP,convoyCoins;
        public int firstXPPercent,firstVeteranPercent,firstExpertPercent,secondExpertPercent;
        public float sweepRadius,nightCounterSeconds;
        // Allow an existing expedition tuning file to keep its other overrides.
        public void MigrateTravelAndCombat(){
            if(mistRounds==null)mistRounds=MistRule.Standard();
            if(travelSpeedPercent==0)travelSpeedPercent=155;
            if(openingDamagePercent==0)openingDamagePercent=60;
            if(dodgeOpeningSeconds==0)dodgeOpeningSeconds=2.4f;
            if(bannerOpeningSeconds==0)bannerOpeningSeconds=4f;
            if(vanguardCount==0)vanguardCount=6;
            if(firstPatrols==0)firstPatrols=18;
            if(secondPatrols==0)secondPatrols=24;
            if(paymasterHP==0)paymasterHP=2520;
            if(convoyCoins==0)convoyCoins=20;
            if(firstXPPercent==0)firstXPPercent=90;
            if(firstVeteranPercent==0)firstVeteranPercent=52;
            if(firstExpertPercent==0)firstExpertPercent=24;
            if(secondExpertPercent==0)secondExpertPercent=80;
            if(sweepDamagePercent==0)sweepDamagePercent=72;
            if(sweepRadius==0)sweepRadius=3.15f;
            if(nightCounterSeconds==0)nightCounterSeconds=1.9f;
            if(nightCounterPercent==0)nightCounterPercent=40;
        }
        public bool Valid() => MistRule.Valid(mistRounds)&&firstDaySeconds>=240 && secondDaySeconds>=240 &&
            firstPatrols>=1&&firstPatrols<=30&&secondPatrols>=3&&secondPatrols<=30&&
            paymasterHP>0&&paymasterHP<=50000&&convoyCoins>0&&convoyCoins<=200&&
            firstXPPercent>0&&firstXPPercent<=150&&firstVeteranPercent>0&&firstVeteranPercent<=150&&
            firstExpertPercent>0&&firstExpertPercent<=150&&secondExpertPercent>0&&secondExpertPercent<=150&&
            vanguardCount>0&&vanguardCount<=7&&sweepDamagePercent>0&&sweepDamagePercent<=120&&
            sweepRadius>=1&&sweepRadius<=5&&nightCounterSeconds>=.5f&&nightCounterSeconds<=5&&
            nightCounterPercent>0&&nightCounterPercent<=100&&
            travelSpeedPercent>=100 && travelSpeedPercent<=200 && openingDamagePercent>0 && openingDamagePercent<=200 &&
            dodgeOpeningSeconds>=.5f && dodgeOpeningSeconds<=10 && bannerOpeningSeconds>=.5f && bannerOpeningSeconds<=10 &&
            preparationSeconds>=10 && preparationSeconds<=300 &&
            firstCampHP>0 && campHP>0 && forgeHP>0 && eliteHP>0 && shrineHP>0 &&
            fortHP>0 && altarHP>0 && beastHP>0 && raidHP>0 && soloDamagePercent>0 && soloDamagePercent<=200 &&
            knightHP>0 && priestHP>0 && kingHP>0 && kingHP<=500000 &&
            wardSeconds>=1 && wardSeconds<=60 && wardReductionPercent>=0 && wardReductionPercent<=95;
    }
    static WildTuning LoadWildTuning(){
        string path=System.IO.Path.Combine(Application.streamingAssetsPath,"Mistbell.json");
        try {
            var cfg=JsonUtility.FromJson<WildTuning>(System.IO.File.ReadAllText(path));
            cfg?.MigrateTravelAndCombat();
            if(cfg!=null&&cfg.Valid())return cfg;
        } catch(System.Exception ex){Debug.LogWarning(ex.Message);}
        Debug.LogWarning("远征配置不可用，已启用备用数值。");
        var fallback=new WildTuning{firstDaySeconds=480,secondDaySeconds=480,preparationSeconds=45,
            firstCampHP=960,campHP=1910,forgeHP=3240,eliteHP=3780,shrineHP=3420,
            fortHP=8060,altarHP=8600,beastHP=12500,raidHP=4860,soloDamagePercent=74,
            knightHP=20800,priestHP=35400,kingHP=60400,wardSeconds=14,wardReductionPercent=75};
        fallback.MigrateTravelAndCombat();
        return fallback;
    }
    class DawnFloor {
        public int seed;
        public float elapsed;
        public readonly List<DawnStone> stones=new();
        public ushort nextStone;
        public int[] reserves={-1,-1,-1};
    }
    sealed class WildState : DawnFloor {
        public int[] pairs;
        public readonly WildTuning tuning=LoadWildTuning();
        public readonly WildHistory history=new();
        public WildState(){left=tuning.firstDaySeconds;}
        public int phase,guard,players;
        public float left,radius=800,ward;
        public readonly MistCourse course=new();
        public MistFront mist;
        public bool daylight=>phase==0||phase==2;
        public V fogCenter=>phase==5?WildFinal:daylight&&mist.round!=0?mist.center:Isles[guard].p;
        public bool inFog(V p)=>phase!=4&&radius>0&&Dist(p,fogCenter)>radius+FogClearance;
        public bool reveal;
        public uint done,raids,towers,scouted;
        public readonly List<RoadBand> patrols=new();
        // Only actionable convoy positions need to travel over the wire.
        public readonly V[] convoys=new V[3];
        public readonly V[] pins=new V[3],drops=new V[35];
        public readonly float[] ages=new float[3];
        public readonly int[] active=new int[35];
        public readonly float[] retry=new float[35];
        public int pending=-1,gen;
        public float sweep,bleed,waitForExit;
        public bool lastStand;
    }
    WildState wild;
    WildHero wh;
}
