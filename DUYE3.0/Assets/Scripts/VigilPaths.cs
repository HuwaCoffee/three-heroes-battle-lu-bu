using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    [System.Serializable]
    sealed class VigilTuning {
        [Header("长剑   /   风车与劈波")]
        [Min(.3f)] public float whirlSeconds=.53f;
        [Min(40)] public float whirlRadius=151;
        [Min(1)] public float edge=19,rend=30;
        [Header("挽歌   /   余音与共振")]
        [Min(.5f)] public float dirgeSeconds=4.2f;
        [Min(1)] public float refrain=6,chorus=27;
        [Header("寒镜   /   冰屑与碎冰")]
        [Min(1)] public float splinter=22,breakIce=71;
        [Min(.15f)] public float freeze=.72f;
        [Header("鸦刺   /   毒刃与回影")]
        [Min(.8f)] public float venomSeconds=3.8f;
        [Min(1)] public float venom=4,excision=32;
        [Header("猎桩   /   触发半径与爆破")]
        [Range(.1f,1)] public float prime=.28f;
        [Min(45)] public float trip=98;
        [Min(1)] public float shrapnel=68;
        [Header("地图   /   每次淬炼提高流派伤害")]
        [Range(0,.3f)] public float temperBonus=.08f;
    }
    [SerializeField,Header("灰钟 · 职业流派")] private VigilTuning vigils=new VigilTuning();

    // The table preference belongs to the next run. Practice never writes to it.
    bool _chooseEmbers,_emberRoute,_practicePath;
    bool HasGrowth=>_pathCount>0||forges>0||_forgeBells>0||_tier>0;
    bool NativePath=>!_emberRoute&&(_training?_practicePath:HasGrowth);
    bool OnPath=>Burning||NativePath;
    int Tempers=>Min(2,forges)+_forgeBells;
    bool MasterArt=>NativePath&&_pathCount>=3;
    string MasterText=>job switch{
        Job.Knight=>"爆轰后剑势蓄满，下一次重击打出满势剑浪",
        Job.Bard=>"终曲为周围敌人叠满咒音并发动和鸣",
        Job.Mage=>"召唤物落地时冰封近敌并立刻碎冰",
        Job.Rogue=>"飞刃每波叠毒，最后一波引爆范围内的毒层",
        _=>"猎阵同时埋桩，立即引爆附近已有猎桩"
    };
    int GrowthCap=>_emberRoute||_training||day>=2?PathLimit:night?4:3;
    bool CanGrow=>_pathCount<GrowthCap;
    bool BladeTide=>!_emberRoute&&Attuned(0,1);
    string PathTitle=>_emberRoute?"焚影":Styles[(int)job];
    Color WorldStone(Stone stone)=>NativePath?Color.Lerp(StoneTone(stone),PathTint,.69f):StoneTone(stone);
    string PathBond=>job switch{
        Job.Knight=>"主石命中补一层剑势",Job.Bard=>"主石命中附上一重咒音",Job.Mage=>"主石命中给敌人积一层霜",
        Job.Rogue=>"主石命中给敌人叠一层毒",_=>"主石命中在目标脚下补桩"
    };
    void StyleBond(Enemy target){
        if(!NativePath||onBridge||target==null)return;
        if(job==Job.Knight)_force=Min(3,_force+1);
        else if(job==Job.Hunter)PlantPeg(target.p,true);
        else AddVerse(target,1);
    }
    string TemperBenefit=>_emberRoute?"火环持续 "+FireDuration.ToString("0.##")+" 秒":PathTitle+"伤害 +"+Percent(vigils.temperBonus*Tempers);
    Color PathTint=>_emberRoute?FlameGold:StyleInk[(int)job];
    string NativeHint=>Techniques[(int)job];
    static readonly string[] StyleTechniques={
        "拉回轻敌，或牵向重敌与地面\n收钩时蓄一层剑势，落地旋斩",
        "强化五秒，增伤两成并加快横扫\n近敌染上咒音，周围的咒音同时共鸣",
        "消耗 6 法力布阵，击碎阵内积霜\n阵内交替命中火、毒，还可引爆一次",
        "绕背刺击叠毒，按住 J 补刀\n1.65 秒内再按 Q 回影，沿途拔毒",
        "冲刺令敌人露出破绽，受伤提高 25%\n穿过已上弦的猎桩，主动引爆"
    };
    string NodeName(PathNode e)=>_emberRoute?EmberNames[(int)e]:TraitTitle[(int)job][(int)e];
    string NodeRule(PathNode e)=>_emberRoute?EmberRule(e):TraitRule[(int)job][(int)e];
    static readonly string[] Styles={"断潮剑舞","葬钟和鸣","霜镜穿星","鸦毒回刃","缚狼连桩"};
    static readonly string[] Techniques={
        "冲刺接 J 旋斩蓄势，重击送出剑浪",
        "J 留下咒音，击杀传唱，重击令咒音共鸣",
        "法弹叠霜，追击、重击或 Q 击碎寒镜",
        "背刺叠毒，Q 绕背后再按 Q 返身拔毒",
        "冲刺布桩，诱敌引爆或用 Q 穿阵起爆"
    };
    static readonly string[] Cues={
        "空格穿敌、收钩或追击可起舞。按住 J 接重击，消耗最多三层剑势。",
        "击杀带印目标会传唱给近敌。命中三次后重击共鸣，Q 也可直接奏响。",
        "法弹命中积霜，三层冻住轻敌。重击、追击或 Q 可碎掉至少两层霜。",
        "背刺一次叠两层毒。Q 再按 Q 回影收割，重击也能拔除三层以上的毒。",
        "空格在起点埋桩，短暂延迟后触发。Q 穿桩或重击附近敌人可远程引爆。"
    };
    static readonly Color[] StyleInk={Hex(0xf4cb81),Hex(0xb1dec2),Hex(0xa6dbef),Hex(0xc8afdf),Hex(0xf3ab79)};
    static readonly string[][] TraitTitle={
        new[]{"踏浪","铁幕","分潮","借力","返潮","断崖","磨锋","逐阵"},
        new[]{"巡礼","合唱","丧鸟","续曲","复调","终止式","残诗","安魂"},
        new[]{"霜步","薄雾","扇雪","凝息","重棱","透骨","寒星","冰葬"},
        new[]{"掠鸦","蚀骨","双针","逆羽","影债","绞刑","蛇牙","鸦群"},
        new[]{"前哨","铁蒺藜","交叉弩","短弦","连环","攻城","倒刺","围猎"}
    };
    // Each row follows the eight shared map categories. No gameplay uses display strings as keys.
    static readonly string[][] TraitRule={
        new[]{
            "冲刺穿过敌人，额外得一层剑势\n落地立刻旋斩，无需再出刀",
            "旋斩半径扩大三成\n轻敌被持续牵向剑心",
            "重击两侧各分出一道剑浪\n侧浪各造成六成伤害",
            "旋斩首次命中返还冲刺冷却\n并获得 5 点能量",
            "三势劈波后，延时再斩一道\n原路追击，造成七成伤害",
            "每层剑势额外提高劈波伤害\n满势命中时震荡附近敌人",
            "旋斩命中使敌人裂甲 2 秒\n受到的所有伤害提高 25%",
            "旋斩击杀或击中首领时续舞\n每次续舞最多两次"
        },
        new[]{
            "冲刺落地向近敌唱出短歌\n最多三人染上咒音",
            "咒音可在更远处传唱\n每次死亡多传给两人",
            "第三击从左右唤出丧鸟\n各追击一名邻近的敌人",
            "共鸣命中返还 Q 冷却与能量\n每名敌人单独计算",
            "共鸣后原地回响一次\n造成首次伤害的六成",
            "三重咒音共鸣提高七成伤害\n对首领也生效",
            "咒音延长 2 秒并削弱敌人\n其攻击伤害降低 25%",
            "传唱时以尸体为心震荡\n没有邻敌时强化下一次共鸣"
        },
        new[]{
            "冲刺起点与终点留下寒印\n靠近的敌人各积一层霜",
            "碎冰波及更大范围\n同时给附近目标附霜",
            "普通法弹击中时扇射五根冰棱\n每根可穿过两名敌人",
            "碎冰返还 2 法力\n每次缩短 Q 冷却 0.6 秒",
            "碎冰后延时降下第二根冰枪\n命中原处，造成六成伤害",
            "满霜时才碎冰，伤害提高九成\nQ 可提前补上一层霜",
            "普通第一击额外积一层霜\n轻敌冻结时间延长",
            "击杀带霜的敌人迸出六根冰针\n冰针不再触发冰葬"
        },
        new[]{
            "冲刺穿过敌人，留下两层毒\n每名敌人只判定一次",
            "毒层上限由五层升到七层\n每层毒延长 1.5 秒",
            "背刺射出两把毒匕\n穿过侧翼并分别叠毒",
            "每次拔毒返还 Q 冷却\n层数越高返还越多",
            "回影沿途留下延时刀痕\n片刻后再割一次",
            "拔毒时若目标生命低于一半\n拔毒伤害提高八成",
            "影袭与背刺多叠一层毒\n五层以上令敌人裂甲",
            "带毒敌人倒下后，毒雾散向周围\n附近敌人获得两层毒"
        },
        new[]{
            "冲刺落点也埋一枚猎桩\n场上可同时保留四枚",
            "爆破范围扩大三成\n震晕未发动攻击的轻敌",
            "猎桩起爆向六方射出钢针\n钢针穿敌，每枚桩只命中一次",
            "猎桩更快上弦，命中后\n返还冲刺和 Q 的冷却",
            "猎桩起爆会依次引燃邻桩\n连爆间距最长 340",
            "主动引爆猎桩提高七成伤害\n可提前引爆尚未上弦的猎桩",
            "爆破前先给敌人附加破绽\n可接 R 猎阵禁锢",
            "同一次爆破击中两人或首领\n在原地补一枚一次性猎桩"
        }
    };
}
