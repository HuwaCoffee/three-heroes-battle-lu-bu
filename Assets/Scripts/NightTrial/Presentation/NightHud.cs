using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace NightTrial
{
    internal sealed class NightHud
    {
        private static readonly string[] TierClasses = { "gray", "blue", "purple", "gold" };
        private readonly NightTrialSystem _trial;
        private readonly VisualElement _hud, _title, _pause, _boss, _nearby, _bag, _next, _heldTier;
        private readonly VisualElement _health, _dash, _skill, _art, _bossHealth, _poise;
        private readonly Label _hpText, _medicine, _roundTitle, _bossStatus, _banner, _toast, _nearbyLabel, _nearbyDetail, _heldName, _heldAffixes;
        private readonly Button _nearbyAction;
        private readonly VisualElement[] _sparks = new VisualElement[NightRun.MaxFire];
        private readonly VisualElement[] _pips = new VisualElement[NightRun.RoundCount];
        private readonly VisualElement[] _slots = new VisualElement[NightRun.SlotCount];
        private readonly NightWeapon[] _lastSlots = new NightWeapon[NightRun.SlotCount];
        private readonly VisualElement _resources, _stamina, _fp;
        private readonly Label _staminaValue, _fpValue;
        private readonly Label _playerName, _skillName, _artName, _offhandStatus, _lastStandStatus;
        private int _lastStamina, _lastFp;
        private NightRun _currentRun;
        private NightPhase _phase;
        private NightEnemyMode _enemyMode;
        private NightWeapon _heldWeapon;
        private NightLoot _nearItem;
        private int _hp, _maxHp, _poiseValue, _medicineValue, _round, _held = -1;
        private bool _claimed;
        private NightOffhand _offhand;
        private bool _lastStandUsed, _weakened;

        internal NightHud(VisualElement root, NightTrialSystem trial, NightTrialPresentation assets)
        {
            _trial = trial;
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
            _staminaValue = root.Q<Label>("stamina-value");
            _fpValue = root.Q<Label>("fp-value");
            _playerName = root.Q<Label>("player-name");
            _skillName = root.Q<Label>("skill-name");
            _artName = root.Q<Label>("art-name");
            _offhandStatus = root.Q<Label>("offhand-status");
            _lastStandStatus = root.Q<Label>("last-stand-status");
            _dash = root.Q("dash-fill");
            _skill = root.Q("skill-fill");
            _art = root.Q("art-fill");
            _bossHealth = root.Q("boss-fill");
            _poise = root.Q("poise-fill");
            _health.style.backgroundImage = assets.PlayerHealth;
            _bossHealth.style.backgroundImage = assets.BossHealth;
            _hpText = root.Q<Label>("hp-text");
            _medicine = root.Q<Label>("medicine");
            _roundTitle = root.Q<Label>("round-title");
            _bossStatus = root.Q<Label>("boss-status");
            _banner = root.Q<Label>("combat-banner");
            _toast = root.Q<Label>("toast");
            _nearbyLabel = root.Q<Label>("nearby-label");
            _nearbyDetail = root.Q<Label>("nearby-detail");
            _nearbyAction = root.Q<Button>("nearby-action");
            _heldName = root.Q<Label>("held-name");
            _heldAffixes = root.Q<Label>("held-affixes");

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
            var enemy = run.Enemy;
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
                Show(_boss, fight);
                Show(_bag, rest);
                Show(_next, rest && run.Claimed);

                _roundTitle.text = $"第 {run.Round} 轮" + (rest ? " · 休整" : "");
                _phase = run.Phase;
                _claimed = run.Claimed;
            }
            _currentRun = run;
            if (run.Phase == NightPhase.Title)
                return;

            bool knight = run.Role == NightRole.Knight;
            if (reset)
            {
                _playerName.text = run.RosterEnabled ? NightRoster.Name(run.Role) : "巡灯人";
                _skillName.text = run.RosterEnabled ? NightRoster.SkillName(run.Role) : "回灯步";
                _artName.text = run.RosterEnabled ? NightRoster.ArtName(run.Role) : "断街";
                Show(_offhandStatus, run.RosterEnabled);
                Show(_lastStandStatus, knight);
            }
            if (reset || _offhand != run.Offhand)
            {
                _offhand = run.Offhand;
                _offhandStatus.text = _offhand == NightOffhand.Buckler ? "小圆盾 · Q 弹反" : "小圆盾 · 在主菜单装备";
            }
            if (knight && (reset || _lastStandUsed != run.LastStandUsed))
            {
                _lastStandUsed = run.LastStandUsed;
                _lastStandStatus.text = _lastStandUsed ? "护命已用" : "护命就绪";
            }
            if (reset || _hp != p.Hp || _maxHp != run.Stats.Hp)
            {
                _hp = p.Hp;
                _maxHp = run.Stats.Hp;
                _hpText.text = $"{_hp} / {_maxHp}";
                Fill(_health, (float)_hp / _maxHp);
            }
            if (run.RosterEnabled)
            {
                if (reset || _lastStamina != p.Stamina)
                {
                    _lastStamina = p.Stamina;
                    Fill(_stamina, (float)p.Stamina / run.Attributes.MaxStamina);
                    _staminaValue.text = $"{p.Stamina} / {run.Attributes.MaxStamina}";
                }
                if (reset || _lastFp != p.Fp)
                {
                    _lastFp = p.Fp;
                    Fill(_fp, (float)p.Fp / run.Attributes.MaxFp);
                    _fpValue.text = $"{p.Fp} / {run.Attributes.MaxFp}";
                }
                _staminaValue.EnableInClassList("insufficient", p.StaminaWarning > 0);
                _fpValue.EnableInClassList("insufficient", p.FpWarning > 0);
            }
            if (reset || _round != run.Round)
            {
                _round = run.Round;
                for (int i = 0; i < _pips.Length; i++)
                {
                    _pips[i].EnableInClassList("done", i < _round - 1);
                    _pips[i].EnableInClassList("now", i == _round - 1);
                }
            }
            if (reset || _medicineValue != p.Medicine)
            {
                _medicineValue = p.Medicine;
                _medicine.text = $"药 ×{_medicineValue}";
            }
            if (reset || _poiseValue != enemy.Poise || _enemyMode != enemy.Mode || _weakened != (enemy.Weakened > 0))
            {
                _poiseValue = enemy.Poise;
                _enemyMode = enemy.Mode;
                _weakened = enemy.Weakened > 0;
            }
            _bossStatus.text = run.RoleEffects.EnemyRootUntil > run.Frame ? "困缚"
                : run.RoleEffects.MarkUntil > run.Frame ? "破绽 · 易伤"
                : _weakened ? $"{_poiseValue} 韧性 · 攻击下降"
                : _enemyMode == NightEnemyMode.Broken ? "破韧" : $"{_poiseValue} 韧性";
            Fill(_dash, 1 - (float)p.DashCooldown / run.Stats.Dash);
            Fill(_skill, 1 - (float)p.SkillCooldown / (knight ? _trial.Settings.GrappleCooldown : _trial.Settings.SkillCooldown));
            if (run.RosterEnabled && run.Role == NightRole.Hunter)
                _artName.text = run.RoleEffects.TrapWindowUntil > run.Frame
                    ? $"猎阵 · {run.RoleEffects.TrapsLeft}/4" : "猎阵";
            Fill(_art, p.ActionKind == NightActionKind.BlastCharge
                ? (float)p.ActionFrame / _trial.Settings.BlastFullCharge : (float)p.Energy / NightRun.MaxEnergy);
            Fill(_bossHealth, (float)enemy.Hp / NightEnemy.MaxHp);
            Fill(_poise, (float)enemy.Poise / NightEnemy.MaxPoise);
            for (int i = 0; i < _sparks.Length; i++)
                _sparks[i].EnableInClassList("lit", i < p.Fire);

            SetMessage(_banner, _trial.Feedback.BannerText);
            SetMessage(_toast, _trial.Feedback.ToastText);
            var near = rest && _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen ? run.Nearby : null;
            if (reset || _nearItem != near)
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
                _heldName.text = weapon.Name + " · " + NightEquipment.TierName(weapon.Tier);
                string description = "";
                foreach (var affix in weapon.Affixes)
                {
                    if (description.Length != 0)
                        description += " · ";
                    description += NightEquipment.AffixName(affix.Kind);
                }
                if (run.RosterEnabled)
                    description = $"{NightRoster.WeaponType(weapon.Kind)} · 补正 ×{run.Attributes.WeaponPower(weapon.Kind):F2}" +
                        (description.Length == 0 ? "" : " · " + description);
                _heldAffixes.text = description.Length > 0 ? description : "起始武器";
            }
            for (int i = 0; i < _slots.Length; i++)
            {
                if (reset || _lastSlots[i] != run.Slots[i])
                {
                    _lastSlots[i] = run.Slots[i];
                    SetTier(_slots[i], _lastSlots[i]?.Tier);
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
                NightLootKind.Orb => NightEquipment.TierName(item.Tier) + "色奖励球",
                NightLootKind.Weapon => NightEquipment.TierName(item.Tier) + "色" + item.Weapon.Name,
                NightLootKind.Medicine => "恢复药品",
                _ => "迎战门"
            };
            string details = item.Kind switch
            {
                NightLootKind.Weapon => $"基础伤害 ×{NightEquipment.TierPower(item.Tier):F2}\n" +
                    (_trial.RosterEnabled ? $"角色补正 ×{_trial.State.Attributes.WeaponPower(item.Weapon.Kind):F2}\n" : "") +
                    NightEquipment.DescribeAffixes(item.Weapon),
                NightLootKind.Medicine => "使用后恢复 35% 最大生命",
                _ => ""
            };
            SetMessage(_nearbyDetail, details.TrimEnd());
            _nearbyAction.text = item.Kind switch
            {
                NightLootKind.Orb => "F  查看奖励",
                NightLootKind.Gate => "F  迎战",
                _ => "F  拾取"
            };
        }

        private static void Fill(VisualElement element, float amount)
        {
            float scale = Mathf.Clamp01(amount);
            if (element.style.scale.keyword != StyleKeyword.Undefined || element.style.scale.value.value.x != scale)
                element.style.scale = new Scale(new Vector2(scale, 1));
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
