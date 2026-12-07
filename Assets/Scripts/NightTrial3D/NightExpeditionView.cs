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
        private bool _atShelter;
        private int _visibleDay;
        private readonly Material[] _factionMaterials = new Material[NightBoonCatalog.GodCount];
        private Transform _gaolSeal;
        private GameObject _settlements;
        private Material _stone, _roof, _iron, _ember, _ore;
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
            bool atShelter = expedition?.Stage == NightExpeditionStage.FinalGate;
            int visibleDay = expedition?.UsesBoons == true ? expedition.Day : 0;
            if (_run != run || _atShelter != atShelter || _visibleDay != visibleDay)
            {
                Destroy(_settlements);
                _settlements = null;
                _landmarkLids.Clear();
                _supplyItem = null;
                _supplyView = null;
                _gaolSeal = null;
                _run = run;
                _atShelter = atShelter;
                _visibleDay = visibleDay;
                if (expedition != null)
                    BuildLocations(expedition);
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
                NightExpeditionStage.FinalGate => "归灯所 · 最终整备",
                _ => NightHallProfile.TargetName(expedition.Target)
            };
            _clock.text = expedition.Exploring ? $"{seconds / 60:00}:{seconds % 60:00}" : "";
            _clock.style.display = expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
            _legend.style.display = expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
            _warning.text = expedition.IsOutside(run.Player.Position) ? "暮潮外 · 持续受伤" : "";
            _warning.style.display = string.IsNullOrEmpty(_warning.text) ? DisplayStyle.None : DisplayStyle.Flex;
            RefreshLandmarks(run);
            if (_gaolSeal)
                _gaolSeal.localScale = expedition.Gaol.IsSealed ? Vector3.one : new Vector3(1, .42f, 1);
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

        private void BuildLocations(NightExpedition expedition)
        {
            _settlements = new GameObject(expedition.UsesBoons ? "阵营据点" : "出征废村");
            _settlements.transform.SetParent(_parent, false);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader)
                return;
            _stone ??= new Material(shader) { color = new Color(.24f, .20f, .17f) };
            _roof ??= new Material(shader) { color = new Color(.35f, .23f, .16f) };
            _iron ??= new Material(shader) { color = new Color(.43f, .38f, .28f) };
            _ore ??= new Material(shader) { color = new Color(.38f, .48f, .49f) };
            if (!_ember)
            {
                _ember = new Material(shader) { color = new Color(.87f, .63f, .29f) };
                _ember.EnableKeyword("_EMISSION");
                _ember.SetColor("_EmissionColor", new Color(.52f, .23f, .05f));
            }

            if (_atShelter)
            {
                BuildFinalShelter(expedition);
                return;
            }

            if (expedition.Stage == NightExpeditionStage.FinalBoss)
                return;
            if (expedition.UsesBoons)
            {
                foreach (var camp in expedition.Camps)
                    if (camp.Day == expedition.Day)
                        BuildBoonTrial(camp, shader);
                return;
            }
            if (expedition.Gaol is { } gaol)
                BuildGaol(gaol.Position);
            foreach (var camp in expedition.Camps)
            {
                if (!camp.IsVillage)
                    continue;
                BuildShelter(camp.Position + new NightPoint(-121, -89), -18);
                BuildShelter(camp.Position + new NightPoint(132, 84), 24);
            }
        }

        private void BuildBoonTrial(NightCamp camp, Shader shader)
        {
            uint rgba = NightBoonCatalog.GodColor(camp.God);
            var color = new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
            var emblem = _factionMaterials[(int)camp.God];
            if (!emblem)
            {
                emblem = new Material(shader) { color = color };
                emblem.EnableKeyword("_EMISSION");
                emblem.SetColor("_EmissionColor", (Color)color * .32f);
                _factionMaterials[(int)camp.God] = emblem;
            }
            var root = new GameObject("神明试炼祭坛").transform;
            root.SetParent(_settlements.transform, false);
            root.position = _terrain.LogicToWorld(camp.Position);
            float width = camp.IsElite ? 2f : 1.45f;
            LandmarkBlock(root, "祭坛石基", new Vector3(0, .12f, 0), new Vector3(width, .24f, width), _stone);
            LandmarkBlock(root, "阵营立柱", new Vector3(0, .68f, .45f), new Vector3(.26f, 1.15f, .26f), _iron);
            LandmarkBlock(root, "阵营徽记", new Vector3(0, 1.26f, .45f), new Vector3(.57f, .36f, .22f), emblem);
        }

        private void BuildGaol(NightPoint position)
        {
            var root = new GameObject("缚灯牢").transform;
            root.SetParent(_settlements.transform, false);
            root.position = _terrain.LogicToWorld(position);
            foreach (float x in new[] { -1.22f, 1.22f })
            {
                LandmarkBlock(root, "封石", new Vector3(x, .86f, -.36f), new Vector3(.31f, 1.72f, .34f), _stone);
                LandmarkBlock(root, "牢灯", new Vector3(x, 1.78f, -.36f), new Vector3(.20f, .18f, .28f), _ember);
            }
            LandmarkBlock(root, "石槛", new Vector3(0, .045f, 0), new Vector3(2.68f, .09f, .80f), _stone);
            _gaolSeal = new GameObject("封牢铁栅").transform;
            _gaolSeal.SetParent(root, false);
            for (int i = -3; i <= 3; i++)
                LandmarkBlock(_gaolSeal, "铁栅", new Vector3(i * .28f, .64f, -.36f), new Vector3(.07f, 1.28f, .10f), _iron);
            LandmarkBlock(_gaolSeal, "封印", new Vector3(0, .65f, -.43f), new Vector3(.35f, .32f, .14f), _ore);
        }

        private void BuildFinalShelter(NightExpedition expedition)
        {
            for (int i = 0; i < 18; i++)
            {
                var offset = NightPoint.Unit(i * Math.PI / 9);
                var position = expedition.ShelterCenter + offset * (NightExpedition.ShelterRadius - 17);
                if (!_terrain.IsLogicWalkable(position, .35f))
                    continue;
                var root = new GameObject("归灯所界石").transform;
                root.SetParent(_settlements.transform, false);
                root.SetPositionAndRotation(_terrain.LogicToWorld(position), Quaternion.Euler(0, 90 + 20 * i, 0));
                LandmarkBlock(root, "石座", new Vector3(0, .13f, 0), new Vector3(.83f, .26f, .48f), _stone);
                LandmarkBlock(root, "界石", new Vector3(0, .50f, 0), new Vector3(.32f, .70f, .32f), _stone);
                LandmarkBlock(root, "灯芯", new Vector3(0, .86f, 0), new Vector3(.17f, .13f, .17f), _ember);
            }

            BuildShelter(expedition.ShelterCenter + new NightPoint(-170, 32), -12);
            BuildShelter(expedition.ShelterCenter + new NightPoint(170, 33), 18);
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
            if (_supplyView && !run.Drops.Contains(_supplyItem))
            {
                Destroy(_supplyView.gameObject);
                _landmarkLids.Remove(_supplyItem);
                _supplyItem = null;
                _supplyView = null;
            }
            foreach (var item in run.Loot)
            {
                if (!item.IsChest && item.Kind is not (NightLootKind.Anvil or NightLootKind.Merchant or NightLootKind.Supply))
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

        private NightLoot _supplyItem;
        private Transform _supplyView;

        private Transform BuildLandmark(NightLoot item)
        {
            var root = new GameObject(item.Kind switch
            {
                NightLootKind.StoneChest => "遗弃矿道",
                NightLootKind.TreasureChest => "废墟宝箱",
                NightLootKind.Supply => "补给石龛",
                NightLootKind.Merchant => "归灯所货摊",
                _ => "锻造台"
            }).transform;
            root.SetParent(_settlements.transform, false);
            root.position = _terrain.LogicToWorld(item.Position);
            if (item.Kind == NightLootKind.Supply)
            {
                _supplyItem = item;
                _supplyView = root;
                LandmarkBlock(root, "祭座", new Vector3(0, .18f, 0), new Vector3(1.38f, .36f, .87f), _stone);
                LandmarkBlock(root, "龛台", new Vector3(0, .53f, .13f), new Vector3(.68f, .48f, .58f), _stone);
                LandmarkBlock(root, "龛顶", new Vector3(0, .89f, .26f), new Vector3(.96f, .18f, .72f), _iron);
                LandmarkBlock(root, "龛灯", new Vector3(0, .72f, -.15f), new Vector3(.24f, .30f, .21f), _ember);
                return null;
            }
            if (item.Kind == NightLootKind.Merchant)
            {
                LandmarkBlock(root, "货摊", new Vector3(0, .43f, 0), new Vector3(1.22f, .86f, .47f), _roof);
                LandmarkBlock(root, "石匣", new Vector3(.20f, .98f, 0), new Vector3(.36f, .24f, .38f), _ore);
                LandmarkBlock(root, "提灯", new Vector3(-.38f, .98f, 0), new Vector3(.20f, .24f, .21f), _ember);
                return null;
            }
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

            if (item.Kind == NightLootKind.StoneChest)
            {
                foreach (float x in new[] { -.96f, .96f })
                {
                    LandmarkBlock(root, "坑道支架", new Vector3(x, .91f, .45f), new Vector3(.19f, 1.85f, .20f), _roof);
                    LandmarkBlock(root, "矿石", new Vector3(x * 1.25f, .18f, -.28f), new Vector3(.49f, .38f, .48f), _ore);
                }
                LandmarkBlock(root, "坑道横梁", new Vector3(0, 1.84f, .45f), new Vector3(2.34f, .19f, .26f), _roof);
                LandmarkBlock(root, "背岩", new Vector3(0, .91f, .76f), new Vector3(1.7f, 1.78f, .31f), _stone);
                LandmarkBlock(root, "坑道顶石", new Vector3(0, 2f, .56f), new Vector3(1.65f, .20f, .47f), _stone);
                LandmarkBlock(root, "矿灯", new Vector3(0, 1.58f, .41f), new Vector3(.21f, .30f, .19f), _ember);
                for (int i = 0; i < 3; i++)
                {
                    float width = .33f + i * .08f;
                    LandmarkBlock(root, "矿渣", new Vector3(1.36f + i * .12f, .12f, -.69f + i * .24f),
                        new Vector3(width, .24f, width * .8f), _stone);
                }
                return hinge;
            }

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
            foreach (var material in _factionMaterials)
                Destroy(material);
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
            Destroy(_ore);
            Destroy(_ember);
        }
    }
}
