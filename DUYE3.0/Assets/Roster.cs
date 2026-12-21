using UnityEngine;
using static UnityEngine.Mathf;

public partial class Dusk
{
    static readonly string[] roles={"破誓骑士","吟游诗人","术士","盗贼","猎人"};
    static readonly string[] weaponNames={"长剑","尤克里里","小法杖","藏锋匕首","猎行刀"};
    static readonly string[] skills={"誓链钩索","乐章强化","元素法阵","影袭","寻隙冲刺"};
    static readonly string[] arts={"火焰爆轰","围观演奏","元素召唤","跃空散刃","猎阵"};
    static readonly string[] elements={"无色","火","毒"};
    static readonly string[] summons={"无色史莱姆","火灵","毒沼"};
    static readonly string[] qualities={"普通","蓝色","紫色","金色"};
    static readonly string[] styles={
        "正面连斩，冲刺或收链后接重击","前两击朝前，均命中后第三击横扫周身",
        "发射远程法弹，按 Z 切换无色、火、毒","贴身快攻，绕到敌人背后出刀","冲刺标记敌人，再用猎阵禁锢"};
    static readonly string[] passives={
        "白昼抵挡一次致命伤，首次祷告可恢复",
        "移动速度提高 10%",
        "战斗中每 1.5 秒恢复 1 点法力，普通攻击免费",
        "从背后命中时伤害提高 30%，更易打出硬直",
        "领取圣物时有 {0}% 概率强化猎刀，每阶增伤 5%"};
    static readonly string[] techniques={
        "拉回轻型敌人，或借重敌与地面拉近距离","5 秒内增伤 20%，前两击命中一次即可横扫",
        "6 法力布阵 3 秒，火毒交替命中可引爆一次","绕背刺击，短时间内再按 Q 可回到原位",
        "沿途留下 4 秒破绽，目标受到的伤害提高 25%"};
    static readonly string[] ultimates={
        "朝前爆发，长按蓄力，满蓄可削弱敌人","聚敌 4 秒后爆发，再按 R 提前引爆，冲刺取消",
        "召唤史莱姆诱敌、火灵射击或毒沼减速，持续 8 秒","跃起避开攻击，向指定区域投下 6 波飞刃",
        "15 秒内按 R 布阵 4 次，命中破绽可禁锢 1.5 秒"};
    string RoleName=>roles[(int)job];
    string SkillName=>job==Job.Knight&&legacyPulse?"丧钟震波":skills[(int)job];
    string ArtName=>arts[(int)job];
    static Color ElementColor(int kind)=>kind==1?Coral:kind==2?Hex(0xa0d881):Blue;
    Color RoleColor=>job switch{Job.Mage=>ElementColor(element),Job.Rogue=>Hex(0xc1afe7),Job.Hunter=>Coral,Job.Bard=>Hex(0x82d8ba),_=>Gold};
    string RoleStatus()=>job switch{
        Job.Bard=>Concert?"围观 "+CeilToInt(roleDuration-actionTime)+"s":inspired>0?"强化 "+CeilToInt(inspired)+"s":"移速 +10%",
        Job.Mage=>elements[element]+" "+mana+"/"+MaxMana,
        Job.Rogue=>"背刺 +30%",
        Job.Hunter=>qualities[quality]+"猎刀",
        _=>night?"夜战":lastStand?"护命就绪":"护命已用"
    };
}
