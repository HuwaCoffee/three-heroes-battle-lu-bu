using System;
using System.Collections.Generic;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    public sealed partial class NightTrialSystem
    {
        private bool _expeditionByDefault;

        internal void SetExpeditionDefault(bool enabled) => _expeditionByDefault = enabled;

        public void BeginExpedition(uint seed) => BeginExpedition(seed, NightTarget.TideWarden);

        public void BeginBoonExpedition(uint seed) => BeginExpedition(seed, NightTarget.TideWarden, boons: true);

        internal void BeginHallExpedition(NightHallLaunch launch)
        {
            SelectRole(launch.Role);
            BeginExpedition(NewSeed(), launch.Target, launch.Relic, hallCampaign: true, boons: true);
        }

        private void BeginExpedition(uint seed, NightTarget target, NightRelic relic = default, bool hallCampaign = false, bool boons = false)
        {
            SetRun(seed, NightPhase.Rest, trialKit: false);
            var run = State;
            run.Expedition = new NightExpedition(seed, _arenaSpace, Settings, target, boons);
            if (hallCampaign)
            {
                run.HallCampaign = true;
                run.Attributes.Relic = relic;
                RefreshEquipment();
                run.RefillResources();
                run.Player.Medicine = Math.Min(run.MedicineCapacity, run.Player.Medicine + relic.Medicine);
            }
            run.Player.Position = _arenaSpace.PlayerSpawn;
            run.Player.Facing = NightPoint.Angle(run.Player.Position, _arenaSpace.EnemySpawn);
            PlaceCampEnemies(run.Expedition);
            SetDayEnemies();
            HelpOpen = false;
            CloseMenu();
            ClearInput();
            if (boons)
            {
                BeginBoonDay();
                Feedback.Banner("第一天 · 查地图，挑战神明据点", 145);
                return;
            }

            foreach (var site in run.Expedition.Shrines)
                AddShrine(site);
            AddDaySupply();
            run.Drops.AddRange(run.Expedition.Landmarks);
            if (run.Expedition.Gaol is { } gaol)
                run.Drops.Add(new NightLoot(NightLootKind.GaolSeal, gaol.Position));
            Feedback.Banner("第一天 · 探索据点，搜取装备与补给", 145);
        }

        private void AdvanceExpedition()
        {
            var run = State;
            var expedition = run.Expedition;
            if (run.Player.Hp <= 0)
                return;
            if (expedition.Exploring)
            {
                expedition.DayFrames++;
                if (++expedition.Frames >= expedition.PhaseFrames)
                {
                    if (expedition.Stage == NightExpeditionStage.FinalClosing)
                    {
                        StartExpeditionBoss(final: false);
                        return;
                    }
                    expedition.Stage++;
                    expedition.Frames = 0;
                    Feedback.Banner(expedition.Stage switch
                    {
                        NightExpeditionStage.Closing => "第一次收圈 · 向安全区撤离",
                        NightExpeditionStage.Respite => "安全区暂时稳定",
                        _ => "第二次收圈 · 前往夜战区域"
                    }, 125);
                }
            }

            if (expedition.IsOutside(run.Player.Position))
            {
                if (++expedition.Exposure >= StepsPerSecond * 2)
                {
                    expedition.Exposure = 0;
                    _combat.ApplyStormDamage(Math.Max(3, run.Stats.Hp / 14));
                }
            }
            else
                expedition.Exposure = 0;

            if (expedition.Exploring && run.Player.Hp > 0)
            {
                if (run.BoonExpedition)
                    RevealNearbyFaction();
                UpdateCampAwareness();
            }
        }

        private void PlaceCampEnemies(NightExpedition expedition)
        {
            foreach (var camp in expedition.Camps)
            {
                int count = camp.IsGaol ? 1 : camp.IsVillage || camp.IsElite ? 3 : 2;
                for (int i = 0; i < count; i++)
                {
                    double angle = i * Math.PI * 2 / count;
                    var position = PlaceReachableDrop(camp.Position, NightPoint.Unit(angle) * 77);
                    int hp = 34 + (camp.Day - 1) * 22 + camp.Rank * 5 + (i == 0 ? 9 : 0);
                    int xp = camp.Day == 1 ? 42 + camp.Rank * 16 : 86 + camp.Rank * 25;
                    bool leader = camp.IsElite && i == 0;
                    if (leader)
                    {
                        hp = Settings.ExpeditionEliteHp + (camp.Day - 1) * 32 + (camp.IsGaol ? 52 : 0);
                        xp += 55;
                    }
                    var enemy = ExpeditionEnemy(position, hp, leader ? 72 : 28,
                        leader ? .90 + .14 * (camp.Day - 1) : .45 + .13 * (camp.Day - 1), xp,
                        camp.IsGaol ? "缚灯狱卒" : leader ? "铁甲队长" : camp.IsVillage ? "荒村游卒" : "荒野游卒");
                    enemy.Camp = camp;
                    enemy.Home = position;
                    enemy.Mode = NightEnemyMode.Guard;
                    enemy.Facing = angle;
                    enemy.IsMinion = true;
                    enemy.IsElite = leader;
                    enemy.UsesFan = camp.IsElite ? i == 1 : i == 0 && camp.Rank >= 2;
                    enemy.FanProjectiles = 3;
                    enemy.ShockwavePulses = camp.IsGaol ? 2 : leader ? 1 : 0;
                    enemy.GrappleWeight = leader ? 2.6 : .35;
                    camp.Members.Add(enemy);
                }
            }
        }

        private void SetDayEnemies()
        {
            var run = State;
            run.DayEnemies.Clear();
            foreach (var camp in run.Expedition.Camps)
                if (camp.PresentOn(run.Expedition.Day) && !camp.IsSealed)
                    run.DayEnemies.AddRange(camp.Members);
        }

        private void UpdateCampAwareness()
        {
            var run = State;
            var expedition = run.Expedition;
            run.EncounterEnemies.Clear();
            foreach (var camp in expedition.Camps)
            {
                if (!camp.PresentOn(expedition.Day) || camp.Cleared || camp.IsSealed)
                    continue;

                double distance = NightPoint.Distance(camp.Position, run.Player.Position);
                if (camp.Engaged && distance > 510)
                {
                    camp.Engaged = false;
                    foreach (var enemy in camp.Members)
                    {
                        if (enemy.Hp <= 0)
                            continue;
                        enemy.Mode = NightEnemyMode.Guard;
                        enemy.Intent = NightEnemyIntent.None;
                        enemy.Velocity = default;
                        enemy.Reaction = default;
                    }
                }
                else if (!camp.Engaged && (camp.Attacked || distance <= 175))
                {
                    camp.Engaged = true;
                    for (int i = 0; i < camp.Members.Count; i++)
                    {
                        var enemy = camp.Members[i];
                        if (enemy.Hp <= 0 || enemy.Mode != NightEnemyMode.Guard)
                            continue;
                        enemy.Mode = NightEnemyMode.Intro;
                        enemy.Frame = i * 12;
                        enemy.Facing = NightPoint.Angle(enemy.Position, run.Player.Position);
                    }
                    Feedback.Banner(camp.IsElite ? $"{camp.Name} · 先观察队长的震地" : camp.Name, 60);
                }
                camp.Attacked = false;

                if (camp.Engaged)
                    run.EncounterEnemies.AddRange(camp.Members);
                else
                    ReturnCampEnemiesToPosts(camp);
            }
            UpdateFieldPhase();
        }

        private void ReturnCampEnemiesToPosts(NightCamp camp)
        {
            foreach (var enemy in camp.Members)
            {
                if (enemy.Hp <= 0)
                    continue;
                var delta = enemy.Home - enemy.Position;
                double distance = delta.Length;
                enemy.Moving = false;
                if (distance <= 1)
                    continue;
                var next = _arenaSpace.ResolveMove(enemy.Position, delta * (Math.Min(2.1, distance) / distance));
                if (NightPoint.Distance(enemy.Position, next) <= .02)
                    continue;
                enemy.Moving = true;
                enemy.Facing = NightPoint.Angle(enemy.Position, next);
                enemy.Position = next;
            }
        }

        private void UpdateFieldPhase()
        {
            var run = State;
            if (run.EncounterEnemies.Count > 0)
                run.Phase = NightPhase.Fight;
            else
            {
                run.Phase = NightPhase.Rest;
                run.Enemy = null;
            }
        }

        private NightEnemy ExpeditionEnemy(NightPoint position, int hp, int poise, double damage, int xp, string name) =>
            new()
            {
                Position = position,
                Facing = NightPoint.Angle(position, State.Player.Position),
                Hp = hp, HpLimit = hp, Poise = poise, PoiseLimit = poise,
                DamageScale = damage, ExperienceReward = xp,
                GrappleWeight = Settings.BossGrappleWeight, Name = name
            };

        private void StartExpeditionBoss(bool final)
        {
            var run = State;
            var expedition = run.Expedition;
            if (run.Player.Hp <= 0)
                return;

            if (expedition.Exploring)
                ResolveFieldCamps();
            expedition.Stage = final ? NightExpeditionStage.FinalBoss : NightExpeditionStage.NightBoss;
            var center = expedition.NightCenter;
            if (final)
            {
                run.Drops.Clear();
                ArriveAt(PlaceReachableDrop(center, new NightPoint(0, 145)), -Math.PI / 2);
            }
            run.NightRevivalUsed = false;
            var direction = NightPoint.Unit(NightPoint.Angle(run.Player.Position, center));
            var position = PlaceReachableDrop(center, direction * 103);
            if (NightPoint.Distance(position, run.Player.Position) < 92)
                position = center;
            if (NightPoint.Distance(position, run.Player.Position) < 65)
                position = PlaceReachableDrop(run.Player.Position, direction * -155);
            run.Bullets.Clear();
            run.SmokeShots.Clear();
            run.RoleEffects.Clear();
            bool first = expedition.Day == 1;
            var boss = final
                ? expedition.Target == NightTarget.IronGatekeeper
                    ? ExpeditionEnemy(position, Settings.IronGatekeeperHp, 128, 1.24, 1050, NightHallProfile.TargetName(expedition.Target))
                    : ExpeditionEnemy(position, 630, 145, 1.35, 1250, NightHallProfile.TargetName(expedition.Target))
                : first ? ExpeditionEnemy(position, Settings.FirstNightBossHp, 90, .86, 460, "守灯掌闸人")
                    : ExpeditionEnemy(position, Settings.SecondNightBossHp, 115, 1.12, 900, "巡夜掌闸人");
            boss.IsFinalBoss = final;
            boss.ShockwavePulses = first && !final ? 1 : 2;
            boss.FanProjectiles = final && expedition.Target == NightTarget.TideWarden ? 7 : first && !final ? 3 : 5;
            run.EncounterEnemies.Clear();
            run.EncounterEnemies.Add(boss);
            if (run.BoonExpedition && !first && !final)
            {
                boss.Hp = boss.HpLimit = boss.HpLimit * 4 / 5;
                var flank = PlaceReachableDrop(center, NightPoint.Unit(NightPoint.Angle(center, position)) * -200);
                var herald = ExpeditionEnemy(flank, Settings.SecondNightBossHp / 2, 75, .8, 0, "暮潮鸣卫");
                herald.FanProjectiles = 3;
                herald.Frame = -65;
                herald.IsElite = true;
                run.EncounterEnemies.Add(herald);
            }
            run.Enemy = boss;
            run.Phase = NightPhase.Fight;
            Feedback.Banner(final ? $"最终战 · {boss.Name}" : $"第 {expedition.Day} 夜 · {boss.Name}", 120);
        }

        private void SelectExpeditionTarget()
        {
            var run = State;
            if (run.Player.ActionKind != NightActionKind.None && run.Enemy is { Hp: > 0 } current &&
                run.EncounterEnemies.Contains(current))
                return;

            NightEnemy nearest = null;
            double closest = double.PositiveInfinity;
            foreach (var enemy in run.EncounterEnemies)
            {
                if (enemy.Hp <= 0)
                    continue;
                double distance = NightPoint.Distance(run.Player.Position, enemy.Position);
                if (_input.UseWorldPointer && _input.WorldPointerHoveringEnemy)
                    distance = NightPoint.Distance(_input.Pointer, enemy.Position);
                if (distance < closest)
                {
                    nearest = enemy;
                    closest = distance;
                }
            }
            run.Enemy = nearest;
        }

        private static int CountNewDefeatRewards(IReadOnlyList<NightEnemy> enemies, out bool allDead)
        {
            allDead = enemies.Count > 0;
            int xp = 0;
            foreach (var enemy in enemies)
            {
                if (enemy.Hp > 0)
                    allDead = false;
                else if (!enemy.Rewarded)
                {
                    enemy.Rewarded = true;
                    xp += enemy.ExperienceReward;
                }
            }
            return xp;
        }

        private void AwardExperience(int amount)
        {
            if (amount <= 0 || State.BoonExpedition)
                return;
            State.Experience += amount;
            Feedback.Toast($"经验 +{amount}");
        }

        private void ResolveFieldCamps()
        {
            var run = State;
            int xp = 0;
            bool cleared = false;
            foreach (var camp in run.Expedition.Camps)
            {
                if (!camp.PresentOn(run.Expedition.Day) || camp.Cleared || camp.IsSealed)
                    continue;

                xp += CountNewDefeatRewards(camp.Enemies, out bool allDead);
                if (!allDead)
                    continue;

                camp.Cleared = true;
                camp.Engaged = false;
                cleared = true;
                xp += camp.Day == 1 ? camp.Rank * 22 : 140 + camp.Rank * 55;
                MakeCampDrops(camp);
                if (run.BoonExpedition)
                {
                    Feedback.Banner($"{NightBoonCatalog.GodName(camp.God)}试炼完成 · 在据点领取赐福", 75);
                    continue;
                }
                Feedback.Banner(camp.IsElite ? $"{camp.Name}已清理 · 领取战利品" : camp.IsVillage ? "废村已清理 · 灯台可用" : "群落已清理", 65);
            }
            AwardExperience(xp);
            if (!cleared)
                return;
            run.EncounterEnemies.RemoveAll(enemy => enemy.Camp.Cleared);
            UpdateFieldPhase();
            if (run.Phase == NightPhase.Rest)
                run.Nearby = FindNearby();
            Feedback.Play(NightSound.Reward);
        }

        private void MakeCampDrops(NightCamp camp)
        {
            var run = State;
            if (run.BoonExpedition)
            {
                camp.GodRevealed = true;
                camp.BoonReward = AddBoonReward(camp.God, camp.Position, camp.IsElite ? camp.Day + 1 : camp.Day);
                return;
            }
            if (camp.IsVillage || camp.IsElite)
            {
                if (camp.IsVillage)
                    AddShrine(camp.Position);
                var tier = camp.IsElite ? (run.Expedition.Day == 1 ? NightTier.Purple : NightTier.Gold) :
                    (camp.Day == 1 ? NightTier.Blue : NightTier.Purple);
                var options = NightEquipment.RollRewards(run, Settings, tier);
                run.Drops.Add(new NightLoot(NightLootKind.Orb, PlaceReachableDrop(camp.Position, new NightPoint(69, 0)),
                    tier, options: options));
            }
            else
            {
                var tier = camp.Day == 1 ? NightTier.Gray : NightTier.Blue;
                var weapon = NightEquipment.RollWeapon(run, Settings, tier);
                run.Drops.Add(new NightLoot(NightLootKind.Weapon, camp.Position, tier, weapon));
            }
        }

        private void ResolveExpeditionFight()
        {
            var run = State;
            var expedition = run.Expedition;
            if (run.Player.Hp <= 0)
            {
                ResolveExpeditionDefeat();
                return;
            }
            if (expedition.Exploring)
            {
                ResolveFieldCamps();
                return;
            }
            int xp = CountNewDefeatRewards(run.Enemies, out bool bossDefeated);
            if (!bossDefeated)
                return;
            AwardExperience(xp);
            var where = run.Enemies[0].Position;

            run.Bullets.Clear();
            run.SmokeShots.Clear();
            run.EncounterEnemies.Clear();
            run.RoleEffects.Clear();
            run.Phase = NightPhase.Rest;
            if (expedition.Stage == NightExpeditionStage.NightBoss)
            {
                run.Player.Hp = Math.Min(run.Stats.Hp, run.Player.Hp + run.Stats.Hp / 2);
                run.Player.Medicine = Math.Min(run.MedicineCapacity, run.Player.Medicine + 1);
                run.LastStandUsed = false;
                run.RefillResources();
                expedition.Frames = expedition.DayFrames = expedition.Exposure = 0;
                if (expedition.Day == 1)
                {
                    if (run.BoonExpedition)
                        AddBoonReward(NightBoonGod.Thunder, where, 2);
                    else
                    {
                        MakeDrops(run, where);
                        AddShrine(PlaceReachableDrop(where, new NightPoint(0, -80)));
                    }
                    expedition.Day = 2;
                    expedition.Stage = NightExpeditionStage.Daylight;
                    SetDayEnemies();
                    run.Round = 2;
                    if (run.BoonExpedition)
                    {
                        expedition.Checkpoint = where;
                        BeginBoonDay();
                        Feedback.Banner("第二天 · 补齐赐福，迎战双首领", 130);
                    }
                    else
                    {
                        AddDaySupply();
                        Feedback.Banner("第二天 · 找新补给，挑战精英营", 130);
                    }
                }
                else
                {
                    EnterFinalShelter();
                }
            }
            else if (expedition.Stage == NightExpeditionStage.FinalBoss)
            {
                run.Phase = NightPhase.Won;
                RecordHallOutcome(won: true);
                Feedback.ClearRound();
                OpenMenu(new NightMenu(NightMenuKind.Result));
            }
            Feedback.Play(NightSound.Reward);
            run.Nearby = FindNearby();
        }

        private void EnterFinalShelter()
        {
            var run = State;
            var expedition = run.Expedition;
            var center = expedition.ShelterCenter;
            expedition.Stage = NightExpeditionStage.FinalGate;
            run.Drops.Clear();
            run.HasGaolKey = false;
            run.Round = 3;
            if (run.BoonExpedition)
            {
                AddBoonReward(NightBoonGod.Tide, center, 3);
                run.Drops.Add(new NightLoot(NightLootKind.RestFlame, PlaceReachableDrop(center, new NightPoint(-132, -40))));
            }
            else
            {
                MakeDrops(run, center);
                AddShrine(PlaceReachableDrop(center, new NightPoint(-132, -40)));
                run.Drops.Add(new NightLoot(NightLootKind.Anvil, PlaceReachableDrop(center, new NightPoint(130, -38))));
                run.Drops.Add(new NightLoot(NightLootKind.Merchant, PlaceReachableDrop(center, new NightPoint(0, 155))));
            }
            expedition.Checkpoint = center;
            ArriveAt(PlaceReachableDrop(center, new NightPoint(0, 78)), -Math.PI / 2);
            Feedback.Banner("归灯所 · 领取战利品，整备后迈向暮潮之门", 175);
        }

        private void ArriveAt(NightPoint position, double facing)
        {
            var player = State.Player;
            _combat.PlacePlayerOnGround();
            player.Action = default;
            player.Position = position;
            player.Facing = facing;
            player.Moving = false;
            State.Nearby = null;
            ClearInput();
        }

        private void BuyShelterStone(NightMenu menu)
        {
            var run = State;
            if (run.Expedition?.Stage != NightExpeditionStage.FinalGate || run.ShelterStoneBought ||
                run.Experience < NightExpedition.ShelterStonePrice || !ReferenceEquals(FindNearby(), menu.Source))
                return;
            run.Experience -= NightExpedition.ShelterStonePrice;
            run.SmithingStones++;
            run.ShelterStoneBought = true;
            CloseMenu();
            Feedback.Play(NightSound.Pickup);
            Feedback.Toast("购入锻造石【1】");
        }

        private void UnsealGaol(NightLoot seal)
        {
            var run = State;
            if (run.Expedition?.Gaol is not { IsSealed: true } gaol || !run.HasGaolKey)
            {
                Feedback.Toast("需要一枚石钥匙");
                return;
            }
            run.HasGaolKey = false;
            gaol.IsSealed = false;
            run.Drops.Remove(seal);
            run.DayEnemies.AddRange(gaol.Members);
            UpdateCampAwareness();
            Feedback.Banner("缚灯牢已开启 · 击败狱卒领取奖励", 100);
        }

        private void OpenTreasureChest(NightLoot chest)
        {
            if (chest.ChestOpened)
                return;
            chest.ChestOpened = true;
            var run = State;
            if (chest.ContainsGaolKey)
            {
                run.HasGaolKey = true;
                Feedback.Toast("取得石钥匙 · 可开启缚灯牢");
            }
            var position = PlaceReachableDrop(chest.Position,
                NightPoint.Unit(NightPoint.Angle(chest.Position, run.Player.Position)) * 38);
            if (chest.Kind == NightLootKind.StoneChest)
                run.Drops.Add(new NightLoot(NightLootKind.SmithingStone, position));
            else
            {
                var weapon = NightEquipment.RollWeapon(run, Settings, chest.Tier);
                run.Drops.Add(new NightLoot(NightLootKind.Weapon, position, weapon.Tier, weapon));
            }
            run.Nearby = FindNearby();
            Feedback.Play(NightSound.Pickup);
        }

        private void SmithWeapon(NightMenu menu)
        {
            var run = State;
            if (run.Phase != NightPhase.Rest || run.SmithingStones <= 0 ||
                !ValidSlot(menu.Slot) || run.Slots[menu.Slot] is not { Tier: NightTier.Gray } weapon ||
                !run.Drops.Contains(menu.Source) || NightPoint.Distance(run.Player.Position, menu.Source.Position) > 76)
                return;
            run.Weapons[menu.Slot] = weapon.WithTier(NightTier.Blue);
            run.SmithingStones--;
            RefreshEquipment();
            CloseMenu();
            Feedback.Toast($"{weapon.Name}强化至蓝色");
            Feedback.Play(NightSound.Reward);
        }

        private void AddDaySupply()
        {
            State.Drops.RemoveAll(item => item.Kind == NightLootKind.Supply);
            if (State.Expedition.SupplySite is { } site)
                State.Drops.Add(new NightLoot(NightLootKind.Supply, site));
        }

        private void UseSupply(NightLoot supply)
        {
            var run = State;
            if (!run.Drops.Remove(supply))
                return;
            run.MedicineCapacity++;
            run.Player.Medicine++;
            run.Nearby = null;
            Feedback.Toast($"药瓶上限 +1 · {run.Player.Medicine}/{run.MedicineCapacity}");
            Feedback.Play(NightSound.Reward);
        }

        private void AddShrine(NightPoint position) => State.Drops.Add(new NightLoot(NightLootKind.Shrine, position));

        private void UseShrine(NightLoot shrine)
        {
            var run = State;
            run.Expedition.Checkpoint = shrine.Position;
            bool firstUse = !shrine.ShrineUsed;
            shrine.ShrineUsed = true;
            if (firstUse)
            {
                run.RefillResources();
                run.Player.Hp = run.Stats.Hp;
                run.Player.Medicine = run.MedicineCapacity;
                Feedback.Toast("灯台已补满生命、魔力与药瓶");
                run.LastStandUsed = false;
            }
            OpenMenu(new NightMenu(NightMenuKind.LevelUp) { Source = shrine }, NightMenuAction.ConfirmLevel);
        }

        private void ConfirmLevel(NightMenu menu)
        {
            var run = State;
            if (run.Phase != NightPhase.Rest || !ReferenceEquals(FindNearby(), menu.Source))
                return;
            int cost = run.Expedition.ExperienceToNextLevel(run.Level);
            if (cost == 0)
            {
                Feedback.Toast("已达最高等级");
                return;
            }
            if (run.Experience < cost)
            {
                Feedback.Toast($"升级还需 {cost - run.Experience} 经验");
                return;
            }

            run.Experience -= cost;
            run.Level++;
            run.Attributes.ApplyLevel(_balance.roles[(int)run.Role], run.Role, run.Level);
            RefreshEquipment();
            run.Player.Fp = run.Attributes.MaxFp;
            run.Player.Stamina = run.Attributes.MaxStamina;
            OpenMenu(menu, NightMenuAction.ConfirmLevel);
            Feedback.Banner($"升至 {run.Level} 级", 65);
            Feedback.Play(NightSound.Reward);
        }
    }
}
