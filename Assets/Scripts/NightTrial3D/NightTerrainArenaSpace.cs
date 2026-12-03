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
    }
}
