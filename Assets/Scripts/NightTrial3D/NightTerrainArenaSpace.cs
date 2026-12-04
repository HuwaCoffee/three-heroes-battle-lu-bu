using System;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightTerrainArenaSpace : INightArenaSpace
    {
        private readonly NightTerrainController _terrain;
        private readonly float _footprintRadius;

        public NightPoint PlayerSpawn { get; }
        public NightPoint EnemySpawn { get; }
        public NightPoint GatePosition { get; }

        public NightTerrainArenaSpace(NightTerrainController terrain, Vector3? gateWorld = null)
        {
            if (terrain == null)
                throw new ArgumentNullException(nameof(terrain));
            if (terrain.Grid == null)
                throw new ArgumentException("地形导航网格尚未初始化。", nameof(terrain));

            _terrain = terrain;
            _footprintRadius = NightHeightGrid.DefaultFootprintRadius * terrain.Config.CombatScale;
            var layout = DefaultNightArenaSpace.Instance;
            PlayerSpawn = ClampDropPosition(layout.PlayerSpawn);
            EnemySpawn = ClampDropPosition(layout.EnemySpawn);
            GatePosition = ClampDropPosition(gateWorld.HasValue ? _terrain.WorldToLogic(gateWorld.Value) : layout.GatePosition);
        }

        public NightPoint ResolveMove(NightPoint from, NightPoint delta) => _terrain.ResolveLogicMove(from, delta, _footprintRadius);
        public NightPoint ClampDropPosition(NightPoint preferred) => _terrain.ClampLogicToWalkable(preferred, _footprintRadius);

        public bool IsBulletInside(NightPoint position)
        {
            var world = _terrain.LogicToXZ(position);
            return _terrain.Grid.IsInsideBounds(world.x, world.z, 0f);
        }

        public double GroundHeight(NightPoint position) =>
            _terrain.LogicToWorld(position).y * (double)_terrain.Config.LogicUnitsPerMeter;

        public bool IsProjectilePathClear(NightPoint from, NightPoint to, double height) =>
            _terrain.IsProjectilePathClear(_terrain.ProjectileToWorld(from, height), _terrain.ProjectileToWorld(to, height));

        public bool TryGrappleGround(NightPoint from, NightPoint direction, double min, double max, out NightPoint target, double? preferred = null)
        {
            const double searchStep = 10;
            double startHeight = GroundHeight(from);
            var hand = _terrain.ProjectileToWorld(from, startHeight + 55);
            int samples = (int)Math.Ceiling((max - min) / searchStep);
            double desired = Math.Clamp(preferred ?? min, min, max);
            for (int i = 0; i <= samples; i++)
            {
                double farther = Math.Min(max, desired + i * searchStep);
                if ((i == 0 || desired + (i - 1) * searchStep < max) && TryAnchor(farther, out target))
                    return true;
                double nearer = Math.Max(min, desired - i * searchStep);
                if (i > 0 && desired - (i - 1) * searchStep > min && TryAnchor(nearer, out target))
                    return true;
            }
            target = default;
            return false;

            bool TryAnchor(double distance, out NightPoint anchorPoint)
            {
                anchorPoint = from + direction * distance;
                if (!_terrain.IsLogicWalkable(anchorPoint, _footprintRadius))
                    return false;
                double endHeight = GroundHeight(anchorPoint);
                var anchor = _terrain.ProjectileToWorld(anchorPoint, endHeight + 12);
                return _terrain.IsProjectilePathClear(hand, anchor) && CanFlyTo(from, anchorPoint, startHeight, endHeight);
            }
        }

        private bool CanFlyTo(NightPoint from, NightPoint to, double startHeight, double endHeight)
        {
            var previous = _terrain.ProjectileToWorld(from, startHeight + 12);
            var delta = to - from;
            int samples = (int)Math.Ceiling(delta.Length / 20);
            for (int i = 1; i <= samples; i++)
            {
                double progress = (double)i / samples;
                double height = NightGeometry.GrappleFlightHeight(startHeight, endHeight, progress);
                var next = _terrain.ProjectileToWorld(from + delta * progress, height + 12);
                if (!_terrain.IsProjectilePathClear(previous, next))
                    return false;
                previous = next;
            }
            return true;
        }
    }
}
