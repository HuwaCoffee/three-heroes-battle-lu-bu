using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using static NightTrial.NightHud;

namespace NightTrial
{
    internal sealed class NightDialogView
    {
        private readonly NightTrialSystem _trial;
        private readonly Action<NightMenuAction, int> _action;
        private readonly VisualElement _layer, _content;
        private readonly ScrollView _scroll;
        private readonly Font _displayFont;
        private readonly NightTrialPresentation _assets;
        private readonly Label _traitTooltip;
        private IVisualElementScheduledItem _pendingTooltip;
        private NightMenu _lastMenu;
        private bool _lastStatusPage;
        private bool _soundEnabled;
        private readonly List<MenuControl> _controls = new();
        private int _revision = -1;
        private float _titleSize = 35;
        private float _screenWidth = 1000, _screenHeight = 700;
        private bool _sideDialog;
        private readonly VisualElement[] _bagSlots = new VisualElement[NightRun.SlotCount];
        private int _dragSlot = -1, _dragTarget = -1, _dragPointer;
        private Vector2 _dragStart;
        private bool _dragging;

        internal NightDialogView(VisualElement root, NightTrialSystem trial, NightTrialPresentation assets,
            Font displayFont, Action<NightMenuAction, int> action)
        {
            _trial = trial;
            _action = action;
            _displayFont = displayFont;
            _assets = assets;
            _layer = root.Q("dialog-layer");
            _scroll = root.Q<ScrollView>("dialog");
            _content = root.Q("dialog-content");
            _scroll.style.backgroundImage = assets.DialogFill;
            _traitTooltip = Text(_layer, "", "trait-tooltip");
            Show(_traitTooltip, false);
        }

        internal void Resize(float width, float height)
        {
            _screenWidth = width;
            _screenHeight = height;
            ResizePanel();
            float padding = Mathf.Clamp(width * .032f, 16, 30);
            _content.style.paddingTop = _content.style.paddingBottom = padding;
            _content.style.paddingLeft = _content.style.paddingRight = padding;
            _titleSize = Mathf.Clamp(width * .03f, 23, 35);
            var title = _content.Q<Label>(className: "dialog-title");
            if (title != null)
                title.style.fontSize = _titleSize;
        }

        private void ResizePanel()
        {
            _scroll.style.width = Mathf.Clamp(_screenWidth - 32, 1, _sideDialog ? 470 : 706);
            _scroll.style.maxHeight = Mathf.Max(34, _screenHeight - (_sideDialog ? 72 : 34));
        }

        internal void Refresh()
        {
            if (_trial.MenuRevision == _revision)
                return;
            _revision = _trial.MenuRevision;
            var menu = _trial.Menu;
            var scrollOffset = menu != null && menu == _lastMenu && menu.StatusPage == _lastStatusPage
                ? _scroll.scrollOffset : Vector2.zero;
            _lastMenu = menu;
            _lastStatusPage = menu?.StatusPage ?? false;
            ResetDrag();
            Array.Clear(_bagSlots, 0, _bagSlots.Length);
            _sideDialog = menu?.Kind is NightMenuKind.Bag or NightMenuKind.Pick or NightMenuKind.Discard;
            _layer.EnableInClassList("side-dialog", _sideDialog);
            ResizePanel();
            HideTooltip();
            Show(_layer, menu != null);
            _controls.Clear();
            _content.Clear();
            if (menu == null)
                return;

            var run = _trial.State;
            switch (menu.Kind)
            {
                case NightMenuKind.Reward: BuildReward(menu); break;
                case NightMenuKind.Boon: BuildBoonReward(run, menu); break;
                case NightMenuKind.Trait:
                    Head("领取锻体", "返回");
                    _content.Add(TraitCard(menu.Trait));
                    Actions(Control("确认领取", "primary", NightMenuAction.ConfirmTrait));
                    break;
                case NightMenuKind.Pick: BuildPick(run, menu); break;
                case NightMenuKind.Bag:
                    if (run.BoonExpedition)
                    {
                        Head("本局赐福");
                        BuildBoonLoadout(run, _content);
                    }
                    else
                        BuildBag(run, menu);
                    break;
                case NightMenuKind.Smithing: BuildSmithing(run, menu); break;
                case NightMenuKind.LevelUp: BuildLevelUp(run); break;
                case NightMenuKind.Shop: BuildShop(run); break;
                case NightMenuKind.Discard:
                    Head("放下武器", "返回");
                    _content.Add(WeaponCard(run.Slots[menu.Slot]));
                    Describe("武器会落到身旁，迎战前可以捡回。");
                    Actions(Control("确认放下", "primary", NightMenuAction.ConfirmDiscard));
                    break;
                case NightMenuKind.Result: BuildResult(run); break;
                case NightMenuKind.Pause: BuildPause(); break;
                case NightMenuKind.Settings:
                    Head("设置", "返回");
                    var sound = Control(SoundText, "compact", NightMenuAction.ToggleSound);
                    sound.name = "settings-sound";
                    Actions(sound);
                    break;
                case NightMenuKind.EndRun:
                    Head("结束本局", "取消");
                    Describe(run.HallCampaign ? "确认后返回巡灯堂，本局进度会结束。" : "确认后回到标题，本局进度会结束。");
                    Actions(Control("确认结束", "compact", NightMenuAction.ConfirmEndRun));
                    break;
            }
            _scroll.scrollOffset = scrollOffset;
            foreach (var control in _controls)
            {
                if (control.Action != menu.Focus || !control.Element.enabledSelf ||
                    (menu.FocusSlot >= 0 && control.Index != menu.FocusSlot))
                    continue;
                control.Element.Focus();
                break;
            }
        }

