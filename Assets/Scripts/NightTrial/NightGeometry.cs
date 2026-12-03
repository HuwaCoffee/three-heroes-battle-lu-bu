using System;

namespace NightTrial
{
    public readonly struct NightPoint
    {
        public double X { get; }
        public double Y { get; }
        public double Length => Math.Sqrt(X * X + Y * Y);

        public NightPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        public static NightPoint operator +(NightPoint a, NightPoint b) => new(a.X + b.X, a.Y + b.Y);
        public static NightPoint operator -(NightPoint a, NightPoint b) => new(a.X - b.X, a.Y - b.Y);
        public static NightPoint operator *(NightPoint point, double scale) => new(point.X * scale, point.Y * scale);
        public static double Distance(NightPoint a, NightPoint b) => (a - b).Length;
        public static double Angle(NightPoint from, NightPoint to) => Math.Atan2(to.Y - from.Y, to.X - from.X);
        public static NightPoint Unit(double angle) => new(Math.Cos(angle), Math.Sin(angle));
    }

    internal static class NightGeometry
    {
        internal const int Width = 1280;
        internal const int Height = 760;
        internal const int StepsPerSecond = 60;
        internal const int FieldX = 487;
        internal const int FieldY = 287;
        internal static readonly NightPoint GatePosition = new(0, -237);

        internal static NightPoint Project(NightPoint point, double height = 0) =>
            new(640 + point.X + point.Y * .17, 411 + point.Y * .60 - height);

        internal static NightPoint Unproject(NightPoint point)
        {
            double y = (point.Y - 411) / .60;
            return new NightPoint(point.X - 640 - y * .17, y);
        }

        internal static NightPoint ProjectDirection(double angle)
        {
            double y = Math.Sin(angle);
            return new NightPoint(Math.Cos(angle) + y * .17, y * .60);
        }

        internal static double AngleGap(double angle, double reference) =>
            Math.Atan2(Math.Sin(angle - reference), Math.Cos(angle - reference));

        internal static bool SectorHit(NightPoint origin, NightPoint target, double reach, double angle, double halfArc)
        {
            double distance = NightPoint.Distance(origin, target);
            return distance <= reach && (distance < 32 || Math.Abs(AngleGap(NightPoint.Angle(origin, target), angle)) <= halfArc);
        }

        internal static NightPoint ClampToArena(NightPoint point)
        {
            const int corner = 49;
            double x = Math.Clamp(point.X, -FieldX, FieldX);
            double y = Math.Clamp(point.Y, -FieldY, FieldY);
            double over = Math.Max(0, Math.Abs(x) + Math.Abs(y) - (FieldX + FieldY - corner)) * .5;
            return new NightPoint(x - Math.Sign(x) * over, y - Math.Sign(y) * over);
        }

        internal static bool PointsAtEnemy(NightPoint pointer, NightEnemy enemy)
        {
            NightPoint relative = pointer - Project(enemy.Position);
            double dx = Math.Abs(relative.X);
            double dy = relative.Y - (enemy.Mode == NightEnemyMode.Broken ? 21 : 0);
            if (dy >= -55 && dy <= 12)
                return dx <= 32;
            if (dy >= -100 && dy < -55)
                return dx <= 46;
            return dy >= -137 && dy < -100 && dx <= 30;
        }

        internal static int Round(double value) => (int)Math.Floor(value + .5);

        internal static double GrappleFlightHeight(double start, double end, double progress) =>
            start + (end - start) * progress + 55 * Math.Sin(progress * Math.PI);
    }

    internal sealed class NightRandom
    {
        private uint _state;

        internal NightRandom(uint seed) => _state = seed;

        internal double Next()
        {
            unchecked
            {
                _state += 0x6D2B79F5u;
                uint value = (_state ^ (_state >> 15)) * (_state | 1u);
                value ^= value + (value ^ (value >> 7)) * (value | 61u);
                return (value ^ (value >> 14)) / 4294967296.0;
            }
        }
    }
}
