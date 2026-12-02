using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace NightTrial.World3D.Editor
{
    public static class NightTerrainBuilder
    {
        private const string RootFolder = "Assets/NightTrial3D";
        private const string TerrainFolder = RootFolder + "/Terrain";
        private const string LayerFolder = TerrainFolder + "/Layers";
        private const string TextureFolder = TerrainFolder + "/Textures";
        private const string SampleHeightmapPath = RootFolder + "/Maps/BelShirVestigeLE_Heightmap.png";
        private const string ConfigPath = RootFolder + "/NightTerrainConfig.asset";
        private const string TerrainDataPath = TerrainFolder + "/BelShirVestigeLE_TerrainData.asset";
        private const string MaterialPath = TerrainFolder + "/NightTerrainLit.mat";

        private const int LayerTextureSize = 64;
        private const float LayerTileMeters = 8f;
        private const float StoneNoiseFrequency = 4f;
        private const float GrainNoiseFrequency = 23f;
        private const float StoneNoiseStrength = 0.16f;
        private const float GrainNoiseStrength = 0.12f;
        private const int AlphamapResolution = 128;
        private const float CliffSlopeRatio = 0.9f;
        private const float CliffSlopeFeather = 5f;
        private const float AbyssHeightFeather = 0.45f;
        private const float MidPlateauBlendStart = 0.42f;
        private const float MidPlateauBlendEnd = 0.59f;
        private const float HighPlateauBlendStart = 0.74f;
        private const float HighPlateauBlendEnd = 0.90f;

        [MenuItem("渡夜 3D/从高度图重建地形")]
        private static void RebuildTerrain() => BuildOrUpdateTerrainAssets(out _, out _);

        public static TerrainData BuildOrUpdateTerrainAssets(out NightTerrainConfig config, out Material terrainMaterial)
        {
            EnsureFolder("Assets", "NightTrial3D");
            EnsureFolder(RootFolder, "Terrain");
            EnsureFolder(TerrainFolder, "Layers");
            EnsureFolder(TerrainFolder, "Textures");

            config = LoadOrCreateAsset(ConfigPath, ScriptableObject.CreateInstance<NightTerrainConfig>);
            bool useSample = config.HeightmapTexture == null;
            string heightmapPath = useSample ? SampleHeightmapPath : AssetDatabase.GetAssetPath(config.HeightmapTexture);
            Texture2D heightmap = PrepareHeightmap(heightmapPath);
            if (useSample)
            {
                using var serializedConfig = new SerializedObject(config);
                serializedConfig.FindProperty("heightmapTexture").objectReferenceValue = heightmap;
                serializedConfig.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(config);
            }

            int resolution = config.HeightmapResolution;
            Vector3 size = config.TerrainSize;
            float[,] heights = NightHeightGrid.SampleGrayscaleHeights(heightmap.GetPixels32(), heightmap.width,
                heightmap.height, resolution, config.SmoothPasses);
            var grid = NightHeightGrid.FromNormalizedHeights(heights, Vector3.zero, size,
                config.MaxWalkableSlopeAngle, config.MinWalkableHeight);

            terrainMaterial = BuildMaterial();
            TerrainLayer[] layers =
            {
                BuildLayer("LowGround", config.LowGroundColor, 7f),
                BuildLayer("MidPlateau", config.MidPlateauColor, 23f),
                BuildLayer("HighPlateau", config.HighPlateauColor, 43f),
                BuildLayer("CliffRock", config.CliffRockColor, 67f)
            };

            var terrainData = LoadOrCreateAsset(TerrainDataPath, () => new TerrainData());
            terrainData.heightmapResolution = resolution;
            terrainData.size = size;
            terrainData.SetHeights(0, 0, heights);
            terrainData.terrainLayers = layers;
            terrainData.alphamapResolution = AlphamapResolution;
            terrainData.SetAlphamaps(0, 0, BuildAlphamap(grid));
            EditorUtility.SetDirty(terrainData);
            AssetDatabase.SaveAssetIfDirty(terrainData);

            int refreshed = RefreshOpenSceneControllers(terrainData, terrainMaterial);
            Debug.Log($"渡夜 3D 地形已重建。使用 {heightmap.name}，高度分辨率 {resolution}×{resolution}，" +
                $"刷新了 {refreshed} 个场景地形控制器。资源位于 {TerrainFolder}。", terrainData);
            return terrainData;
        }

        private static Texture2D PrepareHeightmap(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                throw new InvalidOperationException($"找不到可导入的灰度高度图：{path}");

            if (!importer.isReadable || importer.sRGBTexture || importer.mipmapEnabled
                || importer.textureCompression != TextureImporterCompression.Uncompressed
                || importer.npotScale != TextureImporterNPOTScale.None)
            {
                importer.isReadable = true;
                importer.sRGBTexture = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.SaveAndReimport();
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
                throw new InvalidOperationException($"无法加载灰度高度图：{path}");

            return texture;
        }

        private static TerrainLayer BuildLayer(string name, Color baseColor, float seed)
        {
            string texturePath = $"{TextureFolder}/{name}.png";
            Texture2D texture = WriteLayerTexture(texturePath, baseColor, seed);
            var layer = LoadOrCreateAsset($"{LayerFolder}/{name}.terrainlayer", () => new TerrainLayer());
            layer.diffuseTexture = texture;
            layer.tileSize = new Vector2(LayerTileMeters, LayerTileMeters);
            EditorUtility.SetDirty(layer);
            AssetDatabase.SaveAssetIfDirty(layer);
            return layer;
        }

        private static Texture2D WriteLayerTexture(string assetPath, Color baseColor, float seed)
        {
            var pixels = new Color32[LayerTextureSize * LayerTextureSize];
            for (int z = 0; z < LayerTextureSize; z++)
            {
                float v = (float)z / LayerTextureSize;
                for (int x = 0; x < LayerTextureSize; x++)
                {
                    float u = (float)x / LayerTextureSize;
                    float stone = TileableNoise(u, v, StoneNoiseFrequency, seed) - 0.5f;
                    float grain = TileableNoise(u, v, GrainNoiseFrequency, seed) - 0.5f;
                    pixels[z * LayerTextureSize + x] =
                        baseColor * (1f + StoneNoiseStrength * stone + GrainNoiseStrength * grain);
                }
            }

            var texture = new Texture2D(LayerTextureSize, LayerTextureSize, TextureFormat.RGB24, false);
            try
            {
                texture.SetPixels32(pixels);
                texture.Apply();
                string projectRoot = Path.GetDirectoryName(Application.dataPath);
                File.WriteAllBytes(Path.Combine(projectRoot, assetPath), texture.EncodeToPNG());
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static float TileableNoise(float u, float v, float frequency, float seed)
        {
            float x = seed + u * frequency;
            float z = v * frequency;
            float blendX = Mathf.SmoothStep(0f, 1f, u);
            float blendZ = Mathf.SmoothStep(0f, 1f, v);
            float south = Mathf.Lerp(Mathf.PerlinNoise(x, z), Mathf.PerlinNoise(x - frequency, z), blendX);
            float north = Mathf.Lerp(Mathf.PerlinNoise(x, z - frequency),
                Mathf.PerlinNoise(x - frequency, z - frequency), blendX);
            return Mathf.Lerp(south, north, blendZ);
        }

        private static float[,,] BuildAlphamap(NightHeightGrid grid)
        {
            var alpha = new float[AlphamapResolution, AlphamapResolution, 4];
            float cliffSlope = grid.MaxWalkableSlopeAngle * CliffSlopeRatio;
            for (int z = 0; z < AlphamapResolution; z++)
            {
                float worldZ = z * grid.Size.z / (AlphamapResolution - 1);
                for (int x = 0; x < AlphamapResolution; x++)
                {
                    float worldX = x * grid.Size.x / (AlphamapResolution - 1);
                    float height = grid.SampleHeight(worldX, worldZ);
                    float grade = grid.SampleSlopeAngle(worldX, worldZ);
                    float abyss = 1f - Blend(grid.MinWalkableHeight - AbyssHeightFeather,
                        grid.MinWalkableHeight + AbyssHeightFeather, height);
                    float cliff = Mathf.Max(abyss, Blend(cliffSlope - CliffSlopeFeather, cliffSlope + CliffSlopeFeather, grade));
                    float ground = 1f - cliff;
                    float mid = Blend(MidPlateauBlendStart, MidPlateauBlendEnd, height / grid.Size.y);
                    float high = Blend(HighPlateauBlendStart, HighPlateauBlendEnd, height / grid.Size.y);

                    alpha[z, x, 0] = ground * (1f - mid);
                    alpha[z, x, 1] = ground * mid * (1f - high);
                    alpha[z, x, 2] = ground * mid * high;
                    alpha[z, x, 3] = cliff;
                }
            }

            return alpha;
        }

        private static float Blend(float start, float end, float value) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, value));

        private static Material BuildMaterial()
        {
            var shader = Shader.Find("Universal Render Pipeline/Terrain/Lit");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                throw new InvalidOperationException("未找到可用于渡夜地形的 Shader。");

            var material = LoadOrCreateAsset(MaterialPath, () => new Material(shader));
            if (material.shader != shader)
            {
                material.shader = shader;
                EditorUtility.SetDirty(material);
                AssetDatabase.SaveAssetIfDirty(material);
            }

            return material;
        }

        private static int RefreshOpenSceneControllers(TerrainData data, Material material)
        {
            int refreshed = 0;
            for (int index = 0; index < SceneManager.sceneCount; index++)
            {
                var scene = SceneManager.GetSceneAt(index);
                if (!scene.isLoaded)
                    continue;

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (NightTerrainController controller in root.GetComponentsInChildren<NightTerrainController>(true))
                    {
                        RefreshController(controller, data, material);
                        if (controller.Grid != null)
                            refreshed++;
                    }
                }
            }

            return refreshed;
        }

        private static void RefreshController(NightTerrainController controller, TerrainData data, Material material)
        {
            Terrain terrain = controller.Terrain;
            TerrainCollider collider = controller.TerrainCollider;
            if (terrain != null && (terrain.terrainData != data || terrain.materialTemplate != material))
            {
                Undo.RecordObject(terrain, "重建渡夜地形");
                terrain.terrainData = data;
                terrain.materialTemplate = material;
                PrefabUtility.RecordPrefabInstancePropertyModifications(terrain);
            }

            if (collider != null && collider.terrainData != data)
            {
                Undo.RecordObject(collider, "重建渡夜地形碰撞");
                collider.terrainData = data;
                PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
            }

            if (terrain != null)
                terrain.Flush();
            controller.RefreshNavigationGrid();
        }

        private static T LoadOrCreateAsset<T>(string path, Func<T> create) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;
            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
                throw new InvalidOperationException($"无法创建 {typeof(T).Name}，路径已被其他类型的资源占用：{path}");

            asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string parent, string folder)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{folder}"))
                AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