        private void BuildSmithing(NightRun run, NightMenu menu)
        {
            Head("锻造台");
            Describe($"锻造石【1】 ×{run.SmithingStones} · 可将一把灰色武器强化至蓝色");
            var choices = Group("reward-options", _content);
            for (int i = 0; i < NightRun.SlotCount; i++)
            {
                if (run.Slots[i] is not { Tier: NightTier.Gray } weapon)
                    continue;
                var card = WeaponCard(weapon, NightEquipment.SlotName(i), NightMenuAction.SmithingSlot, i,
                    current: i == run.Held, compact: true);
                card.EnableInClassList("selected", i == menu.Slot);
                choices.Add(card);
            }
            bool canSmith = run.SmithingStones > 0 && run.Slots[menu.Slot]?.Tier == NightTier.Gray;
            if (choices.childCount == 0)
                Describe("装备栏里没有灰色武器。");
            var confirm = Control("消耗一枚锻造石强化", "primary", NightMenuAction.ConfirmSmithing, enabled: canSmith);
            confirm.name = "confirm-smithing";
            Actions(confirm);
        }

        private void BuildLevelUp(NightRun run)
        {
            Head("巡灯台");
            PanelStat(_content, "等级", run.Level.ToString());
            PanelStat(_content, "持有经验", run.Experience.ToString("N0"));
            int cost = run.Expedition.ExperienceToNextLevel(run.Level);
            if (cost == 0)
                Describe("已达最高等级。");
            else
            {
                PanelStat(_content, "升级所需", cost.ToString("N0"));
                var confirm = Control($"升到 {run.Level + 1} 级", "primary", NightMenuAction.ConfirmLevel,
                    enabled: run.Experience >= cost);
                confirm.name = "confirm-level";
                Actions(confirm);
            }
        }

        private void BuildShop(NightRun run)
        {
            Head("归灯所商人");
            PanelStat(_content, "持有经验", run.Experience.ToString("N0"));
            PanelStat(_content, "锻造石【1】", $"持有 {run.SmithingStones}");
            var buy = Control(run.ShelterStoneBought ? "已售罄" : $"锻造石【1】 · {NightExpedition.ShelterStonePrice} 经验",
                "primary", NightMenuAction.BuyShelterStone,
                enabled: !run.ShelterStoneBought && run.Experience >= NightExpedition.ShelterStonePrice);
            buy.name = "buy-shelter-stone";
            Actions(buy);
        }

        private void BuildPause()
        {
            Title(_content, "已暂停");
            Actions(Control("继续游戏", "primary", NightMenuAction.Continue),
                Control("结束游戏", "compact", NightMenuAction.OpenEndRun),
                Control("设置", "compact", NightMenuAction.OpenSettings));
        }

