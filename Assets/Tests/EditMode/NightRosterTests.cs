using System;
using System.Linq;
using System.Reflection;
using NightTrial;
using NUnit.Framework;
using UnityEditor;

public sealed class NightRosterTests
{
    private NightTrialSystem _trial;
    private NightTrialSettings _settings;
    private NightRun Run => _trial.State;

    [SetUp]
    public void SetUp()
    {
        _settings = AssetDatabase.LoadAssetAtPath<NightTrialSettings>("Assets/NightTrial/NightTrialSettings.asset");
        _trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        _trial.Initialize(_settings, enableRoster: true);
    }

    [TearDown]
    public void TearDown() => GameArchitecture.Interface.Deinit();

    [TestCase(NightRole.Hunter, NightWeaponKind.Blade, 84)]
    [TestCase(NightRole.Rogue, NightWeaponKind.Dagger, 92)]
    [TestCase(NightRole.SmokeMage, NightWeaponKind.PlainStaff, 84)]
    [TestCase(NightRole.Bard, NightWeaponKind.Instrument, 84)]
    [TestCase(NightRole.Knight, NightWeaponKind.Greatsword, 100)]
    public void LoadoutMakesEachWeaponAvailableAndPreservesRoleOnReplay(NightRole role, NightWeaponKind kind, int hp)
    {
        Start(role);
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(kind));
        Assert.That(Run.Player.Hp, Is.EqualTo(hp));
        Assert.That(Run.Slots.Where(weapon => weapon != null).Select(weapon => weapon.Kind).Distinct().Count(), Is.EqualTo(3));
        Assert.That(_trial.SelectRole((NightRole)(((int)role + 1) % 3)), Is.False);

        var starter = Run.HeldWeapon;
        _trial.CycleWeapon(0);
        Assert.That(Run.HeldWeapon, Is.Not.SameAs(starter));
        var first = Run.HeldWeapon;
        _trial.CycleWeapon(0);
        Assert.That(Run.HeldWeapon, Is.Not.SameAs(first));
        _trial.CycleWeapon(1);
        Assert.That(Run.HeldWeapon, Is.SameAs(starter));

