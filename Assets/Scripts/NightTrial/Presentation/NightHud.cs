using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace NightTrial
{
    internal sealed class NightHud
    {
        private static readonly string[] TierClasses = { "gray", "blue", "purple", "gold" };
        private readonly NightTrialSystem _trial;
        private readonly NightTrialPresentation _assets;
        private readonly VisualElement _hud, _title, _pause, _boss, _nearby, _bag, _next, _heldTier;
        private readonly VisualElement _health, _dash, _dashState, _wallet, _levelReady;
        private readonly BossMeter _primaryBoss, _secondaryBoss;
        private readonly AbilityOrb _skill, _art;
        private readonly Label _medicine, _roundTitle, _banner, _toast, _nearbyLabel, _nearbyDetail, _heldName, _level;
        private readonly Button _nearbyAction;
        private readonly Label _experience;
        private int _experienceValue = -1;
        private readonly VisualElement[] _sparks = new VisualElement[NightRun.MaxFire];
        private readonly VisualElement[] _pips = new VisualElement[NightRun.RoundCount];
        private readonly VisualElement[] _slots = new VisualElement[NightRun.SlotCount];
        private readonly NightWeapon[] _lastSlots = new NightWeapon[NightRun.SlotCount];
        private readonly VisualElement _resources, _stamina, _fp;
        private readonly VisualElement _healthTrack, _staminaTrack, _fpTrack;
        private readonly Label _playerName, _skillName, _artName, _offhandStatus, _lastStandStatus;
        private NightAttributes _shownAttributes;
        private int _shownLevel;
        private int _lastStamina, _lastFp;
        private NightRun _currentRun;
        private NightPhase _phase;
        private NightWeapon _heldWeapon;
        private NightLoot _nearItem;
        private int _hp, _maxHp, _medicineValue, _medicineCapacity, _round, _levelValue, _held = -1;
        private bool _claimed;
        private NightOffhand _offhand;
        private bool _lastStandUsed;

        private readonly VisualElement _boonStrip, _levelBadge, _weaponShortcuts, _helpWeaponSwitch, _helpGodCall;
        private readonly Label[] _boonSlots = new Label[NightBoonCatalog.SlotCount];
        private readonly Label _godGauge;
        private int _boonRevision = -1;

        internal NightHud(VisualElement root, NightTrialSystem trial, NightTrialPresentation assets)
        {
            _trial = trial;
            _assets = assets;
            _hud = root.Q("hud");
            _title = root.Q("title");
            _pause = root.Q("pause");
            _boss = root.Q("boss-hud");
            _nearby = root.Q("nearby");
            _bag = root.Q("open-bag");
            _next = root.Q("next-round");
            _heldTier = root.Q("held-tier");
            _health = root.Q("hp-fill");
            _resources = root.Q("combat-resources");
            _stamina = root.Q("stamina-fill");
            _fp = root.Q("fp-fill");
            _healthTrack = root.Q("hp-track");
            _staminaTrack = root.Q("stamina-track");
            _fpTrack = root.Q("fp-track");
            _playerName = root.Q<Label>("player-name");
            _skillName = root.Q<Label>("skill-name");
            _artName = root.Q<Label>("art-name");
            _offhandStatus = root.Q<Label>("offhand-status");
            _lastStandStatus = root.Q<Label>("last-stand-status");
            _dash = root.Q("dash-fill");
            _dashState = root.Q("dash-state");
            _wallet = root.Q("expedition-wallet");
            _experience = root.Q<Label>("expedition-experience");
            _levelReady = root.Q("level-ready");
            _levelBadge = root.Q("level-badge");
            _weaponShortcuts = root.Q("weapon-shortcuts");
            _helpWeaponSwitch = root.Q("help-weapon-switch");
            _helpGodCall = root.Q("help-god-call");
            _boonStrip = new VisualElement { name = "boon-loadout", pickingMode = PickingMode.Ignore };
            _boonStrip.AddToClassList("boon-loadout");
            for (int i = 0; i < _boonSlots.Length; i++)
            {
                _boonSlots[i] = new Label();
                _boonStrip.Add(_boonSlots[i]);
            }
            _godGauge = new Label { name = "god-gauge" };
            _godGauge.AddToClassList("god-gauge");
            _boonStrip.Add(_godGauge);
            root.Q("player-hud").Add(_boonStrip);
            _skill = new AbilityOrb(root.Q("skill-orb"), 0x8fc5ceff);
            _art = new AbilityOrb(root.Q("art-orb"), 0xeeb86eff);
            _primaryBoss = new BossMeter(_boss.Q("boss-primary"), assets);
            _secondaryBoss = new BossMeter(_boss.Q("boss-secondary"), assets);
            _health.style.backgroundImage = assets.PlayerHealth;
            _medicine = root.Q<Label>("medicine");
            _roundTitle = root.Q<Label>("round-title");
            _level = root.Q<Label>("player-level");
            _banner = root.Q<Label>("combat-banner");
            _toast = root.Q<Label>("toast");
            _nearbyLabel = root.Q<Label>("nearby-label");
            _nearbyDetail = root.Q<Label>("nearby-detail");
            _nearbyAction = root.Q<Button>("nearby-action");
            _heldName = root.Q<Label>("held-name");

            for (int i = 0; i < _sparks.Length; i++)
                _sparks[i] = root.Q($"spark-{i}");
            for (int i = 0; i < _pips.Length; i++)
                _pips[i] = root.Q($"pip-{i}");
            for (int i = 0; i < _slots.Length; i++)
                _slots[i] = root.Q($"slot-{i}");
        }

        internal void Refresh()
        {
            var run = _trial.State;
            var p = run.Player;
            bool rest = run.Phase == NightPhase.Rest;
            bool fight = run.Phase == NightPhase.Fight;
            bool reset = run != _currentRun;
            if (reset || run.Phase != _phase || run.Claimed != _claimed)
            {
                bool title = run.Phase == NightPhase.Title;
                Show(_title, title);
                Show(_hud, !title);
                Show(_resources, run.RosterEnabled);
                Show(_pause, fight || rest);
                Show(_bag, rest);
                Show(_next, run.Expedition == null && rest && run.Claimed);
                Show(_wallet, run.Expedition != null && !run.BoonExpedition && (rest || fight));
                Show(_levelBadge, !run.BoonExpedition);
                Show(_weaponShortcuts, !run.BoonExpedition);
                Show(_helpWeaponSwitch, !run.BoonExpedition);
                Show(_helpGodCall, run.BoonExpedition);
                Show(_boonStrip, run.BoonExpedition && (rest || fight));
                if (_bag is Button bagButton)
                    bagButton.text = run.BoonExpedition ? "本局赐福" : "装备 / 状态";
                Show(_dashState, run.Expedition == null);
                _phase = run.Phase;
                _claimed = run.Claimed;
            }
            _currentRun = run;
            if (run.BoonExpedition)
            {
                if (reset || _boonRevision != run.Boons.Revision)
                {
                    _boonRevision = run.Boons.Revision;
                    for (int i = 0; i < _boonSlots.Length; i++)
                    {
                        var slot = (NightBoonSlot)i;
                        _boonSlots[i].text = run.Boons[slot] is { } boon
                            ? $"{NightBoonCatalog.SlotName(slot)}  {NightBoonCatalog.GodName(boon.God)}"
                            : $"{NightBoonCatalog.SlotName(slot)}  —";
                    }
                }
                SetMessage(_godGauge, run.Boons[NightBoonSlot.Call].HasValue
                    ? $"T · 神力 {run.GodGauge}/100" : "神明援助 · 待获得");
            }
            RefreshBossMeters(run);
            if (run.Expedition is { } expedition)
                _roundTitle.text = expedition.Stage is NightExpeditionStage.FinalGate or NightExpeditionStage.FinalBoss ? "最终战" : $"第 {expedition.Day} 天";
            else
                _roundTitle.text = $"第 {run.Round} 轮" + (rest ? " · 休整" : "");
            if (run.Phase == NightPhase.Title)
                return;

            bool levelChanged = reset || _levelValue != run.Level;
            bool experienceChanged = reset || _experienceValue != run.Experience;
            if (levelChanged)
            {
                _levelValue = run.Level;
                _level.text = run.Level.ToString();
            }
            if (experienceChanged || levelChanged)
            {
                _experienceValue = run.Experience;
                _experience.text = run.Experience.ToString("N0");
                int nextCost = run.Expedition?.ExperienceToNextLevel(run.Level) ?? 0;
                Show(_levelReady, nextCost > 0 && run.Experience >= nextCost);
            }
            bool knight = run.Role == NightRole.Knight;
            if (reset)
            {
                _playerName.text = run.RosterEnabled ? NightRoster.Name(run.Role) : "巡灯人";
                _skillName.text = run.RosterEnabled ? NightRoster.SkillName(run.Role) : "回灯步";
                _artName.text = run.RosterEnabled ? NightRoster.ArtName(run.Role) : "断街";
                Show(_lastStandStatus, knight);
            }
            if (reset || _offhand != run.Offhand)
            {
                _offhand = run.Offhand;
                Show(_offhandStatus, run.RosterEnabled && _offhand == NightOffhand.Buckler);
                _offhandStatus.text = "小圆盾 · Q 弹反";
            }
            if (knight && (reset || _lastStandUsed != run.LastStandUsed))
            {
                _lastStandUsed = run.LastStandUsed;
                _lastStandStatus.text = _lastStandUsed ? "护命已用" : "护命就绪";
            }
            bool resourceCapsChanged = _shownAttributes != run.Attributes || _shownLevel != run.Level;
            if (resourceCapsChanged || _maxHp != run.Stats.Hp)
            {
                _shownAttributes = run.Attributes;
                _shownLevel = run.Level;
                ResizeResourceTracks(run);
            }
            if (reset || _hp != p.Hp || _maxHp != run.Stats.Hp)
            {
                _hp = p.Hp;
                _maxHp = run.Stats.Hp;
                Fill(_health, (float)_hp / _maxHp);
            }
            if (run.RosterEnabled)
            {
                if (reset || resourceCapsChanged || _lastStamina != p.Stamina)
                {
                    _lastStamina = p.Stamina;
                    Fill(_stamina, (float)p.Stamina / run.Attributes.MaxStamina);
                }
                if (reset || resourceCapsChanged || _lastFp != p.Fp)
                {
                    _lastFp = p.Fp;
                    Fill(_fp, (float)p.Fp / run.Attributes.MaxFp);
                }
                _staminaTrack.EnableInClassList("insufficient", p.StaminaWarning > 0);
                _fpTrack.EnableInClassList("insufficient", p.FpWarning > 0);
            }
            if (reset || _round != run.Round)
            {
                _round = run.Round;
                for (int i = 0; i < _pips.Length; i++)
                {
                    Show(_pips[i], run.Expedition == null || i < 3);
                    _pips[i].EnableInClassList("done", i < _round - 1);
                    _pips[i].EnableInClassList("now", i == _round - 1);
                }
            }
            if (reset || _medicineValue != p.Medicine || _medicineCapacity != run.MedicineCapacity)
            {
                _medicineValue = p.Medicine;
                _medicineCapacity = run.MedicineCapacity;
                _medicine.text = run.Expedition == null ? $"药瓶 ×{_medicineValue}" : $"药瓶 {_medicineValue}/{_medicineCapacity}";
            }
            if (run.Expedition == null)
                Fill(_dash, 1 - (float)p.DashCooldown / run.Stats.Dash);
            _skill.SetProgress(1 - (float)p.SkillCooldown / (knight ? _trial.Settings.GrappleCooldown : _trial.Settings.SkillCooldown));
            if (run.RosterEnabled && run.Role == NightRole.Hunter)
                _artName.text = run.RoleEffects.TrapWindowUntil > run.Frame
                    ? $"猎阵 · {run.RoleEffects.TrapsLeft}/4" : "猎阵";
            _art.SetProgress(p.ActionKind == NightActionKind.BlastCharge
                ? (float)p.ActionFrame / _trial.Settings.BlastFullCharge : (float)p.Energy / NightRun.MaxEnergy);
            for (int i = 0; i < _sparks.Length; i++)
                _sparks[i].EnableInClassList("lit", i < p.Fire);

            SetMessage(_banner, _trial.Feedback.BannerText);
            SetMessage(_toast, _trial.Feedback.ToastText);
            var near = _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen &&
                (rest || fight) ? run.Nearby : null;
            if (reset || resourceCapsChanged || _nearItem != near || (experienceChanged && near?.Kind == NightLootKind.Shrine))
            {
                _nearItem = near;
                Show(_nearby, near != null);
                if (near != null)
                    DescribeNearby(near);
            }
            UpdateWeapons(run, reset);
        }

        private void UpdateWeapons(NightRun run, bool reset)
        {
            var weapon = run.Slots[run.Held];
            if (reset || _heldWeapon != weapon)
            {
                _heldWeapon = weapon;
                SetTier(_heldTier, weapon.Tier);
                _heldTier.style.backgroundImage = _assets.WeaponIcon(weapon.Kind);
                _heldName.text = run.BoonExpedition ? weapon.Name : weapon.Name + " · " + NightEquipment.TierName(weapon.Tier);
            }
            for (int i = 0; i < _slots.Length; i++)
            {
                if (reset || _lastSlots[i] != run.Slots[i])
                {
                    _lastSlots[i] = run.Slots[i];
                    var slot = _slots[i];
                    var equipped = _lastSlots[i];
                    SetTier(slot, equipped?.Tier);
                    slot.EnableInClassList("empty-slot", equipped == null);
                    slot.style.backgroundImage = equipped == null
                        ? new StyleBackground(StyleKeyword.None) : new StyleBackground(_assets.WeaponIcon(equipped.Kind));
                }
                if (reset || _held != run.Held)
                    _slots[i].EnableInClassList("active", run.Held == i);
            }
            _held = run.Held;
        }

        private void DescribeNearby(NightLoot item)
        {
            _nearbyLabel.text = item.Kind switch
            {
                NightLootKind.Boon => $"{NightBoonCatalog.GodName(item.BoonReward.God)}的赐福",
                NightLootKind.Beacon => item.ShrineUsed ? "已点亮的信标" : "阵营信标",
                NightLootKind.RestFlame => "归灯所火盆",
                NightLootKind.Orb => NightEquipment.TierName(item.Tier) + "色奖励球",
                NightLootKind.Weapon => NightEquipment.TierName(item.Tier) + "色" + item.Weapon.Name,
                NightLootKind.Medicine => "恢复药品",
                NightLootKind.Shrine => "巡灯台",
                NightLootKind.Supply => "补给石龛",
                NightLootKind.TreasureChest => "废墟宝箱",
                NightLootKind.StoneChest => "遗弃矿道",
                NightLootKind.Merchant => "归灯所商人",
                NightLootKind.GaolSeal => "缚灯牢",
                NightLootKind.SmithingStone => "锻造石【1】",
                NightLootKind.Anvil => "锻造台",
                NightLootKind.LostExperience => "散落经验",
                _ => _trial.State.Expedition != null ? "暮潮之门" : "迎战门"
            };
            string details = item.Kind switch
            {
                NightLootKind.Weapon => $"基础伤害 ×{NightEquipment.TierPower(item.Tier):F2}\n" +
                    (_trial.RosterEnabled ? $"角色补正 ×{_trial.State.Attributes.WeaponPower(item.Weapon.Kind):F2}\n" : "") +
                    NightEquipment.DescribeAffixes(item.Weapon),
                NightLootKind.Boon => "在此选择一项赐福",
                NightLootKind.Beacon => item.ShrineUsed ? "附近阵营已揭示" : "揭示附近据点的神明阵营",
                NightLootKind.RestFlame => item.ShrineUsed ? "已完成补给" : "回复生命、精力、魔力与药瓶",
                NightLootKind.Medicine => "使用后恢复 35% 最大生命",
                NightLootKind.LostExperience => $"可回收 {item.ExperienceAmount:N0}",
                NightLootKind.Supply => "增加本局药瓶上限，同时补一瓶",
                NightLootKind.SmithingStone => "在锻造台强化灰色武器",
                NightLootKind.Anvil => $"锻造石【1】×{_trial.State.SmithingStones} · 可强化灰色武器",
                NightLootKind.Merchant => "可用经验购买一枚锻造石【1】",
                NightLootKind.StoneChest => "可取得锻造石【1】",
                NightLootKind.TreasureChest => $"内有{NightEquipment.TierName(item.Tier)}色武器{(item.ContainsGaolKey ? "与石钥匙" : "")}",
                NightLootKind.GaolSeal => _trial.State.HasGaolKey ? "消耗石钥匙，挑战狱卒" : "在废墟宝箱中寻找石钥匙",
                NightLootKind.Shrine => _trial.State.Level < NightExpedition.MaxLevel
                    ? $"升级花费 {_trial.State.Expedition.ExperienceToNextLevel(_trial.State.Level):N0} · 持有 {_trial.State.Experience:N0}" : "已达最高等级",
                _ => ""
            };
            SetMessage(_nearbyDetail, details.TrimEnd());
            _nearbyAction.text = item.Kind switch
            {
                NightLootKind.Boon => "F  选择赐福",
                NightLootKind.Beacon => "F  点亮信标",
                NightLootKind.RestFlame => "F  休整",
                NightLootKind.Orb => "F  查看奖励",
                NightLootKind.Gate => "F  迎战",
                NightLootKind.Shrine => "F  整备 / 升级",
                NightLootKind.Merchant => "F  查看货物",
                NightLootKind.GaolSeal => "F  调查封印",
                NightLootKind.Supply => "F  取用补给",
                NightLootKind.TreasureChest or NightLootKind.StoneChest => "F  打开宝箱",
                NightLootKind.Anvil => "F  选择武器",
                NightLootKind.LostExperience => "F  回收",
                _ => "F  拾取"
            };
        }

        private void RefreshBossMeters(NightRun run)
        {
            bool fight = run.Phase == NightPhase.Fight;
            bool dualBoss = fight && run.BoonExpedition &&
                run.Expedition.Stage == NightExpeditionStage.NightBoss && run.Enemies.Count == 2;
            var current = run.Enemy;
            bool showSingle = fight && current is { Hp: > 0 } && (run.Expedition == null || !current.IsMinion);
            Show(_boss, dualBoss || showSingle);

            var primary = dualBoss ? run.Enemies[0] : showSingle ? current : null;
            _primaryBoss.Refresh(run, primary);
            _secondaryBoss.Refresh(run, dualBoss ? run.Enemies[1] : null);
        }

        private sealed class BossMeter
        {
            private readonly VisualElement _root, _health, _poise;
            private readonly Label _name, _status;

            internal BossMeter(VisualElement root, NightTrialPresentation assets)
            {
                _root = root;
                _health = root.Q("boss-fill");
                _health.style.backgroundImage = assets.BossHealth;
                _poise = root.Q("poise-fill");
                _name = root.Q<Label>("boss-name");
                _status = root.Q<Label>("boss-status");
            }

            internal void Refresh(NightRun run, NightEnemy enemy)
            {
                Show(_root, enemy != null);
                if (enemy == null)
                    return;

                Fill(_health, (float)enemy.Hp / enemy.HpLimit);
                Fill(_poise, enemy.Hp > 0 ? (float)enemy.Poise / enemy.PoiseLimit : 0);
                SetMessage(_name, enemy.Name);
                var effects = run.RoleEffects;
                SetMessage(_status, enemy.Hp <= 0 ? "已击败"
                    : effects.EnemyRootUntil > run.Frame && (run.Expedition == null || effects.RootTarget == enemy) ? "困缚"
                    : effects.MarkUntil > run.Frame && (run.Expedition == null || effects.MarkTarget == enemy) ? "破绽 · 易伤"
                    : enemy.Bracing ? "震地蓄势 · 正面防御"
                    : enemy.GuardsFront ? $"{enemy.Poise} 韧性 · 正面防御"
                    : enemy.Weakened > 0 ? $"{enemy.Poise} 韧性 · 攻击下降"
                    : enemy.Mode == NightEnemyMode.Broken ? "破韧" : $"{enemy.Poise} 韧性");
            }
        }

        private static void Fill(VisualElement element, float amount)
        {
            float scale = Mathf.Clamp01(amount);
            if (element.style.scale.keyword != StyleKeyword.Undefined || element.style.scale.value.value.x != scale)
                element.style.scale = new Scale(new Vector2(scale, 1));
        }

        private void ResizeResourceTracks(NightRun run)
        {
            // 资源各有自己的显示尺度。底槽随上限变化，填充另按当前值相对上限绘制。
            _healthTrack.style.width = Length.Percent(Mathf.Clamp(87f + (run.Stats.Hp - 84) * .27f, 65f, 100f));
            _fpTrack.style.width = Length.Percent(Mathf.Clamp(58f + (run.Attributes.MaxFp - 55) * .52f, 42f, 85f));
            _staminaTrack.style.width = Length.Percent(Mathf.Clamp(75f + (run.Attributes.MaxStamina - 54), 60f, 88f));
        }

        private sealed class AbilityOrb
        {
            private const int Segments = 48;
            private readonly VisualElement _view;
            private readonly uint _color;
            private readonly NightCanvas _canvas = new();
            private float _progress = -1;

            internal AbilityOrb(VisualElement view, uint color)
            {
                _view = view;
                _color = color;
                view.generateVisualContent += Draw;
            }

            internal void SetProgress(float value)
            {
                float progress = Mathf.Clamp01(value);
                if (progress == _progress)
                    return;
                _progress = progress;
                _view.MarkDirtyRepaint();
            }

            private void Draw(MeshGenerationContext context)
            {
                var center = _view.contentRect.center;
                float radius = Mathf.Min(center.x, center.y) - 5f;
                if (radius <= 4)
                    return;

                _canvas.Begin(context, 1, Vector2.zero);
                _canvas.Ellipse(center.x, center.y, radius + 3, radius + 3, 0x17151bdc);
                _canvas.Ellipse(center.x, center.y, radius, radius, 0x211d25ef, NightCanvas.WithAlpha(_color, .44), 1);
                _canvas.Glow(center.x - radius * .26, center.y - radius * .32, radius * .76,
                    NightCanvas.WithAlpha(_color, .20 + Mathf.Max(0, _progress) * .26));
                _canvas.Ellipse(center.x, center.y, radius - 7, radius - 7, 0, NightCanvas.WithAlpha(_color, .24), 1);
                if (_progress >= 1)
                    _canvas.Ellipse(center.x, center.y, radius - 2, radius - 2, 0, _color, 3);
                else if (_progress > 0)
                    DrawProgress(center, radius);
                _canvas.End();
            }

            private void DrawProgress(Vector2 center, float radius)
            {
                int steps = Mathf.CeilToInt(Segments * _progress);
                Span<Vector2> points = stackalloc Vector2[(Segments + 1) * 2];
                for (int i = 0; i <= steps; i++)
                {
                    float angle = -Mathf.PI * .5f + 2 * Mathf.PI * _progress * i / steps;
                    var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    points[i] = center + direction * radius;
                    points[2 * steps + 1 - i] = center + direction * (radius - 4);
                }
                _canvas.Polygon(_color, points[..(2 * (steps + 1))]);
            }
        }

        internal static void SetTier(VisualElement element, NightTier? tier)
        {
            for (int i = 0; i < TierClasses.Length; i++)
                element.EnableInClassList(TierClasses[i], (int?)tier == i);
        }

        internal static void Show(VisualElement element, bool show) => element.EnableInClassList("hidden", !show);

        private static void SetMessage(Label label, string value)
        {
            if (label.text != value)
                label.text = value;
            Show(label, !string.IsNullOrEmpty(value));
        }
    }
}
