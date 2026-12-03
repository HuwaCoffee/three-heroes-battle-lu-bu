using System;
using QFramework;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightTerrainController : MonoBehaviour, IController
    {
        private const float DefaultRaycastDistance = 500f;
        private const float DefaultWalkabilityRadius = 0.25f;

        [SerializeField] private Terrain terrain;
        [SerializeField] private TerrainCollider terrainCollider;
        [SerializeField] private NightTerrainConfig config;

        private NightHeightGrid _grid;

        public Terrain Terrain => terrain;
        public TerrainCollider TerrainCollider => terrainCollider;
        public NightTerrainConfig Config => config;
        public NightHeightGrid Grid => _grid;
        public Vector3 WorldAnchor { get; private set; }

        private NightHeightGrid NavigationGrid => _grid ?? throw new InvalidOperationException("地形导航网格尚未初始化。");

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void OnEnable() => RefreshNavigationGrid();

        public void RefreshNavigationGrid()
        {
            _grid = null;
            WorldAnchor = default;
            if (terrain == null || terrainCollider == null || config == null || terrain.terrainData == null)
            {
                Debug.LogError("请为渡夜地形控制器绑定 Terrain、TerrainData、TerrainCollider 和地形配置。", this);
                return;
            }

            if (terrainCollider.terrainData != terrain.terrainData)
            {
                Debug.LogError("渡夜地形的 Terrain 和 TerrainCollider 必须绑定同一份 TerrainData。", this);
                return;
            }

            _grid = NightHeightGrid.FromTerrain(terrain, config);
            Vector2 localAnchor = config.WorldOriginXZ;
            Vector3 preferredAnchor = _grid.Origin + new Vector3(localAnchor.x, 0f, localAnchor.y);
            preferredAnchor = ClampToTerrainBounds(preferredAnchor);
            if (TryFindWalkable(preferredAnchor, NightHeightGrid.DefaultFootprintRadius, out Vector3 anchor))
            {
                WorldAnchor = anchor;
            }
            else
            {
                WorldAnchor = SnapToGround(preferredAnchor);
                Debug.LogWarning("未在地形上找到可通行的逻辑原点，请检查锚点和通行参数。", this);
            }
        }

        public Vector3 LogicToWorld(NightPoint logicPoint, float yOffset = 0f) =>
            SnapToGround(LogicToXZ(logicPoint), yOffset);

        public NightPoint WorldToLogic(Vector3 worldPos)
        {
            double unitsPerMeter = config.LogicUnitsPerMeter;
            return new NightPoint(((double)worldPos.x - WorldAnchor.x) * unitsPerMeter,
                ((double)WorldAnchor.z - worldPos.z) * unitsPerMeter);
        }

        public Vector3 SnapToGround(Vector3 worldPos, float yOffset = 0f)
        {
            worldPos.y = NavigationGrid.SampleHeight(worldPos.x, worldPos.z) + yOffset;
            return worldPos;
        }

        public NightPoint ResolveLogicMove(NightPoint fromLogic, NightPoint deltaLogic,
            float footprintRadius = NightHeightGrid.DefaultFootprintRadius)
        {
            double unitsPerMeter = config.LogicUnitsPerMeter;
            var deltaWorld = new Vector3((float)(deltaLogic.X / unitsPerMeter), 0f, (float)(-deltaLogic.Y / unitsPerMeter));
            return WorldToLogic(NavigationGrid.ResolveWorldMove(LogicToXZ(fromLogic), deltaWorld, footprintRadius));
        }

        public bool IsLogicWalkable(NightPoint logicPoint, float footprintRadius = DefaultWalkabilityRadius)
        {
            if (_grid == null)
                return false;

            Vector3 worldPos = LogicToXZ(logicPoint);
            return _grid.IsWalkable(worldPos.x, worldPos.z, footprintRadius);
        }

        public NightPoint ClampLogicToWalkable(NightPoint preferredLogic,
            float footprintRadius = NightHeightGrid.DefaultFootprintRadius)
        {
            Vector3 preferred = ClampToTerrainBounds(LogicToXZ(preferredLogic));
            if (TryFindWalkable(preferred, footprintRadius, out Vector3 resolved))
                return WorldToLogic(resolved);

            return NavigationGrid.IsWalkable(WorldAnchor.x, WorldAnchor.z, footprintRadius) ? default : preferredLogic;
        }

        public bool TryRaycastGround(Ray ray, out Vector3 worldHit, float maxDistance = DefaultRaycastDistance)
        {
            if (_grid != null && maxDistance > 0f)
            {
                if (terrainCollider != null && terrainCollider.Raycast(ray, out RaycastHit hit, maxDistance))
                {
                    worldHit = hit.point;
                    return true;
                }

                var groundPlane = new Plane(Vector3.up, WorldAnchor);
                if (groundPlane.Raycast(ray, out float distance) && distance <= maxDistance)
                {
                    worldHit = ray.GetPoint(distance);
                    return true;
                }
            }

            worldHit = default;
            return false;
        }

        internal Vector3 ProjectileToWorld(NightPoint position, double height)
        {
            var world = LogicToXZ(position);
            world.y = (float)(height / config.LogicUnitsPerMeter);
            return world;
        }

        internal bool IsProjectilePathClear(Vector3 from, Vector3 to)
        {
            // 从地形内部发出的射线可能不返回接触点。
            if (from.y <= NavigationGrid.SampleHeight(from.x, from.z) || to.y <= NavigationGrid.SampleHeight(to.x, to.z))
                return false;

            var delta = to - from;
            float distance = delta.magnitude;
            return distance == 0f || !terrainCollider.Raycast(new Ray(from, delta / distance), out _, distance);
        }

        internal Vector3 LogicToXZ(NightPoint logicPoint)
        {
            double unitsPerMeter = config.LogicUnitsPerMeter;
            return new Vector3(WorldAnchor.x + (float)(logicPoint.X / unitsPerMeter), WorldAnchor.y,
                WorldAnchor.z - (float)(logicPoint.Y / unitsPerMeter));
        }

        private Vector3 ClampToTerrainBounds(Vector3 worldPos)
        {
            var grid = NavigationGrid;
            worldPos.x = Mathf.Clamp(worldPos.x, grid.Origin.x, grid.Origin.x + grid.Size.x);
            worldPos.z = Mathf.Clamp(worldPos.z, grid.Origin.z, grid.Origin.z + grid.Size.z);
            return worldPos;
        }

        private bool TryFindWalkable(Vector3 preferred, float footprintRadius, out Vector3 resolved)
        {
            var grid = NavigationGrid;
            float searchRadius = new Vector2(grid.Size.x, grid.Size.z).magnitude;
            return grid.TryFindNearestWalkable(preferred, searchRadius, out resolved, footprintRadius);
        }
    }
}
