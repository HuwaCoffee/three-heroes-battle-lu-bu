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
        private readonly Label _traitTooltip;
        private IVisualElementScheduledItem _pendingTooltip;
        private NightMenu _lastMenu;
        private readonly List<MenuControl> _controls = new();
        private int _revision = -1;
        private float _titleSize = 35;

        internal NightDialogView(VisualElement root, NightTrialSystem trial, NightTrialPresentation assets,
            Font displayFont, Action<NightMenuAction, int> action)
        {
            _trial = trial;
            _action = action;
            _displayFont = displayFont;
            _layer = root.Q("dialog-layer");
            _scroll = root.Q<ScrollView>("dialog");
            _content = root.Q("dialog-content");
            _scroll.style.backgroundImage = assets.DialogFill;
            _traitTooltip = Text(_layer, "", "trait-tooltip");
            Show(_traitTooltip, false);
        }

        internal void Resize(float width, float height)
        {
            _scroll.style.width = Mathf.Min(706, width - 32);
            _scroll.style.maxHeight = Mathf.Max(34, height - 34);
            float padding = Mathf.Clamp(width * .032f, 16, 30);
            _content.style.paddingTop = _content.style.paddingBottom = padding;
            _content.style.paddingLeft = _content.style.paddingRight = padding;
            _titleSize = Mathf.Clamp(width * .03f, 23, 35);
            var title = _content.Q<Label>(className: "dialog-title");
            if (title != null)
                title.style.fontSize = _titleSize;
        }

        internal void Refresh()
        {
            if (_trial.MenuRevision == _revision)
                return;
            _revision = _trial.MenuRevision;
            var menu = _trial.Menu;
            var scrollOffset = menu != null && menu == _lastMenu ? _scroll.scrollOffset : Vector2.zero;
            _lastMenu = menu;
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
                case NightMenuKind.Trait:
                    Head("领取锻体", "返回");
                    _content.Add(TraitCard(menu.Trait));
                    Actions(Control("确认领取", "primary", NightMenuAction.ConfirmTrait));
                    break;
                case NightMenuKind.Pick: BuildPick(run, menu); break;
                case NightMenuKind.Bag: BuildBag(run, menu); break;
                case NightMenuKind.Discard:
                    Head("放下武器", "返回");
                    _content.Add(WeaponCard(run.Slots[menu.Slot]));
                    Describe("武器会落到身旁，迎战前可以捡回。");
                    Actions(Control("确认放下", "primary", NightMenuAction.ConfirmDiscard));
                    break;
                case NightMenuKind.Result: BuildResult(run); break;
                case NightMenuKind.Pause:
                    Title(_content, "已暂停");
                    Actions(Control("继续", "primary", NightMenuAction.Continue),
                        Control("重开试玩", "compact", NightMenuAction.Replay), Control("回标题", "compact", NightMenuAction.Home));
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

        private void BuildReward(NightMenu menu)
        {
            Head(NightEquipment.TierName(menu.Source.Tier) + "色奖励球");
            Describe("选择一项奖励。武器可收纳或直接换上，锻体立即作用于角色。");
            var options = Group("dialog-options", _content);
            for (int i = 0; i < menu.Source.Options.Count; i++)
            {
                var option = menu.Source.Options[i];
                options.Add(option.Weapon == null ? TraitCard(option.Trait, NightMenuAction.Option, i) :
                    WeaponCard(option.Weapon, action: NightMenuAction.Option, index: i));
            }
        }

        private void BuildPick(NightRun run, NightMenu menu)
        {
            bool full = _trial.WeaponCount == NightRun.SlotCount;
            bool valid = menu.Slot >= 0;
            Head(full ? "选择替换槽" : "收纳武器", "返回");
            Describe(full ? "六个槽已满。请选择要放到地上的那把刀，再确认替换。" : "选择空槽，或勾选设为手持。");
            SlotGrid(run, NightMenuAction.Target, menu.Slot, !full);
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
            Actions(toggle, Control(full ? "确认替换" : "确认收纳", "primary", NightMenuAction.ConfirmWeapon, enabled: valid));
        }

        private void BuildBag(NightRun run, NightMenu menu)
        {
            bool hasWeapon = menu.Slot >= 0 && run.Slots[menu.Slot] != null;
            int count = _trial.WeaponCount;
            Head("装备栏");
            Describe(menu.Moving ? "选择目标槽以换位。" : $"{count} / 6 把武器 · 药品 {run.Player.Medicine} / 2");
            SlotGrid(run, NightMenuAction.BagSlot, menu.Slot);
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
            Actions(Control("设为手持", "primary", NightMenuAction.Equip, enabled: hasWeapon && menu.Slot != run.Held),
                Control(menu.Moving ? "取消换位" : "换位", "compact", NightMenuAction.Move, enabled: hasWeapon),
                Control("丢弃", "compact", NightMenuAction.Discard, enabled: hasWeapon && count > 1));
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
            Title(_content, won ? "街口已清" : "巡灯熄灭");
            Describe(won ? "撑过四轮掌闸人。" : $"在第 {run.Round} 轮倒下。");
            string traits = "";
            foreach (var trait in run.Traits)
                traits += (traits.Length > 0 ? "、" : "") + NightEquipment.TraitName(trait);
            var stats = Group("stats", _content);
            Text(stats, $"单击最高伤害 {run.BestDamage}");
            Text(stats, $"累计受伤 {run.DamageTaken}");
            Text(stats, "本局锻体 " + (traits.Length > 0 ? traits : "暂无"));
            SlotGrid(run, null, -1);
            Actions(Control("再战一局", "primary", NightMenuAction.Replay), Control("回标题", "compact", NightMenuAction.Home));
        }

        private void SlotGrid(NightRun run, NightMenuAction? action, int selected, bool onlyEmpty = false)
        {
            for (int first = 0; first < NightRun.SlotCount; first += NightRun.GroupSize)
            {
                var heading = Text(_content, first == 0 ? "左组" : "右组", "group-label");
                heading.EnableInClassList("right-group", first != 0);
                var group = Group("slot-row", _content);
                for (int i = first; i < first + NightRun.GroupSize; i++)
                {
                    var weapon = run.Slots[i];
                    var card = WeaponCard(weapon, NightEquipment.SlotName(i), action, i, !onlyEmpty || weapon == null, run.Held == i);
                    card.EnableInClassList("selected", selected == i);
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
            var next = NightStats.From(slots, held, run.Traits, _trial.Settings);
            var stats = Group("stats", _content);
            Text(stats, $"确认后手持 {NightEquipment.SlotName(held)} · {NightEquipment.TierName(slots[held].Tier)}刀");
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
            int index = -1, bool enabled = true, bool current = false)
        {
            var tier = weapon?.Tier ?? NightTier.Gray;
            VisualElement card = Card(tier, action, index, enabled);
            card.EnableInClassList("current", current);
            Text(card, title ?? NightEquipment.TierName(tier) + "色武器", "card-tier");
            Text(card, weapon == null ? "空槽" : current ? "铁脊刀 · 手持" : "铁脊刀", "card-name");
            if (weapon == null)
                return card;

            string power = NightEquipment.TierPower(tier).ToString("F2", CultureInfo.InvariantCulture);
            Text(card, "基础伤害 ×" + power, "card-detail");
            string description = "";
            foreach (var affix in weapon.Affixes)
            {
                if (description.Length > 0)
                    description += "\n";
                description += NightEquipment.AffixName(affix.Kind) + " · " + NightEquipment.AffixDescription(affix) +
                    (NightEquipment.IsPack(affix.Kind) ? "〔携带〕" : "〔手持〕");
            }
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
