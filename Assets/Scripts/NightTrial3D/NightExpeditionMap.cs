using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace NightTrial.World3D
{
    internal sealed class NightExpeditionMap : IDisposable
    {
        private static readonly Color Village = new(.99f, .73f, .43f);
        private static readonly Color Camp = new(.93f, .54f, .48f);
        private static readonly Color Shrine = new(.57f, .86f, .94f);
        private static readonly Color Elite = new(1f, .48f, .28f);
        private static readonly Color Supply = new(.54f, .92f, .74f);
        private static readonly Color Treasure = new(.91f, .78f, .49f);
        private static readonly Color Smith = new(.80f, .73f, .98f);
        private static readonly Color Loot = new(.97f, .79f, .50f);
        private static readonly Color Recovery = new(.98f, .63f, .31f);
        private static readonly Color Waypoint = new(1f, .93f, .55f);
        private static readonly Color Safe = new(.76f, .57f, .98f);
        private static readonly Color Next = new(.80f, .88f, .86f);

        private readonly NightTerrainController _terrain;
        private NightTerrainRoute _navigator;
        private readonly List<NightPoint> _route = new();
        private NightPoint _routeOrigin, _routeDestination;
        private double _routeLength;
        private bool _routeReady;
        private readonly VisualElement _mini, _overlay, _surface, _markings;
        private readonly Button _open, _close, _clear, _findCamp, _findElite, _findSupply, _findChest, _findStone, _findShrine, _zoomIn, _zoomOut;
        private readonly Label _direction, _overviewStatus, _stage, _nextCircleLegend, _progress, _overviewProgress;
        private readonly Image _terrainImage;
        private readonly VisualElement _boonFilters, _legacyLegend;
        private readonly Button _findBeacon;
        private readonly Button[] _factionFilters = new Button[NightBoonCatalog.GodCount];
        private readonly List<MapSite> _sites = new();
        private NightRun _run;
        private int _day;
        private bool _shelter;
        private MapSite? _pin;
        private string _message;
        private Texture2D _texture;
        private int _zoom = 1;
        private NightPoint _zoomFocus;

        internal bool IsOpen { get; private set; }
        internal (NightPoint Position, string Name)? RouteMarker { get; private set; }

        internal NightExpeditionMap(NightTerrainController terrain, VisualElement root, VisualElement panel, Action toggle)
        {
            _terrain = terrain;
            _mini = new VisualElement { name = "expedition-map", pickingMode = PickingMode.Ignore };
            _mini.AddToClassList("expedition-map");
            _mini.generateVisualContent += DrawMini;
            panel.Add(_mini);
            _progress = Label(panel, "expedition-progress", "");
            _direction = Label(panel, "expedition-direction", "");
            _open = Button(panel, "expedition-map-toggle", "M  出征地图", toggle);

            _overlay = new VisualElement { name = "expedition-map-overlay" };
            _overlay.AddToClassList("expedition-map-overlay");
            _overlay.style.display = DisplayStyle.None;
            root.Add(_overlay);

            var window = Group(_overlay, "expedition-map-window");
            var header = Group(window, "expedition-map-header");
            Label(header, "expedition-map-title", "出征地图");
            var controls = Group(header, "expedition-map-controls");
            _zoomOut = Button(controls, "expedition-zoom-out", "−", () => SetZoom(_zoom - 1));
            _zoomOut.tooltip = "缩小地图";
            _zoomIn = Button(controls, "expedition-zoom-in", "+", () => SetZoom(_zoom + 1));
            _zoomIn.tooltip = "围绕标记或玩家放大地图";
            _close = Button(controls, "expedition-map-close", "关闭 · M / Esc", toggle);
            var body = Group(window, "expedition-map-body");
            _surface = Group(body, "expedition-map-surface");
            _surface.name = "expedition-map-surface";
            _terrainImage = new Image
            {
                name = "expedition-terrain-image", scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore
            };
            _terrainImage.style.position = Position.Absolute;
            _surface.Add(_terrainImage);
            _markings = Group(_surface, "full-screen");
            _markings.pickingMode = PickingMode.Ignore;
            _markings.generateVisualContent += DrawOverview;
            _surface.RegisterCallback<PointerDownEvent>(PickLocation);
            _surface.RegisterCallback<GeometryChangedEvent>(_ => RefreshTerrainFrame());
            _surface.RegisterCallback<WheelEvent>(evt =>
            {
                if (evt.delta.y == 0f)
                    return;
                SetZoom(_zoom + (evt.delta.y < 0f ? 1 : -1));
                evt.StopPropagation();
            });

            var sidebar = Group(body, "expedition-map-sidebar");
            _stage = Label(sidebar, "expedition-map-stage", "");
            Label(sidebar, "expedition-map-north", "↑ 北");
            _overviewProgress = Label(sidebar, "expedition-progress", "");
            _findCamp = RouteButton(sidebar, "expedition-find-camp", "狩猎 · 经验", MapTarget.Camp);
            _findElite = RouteButton(sidebar, "expedition-find-elite", "精英 · 稀有战利品", MapTarget.Elite);
            _findSupply = RouteButton(sidebar, "expedition-find-supply", "石龛 · 药瓶扩容", MapTarget.Supply);
            _findChest = RouteButton(sidebar, "expedition-find-chest", "废墟 · 武器", MapTarget.Chest);
            _findStone = RouteButton(sidebar, "expedition-find-stone", "矿道 · 锻造石", MapTarget.Stone);
            _findShrine = RouteButton(sidebar, "expedition-find-shrine", "灯台 · 整备", MapTarget.Shrine);
            _boonFilters = Group(sidebar, "boon-map-filters");
            _findBeacon = RouteButton(_boonFilters, "expedition-find-beacon", "信标 · 揭示阵营", MapTarget.Beacon);
            for (int i = 0; i < _factionFilters.Length; i++)
            {
                var god = (NightBoonGod)i;
                _factionFilters[i] = Button(_boonFilters, $"expedition-find-god-{i}", NightBoonCatalog.GodName(god), () =>
                    PinDestination(ClosestSite(MapTarget.Camp, god)));
            }
            var legend = Group(sidebar, "expedition-map-legend");
            _legacyLegend = legend;
            Label(legend, "legend-village", "◆ 废村");
            Label(legend, "legend-camp", "● 群落");
            Label(legend, "legend-elite", "▲ 精英营");
            Label(legend, "legend-elite", "■ 缚灯牢");
            Label(legend, "legend-supply", "✚ 补给石龛");
            Label(legend, "legend-shrine", "■ 灯台");
            Label(legend, "legend-loot", "◇ 待领奖励");
            Label(legend, "legend-treasure", "▰ 宝箱");
            Label(legend, "legend-smith", "◆ 锻造台");
            Label(legend, "legend-stone", "○ 矿道");
            var circles = Group(sidebar, "expedition-map-legend");
            Label(circles, "legend-current", "━ 安全圈");
            _nextCircleLegend = Label(circles, "legend-next", "┄ 下一圈");
            Label(sidebar, "expedition-map-terrain", "WASD 移动 · 滚轮缩放");
            var foot = Group(window, "expedition-map-footer");
            _overviewStatus = Label(foot, "expedition-map-status", "");
            _clear = Button(foot, "expedition-map-clear", "取消标记", ClearPin);
        }

        internal void SetOpen(bool open)
        {
            if (open == IsOpen)
                return;
            IsOpen = open;
            _message = null;
            _overlay.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
            if (open)
            {
                _terrainImage.image = _texture ? _texture : CreateTerrainMap();
                _overlay.BringToFront();
                _close.Focus();
                RefreshTerrainFrame();
                RefreshOverview();
            }
        }

        internal void Refresh(NightRun run, bool canOpen, string stage)
        {
            var expedition = run.Expedition;
            if (run != _run)
                _navigator = null;
            bool shelter = expedition?.Stage == NightExpeditionStage.FinalGate;
            if (run != _run || _day != expedition?.Day || _shelter != shelter)
            {
                _shelter = shelter;
                _run = run;
                _day = expedition?.Day ?? 0;
                _pin = null;
                _message = null;
                _zoom = 1;
                _route.Clear();
                _routeReady = false;
                if (IsOpen)
                    RefreshTerrainFrame();
            }
            _open.SetEnabled(canOpen);
            if (expedition == null)
                return;
            BuildSites(run, expedition);
            RefreshPin();
            var guide = Guide(expedition);
            var routeTarget = IsOpen ? _pin ?? guide : guide;
            RefreshRoute(routeTarget);
            var waypoint = _route.Count > 0 ? _route[0] : guide?.Position;
            RouteMarker = canOpen && !IsOpen && guide is { } worldTarget && waypoint is { } next &&
                _route.Count > 0 ? (next, worldTarget.Name) : null;
            int cleared = 0, total = 0;
            foreach (var camp in expedition.Camps)
                if (camp.PresentOn(expedition.Day))
                {
                    total++;
                    if (camp.Cleared)
                        cleared++;
                }
            _progress.style.display = expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
            _progress.text = cleared == total ? "今日遭遇已清" : $"今日清理 {cleared}/{total}";
            if (!guide.HasValue && expedition.Exploring)
                _direction.text = "在地图选择目的地";
            if (guide is { } target)
            {
                if (_routeReady && double.IsPositiveInfinity(_routeLength))
                    _direction.text = $"{target.Name} · 查看绕行";
                else
                {
                    double distance = _route.Count > 1 ? _routeLength : NightPoint.Distance(run.Player.Position, target.Position);
                    int meters = ToMeters(distance);
                    var bearing = Bearing((_route.Count > 1 ? waypoint.Value : target.Position) - run.Player.Position);
                    _direction.text = meters == 0 ? $"已到达 · {target.Name}" : $"{target.Name}  {bearing} {meters} 米";
                }
            }
            _direction.style.display = guide.HasValue || expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
            _mini.MarkDirtyRepaint();
            if (IsOpen)
            {
                _stage.text = shelter ? "最终整备\n归灯所" : $"第 {expedition.Day} 天\n{stage.TrimEnd()}";
                _overviewProgress.text = expedition.Exploring ? _progress.text : "";
                bool boons = expedition.UsesBoons;
                _findCamp.text = boons ? "最近神明据点" : "狩猎 · 经验";
                _findElite.text = boons ? "精英试炼 · 强赐福" : "精英 · 稀有战利品";
                _boonFilters.style.display = boons && expedition.Exploring ? DisplayStyle.Flex : DisplayStyle.None;
                _legacyLegend.style.display = boons ? DisplayStyle.None : DisplayStyle.Flex;
                var legacy = boons ? DisplayStyle.None : DisplayStyle.Flex;
                _findSupply.style.display = legacy;
                _findChest.style.display = legacy;
                _findStone.style.display = legacy;
                _findShrine.style.display = legacy;
                _findBeacon.SetEnabled(HasSite(MapTarget.Beacon));
                if (boons)
                    for (int i = 0; i < _factionFilters.Length; i++)
                        _factionFilters[i].SetEnabled(HasSite(MapTarget.Camp, (NightBoonGod)i));
                _findCamp.SetEnabled(HasSite(MapTarget.Camp));
                _findChest.SetEnabled(HasSite(MapTarget.Chest));
                _findElite.SetEnabled(HasSite(MapTarget.Elite));
                _findSupply.SetEnabled(HasSite(MapTarget.Supply));
                _findStone.SetEnabled(HasSite(MapTarget.Stone));
                _findShrine.SetEnabled(HasSite(MapTarget.Shrine));
                _nextCircleLegend.style.display = expedition.ShowsNextCircle ? DisplayStyle.Flex : DisplayStyle.None;
                RefreshOverview();
            }
        }

        private void BuildSites(NightRun run, NightExpedition expedition)
        {
            _sites.Clear();
            if (expedition.Exploring)
                foreach (var camp in expedition.Camps)
                {
                    if (!camp.PresentOn(expedition.Day) || camp.Cleared)
                        continue;
                    if (expedition.UsesBoons)
                    {
                        AddBoonCampSite(expedition, camp);
                        continue;
                    }
                    var color = camp.IsElite ? Elite : camp.IsVillage ? Village : Camp;
                    if (expedition.IsOutside(camp.Position))
                        color.a = .48f;
                    var shape = camp.IsSealed ? Symbol.Square : camp.IsElite ? Symbol.Triangle : camp.IsVillage ? Symbol.Diamond : Symbol.Circle;
                    var reward = camp.IsElite ? (expedition.Day == 1 ? "紫色奖励" : "金色奖励") :
                        camp.IsVillage ? "巡灯台与奖励" : "经验与武器";
                    if (camp.IsSealed)
                        reward += run.HasGaolKey ? " · 已持有石钥匙" : " · 需要石钥匙";
                    _sites.Add(new(camp.Position, camp.Name, shape, color, camp, reward));
                }
            foreach (var item in run.Loot)
            {
                switch (item.Kind)
                {
                    case NightLootKind.Boon when item.BoonReward.IsAvailable(0):
                        _sites.Add(new(item.Position, $"{NightBoonCatalog.GodName(item.BoonReward.God)} · 待领取", Symbol.Ring,
                            FactionColor(item.BoonReward.God), item, "到据点现场领取 · 三选一"));
                        break;
                    case NightLootKind.Beacon:
                        _sites.Add(new(item.Position, item.ShrineUsed ? "已点亮信标" : "阵营信标", Symbol.Cross,
                            item.ShrineUsed ? Safe : Shrine, item, "揭示附近未知据点的神明阵营"));
                        break;
                    case NightLootKind.RestFlame:
                        _sites.Add(new(item.Position, "归灯所火盆", Symbol.Cross, Shrine, item, "恢复生命与药瓶"));
                        break;
                    case NightLootKind.Shrine:
                        var color = item.ShrineUsed ? new Color(.35f, .60f, .67f) : Shrine;
                        _sites.Add(new(item.Position, item.ShrineUsed ? "已点亮的巡灯台" : "可补给的巡灯台",
                            Symbol.Square, color, item, item.ShrineUsed ? "花费经验升级" : "回复并花费经验升级"));
                        break;
                    case NightLootKind.Supply:
                        if (expedition.Exploring)
                            _sites.Add(new(item.Position, "补给石龛", Symbol.Cross, Supply, item, "药瓶上限 +1，同时补一瓶"));
                        break;
                    case NightLootKind.TreasureChest:
                        if (!item.ChestOpened && expedition.Exploring)
                            _sites.Add(new(item.Position, "废墟宝箱", Symbol.Chest, Treasure, item,
                                $"{NightEquipment.TierName(item.Tier)}色武器{(item.ContainsGaolKey ? "与石钥匙" : "")}"));
                        break;
                    case NightLootKind.StoneChest:
                        if (!item.ChestOpened && expedition.Exploring)
                            _sites.Add(new(item.Position, "遗弃矿道", Symbol.Ring, Smith, item, "锻造石【1】"));
                        break;
                    case NightLootKind.SmithingStone:
                        _sites.Add(new(item.Position, "锻造石【1】", Symbol.Ring, Smith, item, "用于强化灰色武器"));
                        break;
                    case NightLootKind.Merchant:
                        _sites.Add(new(item.Position, "归灯所商人", Symbol.Square, Smith, item, "购买锻造石【1】"));
                        break;
                    case NightLootKind.Anvil:
                        if (expedition.Exploring || expedition.Stage == NightExpeditionStage.FinalGate)
                            _sites.Add(new(item.Position, "锻造台", Symbol.Diamond, Smith, item, "用锻造石强化武器"));
                        break;
                    case NightLootKind.LostExperience:
                        _sites.Add(new(item.Position, "散落经验", Symbol.Ring, Recovery, item));
                        break;
                    case NightLootKind.Orb:
                        _sites.Add(new(item.Position, "待领取的奖励", Symbol.Ring, Loot, item));
                        break;
                    case NightLootKind.Weapon:
                        _sites.Add(new(item.Position, item.Weapon.Name, Symbol.Ring, Loot, item));
                        break;
                    case NightLootKind.Medicine:
                        _sites.Add(new(item.Position, "药品", Symbol.Ring, Loot, item));
                        break;
                }
            }
            if (expedition.Stage == NightExpeditionStage.FinalGate)
                _sites.Add(new(expedition.Gate, "暮潮之门", Symbol.Diamond, Waypoint, expedition));
            if (expedition.ShowsNextCircle)
                _sites.Add(new(expedition.TargetCenter, "下一安全区", Symbol.Ring, Next, expedition));
            if (expedition.Stage is NightExpeditionStage.NightBoss or NightExpeditionStage.FinalBoss)
                foreach (var boss in run.Enemies)
                    if (boss.Hp > 0 && !boss.IsMinion)
                        _sites.Add(new(boss.Position, boss.Name, Symbol.Diamond, Camp, boss));
        }

        private void AddBoonCampSite(NightExpedition expedition, NightCamp camp)
        {
            var color = camp.GodRevealed ? FactionColor(camp.God) : new Color(.68f, .66f, .62f);
            if (expedition.IsOutside(camp.Position))
                color.a = .50f;
            string name = camp.GodRevealed ? $"{NightBoonCatalog.GodName(camp.God)}试炼" : "未知阵营";
            string reward = camp.GodRevealed ? $"{NightBoonCatalog.Theme(camp.God)} · 赐福三选一" : "靠近据点或点亮信标揭示阵营";
            if (camp.IsElite)
            {
                name += " · 精英";
                reward += $" · 强度 {camp.Day + 1}";
            }
            else
                reward += $" · 强度 {camp.Day}";
            int duo = camp.GodRevealed ? _run.Boons.EligibleDuo(camp.God) : 0;
            if (duo > 0)
                reward += $" · 可出现{NightBoonCatalog.DuoName(duo)}";
            _sites.Add(new(camp.Position, name, camp.IsElite ? Symbol.Triangle : Symbol.Diamond, color, camp, reward));
        }

        private static Color FactionColor(NightBoonGod god)
        {
            uint rgba = NightBoonCatalog.GodColor(god);
            return new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
        }

        private void RefreshPin()
        {
            if (_pin is not { Source: { } source })
                return;
            foreach (var site in _sites)
                if (ReferenceEquals(site.Source, source))
                {
                    _pin = site;
                    return;
                }
            ClearPin();
        }

        private MapSite? Guide(NightExpedition expedition)
        {
            if (expedition.Stage == NightExpeditionStage.FinalGate)
                return _pin ?? new MapSite(expedition.Gate, "暮潮之门", Symbol.Diamond, Waypoint);
            var player = _run.Player.Position;
            if (expedition.IsOutside(player))
                return new MapSite(expedition.Center, "返回安全区", Symbol.Ring, Safe);
            if (_pin is { } pin)
                return pin;
            if (expedition.ShowsNextCircle &&
                NightPoint.Distance(player, expedition.TargetCenter) > expedition.TargetRadius)
                return new MapSite(expedition.TargetCenter, "前往下一安全区", Symbol.Ring, Next);
            return null;
        }

        private Button RouteButton(VisualElement parent, string name, string title, MapTarget target) =>
            Button(parent, name, title, () => PinDestination(ClosestSite(target)));

        private void PinDestination(MapSite? site)
        {
            if (site.HasValue)
                _pin = site;
            _message = site.HasValue ? null : "当前没有可推荐的步行路线";
            RefreshOverview();
        }

        private MapSite? ClosestSite(MapTarget target, NightBoonGod? god = null)
        {
            if (_run?.Expedition is not { } expedition)
                return null;
            var player = _run.Player.Position;
            var navigator = Navigator(expedition);
            navigator.StartAt(player);
            MapSite? nearest = null;
            double bestDistance = double.PositiveInfinity;
            foreach (var site in _sites)
            {
                if (!Matches(site, target, god) || expedition.IsOutside(site.Position))
                    continue;
                double distance = navigator.Measure(player, site.Position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = site;
                }
            }
            return nearest;
        }

        private bool HasSite(MapTarget target, NightBoonGod? god = null)
        {
            foreach (var site in _sites)
                if (Matches(site, target, god) && !_run.Expedition.IsOutside(site.Position))
                    return true;
            return false;
        }

        private bool Matches(MapSite site, MapTarget target, NightBoonGod? god) => target switch
        {
            MapTarget.Elite => site.Source is NightCamp { IsElite: true, IsSealed: false } ||
                _run.HasGaolKey && site.Source is NightCamp { IsGaol: true },
            MapTarget.Supply => site.Source is NightLoot { Kind: NightLootKind.Supply },
            MapTarget.Chest => site.Source is NightLoot { Kind: NightLootKind.TreasureChest },
            MapTarget.Stone => site.Source is NightLoot { Kind: NightLootKind.StoneChest or NightLootKind.SmithingStone },
            MapTarget.Shrine => site.Source is NightLoot { Kind: NightLootKind.Shrine },
            MapTarget.Beacon => site.Source is NightLoot { Kind: NightLootKind.Beacon, ShrineUsed: false },
            _ => site.Source is NightCamp { IsSealed: false } camp && (!god.HasValue || camp.GodRevealed && camp.God == god)
        };

        private NightTerrainRoute Navigator(NightExpedition expedition) =>
            _navigator ??= new NightTerrainRoute(new NightTerrainArenaSpace(_terrain), expedition.RouteNodes);

        private void RefreshRoute(MapSite? target)
        {
            if (!target.HasValue)
            {
                _routeReady = false;
                _route.Clear();
                return;
            }
            var start = _run.Player.Position;
            var destination = target.Value.Position;
            if (_routeReady && NightPoint.Distance(start, _routeOrigin) < 55 &&
                NightPoint.Distance(destination, _routeDestination) < 45 &&
                (_route.Count <= 1 || NightPoint.Distance(start, _route[0]) > 24))
                return;

            _routeOrigin = start;
            _routeDestination = destination;
            _routeReady = true;
            // The shelter has a short local route. Avoid building the field graph for it.
            _route.Clear();
            if (_run.Expedition.Stage == NightExpeditionStage.FinalGate ||
                NightPoint.Distance(start, destination) < 75)
            {
                _route.Add(destination);
                _routeLength = NightPoint.Distance(start, destination);
                return;
            }
            var navigator = Navigator(_run.Expedition);
            if (!navigator.IsClear(start, destination))
                navigator.StartAt(start);
            _routeLength = navigator.Trace(start, destination, _route);
        }

        private void PickLocation(PointerDownEvent evt)
        {
            if (evt.button != (int)MouseButton.LeftMouse || _run?.Expedition == null)
                return;
            Vector2 position = _surface.WorldToLocal(evt.position);
            var frame = OverviewFrame(_surface.contentRect);
            if (!frame.Contains(position))
                return;
            float nearest = 13f;
            MapSite? clicked = null;
            foreach (var site in _sites)
            {
                float distance = Vector2.Distance(frame.Project(site.Position), position);
                if (distance >= nearest)
                    continue;
                nearest = distance;
                clicked = site;
            }
            if (clicked.HasValue)
                _pin = clicked;
            else
            {
                var point = frame.Unproject(position);
                if (_shelter && NightPoint.Distance(point, _run.Expedition.ShelterCenter) > NightExpedition.ShelterRadius)
                {
                    _message = "最终战前可在归灯所范围内整备";
                    RefreshOverview();
                    return;
                }
                if (!_terrain.IsLogicWalkable(point, NightHeightGrid.DefaultFootprintRadius))
                {
                    _message = "该处不可落脚 · 请选择浅色地面或地图标记";
                    RefreshOverview();
                    return;
                }
                _pin = new MapSite(point, "自定义标记", Symbol.Diamond, Waypoint);
            }
            _message = null;
            RefreshOverview();
            evt.StopPropagation();
        }

        private void ClearPin()
        {
            _pin = null;
            _message = null;
            if (IsOpen)
                RefreshOverview();
        }

        private void SetZoom(int zoom)
        {
            _zoom = Mathf.Clamp(zoom, 1, 3);
            _zoomFocus = _pin?.Position ?? _run.Player.Position;
            RefreshTerrainFrame();
            _markings.MarkDirtyRepaint();
        }

        private void RefreshTerrainFrame()
        {
            if (!IsOpen)
                return;
            _zoomIn.SetEnabled(_zoom < 3);
            _zoomOut.SetEnabled(_zoom > 1);
            var frame = OverviewFrame(_surface.contentRect).Area;
            _terrainImage.style.left = frame.x;
            _terrainImage.style.top = frame.y;
            _terrainImage.style.width = frame.width;
            _terrainImage.style.height = frame.height;
        }

        private void RefreshOverview()
        {
            string guidance = "左键标记地点 · 地图打开时出征继续";
            if (_pin is { } pin)
            {
                RefreshRoute(pin);
                double length = _route.Count <= 1 && !double.IsPositiveInfinity(_routeLength)
                    ? NightPoint.Distance(_run.Player.Position, pin.Position) : _routeLength;
                string distance = double.IsPositiveInfinity(length) ? "需自行寻找绕路" : $"步行约 {ToMeters(length)} 米";
                string danger = _run.Expedition.IsOutside(pin.Position) ? " · 暮潮外" : "";
                guidance = $"{pin.Name} · {distance}{danger}{(pin.Detail == null ? "" : " · " + pin.Detail)}";
            }
            _overviewStatus.text = _message ?? guidance;
            _clear.SetEnabled(_pin.HasValue);
            _markings.MarkDirtyRepaint();
        }

        private static string Bearing(NightPoint delta)
        {
            int sector = (int)Math.Round(Math.Atan2(delta.Y, delta.X) * 4 / Math.PI);
            return ((sector + 8) % 8) switch
            {
                0 => "→", 1 => "↘", 2 => "↓", 3 => "↙",
                4 => "←", 5 => "↖", 6 => "↑", _ => "↗"
            };
        }

        private int ToMeters(double distance) => Mathf.RoundToInt((float)distance / _terrain.Config.LogicUnitsPerMeter);

        private void DrawMini(MeshGenerationContext context)
        {
            if (_run?.Expedition is not { } expedition || _mini.contentRect.height < 2)
                return;
            var area = _mini.contentRect;
            var focus = _run.Player.Position;
            double radius = expedition.Exploring ? Math.Clamp(expedition.Radius * .50, 690, 1750) : 880;
            var frame = new MapFrame(area, focus, (float)(Math.Min(area.width, area.height) * .43 / radius));
            Draw(context.painter2D, frame, expedition, area, large: false);
        }

        private void DrawOverview(MeshGenerationContext context)
        {
            if (_run?.Expedition is not { } expedition || _surface.contentRect.height < 2)
                return;
            var viewport = _surface.contentRect;
            var frame = OverviewFrame(viewport);
            var bounds = Rect.MinMaxRect(Mathf.Max(viewport.xMin, frame.Area.xMin),
                Mathf.Max(viewport.yMin, frame.Area.yMin), Mathf.Min(viewport.xMax, frame.Area.xMax),
                Mathf.Min(viewport.yMax, frame.Area.yMax));
            if (bounds.width > 16f && bounds.height > 16f)
                Draw(context.painter2D, frame, expedition, bounds, large: true);
        }

        private void Draw(Painter2D painter, MapFrame frame, NightExpedition expedition, Rect viewport, bool large)
        {
            if (_shelter)
                Circle(painter, frame.Project(expedition.ShelterCenter), (float)NightExpedition.ShelterRadius * frame.Scale, Waypoint, 1.3f);
            if (expedition.Exploring || expedition.StormActive)
                Circle(painter, frame.Project(expedition.Center), (float)expedition.Radius * frame.Scale, Safe, 1.5f);
            if (expedition.ShowsNextCircle)
                Circle(painter, frame.Project(expedition.TargetCenter), (float)expedition.TargetRadius * frame.Scale,
                    new Color(Next.r, Next.g, Next.b, .66f), 1f, dashed: large);

            foreach (var site in _sites)
            {
                var point = frame.Project(site.Position);
                if (viewport.Contains(point))
                    DrawSymbol(painter, site.Shape, point, large ? 5f : 2.8f, site.Color);
            }
            var player = ClampMarker(viewport, frame.Project(_run.Player.Position), 8);
            if (large && _route.Count > 0)
            {
                painter.strokeColor = new Color(.95f, .82f, .49f, .83f);
                painter.lineWidth = 1.6f;
                painter.BeginPath();
                painter.MoveTo(frame.Project(_run.Player.Position));
                foreach (var point in _route)
                    painter.LineTo(frame.Project(point));
                painter.Stroke();
            }
            if (Guide(expedition) is { } guide)
            {
                var destination = ClampMarker(viewport, frame.Project(guide.Position), 7);
                if (!large)
                    DrawSymbol(painter, Symbol.Diamond, destination, 4f, guide.Color);
                else if (_pin.HasValue)
                {
                    var pin = frame.Project(_pin.Value.Position);
                    DrawSymbol(painter, Symbol.Diamond, pin, 7f, Waypoint);
                    Circle(painter, pin, 10.5f, Waypoint, 1f);
                }
            }
            DrawSymbol(painter, Symbol.Circle, player, large ? 4.3f : 3.2f, Color.white);
            var facing = NightPoint.Unit(_run.Player.Facing);
            painter.strokeColor = Color.white;
            painter.lineWidth = 1.7f;
            painter.BeginPath();
            painter.MoveTo(player);
            painter.LineTo(player + new Vector2((float)facing.X, (float)facing.Y) * 8f);
            painter.Stroke();
        }

        private static void Circle(Painter2D painter, Vector2 point, float radius, Color color, float width, bool dashed = false)
        {
            if (radius <= 0f)
                return;
            painter.strokeColor = color;
            painter.lineWidth = width;
            if (!dashed)
            {
                painter.BeginPath();
                painter.Arc(point, radius, 0, 360);
                painter.Stroke();
                return;
            }
            for (int angle = 0; angle < 360; angle += 12)
            {
                painter.BeginPath();
                painter.Arc(point, radius, angle, angle + 7);
                painter.Stroke();
            }
        }

        private static void DrawSymbol(Painter2D painter, Symbol shape, Vector2 point, float radius, Color color)
        {
            if (shape == Symbol.Ring)
            {
                Circle(painter, point, radius + .7f, color, 1.6f);
                return;
            }
            if (shape == Symbol.Cross)
            {
                painter.strokeColor = color;
                painter.lineWidth = 2.2f;
                painter.BeginPath();
                painter.MoveTo(point - Vector2.right * radius);
                painter.LineTo(point + Vector2.right * radius);
                painter.MoveTo(point - Vector2.up * radius);
                painter.LineTo(point + Vector2.up * radius);
                painter.Stroke();
                return;
            }

            painter.fillColor = color;
            painter.BeginPath();
            if (shape == Symbol.Triangle)
            {
                painter.MoveTo(point + new Vector2(0, -radius - 1));
                painter.LineTo(point + new Vector2(radius + 1, radius));
                painter.LineTo(point + new Vector2(-radius - 1, radius));
                painter.ClosePath();
            }
            else if (shape == Symbol.Diamond)
            {
                painter.MoveTo(point + Vector2.up * radius);
                painter.LineTo(point + Vector2.right * radius);
                painter.LineTo(point + Vector2.down * radius);
                painter.LineTo(point + Vector2.left * radius);
                painter.ClosePath();
            }
            else if (shape is Symbol.Square or Symbol.Chest)
            {
                float halfHeight = shape == Symbol.Chest ? radius * .64f : radius;
                painter.MoveTo(point + new Vector2(-radius, -halfHeight));
                painter.LineTo(point + new Vector2(radius, -halfHeight));
                painter.LineTo(point + new Vector2(radius, halfHeight));
                painter.LineTo(point + new Vector2(-radius, halfHeight));
                painter.ClosePath();
            }
            else
                painter.Arc(point, radius, 0, 360);
            painter.Fill();
        }

        private static Vector2 ClampMarker(Rect viewport, Vector2 point, float inset) =>
            new(Mathf.Clamp(point.x, viewport.xMin + inset, viewport.xMax - inset),
                Mathf.Clamp(point.y, viewport.yMin + inset, viewport.yMax - inset));

        private MapFrame OverviewFrame(Rect area)
        {
            var grid = _terrain.Grid;
            var center = _terrain.WorldToLogic(grid.Origin + grid.Size * .5f);
            float scale = Mathf.Min(area.width / grid.Size.x, area.height / grid.Size.z) * _zoom;
            if (_shelter)
                scale = Mathf.Min(area.width, area.height) * _terrain.Config.LogicUnitsPerMeter /
                    (float)(NightExpedition.ShelterRadius * 2.6) * _zoom;
            float logicScale = scale / _terrain.Config.LogicUnitsPerMeter;
            var size = new Vector2(grid.Size.x, grid.Size.z) * scale;
            var offset = _zoom > 1 ? center - _zoomFocus : _shelter ? center - _run.Expedition.ShelterCenter : default;
            var mapCenter = area.center + new Vector2((float)offset.X, (float)offset.Y) * logicScale;
            return new MapFrame(new Rect(mapCenter - size * .5f, size), center, logicScale);
        }

        private Texture2D CreateTerrainMap()
        {
            const int maxSide = 320;
            var grid = _terrain.Grid;
            float sampleScale = maxSide / Mathf.Max(grid.Size.x, grid.Size.z);
            int width = Mathf.Max(2, Mathf.RoundToInt(grid.Size.x * sampleScale));
            int height = Mathf.Max(2, Mathf.RoundToInt(grid.Size.z * sampleScale));
            var pixels = new Color32[width * height];
            for (int z = 0; z < height; z++)
                for (int x = 0; x < width; x++)
                {
                    float east = grid.Origin.x + grid.Size.x * (x + .5f) / width;
                    float north = grid.Origin.z + grid.Size.z * (z + .5f) / height;
                    float elevation = (grid.SampleHeight(east, north) - grid.Origin.y) / grid.Size.y;
                    bool walkable = grid.IsWalkable(east, north);
                    float contour = elevation * 16f;
                    float light = Mathf.Clamp01(elevation * .88f + .13f);
                    Color land = Color.Lerp(new Color(.23f, .31f, .30f), new Color(.56f, .53f, .41f), light);
                    if (contour - Mathf.Floor(contour) < .13f)
                        land *= .87f;
                    pixels[z * width + x] = walkable
                        ? new Color(land.r, land.g, land.b)
                        : Color.Lerp(new Color(.07f, .09f, .13f), new Color(.21f, .20f, .20f), light);
                }
            _texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "出征地形图",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            _texture.SetPixels32(pixels);
            _texture.Apply(false, true);
            return _texture;
        }

        private static VisualElement Group(VisualElement parent, string style)
        {
            var element = new VisualElement();
            element.AddToClassList(style);
            parent.Add(element);
            return element;
        }

        private static Label Label(VisualElement parent, string style, string content)
        {
            var label = new Label(content) { name = style, pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            parent.Add(label);
            return label;
        }

        private static Button Button(VisualElement parent, string name, string content, Action click)
        {
            var button = new Button(click) { name = name, text = content };
            button.AddToClassList("quiet");
            parent.Add(button);
            return button;
        }

        public void Dispose()
        {
            _mini.generateVisualContent -= DrawMini;
            _markings.generateVisualContent -= DrawOverview;
            if (_texture)
            {
                if (Application.isPlaying)
                    UnityEngine.Object.Destroy(_texture);
                else
                    UnityEngine.Object.DestroyImmediate(_texture);
            }
            _overlay.RemoveFromHierarchy();
        }

        private enum Symbol { Circle, Square, Diamond, Ring, Triangle, Cross, Chest }
        private enum MapTarget { Camp, Elite, Supply, Chest, Stone, Shrine, Beacon }
        private readonly struct MapSite
        {
            internal readonly NightPoint Position;
            internal readonly string Name;
            internal readonly Symbol Shape;
            internal readonly Color Color;
            internal readonly object Source;
            internal readonly string Detail;

            internal MapSite(NightPoint position, string name, Symbol shape, Color color, object source = null, string detail = null) =>
                (Position, Name, Shape, Color, Source, Detail) = (position, name, shape, color, source, detail);
        }

        private readonly struct MapFrame
        {
            internal readonly Rect Area;
            internal readonly float Scale;
            private readonly NightPoint _focus;

            internal MapFrame(Rect area, NightPoint focus, float scale) => (Area, _focus, Scale) = (area, focus, scale);

            internal bool Contains(Vector2 point) => Scale > 0 && Area.Contains(point);
            internal Vector2 Project(NightPoint point) => Area.center +
                new Vector2((float)(point.X - _focus.X), (float)(point.Y - _focus.Y)) * Scale;
            internal NightPoint Unproject(Vector2 position) => _focus +
                new NightPoint((position.x - Area.center.x) / Scale, (position.y - Area.center.y) / Scale);
        }
    }
}
