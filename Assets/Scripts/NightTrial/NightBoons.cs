using System;

namespace NightTrial
{
    public enum NightBoonGod { Thunder, Wind, Ember, Frost, Stone, Tide }
    public enum NightBoonSlot { Attack, Special, Cast, Dash, Call }

    public readonly struct NightBoon
    {
        public NightBoonGod God { get; }
        public NightBoonSlot Slot { get; }
        public int Rank { get; }
        public int Duo { get; }

        internal NightBoon(NightBoonGod god, NightBoonSlot slot, int rank, int duo = 0) =>
            (God, Slot, Rank, Duo) = (god, slot, rank, duo);

        public string Name => Duo == 0 ? $"{NightBoonCatalog.GodName(God)} · {NightBoonCatalog.SlotName(Slot)}" :
            NightBoonCatalog.DuoName(Duo);
        public string Description => NightBoonCatalog.Describe(this);
    }

    public sealed class NightBoonLoadout
    {
        private readonly NightBoon?[] _slots = new NightBoon?[NightBoonCatalog.SlotCount];
        private readonly bool[] _duos = new bool[NightBoonCatalog.DuoCount + 1];

        public NightBoon? this[NightBoonSlot slot] => _slots[(int)slot];
        public int Revision { get; private set; }
        public bool HasDuo(int duo) => duo > 0 && duo < _duos.Length && _duos[duo];

        internal void Take(NightBoon boon)
        {
            if (boon.Duo > 0)
                _duos[boon.Duo] = true;
            else
                _slots[(int)boon.Slot] = boon;
            Revision++;
        }

        internal int EligibleDuo(NightBoonGod god)
        {
            int duo = NightBoonCatalog.DuoFor(god);
            if (HasDuo(duo))
                return 0;
            var (first, firstSlot, second, secondSlot) = NightBoonCatalog.Recipe(duo);
            return this[firstSlot]?.God == first && this[secondSlot]?.God == second ? duo : 0;
        }
    }

    internal sealed class NightBoonReward
    {
        internal const int TeamSize = 3;
        internal const double Reach = 76;
        private readonly NightBoon[][] _offers = new NightBoon[TeamSize][];
        private readonly int[] _offerRevisions = new int[TeamSize];
        private readonly bool[] _claimed = new bool[TeamSize];
        private readonly uint _seed;
        private readonly int _rank;

        internal NightBoonGod God { get; }
        internal NightPoint Position { get; }

        internal NightBoonReward(NightBoonGod god, NightPoint position, int rank, uint seed) =>
            (God, Position, _rank, _seed) = (god, position, rank, seed);

        internal bool IsAvailable(int player) => (uint)player < TeamSize && !_claimed[player];

        internal NightBoon[] Open(int player, NightPoint position, NightBoonLoadout loadout)
        {
            if (!IsAvailable(player) || NightPoint.Distance(position, Position) > Reach)
                return Array.Empty<NightBoon>();

            if (_offers[player] == null || _offerRevisions[player] != loadout.Revision)
            {
                _offers[player] = Roll(new NightRandom(unchecked(_seed + (uint)player * 2654435761u)), loadout);
                _offerRevisions[player] = loadout.Revision;
            }
            return _offers[player];
        }

        internal bool TryClaim(int player, NightPoint position, int choice, NightBoonLoadout loadout)
        {
            if (!IsAvailable(player) ||
                (_offers[player] != null && _offerRevisions[player] != loadout.Revision))
                return false;

            var choices = Open(player, position, loadout);
            if ((uint)choice >= choices.Length)
                return false;

            var boon = choices[choice];
            if (boon.Duo > 0 && loadout.EligibleDuo(God) != boon.Duo)
                return false;

            loadout.Take(boon);
            _claimed[player] = true;
            return true;
        }

        private NightBoon[] Roll(NightRandom random, NightBoonLoadout loadout)
        {
            var slots = new[] { NightBoonSlot.Attack, NightBoonSlot.Special, NightBoonSlot.Cast, NightBoonSlot.Dash, NightBoonSlot.Call };
            for (int i = 0; i < 3; i++)
            {
                int j = i + (int)(random.Next() * (slots.Length - i));
                (slots[i], slots[j]) = (slots[j], slots[i]);
            }

            var choices = new NightBoon[3];
            for (int i = 0; i < choices.Length; i++)
            {
                var slot = slots[i];
                int rank = loadout[slot] is { } old && old.God != God
                    ? Math.Max(_rank, Math.Min(old.Rank + 1, 3)) : _rank;
                choices[i] = new NightBoon(God, slot, rank);
            }

            int duo = loadout.EligibleDuo(God);
            if (duo > 0 && (_rank >= 3 || random.Next() < .50))
                choices[2] = new NightBoon(God, default, _rank, duo);
            return choices;
        }
    }

