using System;
using System.Linq;
using NightTrial;
using NUnit.Framework;
using UnityEditor;

public sealed class NightTrialParityTests
{
    private const uint PrototypeSeed = 1634;
    private NightTrialSystem _trial;
    private NightRun Run => _trial.State;

    [SetUp]
    public void SetUp()
    {
        var config = AssetDatabase.LoadAssetAtPath<NightTrialSettings>("Assets/NightTrial/NightTrialSettings.asset");
        Assert.That(config, Is.Not.Null);
        _trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        _trial.Initialize(config);
        _trial.BeginRun(PrototypeSeed);
    }

    [TearDown]
    public void TearDown() => GameArchitecture.Interface.Deinit();

    [Test]
    public void PerfectDashAndHeavyMatchPrototypeBulletWindow()
    {
        Advance(128);
        _trial.SetSticks(new NightPoint(1, 0), default);
        _trial.PushAction(NightInputAction.Dash);
        Advance(7);

        Assert.That(Run.Player.Fire, Is.EqualTo(1));
        Assert.That(Run.Player.Energy, Is.EqualTo(10));
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
        Assert.That(Run.BulletCount, Is.EqualTo(4));

        _trial.SetSticks(default, default);
        Advance(30);
        _trial.PushAction(NightInputAction.Heavy);
        Advance(16);

        Assert.That(Run.Player.Fire, Is.EqualTo(1));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(360));

        Advance(25);

