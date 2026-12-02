using System;
using UnityEngine;

namespace NightTrial
{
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

        internal int Windup => windup;
        internal int Active => active;
        internal int Recovery => recovery;
        internal int Damage => damage;
        internal int Poise => poise;
        internal int Reach => reach;
        internal double HalfArc => halfArc;
        internal int EnemyHitstop => enemyHitstop;
        internal int Knockback => knockback;
        internal int Lunge => lunge;
        internal int Chain => chain;
        internal int Dodge => dodge;
        internal double Steer => steer;
        internal int Release => release;
        internal int WindupCancel => windupCancel;

        internal NightAttackSpec(int windup, int active, int recovery, int damage, int poise, int reach,
            double halfArc, int enemyHitstop, int knockback, int lunge, int chain, int dodge, double steer,
            int release, int windupCancel = 0)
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
        }
    }

    [CreateAssetMenu(menuName = "渡夜/试玩参数")]
    public sealed class NightTrialSettings : ScriptableObject
    {
        [Header("武器动作（60 步／秒，距离按原版场地坐标）")]
        [SerializeField] private NightAttackSpec lightOne = new(5, 3, 12, 20, 10, 118, 1.17, 3, 13, 14, 2, 1, .40, 3);
        [SerializeField] private NightAttackSpec lightTwo = new(5, 3, 12, 20, 10, 118, 1.24, 3, 14, 17, 2, 1, .40, 3);
        [SerializeField] private NightAttackSpec lightThree = new(8, 4, 15, 30, 20, 125, 1.36, 4, 20, 20, 9, 2, .24, 5);
        [SerializeField] private NightAttackSpec heavy = new(15, 5, 20, 52, 38, 137, 1.23, 6, 32, 25, 0, 4, 0, 8, 8);
        [SerializeField] private NightAttackSpec dashSlash = new(3, 4, 12, 18, 10, 122, .94, 3, 13, 27, 2, 1, .23, 3);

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

        [Header("掌闸人（逻辑帧）")]
        [SerializeField, Min(1)] private int intro = 36;
        [SerializeField, Min(1)] private int breakDuration = 108;
        [SerializeField, Min(1)] private int staggerDuration = 19;
        [SerializeField, Min(1)] private int sweepWindup = 39;
        [SerializeField, Min(1)] private int sweepTracking = 19;
        [SerializeField, Min(1)] private int sweepRecovery = 66;
        [SerializeField, Min(1)] private int fanWindup = 36;
        [SerializeField, Min(1)] private int fanTracking = 20;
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
        internal int Intro => intro;
        internal int BreakDuration => breakDuration;
        internal int StaggerDuration => staggerDuration;
        internal int SweepWindup => sweepWindup;
        internal int SweepTracking => sweepTracking;
        internal int SweepRecovery => sweepRecovery;
        internal int FanWindup => fanWindup;
        internal int FanTracking => fanTracking;
        internal int FanRecovery => fanRecovery;

        internal NightAttackSpec Attack(NightActionKind kind) => kind switch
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
