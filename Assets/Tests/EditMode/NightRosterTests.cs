using System.Linq;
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

    [TestCase(NightRole.Hunter, NightWeaponKind.Greatsword, 100)]
    [TestCase(NightRole.Rogue, NightWeaponKind.Dagger, 92)]
    [TestCase(NightRole.SmokeMage, NightWeaponKind.SmokeStaff, 84)]
    public void LoadoutMakesEachWeaponAvailableAndPreservesRoleOnReplay(NightRole role, NightWeaponKind kind, int hp)
    {
        Start(role);
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(kind));
        Assert.That(Run.Player.Hp, Is.EqualTo(hp));
        Assert.That(Run.Slots.Where(weapon => weapon != null).Select(weapon => weapon.Kind),
            Is.EquivalentTo(new[] { NightWeaponKind.Greatsword, NightWeaponKind.Dagger, NightWeaponKind.SmokeStaff }));
        Assert.That(_trial.SelectRole((NightRole)(((int)role + 1) % 3)), Is.False);

        var starter = Run.HeldWeapon;
        _trial.CycleWeapon(0);
        Assert.That(Run.HeldWeapon, Is.Not.SameAs(starter));
        var first = Run.HeldWeapon;
        _trial.CycleWeapon(0);
        Assert.That(Run.HeldWeapon, Is.Not.SameAs(first));
        _trial.CycleWeapon(1);
        Assert.That(Run.HeldWeapon, Is.SameAs(starter));

        _trial.TogglePause();
        _trial.MenuAction(NightMenuAction.Replay);
        Assert.That(Run.Role, Is.EqualTo(role));
        Assert.That(Run.HeldWeapon.Kind, Is.EqualTo(kind));
    }

    [TestCase(NightRole.Hunter, NightWeaponKind.Greatsword, 20)]
    [TestCase(NightRole.Rogue, NightWeaponKind.Greatsword, 17)]
    [TestCase(NightRole.SmokeMage, NightWeaponKind.Greatsword, 15)]
    [TestCase(NightRole.Hunter, NightWeaponKind.Dagger, 16)]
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

    [Test]
    public void PerfectDodgeStillFuelsStaffHeavy()
    {
        _trial.SelectRole(NightRole.SmokeMage);
        _trial.BeginRun(1634);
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
    public void FullSwordComboLeavesJustEnoughForOneDashAndRejectsTheFollowUp()
    {
        Start(NightRole.Hunter, 10000);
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
        _trial.PushAction(NightInputAction.Heavy);
        _trial.Step();
        Assert.That(Run.Player.Stamina, Is.EqualTo(36));
        Assert.That(Run.Player.Fp, Is.EqualTo(72));
        Advance(120);
        _trial.CycleWeapon(0);
        Assert.That(Run.Player.Fp, Is.EqualTo(72));
        _trial.PushAction(NightInputAction.Skill);
        _trial.Step();
        Assert.That(Run.Player.Fp, Is.EqualTo(60));
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
    }

    [Test]
    public void StaffCannotSpendStaminaWhenManaIsEmpty()
    {
        Start(NightRole.SmokeMage, 100000);
        for (int i = 0; i < 10; i++)
        {
            _trial.PushAction(NightInputAction.Heavy);
            Advance(130);
        }
        Assert.That(Run.Player.Fp, Is.Zero);
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
        _trial.PushAction(NightInputAction.Heavy);
        _trial.Step();
        Assert.That(Run.Player.ActionKind, Is.EqualTo(NightActionKind.None));
        Assert.That(Run.Player.Stamina, Is.EqualTo(54));
    }

    private void Start(NightRole role, int distance = 77, int offset = 0, bool stationaryEnemy = false)
    {
        _trial.SelectRole(role);
        _trial.SetArenaSpace(new TestArena(distance, offset, stationaryEnemy));
        _trial.BeginRun(1634);
        _trial.SetSticks(default, new NightPoint(1, 0));
    }

    private sealed class TestArena : INightArenaSpace
    {
        public NightPoint PlayerSpawn => default;
        public NightPoint EnemySpawn { get; }
        public NightPoint GatePosition => default;
        private readonly bool _stationaryEnemy;

        internal TestArena(int distance, int offset, bool stationaryEnemy)
        {
            EnemySpawn = new NightPoint(distance, offset);
            _stationaryEnemy = stationaryEnemy;
        }

        public NightPoint ResolveMove(NightPoint from, NightPoint delta) =>
            _stationaryEnemy && from.X == EnemySpawn.X && from.Y == EnemySpawn.Y ? from : from + delta;
        public NightPoint ClampDropPosition(NightPoint preferred) => preferred;
        public bool IsBulletInside(NightPoint position) => true;
        public double GroundHeight(NightPoint position) => 0;
        public bool IsProjectilePathClear(NightPoint from, NightPoint to, double height) => true;
    }

    private void Advance(int frames)
    {
        for (int i = 0; i < frames; i++)
            _trial.Step();
    }
}
