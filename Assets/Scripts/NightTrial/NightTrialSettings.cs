using System;
using UnityEngine;

namespace NightTrial
{
    [Serializable]
    internal struct NightComboTiming
    {
        [SerializeField, Min(0), Tooltip("前摇逻辑帧数。0 表示沿用原型时序。")] private int windup;
        [SerializeField, Min(1), Tooltip("完整收招的逻辑帧数。")] private int recovery;
        [SerializeField, Min(0), Tooltip("可接普攻的首个恢复帧。0 表示无连段。")] private int chain;

        internal int Windup => windup;
        internal int Recovery => recovery;
        internal int Chain => chain;

        internal NightComboTiming(int windup, int recovery, int chain)
        {
            this.windup = windup;
            this.recovery = recovery;
            this.chain = chain;
        }
    }

    [Serializable]
    internal sealed class NightAttackSpec
    {
        [SerializeField, Min(1)] private int windup;
        [SerializeField, Min(1)] private int active;
        [SerializeField, Min(1)] private int recovery;
        [SerializeField, Min(0)] private int damage;
        [SerializeField, Min(0)] private int poise;
        [SerializeField, Min(0)] private int reach;
        [SerializeField, Range(0, 3.142f)] private double halfArc;
        [SerializeField, Min(0)] private int enemyHitstop;
        [SerializeField, Min(0)] private int knockback;
        [SerializeField, Min(0)] private int lunge;
        [SerializeField, Tooltip("可接普攻的首个恢复帧。0 表示无连段。")] private int chain;
        [SerializeField, Tooltip("可接冲刺的首个恢复帧。")] private int dodge;
        [SerializeField, Tooltip("前摇时的移动速度倍率。")] private double steer;
        [SerializeField, Tooltip("恢复移动的首个恢复帧。")] private int release;
        [SerializeField, Tooltip("前摇中可取消冲刺的最后一帧。")] private int windupCancel;
        [SerializeField, Tooltip("多职业试玩使用的时序。")] private NightComboTiming rosterTiming;

        internal int Active => active;
        internal int Recovery => recovery;
        internal int Damage => damage;
        internal int Poise => poise;
        internal int Reach => reach;
        internal double HalfArc => halfArc;
        internal int EnemyHitstop => enemyHitstop;
        internal int Knockback => knockback;
        internal int Lunge => lunge;
        internal int Dodge => dodge;
        internal double Steer => steer;
        internal int Release => release;
        internal int WindupCancel => windupCancel;

        internal NightComboTiming Timing(bool rosterEnabled) => rosterEnabled && rosterTiming.Windup > 0
            ? rosterTiming
            : new NightComboTiming(windup, recovery, chain);

        internal NightAttackSpec(int windup, int active, int recovery, int damage, int poise, int reach,
            double halfArc, int enemyHitstop, int knockback, int lunge, int chain, int dodge, double steer,
            int release, int windupCancel = 0, NightComboTiming rosterTiming = default)
        {
            this.windup = windup;
            this.active = active;
            this.recovery = recovery;
            this.damage = damage;
            this.poise = poise;
            this.reach = reach;
            this.halfArc = halfArc;
            this.enemyHitstop = enemyHitstop;
            this.knockback = knockback;
            this.lunge = lunge;
            this.chain = chain;
            this.dodge = dodge;
            this.steer = steer;
            this.release = release;
            this.windupCancel = windupCancel;
            this.rosterTiming = rosterTiming;
        }
    }

    [Serializable]
    internal sealed class NightSmokeSpec
    {
        [SerializeField, Min(1), Tooltip("烟团漂移并扩散的总逻辑帧数。")] private int lifetime;
        [SerializeField, Min(1), Tooltip("刚释放时的判定半径，单位为场地逻辑距离。")] private float initialRadius;
        [SerializeField, Min(1), Tooltip("扩散结束时的判定半径，单位为场地逻辑距离。")] private float finalRadius;
        [SerializeField, Range(0, 1), Tooltip("烟团完全扩散时保留的伤害比例。")] private float finalDamage;

        internal int Lifetime => Math.Max(1, lifetime);
        internal double InitialRadius => initialRadius;
        internal double FinalRadius => Math.Max(initialRadius, finalRadius);
        internal double FinalDamage => finalDamage;

        internal NightSmokeSpec(int lifetime, float initialRadius, float finalRadius, float finalDamage)
        {
            this.lifetime = lifetime;
            this.initialRadius = initialRadius;
            this.finalRadius = finalRadius;
            this.finalDamage = finalDamage;
        }
    }