        private string SoundText => _soundEnabled ? "声音 开" : "声音 关";

        internal void SetSound(bool enabled)
        {
            _soundEnabled = enabled;
            if (_content.Q<Button>("settings-sound") is { } sound)
                sound.text = SoundText;
        }

        internal void Cycle(int step)
        {
            if (_controls.Count == 0)
                return;
            var focused = _content.focusController?.focusedElement;
            int index = _controls.FindIndex(control => control.Element == focused);
            for (int attempt = 0; attempt < _controls.Count; attempt++)
            {
                index = (index + step + _controls.Count) % _controls.Count;
                if (!_controls[index].Element.enabledSelf)
                    continue;
                _controls[index].Element.Focus();
                return;
            }
        }

        internal void ActivateFocused()
        {
            var focused = _content.focusController?.focusedElement;
            foreach (var control in _controls)
            {
                if (control.Element != focused || !control.Element.enabledSelf)
                    continue;
                _action(control.Action, control.Index);
                return;
            }
        }

        private void BuildBoonReward(NightRun run, NightMenu menu)
        {
            Head($"{NightBoonCatalog.GodName(menu.Source.BoonReward.God)}的赐福");
            Describe("在此据点领取一项赐福。");
            var options = Group("reward-options", _content);
            for (int i = 0; i < menu.BoonChoices.Length; i++)
            {
                var boon = menu.BoonChoices[i];
                var card = Card((NightTier)boon.Rank, NightMenuAction.Option, i, true);
                card.name = $"boon-choice-{i}";
                Text(card, boon.Duo > 0 ? "双神赐福" : NightBoonCatalog.SlotName(boon.Slot), "card-tier");
                Text(card, boon.Name, "card-name");
                Text(card, boon.Description, "card-detail");
                if (boon.Duo == 0 && run.Boons[boon.Slot] is { } oldBoon)
                    Text(card, $"替换 {oldBoon.Name} · 强度 {oldBoon.Rank}", "card-detail");
                options.Add(card);
            }
        }

        private static void BuildBoonLoadout(NightRun run, VisualElement parent)
        {
            var list = Group("stats", parent);
            for (int i = 0; i < NightBoonCatalog.SlotCount; i++)
            {
                var slot = (NightBoonSlot)i;
                Text(list, run.Boons[slot] is { } boon ? $"{boon.Name} · 强度 {boon.Rank}" :
                    $"{NightBoonCatalog.SlotName(slot)} · 空槽", "result-detail");
            }
            for (int duo = 1; duo <= NightBoonCatalog.DuoCount; duo++)
                Text(list, run.Boons.HasDuo(duo) ? $"已获得 {NightBoonCatalog.DuoName(duo)}" :
                    $"{NightBoonCatalog.DuoName(duo)} · {NightBoonCatalog.DuoRecipe(duo)}", "card-detail");
        }

        private void BuildReward(NightMenu menu)
        {
            Head(NightEquipment.TierName(menu.Source.Tier) + "色奖励球");
            Describe("选择一项奖励。锻体作用于角色，武器收入装备栏。");
            var options = Group("reward-options", _content);
            for (int i = 0; i < menu.Source.Options.Count; i++)
            {
                var option = menu.Source.Options[i];
                options.Add(option.Weapon == null ? TraitCard(option.Trait, NightMenuAction.Option, i) :
                    WeaponCard(option.Weapon, action: NightMenuAction.Option, index: i));
            }
        }

        private void BuildPick(NightRun run, NightMenu menu)
        {
            bool valid = menu.Slot >= 0;
            Head("装备栏 · 替换", "返回");
            Describe("六个槽已满。选择一格比较，确认后旧武器会落到地上。");
            _content.Add(BuildInventorySlots(run, menu, NightMenuAction.Target));
            if (valid)
            {
                var compare = Group("compare-row", _content);
                compare.Add(WeaponCard(menu.Weapon, "新武器"));
                var old = WeaponCard(menu.Old, menu.Old != null ? "换下的武器" : "目标空格");
                old.style.marginLeft = 9;
                compare.Add(old);
                WeaponDiff(run, menu);
            }
            else
                _content.Add(WeaponCard(menu.Weapon, "待收纳武器"));

            var toggle = new Toggle { text = "设为手持" };
            toggle.AddToClassList("equip-choice");
            toggle.SetValueWithoutNotify(menu.Equip);
            toggle.RegisterValueChangedCallback(_ => _action(NightMenuAction.ToggleEquip, -1));
            _controls.Add(new MenuControl(toggle, NightMenuAction.ToggleEquip, -1));
            Actions(toggle, Control("确认替换", "primary", NightMenuAction.ConfirmWeapon, enabled: valid));
        }

