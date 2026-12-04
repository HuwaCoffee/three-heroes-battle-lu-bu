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