    [CreateAssetMenu(menuName = "渡夜/试玩参数")]
    public sealed partial class NightTrialSettings : ScriptableObject
    {
        private static readonly int[] DefaultExpeditionLevelCosts =
            { 100, 214, 334, 459, 590, 727, 869, 1017, 1172, 1332, 1499, 1672, 1852, 2038 };

        [Header("出征（秒与逻辑距离）")]
        [SerializeField, Min(1)] private int expeditionDaylightSeconds = 270;
        [SerializeField, Min(1)] private int expeditionClosingSeconds = 180;
        [SerializeField, Min(1)] private int expeditionRespiteSeconds = 210;
        [SerializeField, Min(1)] private int expeditionFinalClosingSeconds = 180;
        [SerializeField, Min(500)] private float expeditionOuterRadius = 3400;
        [SerializeField, Min(140)] private float expeditionInnerRadius = 490;
        [SerializeField, Tooltip("依次为升到 2 至 15 级所需经验。")]
        private int[] expeditionLevelCosts = (int[])DefaultExpeditionLevelCosts.Clone();

        [Header("出征遭遇（血量与逻辑帧）")]
        [SerializeField, Min(40)] private int expeditionEliteHp = 102;
        [SerializeField, Min(1)] private int firstNightBossHp = 335;
        [SerializeField, Min(1)] private int secondNightBossHp = 480;
        [SerializeField, Min(1)] private int ironGatekeeperHp = 535;
        [SerializeField, Range(1, 100)] private int frontalLightDamagePercent = 34;
        [SerializeField, Min(24)] private int expeditionShockwaveWindup = 44;
        [SerializeField, Min(20)] private int expeditionShockwaveRecovery = 64;
        [SerializeField, Min(1)] private int expeditionShockwaveDamage = 29;
        internal int FirstNightBossHp => Math.Max(1, firstNightBossHp);
        internal int SecondNightBossHp => Math.Max(1, secondNightBossHp);
        internal int IronGatekeeperHp => Math.Max(1, ironGatekeeperHp);
        internal double FrontalLightDamage => Math.Clamp(frontalLightDamagePercent, 1, 100) / 100.0;
        internal int ExpeditionEliteHp => Math.Max(40, expeditionEliteHp);
        internal int ExpeditionShockwaveWindup => Math.Max(24, expeditionShockwaveWindup);
        internal int ExpeditionShockwaveRecovery => Math.Max(20, expeditionShockwaveRecovery);
        internal int ExpeditionShockwaveDamage => Math.Max(1, expeditionShockwaveDamage);

        internal int ExpeditionDaylightFrames => Math.Max(1, expeditionDaylightSeconds) * NightGeometry.StepsPerSecond;
        internal int ExpeditionClosingFrames => Math.Max(1, expeditionClosingSeconds) * NightGeometry.StepsPerSecond;
        internal int ExpeditionRespiteFrames => Math.Max(1, expeditionRespiteSeconds) * NightGeometry.StepsPerSecond;
        internal int ExpeditionFinalClosingFrames => Math.Max(1, expeditionFinalClosingSeconds) * NightGeometry.StepsPerSecond;
        internal double ExpeditionOuterRadius => Math.Max(500, expeditionOuterRadius);
        internal double ExpeditionInnerRadius => Math.Clamp(expeditionInnerRadius, 140, ExpeditionOuterRadius);

        internal int ExpeditionLevelCost(int level)
        {
            if (level < 1 || level >= NightExpedition.MaxLevel)
                return 0;
            return expeditionLevelCosts != null && level <= expeditionLevelCosts.Length
                ? Math.Max(1, expeditionLevelCosts[level - 1]) : DefaultExpeditionLevelCosts[level - 1];
        }

        [Header("武器动作（60 步／秒，距离按原版场地坐标）")]
        [SerializeField] private NightAttackSpec lightOne = new(5, 3, 12, 20, 10, 118, 1.17, 3, 13, 14, 2, 1, .40, 3,
            rosterTiming: new NightComboTiming(5, 12, 7));
        [SerializeField] private NightAttackSpec lightTwo = new(5, 3, 12, 20, 10, 118, 1.24, 3, 14, 17, 2, 1, .40, 3,
            rosterTiming: new NightComboTiming(9, 12, 8));
        [SerializeField] private NightAttackSpec lightThree = new(8, 4, 15, 30, 20, 125, 1.36, 4, 20, 20, 9, 2, .24, 5,
            rosterTiming: new NightComboTiming(14, 18, 15));
        [SerializeField] private NightAttackSpec heavy = new(15, 5, 20, 52, 38, 137, 1.23, 6, 32, 25, 0, 4, 0, 8, 8);
        [SerializeField] private NightAttackSpec dashSlash = new(3, 4, 12, 18, 10, 122, .94, 3, 13, 27, 2, 1, .23, 3);

