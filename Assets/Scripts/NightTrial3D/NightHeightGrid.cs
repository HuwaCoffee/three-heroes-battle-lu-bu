using System;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightHeightGrid
    {
        public const float DefaultFootprintRadius = 0.35f;

        private const float MaxMoveStep = 0.35f;
        private const float RecoverySearchRadius = 8f;
        private const float SearchRingStep = 0.75f;
        private const int SearchDirectionCount = 16;
        private const float FootprintSlopeAllowance = 1.35f;
        private const float FootprintHeightTolerance = 0.18f;
        private const float SmoothingBlend = 0.5f;

        private static readonly Vector2[] _searchDirections = CreateSearchDirections();
        private readonly float[,] _heights;
        private readonly int _lastX;
        private readonly int _lastZ;
        private readonly Vector2 _spacing;
        private readonly float _moveStepLimit;
        private readonly float _maxWalkableGrade;

        public Vector3 Origin { get; }
        public Vector3 Size { get; }
        public float MaxWalkableSlopeAngle { get; }
        public float MinWalkableHeight { get; }

        private NightHeightGrid(float[,] heights, Vector3 origin, Vector3 size,
            float maxWalkableSlopeAngle, float minWalkableHeight)
        {
            _lastX = heights.GetLength(1) - 1;
            _lastZ = heights.GetLength(0) - 1;
            if (_lastX < 1 || _lastZ < 1)
                throw new ArgumentException("地形沿 X 和 Z 至少各需要两个高度采样点。", nameof(heights));
            if (!(size.x > 0f && size.y > 0f && size.z > 0f))
                throw new ArgumentOutOfRangeException(nameof(size), "地形尺寸的三个轴都必须大于零。");

            _heights = heights;
            Origin = origin;
            Size = size;
            MaxWalkableSlopeAngle = Mathf.Clamp(maxWalkableSlopeAngle, 0f, 90f);
            MinWalkableHeight = Mathf.Max(0f, minWalkableHeight);
            _spacing = new Vector2(size.x / _lastX, size.z / _lastZ);
            // 细密网格仍需检查每一格，以免 0.35 米子步跨过窄崖。
            _moveStepLimit = Mathf.Min(MaxMoveStep, Mathf.Min(_spacing.x, _spacing.y));
            _maxWalkableGrade = MaxWalkableSlopeAngle >= 90f
                ? float.PositiveInfinity
                : Mathf.Tan(MaxWalkableSlopeAngle * Mathf.Deg2Rad);
        }

        public static NightHeightGrid FromNormalizedHeights(float[,] heights, Vector3 origin, Vector3 size,
            float maxWalkableSlopeAngle, float minWalkableHeight)
        {
            if (heights == null)
                throw new ArgumentNullException(nameof(heights));

            return new NightHeightGrid((float[,])heights.Clone(), origin, size, maxWalkableSlopeAngle, minWalkableHeight);
        }

        public static NightHeightGrid FromTerrain(Terrain terrain, NightTerrainConfig config)
        {
            if (terrain == null)
                throw new ArgumentNullException(nameof(terrain));
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            var data = terrain.terrainData;
            if (data == null)
                throw new ArgumentException("Terrain 未绑定 TerrainData。", nameof(terrain));

            int resolution = data.heightmapResolution;
            var heights = data.GetHeights(0, 0, resolution, resolution);
            return new NightHeightGrid(heights, terrain.transform.position, data.size,
                config.MaxWalkableSlopeAngle, config.MinWalkableHeight);
        }

        public static float[,] SampleGrayscaleHeights(Color32[] pixels, int texWidth, int texHeight,
            int targetResolution, int smoothPasses)
        {
            if (pixels == null)
                throw new ArgumentNullException(nameof(pixels));
            if (texWidth < 1 || texHeight < 1 || (long)texWidth * texHeight != pixels.Length)
                throw new ArgumentException("高度图像素数量与纹理宽高不一致。", nameof(pixels));
            if (targetResolution < 2)
                throw new ArgumentOutOfRangeException(nameof(targetResolution), "高度图分辨率至少为 2。");

            var heights = new float[targetResolution, targetResolution];
            float xScale = (texWidth - 1f) / (targetResolution - 1);
            float zScale = (texHeight - 1f) / (targetResolution - 1);
            // GetPixels32 的首行在图像底部，对应地形南侧 z = 0。
            for (int z = 0; z < targetResolution; z++)
            {
                float sourceZ = z * zScale;
                int south = Mathf.FloorToInt(sourceZ);
                int north = Mathf.Min(south + 1, texHeight - 1);
                for (int x = 0; x < targetResolution; x++)
                {
                    float sourceX = x * xScale;
                    int west = Mathf.FloorToInt(sourceX);
                    int east = Mathf.Min(west + 1, texWidth - 1);
                    float southValue = Mathf.Lerp(pixels[south * texWidth + west].r,
                        pixels[south * texWidth + east].r, sourceX - west);
                    float northValue = Mathf.Lerp(pixels[north * texWidth + west].r,
                        pixels[north * texWidth + east].r, sourceX - west);
                    heights[z, x] = Mathf.Lerp(southValue, northValue, sourceZ - south) / byte.MaxValue;
                }
            }

            return SmoothHeights(heights, Mathf.Clamp(smoothPasses, 0, NightTerrainConfig.MaxSmoothPasses));
        }

        public bool IsInsideBounds(float worldX, float worldZ, float margin = 1f)
        {
            margin = Mathf.Max(0f, margin);
            return worldX >= Origin.x + margin && worldX <= Origin.x + Size.x - margin
                && worldZ >= Origin.z + margin && worldZ <= Origin.z + Size.z - margin;
        }

        public float SampleHeight(float worldX, float worldZ) => Origin.y + SampleLocalHeight(worldX, worldZ);

        public Vector3 SampleNormal(float worldX, float worldZ)
        {
            Vector2 grade = SampleGrade(worldX, worldZ, _spacing.x, _spacing.y);
            return new Vector3(-grade.x, 1f, -grade.y).normalized;
        }

        public float SampleSlopeAngle(float worldX, float worldZ) =>
            Vector3.Angle(SampleNormal(worldX, worldZ), Vector3.up);

        public bool IsWalkable(float worldX, float worldZ, float footprintRadius = DefaultFootprintRadius)
        {
            float radius = Mathf.Max(0f, footprintRadius);
            if (!IsInsideBounds(worldX, worldZ, radius))
                return false;

            float centerHeight = SampleLocalHeight(worldX, worldZ);
            if (centerHeight < MinWalkableHeight || SampleSlopeAngle(worldX, worldZ) > MaxWalkableSlopeAngle)
                return false;
            if (radius == 0f)
                return true;

            float maxHeightDelta = radius * _maxWalkableGrade * FootprintSlopeAllowance + FootprintHeightTolerance;
            return IsWalkableSample(worldX + radius, worldZ, centerHeight, maxHeightDelta)
                && IsWalkableSample(worldX - radius, worldZ, centerHeight, maxHeightDelta)
                && IsWalkableSample(worldX, worldZ + radius, centerHeight, maxHeightDelta)
                && IsWalkableSample(worldX, worldZ - radius, centerHeight, maxHeightDelta);
        }

        public Vector3 ResolveWorldMove(Vector3 fromWorld, Vector3 deltaXZ, float footprintRadius = DefaultFootprintRadius)
        {
            if (!IsWalkable(fromWorld.x, fromWorld.z, footprintRadius))
            {
                if (!TryFindNearestWalkable(fromWorld, RecoverySearchRadius, out Vector3 recovered, footprintRadius))
                    return GroundPoint(fromWorld.x, fromWorld.z);

                fromWorld = recovered;
            }

            var current = new Vector2(fromWorld.x, fromWorld.z);
            var displacement = new Vector2(deltaXZ.x, deltaXZ.z);
            int stepCount = Mathf.CeilToInt(displacement.magnitude / _moveStepLimit);
            if (stepCount > 0)
            {
                Vector2 step = displacement / stepCount;
                for (int index = 0; index < stepCount; index++)
                {
                    if (!TryResolveStep(current, step, footprintRadius, out Vector2 next))
                        break;

                    current = next;
                }
            }

            return GroundPoint(current.x, current.y);
        }

        public bool TryFindNearestWalkable(Vector3 preferredWorld, float maxSearchRadius, out Vector3 resolvedWorld,
            float footprintRadius = DefaultFootprintRadius)
        {
            if (IsWalkable(preferredWorld.x, preferredWorld.z, footprintRadius))
            {
                resolvedWorld = GroundPoint(preferredWorld.x, preferredWorld.z);
                return true;
            }

            int ringCount = Mathf.CeilToInt(maxSearchRadius / SearchRingStep);
            for (int ring = 1; ring <= ringCount; ring++)
            {
                float radius = Mathf.Min(ring * SearchRingStep, maxSearchRadius);
                foreach (Vector2 direction in _searchDirections)
                {
                    float x = preferredWorld.x + direction.x * radius;
                    float z = preferredWorld.z + direction.y * radius;
                    if (IsWalkable(x, z, footprintRadius))
                    {
                        resolvedWorld = GroundPoint(x, z);
                        return true;
                    }
                }
            }

            resolvedWorld = preferredWorld;
            return false;
        }

        private float SampleLocalHeight(float worldX, float worldZ)
        {
            float x = Mathf.Clamp((worldX - Origin.x) / _spacing.x, 0f, _lastX);
            float z = Mathf.Clamp((worldZ - Origin.z) / _spacing.y, 0f, _lastZ);
            int west = Mathf.FloorToInt(x);
            int south = Mathf.FloorToInt(z);
            int east = Mathf.Min(west + 1, _lastX);
            int north = Mathf.Min(south + 1, _lastZ);
            float southHeight = Mathf.Lerp(_heights[south, west], _heights[south, east], x - west);
            float northHeight = Mathf.Lerp(_heights[north, west], _heights[north, east], x - west);
            return Mathf.Lerp(southHeight, northHeight, z - south) * Size.y;
        }

        private Vector2 SampleGrade(float worldX, float worldZ, float halfWidth, float halfDepth)
        {
            float maxX = Origin.x + Size.x;
            float maxZ = Origin.z + Size.z;
            worldX = Mathf.Clamp(worldX, Origin.x, maxX);
            worldZ = Mathf.Clamp(worldZ, Origin.z, maxZ);
            float west = Mathf.Max(Origin.x, worldX - halfWidth);
            float east = Mathf.Min(maxX, worldX + halfWidth);
            float south = Mathf.Max(Origin.z, worldZ - halfDepth);
            float north = Mathf.Min(maxZ, worldZ + halfDepth);
            return new Vector2(
                (SampleLocalHeight(east, worldZ) - SampleLocalHeight(west, worldZ)) / (east - west),
                (SampleLocalHeight(worldX, north) - SampleLocalHeight(worldX, south)) / (north - south));
        }

        private bool IsWalkableSample(float x, float z, float centerHeight, float maxHeightDelta)
        {
            float height = SampleLocalHeight(x, z);
            return height >= MinWalkableHeight && Mathf.Abs(height - centerHeight) <= maxHeightDelta
                && SampleSlopeAngle(x, z) <= MaxWalkableSlopeAngle;
        }

        private bool TryResolveStep(Vector2 current, Vector2 step, float footprintRadius, out Vector2 next)
        {
            next = current + step;
            if (IsWalkable(next.x, next.y, footprintRadius))
                return true;

            // 用足迹宽度看梯度，即使中心仍在平地，触到陡崖的脚边也能提供切线方向。
            Vector2 grade = SampleGrade(next.x, next.y, Mathf.Max(_spacing.x, footprintRadius),
                Mathf.Max(_spacing.y, footprintRadius));
            var tangent = new Vector2(-grade.y, grade.x).normalized;
            next = current + tangent * Vector2.Dot(step, tangent);
            if (!next.Equals(current) && IsWalkable(next.x, next.y, footprintRadius))
                return true;

            next = new Vector2(current.x + step.x, current.y);
            if (step.x != 0f && IsWalkable(next.x, next.y, footprintRadius))
                return true;

            next = new Vector2(current.x, current.y + step.y);
            return step.y != 0f && IsWalkable(next.x, next.y, footprintRadius);
        }

        private Vector3 GroundPoint(float x, float z) => new Vector3(x, SampleHeight(x, z), z);

        private static float[,] SmoothHeights(float[,] heights, int passes)
        {
            if (passes == 0)
                return heights;

            int last = heights.GetLength(0) - 1;
            var smoothed = new float[last + 1, last + 1];
            for (int pass = 0; pass < passes; pass++)
            {
                for (int z = 0; z <= last; z++)
                {
                    int south = Mathf.Max(z - 1, 0);
                    int north = Mathf.Min(z + 1, last);
                    for (int x = 0; x <= last; x++)
                    {
                        int west = Mathf.Max(x - 1, 0);
                        int east = Mathf.Min(x + 1, last);
                        float sum = heights[south, west] + heights[south, x] + heights[south, east]
                            + heights[z, west] + heights[z, x] + heights[z, east]
                            + heights[north, west] + heights[north, x] + heights[north, east];
                        smoothed[z, x] = Mathf.Lerp(heights[z, x], sum / 9f, SmoothingBlend);
                    }
                }

                (heights, smoothed) = (smoothed, heights);
            }

            return heights;
        }

        private static Vector2[] CreateSearchDirections()
        {
            var directions = new Vector2[SearchDirectionCount];
            for (int index = 0; index < directions.Length; index++)
            {
                float angle = index * (2f * Mathf.PI / SearchDirectionCount);
                directions[index] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }

            return directions;
        }
    }
}