        private void BuildBag(NightRun run, NightMenu menu)
        {
            Head(menu.StatusPage ? "角色面板" : "装备栏");
            var tabs = Group("bag-tabs", _content);
            var equipment = Control("装备", "compact", NightMenuAction.BagEquipment);
            equipment.name = "bag-equipment-tab";
            equipment.EnableInClassList("selected", !menu.StatusPage);
            var status = Control("角色面板", "compact", NightMenuAction.BagStatus);
            status.name = "bag-status-tab";
            status.EnableInClassList("selected", menu.StatusPage);
            tabs.Add(equipment);
            tabs.Add(status);
            if (menu.StatusPage)
            {
                BuildCharacterStatus(run);
                return;
            }

            bool hasWeapon = menu.Slot >= 0 && run.Slots[menu.Slot] != null;
            int count = _trial.WeaponCount;
            string materials = run.Expedition == null ? "" : $" · 锻造石【1】×{run.SmithingStones}";
            if (run.HasGaolKey)
                materials += " · 石钥匙×1";
            Describe(menu.Moving ? "选择目标槽以换位。" :
                $"{count} / 6 把武器 · 药品 {run.Player.Medicine} / {run.MedicineCapacity}{materials}");
            var details = BuildInventorySlots(run, menu, NightMenuAction.BagSlot);
            Actions(Control("设为手持", "primary", NightMenuAction.Equip, enabled: hasWeapon && menu.Slot != run.Held),
                Control(menu.Moving ? "取消换位" : "换位", "compact", NightMenuAction.Move, enabled: hasWeapon),
                Control("丢弃", "compact", NightMenuAction.Discard, enabled: hasWeapon && count > 1));
            _content.Add(details);
            if (run.RosterEnabled)
            {
                bool armed = run.Offhand == NightOffhand.Buckler;
                PanelStat(_content, "副手", armed ? "小圆盾" : "空置");
                var buckler = Control(armed ? "卸下小圆盾" : "装备小圆盾", "compact",
                    NightMenuAction.ToggleBuckler, enabled: _trial.CanToggleBuckler);
                buckler.name = "bag-buckler";
                Actions(buckler);
            }
            BuildTraits(run);
        }

        private void BuildCharacterStatus(NightRun run)
        {
            var stats = run.Stats;
            var attributes = run.Attributes;
            var player = run.Player;
            var weapon = run.HeldWeapon;
            Text(_content, run.RosterEnabled ? NightRoster.Name(run.Role) : "巡灯人", "trait-title");
            PanelStat(_content, "等级", run.Level.ToString());
            PanelStat(_content, "生命", $"{player.Hp} / {stats.Hp}", "status-hp");
            if (run.RosterEnabled)
            {
                PanelStat(_content, "蓝量", $"{player.Fp} / {attributes.MaxFp}", "status-fp");
                PanelStat(_content, "精力", $"{player.Stamina} / {attributes.MaxStamina}", "status-stamina");
                Text(_content, "基础属性", "trait-title");
                var grid = Group("panel-stats", _content);
                var left = Group("panel-column", grid);
                var right = Group("panel-column", grid);
                PanelStat(left, "生命力", attributes.vitality.ToString());
                PanelStat(left, "集中力", attributes.focus.ToString());
                PanelStat(left, "耐力", attributes.endurance.ToString());
                PanelStat(left, "力量", attributes.strength.ToString());
                PanelStat(right, "灵巧", attributes.dexterity.ToString());
                PanelStat(right, "智力", attributes.intelligence.ToString());
                PanelStat(right, "信仰", attributes.faith.ToString());
                PanelStat(right, "感应", attributes.arcane.ToString());
            }
            Text(_content, "战斗能力", "trait-title");
            PanelStat(_content, "手持武器", weapon.Name);
            PanelStat(_content, "武器伤害补正", $"×{attributes.WeaponPower(weapon.Kind):F2}");
            if (run.RosterEnabled)
            {
                PanelStat(_content, "副手", run.Offhand == NightOffhand.Buckler ? "小圆盾" : "空置");
                PanelStat(_content, "技艺", NightRoster.SkillName(run.Role));
                PanelStat(_content, "绝招", $"{NightRoster.ArtName(run.Role)} · {player.Energy} / {NightRun.MaxEnergy}");
            }
            PanelStat(_content, "伤害减免", $"{stats.Guard}%");
            PanelStat(_content, "削韧倍率", $"×{stats.Shear:F2}");
            PanelStat(_content, "闪避冷却", $"{stats.Dash / (double)NightGeometry.StepsPerSecond:F2} 秒");
            if (run.RosterEnabled && run.Role == NightRole.Knight)
                PanelStat(_content, "护命", run.LastStandUsed ? "已使用" : "就绪");
            BuildTraits(run);
        }

