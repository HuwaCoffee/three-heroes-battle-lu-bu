using UnityEngine;

namespace NightTrial.World3D
{
    [CreateAssetMenu(menuName = "渡夜 3D/高度图地形配置")]
    public sealed class NightTerrainConfig : ScriptableObject
    {
        private const int MinResolution = 65;
        private const int MaxResolution = 1025;
        private const float MinPositiveValue = 0.01f;
        private const float ReferenceLogicUnitsPerMeter = 50f;
        internal const int MaxSmoothPasses = 4;

        [Tooltip("灰度高度图。黑色对应地形底部，白色对应地形最大高度，图像顶部朝北。")]
        [SerializeField] private Texture2D heightmapTexture;

        [Tooltip("Terrain 单边采样点数。重建时就近取 65 到 1025 之间的 2 的幂次加一。")]
        [SerializeField] private int heightmapResolution = 257;

        [Tooltip("地形尺寸（米）。X 为东西向宽度，Y 为最大相对高度，Z 为南北向长度。")]
        [SerializeField] private Vector3 terrainSize = new Vector3(180f, 12f, 200f);

        [Tooltip("重采样后的 3×3 轻度平滑次数。0 次保留原有采样值。")]
        [SerializeField, Range(0, MaxSmoothPasses)] private int smoothPasses = 1;

        [Tooltip("允许通行的最大坡角（度）。高于此坡角视为陡崖。")]
        [SerializeField, Range(0f, 90f)] private float maxWalkableSlopeAngle = 40f;

        [Tooltip("相对于地形底部的最低通行高度（米）。低于此高度视为深渊。")]
        [SerializeField, Min(0f)] private float minWalkableHeight = 1.5f;

        [Tooltip("每米对应的战斗逻辑单位数。数值越大，角色越小，攻击距离越短，移动越慢。50 为原比例。")]
        [SerializeField, Min(MinPositiveValue)] private float logicUnitsPerMeter = ReferenceLogicUnitsPerMeter;

        [Tooltip("逻辑原点在地形局部 XZ 上的初始锚点（米，向东、向北为正）。")]
        [SerializeField] private Vector2 worldOriginXZ = new Vector2(90f, 100f);

        [Tooltip("低地台地漫反射基础色（RGBA）。")]
        [SerializeField] private Color lowGroundColor = new Color(0.22f, 0.24f, 0.27f, 1f);

        [Tooltip("中台地漫反射基础色（RGBA）。")]
        [SerializeField] private Color midPlateauColor = new Color(0.28f, 0.33f, 0.30f, 1f);

        [Tooltip("高台地漫反射基础色（RGBA）。")]
        [SerializeField] private Color highPlateauColor = new Color(0.36f, 0.33f, 0.28f, 1f);

        [Tooltip("陡崖和深渊漫反射基础色（RGBA）。")]
        [SerializeField] private Color cliffRockColor = new Color(0.14f, 0.12f, 0.13f, 1f);

        public Texture2D HeightmapTexture => heightmapTexture;
        public int HeightmapResolution => NormalizeResolution(heightmapResolution);
        public Vector3 TerrainSize => new Vector3(
            Mathf.Max(MinPositiveValue, terrainSize.x),
            Mathf.Max(MinPositiveValue, terrainSize.y),
            Mathf.Max(MinPositiveValue, terrainSize.z));
        public int SmoothPasses => Mathf.Clamp(smoothPasses, 0, MaxSmoothPasses);
        public float MaxWalkableSlopeAngle => Mathf.Clamp(maxWalkableSlopeAngle, 0f, 90f);
        public float MinWalkableHeight => Mathf.Max(0f, minWalkableHeight);
        public float LogicUnitsPerMeter => Mathf.Max(MinPositiveValue, logicUnitsPerMeter);
        public float CombatScale => ReferenceLogicUnitsPerMeter / LogicUnitsPerMeter;
        public Vector2 WorldOriginXZ => worldOriginXZ;
        public Color LowGroundColor => lowGroundColor;
        public Color MidPlateauColor => midPlateauColor;
        public Color HighPlateauColor => highPlateauColor;
        public Color CliffRockColor => cliffRockColor;

        public static int NormalizeResolution(int requested)
        {
            int clamped = Mathf.Clamp(requested, MinResolution, MaxResolution);
            return Mathf.ClosestPowerOfTwo(clamped - 1) + 1;
        }
    }
}
