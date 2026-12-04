using UnityEngine;

namespace NightTrial
{
    public sealed partial class NightTrialSettings
    {
        [Header("刀（60 步／秒，距离为场地逻辑单位）")]
        [SerializeField] private NightAttackSpec bladeOne = new(6, 3, 13, 18, 8, 103, 1.10, 2, 10, 13, 4, 1, .46, 3, 3);
        [SerializeField] private NightAttackSpec bladeTwo = new(6, 3, 14, 19, 9, 109, 1.16, 2, 11, 14, 5, 1, .43, 3, 3);
        [SerializeField] private NightAttackSpec bladeThree = new(8, 3, 16, 27, 15, 117, 1.14, 3, 17, 17, 8, 2, .30, 5, 4);
        [SerializeField] private NightAttackSpec bladeHeavy = new(13, 4, 18, 45, 30, 122, .97, 5, 23, 21, 0, 3, .10, 6, 6);
        [SerializeField] private NightAttackSpec bladeSlash = new(4, 3, 13, 17, 9, 114, .89, 2, 11, 24, 4, 1, .30, 3, 3);

        [Header("乐器")]
        [SerializeField] private NightAttackSpec instrumentOne = new(8, 2, 14, 13, 4, 105, 3.142, 2, 3, 0, 6, 2, .52, 3, 4);
        [SerializeField] private NightAttackSpec instrumentTwo = new(8, 2, 15, 15, 5, 110, 3.142, 2, 4, 0, 6, 2, .49, 3, 4);
        [SerializeField] private NightAttackSpec instrumentThree = new(11, 3, 16, 21, 8, 120, 3.142, 3, 8, 0, 8, 2, .43, 4, 5);
        [SerializeField] private NightAttackSpec instrumentHeavy = new(12, 4, 18, 33, 20, 105, 1.17, 4, 16, 14, 0, 3, .23, 5, 5);
        [SerializeField] private NightAttackSpec instrumentSlash = new(4, 2, 13, 12, 5, 104, 3.142, 2, 6, 11, 4, 2, .33, 3, 3);

        [Header("吟游诗人")]
        [SerializeField, Range(1, 1.4f)] private float bardWalkScale = 1.10f;
        [SerializeField, Min(1)] private int bardBoostFrames = 480;
        [SerializeField, Range(1, 2)] private float bardBoostPower = 1.25f;
        [SerializeField, Min(1)] private int concertFrames = 240;
        [SerializeField, Min(1)] private int concertRadius = 315;
        [SerializeField, Min(1)] private int audienceRadius = 105;
        [SerializeField, Range(0, 1), Tooltip("演奏中移动速度相对平时的倍率。")] private float concertWalkScale = .55f;

        [Header("术士")]
        [SerializeField, Min(0), Tooltip("普通、火、毒法杖的轻击飞弹额外射程。")] private int staffBoltLightExtraReach = 65;
        [SerializeField, Min(1)] private int staffBoltHeavyReach = 350;
        [SerializeField, Min(1)] private int staffBoltHeavyRadius = 40;
        [SerializeField, Min(1)] private int staffBoltHeavySpeed = 15;
        [SerializeField, Min(1)] private int mageFieldReach = 350;
        [SerializeField, Min(1)] private int mageFieldRadius = 118;
        [SerializeField, Min(1)] private int mageSummonReach = 300;
        [SerializeField, Min(1)] private int magePoisonRadius = 110;
        [SerializeField, Min(1)] private int mageManaPulseFrames = 90;
        [SerializeField, Min(1)] private int mageFieldFrames = 180;
        [SerializeField, Min(1)] private int elementalSummonFrames = 480;
        [SerializeField, Min(1)] private int slimeHp = 55;

