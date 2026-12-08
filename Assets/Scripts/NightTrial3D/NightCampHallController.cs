using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace NightTrial.World3D
{
    public sealed class NightCampHallController : MonoBehaviour
    {
        [SerializeField] private PanelSettings panelSettings;
        [SerializeField] private StyleSheet uiTheme;
        [SerializeField] private Font font;
        [SerializeField] private Material stoneMaterial;
        [SerializeField] private NightActorSpriteLibrary actorArt;
        [SerializeField] private Material actorPaper;

        private const string ArtExpeditionScene = "NightTrial3DArtPreview";

        private enum Station { None, Targets, Relics, Heroes, PreviewHeroes }
        private static readonly Vector3[] Stations = { new(0, 0, 3), new(-4.8f, 0, 1.15f), new(4.65f, 0, 1.4f) };
        private static readonly string[] StationNames = { "出征案", "遗物龛", "换英雄", "选择预览英雄" };
        private readonly List<Material> _materials = new();
        private readonly Label[] _stationLabels = new Label[3];
        private VisualElement _root, _overlay;
        private ScrollView _menu;
        private Label _summary, _target, _prompt;
        private Camera _camera;
        private Font _systemFont;
        private Transform _avatar;
        private GameObject _avatarModel;
        private SpriteRenderer _avatarSprite;
        private double _avatarFacing = Math.PI / 4;
        private NightHallProfile _profile;
        private Station _open, _near;
        private bool _departing;

        private void Start()
        {
            if (!panelSettings || !uiTheme || !stoneMaterial)
            {
                Debug.LogError("巡灯堂缺少 UI 画板或石材引用。", this);
                enabled = false;
                return;
            }
            _profile = NightHallProfile.Load();
            BuildRoom();
            DrawAvatar(false);
            BuildInterface();
            UpdatePrompt();
        }

        private void Update()
        {
            if (_departing || _root == null)
                return;
            bool moving = false;
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (_open == Station.None)
                {
                    float dx = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
                    float dz = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
                    var delta = Vector3.ClampMagnitude(new Vector3(dx, 0, dz), 1) * (4.9f * Time.unscaledDeltaTime);
                    moving = Walk(delta);
                    UpdatePrompt();
                    if (keyboard.fKey.wasPressedThisFrame && _near != Station.None)
                        Open(_near);
                }
                else if (keyboard.escapeKey.wasPressedThisFrame)
                    Open(Station.None);
            }
            DrawAvatar(moving);
            PositionLabels();
        }

        private bool Walk(Vector3 delta)
        {
            var previous = _avatar.position;
            var start = previous;
            var next = start + new Vector3(delta.x, 0, 0);
            if (CanStand(next))
                start = next;
            next = start + new Vector3(0, 0, delta.z);
            _avatar.position = CanStand(next) ? next : start;
            if (delta.sqrMagnitude > .0001f)
            {
                _avatar.rotation = Quaternion.LookRotation(delta);
                _avatarFacing = Math.Atan2(-delta.z, delta.x);
            }
            return (_avatar.position - previous).sqrMagnitude > .000001f;
        }

        private void DrawAvatar(bool moving)
        {
            if (!_avatarSprite)
                return;
            var sprite = NightHeroSprites.SampleLocomotion(actorArt, (NightRole)_profile.role, moving, _avatarFacing, Time.unscaledTime);
            _avatarSprite.enabled = sprite != null;
            _avatarModel.SetActive(!sprite);
            if (!sprite)
                return;
            _avatarSprite.sprite = sprite;
            _avatarSprite.transform.SetPositionAndRotation(_avatar.position,
                NightBillboard.FacingCamera(_camera, _avatar.position, yawOnly: false));
        }

        private static bool CanStand(Vector3 point)
        {
            if (Mathf.Abs(point.x) > 6.7f || point.z < -4.7f || point.z > 4.9f)
                return false;
            for (int i = 0; i < Stations.Length; i++)
            {
                var d = point - Stations[i];
                if (Mathf.Abs(d.x) < (i == 0 ? 1.52f : 1.10f) && Mathf.Abs(d.z) < .86f)
                    return false;
            }
            return true;
        }

        private void UpdatePrompt()
        {
            var found = Station.None;
            for (int i = 0; i < Stations.Length; i++)
                if (Vector3.Distance(_avatar.position, Stations[i]) <= 2.05f)
                {
                    found = (Station)(i + 1);
                    break;
                }
            _near = found;
            for (int i = 0; i < _stationLabels.Length; i++)
                _stationLabels[i].EnableInClassList("selected", i + 1 == (int)_near);
            _prompt.text = found == Station.None ? "WASD  移动  ·  走近设施后按 F" : $"F  {StationNames[(int)found - 1]}";
        }

        private void PositionLabels()
        {
            if (_root.panel == null)
                return;
            _camera.orthographicSize = Mathf.Max(7.6f, 8.4f / Mathf.Max(.4f, _camera.aspect));
            for (int i = 0; i < Stations.Length; i++)
            {
                var screen = _camera.WorldToScreenPoint(Stations[i] + new Vector3(0, 1.55f, -.15f));
                var point = RuntimePanelUtils.ScreenToPanel(_root.panel, new Vector2(screen.x, _camera.pixelHeight - screen.y));
                var label = _stationLabels[i];
                label.style.left = Mathf.Clamp(point.x - 54, 8, Mathf.Max(8, _root.layout.width - 116));
                label.style.top = Mathf.Clamp(point.y - 18, 12, Mathf.Max(12, _root.layout.height - 56));
            }
        }

        private void BuildInterface()
        {
            var ui = new GameObject("巡灯堂界面");
            ui.transform.SetParent(transform, false);
            ui.SetActive(false);
            var document = ui.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            ui.SetActive(true);
            _root = document.rootVisualElement;
            _root.pickingMode = PickingMode.Ignore;
            _root.AddToClassList("night-hall");
            _root.styleSheets.Add(uiTheme);
            string[] families = { "Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC" };
            var installed = Font.GetOSInstalledFontNames();
            var family = Array.Find(families, name => Array.IndexOf(installed, name) >= 0);
            if (family != null)
                _systemFont = Font.CreateDynamicFontFromOSFont(family, 18);
            var displayFont = _systemFont ? _systemFont : font;
            if (displayFont)
                _root.style.unityFontDefinition = FontDefinition.FromFont(displayFont);
            var title = new VisualElement { pickingMode = PickingMode.Ignore };
            title.AddToClassList("hall-heading");
            _root.Add(title);
            AddLabel(title, "巡灯堂", 27, "hall-title");
            _summary = AddLabel(title, "", 14, "hall-summary");
            _target = AddLabel(title, "", 12, "hall-target");
            RefreshSummary();

            for (int i = 0; i < Stations.Length; i++)
            {
                _stationLabels[i] = AddLabel(_root, StationNames[i], 13, "hall-station");
            }

            _prompt = AddLabel(_root, "", 15, "hall-prompt");

            _overlay = new VisualElement();
            _overlay.AddToClassList("hall-overlay");
            _root.Add(_overlay);
            _menu = new ScrollView(ScrollViewMode.Vertical);
            _menu.AddToClassList("hall-menu");
            _overlay.Add(_menu);
            Open(Station.None);
        }

        private void RefreshSummary()
        {
            var role = (NightRole)_profile.role;
            _summary.text = $"{NightRoster.Name(role)}   ·   巡灯印记 {_profile.marks:N0}";
            _target.text = $"目标  {NightHallProfile.TargetName((NightTarget)_profile.target)}";
        }

        private void Open(Station station)
        {
            _open = station;
            _overlay.style.display = station == Station.None ? DisplayStyle.None : DisplayStyle.Flex;
            if (station == Station.None)
                return;

            _menu.Clear();
            AddLabel(_menu, StationNames[(int)station - 1], 25, "hall-menu-title");
            switch (station)
            {
                case Station.Targets:
                    var chosenTarget = (NightTarget)_profile.target;
                    AddLabel(_menu, $"当前目标  {NightHallProfile.TargetName(chosenTarget)}", 14, "hall-context");
                    AddButton("选择暮潮守阙", () => SetTarget(NightTarget.TideWarden), chosenTarget == NightTarget.TideWarden);
                    AddButton("选择铁门掌闸人", () => SetTarget(NightTarget.IronGatekeeper), chosenTarget == NightTarget.IronGatekeeper);
                    AddButton("开始出征", () => Launch(NightHallLaunch.ExpeditionScene)).AddToClassList("launch");
                    if (actorArt && Application.CanStreamedLevelBeLoaded(ArtExpeditionScene))
                        AddButton("素材预览出征", OpenArtExpedition);
                    break;
                case Station.Relics:
                    AddLabel(_menu, $"{NightRoster.Name((NightRole)_profile.role)} · 可佩戴一件 · 持有 {_profile.marks:N0} 印记", 14, "hall-context");
                    for (int i = 0; i < NightHallProfile.Relics.Length; i++)
                    {
                        int index = i;
                        var relic = NightHallProfile.Relics[index];
                        bool available = _profile.CanEquip(index);
                        var label = available ? $"{relic.Name}  ·  {relic.Effect}"
                            : $"{relic.Name}  ·  {relic.RequiredMarks} 印记解锁";
                        AddButton(label, () => EquipRelic(index), _profile.equipped[_profile.role] == index).SetEnabled(available);
                    }
                    AddButton("卸下遗物", () => EquipRelic(-1)).SetEnabled(_profile.equipped[_profile.role] >= 0);
                    break;
                case Station.Heroes:
                    AddLabel(_menu, $"当前出征英雄  {NightRoster.Name((NightRole)_profile.role)}", 14, "hall-context");
                    for (int i = 0; i < NightRoster.Count; i++)
                    {
                        var role = (NightRole)i;
                        AddButton($"{NightRoster.Name(role)}  ·  {NightRoster.SkillName(role)} / {NightRoster.ArtName(role)}",
                            () => SelectRole(role), i == _profile.role);
                    }
                    break;
                case Station.PreviewHeroes:
                    for (int i = 0; i < NightRoster.Count; i++)
                    {
                        var role = (NightRole)i;
                        if (NightHeroSprites.SupportsRole(role))
                            AddButton(NightRoster.Name(role), () => Launch(ArtExpeditionScene, role)).name = $"preview-role-{role}";
                    }
                    break;
            }
            AddButton("返回巡灯堂", () => Open(Station.None)).AddToClassList("close");
            _menu.scrollOffset = Vector2.zero;
        }

        private void SetTarget(NightTarget target)
        {
            _profile.target = (int)target;
            _profile.Save();
            RefreshSummary();
            Open(Station.Targets);
        }

        private void EquipRelic(int index)
        {
            if (index >= 0 && !_profile.CanEquip(index))
                return;
            _profile.equipped[_profile.role] = index;
            _profile.Save();
            Open(Station.Relics);
        }

        private void SelectRole(NightRole role)
        {
            _profile.role = (int)role;
            _profile.Save();
            DrawAvatar(false);
            RefreshSummary();
            Open(Station.Heroes);
        }

        private void OpenArtExpedition()
        {
            if (NightHeroSprites.SupportsRole((NightRole)_profile.role))
                Launch(ArtExpeditionScene);
            else
                Open(Station.PreviewHeroes);
        }

        private void Launch(string sceneName, NightRole? selectedRole = null)
        {
            if (_departing)
                return;
            _departing = true;
            NightHallLaunch.Pending = new NightHallLaunch(_profile, selectedRole);
            SceneManager.LoadScene(sceneName);
        }

        private Button AddButton(string text, Action action, bool selected = false)
        {
            var button = new Button(action) { text = text };
            button.AddToClassList("hall-choice");
            button.EnableInClassList("selected", selected);
            _menu.Add(button);
            return button;
        }

        private static Label AddLabel(VisualElement parent, string content, int size, string styleClass)
        {
            var label = new Label(content) { pickingMode = PickingMode.Ignore };
            label.style.fontSize = size;
            label.AddToClassList(styleClass);
            parent.Add(label);
            return label;
        }

        private void BuildRoom()
        {
            var cameraObject = new GameObject("巡灯堂镜头");
            cameraObject.transform.SetParent(transform, false);
            _camera = cameraObject.AddComponent<Camera>();
            _camera.orthographic = true;
            _camera.orthographicSize = 7.6f;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(.046f, .063f, .088f);
            _camera.transform.position = new Vector3(0, 13, -13);
            _camera.transform.LookAt(new Vector3(0, 0, .45f));
            cameraObject.AddComponent<AudioListener>();

            var lamp = new GameObject("堂内天光");
            lamp.transform.SetParent(transform, false);
            lamp.transform.rotation = Quaternion.Euler(46, -22, 0);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, .93f, .84f);
            light.intensity = 1.5f;

            var floor = ColorMaterial(.22f, .32f, .38f);
            var stone = ColorMaterial(.28f, .37f, .43f);
            var bronze = ColorMaterial(.57f, .40f, .24f);
            var teal = ColorMaterial(.22f, .49f, .49f);
            var paper = ColorMaterial(.84f, .67f, .39f);
            var cloak = ColorMaterial(.47f, .21f, .18f);
            Box("青石台基", new Vector3(0, -.3f, .2f), new Vector3(14.6f, .6f, 11.5f), floor);
            Box("北墙", new Vector3(0, 1.15f, 5.7f), new Vector3(14.6f, 2.3f, .45f), stone);
            foreach (int side in new[] { -1, 1 })
            {
                Box("侧墙", new Vector3(7.15f * side, .62f, .65f), new Vector3(.4f, 1.25f, 10.1f), stone);
                for (int i = 0; i < 3; i++)
                {
                    float z = -3.7f + i * 3.15f;
                    Box("侧柱", new Vector3(6.75f * side, 1.15f, z), new Vector3(.42f, 2.3f, .42f), stone);
                    Box("柱灯", new Vector3(6.75f * side, 2.45f, z), new Vector3(.25f, .35f, .25f), paper);
                }
            }

            Box("入堂石纹", new Vector3(0, .01f, -.65f), new Vector3(1.85f, .025f, 8.4f), teal);
            Box("出征长案", Stations[0] + Vector3.up * .65f, new Vector3(2.72f, .22f, 1.3f), bronze);
            foreach (int side in new[] { -1, 1 })
                Box("长案托柱", Stations[0] + new Vector3(1.02f * side, .29f, 0), new Vector3(.23f, .58f, .83f), stone);
            Box("摊开的出征图", Stations[0] + Vector3.up * .78f, new Vector3(1.53f, .025f, .8f), paper);

            Box("遗物格", Stations[1] + Vector3.up * .43f, new Vector3(1.65f, .85f, 1.06f), stone);
            for (int i = -1; i <= 1; i++)
                Box("铜叶", Stations[1] + new Vector3(i * .46f, .92f, 0), new Vector3(.26f, .14f, .36f), bronze);

            Box("英魂壁底座", Stations[2] + Vector3.up * .26f, new Vector3(1.63f, .52f, 1.07f), stone);
            Box("英魂壁", Stations[2] + new Vector3(0, .94f, .20f), new Vector3(1.44f, 1.7f, .19f), teal);
            Box("英雄徽牌", Stations[2] + new Vector3(0, 1.1f, .08f), new Vector3(.54f, .65f, .11f), bronze);

            _avatar = new GameObject("巡灯人").transform;
            _avatar.SetParent(transform, false);
            _avatar.position = new Vector3(0, 0, -3.6f);
            _avatarModel = new GameObject("巡灯人模型");
            _avatarModel.transform.SetParent(_avatar, false);
            Box("披风", new Vector3(0, .59f, 0), new Vector3(.50f, .95f, .32f), cloak, _avatarModel.transform);
            Box("头盔", new Vector3(0, 1.15f, .02f), new Vector3(.31f, .30f, .29f), bronze, _avatarModel.transform);
            Box("手灯", new Vector3(.36f, .48f, .12f), new Vector3(.15f, .26f, .15f), paper, _avatarModel.transform);
            if (actorArt && actorPaper)
            {
                _avatarSprite = new GameObject("英雄素材").AddComponent<SpriteRenderer>();
                _avatarSprite.transform.SetParent(transform, false);
                _avatarSprite.sharedMaterial = actorPaper;
            }
        }

        private Material ColorMaterial(float r, float g, float b)
        {
            var material = new Material(stoneMaterial) { color = new Color(r, g, b) };
            _materials.Add(material);
            return material;
        }

        private void Box(string objectName, Vector3 point, Vector3 size, Material material, Transform parent = null)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = objectName;
            box.transform.SetParent(parent ? parent : transform, false);
            box.transform.localPosition = point;
            box.transform.localScale = size;
            box.GetComponent<Collider>().enabled = false;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private void OnDestroy()
        {
            if (_systemFont)
                Destroy(_systemFont);
            foreach (var material in _materials)
                if (material)
                    Destroy(material);
        }
    }
}
