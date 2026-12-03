using System;
using UnityEngine;

namespace NightTrial
{
    // Serialized field names match Tools/import_combat_tables.py.
    [Serializable]
    internal sealed class NightCombatBalance
    {
        public int hpBase, hpPerVitality, fpBase, fpPerFocus, stBase, stPerEndurance;
        public int stPerSecond, regenDelay, dashSt, skillFp;
        public double neutralScore, damagePerPoint, savingPerPoint, costLimit;
        public NightAttributes[] roles;
        public NightWeaponCosts[] weapons;

        internal static NightCombatBalance Load()
        {
            var asset = Resources.Load<TextAsset>("NightCombatBalance");
            if (asset == null)
                throw new InvalidOperationException("缺少 NightCombatBalance 配置。请导入战斗资源配置表。");
            var balance = JsonUtility.FromJson<NightCombatBalance>(asset.text);
            foreach (var role in balance.roles)
                role.Balance = balance;
            return balance;
        }
    }

    [Serializable]
    internal sealed class NightWeaponCosts
    {
        public int[] weights;
        public int[] stamina;
        public int[] fp;
    }

    [Serializable]
    internal sealed class NightAttributes
    {
        public int vitality, focus, endurance, strength, dexterity, intelligence, faith, arcane;
        internal NightCombatBalance Balance { get; set; }
        internal int MaxHp => Balance.hpBase + vitality * Balance.hpPerVitality;
        internal int MaxFp => Balance.fpBase + focus * Balance.fpPerFocus;
        internal int MaxStamina => Balance.stBase + endurance * Balance.stPerEndurance;
        internal int DashOffset => 3 - endurance;
        internal int HitEnergyBonus => Math.Max(0, (focus - 4) / 3);

        private double ScoreDelta(NightWeaponKind kind)
        {
            var weights = Balance.weapons[(int)kind].weights;
            double score = (strength * weights[0] + dexterity * weights[1] + intelligence * weights[2]
                + faith * weights[3] + arcane * weights[4]) / 100.0;
            return score - Balance.neutralScore;
        }

        internal double WeaponPower(NightWeaponKind kind) =>
            Math.Max(.1, 1 + ScoreDelta(kind) * Balance.damagePerPoint);

        internal void AttackCost(NightWeaponKind weapon, NightActionKind kind, out int stamina, out int fp)
        {
            // Sheet columns follow Light1, Light2, Light3, Heavy, Slash.
            int index = (int)kind - (int)NightActionKind.Light1;
            var costs = Balance.weapons[(int)weapon];
            double saving = Math.Clamp(ScoreDelta(weapon) * Balance.savingPerPoint, -Balance.costLimit, Balance.costLimit);
            stamina = Math.Max(1, (int)Math.Round(costs.stamina[index] * (1 - saving), MidpointRounding.AwayFromZero));
            fp = costs.fp[index];
        }
    }
}
