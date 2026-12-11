using System;
using System.Security.Cryptography;
using QFramework;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    public enum NightMenuKind { None, Reward, Trait, Pick, Bag, Discard, Result, Pause, Settings, EndRun, Smithing, LevelUp, Shop, Boon }
    public enum NightMenuAction
    {
        Back, Option, Target, ToggleEquip, ConfirmWeapon, ConfirmTrait, BagSlot, Equip, Move, Discard,
        ConfirmDiscard, Continue, Replay, Home, ToggleBuckler, BagEquipment, BagStatus,
        OpenSettings, OpenEndRun, ConfirmEndRun, ToggleSound, SmithingSlot, ConfirmSmithing, ConfirmLevel, BuyShelterStone
    }

    public sealed partial class NightTrialSystem : AbstractSystem
    {
        private INightArenaSpace _arenaSpace = DefaultNightArenaSpace.Instance;
        private NightLoot _gate;
        private NightTrialModel _model;
        private NightCombat _combat;
        private NightCombatBalance _balance;
        private readonly NightInputBuffer _input = new();
        private NightMenu _menu;
        private NightRole _role;
        private Predicate<NightRole> _roleFilter;
        private bool _referenceWeaponsPreview;
        internal bool RosterEnabled { get; private set; }
        internal bool ExpeditionByDefault => _expeditionByDefault;

        public NightRun State => _model.State;
        public NightMenuKind MenuKind => _menu?.Kind ?? NightMenuKind.None;
        public bool HelpOpen { get; private set; }

        internal NightMenu Menu => _menu;
        internal NightTrialSettings Settings { get; private set; }
        internal NightFeedback Feedback { get; private set; }
        internal int MenuRevision { get; private set; }
        internal int InputRevision { get; private set; }
        internal bool InPlay => State.Phase is NightPhase.Fight or NightPhase.Rest;

        protected override void OnInit()
        {
            _model = this.GetModel<NightTrialModel>();
            Feedback = new NightFeedback(sound => this.SendEvent(new NightSoundEvent(sound)));
        }

        protected override void OnDeinit()
        {
            _combat = null;
            _menu = null;
            _input.Clear();
            SetArenaSpace(null);
        }

        public void Initialize(NightTrialSettings settings, bool enableRoster = false) =>
            Initialize(settings, enableRoster, roleFilter: null);

        internal void Initialize(NightTrialSettings settings, bool enableRoster, Predicate<NightRole> roleFilter,
            bool referenceWeaponsPreview = false)
        {
            Settings = settings != null ? settings : throw new ArgumentNullException(nameof(settings));
            _balance = NightCombatBalance.Load();
            RosterEnabled = enableRoster;
            _roleFilter = roleFilter;
            _referenceWeaponsPreview = referenceWeaponsPreview;
            _role = NightRole.Hunter;
            ReturnToTitle();
        }

        internal bool IsRoleAvailable(NightRole role) =>
            RosterEnabled && (uint)role < NightRoster.Count && (_roleFilter?.Invoke(role) ?? true);

        public bool SelectRole(NightRole role)
        {
            if (!IsRoleAvailable(role) || State.Phase != NightPhase.Title || HelpOpen || _role == role)
                return false;

            _role = role;
            SetRun(0, NightPhase.Title);
            return true;
        }

        public void SetArenaSpace(INightArenaSpace arenaSpace)
        {
            _arenaSpace = arenaSpace ?? DefaultNightArenaSpace.Instance;
            _gate = null;
            if (_combat != null)
                _combat.ArenaSpace = _arenaSpace;
            if (arenaSpace == null && _input.UseWorldPointer)
                LeavePointer();
        }

        public void BeginRun(uint seed)
        {
            SetRun(seed, NightPhase.Fight);
            HelpOpen = false;
            EnterRound(1);
        }

        internal void BeginRun()
        {
            uint value = NewSeed();
            if (_expeditionByDefault)
                BeginBoonExpedition(value);
            else
                BeginRun(value);
        }

        private static uint NewSeed()
        {
            using var random = RandomNumberGenerator.Create();
            var seed = new byte[sizeof(uint)];
            random.GetBytes(seed);
            return BitConverter.ToUInt32(seed, 0);
        }

        private void ReturnToTitle()
        {
            SetRun(0, NightPhase.Title);
            HelpOpen = false;
            CloseMenu();
        }

        private void SetRun(uint seed, NightPhase phase, bool trialKit = true)
        {
            var attributes = _balance.roles[(int)(RosterEnabled ? _role : NightRole.Knight)];
            _model.State = new NightRun(seed, phase, Settings, _role, RosterEnabled, attributes, trialKit)
            {
                ReferenceWeaponsPreview = _referenceWeaponsPreview
            };
            _combat = new NightCombat(State, Settings, _input, Feedback, _arenaSpace);
            Feedback.ClearRun();
        }

        private void EnterRound(int round)
        {
            var run = State;
            run.Phase = NightPhase.Fight;
            run.Round = round;
            run.Drops.Clear();
            run.Claimed = false;
            run.Nearby = null;
            run.Bullets.Clear();
            run.SmokeShots.Clear();
            run.RoleEffects.Clear();
            run.Stop = run.EnemyStop = 0;
            Feedback.ClearRound();
            _combat.PrepareRound();
            Feedback.Banner($"第 {round} 轮", 50);
            CloseMenu();
            ClearInput();
        }

        public void Step()
        {
            if (!InPlay || HelpOpen)
                return;
            if (_menu != null)
            {
                if (State.Expedition?.Exploring == true && _menu.Kind is NightMenuKind.Boon or NightMenuKind.Reward or NightMenuKind.Trait or
                    NightMenuKind.Pick or NightMenuKind.Bag or NightMenuKind.Discard or NightMenuKind.Smithing or NightMenuKind.LevelUp)
                {
                    AdvanceExpedition();
                    if (State.Phase == NightPhase.Fight || State.Player.Hp <= 0)
                    {
                        CloseMenu();
                        if (State.Player.Hp <= 0)
                            ResolveExpeditionFight();
                    }
                }
                return;
            }

            var run = State;
            bool expedition = run.Expedition != null;
            if (expedition)
            {
                AdvanceExpedition();
                if (run.Phase == NightPhase.Fight)
                    SelectExpeditionTarget();
            }
            bool battle = run.Phase == NightPhase.Fight;
            run.Frame++;
            bool frozen = run.Stop > 0;
            bool enemyFrozen = run.EnemyStop > 0;
            if (frozen)
                run.Stop--;
            if (enemyFrozen)
                run.EnemyStop--;

            Feedback.Step();
            _combat.StepPlayer(frozen);
            if (battle)
            {
                bool stopEnemy = enemyFrozen || run.EnemyStop > 0;
                if (expedition)
                {
                    foreach (var enemy in run.EncounterEnemies)
                        _combat.StepEnemy(enemy, stopEnemy);
                }
                else
                    _combat.StepEnemy(stopEnemy);
            }
            run.Nearby = FindNearby();
            if (battle || expedition)
                _combat.StepBullets(frozen);
            if (!frozen && run.Player.Hp > 0)
            {
                _combat.StepSmokeShots();
                if (battle || run.RosterEnabled)
                    _combat.StepRoleEffects();
            }
            if (expedition)
                ResolveExpeditionFight();
            else if (battle && (run.Enemy.Hp <= 0 || run.Player.Hp <= 0))
                FinishFight();
            if (!frozen)
                _input.Step();
        }

        public void PushAction(NightInputAction action)
        {
            if (InPlay && _menu == null && !HelpOpen)
                _input.Push(action);
        }

        public void SetArtHeld(bool held) => _input.ArtHeld = held && InPlay && _menu == null && !HelpOpen;

        internal bool CanToggleBuckler => RosterEnabled && InPlay && !HelpOpen &&
            (MenuKind is NightMenuKind.None or NightMenuKind.Bag) && State.Player.ActionKind == NightActionKind.None &&
            State.Player.FlightHeight == null;

        public void ToggleBuckler()
        {
            if (!CanToggleBuckler)
                return;

            var run = State;
            run.Offhand = run.Offhand == NightOffhand.None ? NightOffhand.Buckler : NightOffhand.None;
            Feedback.Toast(run.Offhand == NightOffhand.Buckler ? "已装备小圆盾" : "已卸下小圆盾");
            if (MenuKind == NightMenuKind.Bag)
                FocusMenu(NightMenuAction.ToggleBuckler);
        }

        public void SetSticks(NightPoint move, NightPoint aim)
        {
            _input.StickMove = move;
            _input.StickAim = aim;
        }

        internal void SetKeyboard(NightPoint move) => _input.KeyboardMove = move;

        internal void SetPointer(NightPoint stagePoint)
        {
            _input.PointerOnStage = stagePoint;
            _input.Pointer = Unproject(stagePoint);
            _input.PointerActive = true;
            _input.UseWorldPointer = false;
            _input.WorldPointerHoveringEnemy = false;
        }

        public void SetWorldPointer(NightPoint logicalPosition, bool hoveringEnemy)
        {
            _input.Pointer = logicalPosition;
            _input.PointerActive = true;
            _input.UseWorldPointer = true;
            _input.WorldPointerHoveringEnemy = hoveringEnemy;
        }

        internal void LeavePointer()
        {
            _input.PointerActive = _input.UseWorldPointer = _input.WorldPointerHoveringEnemy = false;
        }

        internal void SetPointerLight(bool pressed)
        {
            if (pressed)
                PushAction(NightInputAction.Light);
            _input.PointerLight = pressed && InPlay && _menu == null && !HelpOpen;
        }

        internal void SetReferenceLightInput(bool held, bool released)
        {
            if (!State.UsesReferenceWeapons || !InPlay || _menu != null || HelpOpen)
                return;
            _input.SetReferenceLightInput(held, released);
        }

        internal void ClearInput()
        {
            _input.Clear();
            InputRevision++;
        }

        private void FinishFight()
        {
            var run = State;
            run.Bullets.Clear();
            run.SmokeShots.Clear();
            run.RoleEffects.Clear();
            _combat.PlacePlayerOnGround();
            run.Player.Action = default;
            run.Player.Moving = false;
            run.Stop = run.EnemyStop = run.Player.Fire = 0;
            ClearInput();
            if (run.Player.Hp <= 0)
            {
                run.Phase = NightPhase.Lost;
                Feedback.Banner("");
                OpenMenu(new NightMenu(NightMenuKind.Result));
                return;
            }

            var enemy = run.Enemy;
            Feedback.Burst(enemy.Position, 30, 0xe9b277ff, 23, 1.2);
            Feedback.Ring(enemy.Position, 125, 0xe9b179ff, 4, 24);
            if (run.Round == NightRun.RoundCount)
            {
                run.Phase = NightPhase.Won;
                Feedback.Banner("");
                OpenMenu(new NightMenu(NightMenuKind.Result));
            }
            else
            {
                run.Phase = NightPhase.Rest;
                run.RefillResources();
                MakeDrops(run, enemy.Position);
                Feedback.Banner("掌闸人已倒下", 47);
            }
            Feedback.Play(NightSound.Reward);
        }

        private void MakeDrops(NightRun run, NightPoint where)
        {
            var tier = (NightTier)run.Round;
            bool classic = _arenaSpace == DefaultNightArenaSpace.Instance;
            var center = classic ? DefaultNightArenaSpace.ClampRoundRewardCenter(where) : _arenaSpace.ClampDropPosition(where);

            // 原版的奖励球也占用一个生成序号。
            run.NextId++;
            var options = NightEquipment.RollRewards(run, Settings, tier);
            run.Drops.Add(new NightLoot(NightLootKind.Orb, center, tier, options: options));
            var floorDrops = NightEquipment.FloorDrops(run.Round);
            for (int i = 0; i < floorDrops.Length; i++)
            {
                var offset = i == 0 ? new NightPoint(-85, 66) : new NightPoint(86, 64);
                var weapon = NightEquipment.RollWeapon(run, Settings, floorDrops[i]);
                var position = classic ? center + offset : PlaceReachableDrop(center, offset);
                run.Drops.Add(new NightLoot(NightLootKind.Weapon, position, weapon.Tier, weapon));
            }
            if (run.Round == 2)
            {
                var offset = new NightPoint(62, -72);
                run.Drops.Add(new NightLoot(NightLootKind.Medicine, classic ? center + offset : PlaceReachableDrop(center, offset)));
            }
        }

        private NightPoint PlaceReachableDrop(NightPoint from, NightPoint offset)
        {
            var target = _arenaSpace.ClampDropPosition(from + offset);
            return _arenaSpace.ResolveMove(from, target - from);
        }

        private NightLoot FindNearby()
        {
            const int pickupReach = 76;
            if (FindLostExperience() is { } recovered)
                return recovered;
            bool atRest = State.Phase == NightPhase.Rest;
            if (!atRest && (State.Phase != NightPhase.Fight || State.Expedition?.Exploring != true))
                return null;
            var player = State.Player.Position;
            NightLoot closest = null;
            double closestDistance = pickupReach;
            foreach (var item in State.Loot)
            {
                if (item.BoonReward is { } reward && !reward.IsAvailable(LocalBoonPlayer))
                    continue;
                if (item.ChestOpened || !atRest && item.Kind is not (NightLootKind.TreasureChest or
                    NightLootKind.StoneChest or NightLootKind.SmithingStone or NightLootKind.Supply or NightLootKind.Medicine or
                    NightLootKind.Weapon))
                    continue;
                double distance = NightPoint.Distance(item.Position, player);
                if (distance <= pickupReach && (closest == null || distance < closestDistance))
                {
                    if (State.Expedition != null &&
                        NightPoint.Distance(_arenaSpace.ResolveMove(player, item.Position - player), item.Position) > 3)
                        continue;
                    closest = item;
                    closestDistance = distance;
                }
            }
            var expedition = State.Expedition;
            if (expedition?.Stage == NightExpeditionStage.FinalGate || (expedition == null && State.Claimed))
            {
                var gatePosition = expedition?.Gate ?? _arenaSpace.GatePosition;
                double gateDistance = NightPoint.Distance(gatePosition, player);
                bool atExpeditionGate = expedition != null && gateDistance <= 36;
                if (gateDistance <= pickupReach && (atExpeditionGate || closest == null || gateDistance < closestDistance))
                {
                    if (_gate == null || _gate.Position.X != gatePosition.X || _gate.Position.Y != gatePosition.Y)
                        _gate = new NightLoot(NightLootKind.Gate, gatePosition);
                    return _gate;
                }
            }
            return closest;
        }

        public void Interact()
        {
            if (!InPlay || _menu != null || HelpOpen)
                return;

            if (FindLostExperience() is { } recovered)
            {
                State.Drops.Remove(recovered);
                State.Nearby = null;
                AwardExperience(recovered.ExperienceAmount);
                Feedback.Play(NightSound.Pickup);
                return;
            }
            var item = FindNearby();
            if (item == null)
            {
                if (State.Phase != NightPhase.Rest)
                    return;
                Feedback.Toast(State.Expedition != null ? "靠近灯台、奖励或出征门，再交互"
                    : State.Claimed ? "可用界面上的「迎战」进入下一轮" : "靠近奖励球或掉落物，再交互");
                return;
            }

            switch (item.Kind)
            {
                case NightLootKind.Boon:
                    OpenBoonReward(item);
                    break;
                case NightLootKind.Beacon:
                    RevealBeacon(item);
                    break;
                case NightLootKind.RestFlame:
                    RestAtFlame(item);
                    break;
                case NightLootKind.Orb:
                    OpenMenu(new NightMenu(NightMenuKind.Reward) { Source = item });
                    break;
                case NightLootKind.Weapon:
                    if (State.Phase == NightPhase.Fight && WeaponCount == NightRun.SlotCount)
                        Feedback.Toast("装备栏已满 · 脱战后可替换");
                    else
                        ChooseWeapon(item, item.Weapon);
                    break;
                case NightLootKind.Medicine:
                    if (State.Player.Medicine < State.MedicineCapacity)
                    {
                        State.Player.Medicine++;
                        State.Drops.Remove(item);
                        Feedback.Play(NightSound.Pickup);
                        Feedback.Toast("药品 +1");
                    }
                    else
                        Feedback.Toast("药品已满");
                    break;
                case NightLootKind.Gate:
                    NextRound();
                    break;
                case NightLootKind.Shrine:
                    UseShrine(item);
                    break;
                case NightLootKind.Supply:
                    UseSupply(item);
                    break;
                case NightLootKind.TreasureChest:
                case NightLootKind.StoneChest:
                    OpenTreasureChest(item);
                    break;
                case NightLootKind.SmithingStone:
                    if (!State.Drops.Remove(item))
                        break;
                    State.SmithingStones++;
                    State.Nearby = FindNearby();
                    Feedback.Toast("锻造石【1】 +1");
                    Feedback.Play(NightSound.Pickup);
                    break;
                case NightLootKind.GaolSeal:
                    UnsealGaol(item);
                    break;
                case NightLootKind.Merchant:
                    OpenMenu(new NightMenu(NightMenuKind.Shop) { Source = item }, NightMenuAction.BuyShelterStone);
                    break;
                case NightLootKind.Anvil:
                    OpenMenu(new NightMenu(NightMenuKind.Smithing) { Source = item, Slot = State.Held },
                        NightMenuAction.Back);
                    break;
            }
        }

        public void NextRound()
        {
            if (State.Phase != NightPhase.Rest || _menu != null)
                return;
            if (State.Expedition is { } expedition)
            {
                if (expedition.Stage == NightExpeditionStage.FinalGate &&
                    NightPoint.Distance(State.Player.Position, expedition.Gate) <= 76)
                    StartExpeditionBoss(final: true);
            }
            else if (State.Claimed)
                EnterRound(State.Round + 1);
        }

        public void CycleWeapon(int group)
        {
            if (State.BoonExpedition)
                return;
            if ((uint)group > 1 || !InPlay || _menu != null || HelpOpen || State.Player.ActionKind != NightActionKind.None)
                return;

            var run = State;
            int firstSlot = group * NightRun.GroupSize;
            Span<int> choices = stackalloc int[NightRun.GroupSize];
            int count = 0, heldIndex = -1, rememberedIndex = 0;
            for (int slot = firstSlot; slot < firstSlot + NightRun.GroupSize; slot++)
            {
                if (run.Weapons[slot] == null)
                    continue;
                if (slot == run.Held)
                    heldIndex = count;
                if (slot == run.RememberedSlots[group])
                    rememberedIndex = count;
                choices[count++] = slot;
            }

            string side = group == 0 ? "左" : "右";
            if (count == 0)
            {
                Feedback.Toast(side + "组暂无武器", 70);
                return;
            }
            int next = choices[heldIndex < 0 ? rememberedIndex : (heldIndex + 1) % count];
            if (Equip(next))
                Feedback.Toast($"{side}组 {NightEquipment.SlotName(next)} · {NightEquipment.TierName(run.Slots[next].Tier)}色{run.Slots[next].Name}", 60);
        }

        private void RefreshEquipment()
        {
            var run = State;
            var next = NightStats.From(run.Slots, run.Held, run.Traits, Settings, run.Attributes);
            run.Player.Hp = Math.Min(next.Hp, run.Player.Hp + Math.Max(0, next.Hp - run.Stats.Hp));
            run.Stats = next;
        }

        private bool Equip(int slot)
        {
            if (!ValidSlot(slot) || State.Slots[slot] == null || State.Held == slot)
                return false;
            SetHeld(slot);
            RefreshEquipment();
            Feedback.Play(NightSound.Swap);
            return true;
        }

        private void SetHeld(int slot)
        {
            State.Held = slot;
            State.RememberedSlots[slot / NightRun.GroupSize] = slot;
        }

        private void ChooseWeapon(NightLoot source, NightWeapon weapon)
        {
            int slot = Array.IndexOf(State.Weapons, null);
            if (slot >= 0)
                StoreWeapon(source, weapon, slot, null, false);
            else
                OpenMenu(new NightMenu(NightMenuKind.Pick) { Source = source, Weapon = weapon });
        }

        private void StoreWeapon(NightLoot source, NightWeapon weapon, int slot, NightWeapon old, bool equip)
        {
            var run = State;
            if (!ValidSlot(slot) || !run.Drops.Contains(source) || run.Slots[slot] != old)
                return;

            run.Weapons[slot] = weapon;
            if (equip || run.Held == slot)
                SetHeld(slot);
            if (old != null)
                Drop(old);
            RemoveSource(source);
            RefreshEquipment();
            CloseMenu();
            Feedback.Play(NightSound.Pickup);
            string prefix = old != null ? "已替换 · " : "已收下 · ";
            Feedback.Toast(prefix + NightEquipment.SlotName(slot) + " " + NightEquipment.TierName(weapon.Tier) + "色" + weapon.Name);
        }

        private void CommitTrait(NightMenu menu)
        {
            if (!State.Drops.Contains(menu.Source) || State.BodyTraits.Contains(menu.Trait))
                return;
            State.BodyTraits.Add(menu.Trait);
            RemoveSource(menu.Source);
            RefreshEquipment();
            CloseMenu();
            Feedback.Play(NightSound.Pickup);
            Feedback.Toast("获得锻体 · " + NightEquipment.TraitName(menu.Trait));
        }

        private void RemoveSource(NightLoot source)
        {
            State.Drops.Remove(source);
            State.Nearby = null;
            if (source.Kind == NightLootKind.Orb)
                State.Claimed = true;
        }

        private void Drop(NightWeapon weapon)
        {
            var player = State.Player;
            var offset = NightPoint.Unit(player.Facing + 2.25) * 60;
            var spot = _arenaSpace == DefaultNightArenaSpace.Instance
                ? _arenaSpace.ClampDropPosition(player.Position + offset)
                : PlaceReachableDrop(player.Position, offset);
            State.Drops.Add(new NightLoot(NightLootKind.Weapon, spot, weapon.Tier, weapon));
        }

        public void MoveBagWeapon(int from, int to)
        {
            if (State.BoonExpedition)
                return;
            if (_menu?.Kind != NightMenuKind.Bag || !ValidSlot(from) || !ValidSlot(to) || State.Slots[from] == null)
                return;

            if (from != to)
                MoveSlot(from, to);
            SelectBagSlot(_menu, to);
        }

        private void SelectBagSlot(NightMenu menu, int slot)
        {
            menu.Moving = false;
            menu.Slot = slot;
            FocusMenu(NightMenuAction.BagSlot, slot);
        }

        private void MoveSlot(int from, int to)
        {
            var weapons = State.Weapons;
            (weapons[from], weapons[to]) = (weapons[to], weapons[from]);
            SetHeld(State.Held == from ? to : State.Held == to ? from : State.Held);
            RefreshEquipment();
            Feedback.Play(NightSound.Swap);
        }

        private void Discard(int slot)
        {
            var weapon = State.Weapons[slot];
            State.Weapons[slot] = null;
            if (State.Held == slot)
            {
                int groupStart = slot / NightRun.GroupSize * NightRun.GroupSize;
                int target = Array.FindIndex(State.Weapons, groupStart, NightRun.GroupSize, candidate => candidate != null);
                SetHeld(target >= 0 ? target : Array.FindIndex(State.Weapons, candidate => candidate != null));
            }
            Drop(weapon);
            RefreshEquipment();
            Feedback.Toast(weapon.Name + "已放到地上");
        }

        internal int WeaponCount
        {
            get
            {
                int count = 0;
                foreach (var weapon in State.Slots)
                    if (weapon != null)
                        count++;
                return count;
            }
        }

        public void SetHelp(bool open)
        {
            HelpOpen = open;
            ClearInput();
        }

        public void TogglePause()
        {
            if (MenuKind == NightMenuKind.Pause)
                CloseMenu();
            else if (MenuKind is NightMenuKind.Settings or NightMenuKind.EndRun)
                Back(_menu);
            else if (InPlay && _menu == null)
                OpenMenu(new NightMenu(NightMenuKind.Pause));
        }

        public void OpenBag()
        {
            if (State.Phase != NightPhase.Rest)
                return;
            if (MenuKind == NightMenuKind.Bag)
                CloseMenu();
            else if (MenuKind == NightMenuKind.None)
                OpenMenu(new NightMenu(NightMenuKind.Bag) { Slot = State.Held },
                    NightMenuAction.BagSlot, State.Held);
        }

        public void MenuAction(NightMenuAction action, int slot = -1)
        {
            var menu = _menu;
            if (menu == null)
                return;

            switch (action)
            {
                case NightMenuAction.Option when menu.Kind == NightMenuKind.Boon:
                    ClaimBoon(menu, slot);
                    break;
                case NightMenuAction.Back:
                    Back(menu);
                    break;
                case NightMenuAction.Option when menu.Kind == NightMenuKind.Reward && (uint)slot < menu.Source.Options.Count:
                    SelectReward(menu.Source, menu.Source.Options[slot]);
                    break;
                case NightMenuAction.Target when menu.Kind == NightMenuKind.Pick && ValidSlot(slot):
                    menu.Slot = slot;
                    menu.Old = State.Slots[slot];
                    FocusMenu(NightMenuAction.ConfirmWeapon);
                    break;
                case NightMenuAction.ToggleEquip when menu.Kind == NightMenuKind.Pick:
                    menu.Equip = !menu.Equip;
                    FocusMenu(NightMenuAction.ToggleEquip);
                    break;
                case NightMenuAction.ConfirmWeapon when menu.Kind == NightMenuKind.Pick:
                    StoreWeapon(menu.Source, menu.Weapon, menu.Slot, menu.Old, menu.Equip);
                    break;
                case NightMenuAction.SmithingSlot when menu.Kind == NightMenuKind.Smithing &&
                    ValidSlot(slot) && State.Slots[slot]?.Tier == NightTier.Gray:
                    menu.Slot = slot;
                    FocusMenu(NightMenuAction.ConfirmSmithing);
                    break;
                case NightMenuAction.ConfirmSmithing when menu.Kind == NightMenuKind.Smithing:
                    SmithWeapon(menu);
                    break;
                case NightMenuAction.ConfirmLevel when menu.Kind == NightMenuKind.LevelUp:
                    ConfirmLevel(menu);
                    break;
                case NightMenuAction.BuyShelterStone when menu.Kind == NightMenuKind.Shop:
                    BuyShelterStone(menu);
                    break;
                case NightMenuAction.ConfirmTrait when menu.Kind == NightMenuKind.Trait:
                    CommitTrait(menu);
                    break;
                case NightMenuAction.BagSlot when menu.Kind == NightMenuKind.Bag && ValidSlot(slot):
                    if (menu.Moving && SelectedWeapon(menu))
                        MoveBagWeapon(menu.Slot, slot);
                    else
                        SelectBagSlot(menu, slot);
                    break;
                case NightMenuAction.Equip when menu.Kind == NightMenuKind.Bag && SelectedWeapon(menu):
                    Equip(menu.Slot);
                    FocusMenu(NightMenuAction.BagSlot, menu.Slot);
                    break;
                case NightMenuAction.Move when menu.Kind == NightMenuKind.Bag && SelectedWeapon(menu):
                    menu.Moving = !menu.Moving;
                    FocusMenu(NightMenuAction.BagSlot, menu.Slot);
                    break;
                case NightMenuAction.Discard when menu.Kind == NightMenuKind.Bag && SelectedWeapon(menu) && WeaponCount > 1:
                    OpenMenu(new NightMenu(NightMenuKind.Discard) { Slot = menu.Slot });
                    break;
                case NightMenuAction.ConfirmDiscard when menu.Kind == NightMenuKind.Discard && SelectedWeapon(menu) && WeaponCount > 1:
                    Discard(menu.Slot);
                    OpenMenu(new NightMenu(NightMenuKind.Bag) { Slot = State.Held });
                    break;
                case NightMenuAction.ToggleBuckler when menu.Kind == NightMenuKind.Bag && !menu.StatusPage:
                    ToggleBuckler();
                    break;
                case NightMenuAction.BagEquipment or NightMenuAction.BagStatus when menu.Kind == NightMenuKind.Bag:
                    menu.StatusPage = action == NightMenuAction.BagStatus;
                    menu.Moving = false;
                    FocusMenu(action);
                    break;
                case NightMenuAction.Continue when menu.Kind == NightMenuKind.Pause:
                    CloseMenu();
                    break;
                case NightMenuAction.OpenSettings when menu.Kind == NightMenuKind.Pause:
                    OpenMenu(new NightMenu(NightMenuKind.Settings), NightMenuAction.ToggleSound);
                    break;
                case NightMenuAction.OpenEndRun when menu.Kind == NightMenuKind.Pause:
                    OpenMenu(new NightMenu(NightMenuKind.EndRun), NightMenuAction.Back);
                    break;
                case NightMenuAction.ConfirmEndRun when menu.Kind == NightMenuKind.EndRun:
                    ReturnToTitle();
                    break;
                case NightMenuAction.Replay when menu.Kind == NightMenuKind.Result:
                    BeginRun();
                    break;
                case NightMenuAction.Home when menu.Kind == NightMenuKind.Result:
                    ReturnToTitle();
                    break;
            }
        }

        private void SelectReward(NightLoot source, NightReward reward)
        {
            if (reward.Weapon == null)
                OpenMenu(new NightMenu(NightMenuKind.Trait) { Source = source, Trait = reward.Trait });
            else
                ChooseWeapon(source, reward.Weapon);
        }

        private void Back(NightMenu menu)
        {
            if (menu.Kind == NightMenuKind.Trait || (menu.Kind == NightMenuKind.Pick && menu.Source.Kind == NightLootKind.Orb))
                OpenMenu(new NightMenu(NightMenuKind.Reward) { Source = menu.Source });
            else if (menu.Kind == NightMenuKind.Discard)
                OpenMenu(new NightMenu(NightMenuKind.Bag) { Slot = menu.Slot });
            else if (menu.Kind == NightMenuKind.Bag && menu.Moving)
            {
                menu.Moving = false;
                FocusMenu();
            }
            else if (menu.Kind is NightMenuKind.Settings or NightMenuKind.EndRun)
                OpenMenu(new NightMenu(NightMenuKind.Pause),
                    menu.Kind == NightMenuKind.Settings ? NightMenuAction.OpenSettings : NightMenuAction.OpenEndRun);
            else if (menu.Kind != NightMenuKind.Result)
                CloseMenu();
        }

        private void OpenMenu(NightMenu menu, NightMenuAction? focus = null, int slot = -1)
        {
            var action = State.Player.ActionKind;
            if (State.Phase == NightPhase.Rest && (action == NightActionKind.Dash || Settings.Attack(action, State.HeldWeapon.Kind) != null))
                State.Player.Action = default;
            _menu = menu;
            ClearInput();
            FocusMenu(focus, slot);
        }

        private void CloseMenu()
        {
            if (_menu == null)
                return;
            ClearInput();
            _menu = null;
            MenuRevision++;
        }

        private void FocusMenu(NightMenuAction? action = null, int slot = -1)
        {
            _menu.Focus = action ?? _menu.Kind switch
            {
                NightMenuKind.Reward => NightMenuAction.Option,
                NightMenuKind.Trait => NightMenuAction.ConfirmTrait,
                NightMenuKind.Pick => _menu.Slot >= 0 ? NightMenuAction.ConfirmWeapon : NightMenuAction.Target,
                NightMenuKind.Bag => NightMenuAction.BagSlot,
                NightMenuKind.Discard => NightMenuAction.ConfirmDiscard,
                NightMenuKind.Result => State.HallCampaign ? NightMenuAction.Home : NightMenuAction.Replay,
                _ => NightMenuAction.Continue
            };
            _menu.FocusSlot = slot;
            MenuRevision++;
        }

        private bool SelectedWeapon(NightMenu menu) => ValidSlot(menu.Slot) && State.Slots[menu.Slot] != null;
        private static bool ValidSlot(int slot) => (uint)slot < NightRun.SlotCount;
    }

    internal sealed class NightMenu
    {
        internal NightMenuKind Kind { get; }
        internal NightMenuAction Focus;
        internal int FocusSlot, Slot = -1;
        internal NightLoot Source;
        internal NightBoon[] BoonChoices;
        internal NightWeapon Weapon, Old;
        internal bool Moving, Equip, StatusPage;
        internal NightTrait Trait;

        internal NightMenu(NightMenuKind kind) => Kind = kind;
    }
}
