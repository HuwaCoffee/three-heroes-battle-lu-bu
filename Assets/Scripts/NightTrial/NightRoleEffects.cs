using System.Collections.Generic;

namespace NightTrial
{
    internal sealed class NightRoleEffects
    {
        internal int BardBoostUntil, NextManaPulse;
        internal int MarkUntil, EnemyRootUntil, TrapWindowUntil, NextTrap, TrapsLeft;
        internal NightEnemy MarkTarget, RootTarget;
        internal NightField Field;
        internal NightSummon Summon;
        internal readonly List<NightTrap> Traps = new();
        internal readonly List<NightMagicBolt> Bolts = new();
        internal readonly List<NightStrikeTrace> Traces = new();

        internal void Clear()
        {
            BardBoostUntil = NextManaPulse = MarkUntil = EnemyRootUntil = TrapWindowUntil = NextTrap = TrapsLeft = 0;
            MarkTarget = RootTarget = null;
            Field = default;
            Summon = null;
            Traps.Clear();
            Bolts.Clear();
            Traces.Clear();
        }
    }

    internal struct NightField
    {
        internal NightPoint Position;
        internal int Until, NextPulse;
        internal NightElement Element;
    }

    internal sealed class NightSummon : NightActor
    {
        internal int Until, NextPulse, MaxHealth;
        internal NightElement Element;
    }

    internal readonly struct NightTrap
    {
        internal readonly NightPoint Position;
        internal readonly int ArmedAt, Expires;
        internal NightTrap(NightPoint position, int armedAt, int expires) =>
            (Position, ArmedAt, Expires) = (position, armedAt, expires);
    }

    internal readonly struct NightStrikeTrace
    {
        internal readonly NightPoint From, To;
        internal readonly double Height;
        internal readonly int Until;
        internal readonly uint Color;

        internal NightStrikeTrace(NightPoint from, NightPoint to, double height, int until, uint color) =>
            (From, To, Height, Until, Color) = (from, to, height, until, color);
    }

    internal struct NightMagicBolt
    {
        internal NightPoint Position, Direction;
        internal double Height, Distance;
        internal NightActionState Attack;
        internal NightAttackSpec Spec;
        internal NightElement Element;
        internal int CompanionDamage;
        internal int BowDamage, BowLaunchFrame;
        internal NightBoon? CastBoon;
    }
}