        [Header("匕首动作（逻辑帧）")]
        [SerializeField] private NightAttackSpec daggerLightOne = new(4, 3, 10, 16, 7, 85, .92, 2, 5, 19, 4, 1, .50, 2, 2);
        [SerializeField] private NightAttackSpec daggerLightTwo = new(5, 3, 10, 17, 8, 86, 1.04, 2, 7, 17, 5, 1, .50, 2, 2);
        [SerializeField] private NightAttackSpec daggerLightThree = new(8, 3, 13, 24, 13, 91, .68, 3, 11, 22, 8, 1, .42, 3, 3);
        [SerializeField] private NightAttackSpec daggerHeavy = new(10, 4, 15, 37, 25, 97, .60, 4, 18, 23, 0, 2, .24, 4, 4);
        [SerializeField] private NightAttackSpec daggerSlash = new(3, 3, 10, 16, 8, 95, .75, 2, 7, 30, 1, 1, .30, 2, 3);

        [Header("法杖动作（距离列为烟团中心的最大漂移距离）")]
        [SerializeField] private NightAttackSpec staffLightOne = new(10, 1, 18, 18, 7, 310, .20, 2, 4, 0, 9, 2, .48, 3, 5);
        [SerializeField] private NightAttackSpec staffLightTwo = new(11, 1, 18, 19, 8, 320, .23, 2, 6, 0, 10, 2, .48, 3, 5);
        [SerializeField] private NightAttackSpec staffLightThree = new(14, 1, 20, 27, 12, 350, .27, 3, 11, 0, 12, 3, .39, 4, 6);
        [SerializeField] private NightAttackSpec staffHeavy = new(23, 1, 26, 43, 25, 200, .37, 4, 21, 0, 0, 4, .21, 6, 8);
        [SerializeField] private NightAttackSpec staffSlash = new(6, 1, 14, 16, 7, 290, .22, 2, 5, 0, 3, 2, .43, 3, 4);
        [Header("烟团扩散（60 步／秒）")]
        [SerializeField, Tooltip("左键普攻及冲刺追击。")] private NightSmokeSpec lightSmoke = new(54, 20, 48, .4f);
        [SerializeField, Tooltip("法杖重击产生的烟团。")] private NightSmokeSpec heavySmoke = new(108, 38, 116, .25f);

        [Header("巡灯人（逻辑帧）")]
        [SerializeField, Min(1)] private int dashCooldown = 39;
        [SerializeField, Min(1)] private int quickDashCooldown = 34;
        [SerializeField, Min(1)] private int dashGuardStart = 2;
        [SerializeField, Min(1)] private int perfectGuardEnd = 5;
        [SerializeField, Min(1)] private int dashGuardEnd = 10;
        [SerializeField, Min(1)] private int dashSlashStart = 8;
        [SerializeField, Min(1)] private int dashDuration = 16;
        [SerializeField, Min(1)] private int skillCooldown = 480;
        [SerializeField, Min(1)] private int skillHeavyBuff = 120;
        [SerializeField, Min(1)] private int skillDuration = 13;
        [SerializeField, Min(1)] private int artFirstSlash = 27;
        [SerializeField, Min(1)] private int artSecondSlash = 36;
        [SerializeField, Min(1)] private int artDuration = 51;
        [SerializeField, Min(1)] private int drinkDuration = 42;
        [SerializeField, Range(1, 100), Tooltip("喝药完成时恢复的最大生命百分比。")] private int drinkHpPercent = 35;

        [Header("跳跃（60 步／秒，距离为场地逻辑单位）")]
        [SerializeField, Min(1), Tooltip("平地起跳的顶点高度。")] private float jumpHeight = 50;
        [SerializeField, Min(2), Tooltip("平地上从起跳到落地的逻辑步数。")] private int jumpDuration = 32;
        [SerializeField, Min(0), Tooltip("钩索牵引到达落点后还能借力起跳的逻辑步数。")]
        private int grappleLandingJumpFrames = 10;
        [SerializeField, Range(0, 1), Tooltip("钩索跳脱钩后每步保留的水平速度比例。")]
        private float grappleJumpVelocityRetention = .93f;