        private static void PanelStat(VisualElement parent, string name, string value, string id = null)
        {
            var row = Group("panel-stat", parent);
            Text(row, name, "panel-stat-name");
            Text(row, value, "panel-stat-value").name = id;
        }

        private void BuildTraits(NightRun run)
        {
            Text(_content, "本局锻体", "trait-title");
            var traits = Group("trait-row", _content);
            if (run.Traits.Count == 0)
                Text(traits, "暂无", "trait-chip");
            foreach (var trait in run.Traits)
            {
                var chip = Text(traits, NightEquipment.TraitName(trait), "trait-chip");
                string description = NightEquipment.TraitDescription(trait, _trial.Settings);
                chip.pickingMode = PickingMode.Position;
                chip.RegisterCallback<PointerEnterEvent>(_ => ScheduleTooltip(chip, description));
                chip.RegisterCallback<PointerLeaveEvent>(_ => HideTooltip());
            }
        }

        private VisualElement BuildInventorySlots(NightRun run, NightMenu menu, NightMenuAction action)
        {
            var details = new VisualElement();
            details.AddToClassList("slot-details");
            Show(details, false);

            void Inspect(int slot)
            {
                details.Clear();
                var weapon = slot >= 0 ? run.Slots[slot] : null;
                // 选中的替换槽已在下方的对照卡片里展示。
                bool show = weapon != null && (action != NightMenuAction.Target || slot != menu.Slot);
                Show(details, show);
                if (show)
                    details.Add(WeaponCard(weapon, NightEquipment.SlotName(slot) + " · 物品详情", current: run.Held == slot));
            }

            SlotGrid(run, action, menu.Slot, (card, slot) =>
            {
                card.RegisterCallback<PointerEnterEvent>(_ =>
                {
                    if (!_dragging)
                        Inspect(slot);
                });
                card.RegisterCallback<PointerLeaveEvent>(_ =>
                {
                    if (!_dragging)
                        Inspect(FocusedSlot(menu.Slot));
                });
                card.RegisterCallback<FocusInEvent>(_ => Inspect(slot));
                if (action == NightMenuAction.BagSlot)
                    EnableDrag((Button)card, slot);
            });
            if (menu.Slot >= 0)
                Inspect(menu.Slot);
            return details;
        }

        private int FocusedSlot(int selected)
        {
            var focused = _content.focusController?.focusedElement;
            foreach (var control in _controls)
                if (control.Index >= 0 && control.Element == focused)
                    return control.Index;
            return selected;
        }

