using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    public interface INightArenaSpace
    {
        NightPoint PlayerSpawn { get; }
        NightPoint EnemySpawn { get; }
        NightPoint GatePosition { get; }
        NightPoint ResolveMove(NightPoint from, NightPoint delta);
        NightPoint ClampDropPosition(NightPoint preferred);
        bool IsBulletInside(NightPoint position);
    }

    public sealed class DefaultNightArenaSpace : INightArenaSpace
    {
        public static DefaultNightArenaSpace Instance { get; } = new();

        private DefaultNightArenaSpace() { }

        public NightPoint PlayerSpawn => new(-166, 59);
        public NightPoint EnemySpawn => new(154, -45);
        public NightPoint GatePosition => NightGeometry.GatePosition;

        public NightPoint ResolveMove(NightPoint from, NightPoint delta) => ClampToArena(from + delta);
        public NightPoint ClampDropPosition(NightPoint preferred) => ClampToArena(preferred);
        public bool IsBulletInside(NightPoint position) =>
            Math.Abs(position.X) < FieldX + 28 && Math.Abs(position.Y) < FieldY + 28;

        internal static NightPoint ClampRoundRewardCenter(NightPoint where) =>
            new(Math.Clamp(where.X, -407, 407), Math.Clamp(where.Y, -220, 210));
    }
}
