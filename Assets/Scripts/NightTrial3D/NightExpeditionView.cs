using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace NightTrial.World3D
{
    internal sealed class NightExpeditionView : IDisposable
    {
        private readonly NightTerrainController _terrain;
        private readonly Transform _parent;
        private readonly VisualElement _panel, _legend, _enemyMeter, _enemyFill;
        internal NightExpeditionMap Map { get; }
        private readonly Label _phase, _clock, _warning, _routeMarker;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private readonly Label _aimMarker;
#endif
        private NightRun _run;
        private GameObject _settlements;
        private Material _stone, _roof, _iron;
        private readonly Dictionary<NightLoot, Transform> _landmarkLids = new();

        internal NightExpeditionView(NightTerrainController terrain, Transform parent, VisualElement root, Action toggleMap)
        {
            _terrain = terrain;
            _parent = parent;
            var hud = root.Q("hud");
            _panel = new VisualElement { name = "expedition-panel", pickingMode = PickingMode.Ignore };
            _panel.AddToClassList("expedition-panel");
            var phaseRow = new VisualElement { pickingMode = PickingMode.Ignore };
            phaseRow.AddToClassList("row");
            phaseRow.AddToClassList("expedition-phase");
            _panel.Add(phaseRow);
            _phase = AddLabel(phaseRow, "expedition-stage");
            _clock = AddLabel(phaseRow, "expedition-clock");
            Map = new NightExpeditionMap(terrain, root, _panel, toggleMap);
            _legend = new VisualElement { pickingMode = PickingMode.Ignore };
            _legend.AddToClassList("row");
            _legend.AddToClassList("expedition-legend");
            _panel.Add(_legend);
            AddLabel(_legend, "legend-village", "◆ 废村");
            AddLabel(_legend, "legend-camp", "● 群落");
            AddLabel(_legend, "legend-elite", "▲ 精英");
            AddLabel(_legend, "legend-supply", "✚ 补给");
            _warning = AddLabel(_panel, "expedition-warning");
            _panel.style.display = DisplayStyle.None;
            hud.Add(_panel);

            _enemyMeter = new VisualElement { name = "field-enemy-meter", pickingMode = PickingMode.Ignore };
            _enemyMeter.AddToClassList("field-enemy-meter");
            _enemyFill = new VisualElement { pickingMode = PickingMode.Ignore };
            _enemyFill.AddToClassList("meter-fill");
            _enemyMeter.Add(_enemyFill);
            hud.Add(_enemyMeter);
            _routeMarker = AddLabel(hud, "expedition-world-goal");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _aimMarker = AddLabel(hud, "debug-target", "辅助瞄准");
#endif
        }

        private static Label AddLabel(VisualElement parent, string name, string text = "")
        {
            var label = new Label(text) { name = name, pickingMode = PickingMode.Ignore };
            label.AddToClassList(name);
            parent.Add(label);
            return label;
        }

        internal void Refresh(NightRun run, Camera camera, bool canOpenMap, NightEnemy aimTarget = null)
        {
            var expedition = run.Expedition;
            if (_run != run)
            {
                Destroy(_settlements);
                _settlements = null;
                _landmarkLids.Clear();
                _run = run;
                if (expedition != null)
                    BuildVillages(expedition);
            }

            bool show = expedition != null && run.Phase is not (NightPhase.Lost or NightPhase.Won);
            _panel.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            var fieldEnemy = show && expedition.Exploring && run.Enemy is { IsMinion: true, Hp: > 0 } threat &&
                NightPoint.Distance(threat.Position, run.Player.Position) < 235 ? threat : null;
            if (PlaceMarker(_enemyMeter, fieldEnemy?.Position, camera, 35, 9, 1.5f))
                _enemyFill.style.scale = new Scale(new Vector2(Mathf.Clamp01((float)fieldEnemy.Hp / fieldEnemy.HpLimit), 1));
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            PlaceMarker(_aimMarker, show ? aimTarget?.Position : null, camera, 39, 31, 1.5f);
#endif
            if (!show)
            {
                _routeMarker.style.display = DisplayStyle.None;
                return;
            }

            int seconds = expedition.SecondsLeft;
            _phase.text = expedition.Stage switch
            {
                NightExpeditionStage.Daylight => "自由探索",
                NightExpeditionStage.Closing => "初次收圈",
                NightExpeditionStage.Respite => "圈内探索",
                NightExpeditionStage.FinalClosing => "末次收圈",
                NightExpeditionStage.NightBoss => $"第 {expedition.Day} 夜",
                NightExpeditionStage.FinalGate => "前往暮潮之门",
                _ => NightHallProfile.TargetName(expedition.Target)
            };
            _clock.text = expedition.Exploring ? $"{seconds / 60:00}:{seconds % 60:00}" : "";
            _clock.style.display = expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
            _legend.style.display = expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
            _warning.text = expedition.IsOutside(run.Player.Position) ? "暮潮外 · 持续受伤" : "";
            _warning.style.display = string.IsNullOrEmpty(_warning.text) ? DisplayStyle.None : DisplayStyle.Flex;
            RefreshLandmarks(run);
            Map.Refresh(run, canOpenMap, $"{_phase.text}  {_clock.text}");
            var route = Map.RouteMarker;
            if (PlaceMarker(_routeMarker, route?.Position, camera, 53, 27, 2.15f))
                _routeMarker.text = route.Value.Name;
        }

        private bool PlaceMarker(VisualElement marker, NightPoint? position, Camera camera, float halfWidth,
            float offset, float height)
        {
            if (position.HasValue && camera && marker.panel != null)
            {
                var screen = camera.WorldToScreenPoint(_terrain.LogicToWorld(position.Value, height));
                if (screen.z > 0 && screen.x > halfWidth && screen.x < camera.pixelWidth - halfWidth &&
                    screen.y > 0 && screen.y < camera.pixelHeight - offset)
                {
                    var point = RuntimePanelUtils.ScreenToPanel(marker.panel, new Vector2(screen.x, camera.pixelHeight - screen.y));
                    marker.style.left = point.x - halfWidth;
                    marker.style.top = point.y - offset;
                    marker.style.display = DisplayStyle.Flex;
                    return true;
                }
            }
            marker.style.display = DisplayStyle.None;
            return false;
        }

        private void BuildVillages(NightExpedition expedition)
        {
            _settlements = new GameObject("出征废村");
            _settlements.transform.SetParent(_parent, false);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader)
                return;
            _stone ??= new Material(shader) { color = new Color(.24f, .20f, .17f) };
            _roof ??= new Material(shader) { color = new Color(.35f, .23f, .16f) };
            _iron ??= new Material(shader) { color = new Color(.43f, .38f, .28f) };

            foreach (var camp in expedition.Camps)
            {
                if (!camp.IsVillage)
                    continue;
                BuildShelter(camp.Position + new NightPoint(-121, -89), -18);
                BuildShelter(camp.Position + new NightPoint(132, 84), 24);
            }
        }

        private void BuildShelter(NightPoint at, float heading)
        {
            if (!_terrain.IsLogicWalkable(at, 1.25f))
                return;
            var shelter = new GameObject("废村棚屋");
            shelter.transform.SetParent(_settlements.transform, false);
            shelter.transform.SetPositionAndRotation(_terrain.LogicToWorld(at), Quaternion.Euler(0, heading, 0));
            foreach (float x in new[] { -.79f, .79f })
                foreach (float z in new[] { -.65f, .65f })
                    Cube(new Vector3(x, .76f, z), new Vector3(.16f, 1.75f, .16f), Quaternion.identity, _stone);
            Cube(new Vector3(-.43f, 1.77f, 0), new Vector3(1.02f, .10f, 1.76f), Quaternion.Euler(0, 0, 21), _roof);
            Cube(new Vector3(.43f, 1.77f, 0), new Vector3(1.02f, .10f, 1.76f), Quaternion.Euler(0, 0, -21), _roof);

            void Cube(Vector3 position, Vector3 size, Quaternion rotation, Material material)
            {
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                var collider = cube.GetComponent<Collider>();
                collider.enabled = false;
                Destroy(collider);
                cube.transform.SetParent(shelter.transform, false);
                cube.transform.SetLocalPositionAndRotation(position, rotation);
                cube.transform.localScale = size;
                cube.GetComponent<MeshRenderer>().sharedMaterial = material;
            }
        }

        private void RefreshLandmarks(NightRun run)
        {
            if (!_settlements || !_iron)
                return;
            foreach (var item in run.Loot)
            {
                if (!item.IsChest && item.Kind != NightLootKind.Anvil)
                    continue;
                if (!_landmarkLids.TryGetValue(item, out var lid))
                {
                    lid = BuildLandmark(item);
                    _landmarkLids.Add(item, lid);
                }
                if (lid)
                    lid.localRotation = Quaternion.Euler(item.ChestOpened ? 72f : 0f, 0f, 0f);
            }
        }

        private Transform BuildLandmark(NightLoot item)
        {
            var root = new GameObject(item.IsChest ? "废墟宝箱" : "锻造台").transform;
            root.SetParent(_settlements.transform, false);
            root.position = _terrain.LogicToWorld(item.Position);
            if (!item.IsChest)
            {
                LandmarkBlock(root, "石座", new Vector3(0, .23f, 0), new Vector3(.85f, .46f, .55f), _stone);
                LandmarkBlock(root, "铁砧", new Vector3(0, .55f, 0), new Vector3(1.0f, .21f, .42f), _iron);
                LandmarkBlock(root, "铁砧尖", new Vector3(-.57f, .55f, 0), new Vector3(.24f, .14f, .26f), _iron);
                return null;
            }

            LandmarkBlock(root, "箱身", new Vector3(0, .21f, 0), new Vector3(.92f, .42f, .52f), _roof);
            LandmarkBlock(root, "锁扣", new Vector3(0, .29f, -.269f), new Vector3(.15f, .16f, .033f), _iron);
            var hinge = new GameObject("箱盖转轴").transform;
            hinge.SetParent(root, false);
            hinge.localPosition = new Vector3(0, .43f, .25f);
            LandmarkBlock(hinge, "箱盖", new Vector3(0, .06f, -.25f), new Vector3(.98f, .12f, .55f), _roof);
            foreach (float x in new[] { -.34f, .34f })
                LandmarkBlock(hinge, "箱箍", new Vector3(x, .125f, -.25f), new Vector3(.073f, .02f, .56f), _iron);

            // 断柱分列在经过宝箱的路线两侧，保留地形原有的通行宽度。
            foreach (var block in new[] { new Vector3(-1.9f, 0, 1.18f), new Vector3(1.82f, 0, 1.12f),
                new Vector3(-1.85f, 0, -.78f), new Vector3(1.86f, 0, -.87f) })
            {
                var world = root.position + block;
                if (!_terrain.IsLogicWalkable(_terrain.WorldToLogic(world), .45f))
                    continue;
                float height = block.z > 0 ? .92f : .44f;
                var local = _terrain.SnapToGround(world) - root.position;
                LandmarkBlock(root, "废墟断柱", local + Vector3.up * (height * .5f),
                    new Vector3(.50f, height, .48f), _stone);
            }
            return hinge;
        }

        private static void LandmarkBlock(Transform root, string name, Vector3 position, Vector3 size, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            var collider = block.GetComponent<Collider>();
            collider.enabled = false;
            Destroy(collider);
            block.transform.SetParent(root, false);
            block.transform.localPosition = position;
            block.transform.localScale = size;
            block.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void Destroy(UnityEngine.Object item)
        {
            if (!item)
                return;
            if (item is GameObject obj)
                obj.SetActive(false);
            if (Application.isPlaying)
                UnityEngine.Object.Destroy(item);
            else
                UnityEngine.Object.DestroyImmediate(item);
        }

        public void Dispose()
        {
            Map.Dispose();
            _panel.RemoveFromHierarchy();
            _enemyMeter.RemoveFromHierarchy();
            _routeMarker.RemoveFromHierarchy();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _aimMarker.RemoveFromHierarchy();
#endif
            Destroy(_settlements);
            Destroy(_stone);
            Destroy(_roof);
            Destroy(_iron);
        }
    }
}
