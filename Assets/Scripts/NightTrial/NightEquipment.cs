using System;
using System.Collections.Generic;

namespace NightTrial
{
    public enum NightTier { Gray, Blue, Purple, Gold }
    public enum NightAffix { Edge, Step, Flame, Guard, Spirit, Renew, Refund, Punish, Wide }
    public enum NightTrait { Strong, Quick, Rest, Solid, Focus, Shear, Charge, Ignite, Heart }

    public readonly struct NightWeaponAffix
    {
        public NightAffix Kind { get; }
        public int Value { get; }

        internal NightWeaponAffix(NightAffix kind, int value)
        {
            Kind = kind;
            Value = value;
        }
    }

    public sealed class NightWeapon
    {
        public int Id { get; }
        public NightTier Tier { get; }
        public NightWeaponKind Kind { get; }
        public string Name => Element switch
        {
            NightElement.Fire when Kind == NightWeaponKind.PlainStaff => "余烬小杖",
            NightElement.Poison when Kind == NightWeaponKind.PlainStaff => "沼纹小杖",
            _ => NightRoster.WeaponName(Kind)
        };
        public NightElement Element { get; }
        public IReadOnlyList<NightWeaponAffix> Affixes { get; }
        internal bool IsTravelLute => Kind == NightWeaponKind.Instrument;

        internal NightWeapon WithTier(NightTier tier)
        {
            var affixes = new NightWeaponAffix[Affixes.Count];
            for (int i = 0; i < affixes.Length; i++)
                affixes[i] = Affixes[i];
            return new NightWeapon(Id, tier, affixes, Kind, Element);
        }

        internal NightWeapon(int id, NightTier tier, NightWeaponAffix[] affixes,
            NightWeaponKind kind = NightWeaponKind.Greatsword, NightElement element = NightElement.Neutral)
        {
            Id = id;
            Tier = tier;
            Kind = kind;
            Element = kind == NightWeaponKind.SmokeStaff ? NightElement.Smoke : element;
            Affixes = Array.AsReadOnly(affixes);
        }
    }

    public readonly struct NightReward
    {
        public NightWeapon Weapon { get; }
        public NightTrait Trait { get; }

        internal NightReward(NightWeapon weapon) { Weapon = weapon; Trait = default; }
        internal NightReward(NightTrait trait) { Weapon = null; Trait = trait; }
    }

    internal static class NightEquipment
    {
        private static readonly string[] TierNames = { "灰", "蓝", "紫", "金" };
        private static readonly double[] Power = { 1, 1.05, 1.10, 1.15 };
        private static readonly string[] SlotNames = { "L1", "L2", "L3", "R1", "R2", "R3" };
        private static readonly string[] AffixNames = { "锋刃", "行火", "引灯", "护芯", "余息", "回息", "余火", "破阵", "回灯" };
        private static readonly string[] TraitNames = { "强健", "疾步", "稳息", "固身", "集火", "折锋", "蓄灯", "重燃", "壮脉" };
        private static readonly NightTier[][] FloorRewards =
        {
            new[] { NightTier.Blue, NightTier.Blue },
            new[] { NightTier.Blue, NightTier.Purple },
            new[] { NightTier.Purple }
        };
        private static readonly NightAffix[] StandardAffixes =
            { NightAffix.Edge, NightAffix.Step, NightAffix.Flame, NightAffix.Guard, NightAffix.Spirit, NightAffix.Renew };
        private static readonly NightAffix[] HandAffixes = { NightAffix.Edge, NightAffix.Step, NightAffix.Flame };
        private static readonly NightAffix[] PackAffixes = { NightAffix.Guard, NightAffix.Spirit, NightAffix.Renew };
        private static readonly NightAffix[] SpecialAffixes = { NightAffix.Refund, NightAffix.Punish, NightAffix.Wide };
        private static readonly NightTrait[][] TierTraits =
        {
            Array.Empty<NightTrait>(),
            new[] { NightTrait.Strong, NightTrait.Quick, NightTrait.Rest },
            new[] { NightTrait.Solid, NightTrait.Focus, NightTrait.Shear },
            new[] { NightTrait.Charge, NightTrait.Ignite, NightTrait.Heart }
        };