        Assert.That(Run.Player.Fire, Is.Zero);
        Assert.That(Run.BulletCount, Is.EqualTo(3));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(308));
        Assert.That(Run.Enemy.Poise, Is.EqualTo(42));
        Assert.That(Run.Enemy.Mode, Is.EqualTo(NightEnemyMode.Stagger));
        Assert.That(Run.Player.Energy, Is.EqualTo(13));
    }

    [Test]
    public void DashSlashStartsOnDashFrameEightAndKeepsRemainingGuard()
    {
        _trial.SetSticks(new NightPoint(1, 0), default);
        _trial.PushAction(NightInputAction.Dash);
        Advance(5);
        _trial.PushAction(NightInputAction.Light);
        Advance(3);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));

        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Slash));
        Assert.That(Run.Player.ActionFrame, Is.Zero);
        Assert.That(Run.Player.Position.X, Is.EqualTo(-78.96).Within(.00001));
    }

    [Test]
    public void ReturnLampStepShortensTheNextHeavyWindup()
    {
        double angle = NightPoint.Angle(Run.Player.Position, Run.Enemy.Position);
        _trial.SetSticks(NightPoint.Unit(angle), default);
        Advance(35);
        _trial.SetSticks(default, default);
        _trial.PushAction(NightInputAction.Skill);
        Advance(14);

        Assert.That(Run.Player.SkillCooldown, Is.EqualTo(467));
        Assert.That(Run.Player.Position.X, Is.EqualTo(52.5000772909).Within(.00001));
        _trial.PushAction(NightInputAction.Heavy);
        Advance(12);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(360));

        Advance(1);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(308));
        Assert.That(Run.Enemy.Poise, Is.EqualTo(62));
    }

    [Test]
    public void StreetCutConsumesFullEnergyAndOnlyDamagesTheBossOnce()
    {
        for (int i = 0; i < 4400; i++)
        {
            var p = Run.Player;
            var e = Run.Enemy;
            if (p.Energy == 100 && p.ActionKind == NightActionKind.None)
                break;

            double distance = NightPoint.Distance(p.Position, e.Position);
            bool dodge = e.Mode == NightEnemyMode.Telegraph && e.Intent == NightEnemyIntent.Sweep && e.Frame == 35 && p.DashCooldown == 0;
            double direction = dodge || distance > 95 ? 1 : distance < 80 ? -1 : 0;
            _trial.SetSticks(NightPoint.Unit(NightPoint.Angle(p.Position, e.Position)) * direction, default);
            if (dodge)
                _trial.PushAction(NightInputAction.Dash);
            _trial.Step();
        }

        Assert.That(Run.Frame, Is.EqualTo(4202));
        Assert.That(Run.Player.Energy, Is.EqualTo(100));
        Assert.That(Run.Player.Fire, Is.EqualTo(2));
        _trial.SetSticks(default, default);
        _trial.PushAction(NightInputAction.Art);
        Advance(28);

        Assert.That(Run.Player.Energy, Is.Zero);
        Assert.That(Run.Player.ActionFrame, Is.EqualTo(27));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(270));
        Assert.That(Run.Enemy.Poise, Is.EqualTo(72));

        Advance(12);
        Assert.That(Run.Player.ActionFrame, Is.EqualTo(37));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(270));
    }

    [Test]
    public void FourRoundsPreserveOriginalRewardsHealthAndFinalStatistics()
    {
        var endFrames = new[] {350, 709, 1059, 1414};
        var health = new[] {76, 87, 63, 59};
        var tiers = new[] {NightTier.Blue, NightTier.Purple, NightTier.Gold};
        var traits = new[] {NightTrait.Quick, NightTrait.Shear, NightTrait.Heart};

        for (int round = 1; round <= 4; round++)
        {
            DefeatGatekeeper();
            Assert.That(Run.Frame, Is.EqualTo(endFrames[round - 1]));
            Assert.That(Run.Player.Hp, Is.EqualTo(health[round - 1]));
            Assert.That(Run.Enemy.Hp, Is.Zero);
            if (round == 4)
                break;

            Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
            var orb = Run.Loot[0];
            Assert.That(orb.Tier, Is.EqualTo(tiers[round - 1]));
            Assert.That(orb.Options.Count, Is.EqualTo(3));
            var offeredTraits = orb.Options.Where(option => option.Weapon == null).Select(option => option.Trait).ToArray();
            Assert.That(offeredTraits, Is.Unique);
            Assert.That(orb.Options.Last().Trait, Is.EqualTo(traits[round - 1]));
            Assert.That(Run.Loot.Count, Is.EqualTo(round == 3 ? 2 : round == 2 ? 4 : 3));

            _trial.NextRound();
            Assert.That(Run.Round, Is.EqualTo(round));
            Approach(orb);
            _trial.Interact();
            _trial.MenuAction(NightMenuAction.Option, orb.Options.Count - 1);
            _trial.MenuAction(NightMenuAction.ConfirmTrait);
            Assert.That(Run.Traits, Does.Contain(traits[round - 1]));
            int postRewardHp = Run.Player.Hp;
            int energy = Run.Player.Energy;
            int medicine = Run.Player.Medicine;

            _trial.NextRound();
            Assert.That(Run.Round, Is.EqualTo(round + 1));
            Assert.That(Run.Player.Hp, Is.EqualTo(postRewardHp));
            Assert.That(Run.Player.Energy, Is.EqualTo(energy));
            Assert.That(Run.Player.Medicine, Is.EqualTo(medicine));
            Assert.That(Run.Player.Fire, Is.Zero);
        }

        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Won));
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Result));
        Assert.That(Run.BestDamage, Is.EqualTo(52));
        Assert.That(Run.DamageTaken, Is.EqualTo(96));
        _trial.BeginRun(PrototypeSeed);
        Assert.That(Run.Round, Is.EqualTo(1));
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
        Assert.That(Run.Traits, Is.Empty);
    }

    [Test]
    public void WeaponRewardCanBeStoredEquippedMovedDroppedAndPickedUpAgain()
    {
        DefeatGatekeeper();
        var orb = Run.Loot[0];
        Approach(orb);
        _trial.Interact();
        _trial.MenuAction(NightMenuAction.Option, 0);
        var weapon = orb.Options[0].Weapon;
        Assert.That(weapon.Affixes.Single().Kind, Is.EqualTo(NightAffix.Flame));
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.None));
        Assert.That(Run.Slots[0], Is.SameAs(weapon));
        Assert.That(Run.Held, Is.EqualTo(3));
        Assert.That(Run.Loot.Contains(orb), Is.False);
        Assert.That(Run.Claimed, Is.True);

        _trial.CycleWeapon(0);
        Assert.That(Run.Held, Is.Zero);
        _trial.OpenBag();
        var grayWeapon = Run.Slots[3];
        _trial.MoveBagWeapon(0, 3);
        Assert.That(Run.Held, Is.EqualTo(3));
        Assert.That(Run.Slots[0], Is.SameAs(grayWeapon));
        Assert.That(Run.Slots[3], Is.SameAs(weapon));
        _trial.MoveBagWeapon(3, 0);
        _trial.MenuAction(NightMenuAction.Move);
        _trial.MenuAction(NightMenuAction.BagSlot, 4);
        Assert.That(Run.Held, Is.EqualTo(4));
        Assert.That(Run.Slots[4], Is.SameAs(weapon));
        _trial.MenuAction(NightMenuAction.Discard);
        _trial.MenuAction(NightMenuAction.ConfirmDiscard);
        Assert.That(Run.Held, Is.EqualTo(3));
        _trial.OpenBag();

        var dropped = Run.Loot.Single(item => item.Weapon == weapon);
        Approach(dropped, 2);
        _trial.Interact();

        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.None));
        Assert.That(Run.Slots[0], Is.SameAs(weapon));
        Assert.That(Run.Held, Is.EqualTo(3));
        Assert.That(Run.Loot.Contains(dropped), Is.False);
    }

    [Test]
    public void FullBagWaitsForReplacementAndDropsTheExactWeapon()
    {
        DefeatGatekeeper();
        PickUpGroundWeapons();
        Approach(Run.Loot.Single(item => item.Kind == NightLootKind.Orb), 12);
        _trial.Interact();
        _trial.MenuAction(NightMenuAction.Option, 0);
        _trial.NextRound();

        DefeatGatekeeper();
        PickUpGroundWeapons();
        Assert.That(Run.Slots.All(weapon => weapon != null), Is.True);
        int held = Run.Held;
        var oldWeapon = Run.Slots[held];
        var orb = Run.Loot.Single(item => item.Kind == NightLootKind.Orb);
        Approach(orb, 12);
        _trial.Interact();
        _trial.MenuAction(NightMenuAction.Option, 0);
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Pick));
        _trial.MenuAction(NightMenuAction.ConfirmWeapon);
        Assert.That(Run.Slots[held], Is.SameAs(oldWeapon));
        _trial.MenuAction(NightMenuAction.Back);
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Reward));
        Assert.That(Run.Claimed, Is.False);

        _trial.MenuAction(NightMenuAction.Option, 0);
        _trial.MenuAction(NightMenuAction.Target, held);
        _trial.MenuAction(NightMenuAction.ConfirmWeapon);
        Assert.That(Run.Slots[held], Is.SameAs(orb.Options[0].Weapon));
        Assert.That(Run.Held, Is.EqualTo(held));
        Assert.That(Run.Claimed, Is.True);

        var dropped = Run.Loot.Single(item => item.Weapon == oldWeapon);
        Approach(dropped, 2);
        _trial.Interact();
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Pick));
        _trial.MenuAction(NightMenuAction.Target, 0);
        _trial.MenuAction(NightMenuAction.ConfirmWeapon);
        Assert.That(Run.Slots[0], Is.SameAs(oldWeapon));
        Assert.That(Run.Held, Is.EqualTo(held));
        Assert.That(Run.Loot.Contains(dropped), Is.False);
    }

    private void PickUpGroundWeapons()
    {
        foreach (var item in Run.Loot.Where(item => item.Kind == NightLootKind.Weapon).ToArray())
        {
            Approach(item, 12);
            _trial.Interact();
            Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.None));
            Assert.That(Run.Slots, Does.Contain(item.Weapon));
        }
    }

    [Test]
    public void DialogAndHelpStopTheBattleClock()
    {
        Advance(25);
        _trial.TogglePause();
        Advance(100);
        Assert.That(Run.Frame, Is.EqualTo(25));
        _trial.TogglePause();
        Advance(5);
        _trial.SetHelp(true);
        Advance(100);
        Assert.That(Run.Frame, Is.EqualTo(30));
        _trial.SetHelp(false);
        Advance(6);
        Assert.That(Run.Enemy.Mode, Is.EqualTo(NightEnemyMode.Seek));
    }

    [Test]
    public void IdlePlayerCanLoseAndTheResultCanReturnToTitle()
    {
        for (int i = 0; i < 3200 && Run.Phase == NightPhase.Fight; i++)
            _trial.Step();

        Assert.That(Run.Player.Hp, Is.Zero);
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Lost));
        Assert.That(_trial.MenuKind, Is.EqualTo(NightMenuKind.Result));
        _trial.MenuAction(NightMenuAction.Home);
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Title));
    }

    private void Advance(int count)
    {
        for (int i = 0; i < count; i++)
            _trial.Step();
    }

    private void Approach(NightLoot item, double distance = 56)
    {
        for (int i = 0; i < 300 && NightPoint.Distance(Run.Player.Position, item.Position) > distance; i++)
        {
            double heading = NightPoint.Angle(Run.Player.Position, item.Position);
            _trial.SetSticks(NightPoint.Unit(heading), default);
            _trial.Step();
        }
        Assert.That(NightPoint.Distance(Run.Player.Position, item.Position), Is.LessThanOrEqualTo(Math.Max(distance, 4.25)));
    }

    private void DefeatGatekeeper()
    {
        for (int i = 0; i < 4000 && Run.Phase == NightPhase.Fight; i++)
        {
            var player = Run.Player;
            var enemy = Run.Enemy;
            double distance = NightPoint.Distance(player.Position, enemy.Position);
            double heading = NightPoint.Angle(player.Position, enemy.Position);
            _trial.SetSticks(distance > 87 ? NightPoint.Unit(heading) : default, default);

            if (enemy.Mode == NightEnemyMode.Telegraph && enemy.Intent == NightEnemyIntent.Sweep && enemy.Frame == 35 && player.DashCooldown == 0)
                _trial.PushAction(NightInputAction.Dash);
            if (player.Hp <= 65 && player.Medicine > 0 && player.ActionKind == NightActionKind.None && enemy.Mode == NightEnemyMode.Recover)
                _trial.PushAction(NightInputAction.Drink);
            if (player.Energy >= 100 && player.ActionKind == NightActionKind.None)
                _trial.PushAction(NightInputAction.Art);
            else if ((enemy.Mode == NightEnemyMode.Recover || enemy.Mode == NightEnemyMode.Broken || enemy.Mode == NightEnemyMode.Stagger)
                     && distance < 140 && (player.ActionKind == NightActionKind.None || player.ActionKind == NightActionKind.Dash))
                _trial.PushAction(NightInputAction.Heavy);
            else if (distance < 115)
                _trial.PushAction(NightInputAction.Light);

            _trial.Step();
        }
    }
}
