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
        private VisualElement _panelRoot;
        private bool _helpOpen;
        private readonly Button[] _roleButtons = new Button[NightRoster.Count];
        private NightRole? _shownRole;

        internal NightArenaView Arena { get; }
        internal VisualElement WorldLabels { get; }

        internal NightInterface(VisualElement root, NightTrialSystem trial, NightTrialPresentation assets,
            Action<NightControl> control, Action<NightMenuAction, int> menu,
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
            _helpClose = Connect("help-close", NightControl.CloseHelp, focusable: true);
            _helpClose.RegisterCallback<KeyDownEvent, Action<NightControl>>(CloseHelpOnSpace, control);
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
            }
            else
            {
                root.style.backgroundColor = Color.clear;
                root.pickingMode = PickingMode.Ignore;
                WorldLabels = new VisualElement { name = "world-labels", pickingMode = PickingMode.Ignore };
                WorldLabels.AddToClassList("full-screen");
                root.Insert(0, WorldLabels);
            }
            root.RegisterCallback<GeometryChangedEvent>(evt => Resize(evt.newRect.width, evt.newRect.height));

            _hud = new NightHud(root, trial, assets);
            _dialog = new NightDialogView(root, trial, assets, _systemSerif, (action, index) =>
            {
                if (action == NightMenuAction.ToggleSound && trial.MenuKind == NightMenuKind.Settings)
                    control(NightControl.Sound);
                else
                    menu(action, index);
            });

            root.RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            root.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
            AttachPanel(root.panel);

            Button Connect(string name, NightControl intent, bool focusable = false)
            {
                var button = root.Q<Button>(name);
                button.focusable = focusable;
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
                if (!_trial.IsRoleAvailable(role))
                    continue;
                var weapon = NightRoster.StartingWeapon(role);
                var button = new Button(() => _trial.SelectRole(role))
                {
                    name = "role-" + role,
                    focusable = false
                };
                button.AddToClassList("role-option");
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("role-icon");
                icon.style.backgroundImage = assets.WeaponIcon(weapon);
                button.Add(icon);
                button.Add(new Label(NightRoster.Name(role)) { pickingMode = PickingMode.Ignore });
                var type = new Label(role switch
                {
                    NightRole.Knight => "大剑／小圆盾",
                    NightRole.Bard => NightRoster.TravelLuteName,
                    _ => NightRoster.WeaponType(weapon)
                })
                    { pickingMode = PickingMode.Ignore };
                type.AddToClassList("role-weapon");
                button.Add(type);
                _roleButtons[i] = button;
                row.Add(button);
            }

            _titleContent.Insert(_titleContent.IndexOf(_titleContent.Q("start")), roster);
            _subtitle.text = _trial.ExpeditionByDefault
                ? "白天探索废村与怪物群落，在灯台升级。暮潮收拢后迎战夜间首领。"
                : "选一名角色进入街口。开局带齐三类武器，滚轮或十字键左右切换手持武器。";
        }

        private void RefreshRoster(NightRole role)
        {
            _shownRole = role;
            for (int i = 0; i < _roleButtons.Length; i++)
                _roleButtons[i]?.EnableInClassList("selected", i == (int)role);
        }

        internal void Refresh(bool overlayOpen = false)
        {
            if (!overlayOpen && _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen)
                _panelRoot?.focusController?.focusedElement?.Blur();

            if (_trial.RosterEnabled && _trial.State.Phase == NightPhase.Title && _trial.State.Role != _shownRole)
                RefreshRoster(_trial.State.Role);
            _root.EnableInClassList("menu-open", _trial.MenuKind != NightMenuKind.None);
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

        internal void SetSound(bool enabled)
        {
            _sound.text = enabled ? "声音 开" : "声音 关";
            _dialog.SetSound(enabled);
        }
        internal void FocusMenuItem(int direction) => _dialog.Cycle(direction);
        internal void ActivateMenuItem() => _dialog.ActivateFocused();

        internal bool TryPointAtArena(Vector2 screenPosition, out NightPoint point)
        {
            point = default;
            var panel = _root.panel;
            if (panel == null || Arena == null)
                return false;
            var panelPoint = ToPanelPoint(panel, screenPosition);
            return panel.Pick(panelPoint) == Arena && Arena.TryStagePoint(panelPoint, out point);
        }

        internal bool CanPointAtWorld(Vector2 screenPosition)
        {
            var panel = _root.panel;
            if (panel == null)
                return false;

            var picked = panel.Pick(ToPanelPoint(panel, screenPosition));
            return picked == null || (picked != _root && !_root.Contains(picked));
        }

        private static Vector2 ToPanelPoint(IPanel panel, Vector2 screenPosition)
        {
            screenPosition.y = Screen.height - screenPosition.y;
            return RuntimePanelUtils.ScreenToPanel(panel, screenPosition);
        }

        private void Resize(float width, float height)
        {
            bool compact = width <= 700 || height <= 560;
            _root.EnableInClassList("short-screen", compact);
            _root.EnableInClassList("narrow-hud", width < 880);
            float margin = Mathf.Clamp(width * .031f, 16, 47);
            _topbar.style.paddingLeft = _topbar.style.paddingRight = margin;
            _controls.style.paddingLeft = _controls.style.paddingRight = margin;
            _playerHud.style.left = _bossHud.style.right = margin;
            _playerHud.style.width = Mathf.Min(430, width * (compact ? .38f : .34f));
            _bossHud.style.width = Mathf.Min(255, width * .27f);
            _hudBottom.style.left = _hudBottom.style.right = margin;
            _help.style.right = Mathf.Clamp(width * .03f, 12, 45);
            _help.style.width = Mathf.Min(398, Mathf.Max(0, width - 24));
            _titleContent.style.marginLeft = Mathf.Clamp(width * .074f, 26, 118);
            _titleContent.style.width = _trial.RosterEnabled
                ? Mathf.Min(440, width * (compact ? .86f : .49f))
                : compact ? Mathf.Min(440, width * .70f) : Mathf.Min(527, width * .54f);
            _titleName.style.fontSize = Mathf.Clamp(width * .08f, 50, 120);
            _subtitle.style.fontSize = Mathf.Clamp(width * .0146f, 15, 19);
            _banner.style.fontSize = Mathf.Clamp(width * .019f, 16, 27);
            float gap = compact ? 8 : Mathf.Clamp(width * .02f, 10, 28);
            foreach (var item in _controlHints)
                item.style.marginRight = gap;
            _dialog.Resize(width, height);
        }

        private void OnAttachToPanel(AttachToPanelEvent evt) => AttachPanel(evt.destinationPanel);

        private void OnDetachFromPanel(DetachFromPanelEvent evt) => DetachPanel();

        private void AttachPanel(IPanel panel)
        {
            var panelRoot = panel?.visualTree;
            if (panelRoot == _panelRoot)
                return;

            DetachPanel();
            if (panelRoot == null)
                return;

            // UI Toolkit 会把无焦点时的导航事件直接发给面板根节点。
            _panelRoot = panelRoot;
            panelRoot.RegisterCallback<KeyDownEvent>(TrapGameKeys, TrickleDown.TrickleDown);
            panelRoot.RegisterCallback<NavigationMoveEvent>(TrapNavigation, TrickleDown.TrickleDown);
            panelRoot.RegisterCallback<NavigationSubmitEvent>(TrapNavigationSubmit, TrickleDown.TrickleDown);
            panelRoot.RegisterCallback<NavigationCancelEvent>(TrapNavigation, TrickleDown.TrickleDown);
        }

        private void DetachPanel()
        {
            if (_panelRoot == null)
                return;

            _panelRoot.UnregisterCallback<KeyDownEvent>(TrapGameKeys, TrickleDown.TrickleDown);
            _panelRoot.UnregisterCallback<NavigationMoveEvent>(TrapNavigation, TrickleDown.TrickleDown);
            _panelRoot.UnregisterCallback<NavigationSubmitEvent>(TrapNavigationSubmit, TrickleDown.TrickleDown);
            _panelRoot.UnregisterCallback<NavigationCancelEvent>(TrapNavigation, TrickleDown.TrickleDown);
            _panelRoot = null;
        }

        private void TrapNavigation(EventBase evt)
        {
            evt.StopImmediatePropagation();
            IgnoreFocusEvent(evt);
        }

        private void TrapNavigationSubmit(NavigationSubmitEvent evt)
        {
            if (!_trial.HelpOpen)
                TrapNavigation(evt);
        }

        private void IgnoreFocusEvent(EventBase evt) => _panelRoot?.focusController?.IgnoreEvent(evt);

        private void CloseHelpOnSpace(KeyDownEvent evt, Action<NightControl> control)
        {
            if (evt.keyCode != KeyCode.Space || !_trial.HelpOpen || evt.altKey || evt.ctrlKey || evt.commandKey)
                return;

            evt.StopImmediatePropagation();
            control(NightControl.CloseHelp);
        }

        private void TrapGameKeys(KeyDownEvent evt)
        {
            if (evt.altKey || evt.ctrlKey || evt.commandKey)
                return;
            if (_trial.HelpOpen && evt.keyCode is KeyCode.Return or KeyCode.KeypadEnter or KeyCode.Space)
                return;
            else if (!NightInputRouter.IsGameKey(evt.keyCode))
                return;

            evt.StopImmediatePropagation();
            IgnoreFocusEvent(evt);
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
            _helpClose.UnregisterCallback<KeyDownEvent, Action<NightControl>>(CloseHelpOnSpace);
            _root.UnregisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            _root.UnregisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
            DetachPanel();
            _root.RemoveFromHierarchy();
            if (_systemUi)
                UnityEngine.Object.Destroy(_systemUi);
            if (_systemSerif)
                UnityEngine.Object.Destroy(_systemSerif);
        }
    }
}