        internal static string TierName(NightTier tier) => TierNames[(int)tier];
        internal static double TierPower(NightTier tier) => Power[(int)tier];
        internal static string SlotName(int slot) => SlotNames[slot];
        internal static string AffixName(NightAffix kind) => AffixNames[(int)kind];
        internal static string TraitName(NightTrait trait) => TraitNames[(int)trait];
        internal static NightTier TraitTier(NightTrait trait) => (NightTier)((int)trait / 3 + 1);
        internal static bool IsPack(NightAffix kind) => kind is NightAffix.Guard or NightAffix.Spirit or NightAffix.Renew;

        internal static string AffixDescription(NightWeaponAffix affix) => affix.Kind switch
        {
            NightAffix.Edge => $"普攻伤害 +{affix.Value}%",
            NightAffix.Step => $"冲刺斩削韧 +{affix.Value}",
            NightAffix.Flame => $"重击伤害 +{affix.Value}%",
            NightAffix.Guard => $"受到伤害 −{affix.Value}%",
            NightAffix.Spirit => $"武器命中充能额外 +{affix.Value}",
            NightAffix.Renew => $"每轮首次完美闪避多回复 {affix.Value}% 最大生命",
            NightAffix.Refund => "每轮首次火种重击返还 1 点火种",
            NightAffix.Punish => "命中已破韧的敌人时伤害 +35%",
            NightAffix.Wide => "火种重击清弹扇区扩大 30%",
            _ => throw new ArgumentOutOfRangeException(nameof(affix))
        };

        internal static string DescribeAffixes(NightWeapon weapon)
        {
            string description = "";
            foreach (var affix in weapon.Affixes)
            {
                if (description.Length > 0)
                    description += "\n";
                description += AffixName(affix.Kind) + " · " + AffixDescription(affix) +
                    (IsPack(affix.Kind) ? "〔携带〕" : "〔手持〕");
            }
            return description;
        }

        internal static string TraitDescription(NightTrait trait, NightTrialSettings settings) => trait switch
        {
            NightTrait.Strong => "最大生命 +10，当前生命同步 +10。",
            NightTrait.Quick => $"冲刺充能从 {settings.DashCooldown} 帧缩短至 {settings.QuickDashCooldown} 帧。",
            NightTrait.Rest => "每轮首次令敌人破韧时，回复 10 点生命。",
            NightTrait.Solid => "受到的伤害降低 10%。",
            NightTrait.Focus => "每轮首次完美闪避额外获得 15 点绝招能量。",
            NightTrait.Shear => "武器攻击造成的削韧提高 12%。",
            NightTrait.Charge => "每轮开战获得 40 点绝招能量。",
            NightTrait.Ignite => "重击伤害提高 25%。",
            NightTrait.Heart => "最大生命 +20，当前生命同步 +20。",
            _ => throw new ArgumentOutOfRangeException(nameof(trait))
        };

        internal static ReadOnlySpan<NightTier> FloorDrops(int round) => FloorRewards[round - 1];

        internal static NightReward[] RollRewards(NightRun run, NightTrialSettings settings, NightTier tier)
        {
            var options = new NightReward[3];
            int count = 0;
            options[count++] = new NightReward(RollWeapon(run, settings, tier));
            if (tier == NightTier.Purple)
                options[count++] = new NightReward(RollWeapon(run, settings, run.Random.Next() < .7 ? NightTier.Blue : NightTier.Purple));

            NightTrait[] traits = TierTraits[(int)tier];
            double traitDraw = run.Random.Next() * traits.Length;
            int first = (int)traitDraw;
            if (tier == NightTier.Blue)
            {
                // 用同一次抽取的小数部分补一个不同锻体，保留后续掉落的随机序列。
                int offset = traitDraw - first < .5 ? 1 : 2;
                options[count++] = new NightReward(traits[(first + offset) % traits.Length]);
            }
            options[count++] = new NightReward(traits[first]);
            if (tier == NightTier.Gold)
            {
                int second = (int)(run.Random.Next() * (traits.Length - 1));
                options[count] = new NightReward(traits[second >= first ? second + 1 : second]);
            }
            return options;
        }

