using System;
using UnityEngine;

using UnityEngine.UIElements;
using static NightTrial.NightHud;

namespace NightTrial
{
    internal sealed class NightInterface : IDisposable
    {
        private readonly NightTrialSystem _trial;
        private readonly NightHud _hud;
        private readonly NightDialogView _dialog;
        private readonly VisualElement _root, _help, _topbar, _controls, _titleContent, _playerHud, _bossHud, _hudBottom;
        private readonly VisualElement[] _controlHints;
        private readonly Label _titleName, _subtitle, _banner;
        private readonly Button _helpClose, _sound;
        private readonly Font _systemUi, _systemSerif;
        private bool _helpOpen;
        private readonly Button[] _roleButtons = new Button[NightRoster.Count];
        private NightRole? _shownRole;

        internal NightArenaView Arena { get; }
        internal VisualElement WorldLabels { get; }

        internal NightInterface(VisualElement root, NightTrialSystem trial, NightTrialPresentation assets,
            Action<NightControl> control, Action<NightInputAction> attack, Action<NightMenuAction, int> menu,
            bool includeCanvasArena = true)
        {
            _root = root;
            _trial = trial;
            _systemUi = UseSystemFont("Microsoft YaHei");
            _systemSerif = UseSystemFont("SimSun");
            root.style.unityFontDefinition = FontDefinition.FromFont(_systemUi ? _systemUi : assets.FallbackFont);
            _titleName = root.Q<Label>("title-name");
            if (_systemSerif)
                _titleName.style.unityFontDefinition = FontDefinition.FromFont(_systemSerif);
            _subtitle = root.Q<Label>("title-subtitle");
            _banner = root.Q<Label>("combat-banner");
            _topbar = root.Q("topbar");
            _controls = root.Q("controls");
            _help = root.Q("help");
            _titleContent = root.Q("title-content");
            _playerHud = root.Q("player-hud");
            _bossHud = root.Q("boss-hud");
            _hudBottom = root.Q("hud-bottom");
            _controlHints = _controls.Query(className: "control").ToList().ToArray();

            _topbar.style.backgroundImage = assets.TopFade;
            _controls.style.backgroundImage = assets.BottomFade;
            root.Q("title").style.backgroundImage = assets.TitleFade;
            root.Q("brand-icon").style.backgroundImage = assets.BrandIcon;

            foreach (string name in new[] { "hud", "title", "topbar", "controls" })
                AllowArenaInput(root.Q(name));
            _titleContent.pickingMode = PickingMode.Position;

            _sound = Connect("sound", NightControl.Sound);
            _helpClose = Connect("help-close", NightControl.CloseHelp);
            Connect("help-toggle", NightControl.Help);
            Connect("start", NightControl.Start);
            Connect("pause", NightControl.Pause);
            Connect("open-bag", NightControl.Bag);
            Connect("nearby-action", NightControl.Interact);
            Connect("next-round", NightControl.Advance);
            if (trial.RosterEnabled)
                BuildRoster(assets);

            if (includeCanvasArena)
            {
                Arena = new NightArenaView(trial, assets);
                root.Insert(0, Arena);
                Arena.RegisterCallback<PointerMoveEvent>(evt =>
                {
                    if (Arena.TryStagePoint(evt.position, out var stage))
                        _trial.SetPointer(stage);
                });
                Arena.RegisterCallback<PointerLeaveEvent>(_ => _trial.LeavePointer());
                Arena.RegisterCallback<PointerDownEvent>(evt =>
                {
                    if (evt.button == 0)
                        _trial.SetPointerLight(true);
                    else if (evt.button == 1)
                        attack(NightInputAction.Heavy);
                });
            }
            else
            {
                root.style.backgroundColor = Color.clear;
                root.pickingMode = PickingMode.Ignore;
                WorldLabels = new VisualElement { name = "world-labels", pickingMode = PickingMode.Ignore };
                WorldLabels.AddToClassList("full-screen");
                root.Insert(0, WorldLabels);
            }
            root.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button == 0)
                    _trial.SetPointerLight(false);
            }, TrickleDown.TrickleDown);
            root.RegisterCallback<PointerCancelEvent>(_ => _trial.SetPointerLight(false), TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(TrapGameKeys, TrickleDown.TrickleDown);
            root.RegisterCallback<NavigationMoveEvent>(evt => evt.StopImmediatePropagation(), TrickleDown.TrickleDown);
            root.RegisterCallback<NavigationSubmitEvent>(evt =>
            {
                if (!_trial.HelpOpen)
                    evt.StopImmediatePropagation();
            }, TrickleDown.TrickleDown);
            root.RegisterCallback<NavigationCancelEvent>(evt => evt.StopImmediatePropagation(), TrickleDown.TrickleDown);
            root.RegisterCallback<GeometryChangedEvent>(evt => Resize(evt.newRect.width, evt.newRect.height));

            _hud = new NightHud(root, trial, assets);
            _dialog = new NightDialogView(root, trial, assets, _systemSerif, menu);

            Button Connect(string name, NightControl intent)
            {
                var button = root.Q<Button>(name);
                button.clicked += () => control(intent);
                return button;
            }
        }

        private void BuildRoster(NightTrialPresentation assets)
        {
            var roster = new VisualElement { name = "role-picker" };
            roster.AddToClassList("role-picker");
            var row = new VisualElement();
            row.AddToClassList("role-options");
            roster.Add(row);
            for (int i = 0; i < _roleButtons.Length; i++)
            {
                var role = (NightRole)i;
                var weapon = NightRoster.StartingWeapon(role);
                var button = new Button(() => _trial.SelectRole(role)) { name = "role-" + role };
                button.AddToClassList("role-option");
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("role-icon");
                icon.style.backgroundImage = assets.WeaponIcon(weapon);
                button.Add(icon);
                button.Add(new Label(NightRoster.Name(role)) { pickingMode = PickingMode.Ignore });
                var type = new Label(role == NightRole.Knight ? "大剑／小圆盾" : NightRoster.WeaponType(weapon))
                    { pickingMode = PickingMode.Ignore };
                type.AddToClassList("role-weapon");
                button.Add(type);
                _roleButtons[i] = button;
                row.Add(button);
            }

            _titleContent.Insert(_titleContent.IndexOf(_titleContent.Q("start")), roster);
            _subtitle.text = "选一名角色进入街口。开局带齐三类武器，按 G / H 换手持。";
        }

        private void RefreshRoster(NightRole role)
        {
            _shownRole = role;
            for (int i = 0; i < _roleButtons.Length; i++)
                _roleButtons[i].EnableInClassList("selected", i == (int)role);
        }

        internal void Refresh()
        {
            if (_trial.RosterEnabled && _trial.State.Phase == NightPhase.Title && _trial.State.Role != _shownRole)
                RefreshRoster(_trial.State.Role);
            _hud.Refresh();
            _dialog.Refresh();
            if (_helpOpen != _trial.HelpOpen)
            {
                _helpOpen = _trial.HelpOpen;
                Show(_help, _helpOpen);
                if (_helpOpen)
                    _helpClose.Focus();
            }
        }

        internal void SetSound(bool enabled) => _sound.text = enabled ? "声音 开" : "声音 关";
        internal void FocusMenuItem(int direction) => _dialog.Cycle(direction);
        internal void ActivateMenuItem() => _dialog.ActivateFocused();

        internal bool CanPointAtWorld(Vector2 screenPosition)
        {
            var panel = _root.panel;
            if (panel == null)
                return false;

            screenPosition.y = Screen.height - screenPosition.y;
            var picked = panel.Pick(RuntimePanelUtils.ScreenToPanel(panel, screenPosition));
            return picked == null || (picked != _root && !_root.Contains(picked));
        }

        private void Resize(float width, float height)
        {
            bool compact = width <= 700 || height <= 560;
            _root.EnableInClassList("short-screen", compact);
            float margin = Mathf.Clamp(width * .031f, 16, 47);
            _topbar.style.paddingLeft = _topbar.style.paddingRight = margin;
            _controls.style.paddingLeft = _controls.style.paddingRight = margin;
            _playerHud.style.left = _bossHud.style.right = margin;
            _playerHud.style.width = _bossHud.style.width = Mathf.Min(255, width * .27f);
            _hudBottom.style.left = _hudBottom.style.right = margin;
            _help.style.right = Mathf.Clamp(width * .03f, 12, 45);
            _help.style.width = Mathf.Min(398, Mathf.Max(0, width - 24));
            _titleContent.style.marginLeft = Mathf.Clamp(width * .074f, 26, 118);
            _titleContent.style.width = _trial.RosterEnabled
                ? Mathf.Min(440, width * (compact ? .86f : .49f))
                : compact ? Mathf.Min(440, width * .70f) : Mathf.Min(527, width * .54f);
            _titleName.style.fontSize = Mathf.Clamp(width * .08f, 50, 120);
            _subtitle.style.fontSize = Mathf.Clamp(width * .0146f, 15, 19);
            _banner.style.fontSize = Mathf.Clamp(width * .03f, 21, 44);
            float gap = compact ? 8 : Mathf.Clamp(width * .02f, 10, 28);
            foreach (var item in _controlHints)
                item.style.marginRight = gap;
            _dialog.Resize(width, height);
        }

        private void TrapGameKeys(KeyDownEvent evt)
        {
            if (evt.altKey || evt.ctrlKey || evt.commandKey)
                return;
            if (evt.keyCode == KeyCode.Tab)
            {
                if (_trial.MenuKind != NightMenuKind.Bag)
                    return;
            }
            else if (_trial.HelpOpen && evt.keyCode is KeyCode.Return or KeyCode.KeypadEnter or KeyCode.Space)
                return;
            else if (!NightInputRouter.IsGameKey(evt.keyCode))
                return;

            evt.StopImmediatePropagation();
            _root.focusController?.IgnoreEvent(evt);
        }

        private static Font UseSystemFont(string name)
        {
            if (SystemInfo.operatingSystemFamily != OperatingSystemFamily.Windows ||
                Array.IndexOf(Font.GetOSInstalledFontNames(), name) < 0)
                return null;
            return Font.CreateDynamicFontFromOSFont(name, 18);
        }

        private static void AllowArenaInput(VisualElement element)
        {
            if (element is not Button)
                element.pickingMode = PickingMode.Ignore;
            foreach (var child in element.Children())
                AllowArenaInput(child);
        }

        public void Dispose()
        {
            _root.RemoveFromHierarchy();
            if (_systemUi)
                UnityEngine.Object.Destroy(_systemUi);
            if (_systemSerif)
                UnityEngine.Object.Destroy(_systemSerif);
        }
    }
}