        [Header("骑士（60 步／秒，距离为场地逻辑单位）")]
        [SerializeField, Min(1)] private int parryStamina = 12;
        [SerializeField, Min(1)] private int parryStart = 3;
        [SerializeField, Min(1)] private int parryFrames = 6;
        [SerializeField, Min(1)] private int parryRecovery = 18;
        [SerializeField, Min(1)] private int parryPoise = 20;
        [SerializeField, Min(1), Tooltip("挡住攻击到盾击弹开的间隔帧数。")] private int parryDeflectDelay = 4;
        [SerializeField, Min(1)] private int lastStandFrames = 45;
        [SerializeField, Min(1)] private int grappleMin = 180;
        [SerializeField, Min(1)] private int grappleMax = 750;
        [SerializeField, Min(1), Tooltip("无鼠标距离时，优先尝试的钩地距离。")] private int grappleDefaultGroundRange = 550;
        [SerializeField, Min(1)] private int grappleLaunchFrames = 4;
        [SerializeField, Min(1), Tooltip("钩住后角色原地收绳发力的帧数。")] private int grappleBraceFrames = 12;
        [SerializeField, Min(1), Tooltip("钩头每逻辑步的速度。")] private float grappleHookSpeed = 49;
        [SerializeField, Min(1), Tooltip("角色飞越时的平均速度。")] private float grappleTravelSpeed = 34;
        [SerializeField, Min(1)] private int grappleCooldown = 360;
        [SerializeField, Min(0)] private int grappleFp = 8;
        [SerializeField, Min(0)] private int grappleDamage = 18;
        [SerializeField, Min(0)] private int grapplePoise = 12;
        [SerializeField, Min(0), Tooltip("重量为 1 时的牵引距离。")] private float grapplePull = 125;
        [SerializeField, Min(1)] private float bossGrappleWeight = 6;
        [SerializeField, Min(1)] private int blastMinCharge = 15;
        [SerializeField, Min(1)] private int blastFullCharge = 51;
        [SerializeField, Min(1)] private int blastRecovery = 25;
        [SerializeField, Min(1)] private int blastCenter = 145;
        [SerializeField, Min(1)] private int blastRadius = 145;
        [SerializeField, Min(0)] private int blastMinDamage = 70;
        [SerializeField, Min(0)] private int blastMaxDamage = 110;
        [SerializeField, Min(0)] private int blastMinPoise = 20;
        [SerializeField, Min(0)] private int blastMaxPoise = 45;
        [SerializeField, Min(1)] private int blastWeakenFrames = 240;
        [SerializeField, Range(0, 100)] private int blastWeakenPercent = 25;

        internal double JumpGravity => 8 * Math.Max(1, (double)jumpHeight) / JumpDuration / JumpDuration;
        internal int JumpDuration => Math.Max(2, jumpDuration);
        internal int GrappleLandingJumpFrames => Math.Max(0, grappleLandingJumpFrames);
        internal double GrappleJumpVelocityRetention => Math.Clamp(grappleJumpVelocityRetention, 0, 1);
        internal int ParryStamina => parryStamina;
        internal int ParryStart => parryStart;
        internal int ParryFrames => parryFrames;
        internal int ParryRecovery => parryRecovery;
        internal int ParryPoise => parryPoise;
        internal int ParryDeflectDelay => parryDeflectDelay;
        internal int LastStandFrames => lastStandFrames;
        internal int GrappleMin => grappleMin;
        internal int GrappleMax => Math.Max(grappleMin, grappleMax);
        internal int GrappleDefaultGroundRange => Math.Clamp(grappleDefaultGroundRange, GrappleMin, GrappleMax);
        internal int GrappleLaunchFrames => grappleLaunchFrames;
        internal int GrappleBraceFrames => grappleBraceFrames;
        internal double GrappleHookSpeed => grappleHookSpeed;
        internal double GrappleTravelSpeed => grappleTravelSpeed;
        internal int GrappleCooldown => grappleCooldown;
        internal int GrappleFp => grappleFp;
        internal int GrappleDamage => grappleDamage;
        internal int GrapplePoise => grapplePoise;
        internal double GrapplePull => grapplePull;
        internal double BossGrappleWeight => Math.Max(1, bossGrappleWeight);
        internal int BlastMinCharge => blastMinCharge;
        internal int BlastFullCharge => Math.Max(blastMinCharge + 1, blastFullCharge);
        internal int BlastRecovery => blastRecovery;
        internal int BlastCenter => blastCenter;
        internal int BlastRadius => blastRadius;
        internal int BlastMinDamage => blastMinDamage;
        internal int BlastMaxDamage => blastMaxDamage;
        internal int BlastMinPoise => blastMinPoise;
        internal int BlastMaxPoise => blastMaxPoise;
        internal int BlastWeakenFrames => blastWeakenFrames;
        internal int BlastWeakenPercent => blastWeakenPercent;