        internal static NightWeapon RollWeapon(NightRun run, NightTrialSettings settings, NightTier tier)
        {
            if (run.RosterEnabled && run.Role == NightRole.Hunter && tier < NightTier.Gold &&
                run.Random.Next() < settings.HunterUpgradeChance)
                tier = (NightTier)((int)tier + 1);
            var affixes = tier switch
            {
                NightTier.Blue => new[] { RollAffix(run.Random, settings, tier, StandardAffixes) },
                NightTier.Purple => new[] { RollAffix(run.Random, settings, tier, PackAffixes),
                    RollAffix(run.Random, settings, tier, HandAffixes) },
                NightTier.Gold => new[] { RollAffix(run.Random, settings, tier, PackAffixes),
                    RollAffix(run.Random, settings, tier, SpecialAffixes) },
                _ => Array.Empty<NightWeaponAffix>()
            };
            var kind = run.RosterEnabled ? (NightWeaponKind)(int)(run.Random.Next() * NightRoster.WeaponCount) : NightWeaponKind.Greatsword;
            var element = NightElement.Neutral;
            if (kind == NightWeaponKind.PlainStaff)
                element = (NightElement)(int)(run.Random.Next() * 3);
            return new NightWeapon(run.NextId++, tier, affixes, kind, element);
        }

        private static NightWeaponAffix RollAffix(NightRandom random, NightTrialSettings settings, NightTier tier, NightAffix[] pool)
        {
            int total = 0;
            foreach (var kind in pool)
                total += settings.AffixWeight(kind);

            double draw = random.Next() * total;
            var picked = pool[^1];
            foreach (var kind in pool)
            {
                draw -= settings.AffixWeight(kind);
                if (draw < 0)
                {
                    picked = kind;
                    break;
                }
            }

            int level = (int)tier - 1;
            int value = picked switch
            {
                NightAffix.Edge => 8 + level * 4,
                NightAffix.Step => 4 + level * 2,
                NightAffix.Flame => 10 + level * 4,
                NightAffix.Guard => 3 + level * 2,
                NightAffix.Spirit => 1 + level,
                NightAffix.Renew => 2 + level,
                _ => 1
            };
            return new NightWeaponAffix(picked, value);
        }
    }

    internal struct NightStats
    {
        internal int Edge, Step, Flame, Guard, Spirit, Renew, Hp, Dash, Ignite;
        internal bool Refund, Punish, Wide, Rest, Focus, Charge;
        internal double Shear;

        internal static NightStats From(IReadOnlyList<NightWeapon> slots, int held, IReadOnlyList<NightTrait> traits,
            NightTrialSettings settings, NightAttributes attributes)
        {
            var result = new NightStats { Hp = attributes.MaxHp, Dash = DashFrames(settings.DashCooldown, attributes), Shear = 1 };
            for (int slot = 0; slot < slots.Count; slot++)
            {
                var weapon = slots[slot];
                if (weapon == null)
                    continue;
                foreach (var affix in weapon.Affixes)
                {
                    if (slot != held && !NightEquipment.IsPack(affix.Kind))
                        continue;
                    switch (affix.Kind)
                    {
                        case NightAffix.Edge: result.Edge += affix.Value; break;
                        case NightAffix.Step: result.Step += affix.Value; break;
                        case NightAffix.Flame: result.Flame += affix.Value; break;
                        case NightAffix.Guard: result.Guard += affix.Value; break;
                        case NightAffix.Spirit: result.Spirit += affix.Value; break;
                        case NightAffix.Renew: result.Renew += affix.Value; break;
                        case NightAffix.Refund: result.Refund = true; break;
                        case NightAffix.Punish: result.Punish = true; break;
                        case NightAffix.Wide: result.Wide = true; break;
                    }
                }
            }

            foreach (var trait in traits)
            {
                switch (trait)
                {
                    case NightTrait.Strong: result.Hp += 10; break;
                    case NightTrait.Quick: result.Dash = DashFrames(settings.QuickDashCooldown, attributes); break;
                    case NightTrait.Rest: result.Rest = true; break;
                    case NightTrait.Solid: result.Guard += 10; break;
                    case NightTrait.Focus: result.Focus = true; break;
                    case NightTrait.Shear: result.Shear = 1.12; break;
                    case NightTrait.Charge: result.Charge = true; break;
                    case NightTrait.Ignite: result.Ignite = 25; break;
                    case NightTrait.Heart: result.Hp += 20; break;
                }
            }
            result.Guard = Math.Min(40, result.Guard);
            return result;
        }

        private static int DashFrames(int frames, NightAttributes attributes) => Math.Max(1, frames + attributes.DashOffset);
    }
}
