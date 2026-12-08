using System;
using NightTrial;
using NightTrial.World3D;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class NightTrial3DArenaTests
{
    private const uint Seed = 1634;

    private NightTrialSystem _trial;
    private NightTerrainController _terrain;
    private NightTerrainConfig _config;
    private TerrainData _data;
    private GameObject _terrainObject;
    private NightRun Run => _trial.State;


    [Test]
    public void BoonExpeditionDiscoversFactionsClaimsAtTheSiteAndCarriesBuildAcrossBothNights()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginBoonExpedition(Seed);
        var expedition = Run.Expedition;
        var today = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(expedition.Camps, camp => camp.Day == 1));
        Assert.That(today, Has.Length.EqualTo(9));
        Assert.That(System.Linq.Enumerable.Count(today, camp => camp.GodRevealed), Is.InRange(1, 8));

        var beacon = System.Linq.Enumerable.First(Run.Loot, loot => loot.Kind == NightLootKind.Beacon);
        var scout = System.Linq.Enumerable.First(today, camp => !camp.GodRevealed);
        SetExpeditionPosition(beacon.Position);
        _trial.Interact();
        Assert.That(beacon.ShrineUsed, Is.True);
        if (!scout.GodRevealed)
        {
            SetExpeditionPosition(scout.Position);
            _trial.Step();
            Assert.That(scout.GodRevealed, Is.True);
        }

        SetExpeditionPosition(scout.Position);
        _trial.Step();
        foreach (var enemy in scout.Enemies)
            enemy.Hp = 0;
        _trial.Step();
        Assert.That(scout.Cleared, Is.True);
        Assert.That(Run.Experience, Is.Zero);
        Assert.That(Run.Level, Is.EqualTo(1));
        SetExpeditionPosition(scout.Position);
        _trial.Interact();
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Boon));
        var choices = _trial.Menu.BoonChoices;
        Assert.That(choices, Has.Length.EqualTo(3));
        _trial.MenuAction(NightMenuAction.Back);
        _trial.Interact();
        Assert.That(_trial.Menu.BoonChoices, Is.SameAs(choices));
        _trial.MenuAction(NightMenuAction.Option, 0);
        Assert.That(Run.Boons[choices[0].Slot]?.God, Is.EqualTo(scout.God));
        _trial.Interact();
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.None));

        AdvanceToNight(expedition);
        Assert.That(expedition.DaySecondsElapsed, Is.EqualTo(840));
        Run.Enemy.Hp = 0;
        _trial.Step();
        Assert.That(expedition.Day, Is.EqualTo(2));
        Assert.That(Run.Boons[choices[0].Slot]?.God, Is.EqualTo(scout.God));
        AdvanceToNight(expedition);
        Assert.That(Run.Enemies, Has.Count.EqualTo(2));
        Run.Enemies[0].Hp = 0;
        _trial.Step();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.NightBoss));
        Run.Enemies[1].Hp = 0;
        _trial.Step();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalGate));
        Assert.That(System.Linq.Enumerable.Any(Run.Loot, loot => loot.Kind == NightLootKind.Merchant), Is.False);
        SetExpeditionPosition(expedition.Gate);
        _trial.Interact();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalBoss));
        Run.Enemy.Hp = 0;
        _trial.Step();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Won));

        _trial.BeginBoonExpedition(Seed);
        Assert.That(Run.Boons.Revision, Is.Zero);
    }

    [Test]
    public void GodCallUsesItsOwnGaugeAndConsumesAFullGaugeForTheStrongerHit()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginBoonExpedition(Seed);
        var camp = System.Linq.Enumerable.First(Run.Expedition.Camps);
        var enemy = camp.Enemies[0];
        SetExpeditionPosition(enemy.Position + new NightPoint(48, 0));
        _trial.Step();
        Run.GodGauge = NightRun.MaxGodGauge;
        Run.Player.Energy = 47;
        int initialHp = enemy.Hp;
        _trial.PushAction(NightInputAction.GodCall);
        _trial.Step();
        Assert.That(enemy.Hp, Is.EqualTo(initialHp), "A Call must be obtained before it can be used.");

        Run.Boons.Take(new NightBoon(NightBoonGod.Tide, NightBoonSlot.Call, 1));
        _trial.PushAction(NightInputAction.GodCall);
        _trial.Step();
        Assert.That(enemy.Hp, Is.Zero);
        Assert.That(Run.GodGauge, Is.Zero);
        Assert.That(Run.Player.Energy, Is.EqualTo(47));
    }

    [Test]
    public void BoonRewardRequiresEachPlayerToVisitAndCanOnlyBeClaimedOncePerPlayer()
    {
        var loadouts = new[] { new NightBoonLoadout(), new NightBoonLoadout(), new NightBoonLoadout() };
        var position = new NightPoint(175, 83);
        var reward = new NightBoonReward(NightBoonGod.Ember, position, 2, Seed);
        Assert.That(reward.Open(1, default, loadouts[1]), Is.Empty);
        Assert.That(reward.TryClaim(0, position, 0, loadouts[0]), Is.True);
        Assert.That(reward.TryClaim(0, position, 1, loadouts[0]), Is.False);
        Assert.That(reward.TryClaim(1, default, 0, loadouts[1]), Is.False);
        Assert.That(reward.TryClaim(1, position, 1, loadouts[1]), Is.True);
        Assert.That(reward.TryClaim(2, position, 2, loadouts[2]), Is.True);
        Assert.That(loadouts[0].Revision, Is.EqualTo(1));
        Assert.That(loadouts[1].Revision, Is.EqualTo(1));
        Assert.That(loadouts[2].Revision, Is.EqualTo(1));
    }

    [Test]
    public void ReopeningBoonRewardUsesCurrentDuoPrerequisites()
    {
        var loadout = new NightBoonLoadout();
        var reward = new NightBoonReward(NightBoonGod.Thunder, default, 3, Seed);
        loadout.Take(new NightBoon(NightBoonGod.Thunder, NightBoonSlot.Attack, 1));
        var initial = reward.Open(0, default, loadout);
        Assert.That(initial[2].Duo, Is.Zero);

        loadout.Take(new NightBoon(NightBoonGod.Wind, NightBoonSlot.Dash, 1));
        var eligible = reward.Open(0, default, loadout);
        Assert.That(eligible[0].Slot, Is.EqualTo(initial[0].Slot));
        Assert.That(eligible[2].Duo, Is.EqualTo(1));

        loadout.Take(new NightBoon(NightBoonGod.Frost, NightBoonSlot.Attack, 1));
        Assert.That(reward.TryClaim(0, default, 2, loadout), Is.False);
        Assert.That(reward.Open(0, default, loadout)[2].Duo, Is.Zero);
        Assert.That(reward.TryClaim(0, default, 2, loadout), Is.True);
        Assert.That(loadout.HasDuo(1), Is.False);
    }

    [Test]
    public void SameSlotReplacesAndDuoRequiresBothPrerequisitesOnOneLoadout()
    {
        var first = new NightBoonLoadout();
        var second = new NightBoonLoadout();
        first.Take(new NightBoon(NightBoonGod.Thunder, NightBoonSlot.Attack, 1));
        second.Take(new NightBoon(NightBoonGod.Wind, NightBoonSlot.Dash, 1));
        Assert.That(first.EligibleDuo(NightBoonGod.Thunder), Is.Zero);
        Assert.That(second.EligibleDuo(NightBoonGod.Wind), Is.Zero);

        first.Take(new NightBoon(NightBoonGod.Wind, NightBoonSlot.Dash, 2));
        Assert.That(first.EligibleDuo(NightBoonGod.Thunder), Is.EqualTo(1));
        Assert.That(first.HasDuo(1), Is.False);
        var reward = new NightBoonReward(NightBoonGod.Thunder, default, 3, Seed);
        Assert.That(reward.Open(0, default, first)[2].Duo, Is.EqualTo(1));
        Assert.That(reward.TryClaim(0, default, 2, first), Is.True);
        Assert.That(first.HasDuo(1), Is.True);
        first.Take(new NightBoon(NightBoonGod.Frost, NightBoonSlot.Attack, 3));
        Assert.That(first[NightBoonSlot.Attack]?.God, Is.EqualTo(NightBoonGod.Frost));
        Assert.That(first[NightBoonSlot.Dash]?.God, Is.EqualTo(NightBoonGod.Wind));
    }

    [Test]
    public void ExpeditionClearsAVillageLevelsAtItsShrineAndReachesTheFinalBoss()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        var expedition = Run.Expedition;
        Assert.That(System.Linq.Enumerable.Count(expedition.Camps, camp => !camp.IsGaol), Is.EqualTo(18));
        Assert.That(Run.Level, Is.EqualTo(1));
        Assert.That(Run.Enemy, Is.Null);

        var village = System.Linq.Enumerable.First(expedition.Camps);
        Approach(village.Position);
        Assert.That(Run.Enemies.Count, Is.EqualTo(3));
        foreach (var enemy in Run.Enemies)
            Assert.That(enemy.IsMinion, Is.True);
        DefeatGatekeeper();
        Assert.That(village.Cleared, Is.True);
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
        Assert.That(Run.BestDamage, Is.GreaterThan(0));
        int firstCost = expedition.ExperienceToNextLevel(1);
        int firstXp = Run.Experience;
        Assert.That(firstXp, Is.GreaterThanOrEqualTo(firstCost));
        Approach(village.Position);
        _trial.Interact();
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.LevelUp));
        Assert.That(Run.Experience, Is.EqualTo(firstXp));
        _trial.MenuAction(NightMenuAction.ConfirmLevel);
        Assert.That(Run.Level, Is.EqualTo(2));
        Assert.That(Run.Experience, Is.EqualTo(firstXp - firstCost));
        _trial.MenuAction(NightMenuAction.Back);
        var keptWeapon = Run.HeldWeapon;

        AdvanceToNight(expedition);
        Assert.That(expedition.Day, Is.EqualTo(1));
        int firstBossHp = Run.Enemy.HpLimit;
        DuelExpeditionBoss();
        Assert.That(expedition.Day, Is.EqualTo(2));
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Daylight));
        Assert.That(Run.Level, Is.EqualTo(2));
        Assert.That(Run.HeldWeapon, Is.SameAs(keptWeapon));
        Assert.That(village.Cleared, Is.True);
        UpgradeAtMostRecentShrine();

        var dayTwoVillage = System.Linq.Enumerable.First(expedition.Camps, camp => camp.Day == 2 && camp.IsVillage);
        SetExpeditionPosition(dayTwoVillage.Position);
        _trial.Step();
        DefeatGatekeeper();
        Assert.That(dayTwoVillage.Cleared, Is.True);
        UpgradeAtMostRecentShrine();

        AdvanceToNight(expedition);
        Assert.That(Run.Enemy.HpLimit, Is.GreaterThan(firstBossHp));
        int secondBossHp = Run.Enemy.HpLimit;
        DuelExpeditionBoss();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalGate));
        Assert.That(System.Linq.Enumerable.Any(Run.Loot, item => item.Kind is
            NightLootKind.TreasureChest or NightLootKind.StoneChest), Is.False);
        Assert.That(NightPoint.Distance(Run.Player.Position, expedition.ShelterCenter), Is.LessThan(80));
        Assert.That(System.Linq.Enumerable.Any(Run.Loot, item => item.Kind == NightLootKind.Orb), Is.True);
        _trial.NextRound();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalGate));
        var merchant = System.Linq.Enumerable.Single(Run.Loot, item => item.Kind == NightLootKind.Merchant);
        SetExpeditionPosition(merchant.Position);
        _trial.Interact();
        int coins = Run.Experience;
        int stones = Run.SmithingStones;
        _trial.MenuAction(NightMenuAction.BuyShelterStone);
        Assert.That(Run.Experience, Is.EqualTo(coins - 210));
        Assert.That(Run.SmithingStones, Is.EqualTo(stones + 1));
        _trial.Interact();
        _trial.MenuAction(NightMenuAction.BuyShelterStone);
        Assert.That(Run.SmithingStones, Is.EqualTo(stones + 1));
        _trial.MenuAction(NightMenuAction.Back);
        UpgradeAtMostRecentShrine();
        SetExpeditionPosition(expedition.Gate);
        _trial.Interact();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalBoss));
        Assert.That(Run.Enemy.HpLimit, Is.GreaterThan(secondBossHp));
        DuelExpeditionBoss();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Won));
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Result));

        _trial.BeginExpedition(Seed);
        Assert.That(Run.Level, Is.EqualTo(1));
        Assert.That(Run.Experience, Is.Zero);
        Assert.That(System.Linq.Enumerable.First(Run.Expedition.Camps).Cleared, Is.False);
    }

    [Test]
    public void ExpeditionLayoutUsesTheSeedAndClosingDamagesPlayersOutsideTheCircle()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        var first = Run.Expedition;
        _trial.BeginExpedition(Seed);
        Assert.That(Run.Expedition.Camps[0].Position, Is.EqualTo(first.Camps[0].Position));

        _trial.BeginExpedition(Seed + 1);
        var expedition = Run.Expedition;
        Assert.That(expedition.Camps[0].Position, Is.Not.EqualTo(first.Camps[0].Position));
        Advance(270 * 60 - 1);
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Daylight));
        Advance(1);
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Closing));
        Assert.That(expedition.DaySecondsElapsed, Is.EqualTo(270));
        double initialRadius = expedition.Radius;
        SetExpeditionPosition(expedition.Center + new NightPoint(initialRadius + 40, 0));
        int hp = Run.Player.Hp;
        Advance(120);
        Assert.That(expedition.Radius, Is.LessThan(initialRadius));
        Assert.That(Run.Player.Hp, Is.LessThan(hp));
        SetExpeditionPosition(expedition.NightCenter);
        Advance(180 * 60 - 120);
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Respite));
        Assert.That(expedition.DaySecondsElapsed, Is.EqualTo(450));
        Advance(210 * 60);
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalClosing));
        Assert.That(expedition.DaySecondsElapsed, Is.EqualTo(660));
        Advance(180 * 60 - 1);
        SetExpeditionPosition(expedition.NightCenter + new NightPoint(700, 0));
        _trial.Step();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.NightBoss));
        Assert.That(expedition.DaySecondsElapsed, Is.EqualTo(840));
        Assert.That(NightPoint.Distance(Run.Enemy.Position, expedition.NightCenter), Is.LessThan(expedition.Radius));
    }

    [Test]
    public void ClearingAllDaytimeCampsDoesNotSkipTheStorm()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        var expedition = Run.Expedition;
        var supply = System.Linq.Enumerable.Single(Run.Loot, item => item.Kind == NightLootKind.Supply);
        int initialCapacity = Run.MedicineCapacity;
        SetExpeditionPosition(supply.Position);
        _trial.Interact();
        Assert.That(Run.MedicineCapacity, Is.EqualTo(initialCapacity + 1));
        _trial.Interact();
        Assert.That(Run.MedicineCapacity, Is.EqualTo(initialCapacity + 1));
        _trial.NextRound();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Daylight));

        var elite = System.Linq.Enumerable.First(expedition.Camps, camp => camp.Day == 1 && camp.IsElite);
        Assert.That(elite.Enemies[0].IsElite, Is.True);
        foreach (var target in expedition.Camps)
        {
            if (target.Day != expedition.Day)
                continue;
            SetExpeditionPosition(target.Position);
            foreach (var enemy in target.Enemies)
                typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(enemy, 0);
            _trial.Step();
        }
        Assert.That(Run.Loot, Has.Some.Property(nameof(NightLoot.Tier)).EqualTo(NightTier.Purple));
        var chest = System.Linq.Enumerable.First(Run.Loot, item => item.Kind == NightLootKind.TreasureChest);
        SetExpeditionPosition(chest.Position);
        _trial.Interact();
        Assert.That(chest.ChestOpened, Is.True);
        var weapon = System.Linq.Enumerable.Last(Run.Loot, item => item.Kind == NightLootKind.Weapon);
        int remaining = expedition.SecondsLeft;
        _trial.NextRound();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Daylight));
        Assert.That(expedition.SecondsLeft, Is.EqualTo(remaining));
        Assert.That(Run.Enemy, Is.Null);
        AdvanceToNight(expedition);
        typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(Run.Enemy, 0);
        _trial.Step();
        Assert.That(expedition.Day, Is.EqualTo(2));
        Assert.That(Run.Loot, Does.Contain(chest));
        Assert.That(Run.Loot, Does.Contain(weapon));
        Assert.That(chest.ChestOpened, Is.True);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void NightBossShockwavePressuresStationaryPlayersAndCanBeJumped(bool jump)
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        AdvanceToNight(Run.Expedition);
        var boss = Run.Enemy;
        SetExpeditionPosition(boss.Position + new NightPoint(92, 0));
        for (int frame = 0; frame < 240 && boss.Intent != NightEnemyIntent.Shockwave; frame++)
            _trial.Step();
        Assert.That(boss.Intent, Is.EqualTo(NightEnemyIntent.Shockwave));
        int hp = Run.Player.Hp;
        Advance(34);
        if (jump)
            _trial.PushAction(NightInputAction.Jump);
        Advance(11);
        if (jump)
            Assert.That(Run.Player.Hp, Is.EqualTo(hp));
        else
            Assert.That(Run.Player.Hp, Is.LessThan(hp));
    }

    private void AdvanceToNight(NightExpedition expedition)
    {
        SetExpeditionPosition(expedition.NightCenter);
        for (int i = 0; i < 15 * 60 * 60 && expedition.Stage != NightExpeditionStage.NightBoss; i++)
            _trial.Step();
        Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.NightBoss));
    }

    private void SetExpeditionPosition(NightPoint point)
    {
        _trial.SetSticks(default, default);
        typeof(NightActor).GetProperty(nameof(NightActor.Position)).SetValue(Run.Player, point);
    }

    private void UpgradeAtMostRecentShrine()
    {
        var shrine = System.Linq.Enumerable.Last(Run.Loot, loot => loot.Kind == NightLootKind.Shrine);
        SetExpeditionPosition(shrine.Position);
        int cost = Run.Expedition.ExperienceToNextLevel(Run.Level);
        _trial.Interact();
        while (cost > 0 && Run.Experience >= cost)
        {
            int level = Run.Level;
            _trial.MenuAction(NightMenuAction.ConfirmLevel);
            Assert.That(Run.Level, Is.EqualTo(level + 1));
            cost = Run.Expedition.ExperienceToNextLevel(Run.Level);
        }
        _trial.MenuAction(NightMenuAction.Back);
    }

    private void DuelExpeditionBoss()
    {
        var boss = Run.Enemy;
        int lastDamage = Run.DamageTaken;
        int damageOutside = 0;
        int hitCount = 0;
        for (int frame = 0; frame < 14400 && Run.Phase == NightPhase.Fight; frame++)
        {
            var p = Run.Player;
            double heading = NightPoint.Angle(p.Position, boss.Position);
            var aim = NightPoint.Unit(heading);
            double distance = NightPoint.Distance(p.Position, boss.Position);
            var move = distance > 74 ? aim : default;
            bool telegraph = boss.Mode == NightEnemyMode.Telegraph;
            bool sweep = boss.Intent == NightEnemyIntent.Sweep;
            if (telegraph)
            {
                if (boss.Intent == NightEnemyIntent.Shockwave)
                {
                    move = default;
                    if (boss.Frame is >= 32 and <= 36 && distance < 240 && p.FlightHeight == null)
                        _trial.PushAction(NightInputAction.Jump);
                }
                else if (!sweep)
                    move = NightPoint.Unit(heading + Math.PI / 2);
                else
                {
                    move = p.Stamina < 12 ? aim * -1 : default;
                    if (boss.Frame is >= 33 and <= 35 && p.Stamina >= 12 && distance < 175)
                        _trial.PushAction(NightInputAction.Parry);
                }
            }
            else if (p.ActionKind == NightActionKind.None)
            {
                if (p.Hp <= 74 && p.Medicine > 0 && boss.Mode is NightEnemyMode.Recover or NightEnemyMode.Broken && boss.Frame < 20)
                    _trial.PushAction(NightInputAction.Drink);
                else if (distance < 112 && p.Stamina >= 36 && boss.Mode is NightEnemyMode.Recover or NightEnemyMode.Broken && boss.Frame < 23)
                    _trial.PushAction(NightInputAction.Heavy);
                else if (distance < 107 && p.Stamina >= 28 &&
                    boss.Mode is NightEnemyMode.Recover or NightEnemyMode.Broken or NightEnemyMode.Stagger)
                    _trial.PushAction(NightInputAction.Light);
            }
            var expedition = Run.Expedition;
            if (expedition.Stage == NightExpeditionStage.NightBoss &&
                NightPoint.Distance(expedition.Center, p.Position) > expedition.Radius - 65)
                move = NightPoint.Unit(NightPoint.Angle(p.Position, expedition.Center));
            _trial.SetSticks(move, aim);
            _trial.Step();
            if (Run.DamageTaken > lastDamage)
            {
                hitCount++;
                if (NightPoint.Distance(p.Position, Run.Expedition.Center) > Run.Expedition.Radius)
                    damageOutside += Run.DamageTaken - lastDamage;
                lastDamage = Run.DamageTaken;
            }
        }
        Assert.That(boss.Hp, Is.Zero,
            $"Boss {boss.Name}, player {Run.Player.Hp}, level {Run.Level}, hits {hitCount}, outside damage {damageOutside}.");
        Assert.That(Run.Player.Hp, Is.GreaterThan(0));
    }

    [Test]
    public void LeavingACampKeepsEnemyHealthAndDoesNotGrantDuplicateExperience()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        var village = Run.Expedition.Camps[0];
        SetExpeditionPosition(village.Position);
        _trial.Step();
        var dead = Run.Enemies[0];
        var wounded = Run.Enemies[1];
        var hp = typeof(NightActor).GetProperty(nameof(NightActor.Hp));
        hp.SetValue(dead, 0);
        hp.SetValue(wounded, 10);
        var home = wounded.Position;
        var chasePosition = home + new NightPoint(120, 0);
        typeof(NightActor).GetProperty(nameof(NightActor.Position)).SetValue(wounded, chasePosition);
        _trial.Step();
        int experience = Run.Experience;

        SetExpeditionPosition(Run.Expedition.Center + new NightPoint(2800, 2600));
        _trial.Step();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
        SetExpeditionPosition(village.Position);
        _trial.Step();
        Assert.That(Run.Enemies[0], Is.SameAs(dead));
        Assert.That(Run.Enemies[0].Hp, Is.Zero);
        Assert.That(Run.Enemies[1], Is.SameAs(wounded));
        Assert.That(Run.Enemies[1].Hp, Is.EqualTo(10));
        Assert.That(NightPoint.Distance(wounded.Position, chasePosition), Is.LessThan(15));
        Assert.That(NightPoint.Distance(wounded.Position, home), Is.GreaterThan(100));
        Assert.That(Run.Experience, Is.EqualTo(experience));
    }

    [Test]
    public void ExpeditionSmokeCanHitAnEnemyBeforeCrossingTheCampAlertRadius()
    {
        StartTrial((_, _) => 4f, role: NightRole.SmokeMage);
        _trial.BeginExpedition(Seed);
        var target = Run.Expedition.Camps[0].Enemies[0];
        var position = default(NightPoint);
        bool located = false;
        for (int i = 0; i < 16 && !located; i++)
        {
            position = target.Position + NightPoint.Unit(i * Math.PI / 8) * 240;
            var candidate = position;
            located = System.Linq.Enumerable.All(Run.Expedition.Camps,
                camp => camp.Day != 1 || NightPoint.Distance(camp.Position, candidate) > 190);
        }
        Assert.That(located, Is.True);
        SetExpeditionPosition(position);
        _trial.Step();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
        Assert.That(Run.FieldEnemies, Does.Contain(target));

        _trial.SetSticks(default, NightPoint.Unit(NightPoint.Angle(position, target.Position)));
        _trial.PushAction(NightInputAction.Light);
        for (int i = 0; i < 130 && target.Hp == target.HpLimit; i++)
            _trial.Step();

        Assert.That(target.Hp, Is.LessThan(target.HpLimit));
        _trial.Step();
        Assert.That(Run.Enemies, Does.Contain(target));
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Fight));
    }


    [Test]
    public void DaytimeDeathKeepsTheRunDropsTheBalanceAndReclaimsItOnce()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        var expedition = Run.Expedition;
        var starter = Run.HeldWeapon;
        var camp = expedition.Camps[0];
        SetExpeditionPosition(camp.Position);
        _trial.Step();
        var hp = typeof(NightActor).GetProperty(nameof(NightActor.Hp));
        foreach (var enemy in Run.Enemies)
            hp.SetValue(enemy, 0);
        _trial.Step();
        _trial.Interact();
        _trial.MenuAction(NightMenuAction.ConfirmLevel);
        _trial.MenuAction(NightMenuAction.Back);
        Assert.That(Run.Level, Is.EqualTo(2));
        int unspent = Run.Experience;
        var deathPoint = camp.Position + new NightPoint(85, 0);
        SetExpeditionPosition(deathPoint);
        hp.SetValue(Run.Player, 0);
        _trial.Step();

        Assert.That(Run.Expedition, Is.SameAs(expedition));
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
        Assert.That(Run.Level, Is.EqualTo(1));
        Assert.That(Run.Experience, Is.Zero);
        Assert.That(Run.HeldWeapon, Is.SameAs(starter));
        Assert.That(camp.Cleared, Is.True);
        Assert.That(Run.Player.Hp, Is.GreaterThan(0));
        Assert.That(NightPoint.Distance(Run.Player.Position, camp.Position), Is.LessThan(1));
        var recovery = System.Linq.Enumerable.Single(Run.Loot, item => item.Kind == NightLootKind.LostExperience);
        Assert.That(recovery.ExperienceAmount, Is.EqualTo(unspent + expedition.ExperienceToNextLevel(1)));
        SetExpeditionPosition(recovery.Position);
        _trial.Interact();
        Assert.That(Run.Experience, Is.EqualTo(recovery.ExperienceAmount));
        Assert.That(System.Linq.Enumerable.Contains(Run.Loot, recovery), Is.False);
    }

    [Test]
    public void NightDefeatRevivesOnceAndThenShowsTheResult()
    {
        StartTrial((_, _) => 4f, role: NightRole.Knight);
        _trial.BeginExpedition(Seed);
        AdvanceToNight(Run.Expedition);
        var boss = Run.Enemy;
        var hp = typeof(NightActor).GetProperty(nameof(NightActor.Hp));
        hp.SetValue(boss, boss.HpLimit - 5);

        hp.SetValue(Run.Player, 0);
        _trial.Step();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Fight));
        Assert.That(Run.Enemy, Is.SameAs(boss));
        Assert.That(boss.Hp, Is.EqualTo(boss.HpLimit - 5));
        Assert.That(Run.Player.Hp, Is.GreaterThan(0));
        Assert.That(Run.Deaths, Is.EqualTo(1));

        hp.SetValue(Run.Player, 0);
        _trial.Step();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Lost));
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Result));
        Assert.That(Run.Deaths, Is.EqualTo(2));
    }

    [TearDown]
    public void TearDown()
    {
        if (_trial != null)
            GameArchitecture.Interface.Deinit();
        Object.DestroyImmediate(_terrainObject);
        Object.DestroyImmediate(_data);
        Object.DestroyImmediate(_config);
    }

    [Test]
    public void ThePlayerAndBulletsCanGoPastTheFormerArenaBoundary()
    {
        NightTerrainArenaSpace arena = StartTrial((_, _) => 4f);

        _trial.SetSticks(new NightPoint(-1, 0), default);
        Advance(360);

        Assert.That(Run.Player.Position.X, Is.LessThan(-1400));
        Assert.That(arena.IsBulletInside(Run.Player.Position), Is.True);
        Assert.That(arena.IsBulletInside(new NightPoint(-5500, 0)), Is.False);
    }

    [TestCase(0f, true)]
    [TestCase(8f, false)]
    public void AHorizontalProjectileCrossesALowDitchButHitsAHighRidge(float middleHeight, bool clear)
    {
        var arena = StartTrial((x, _) => Mathf.Abs(x - 90f) < .3f ? middleHeight : 4f);
        var start = _terrain.WorldToLogic(new Vector3(94f, 4f, 100f));
        var end = _terrain.WorldToLogic(new Vector3(86f, 4f, 100f));
        double height = arena.GroundHeight(start) + 32.5;

        Assert.That(arena.GroundHeight(end), Is.EqualTo(arena.GroundHeight(start)).Within(.01));
        Assert.That(arena.IsProjectilePathClear(start, end, height), Is.EqualTo(clear));
    }

    [Test]
    public void BossVolleyStopsAtTheWallBetweenTheActors()
    {
        StartTrial((x, _) => Mathf.Abs(x - 90f) < .3f ? 8f : 4f);

        for (int i = 0; i < 120 && Run.Enemy.Mode != NightEnemyMode.Recover; i++)
            _trial.Step();
        Assert.That(Run.Enemy.Intent, Is.EqualTo(NightEnemyIntent.Fan));
        Assert.That(Run.Enemy.Mode, Is.EqualTo(NightEnemyMode.Recover));
        Assert.That(Run.BulletCount, Is.GreaterThan(0));

        Advance(65);
        Assert.That(Run.BulletCount, Is.Zero);
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
    }

    [TestCase(0f, true)]
    [TestCase(8f, false)]
    public void StaffSmokeCanHitAcrossADitchButCannotHitThroughARidge(float middleHeight, bool hits)
    {
        var arena = StartTrial((x, _) => Mathf.Abs(x - 90f) < .3f ? middleHeight : 4f, role: NightRole.SmokeMage);
        _trial.CycleWeapon(0);
        _trial.CycleWeapon(0);
        _trial.SetSticks(NightPoint.Unit(NightPoint.Angle(Run.Player.Position, Run.Enemy.Position)), default);
        Advance(12);
        _trial.SetSticks(default, default);
        Assert.That(_terrain.LogicToWorld(Run.Player.Position).x, Is.LessThan(90f));
        Assert.That(_terrain.LogicToWorld(Run.Enemy.Position).x, Is.GreaterThan(90f));
        _trial.PushAction(NightInputAction.Light);

        Advance(66);
        Assert.That(Run.Enemy.Hp < NightEnemy.MaxHp, Is.EqualTo(hits),
            $"Player {Run.Player.Position.X}, {Run.Player.Position.Y}, height {arena.GroundHeight(Run.Player.Position)}. " +
            $"Boss {Run.Enemy.Position.X}, {Run.Enemy.Position.Y}, height {arena.GroundHeight(Run.Enemy.Position)}.");
    }

    [Test]
    public void KnightLaunchesLatchesAndCrossesToTheCursorLanding()
    {
        var arena = StartTrial((_, _) => 4f, role: NightRole.Knight);
        var from = Run.Player.Position;
        var direction = new NightPoint(-1, 0);
        var cursor = from + direction * 720;
        Assert.That(arena.TryGrappleGround(from, direction, 180, 750, out var target, 720), Is.True);
        Assert.That(NightPoint.Distance(cursor, target), Is.LessThan(.01));

        _trial.SetSticks(default, default);
        _trial.SetWorldPointer(cursor, false);
        _trial.PushAction(NightInputAction.Skill);
        Advance(18);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Grapple));
        Assert.That(NightPoint.Distance(Run.Player.Position, from), Is.LessThan(.01));

        for (int i = 0; i < 15 && Run.Player.ActionKind == NightActionKind.Grapple; i++)
            _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.GrappleLatch));
        Advance(11);
        Assert.That(NightPoint.Distance(Run.Player.Position, from), Is.LessThan(.01));
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.GrappleLatch));
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.GrapplePull));
        Assert.That(NightPoint.Distance(Run.Player.Position, from), Is.LessThan(.01));
        Advance(7);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.GrapplePull));
        Assert.That(NightPoint.Distance(Run.Player.Position, from), Is.GreaterThan(15));
        Assert.That(NightPoint.Distance(Run.Player.Position, target), Is.GreaterThan(15));
        Advance(22);
        Assert.That(NightPoint.Distance(Run.Player.Position, target), Is.LessThan(.01));
        Assert.That(Run.Player.Fp, Is.EqualTo(57));
    }

    [Test]
    public void GrappleSkipsNonWalkableGroundButDoesNotAttachToAWall()
    {
        var arena = StartTrial((x, z) => Mathf.Abs(x - 90f) < .3f ? (z > 102f ? 10f : 0f) : 4f);
        var beforeGap = _terrain.WorldToLogic(new Vector3(87.5f, 4f, 96f));
        var beforeWall = _terrain.WorldToLogic(new Vector3(87.5f, 4f, 108f));
        var east = new NightPoint(1, 0);
        Assert.That(arena.TryGrappleGround(beforeGap, east, 180, 240, out _), Is.False);
        Assert.That(arena.TryGrappleGround(beforeGap, east, 180, 500, out var afterGap), Is.True);
        Assert.That(_terrain.LogicToWorld(afterGap).x, Is.GreaterThan(91.4f));
        Assert.That(arena.TryGrappleGround(beforeWall, east, 180, 500, out _), Is.False);
    }

    [Test]
    public void APlayerCanClimbADrawnRampAndHitTheBoss()
    {
        StartTrial((x, _) => 4f + Mathf.Clamp(x - 88f, 0f, 20f) * .4f);
        float startHeight = _terrain.LogicToWorld(Run.Player.Position).y;

        for (int i = 0; i < 150 && Run.Enemy.Hp == NightEnemy.MaxHp; i++)
        {
            double distance = NightPoint.Distance(Run.Player.Position, Run.Enemy.Position);
            double angle = NightPoint.Angle(Run.Player.Position, Run.Enemy.Position);
            _trial.SetSticks(distance > 90 ? NightPoint.Unit(angle) : default, default);
            if (distance <= 120)
                _trial.PushAction(NightInputAction.Light);
            _trial.Step();
        }

        Assert.That(_terrain.LogicToWorld(Run.Player.Position).y, Is.GreaterThan(startHeight + .5f));
        Assert.That(Run.Enemy.Hp, Is.LessThan(NightEnemy.MaxHp));
    }

    [Test]
    public void APerfectDodgePowersAHeavyThatClearsOnlyTheNearBullets()
    {
        StartTrial((_, _) => 4f);
        Advance(128);
        _trial.SetSticks(new NightPoint(1, 0), default);
        _trial.PushAction(NightInputAction.Dash);
        Advance(7);
        Assert.That(Run.Player.Fire, Is.EqualTo(1));
        Assert.That(Run.BulletCount, Is.EqualTo(4));

        _trial.SetSticks(default, default);
        Advance(17);
        for (int i = 0; i < 120 && !NextFanIsWindingUp(); i++)
        {
            var player = Run.Player.Position;
            var enemy = Run.Enemy.Position;
            double distance = NightPoint.Distance(player, enemy);
            double heading = NightPoint.Angle(player, enemy);
            double direction = distance < 173 ? -1 : distance > 181 ? 1 : 0;
            _trial.SetSticks(NightPoint.Unit(heading) * direction, default);
            _trial.Step();
        }
        Assert.That(NextFanIsWindingUp(), Is.True);

        _trial.SetSticks(default, default);
        _trial.PushAction(NightInputAction.Heavy);
        Advance(14);
        int beforeSweep = Run.BulletCount;
        Assert.That(beforeSweep, Is.EqualTo(9));
        Advance(8);

        Assert.That(Run.Player.Fire, Is.Zero);
        Assert.That(Run.BulletCount, Is.InRange(4, beforeSweep - 1));
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
    }

    private bool NextFanIsWindingUp() =>
        Run.Enemy is { Mode: NightEnemyMode.Telegraph, Intent: NightEnemyIntent.Fan, Frame: 22 };

    [Test]
    public void LootStaysOnTheSummitAndTheWalkableGateAdvancesTheRound()
    {
        var arena = StartTrial((_, z) => z <= 102f ? 12f : 0f,
            new Vector2(120f, 98f), new Vector3(125f, 0f, 103f));
        DefeatGatekeeper();

        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
        Assert.That(Run.Loot.Count, Is.EqualTo(3));
        foreach (var loot in Run.Loot)
        {
            Assert.That(_terrain.IsLogicWalkable(loot.Position, NightHeightGrid.DefaultFootprintRadius), Is.True);
            Assert.That(_terrain.LogicToWorld(loot.Position).y, Is.EqualTo(12f).Within(.15f));
            Assert.That(NightPoint.Distance(loot.Position, Run.Enemy.Position), Is.LessThan(125));
        }
        Assert.That(_terrain.IsLogicWalkable(arena.GatePosition, NightHeightGrid.DefaultFootprintRadius), Is.True);

        var orb = Run.Loot[0];
        Approach(orb.Position);
        _trial.Interact();
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Reward));
        _trial.MenuAction(NightMenuAction.Option, orb.Options.Count - 1);
        _trial.MenuAction(NightMenuAction.ConfirmTrait);
        Approach(arena.GatePosition);
        _trial.Interact();

        Assert.That(Run.Round, Is.EqualTo(2));
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Fight));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void WorldPointerUsesGroundAimUnlessTheLivingEnemyIsHovered(bool hoverEnemy)
    {
        var arena = StartTrial((_, _) => 4f);
        NightPoint target = arena.PlayerSpawn + new NightPoint(-1, -2);
        double expected = NightPoint.Angle(Run.Player.Position, hoverEnemy ? Run.Enemy.Position : target);

        _trial.SetWorldPointer(target, hoverEnemy);
        _trial.PushAction(NightInputAction.Heavy);
        _trial.Step();

        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Heavy));
        Assert.That(Run.Player.Facing, Is.EqualTo(expected).Within(1e-6));
    }

    [Test]
    public void RemovingTheOverrideRestoresClassicSpawns()
    {
        StartTrial((_, _) => 4f);

        _trial.SetArenaSpace(null);
        _trial.BeginRun(Seed);

        Assert.That(Run.Player.Position.X, Is.EqualTo(-166));
        Assert.That(Run.Enemy.Position.X, Is.EqualTo(154));
        Assert.That(Run.Enemy.Facing, Is.EqualTo(Math.PI * .9));
    }

    private NightTerrainArenaSpace StartTrial(Func<float, float, float> heightAt,
        Vector2? anchor = null, Vector3? gate = null, NightRole? role = null)
    {
        const int resolution = 129;
        _config = ScriptableObject.CreateInstance<NightTerrainConfig>();
        if (anchor.HasValue)
        {
            using var serializedConfig = new SerializedObject(_config);
            serializedConfig.FindProperty("worldOriginXZ").vector2Value = anchor.Value;
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
        }

        var size = _config.TerrainSize;
        _data = new TerrainData { heightmapResolution = resolution, size = size };
        var heights = new float[resolution, resolution];
        for (int z = 0; z < resolution; z++)
        for (int x = 0; x < resolution; x++)
            heights[z, x] = heightAt(x * size.x / (resolution - 1), z * size.z / (resolution - 1)) / size.y;
        _data.SetHeights(0, 0, heights);

        _terrainObject = Terrain.CreateTerrainGameObject(_data);
        _terrain = _terrainObject.AddComponent<NightTerrainController>();
        using var serializedTerrain = new SerializedObject(_terrain);
        serializedTerrain.FindProperty("terrain").objectReferenceValue = _terrainObject.GetComponent<Terrain>();
        serializedTerrain.FindProperty("terrainCollider").objectReferenceValue = _terrainObject.GetComponent<TerrainCollider>();
        serializedTerrain.FindProperty("config").objectReferenceValue = _config;
        serializedTerrain.ApplyModifiedPropertiesWithoutUndo();
        _terrain.RefreshNavigationGrid();

        var arena = new NightTerrainArenaSpace(_terrain, gate);
        var settings = AssetDatabase.LoadAssetAtPath<NightTrialSettings>("Assets/NightTrial/NightTrialSettings.asset");
        _trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        _trial.SetArenaSpace(arena);
        _trial.Initialize(settings, enableRoster: role.HasValue);
        if (role.HasValue)
            _trial.SelectRole(role.Value);
        _trial.BeginRun(Seed);
        return arena;
    }

    private void Advance(int frames)
    {
        for (int frame = 0; frame < frames; frame++)
            _trial.Step();
    }

    private void Approach(NightPoint target)
    {
        for (int i = 0; i < 450 && NightPoint.Distance(Run.Player.Position, target) > 16; i++)
        {
            _trial.SetSticks(NightPoint.Unit(NightPoint.Angle(Run.Player.Position, target)), default);
            _trial.Step();
        }
        Assert.That(NightPoint.Distance(Run.Player.Position, target), Is.LessThanOrEqualTo(16));
        _trial.SetSticks(default, default);
    }

    private void DefeatGatekeeper()
    {
        for (int i = 0; i < 1700 && Run.Phase == NightPhase.Fight; i++)
        {
            var player = Run.Player;
            var enemy = Run.Enemy;
            double distance = NightPoint.Distance(player.Position, enemy.Position);
            double heading = NightPoint.Angle(player.Position, enemy.Position);
            _trial.SetSticks(distance > 87 ? NightPoint.Unit(heading) : default, default);
            if (enemy.Mode == NightEnemyMode.Telegraph && enemy.Intent == NightEnemyIntent.Sweep &&
                enemy.Frame == 35 && player.DashCooldown == 0)
                _trial.PushAction(NightInputAction.Dash);
            if (player.Hp <= 65 && player.Medicine > 0 && enemy.Mode == NightEnemyMode.Recover)
                _trial.PushAction(NightInputAction.Drink);
            if (enemy.Mode is NightEnemyMode.Recover or NightEnemyMode.Broken or NightEnemyMode.Stagger && distance < 140)
                _trial.PushAction(NightInputAction.Heavy);
            else if (distance < 115)
                _trial.PushAction(NightInputAction.Light);
            _trial.Step();
        }
    }
}
