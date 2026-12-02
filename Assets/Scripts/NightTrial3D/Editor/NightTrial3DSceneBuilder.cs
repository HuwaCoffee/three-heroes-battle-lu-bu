using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace NightTrial.World3D.Editor
{
    [InitializeOnLoad]
    public static class NightTrial3DSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/NightTrial3D.unity";
        private const string AssetRoot = "Assets/NightTrial3D";
        private const string MaterialsFolder = AssetRoot + "/Materials";
        private const string FirstBuildAttempted = "NightTrial3D.FirstBuildAttempted";

        static NightTrial3DSceneBuilder()
        {
            if (NeedsFirstBuild())
                EditorApplication.delayCall += BuildFirstTime;
        }

        private static bool NeedsFirstBuild() =>
            !Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
            !SessionState.GetBool(FirstBuildAttempted, false) && !File.Exists(ScenePath);

        private static void BuildFirstTime()
        {
            if (!NeedsFirstBuild())
                return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += BuildFirstTime;
                return;
            }

            SessionState.SetBool(FirstBuildAttempted, true);
            try
            {
                // 首次导入也可以生成资源，正在编辑的场景和 Prefab 仍留在原处。
                bool keepOpenScenes = AnySceneDirty() || PrefabStageUtility.GetCurrentPrefabStage() != null;
                BuildMissingScene(keepOpenScenes);
            }
            catch (Exception error)
            {
                Debug.LogException(error);
            }
        }

        [MenuItem("渡夜 3D/生成并打开 NightTrial3D 场景")]
        public static void BuildAndOpenScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                AddToBuildSettings();
                return;
            }

            BuildMissingScene(false);
        }

        private static void BuildMissingScene(bool keepOpenScenes)
        {
            if (File.Exists(ScenePath))
                return;

            TerrainData data = NightTerrainBuilder.BuildOrUpdateTerrainAssets(out NightTerrainConfig config, out Material terrainMaterial);
            string dataPath = AssetDatabase.GetAssetPath(data);
            string configPath = AssetDatabase.GetAssetPath(config);
            string materialPath = AssetDatabase.GetAssetPath(terrainMaterial);
            NightPaperSpriteGenerator.EnsureAllSprites();
            var original = SceneManager.GetActiveScene();
            string originalPath = original.path;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,
                keepOpenScenes ? NewSceneMode.Additive : NewSceneMode.Single);
            SceneManager.SetActiveScene(scene);
            bool saved = false;
            try
            {
                // 单场景切换会卸载未引用的资源。绑定前按路径重新加载已保存的资源。
                var terrain = BuildTerrain(Require<TerrainData>(dataPath), Require<NightTerrainConfig>(configPath),
                    Require<Material>(materialPath));
                var sprites = NightPaperSpriteGenerator.EnsureAllSprites();
                var materials = new SceneMaterials();
                ConfigureLighting();
                var arena = new NightTerrainArenaSpace(terrain);
                Vector3 playerSpawn = terrain.LogicToWorld(arena.PlayerSpawn);
                Vector3 enemySpawn = terrain.LogicToWorld(arena.EnemySpawn);
                var camera = BuildCamera((playerSpawn + enemySpawn) * .5f, out NightCameraController cameraController);
                var stage = new GameObject("ArenaStage").transform;
                BuildBraziers(stage, terrain, camera, sprites.Flame, materials);
                BuildPaving(stage, terrain, materials);
                var gate = BuildGate(stage, terrain, camera, arena.GatePosition, sprites.Orb, materials);
                var player = BuildPlayer(terrain, camera, playerSpawn, sprites.Pilgrim, sprites.Shadow, materials);
                var enemy = BuildEnemy(terrain, camera, enemySpawn, sprites.Gatekeeper, sprites.Shadow, materials);
                var fx = BuildEffects(terrain, camera, sprites, materials);
                var document = BuildHud();
                BuildSystem(terrain, cameraController, player, enemy, gate, fx, document);

                if (File.Exists(ScenePath))
                    return;
                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    throw new InvalidOperationException($"无法保存渡夜 3D 场景 {ScenePath}");
                saved = true;
                AddToBuildSettings();
                Debug.Log($"渡夜 3D 场景已生成。{ScenePath}");
            }
            finally
            {
                if (keepOpenScenes)
                {
                    if (original.IsValid() && original.isLoaded)
                        SceneManager.SetActiveScene(original);
                    EditorSceneManager.CloseScene(scene, true);
                }
                else if (!saved)
                {
                    if (string.IsNullOrEmpty(originalPath))
                        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                    else
                        EditorSceneManager.OpenScene(originalPath, OpenSceneMode.Single);
                }
            }
        }

        private static NightTerrainController BuildTerrain(TerrainData data, NightTerrainConfig config, Material material)
        {
            var root = Terrain.CreateTerrainGameObject(data);
            root.name = "World_Terrain";
            root.isStatic = true;
            var terrain = root.GetComponent<Terrain>();
            terrain.materialTemplate = material;
            var controller = root.AddComponent<NightTerrainController>();
            Bind(controller, ("terrain", terrain), ("terrainCollider", root.GetComponent<TerrainCollider>()), ("config", config));
            controller.RefreshNavigationGrid();
            return controller;
        }

        private static void ConfigureLighting()
        {
            var coldBlue = new Color(.095f, .119f, .183f);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.40f, .45f, .57f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = coldBlue;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 28f;
            RenderSettings.fogEndDistance = 110f;
            var moonObject = new GameObject("Directional Light", typeof(Light));
            moonObject.transform.rotation = Quaternion.Euler(43f, -37f, 0f);
            var moon = moonObject.GetComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(.66f, .76f, 1f);
            moon.intensity = 1.12f;
            moon.shadows = LightShadows.Soft;
            moon.shadowStrength = .77f;
            RenderSettings.sun = moon;
        }

        private static Camera BuildCamera(Vector3 confrontationCenter, out NightCameraController controller)
        {
            var root = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            root.tag = "MainCamera";
            var camera = root.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RenderSettings.fogColor;
            camera.fieldOfView = 38f;
            camera.nearClipPlane = .15f;
            camera.farClipPlane = 310f;
            var offset = new Vector3(0f, 15f, -13f);
            root.transform.SetPositionAndRotation(confrontationCenter + new Vector3(-4.5f, .75f, 0f) + offset,
                Quaternion.LookRotation(-offset));
            controller = root.AddComponent<NightCameraController>();
            Bind(controller, ("viewCamera", camera));
            return camera;
        }

        private static void BuildBraziers(Transform stage, NightTerrainController terrain, Camera camera, Sprite flame, SceneMaterials materials)
        {
            var placements = new Vector2[]
            {
                new(-5.9f,-4.1f), new(5.9f,-4.1f), new(-6.8f,.3f),
                new(6.8f,.3f), new(-5.65f,4.2f), new(5.65f,4.2f)
            };
            for (int i = 0; i < placements.Length; i++)
            {
                Vector2 offset = placements[i];
                Vector3 preferred = terrain.WorldAnchor + new Vector3(offset.x, 0f, offset.y);
                NightPoint spot = terrain.ClampLogicToWalkable(terrain.WorldToLogic(preferred));
                Transform root = Child($"Brazier_{i + 1:00}", stage, Vector3.zero);
                root.position = terrain.LogicToWorld(spot);
                Primitive("Stone Plinth", root, PrimitiveType.Cylinder, new Vector3(0f,.10f,0f), new Vector3(.85f,.11f,.85f), materials.Stone);
                Primitive("Black Iron Column", root, PrimitiveType.Cylinder, new Vector3(0f,.47f,0f), new Vector3(.29f,.29f,.29f), materials.Iron);
                Primitive("Bronze Collar", root, PrimitiveType.Cylinder, new Vector3(0f,.58f,0f), new Vector3(.37f,.042f,.37f), materials.Bronze);
                Primitive("Iron Basin", root, PrimitiveType.Cylinder, new Vector3(0f,.83f,0f), new Vector3(.76f,.115f,.76f), materials.Iron);
                Primitive("Bronze Lip", root, PrimitiveType.Cylinder, new Vector3(0f,.94f,0f), new Vector3(.85f,.039f,.85f), materials.Bronze);
                Primitive("Coals", root, PrimitiveType.Cylinder, new Vector3(0f,.985f,0f), new Vector3(.63f,.022f,.63f), materials.Coals);
                var billboard = Billboard("Flame Billboard", root, new Vector3(0,.95f,0), camera);
                var shape = SpriteObject("Flame", billboard, flame, materials.Sprites, Vector3.zero, .92f);
                var light = WarmLight("Brazier Light", root, new Vector3(0f,1.29f,0f), 5.1f, 3.6f);
                var prop = root.gameObject.AddComponent<NightBrazierProp>();
                using var serialized = new SerializedObject(prop);
                Reference(serialized, "flame", shape);
                Reference(serialized, "flameLight", light);
                serialized.FindProperty("phase").floatValue = i * 1.03f;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void BuildPaving(Transform stage, NightTerrainController terrain, SceneMaterials materials)
        {
            var stones = Child("Stone Paving", stage, Vector3.zero);
            for (int row = -3; row <= 4; row++)
            for (int column = -3; column <= 3; column++)
            {
                Vector3 point = terrain.WorldAnchor + new Vector3(column * 1.52f + (row % 2 == 0 ? .30f : -.30f), 0f, row * 1.12f);
                if (!terrain.Grid.IsWalkable(point.x, point.z, .65f))
                    continue;

                Vector3 ground = terrain.SnapToGround(point, -.044f);
                if (Mathf.Abs(ground.y - terrain.WorldAnchor.y) > .18f)
                    continue;

                int pattern = Mathf.Abs(row * 17 + column * 41);
                var material = pattern % 3 == 0 ? materials.Stone : materials.Paving;
                Vector3 scale = new(1.35f + .04f * (pattern % 4), .105f, .93f + .035f * (pattern % 3));
                var tile = Primitive($"Stone_{row + 4:00}_{column + 4:00}", stones, PrimitiveType.Cube,
                    ground - stones.position, scale, material);
                tile.localRotation = Quaternion.Euler(0f, (pattern % 7 - 3) * .9f, 0f);
            }
        }

        private static NightGateController BuildGate(Transform stage, NightTerrainController terrain, Camera camera,
            NightPoint spot, Sprite orb, SceneMaterials materials)
        {
            var root = Child("BattleGate", stage, Vector3.zero);
            root.position = terrain.LogicToWorld(spot);
            foreach (int side in new[] { -1, 1 })
            {
                float x = 1.15f * side;
                Primitive("Stone Pier", root, PrimitiveType.Cube, new Vector3(x,.13f,0f), new Vector3(.62f,.26f,.64f), materials.Stone);
                Primitive("Iron Pillar", root, PrimitiveType.Cube, new Vector3(x,1.10f,0f), new Vector3(.30f,1.84f,.34f), materials.Iron);
                Primitive("Bronze Joint", root, PrimitiveType.Cube, new Vector3(x,1.91f,0f), new Vector3(.38f,.14f,.41f), materials.Bronze);
                Primitive("Cornice End", root, PrimitiveType.Cube, new Vector3(1.63f * side,2.46f,0f),
                    new Vector3(.62f,.17f,.52f), materials.Stone).localRotation = Quaternion.Euler(0f, 0f, 13f * side);
            }
            Primitive("Lower Crossbeam", root, PrimitiveType.Cube, new Vector3(0f,1.97f,0f), new Vector3(2.77f,.15f,.38f), materials.Iron);
            Primitive("Cornice", root, PrimitiveType.Cube, new Vector3(0f,2.37f,0f), new Vector3(3.36f,.20f,.52f), materials.Stone);
            Primitive("Bronze Inlay", root, PrimitiveType.Cube, new Vector3(0f,2.32f,-.279f), new Vector3(2.69f,.055f,.021f), materials.Bronze);
            var banner = Billboard("Emblem Billboard", root, new Vector3(0f,1.25f,-.06f), camera);
            var sigil = SpriteObject("Gate Emblem", banner, orb, materials.Sprites, Vector3.zero, .47f);
            sigil.color = new Color(.55f, .44f, .36f, .45f);
            var light = WarmLight("Gate Light", root, new Vector3(0f,1.15f,-.25f), 5.5f, .27f);
            var ring = Ring("Gate Ground Ring", root, materials.Ground, .065f);
            var controller = root.gameObject.AddComponent<NightGateController>();
            Bind(controller, ("terrain", terrain), ("sigil", sigil), ("gateLight", light), ("groundRing", ring));
            return controller;
        }

        private static NightPlayerController BuildPlayer(NightTerrainController terrain, Camera camera, Vector3 spawn,
            Sprite paper, Sprite shadow, SceneMaterials materials)
        {
            var root = new GameObject("Player").transform;
            root.position = spawn;
            root.localScale = Vector3.one * terrain.Config.CombatScale;
            var billboard = Billboard("Paper Billboard", root, Vector3.zero, camera);
            var pose = Child("Pose", billboard, Vector3.zero);
            var sprite = SpriteObject("Pilgrim", pose, paper, materials.Paper, Vector3.zero, .56f);
            var foot = Shadow(root, shadow, materials, .76f);
            var light = WarmLight("Pilgrim Lantern", root, new Vector3(-.32f,.83f,-.28f), 3.25f, 1.8f);
            var controller = root.gameObject.AddComponent<NightPlayerController>();
            Bind(controller, ("terrain", terrain), ("visualRenderer", sprite), ("visualRoot", pose),
                ("shadowTransform", foot), ("accentLight", light));
            return controller;
        }

        private static NightEnemyController BuildEnemy(NightTerrainController terrain, Camera camera, Vector3 spawn,
            Sprite paper, Sprite shadow, SceneMaterials materials)
        {
            var root = new GameObject("Gatekeeper").transform;
            root.position = spawn;
            root.localScale = Vector3.one * terrain.Config.CombatScale;
            var billboard = Billboard("Paper Billboard", root, Vector3.zero, camera);
            var pose = Child("Pose", billboard, Vector3.zero);
            var sprite = SpriteObject("Gatekeeper Paper", pose, paper, materials.Paper, Vector3.zero, .73f);
            sprite.flipX = true;
            var foot = Shadow(root, shadow, materials, 1.03f);
            var ring = Ring("Break Ring", root, materials.Ground, .10f);
            var aim = root.gameObject.AddComponent<CapsuleCollider>();
            aim.radius = .62f;
            aim.height = 2.43f;
            aim.center = Vector3.up * 1.215f;
            aim.isTrigger = true;
            aim.enabled = false;
            var controller = root.gameObject.AddComponent<NightEnemyController>();
            Bind(controller, ("terrain", terrain), ("visualRenderer", sprite), ("visualRoot", pose),
                ("shadowTransform", foot), ("aimCollider", aim), ("breakRing", ring));
            return controller;
        }

        private static NightWorldFxController BuildEffects(NightTerrainController terrain, Camera camera,
            (Sprite Pilgrim, Sprite Gatekeeper, Sprite Flame, Sprite Orb, Sprite Weapon, Sprite Medicine, Sprite Shadow, Sprite Spark) sprites,
            SceneMaterials materials)
        {
            var root = new GameObject("WorldEffects");
            var ground = Child("Ground Effects", root.transform, Vector3.zero);
            var filter = ground.gameObject.AddComponent<MeshFilter>();
            var renderer = ground.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = materials.Ground;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var sphereMesh = sphere.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(sphere);
            var controller = root.AddComponent<NightWorldFxController>();
            Bind(controller, ("terrain", terrain), ("viewCamera", camera), ("groundMeshFilter", filter),
                ("groundRenderer", renderer), ("bulletMesh", sphereMesh), ("bulletMaterial", materials.Ember),
                ("spriteMaterial", materials.Sprites), ("shadowSprite", sprites.Shadow), ("orbSprite", sprites.Orb),
                ("weaponSprite", sprites.Weapon), ("medicineSprite", sprites.Medicine), ("sparkSprite", sprites.Spark),
                ("pilgrimSprite", sprites.Pilgrim));
            return controller;
        }

        private static UIDocument BuildHud()
        {
            var root = new GameObject("NightTrial3D_HUD");
            var document = root.AddComponent<UIDocument>();
            document.panelSettings = Require<PanelSettings>("Assets/NightTrial/UI/NightTrialPanel.asset");
            document.visualTreeAsset = Require<VisualTreeAsset>("Assets/NightTrial/UI/NightTrial.uxml");
            return document;
        }

        private static void BuildSystem(NightTerrainController terrain, NightCameraController camera,
            NightPlayerController player, NightEnemyController enemy, NightGateController gate,
            NightWorldFxController fx, UIDocument document)
        {
            var root = new GameObject("NightTrial3D_System", typeof(AudioSource));
            var audio = root.GetComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            audio.volume = .85f;
            var settings = Require<NightTrialSettings>("Assets/NightTrial/NightTrialSettings.asset");
            var presentation = Require<ScriptableObject>("Assets/NightTrial/NightTrialPresentation.asset");
            var controller = root.AddComponent<NightTrial3DController>();
            Bind(controller, ("settings", settings), ("presentation", presentation), ("document", document), ("audioSource", audio),
                ("terrain", terrain), ("cameraController", camera), ("playerController", player), ("enemyController", enemy),
                ("gateController", gate), ("worldFxController", fx));
        }

        private static void AddToBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes;
            int index = Array.FindIndex(scenes, scene => scene.path == ScenePath);
            if (index < 0)
            {
                EditorBuildSettings.scenes = scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();
                return;
            }

            var actual = new EditorBuildSettingsScene(ScenePath, scenes[index].enabled);
            if (scenes[index].guid != actual.guid)
            {
                scenes[index] = actual;
                EditorBuildSettings.scenes = scenes;
            }
        }

        private static bool AnySceneDirty()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
                if (SceneManager.GetSceneAt(i).isDirty)
                    return true;
            return false;
        }

        private static Transform Child(string name, Transform parent, Vector3 at)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = at;
            return child;
        }

        private static Transform Primitive(string name, Transform parent, PrimitiveType type, Vector3 at, Vector3 scale, Material material)
        {
            var shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            Object.DestroyImmediate(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = at;
            shape.transform.localScale = scale;
            shape.GetComponent<Renderer>().sharedMaterial = material;
            return shape.transform;
        }

        private static Transform Billboard(string name, Transform parent, Vector3 at, Camera camera)
        {
            var root = Child(name, parent, at);
            var controller = root.gameObject.AddComponent<NightBillboard>();
            Bind(controller, ("viewCamera", camera));
            Vector3 heading = root.position - camera.transform.position;
            heading.y = 0f;
            root.rotation = Quaternion.LookRotation(heading) * Quaternion.Euler(13f, 0f, 0f);
            return root;
        }

        private static SpriteRenderer SpriteObject(string name, Transform parent, Sprite sprite, Material material, Vector3 at, float size)
        {
            var root = Child(name, parent, at);
            root.localScale = Vector3.one * size;
            var renderer = root.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            return renderer;
        }

        private static Transform Shadow(Transform parent, Sprite shadow, SceneMaterials materials, float size)
        {
            var sprite = SpriteObject("Contact Shadow", parent, shadow, materials.Sprites, Vector3.up * .038f, size);
            sprite.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return sprite.transform;
        }

        private static Light WarmLight(string name, Transform parent, Vector3 at, float range, float intensity)
        {
            var light = Child(name, parent, at).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, .57f, .27f);
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }

        private static LineRenderer Ring(string name, Transform parent, Material material, float width)
        {
            var ring = Child(name, parent, Vector3.zero).gameObject.AddComponent<LineRenderer>();
            ring.sharedMaterial = material;
            ring.shadowCastingMode = ShadowCastingMode.Off;
            ring.receiveShadows = false;
            ring.positionCount = 0;
            ring.loop = true;
            ring.widthMultiplier = width;
            ring.enabled = false;
            return ring;
        }

        private static T Require<T>(string assetPath) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(assetPath) ??
            throw new InvalidOperationException($"渡夜 3D 缺少 {typeof(T).Name} 资源 {assetPath}");

        private static void Bind(Component component, params (string field, Object value)[] bindings)
        {
            using var serialized = new SerializedObject(component);
            foreach (var binding in bindings)
                Reference(serialized, binding.field, binding.value);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Reference(SerializedObject serialized, string field, Object value)
        {
            if (!value)
                throw new InvalidOperationException($"{serialized.targetObject.name} 缺少 {field} 引用");
            var property = serialized.FindProperty(field) ??
                throw new InvalidOperationException($"{serialized.targetObject.GetType().Name} 中找不到序列化字段 {field}");
            property.objectReferenceValue = value;
        }

        private sealed class SceneMaterials
        {
            internal readonly Material Paper, Sprites, Ground, Iron, Bronze, Stone, Paving, Ember, Coals;

            internal SceneMaterials()
            {
                if (!AssetDatabase.IsValidFolder(MaterialsFolder))
                    AssetDatabase.CreateFolder(AssetRoot, "Materials");
                var lit = FindShader("Universal Render Pipeline/Lit");
                var unlit = FindShader("Universal Render Pipeline/Unlit");
                var paperShader = Require<Shader>(AssetRoot + "/NightPaper.shader");
                var groundShader = Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? unlit;

                Paper = Create("Paper", paperShader);
                Sprites = Create("WorldSprites", paperShader);
                Ground = Create("GroundEffects", groundShader);
                Iron = Create("BlackIron", lit, new Color(.17f,.21f,.27f), .19f);
                Bronze = Create("BrazierBronze", lit, new Color(.36f,.25f,.16f), .32f);
                Stone = Create("Bluestone", lit, new Color(.22f,.27f,.32f));
                Paving = Create("Paving", lit, new Color(.26f,.29f,.32f));
                Ember = Create("BulletEmber", unlit, new Color(4f,1.8f,.57f));
                Coals = Create("Coals", unlit, new Color(.63f,.19f,.055f));
            }

            private static Shader FindShader(string name) => Shader.Find(name)
                ?? throw new InvalidOperationException($"未找到渡夜 3D Shader {name}");

            private static Material Create(string name, Shader shader, Color? tint = null, float metallic = 0f)
            {
                string path = $"{MaterialsFolder}/{name}.mat";
                var current = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (current != null)
                    return current;

                var material = new Material(shader);
                if (tint.HasValue && material.HasProperty("_BaseColor"))
                    material.SetColor("_BaseColor", tint.Value);
                if (material.HasProperty("_Metallic"))
                {
                    material.SetFloat("_Metallic", metallic);
                    material.SetFloat("_Smoothness", .27f);
                }
                AssetDatabase.CreateAsset(material, path);
                return material;
            }
        }
    }
}