    internal static class NightBoonCatalog
    {
        internal const int GodCount = 6;
        internal const int SlotCount = 5;
        internal const int DuoCount = 3;

        internal static string GodName(NightBoonGod god) => god switch
        {
            NightBoonGod.Thunder => "司雷",
            NightBoonGod.Wind => "长风",
            NightBoonGod.Ember => "守烬",
            NightBoonGod.Frost => "寒庭",
            NightBoonGod.Stone => "山誓",
            _ => "夜潮"
        };

        internal static string Theme(NightBoonGod god) => god switch
        {
            NightBoonGod.Thunder => "连锁雷击",
            NightBoonGod.Wind => "击退、冲刺斩",
            NightBoonGod.Ember => "灼烧",
            NightBoonGod.Frost => "减速",
            NightBoonGod.Stone => "削韧、冲刺斩",
            _ => "破韧追击"
        };

        internal static uint GodColor(NightBoonGod god) => god switch
        {
            NightBoonGod.Thunder => 0xF8D572FFu,
            NightBoonGod.Wind => 0x8ADAC1FFu,
            NightBoonGod.Ember => 0xF59670FFu,
            NightBoonGod.Frost => 0x8DC9F6FFu,
            NightBoonGod.Stone => 0xCEAD84FFu,
            _ => 0xC79CE9FFu
        };

        internal static bool AppliesToDashStrike(NightBoonGod god) =>
            god is NightBoonGod.Wind or NightBoonGod.Stone;

        internal static string SlotName(NightBoonSlot slot) => slot switch
        {
            NightBoonSlot.Attack => "普攻",
            NightBoonSlot.Special => "特攻",
            NightBoonSlot.Cast => "投弹",
            NightBoonSlot.Dash => "冲刺",
            _ => "神明援助"
        };

        internal static int DuoFor(NightBoonGod god) => god switch
        {
            NightBoonGod.Thunder or NightBoonGod.Wind => 1,
            NightBoonGod.Ember or NightBoonGod.Frost => 2,
            _ => 3
        };

        internal static (NightBoonGod, NightBoonSlot, NightBoonGod, NightBoonSlot) Recipe(int duo) => duo switch
        {
            1 => (NightBoonGod.Thunder, NightBoonSlot.Attack, NightBoonGod.Wind, NightBoonSlot.Dash),
            2 => (NightBoonGod.Ember, NightBoonSlot.Special, NightBoonGod.Frost, NightBoonSlot.Cast),
            _ => (NightBoonGod.Stone, NightBoonSlot.Special, NightBoonGod.Tide, NightBoonSlot.Call)
        };

        internal static string DuoName(int id) => id switch { 1 => "逐风引雷", 2 => "冷炉余火", _ => "山海回声" };

        internal static string DuoRecipe(int id)
        {
            var (first, firstSlot, second, secondSlot) = Recipe(id);
            return $"{GodName(first)}·{SlotName(firstSlot)} ＋ {GodName(second)}·{SlotName(secondSlot)}";
        }

        internal static int Power(NightBoon boon) => boon.God switch
        {
            NightBoonGod.Thunder => 5 + 3 * boon.Rank,
            NightBoonGod.Wind => 3 + 2 * boon.Rank,
            NightBoonGod.Ember => 9 + 3 * boon.Rank,
            NightBoonGod.Frost => 4 + 2 * boon.Rank,
            NightBoonGod.Stone => 3 + 2 * boon.Rank,
            _ => 5 + 2 * boon.Rank
        };

        internal static string Describe(NightBoon boon)
        {
            if (boon.Duo > 0)
                return boon.Duo switch
                {
                    1 => "冲刺斩命中额外引雷，对相邻敌人造成伤害。",
                    2 => "特攻命中被寒霜减速的目标时额外削韧。",
                    _ => "神明援助命中时额外重创敌人的架势。"
                };

            string effect = boon.God switch
            {
                NightBoonGod.Thunder => "附带雷击，并波及近处另一名敌人。",
                NightBoonGod.Wind => "附带风压并击退。",
                NightBoonGod.Ember => "点燃敌人，持续造成伤害。",
                NightBoonGod.Frost => "附带寒霜并短暂减速。",
                NightBoonGod.Stone => "显著提高削韧。",
                _ => "对已破韧的敌人造成额外伤害。"
            };
            string trigger = boon.Slot switch
            {
                NightBoonSlot.Dash => AppliesToDashStrike(boon.God) ? "冲刺斩命中时触发。" : "冲刺起步时触发。",
                NightBoonSlot.Call => "神力至少一格时按 T 援助，满四格时释放强化版。",
                NightBoonSlot.Cast => "E 技艺或神明授予的远程投弹命中时触发。",
                NightBoonSlot.Attack => "普攻与冲刺斩命中时触发。",
                _ => "武器特攻命中时触发。"
            };
            return $"{trigger}{effect} 赐福强度 {boon.Rank}";
        }
    }
}