        _trial.BeginRun(1634);
        Assert.That(Run.Role, Is.EqualTo(role));
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(kind));
    }

    [TestCase(NightRole.Hunter, NightWeaponKind.Greatsword, 20)]
    [TestCase(NightRole.Rogue, NightWeaponKind.Greatsword, 17)]
    [TestCase(NightRole.SmokeMage, NightWeaponKind.Greatsword, 15)]
    [TestCase(NightRole.Hunter, NightWeaponKind.Dagger, 20)]
    [TestCase(NightRole.Rogue, NightWeaponKind.Dagger, 17)]
    [TestCase(NightRole.SmokeMage, NightWeaponKind.SmokeStaff, 17)]
    public void SameWeaponUsesTheRoleScalingAndUsesItsOwnWindup(NightRole role, NightWeaponKind kind, int damage)
    {
        Start(role, kind == NightWeaponKind.SmokeStaff ? 40 : 77);
        for (int i = 0; i < 2 && Run.HeldWeapon.Kind != kind; i++)
            _trial.CycleWeapon(0);
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(kind));

        int windup = kind switch
        {
            NightWeaponKind.Dagger => 4,
            NightWeaponKind.SmokeStaff => 10,
            _ => 5
        };
        _trial.PushAction(NightInputAction.Light);
        Advance(windup + 1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light1));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
        Advance(kind == NightWeaponKind.SmokeStaff ? 4 : 1);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage));
    }

    [TestCase(7, false)]
    [TestCase(8, true)]
    [TestCase(36, true)]
    public void ReferenceBowOnlyLaunchesOnAValidRelease(int releaseFrame, bool fires)
    {
        StartReferenceBow();
        StartBowCharge();
        Advance(releaseFrame - 1);
        Assert.That(Run.RoleEffects.Bolts, Is.Empty);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));

        _trial.SetReferenceLightInput(held: false, released: true);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(fires ? NightActionKind.BowRelease : NightActionKind.BowCancel));
        Assert.That(Run.RoleEffects.Bolts.Count, Is.EqualTo(fires ? 1 : 0));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp), "The release tick only creates the arrow.");
        if (!fires)
            return;

        Assert.That(Run.Player.Action.Perfect, Is.EqualTo(releaseFrame == 36));
        int damage = Run.RoleEffects.Bolts[0].BowDamage;
        Advance(1);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp), "The target is outside the first swept step.");
        Advance(4);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage));
        Assert.That(Run.RoleEffects.Bolts, Is.Empty, "A bow arrow is consumed by its first hit.");
    }

    [TestCase(18, 24)]
    [TestCase(19, 36)]
    public void ReferenceDashBowUsesTheEighteenTickShotWindow(int delay, int charge)
    {
        StartReferenceBow();
        _trial.PushAction(NightInputAction.Dash);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
        Advance(delay - 1);
        StartBowCharge();
        Assert.That(Run.Player.Action.Duration, Is.EqualTo(charge));
        Assert.That(Run.Player.Action.BowDash, Is.EqualTo(charge == 24));
        Advance(charge - 1);
        _trial.SetReferenceLightInput(held: false, released: true);
        Advance(1);
        Assert.That(Run.Player.Action.Perfect, Is.True);
        Assert.That(Run.RoleEffects.Bolts[0].Attack.Kind,
            Is.EqualTo(charge == 24 ? NightActionKind.Slash : NightActionKind.Light1));
    }

    [Test]
    public void ReferenceBowDashCancelsChargeWithoutCreatingAnArrow()
    {
        StartReferenceBow();
        StartBowCharge();
        Advance(8);
        _trial.PushAction(NightInputAction.Dash);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
        _trial.SetReferenceLightInput(held: false, released: true);
        Advance(18);
        Assert.That(Run.RoleEffects.Bolts, Is.Empty);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
    }

    [TestCase(8, 6)]
    [TestCase(36, 12)]
    [TestCase(45, 6)]
    public void ReferenceBowRecoveryRespectsNormalAndPerfectDashCancel(int releaseFrame, int cancelFrame)
    {
        StartReferenceBow();
        Run.Enemy.Position = new NightPoint(10000, 0);
        StartBowCharge();
        Advance(releaseFrame - 1);
        _trial.SetReferenceLightInput(held: false, released: true);
        Advance(1);
        Assert.That(Run.Player.Action.Perfect, Is.EqualTo(releaseFrame == 36));
        Advance(cancelFrame - 2);
        _trial.PushAction(NightInputAction.Dash);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.BowRelease));
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
    }

    [Test]
    public void RogueOutsideTheArtPreviewStillUsesDaggerAttacks()
    {
        Start(NightRole.Rogue);
        _trial.PushAction(NightInputAction.Light);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light1));
        Assert.That(Run.RoleEffects.Bolts, Is.Empty);
    }

    [TestCase(11, 14, NightActionKind.Light3)]
    [TestCase(25, 21, NightActionKind.Light3)]
    [TestCase(11, 22, NightActionKind.Light1)]
    [TestCase(26, 0, NightActionKind.Light1)]
    public void ReferenceSwordUsesTheSourceComboWindows(int afterFirst, int afterSecond, NightActionKind result)
    {
        StartReferenceMelee(NightRole.Knight);
        PressLight();
        Assert.That(Run.Player.Action.Windup, Is.EqualTo(4));
        Advance(4 + afterFirst - 1);
        PressLight();
        if (afterSecond > 0)
        {
            Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light2));
            Assert.That(Run.Player.Action.Windup, Is.EqualTo(10));
            Advance(10 + afterSecond - 1);
            PressLight();
        }
        Assert.That(Run.Player.ActionKind, Is.EqualTo(result));
        Assert.That(Run.Player.Action.Windup, Is.EqualTo(result == NightActionKind.Light3 ? 18 : 4));
        Assert.That(Run.Player.ActionFrame, Is.Zero);
    }

    [TestCase(NightRole.Knight, NightActionKind.Light1, 4, 0, 130, -92, 10)]
    [TestCase(NightRole.Knight, NightActionKind.Light2, 10, 2, 200, 0, 10)]
    [TestCase(NightRole.Knight, NightActionKind.Light3, 18, 2, 200, 0, 10)]
    [TestCase(NightRole.Knight, NightActionKind.Slash, 0, 2, 200, 0, 10)]
    [TestCase(NightRole.Hunter, NightActionKind.Light1, 0, 1, 200, 0, 20)]
    [TestCase(NightRole.Hunter, NightActionKind.Slash, 0, 1, 200, 0, 20)]
    public void ReferenceMeleeSeparatesWindupFireAndContact(NightRole role, NightActionKind strike, int windup,
        int delay, int x, int y, int damage)
    {
        StartReferenceMelee(role);
        StartMeleeStrike(strike);
        Run.Enemy.Position = new NightPoint(x, y);
        int contact = windup + delay;
        for (int frame = 0; frame < contact; frame++)
        {
            Assert.That(Run.Player.Action.Fire, Is.EqualTo(frame >= windup), $"fire at tick {frame}");
            Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp), $"damage at tick {frame}");
            Advance(1);
        }
        Assert.That(Run.Player.Action.Fire, Is.True);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage));
        Advance(32);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage), "A strike only hits a target once.");
    }

    [TestCase(NightRole.Knight, NightActionKind.Light1, 3)]
    [TestCase(NightRole.Knight, NightActionKind.Light2, 3)]
    [TestCase(NightRole.Knight, NightActionKind.Light3, 16)]
    [TestCase(NightRole.Knight, NightActionKind.Slash, 9)]
    [TestCase(NightRole.Hunter, NightActionKind.Light1, 10)]
    [TestCase(NightRole.Hunter, NightActionKind.Slash, 10)]
    public void ReferenceMeleeDashCancelWaitsForTheHardLock(NightRole role, NightActionKind strike, int cancel)
    {
        StartReferenceMelee(role);
        StartMeleeStrike(strike);
        Run.Player.DashCooldown = 0;
        Advance(Run.Player.Action.Windup + cancel - 2);
        _trial.PushAction(NightInputAction.Dash);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(strike));
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
    }

    [TestCase(NightRole.Knight, 1, NightActionKind.Slash)]
    [TestCase(NightRole.Knight, 24, NightActionKind.Slash)]
    [TestCase(NightRole.Knight, 25, NightActionKind.Light1)]
    [TestCase(NightRole.Hunter, 1, NightActionKind.Slash)]
    [TestCase(NightRole.Hunter, 24, NightActionKind.Slash)]
    [TestCase(NightRole.Hunter, 25, NightActionKind.Light1)]
    public void ReferenceMeleeDashAttackRequiresAPressInsideTheSourceWindow(NightRole role, int delay, NightActionKind expected)
    {
        StartReferenceMelee(role);
        _trial.PushAction(NightInputAction.Dash);
        Advance(delay);
        PressLight();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(expected));
    }

    [Test]
    public void ReferenceSwordFinisherUnlocksAttackBeforeMovement()
    {
        StartReferenceMelee(NightRole.Knight);
        StartMeleeStrike(NightActionKind.Light3);
        Advance(18 + 15);
        _trial.SetSticks(new NightPoint(1, 0), new NightPoint(1, 0));
        var positionAfterLunge = Run.Player.Position;
        PressLight();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light1));
        Advance(19);
        Assert.That(Run.Player.Position.X, Is.EqualTo(positionAfterLunge.X));
        Assert.That(Run.Player.Moving, Is.False);
        Advance(1);
        Assert.That(Run.Player.Position.X, Is.GreaterThan(positionAfterLunge.X));
    }

    [Test]
    public void ReferenceSwordDashDuringChargePreventsTheAbortedHit()
    {
        StartReferenceMelee(NightRole.Knight);
        Run.Enemy.Position = new NightPoint(130, 0);
        PressLight();
        Advance(2);
        _trial.PushAction(NightInputAction.Dash);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
        Advance(30);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
        PressLight();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light1));
    }

    [Test]
    public void ReferenceSwordThrustStaysActiveAfterTheRecoveryIsCancelled()
    {
        StartReferenceMelee(NightRole.Knight);
        StartMeleeStrike(NightActionKind.Slash);
        Run.Player.DashCooldown = 0;
        Advance(8);
        _trial.PushAction(NightInputAction.Dash);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
        Run.Enemy.Position = Run.Player.Position + new NightPoint(125, 0);
        Advance(1);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - 10));
    }

    [Test]
    public void ReferenceShieldUsesOneTapAttackAndReloadsFromRelease()
    {
        StartReferenceMelee(NightRole.Hunter);
        _trial.SetReferenceLightInput(held: true, released: false);
        PressLight();
        Advance(26);
        _trial.PushAction(NightInputAction.Light);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        _trial.SetReferenceLightInput(held: false, released: true);
        Advance(23);
        PressLight();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        PressLight();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light1));
        Assert.That(Run.Player.Action.Fire, Is.True);
    }

    [TestCase(false, 80, true)]
    [TestCase(false, 111, false)]
    [TestCase(true, 80, false)]
    public void ReferenceShieldEllipseRespectsWidthAndWalls(bool blocked, int offset, bool hits)
    {
        StartReferenceMelee(NightRole.Hunter, blocked);
        Run.Enemy.Position = new NightPoint(235, offset);
        PressLight();
        Advance(1);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - (hits ? 20 : 0)));
    }

    [TestCase(NightRole.Knight)]
    [TestCase(NightRole.Hunter)]
    public void SwordAndShieldOutsideTheResourcePreviewKeepTheProjectAttacks(NightRole role)
    {
        Start(role, 200);
        PressLight();
        Assert.That(Run.Player.Action.ReferenceMelee, Is.False);
        Assert.That(Run.Player.Action.Windup, Is.GreaterThan(0));
        Assert.That(Run.Player.Action.Fire, Is.False);
    }

    private void StartReferenceMelee(NightRole role, bool blocked = false)
    {
        _trial.Initialize(_settings, enableRoster: true, roleFilter: null, referenceWeaponsPreview: true);
        Start(role, 10000, stationaryEnemy: true, blocked: blocked);
        Run.Enemy.HitStop = 300;
    }

    private void PressLight()
    {
        _trial.PushAction(NightInputAction.Light);
        Advance(1);
    }

    private void StartMeleeStrike(NightActionKind strike)
    {
        if (strike == NightActionKind.Slash)
        {
            _trial.PushAction(NightInputAction.Dash);
            Advance(1);
        }
        if (strike is NightActionKind.Light2 or NightActionKind.Light3)
        {
            PressLight();
            Advance(4 + 10);
        }
        if (strike == NightActionKind.Light3)
        {
            PressLight();
            Advance(10 + 13);
        }
        PressLight();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(strike));
        Assert.That(Run.Player.ActionFrame, Is.Zero);
    }

    private void StartReferenceBow()
    {
        _trial.Initialize(_settings, enableRoster: true, roleFilter: null, referenceWeaponsPreview: true);
        Start(NightRole.Rogue);
        Run.Player.Position = new NightPoint(-110, 0);
        Run.Enemy.Position = new NightPoint(70, 0);
        Run.Enemy.HitStop = 300;
    }

    private void StartBowCharge()
    {
        _trial.SetReferenceLightInput(held: true, released: false);
        _trial.PushAction(NightInputAction.Light);
        Advance(1);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.BowCharge));
        Assert.That(Run.Player.ActionFrame, Is.Zero);
    }

    [Test]
    public void PerfectDodgeStillFuelsStaffHeavy()
    {
        _trial.SelectRole(NightRole.SmokeMage);
        _trial.BeginRun(1634);
        EquipSmokeStaff();
        Advance(128);
        _trial.SetSticks(new NightPoint(1, 0), default);
        _trial.PushAction(NightInputAction.Dash);
        Advance(7);
        Assert.That(Run.Player.Fire, Is.EqualTo(1));

        _trial.SetSticks(default, default);
        Advance(30);
        _trial.PushAction(NightInputAction.Heavy);
        Advance(24);
        Assert.That(Run.Player.Fire, Is.EqualTo(1));
        Advance(1);
        Assert.That(Run.Player.Fire, Is.Zero);
    }

    [Test]
    public void StaffLightDriftsToADistantEnemyWithLessDamage()
    {
        Start(NightRole.SmokeMage, 265, stationaryEnemy: true);
        EquipSmokeStaff();
        _trial.PushAction(NightInputAction.Light);
        Advance(30);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
        Advance(35);
        Assert.That(NightEnemy.MaxHp - Run.Enemy.Hp, Is.InRange(1, 16));
    }

    [TestCase(NightInputAction.Light, false)]
    [TestCase(NightInputAction.Heavy, true)]
    public void StaffHeavyReachesAnOffAxisEnemyAsItExpands(NightInputAction attack, bool hits)
    {
        Start(NightRole.SmokeMage, 150, 85, stationaryEnemy: true);
        EquipSmokeStaff();
        _trial.PushAction(attack);
        Advance(50);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
        Advance(50);
        int hpAfterExpansion = Run.Enemy.Hp;
        Assert.That(hpAfterExpansion < NightEnemy.MaxHp, Is.EqualTo(hits));
        Advance(35);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(hpAfterExpansion));
    }

    [TestCase(110, NightEnemyIntent.Sweep)]
    [TestCase(270, NightEnemyIntent.Fan)]
    public void EnemyFacesTheInitialTargetThroughoutTheAttack(int distance, NightEnemyIntent intent)
    {
        Start(NightRole.Hunter, distance, stationaryEnemy: true);
        for (int i = 0; i < 80 && Run.Enemy.Mode != NightEnemyMode.Telegraph; i++)
            _trial.Step();
        Assert.That(Run.Enemy.Mode, Is.EqualTo(NightEnemyMode.Telegraph));
        Assert.That(Run.Enemy.Intent, Is.EqualTo(intent));
        double heading = NightPoint.Angle(Run.Enemy.Position, Run.Player.Position);

        _trial.SetSticks(new NightPoint(0, 1), default);
        Advance(18);
        Assert.That(NightPoint.Angle(Run.Enemy.Position, Run.Player.Position), Is.Not.EqualTo(heading));
        Assert.That(Run.Enemy.Facing, Is.EqualTo(heading));
        Advance(22);
        Assert.That(Run.Enemy.Mode, Is.EqualTo(NightEnemyMode.Recover));
        Assert.That(Run.Enemy.Facing, Is.EqualTo(heading));
    }

    [Test]
    public void KnightCanParryOnlyWhileTheBucklerIsEquipped()
    {
        Start(NightRole.Knight, 110);
        Assert.That(Run.Offhand, Is.EqualTo(NightOffhand.Buckler));
        _trial.ToggleBuckler();
        _trial.PushAction(NightInputAction.Parry);
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        _trial.ToggleBuckler();
        WaitForSweep();
        _trial.PushAction(NightInputAction.Parry);
        Advance(5);
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
        Assert.That(Run.Enemy.Mode, Is.EqualTo(NightEnemyMode.Stagger));
        Assert.That(Run.Enemy.Poise, Is.EqualTo(80));
        Assert.That(Run.Player.Fire, Is.Zero);
        var blockedAt = Run.Enemy.Position;
        Advance(2);
        Assert.That(NightPoint.Distance(Run.Enemy.Position, blockedAt), Is.LessThan(.01));
        Advance(4);
        Assert.That(NightPoint.Distance(Run.Enemy.Position, blockedAt), Is.GreaterThan(6));
    }

    [Test]
    public void BucklerStopsTheIncomingBulletBeforeDeflectingIt()
    {
        Start(NightRole.Knight, 250, stationaryEnemy: true);
        for (int i = 0; i < 170 && Run.BulletCount == 0; i++)
            _trial.Step();
        Assert.That(Run.BulletCount, Is.EqualTo(5));
        Advance(32);
        _trial.PushAction(NightInputAction.Parry);

        Advance(4);
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
        Assert.That(Run.BulletCount, Is.EqualTo(5));
        Advance(5);
        Assert.That(Run.Player.Hp, Is.EqualTo(100));
        Assert.That(Run.BulletCount, Is.EqualTo(5));
        Advance(25);
        Assert.That(Run.BulletCount, Is.EqualTo(4));
    }

    [Test]
    public void KnightSurvivesOneLethalSweepAndTheNextEndsTheRun()
    {
        Start(NightRole.Knight, 105);
        typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(Run.Player, 1);
        WaitForSweep();
        Advance(5);
        Assert.That(Run.Player.Hp, Is.EqualTo(1));
        Assert.That(Run.LastStandUsed, Is.True);
        Advance(5);
        WaitForSweep();
        Advance(5);
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Lost));
    }

    [TestCase(false, 70, 20)]
    [TestCase(true, 110, 45)]
    public void KnightBlastDealsOneHitAndOnlyFullChargeWeakens(bool held, int damage, int poise)
    {
        Start(NightRole.Knight, 145, stationaryEnemy: true);
        typeof(NightPlayer).GetProperty(nameof(NightPlayer.Energy)).SetValue(Run.Player, NightRun.MaxEnergy);
        _trial.SetArtHeld(held);
        _trial.PushAction(NightInputAction.Art);
        Advance(14);
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.BlastCharge));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
        Advance(held ? 39 : 3);
        Assert.That(Run.Player.Energy, Is.Zero);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage));
        Assert.That(Run.Enemy.Poise, Is.EqualTo(NightEnemy.MaxPoise - poise));
        Assert.That(Run.Enemy.Weakened > 0, Is.EqualTo(held));
        Advance(30);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage));
    }

    [TestCase(150, 0)]
    [TestCase(250, 18)]
    [TestCase(750, 18)]
    [TestCase(751, 0)]
    public void KnightHookOnlyDamagesAnEnemyWithinItsCastRange(int distance, int damage)
    {
        Start(NightRole.Knight, distance, stationaryEnemy: true);
        _trial.PushAction(NightInputAction.Skill);
        Advance(29);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - damage));
    }

    [TestCase(1, NightEnemyMode.Recover, 123)]
    [TestCase(6, NightEnemyMode.Recover, 20)]
    [TestCase(6, NightEnemyMode.Telegraph, 0)]
    public void GrapplePullUsesEnemyWeightAndPreservesCommittedAttacks(int weight, NightEnemyMode mode, int distance)
    {
        Start(NightRole.Knight, 250);
        typeof(NightEnemy).GetProperty(nameof(NightEnemy.Mode)).SetValue(Run.Enemy, mode);
        typeof(NightEnemy).GetProperty(nameof(NightEnemy.GrappleWeight)).SetValue(Run.Enemy, (double)weight);
        _trial.PushAction(NightInputAction.Skill);
        Advance(35);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - 18));
        Assert.That(250 - Run.Enemy.Position.X, Is.EqualTo(distance).Within(2));
    }

    [TestCase(NightInputAction.Light, NightActionKind.Slash)]
    [TestCase(NightInputAction.Heavy, NightActionKind.Heavy)]
    [TestCase(NightInputAction.Dash, NightActionKind.Dash)]
    public void GroundGrappleCanBeInterruptedDuringTravel(NightInputAction input, NightActionKind nextAction)
    {
        StartGroundGrapple();

        _trial.PushAction(input);
        _trial.Step();

        Assert.That(Run.Player.ActionKind, Is.EqualTo(nextAction));
    }

    [TestCase(NightRole.Hunter, NightActionKind.HunterRush)]
    [TestCase(NightRole.Bard, NightActionKind.RoleCast)]
    [TestCase(NightRole.SmokeMage, NightActionKind.RoleCast)]
    [TestCase(NightRole.Knight, NightActionKind.Grapple)]
    [TestCase(NightRole.Rogue, NightActionKind.None)]
    public void OnlyTheTargetRequiredSkillNeedsCombat(NightRole role, NightActionKind expected)
    {
        Start(role, 250, stationaryEnemy: true);
        typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(Run.Enemy, 0);
        _trial.Step();
        Assert.That(Run.Phase, Is.EqualTo(NightPhase.Rest));
        int fp = Run.Player.Fp;
        _trial.SetSticks(default, new NightPoint(1, 0));
        _trial.PushAction(NightInputAction.Skill);
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(expected));
        Assert.That(Run.Player.Fp, Is.EqualTo(fp));
    }

    [TestCase(NightRole.Knight, 60, 50)]
    [TestCase(NightRole.SmokeMage, 0, 30)]
    [TestCase(NightRole.Bard, 5, 3)]
    [TestCase(NightRole.Hunter, 0, 0)]
    public void MedicineRestoresOnlyHealthAndRequiresMissingHealth(NightRole role, int missingHp, int missingFp)
    {
        Start(role, 10000, stationaryEnemy: true);
        int maxHp = Run.Player.Hp;
        int maxFp = Run.Player.Fp;
        int medicine = Run.Player.Medicine;
        typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(Run.Player, maxHp - missingHp);
        typeof(NightPlayer).GetProperty(nameof(NightPlayer.Fp)).SetValue(Run.Player, maxFp - missingFp);
        _trial.PushAction(NightInputAction.Drink);
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(missingHp > 0 ? NightActionKind.Drink : NightActionKind.None));
        Advance(41);
        Assert.That(Run.Player.Medicine, Is.EqualTo(medicine));
        Assert.That(Run.Player.Fp, Is.EqualTo(maxFp - missingFp));
        _trial.Step();
        Assert.That(Run.Player.Hp, Is.EqualTo(maxHp - Math.Max(0, missingHp - (int)Math.Floor(maxHp * .35 + .5))));
        Assert.That(Run.Player.Fp, Is.EqualTo(maxFp - missingFp));
        Assert.That(Run.Player.Medicine, Is.EqualTo(medicine - (missingHp > 0 ? 1 : 0)));
    }

    [Test]
    public void JumpRaisesPlayerThenReturnsToTheGround()
    {
        Start(NightRole.Hunter, 10000, stationaryEnemy: true);

        _trial.PushAction(NightInputAction.Jump);
        Advance(8);
        Assert.That(Run.Player.FlightHeight, Is.GreaterThan(0));

        Advance(60);
        Assert.That(Run.Player.FlightHeight, Is.Null);
    }

    [Test]
    public void GrappleJumpCarriesTravelSpeedPastTheAnchorWithNoMoveInput()
    {
        StartGroundGrapple();
        double previous = Run.Player.Position.X;
        _trial.Step();
        double takeoff = Run.Player.Position.X;

        _trial.PushAction(NightInputAction.Jump);
        Advance(2);

        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        Assert.That(Run.Player.FlightHeight, Is.GreaterThan(0));
        Assert.That(Run.Player.Position.X - takeoff, Is.GreaterThanOrEqualTo((takeoff - previous) * .9));
        Advance(60);
        Assert.That(Run.Player.Position.X, Is.GreaterThan(180));
        Assert.That(Run.Player.FlightHeight, Is.Null);
    }

    [TestCase(0)]
    [TestCase(9)]
    public void JumpAfterGrappleLandingStillCarriesForward(int stepsAfterLanding)
    {
        var landing = FinishGroundGrapple();
        Advance(stepsAfterLanding);
        Assert.That(Run.Player.Position.X, Is.EqualTo(landing.X).Within(.01));

        _trial.PushAction(NightInputAction.Jump);
        Advance(7);

        Assert.That(Run.Player.FlightHeight, Is.GreaterThan(0));
        Assert.That(Run.Player.Position.X - landing.X, Is.GreaterThan(100));
    }

    [Test]
    public void JumpAfterGrappleLandingWindowExpiresUsesNormalMovement()
    {
        var landing = FinishGroundGrapple();
        Advance(10);

        _trial.PushAction(NightInputAction.Jump);
        Advance(7);

        Assert.That(Run.Player.FlightHeight, Is.GreaterThan(0));
        Assert.That(Run.Player.Position.X, Is.EqualTo(landing.X).Within(.01));
    }

    private NightPoint FinishGroundGrapple()
    {
        StartGroundGrapple();
        for (int i = 0; i < 30 && Run.Player.ActionKind == NightActionKind.GrapplePull; i++)
            _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        Assert.That(Run.Player.Position.X, Is.EqualTo(180).Within(.01));
        return Run.Player.Position;
    }

    private void StartGroundGrapple()
    {
        Start(NightRole.Knight, 10000, stationaryEnemy: true);
        _trial.PushAction(NightInputAction.Skill);
        for (int i = 0; i < 60 && Run.Player.ActionKind != NightActionKind.GrapplePull; i++)
            _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.GrapplePull));
        Advance(2);
    }

    private void WaitForSweep()
    {
        for (int i = 0; i < 230; i++)
        {
            if (Run.Enemy is { Mode: NightEnemyMode.Telegraph, Intent: NightEnemyIntent.Sweep, Frame: 35 })
                return;
            _trial.Step();
        }
        Assert.Fail("掌闸人未进入预期的横扫帧。");
    }

    [Test]
    public void FullSwordComboLeavesJustEnoughForOneDashAndRejectsTheFollowUp()
    {
        Start(NightRole.Knight, 10000);
        for (int step = 0; step < 90; step++)
        {
            _trial.PushAction(NightInputAction.Light);
            _trial.Step();
            if (Run.Player.ActionKind == NightActionKind.Light3)
                break;
        }
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light3));
        Assert.That(Run.Player.Stamina, Is.EqualTo(13));
        for (int i = 0; i < 20 && Run.Player.ActionKind != NightActionKind.Dash; i++)
        {
            _trial.PushAction(NightInputAction.Dash);
            _trial.Step();
        }
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
        Assert.That(Run.Player.Stamina, Is.EqualTo(1));
        for (int i = 0; i < 30; i++)
        {
            _trial.PushAction(NightInputAction.Light);
            _trial.Step();
            Assert.That(Run.Player.ActionKind, Is.Not.EqualTo(NightActionKind.Slash));
        }
        Assert.That(Run.Player.Stamina, Is.EqualTo(1));
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        _trial.TogglePause();
        Advance(120);
        Assert.That(Run.Player.Stamina, Is.EqualTo(1));
        _trial.TogglePause();
        Advance(240);
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
    }

    [Test]
    public void StaffChargesBothPoolsOnceAndSwitchingDoesNotRefillMana()
    {
        Start(NightRole.SmokeMage, 10000);
        EquipSmokeStaff();
        _trial.PushAction(NightInputAction.Heavy);
        _trial.Step();
        Assert.That(Run.Player.Stamina, Is.EqualTo(36));
        Assert.That(Run.Player.Fp, Is.EqualTo(72));
        Advance(120);
        Assert.That(Run.Player.Fp, Is.EqualTo(73));
        _trial.CycleWeapon(0);
        Assert.That(Run.Player.Fp, Is.EqualTo(73));
        _trial.PushAction(NightInputAction.Skill);
        _trial.Step();
        Assert.That(Run.Player.Fp, Is.EqualTo(61));
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
    }

    [Test]
    public void StaffCannotSpendStaminaWhenManaIsEmpty()
    {
        Start(NightRole.SmokeMage, 100000);
        EquipSmokeStaff();
        typeof(NightPlayer).GetProperty(nameof(NightPlayer.Fp)).SetValue(Run.Player, 0);
        Assert.That(Run.Player.Fp, Is.Zero);
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
        _trial.PushAction(NightInputAction.Heavy);
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
    }

    [Test]
    public void BardWalksTenPercentFasterAndConcertStopsAtAudienceRadius()
    {
        Start(NightRole.Bard, 270);
        _trial.SetSticks(new NightPoint(1, 0), default);
        Advance(15);
        Assert.That(Run.Player.Position.X, Is.EqualTo(4.25 * 1.10 * 15).Within(.001));
        _trial.SetSticks(default, default);
        FillArt();
        _trial.PushAction(NightInputAction.Art);
        Advance(115);

        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.BardConcert));
        Assert.That(NightPoint.Distance(Run.Player.Position, Run.Enemy.Position), Is.EqualTo(105).Within(.1));
        Assert.That(Run.Player.Hp, Is.EqualTo(84));
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp));
    }

    [Test]
    public void BardCanRepositionDuringConcertAndDodgeOutOfIt()
    {
        Start(NightRole.Bard, 10000, stationaryEnemy: true);
        FillArt();
        _trial.SetSticks(new NightPoint(1, 0), default);
        _trial.PushAction(NightInputAction.Art);
        Advance(14);

        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.BardConcert));
        Assert.That(Run.Player.Position.X, Is.EqualTo(13 * 4.25 * 1.10 * .55).Within(.01));
        _trial.PushAction(NightInputAction.Dash);
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Dash));
    }

    [Test]
    public void InstrumentLightCostsManaAndHitsBehindThePlayer()
    {
        Start(NightRole.Bard, -79, stationaryEnemy: true);
        _trial.SetSticks(default, new NightPoint(1, 0));
        int startFp = Run.Player.Fp;
        _trial.PushAction(NightInputAction.Light);
        Advance(11);
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(NightWeaponKind.Instrument));
        Assert.That(Run.Player.Fp, Is.LessThan(startFp));
        Assert.That(Run.Enemy.Hp, Is.LessThan(NightEnemy.MaxHp));
    }

    [Test]
    public void OrdinaryStaffFieldDealsDamageAndNeutralSlimeHasHealthAndExpires()
    {
        Start(NightRole.SmokeMage, 180, stationaryEnemy: true);
        Assert.That(Run.HeldWeapon.Element, Is.EqualTo(NightElement.Neutral));
        _trial.PushAction(NightInputAction.Skill);
        Advance(17);
        Assert.That(Run.Enemy.Hp, Is.LessThan(NightEnemy.MaxHp));
        Advance(195);

        FillArt();
        _trial.PushAction(NightInputAction.Art);
        Advance(24);
        Assert.That(ReadRoleEffect("Summon"), Is.InstanceOf<NightActor>());
        var slime = (NightActor)ReadRoleEffect("Summon");
        Assert.That(slime.Hp, Is.GreaterThan(0));

        int enemyHp = Run.Enemy.Hp;
        Advance(100);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(enemyHp));
        Advance(480);
        Assert.That(ReadRoleEffect("Summon"), Is.Null);
    }

    [TestCase(0, false, true)]
    [TestCase(10, false, false)]
    [TestCase(0, true, false)]
    public void MageFieldStaysInRangeAfterGroundSnapAndRejectsBlockedCasts(int groundSnap, bool blocked, bool cast)
    {
        Start(NightRole.SmokeMage, 10000, stationaryEnemy: true, groundSnap: groundSnap, blocked: blocked);
        _trial.SetSticks(default, default);
        _trial.SetWorldPointer(new NightPoint(500, 0), false);
        int fp = Run.Player.Fp;
        _trial.PushAction(NightInputAction.Skill);
        _trial.Step();

        Assert.That(Run.Player.ActionKind, Is.EqualTo(cast ? NightActionKind.RoleCast : NightActionKind.None));
        Assert.That(Run.Player.Fp < fp, Is.EqualTo(cast));
    }

    [TestCase(NightInputAction.Light, false)]
    [TestCase(NightInputAction.Heavy, true)]
    public void OrdinaryStaffHeavyCoversMoreWidthThanALightBolt(NightInputAction attack, bool hits)
    {
        Start(NightRole.SmokeMage, 240, 35, stationaryEnemy: true);
        _trial.PushAction(attack);
        Advance(45);
        Assert.That(Run.Enemy.Hp < NightEnemy.MaxHp, Is.EqualTo(hits));
    }

    [TestCase(NightInputAction.Light, 370)]
    [TestCase(NightInputAction.Heavy, 375)]
    public void MagicBoltsReachTheExtendedRange(NightInputAction attack, int distance)
    {
        Start(NightRole.SmokeMage, distance, stationaryEnemy: true);
        _trial.PushAction(attack);
        Advance(50);
        Assert.That(Run.Enemy.Hp, Is.LessThan(NightEnemy.MaxHp));
    }

    [Test]
    public void StaffSwingsAlternateAfterTheLongerComboInterval()
    {
        Start(NightRole.SmokeMage, 10000, stationaryEnemy: true);
        _trial.PushAction(NightInputAction.Light);
        _trial.Step();
        Assert.That(StaffReverse(), Is.False);
        for (int i = 0; i < 19; i++)
        {
            _trial.PushAction(NightInputAction.Light);
            _trial.Step();
        }
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light1));
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.Light2));
        Assert.That(StaffReverse(), Is.True);

        bool StaffReverse()
        {
            const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
            var action = typeof(NightPlayer).GetField("Action", fields).GetValue(Run.Player);
            return (bool)action.GetType().GetField("StaffReverse", fields).GetValue(action);
        }
    }

    [Test]
    public void RogueBackAttackAndShadowStrikeUseEnemyFacing()
    {
        Start(NightRole.Rogue, 77, stationaryEnemy: true);
        typeof(NightActor).GetProperty(nameof(NightActor.Facing)).SetValue(Run.Enemy, 0.0);
        _trial.PushAction(NightInputAction.Light);
        Advance(6);
        Assert.That(Run.Enemy.Hp, Is.EqualTo(NightEnemy.MaxHp - 23));
        Advance(22);
        _trial.PushAction(NightInputAction.Skill);
        Advance(13);
        Assert.That(Run.Player.Position.X, Is.LessThan(Run.Enemy.Position.X));
        Assert.That(Run.Enemy.Hp, Is.LessThan(NightEnemy.MaxHp - 23));
    }

    [Test]
    public void HunterTrapConsumesRushMarkAndStopsEnemyFromAttacking()
    {
        Start(NightRole.Hunter, 150, stationaryEnemy: true);
        _trial.PushAction(NightInputAction.Skill);
        Advance(17);
        Assert.That((int)ReadRoleEffect("MarkUntil"), Is.GreaterThan(Run.Frame));
        FillArt();
        _trial.SetSticks(default, default);
        _trial.SetWorldPointer(Run.Enemy.Position, false);
        _trial.PushAction(NightInputAction.Art);
        Advance(18);
        Assert.That((int)ReadRoleEffect("MarkUntil"), Is.Zero);
        Assert.That((int)ReadRoleEffect("EnemyRootUntil"), Is.GreaterThan(Run.Frame));
        Assert.That(Run.Player.Energy, Is.Zero);
        Assert.That((int)ReadRoleEffect("TrapsLeft"), Is.EqualTo(3));
        var position = Run.Enemy.Position;
        Advance(20);
        Assert.That(NightPoint.Distance(position, Run.Enemy.Position), Is.LessThan(.01));
        Assert.That(Run.Enemy.Intent, Is.EqualTo(NightEnemyIntent.None));
    }

    [Test]
    public void HunterCanPlantOnlyFourTrapsAndFirstTrapExpiresAtTwentyFiveSeconds()
    {
        Start(NightRole.Hunter, 10000, stationaryEnemy: true);
        FillArt();
        _trial.SetSticks(default, default);
        var points = new[]
        {
            new NightPoint(200, 0), new NightPoint(0, 200),
            new NightPoint(-200, 0), new NightPoint(0, -200), new NightPoint(220, 120)
        };
        foreach (var point in points)
        {
            _trial.SetWorldPointer(point, false);
            _trial.PushAction(NightInputAction.Art);
            Advance(61);
        }
        var traps = (System.Collections.ICollection)ReadRoleEffect("Traps");
        Assert.That(traps.Count, Is.EqualTo(4));
        Advance(900 - Run.Frame + 5);
        Assert.That(traps.Count, Is.EqualTo(4));
        Advance(1501 - Run.Frame);
        Assert.That(traps.Count, Is.EqualTo(3));
    }

    [Test]
    public void HunterCanPlaceATrapAheadWithTheAimStick()
    {
        Start(NightRole.Hunter, 160, stationaryEnemy: true);
        FillArt();
        _trial.PushAction(NightInputAction.Art);
        Advance(15);

        Assert.That(Run.Enemy.Hp, Is.LessThan(NightEnemy.MaxHp));
        Assert.That((int)ReadRoleEffect("TrapsLeft"), Is.EqualTo(3));
    }

    private void FillArt() => typeof(NightPlayer).GetProperty(nameof(NightPlayer.Energy)).SetValue(Run.Player, NightRun.MaxEnergy);

    private object ReadRoleEffect(string name)
    {
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var value = typeof(NightRun).GetField("RoleEffects", fields).GetValue(Run);
        return value.GetType().GetField(name, fields).GetValue(value);
    }

    private void EquipSmokeStaff()
    {
        for (int i = 0; i < 3 && Run.HeldWeapon.Kind != NightWeaponKind.SmokeStaff; i++)
            _trial.CycleWeapon(0);
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(NightWeaponKind.SmokeStaff));
    }

    private void Start(NightRole role, int distance = 77, int offset = 0, bool stationaryEnemy = false,
        int groundSnap = 0, bool blocked = false)
    {
        _trial.SelectRole(role);
        _trial.SetArenaSpace(new TestArena(distance, offset, stationaryEnemy, groundSnap, blocked));
        _trial.BeginRun(1634);
        _trial.SetSticks(default, new NightPoint(1, 0));
    }

    private sealed class TestArena : INightArenaSpace
    {
        public NightPoint PlayerSpawn => default;
        public NightPoint EnemySpawn { get; }
        public NightPoint GatePosition => default;
        private readonly bool _stationaryEnemy;
        private readonly int _groundSnap;
        private readonly bool _blocked;

        internal TestArena(int distance, int offset, bool stationaryEnemy, int groundSnap, bool blocked)
        {
            EnemySpawn = new NightPoint(distance, offset);
            _stationaryEnemy = stationaryEnemy;
            _groundSnap = groundSnap;
            _blocked = blocked;
        }

        public NightPoint ResolveMove(NightPoint from, NightPoint delta) =>
            _stationaryEnemy && from.X == EnemySpawn.X && from.Y == EnemySpawn.Y ? from : from + delta;
        public NightPoint ClampDropPosition(NightPoint preferred) => preferred + new NightPoint(_groundSnap, 0);
        public bool IsBulletInside(NightPoint position) => true;
        public double GroundHeight(NightPoint position) => 0;
        public bool IsProjectilePathClear(NightPoint from, NightPoint to, double height) => !_blocked;
        public bool TryGrappleGround(NightPoint from, NightPoint direction, double min, double max, out NightPoint target, double? preferred = null)
        {
            target = from + direction * min;
            return true;
        }
    }

    private void Advance(int frames)
    {
        for (int i = 0; i < frames; i++)
            _trial.Step();
    }
}