        [Header("盗贼与猎人")]
        [SerializeField, Min(1)] private int rogueShadowReach = 345;
        [SerializeField, Min(1)] private int rogueBarrageReach = 330;
        [SerializeField, Min(1)] private int rogueBarrageRadius = 90;
        [SerializeField, Range(1, 2)] private float rogueBackDamage = 1.30f;
        [SerializeField, Range(1, 2)] private float rogueBackPoise = 1.30f;
        [SerializeField, Range(0, 1)] private float hunterUpgradeChance = .25f;
        [SerializeField, Range(1, 2)] private float hunterMarkPower = 1.25f;
        [SerializeField, Min(1)] private int hunterMarkFrames = 240;
        [SerializeField, Min(1)] private int hunterTrapWindow = 900;
        [SerializeField, Min(1)] private int hunterTrapLife = 1500;
        [SerializeField, Min(1)] private int hunterTrapInterval = 60;
        [SerializeField, Min(1)] private int hunterTrapRootFrames = 90;
        [SerializeField, Min(1)] private int hunterTrapReach = 300;
        [SerializeField, Min(1)] private int hunterTrapRadius = 52;
        [SerializeField, Min(1)] private int hunterRushReach = 252;
        [SerializeField, Min(1)] private int hunterRushRadius = 42;

        internal double BardWalkScale => bardWalkScale;
        internal int BardBoostFrames => bardBoostFrames;
        internal double BardBoostPower => bardBoostPower;
        internal int ConcertFrames => concertFrames;
        internal int ConcertRadius => concertRadius;
        internal int AudienceRadius => audienceRadius;
        internal double ConcertWalkScale => concertWalkScale;
        internal int StaffBoltHeavyReach => staffBoltHeavyReach;
        internal int StaffBoltLightExtraReach => staffBoltLightExtraReach;
        internal int StaffBoltHeavyRadius => staffBoltHeavyRadius;
        internal int StaffBoltHeavySpeed => staffBoltHeavySpeed;
        internal int MageFieldReach => mageFieldReach;
        internal int MageFieldRadius => mageFieldRadius;
        internal int MageSummonReach => mageSummonReach;
        internal int MagePoisonRadius => magePoisonRadius;
        internal int MageManaPulseFrames => mageManaPulseFrames;
        internal int MageFieldFrames => mageFieldFrames;
        internal int ElementalSummonFrames => elementalSummonFrames;
        internal int SlimeHp => slimeHp;
        internal int RogueShadowReach => rogueShadowReach;
        internal int RogueBarrageReach => rogueBarrageReach;
        internal int RogueBarrageRadius => rogueBarrageRadius;
        internal double RogueBackDamage => rogueBackDamage;
        internal double RogueBackPoise => rogueBackPoise;
        internal double HunterUpgradeChance => hunterUpgradeChance;
        internal double HunterMarkPower => hunterMarkPower;
        internal int HunterMarkFrames => hunterMarkFrames;
        internal int HunterTrapWindow => hunterTrapWindow;
        internal int HunterTrapLife => hunterTrapLife;
        internal int HunterTrapInterval => hunterTrapInterval;
        internal int HunterTrapRootFrames => hunterTrapRootFrames;
        internal int HunterTrapReach => hunterTrapReach;
        internal int HunterTrapRadius => hunterTrapRadius;
        internal int HunterRushReach => hunterRushReach;
        internal int HunterRushRadius => hunterRushRadius;

        private NightAttackSpec BladeAttack(NightActionKind action) => action switch
        {
            NightActionKind.Light1 => bladeOne,
            NightActionKind.Light2 => bladeTwo,
            NightActionKind.Light3 => bladeThree,
            NightActionKind.Heavy => bladeHeavy,
            NightActionKind.Slash => bladeSlash,
            _ => null
        };

        private NightAttackSpec InstrumentAttack(NightActionKind action) => action switch
        {
            NightActionKind.Light1 => instrumentOne,
            NightActionKind.Light2 => instrumentTwo,
            NightActionKind.Light3 => instrumentThree,
            NightActionKind.Heavy => instrumentHeavy,
            NightActionKind.Slash => instrumentSlash,
            _ => null
        };
    }
}