        [Header("掌闸人（逻辑帧）")]
        [SerializeField, Min(1)] private int intro = 36;
        [SerializeField, Min(1)] private int breakDuration = 108;
        [SerializeField, Min(1)] private int staggerDuration = 19;
        [SerializeField, Min(1)] private int sweepWindup = 39;
        [SerializeField, Min(1)] private int sweepRecovery = 66;
        [SerializeField, Min(1)] private int fanWindup = 36;
        [SerializeField, Min(1)] private int fanRecovery = 50;

        [Header("词缀抽取权重")]
        [SerializeField, Min(0)] private int edgeWeight = 30;
        [SerializeField, Min(0)] private int stepWeight = 25;
        [SerializeField, Min(0)] private int flameWeight = 20;
        [SerializeField, Min(0)] private int guardWeight = 25;
        [SerializeField, Min(0)] private int spiritWeight = 20;
        [SerializeField, Min(0)] private int renewWeight = 15;
        [SerializeField, Min(0)] private int refundWeight = 1;
        [SerializeField, Min(0)] private int punishWeight = 1;
        [SerializeField, Min(0)] private int wideWeight = 1;

        internal int DashCooldown => dashCooldown;
        internal int QuickDashCooldown => quickDashCooldown;
        internal int DashGuardStart => dashGuardStart;
        internal int PerfectGuardEnd => perfectGuardEnd;
        internal int DashGuardEnd => dashGuardEnd;
        internal int DashSlashStart => dashSlashStart;
        internal int DashDuration => dashDuration;
        internal int SkillCooldown => skillCooldown;
        internal int SkillHeavyBuff => skillHeavyBuff;
        internal int SkillDuration => skillDuration;
        internal int ArtFirstSlash => artFirstSlash;
        internal int ArtSecondSlash => artSecondSlash;
        internal int ArtDuration => artDuration;
        internal int DrinkDuration => drinkDuration;
        internal int DrinkHpPercent => drinkHpPercent;
        internal int Intro => intro;
        internal int BreakDuration => breakDuration;
        internal int StaggerDuration => staggerDuration;
        internal int SweepWindup => sweepWindup;
        internal int SweepRecovery => sweepRecovery;
        internal int FanWindup => fanWindup;
        internal int FanRecovery => fanRecovery;

        internal NightSmokeSpec Smoke(NightActionKind kind) => kind == NightActionKind.Heavy ? heavySmoke : lightSmoke;

        internal NightAttackSpec Attack(NightActionKind kind, NightWeaponKind weapon = NightWeaponKind.Greatsword) =>
            weapon switch
            {
                NightWeaponKind.Dagger => kind switch
                {
                    NightActionKind.Light1 => daggerLightOne,
                    NightActionKind.Light2 => daggerLightTwo,
                    NightActionKind.Light3 => daggerLightThree,
                    NightActionKind.Heavy => daggerHeavy,
                    NightActionKind.Slash => daggerSlash,
                    _ => null
                },
                NightWeaponKind.Blade => BladeAttack(kind),
                NightWeaponKind.Instrument => InstrumentAttack(kind),
                NightWeaponKind.SmokeStaff or NightWeaponKind.PlainStaff => kind switch
                {
                    NightActionKind.Light1 => staffLightOne,
                    NightActionKind.Light2 => staffLightTwo,
                    NightActionKind.Light3 => staffLightThree,
                    NightActionKind.Heavy => staffHeavy,
                    NightActionKind.Slash => staffSlash,
                    _ => null
                },
                _ => SwordAttack(kind)
            };

        private NightAttackSpec SwordAttack(NightActionKind kind) => kind switch
        {
            NightActionKind.Light1 => lightOne,
            NightActionKind.Light2 => lightTwo,
            NightActionKind.Light3 => lightThree,
            NightActionKind.Heavy => heavy,
            NightActionKind.Slash => dashSlash,
            _ => null
        };

        internal int AffixWeight(NightAffix kind) => kind switch
        {
            NightAffix.Edge => edgeWeight,
            NightAffix.Step => stepWeight,
            NightAffix.Flame => flameWeight,
            NightAffix.Guard => guardWeight,
            NightAffix.Spirit => spiritWeight,
            NightAffix.Renew => renewWeight,
            NightAffix.Refund => refundWeight,
            NightAffix.Punish => punishWeight,
            NightAffix.Wide => wideWeight,
            _ => 0
        };
    }
}