        private void EnableDrag(Button card, int slot)
        {
            _bagSlots[slot] = card;
            card.clickable.activators.Clear();
            card.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0 || _dragSlot >= 0)
                    return;
                _dragSlot = slot;
                _dragPointer = evt.pointerId;
                _dragStart = new Vector2(evt.position.x, evt.position.y);
                card.Focus();
                card.CapturePointer(evt.pointerId);
                evt.StopImmediatePropagation();
            });
            card.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (_dragSlot != slot || _dragPointer != evt.pointerId || _trial.State.Slots[slot] == null)
                    return;
                var position = new Vector2(evt.position.x, evt.position.y);
                if (!_dragging && (position - _dragStart).sqrMagnitude < 36)
                    return;
                _dragging = true;
                card.AddToClassList("drag-source");
                SetDragTarget(SlotAt(position));
            });
            card.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (evt.button != 0 || _dragSlot != slot || _dragPointer != evt.pointerId)
                    return;
                int destination = SlotAt(new Vector2(evt.position.x, evt.position.y));
                bool dragging = _dragging;
                ResetDrag();
                if (dragging && destination >= 0 && destination != slot)
                    GameArchitecture.Interface.SendCommand(new NightTrialCommand(slot, destination));
                else if (!dragging && destination == slot)
                    _action(NightMenuAction.BagSlot, slot);
                evt.StopImmediatePropagation();
            });
            card.RegisterCallback<PointerCancelEvent>(evt =>
            {
                if (_dragSlot == slot && _dragPointer == evt.pointerId)
                    ResetDrag();
            });
            card.RegisterCallback<PointerCaptureOutEvent>(evt =>
            {
                if (_dragSlot == slot && _dragPointer == evt.pointerId)
                    ResetDrag();
            });
        }

        private int SlotAt(Vector2 position)
        {
            if (!_scroll.contentViewport.worldBound.Contains(position))
                return -1;
            for (int slot = 0; slot < _bagSlots.Length; slot++)
                if (_bagSlots[slot]?.worldBound.Contains(position) == true)
                    return slot;
            return -1;
        }

        private void SetDragTarget(int slot)
        {
            if (_dragTarget == slot)
                return;
            if (_dragTarget >= 0)
                _bagSlots[_dragTarget].RemoveFromClassList("drag-target");
            _dragTarget = slot;
            if (_dragTarget >= 0)
                _bagSlots[_dragTarget].AddToClassList("drag-target");
        }

        private void ResetDrag()
        {
            SetDragTarget(-1);
            if (_dragSlot < 0)
                return;
            var source = _bagSlots[_dragSlot];
            _dragSlot = -1;
            _dragging = false;
            source.RemoveFromClassList("drag-source");
            if (source.HasPointerCapture(_dragPointer))
                source.ReleasePointer(_dragPointer);
        }

        private void ScheduleTooltip(VisualElement chip, string description)
        {
            HideTooltip();
            var anchor = _layer.WorldToLocal(new Vector2(chip.worldBound.xMin, chip.worldBound.yMax));
            _traitTooltip.text = description;
            _traitTooltip.style.left = Mathf.Clamp(anchor.x, 12, Mathf.Max(12, _layer.layout.width - 274));
            _traitTooltip.style.top = Mathf.Min(anchor.y + 7, _layer.layout.height - 60);
            _pendingTooltip = _traitTooltip.schedule.Execute(() => Show(_traitTooltip, true)).StartingIn(500);
        }

        private void HideTooltip()
        {
            _pendingTooltip?.Pause();
            _pendingTooltip = null;
            Show(_traitTooltip, false);
        }

        private void BuildResult(NightRun run)
        {
            bool won = run.Phase == NightPhase.Won;
            var expedition = run.Expedition;
            Title(_content, won ? expedition == null ? "街口已清" : "暮潮已退" : "巡灯熄灭");
            if (expedition == null)
                Describe(won ? "撑过四轮掌闸人。" : $"在第 {run.Round} 轮倒下。");
            else if (run.BoonExpedition)
                Describe(won ? $"击败{NightHallProfile.TargetName(expedition.Target)}。" : $"出征结束 · 第 {expedition.Day} 天。");
            else
                Describe(won ? $"击败{NightHallProfile.TargetName(expedition.Target)}，最终等级 {run.Level}。"
                    : $"出征结束 · 第 {expedition.Day} 天 · 等级 {run.Level}。");
            if (run.HallCampaign)
            {
                string settlement = $"巡灯印记 +{run.SettlementMarks}";
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (run.DebugUsed)
                    settlement = "调试局 · 巡灯印记未计入";
#endif
                Text(_content, settlement, "result-overview").name = "result-settlement";
                Actions(Control("回巡灯堂", "primary", NightMenuAction.Home));
            }
            else
                Actions(Control("再战一局", "primary", NightMenuAction.Replay), Control("回标题", "compact", NightMenuAction.Home));

            Text(_content, "本局记录", "result-detail");
            string traits = "";
            foreach (var trait in run.Traits)
                traits += (traits.Length > 0 ? "、" : "") + NightEquipment.TraitName(trait);
            var stats = Group("stats", _content);
            Text(stats, $"单击最高伤害 {run.BestDamage}");
            Text(stats, $"累计受伤 {run.DamageTaken}");
            if (expedition != null)
            {
                Text(stats, $"倒下 {run.Deaths} 次");
                int cleared = 0;
                foreach (var camp in expedition.Camps)
                    if (camp.Cleared)
                        cleared++;
                Text(stats, $"清理 {cleared} 处遭遇");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Text(stats, $"地图种子 {expedition.Seed}").name = "result-seed";
#endif
            }
            if (traits.Length > 0)
                Text(stats, "本局锻体 " + traits);
            if (run.BoonExpedition)
            {
                Text(_content, "本局赐福", "result-detail");
                BuildBoonLoadout(run, _content);
                return;
            }
            Text(_content, "出征装备", "result-detail");
            var loadout = Group("result-loadout", _content);
            for (int slot = 0; slot < NightRun.SlotCount; slot++)
                if (run.Slots[slot] is { } weapon)
                    loadout.Add(WeaponCard(weapon, NightEquipment.SlotName(slot), current: run.Held == slot, compact: true));
        }

        private void SlotGrid(NightRun run, NightMenuAction? action, int selected, Action<VisualElement, int> configure = null)
        {
            for (int first = 0; first < NightRun.SlotCount; first += NightRun.GroupSize)
            {
                var heading = Text(_content, first == 0 ? "左组" : "右组", "group-label");
                heading.EnableInClassList("right-group", first != 0);
                var group = Group("slot-row", _content);
                for (int i = first; i < first + NightRun.GroupSize; i++)
                {
                    var weapon = run.Slots[i];
                    var card = WeaponCard(weapon, NightEquipment.SlotName(i), action, i,
                        current: run.Held == i, compact: true);
                    card.EnableInClassList("selected", selected == i);
                    configure?.Invoke(card, i);
                    if (i > first)
                        card.style.marginLeft = 9;
                    group.Add(card);
                }
            }
        }

        private void WeaponDiff(NightRun run, NightMenu menu)
        {
            var slots = (NightWeapon[])run.Weapons.Clone();
            slots[menu.Slot] = menu.Weapon;
            int held = menu.Equip ? menu.Slot : run.Held;
            var next = NightStats.From(slots, held, run.Traits, _trial.Settings, run.Attributes);
            var stats = Group("stats", _content);
            Text(stats, $"确认后手持 {NightEquipment.SlotName(held)} · {slots[held].Name}");
            int guard = next.Guard - run.Stats.Guard;
            int spirit = next.Spirit - run.Stats.Spirit;
            int renew = next.Renew - run.Stats.Renew;
            if (guard != 0) Text(stats, $"减伤 {Signed(guard)}%");
            if (spirit != 0) Text(stats, $"命中充能 {Signed(spirit)}");
            if (renew != 0) Text(stats, $"完美闪避回复 {Signed(renew)}%");
            if (guard == 0 && spirit == 0 && renew == 0) Text(stats, "携带词条收益持平");
        }

        private static string Signed(int number) => number > 0 ? "+" + number : number.ToString(CultureInfo.InvariantCulture);

        private VisualElement WeaponCard(NightWeapon weapon, string title = null, NightMenuAction? action = null,
            int index = -1, bool current = false, bool compact = false)
        {
            var tier = weapon?.Tier ?? NightTier.Gray;
            VisualElement card = Card(tier, action, index, true);
            card.EnableInClassList("current", current);
            card.EnableInClassList("slot-card", compact);
            card.EnableInClassList("empty-card", weapon == null);
            if (compact && weapon != null)
            {
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("slot-card-icon");
                icon.style.backgroundImage = _assets.WeaponIcon(weapon.Kind);
                card.Add(icon);
            }
            Text(card, title ?? NightEquipment.TierName(tier) + "色武器", "card-tier");
            Text(card, weapon == null ? "空槽" : current ? weapon.Name + " · 手持" : weapon.Name, "card-name");
            if (weapon == null || compact)
                return card;

            string power = NightEquipment.TierPower(tier).ToString("F2", CultureInfo.InvariantCulture);
            Text(card, "品质倍率 ×" + power, "card-detail");
            if (_trial.RosterEnabled)
            {
                var icon = new VisualElement { pickingMode = PickingMode.Ignore };
                icon.AddToClassList("weapon-detail-icon");
                icon.style.backgroundImage = _assets.WeaponIcon(weapon.Kind);
                card.Insert(0, icon);
                Text(card, $"{NightRoster.WeaponType(weapon.Kind)} · 角色补正 ×{_trial.State.Attributes.WeaponPower(weapon.Kind):F2}",
                    "card-detail");
                var attributes = _trial.State.Attributes;
                attributes.AttackCost(weapon.Kind, NightActionKind.Light1, out int light, out int lightFp);
                attributes.AttackCost(weapon.Kind, NightActionKind.Heavy, out int heavy, out int heavyFp);
                Text(card, $"首段普攻 / 重击耗精　{light} / {heavy}", "card-detail");
                if (lightFp != 0 || heavyFp != 0)
                    Text(card, $"首段普攻 / 重击耗蓝　{lightFp} / {heavyFp}", "card-detail");
            }
            string description = NightEquipment.DescribeAffixes(weapon);
            if (description.Length > 0)
                Text(card, description, "card-detail");
            return card;
        }

        private VisualElement TraitCard(NightTrait trait, NightMenuAction? action = null, int index = -1)
        {
            var tier = NightEquipment.TraitTier(trait);
            VisualElement card = Card(tier, action, index, true);
            Text(card, NightEquipment.TierName(tier) + "色锻体", "card-tier");
            Text(card, NightEquipment.TraitName(trait), "card-name");
            Text(card, NightEquipment.TraitDescription(trait, _trial.Settings), "card-detail");
            return card;
        }

        private VisualElement Card(NightTier tier, NightMenuAction? action, int index, bool enabled)
        {
            VisualElement card = action.HasValue ? Control("", "card", action.Value, index, enabled) : Group("card");
            SetTier(card, tier);
            return card;
        }

        private Button Control(string text, string styleClass, NightMenuAction action, int index = -1, bool enabled = true)
        {
            var button = new Button(() => _action(action, index)) { text = text };
            button.AddToClassList(styleClass);
            button.SetEnabled(enabled);
            _controls.Add(new MenuControl(button, action, index));
            return button;
        }

        private void Head(string title, string close = "关闭")
        {
            var line = Group("dialog-head", _content);
            Title(line, title);
            line.Add(Control(close, "quiet", NightMenuAction.Back));
        }

        private void Title(VisualElement parent, string text)
        {
            var label = Text(parent, text, "dialog-title");
            label.style.fontSize = _titleSize;
            if (_displayFont)
                label.style.unityFontDefinition = FontDefinition.FromFont(_displayFont);
        }

        private void Describe(string text) => Text(_content, text, "dialog-description");

        private void Actions(params VisualElement[] elements)
        {
            var row = Group("dialog-actions", _content);
            foreach (var element in elements)
                row.Add(element);
        }

        private static VisualElement Group(string styleClass, VisualElement parent = null)
        {
            var element = new VisualElement();
            element.AddToClassList(styleClass);
            parent?.Add(element);
            return element;
        }

        private static Label Text(VisualElement parent, string text, string styleClass = null)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            if (styleClass != null)
                label.AddToClassList(styleClass);
            parent.Add(label);
            return label;
        }

        private readonly struct MenuControl
        {
            internal readonly VisualElement Element;
            internal readonly NightMenuAction Action;
            internal readonly int Index;

            internal MenuControl(VisualElement element, NightMenuAction action, int index)
            {
                Element = element;
                Action = action;
                Index = index;
            }
        }
    }
}
