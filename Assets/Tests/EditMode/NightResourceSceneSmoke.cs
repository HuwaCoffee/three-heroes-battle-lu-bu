using System.Collections;
using System.Collections.Generic;
using NightTrial;
using NightTrial.World3D;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class NightResourceSceneSmoke
{
    [UnityTest]
    public IEnumerator HallShowsHeroArtAndCanOpenTheSeparateExpeditionPreview()
    {
        const string saveKey = "NightTrial.PilgrimHall.v1";
        bool hadSave = PlayerPrefs.HasKey(saveKey);
        string saved = PlayerPrefs.GetString(saveKey);
        PlayerPrefs.DeleteKey(saveKey);
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/NightCampHall.unity");
            yield return new EnterPlayMode();
            yield return null;
            var hall = Object.FindFirstObjectByType<NightCampHallController>();
            var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            var avatar = GameObject.Find("英雄素材").GetComponent<SpriteRenderer>();
            OpenHallStation(hall, "Heroes");
            foreach (var (label, clip) in new[] { ("猎人", "hunter-idle"), ("骑士", "knight-idle"), ("盗贼", "rogue-idle") })
            {
                yield return null;
                ClickButton(root.Query<Button>().ToList().Find(button => button.text.StartsWith(label)));
                Assert.That(avatar.enabled, Is.True);
                Assert.That(avatar.sprite.name, Is.EqualTo(clip));
            }

            OpenHallStation(hall, "Targets");
            yield return null;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text == "素材预览出征"));
            yield return null;
            yield return null;
            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, Is.EqualTo("NightTrial3DArtPreview"));
            var player = Object.FindFirstObjectByType<NightPlayerController>();
            var playerSprite = player.GetComponentInChildren<SpriteRenderer>();
            Assert.That(playerSprite.sprite.name, Is.EqualTo("rogue-idle").Or.EqualTo("ZagreusIdle"));
            bool referenceActive = playerSprite.sprite.name == "ZagreusIdle";

            var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
            var expedition = trial.State.Expedition;
            typeof(NightExpedition).GetProperty(nameof(NightExpedition.Stage)).SetValue(expedition, NightExpeditionStage.FinalGate);
            typeof(NightActor).GetProperty(nameof(NightActor.Position)).SetValue(trial.State.Player, expedition.Gate);
            trial.Interact();
            yield return null;
            var boss = Object.FindFirstObjectByType<NightEnemyController>();
            Assert.That(boss.GetComponentInChildren<SpriteRenderer>().sprite.name, Does.StartWith("hydra-"));

            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var world = Object.FindFirstObjectByType<NightTrial3DController>();
            var drawWorld = typeof(NightTrial3DController).GetMethod("DrawWorld", flags);
            var attackFrames = new HashSet<Rect>();
            bool sawReferenceBow = false;
            trial.SetReferenceLightInput(held: true, released: false);
            trial.PushAction(NightInputAction.Light);
            for (int tick = 0; tick < 18; tick++)
            {
                trial.Step();
                drawWorld.Invoke(world, null);
                if (playerSprite.sprite.name == "rogue-light")
                    attackFrames.Add(playerSprite.sprite.rect);
                sawReferenceBow |= playerSprite.sprite.name == "ZagreusBowStart";
            }
            if (referenceActive)
                Assert.That(sawReferenceBow, Is.True);
            else
                Assert.That(attackFrames.Count, Is.GreaterThan(4), "The fallback bow must show draw and release frames.");
            yield return new ExitPlayMode();
        }
        finally
        {
            if (hadSave)
                PlayerPrefs.SetString(saveKey, saved);
            else
                PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }
    }

    [Test]
    public void OriginalFramesHoldForTheirAuthoredTicks()
    {
        int[] ends = { 2, 5, 6 };
        int[] frames = { 1, 6, 9 };
        Assert.That(NightHadesReferencePreview.FindFrame(ends, frames, false, 0), Is.EqualTo(1));
        Assert.That(NightHadesReferencePreview.FindFrame(ends, frames, false, 1), Is.EqualTo(1));
        Assert.That(NightHadesReferencePreview.FindFrame(ends, frames, false, 2), Is.EqualTo(6));
        Assert.That(NightHadesReferencePreview.FindFrame(ends, frames, false, 20), Is.EqualTo(9));
        Assert.That(NightHadesReferencePreview.FindFrame(ends, frames, true, 6), Is.EqualTo(1));
    }

    [UnityTest]
    public IEnumerator PreviewAttacksUseTheOriginalShieldBowAndSwordFrames()
    {
        string cache = System.Environment.GetEnvironmentVariable("HADES_REFERENCE_CACHE");
        if (string.IsNullOrEmpty(cache))
            Assert.Ignore("Set HADES_REFERENCE_CACHE to run the integration check with real decoded source frames.");

        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3DArtPreview.unity");
        yield return new EnterPlayMode();
        yield return null;
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginHallExpedition(new NightHallLaunch(new NightHallProfile { role = (int)NightRole.Knight }));
        var world = Object.FindFirstObjectByType<NightTrial3DController>();
        var player = Object.FindFirstObjectByType<NightPlayerController>();
        var sprite = player.GetComponentInChildren<SpriteRenderer>();
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var drawWorld = typeof(NightTrial3DController).GetMethod("DrawWorld", flags);
        var dispatch = typeof(NightTrial3DController).GetMethod("DispatchAttack", flags);
        drawWorld.Invoke(world, null);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusIdle"));

        dispatch.Invoke(world, new object[] { NightInputAction.Light });
        trial.Step();
        drawWorld.Invoke(world, null);
        Assert.That(trial.State.Player.ActionFrame, Is.Zero);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusSwordCharge1"));

        for (int step = 1; step <= 4; step++)
        {
            trial.Step();
            drawWorld.Invoke(world, null);
            Assert.That(sprite.sprite.name, Is.EqualTo(step < 4 ? "ZagreusSwordCharge1" : "ZagreusSwordAttack1"));
        }

        for (int step = 0; step < 10; step++)
            trial.Step();
        dispatch.Invoke(world, new object[] { NightInputAction.Light });
        trial.Step();
        drawWorld.Invoke(world, null);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusSwordCharge2"));
        for (int step = 0; step < 10; step++)
            trial.Step();
        drawWorld.Invoke(world, null);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusSwordAttack2"));
        for (int step = 0; step < 13; step++)
            trial.Step();
        dispatch.Invoke(world, new object[] { NightInputAction.Light });
        trial.Step();
        drawWorld.Invoke(world, null);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusSwordCharge3"));
        for (int step = 0; step < 18; step++)
            trial.Step();
        drawWorld.Invoke(world, null);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusSwordAttack3"));

        foreach (var (role, idle, attack) in new[]
                 {
                     (NightRole.Hunter, "ZagreusShieldIdle", "ZagreusShieldPunch"),
                     (NightRole.Rogue, "ZagreusIdle", "ZagreusBowStart")
                 })
        {
            trial.State.Phase = NightPhase.Title;
            trial.BeginHallExpedition(new NightHallLaunch(new NightHallProfile { role = (int)role }));
            drawWorld.Invoke(world, null);
            Assert.That(sprite.sprite.name, Is.EqualTo(idle));
            if (role == NightRole.Rogue)
            {
                Assert.That(trial.State.UsesReferenceBow, Is.True);
                trial.SetReferenceLightInput(held: true, released: false);
            }
            dispatch.Invoke(world, new object[] { NightInputAction.Light });
            trial.Step();
            drawWorld.Invoke(world, null);
            Assert.That(sprite.sprite.name, Is.EqualTo(attack));
            if (role == NightRole.Rogue)
            {
                for (int step = 0; step < 7; step++)
                    trial.Step();
                trial.SetReferenceLightInput(held: false, released: true);
                trial.Step();
                drawWorld.Invoke(world, null);
                Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusBowFire"));
                Assert.That(trial.State.RoleEffects.Bolts.Count, Is.EqualTo(1));
            }
        }

        foreach (var (role, strike) in new[]
                 {
                     (NightRole.Knight, "ZagreusDashAttack"),
                     (NightRole.Hunter, "ZagreusShieldPunchFast")
                 })
        {
            trial.State.Phase = NightPhase.Title;
            trial.BeginHallExpedition(new NightHallLaunch(new NightHallProfile { role = (int)role }));
            drawWorld.Invoke(world, null);
            dispatch.Invoke(world, new object[] { NightInputAction.Dash });
            trial.Step();
            drawWorld.Invoke(world, null);
            Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusDash"));
            dispatch.Invoke(world, new object[] { NightInputAction.Light });
            trial.Step();
            drawWorld.Invoke(world, null);
            Assert.That(sprite.sprite.name, Is.EqualTo(strike));
            Assert.That(trial.State.Player.Action.Fire, Is.True);
        }

        trial.State.Phase = NightPhase.Title;
        trial.BeginHallExpedition(new NightHallLaunch(new NightHallProfile { role = (int)NightRole.Rogue }));
        trial.SetReferenceLightInput(held: true, released: false);
        dispatch.Invoke(world, new object[] { NightInputAction.Light });
        trial.Step();
        drawWorld.Invoke(world, null);
        trial.SetReferenceLightInput(held: false, released: true);
        trial.Step();
        drawWorld.Invoke(world, null);
        Assert.That(sprite.sprite.name, Is.EqualTo("ZagreusBowStartCancel"));
        Assert.That(trial.State.RoleEffects.Bolts, Is.Empty);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ArtPreviewOffersOnlyHeroesWithSpritesAndKeepsTheHallHero()
    {
        const string saveKey = "NightTrial.PilgrimHall.v1";
        bool hadSave = PlayerPrefs.HasKey(saveKey);
        string saved = PlayerPrefs.GetString(saveKey);
        PlayerPrefs.SetString(saveKey, "{\"role\":4,\"target\":0,\"equipped\":[-1,-1,-1,-1,-1]}");
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/NightCampHall.unity");
            yield return new EnterPlayMode();
            yield return null;
            var hall = Object.FindFirstObjectByType<NightCampHallController>();
            var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            OpenHallStation(hall, "Targets");
            yield return null;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text == "素材预览出征"));
            yield return null;

            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, Is.EqualTo("NightCampHall"));
            Assert.That(root.Q<Button>("preview-role-Hunter"), Is.Not.Null);
            Assert.That(root.Q<Button>("preview-role-Rogue"), Is.Not.Null);
            Assert.That(root.Q<Button>("preview-role-SmokeMage"), Is.Null);
            Assert.That(root.Q<Button>("preview-role-Bard"), Is.Null);
            ClickButton(root.Q<Button>("preview-role-Knight"));
            yield return null;
            yield return null;

            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, Is.EqualTo("NightTrial3DArtPreview"));
            var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
            Assert.That(trial.State.Role, Is.EqualTo(NightRole.Knight));
            Assert.That(trial.IsRoleAvailable(NightRole.Bard), Is.False);
            Assert.That(trial.IsRoleAvailable(NightRole.SmokeMage), Is.False);
            Assert.That(NightHallProfile.Load().role, Is.EqualTo((int)NightRole.Bard));
            var preview = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            Assert.That(preview.Q<Button>("role-Knight"), Is.Not.Null);
            Assert.That(preview.Q<Button>("role-Bard"), Is.Null);
            Assert.That(preview.Q<Button>("role-SmokeMage"), Is.Null);
            yield return new ExitPlayMode();
        }
        finally
        {
            if (hadSave)
                PlayerPrefs.SetString(saveKey, saved);
            else
                PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator HallCanChooseAHeroEquipARelicSetATargetAndReturnFromSettlement()
    {
        const string saveKey = "NightTrial.PilgrimHall.v1";
        bool hadSave = PlayerPrefs.HasKey(saveKey);
        string saved = PlayerPrefs.GetString(saveKey);
        PlayerPrefs.DeleteKey(saveKey);
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/NightCampHall.unity");
            yield return new EnterPlayMode();
            yield return null;
            var hall = Object.FindFirstObjectByType<NightCampHallController>();
            Assert.That(hall, Is.Not.Null);
            Assert.That(GameObject.Find("出征长案"), Is.Not.Null);
            Assert.That(GameObject.Find("遗物格"), Is.Not.Null);
            Assert.That(GameObject.Find("英魂壁"), Is.Not.Null);
            var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            OpenHallStation(hall, "Heroes");
            yield return null;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text.StartsWith("骑士")));
            OpenHallStation(hall, "Relics");
            yield return null;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text.StartsWith("护心铜叶")));
            OpenHallStation(hall, "Targets");
            yield return null;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text == "选择铁门掌闸人"));
            yield return null;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text == "开始出征"));
            yield return null;
            yield return null;

            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, Is.EqualTo("NightTrial3D"));
            var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
            Assert.That(trial.State.Role, Is.EqualTo(NightRole.Knight));
            Assert.That(trial.State.Expedition.Target, Is.EqualTo(NightTarget.IronGatekeeper));
            Assert.That(trial.State.Player.Hp, Is.EqualTo(112));
            Assert.That(trial.State.BoonExpedition, Is.True);
            Assert.That(trial.State.Expedition.Camps.Count, Is.GreaterThan(1));
            var ui = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            Assert.That(ui.Q("boon-loadout").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

            var expedition = trial.State.Expedition;
            var stage = typeof(NightExpedition).GetProperty(nameof(NightExpedition.Stage));
            stage.SetValue(expedition, NightExpeditionStage.FinalGate);
            var player = trial.State.Player;
            typeof(NightActor).GetProperty(nameof(NightActor.Position)).SetValue(player, expedition.Gate);
            trial.Interact();
            Assert.That(trial.State.Enemy.Name, Is.EqualTo("铁门掌闸人"));
            var hp = typeof(NightActor).GetProperty(nameof(NightActor.Hp));
            hp.SetValue(player, 0);
            trial.Step();
            hp.SetValue(player, 0);
            trial.Step();
            Assert.That(trial.State.Phase, Is.EqualTo(NightPhase.Lost));
            Assert.That(trial.State.SettlementMarks, Is.EqualTo(1));
            Assert.That(PlayerPrefs.GetString(saveKey), Does.Contain("\"marks\":1"));

            yield return null;
            yield return null;
            var expeditionRoot = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            var home = expeditionRoot.Query<Button>().ToList().Find(button => button.text == "回巡灯堂");
            Assert.That(expeditionRoot.Q<ScrollView>("dialog").contentViewport.worldBound.Contains(home.worldBound.center), Is.True);
            ClickButton(home);
            yield return null;
            Assert.That(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name, Is.EqualTo("NightCampHall"));
            yield return new ExitPlayMode();
        }
        finally
        {
            if (hadSave)
                PlayerPrefs.SetString(saveKey, saved);
            else
                PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator DebugPanelAdvancesTheExpeditionAndKeepsSettlementOutOfTheProfile()
    {
        const string saveKey = "NightTrial.PilgrimHall.v1";
        const string testProfile = "{\"marks\":6,\"role\":3,\"target\":1,\"equipped\":[-1,-1,-1,0,-1]}";
        bool hadSave = PlayerPrefs.HasKey(saveKey);
        string saved = PlayerPrefs.GetString(saveKey);
        PlayerPrefs.SetString(saveKey, testProfile);
        try
        {
            EditorSceneManager.OpenScene("Assets/Scenes/NightCampHall.unity");
            yield return new EnterPlayMode();
            yield return null;
            var hall = Object.FindFirstObjectByType<NightCampHallController>();
            OpenHallStation(hall, "Targets");
            yield return null;
            var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            ClickButton(root.Query<Button>().ToList().Find(button => button.text == "开始出征"));
            yield return null;
            yield return null;

            var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
            var run = trial.State;
            var expedition = run.Expedition;
            root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
            ClickButton(root.Q<Button>("debug-toggle"));
            yield return null;
            var overlay = root.Q("debug-overlay");
            Assert.That(overlay.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            var seedField = root.Q<TextField>("debug-seed");
            var restart = root.Q<Button>("debug-restart");
            string seed = seedField.value;
            seedField.value = "4294967296";
            Assert.That(restart.enabledSelf, Is.False);
            seedField.value = seed;
            Assert.That(restart.enabledSelf, Is.True);
            ClickButton(restart);
            yield return null;
            Assert.That(trial.State, Is.Not.SameAs(run));
            Assert.That(trial.State.Role, Is.EqualTo(NightRole.Knight));
            Assert.That(trial.State.Player.Hp, Is.EqualTo(112));
            Assert.That(trial.State.Expedition.Target, Is.EqualTo(NightTarget.IronGatekeeper));
            Assert.That(trial.State.Expedition.Camps[0].Position, Is.EqualTo(expedition.Camps[0].Position));
            run = trial.State;
            expedition = run.Expedition;
            ClickButton(root.Q<Button>("debug-toggle"));
            yield return null;
            Assert.That(seedField.value, Is.EqualTo(seed));
            int frame = run.Frame;
            yield return null;
            Assert.That(run.Frame, Is.EqualTo(frame));
            ClickButton(root.Q<Button>("debug-speed-4"));
            yield return null;
            Assert.That(overlay.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(root.Q<Button>("debug-toggle").text, Does.EndWith("×4"));
            ClickButton(root.Q<Button>("debug-toggle"));
            yield return null;

            Assert.That(run.BoonExpedition, Is.True);
            Assert.That(root.Q<Button>("debug-max-level").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(root.Q<Button>("debug-experience").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(run.Level, Is.EqualTo(1));
            Assert.That(run.Experience, Is.Zero);
            var scroll = overlay.Q<ScrollView>(className: "debug-body");
            var defeat = root.Q<Button>("debug-defeat");
            scroll.ScrollTo(defeat);
            yield return null;
            ClickButton(defeat);
            Assert.That(run.Level, Is.EqualTo(1));
            Assert.That(System.Linq.Enumerable.Any(run.Loot, item => item.Kind == NightLootKind.LostExperience), Is.False);
            var reward = root.Q<Button>("debug-reward");
            scroll.ScrollTo(reward);
            yield return null;
            ClickButton(reward);
            Assert.That(System.Linq.Enumerable.Any(run.Loot, item => item.Kind == NightLootKind.Boon), Is.True);

            var firstNight = root.Q<Button>("debug-night-one");
            scroll.ScrollTo(firstNight);
            yield return null;
            ClickButton(firstNight);
            Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.NightBoss));
            Assert.That(expedition.Day, Is.EqualTo(1));
            ClickButton(root.Q<Button>("debug-clear"));
            Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.Daylight));
            Assert.That(expedition.Day, Is.EqualTo(2));
            ClickButton(root.Q<Button>("debug-night-two"));
            Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.NightBoss));
            yield return null;
            Assert.That(Object.FindObjectsByType<NightEnemyController>(FindObjectsInactive.Exclude,
                FindObjectsSortMode.None), Has.Length.EqualTo(2));
            var primaryBoss = root.Q("boss-primary");
            var secondaryBoss = root.Q("boss-secondary");
            Assert.That(secondaryBoss.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(primaryBoss.Q<Label>("boss-name").text, Is.EqualTo("巡夜掌闸人"));
            Assert.That(secondaryBoss.Q<Label>("boss-name").text, Is.EqualTo("暮潮鸣卫"));

            typeof(NightEnemy).GetProperty(nameof(NightEnemy.Hp)).SetValue(run.Enemies[0], 0);
            yield return null;
            Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.NightBoss));
            Assert.That(primaryBoss.Q<Label>("boss-status").text, Is.EqualTo("已击败"));
            Assert.That(secondaryBoss.Q("boss-fill").style.scale.value.value.x, Is.GreaterThan(0));
            ClickButton(root.Q<Button>("debug-clear"));
            Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalGate));
            yield return null;
            Assert.That(root.Q("boss-hud").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            ClickButton(root.Q<Button>("debug-final"));
            Assert.That(expedition.Stage, Is.EqualTo(NightExpeditionStage.FinalBoss));
            yield return null;
            var gate = Object.FindFirstObjectByType<NightGateController>(FindObjectsInactive.Include);
            Assert.That(gate.gameObject.activeSelf, Is.False);
            ClickButton(root.Q<Button>("debug-clear"));
            Assert.That(run.Phase, Is.EqualTo(NightPhase.Won));
            Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.Result));
            Assert.That(run.SettlementMarks, Is.Zero);
            Assert.That(PlayerPrefs.GetString(saveKey), Is.EqualTo(testProfile));
            yield return null;
            Assert.That(overlay.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(root.Q<Label>("result-settlement").text, Does.Contain("调试局"));
            Assert.That(root.Q<Label>("result-seed").text, Does.EndWith(seed));
            yield return new ExitPlayMode();
        }
        finally
        {
            if (hadSave)
                PlayerPrefs.SetString(saveKey, saved);
            else
                PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }
    }

    [UnityTest]
    public IEnumerator ExpeditionMapKeepsTimeRunningAndTracksUnclaimedCampRewards()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginExpedition(1634);
        yield return null;
        yield return null;

        var run = trial.State;
        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        var terrain = Object.FindFirstObjectByType<NightTerrainController>();
        var overlay = root.Q("expedition-map-overlay");
        var surface = root.Q("expedition-map-surface");
        var mapButton = root.Q<Button>("expedition-map-toggle");
        var camp = run.Expedition.Camps[0];
        Assert.That(mapButton.enabledInHierarchy, Is.True);
        ClickButton(mapButton);
        yield return null;
        Assert.That(overlay.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
        var nextCircle = root.Q<Label>("legend-next");
        Assert.That(nextCircle.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        int frame = run.Frame;
        yield return null;
        yield return null;
        Assert.That(run.Frame, Is.GreaterThan(frame));

        PointTo(camp.Position);
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.StartWith("废村"));
        ClickButton(root.Q<Button>("expedition-map-close"));
        yield return null;
        Assert.That(root.Q<Label>("expedition-direction").text, Does.StartWith("废村"));

        ClickButton(mapButton);
        yield return null;
        var position = typeof(NightActor).GetProperty(nameof(NightActor.Position));
        position.SetValue(run.Player, camp.Position);
        trial.Step();
        yield return null;
        Assert.That(run.Phase, Is.EqualTo(NightPhase.Fight));
        Assert.That(overlay.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
        Assert.That(mapButton.enabledInHierarchy, Is.True);

        var hp = typeof(NightActor).GetProperty(nameof(NightActor.Hp));
        foreach (var enemy in camp.Enemies)
            hp.SetValue(enemy, 0);
        trial.Step();
        yield return null;
        Assert.That(camp.Cleared, Is.True);
        Assert.That(root.Q<Label>("expedition-direction").text, Does.Contain("在地图选择目的地"));
        var orb = System.Linq.Enumerable.Single(run.Loot, item => item.Kind == NightLootKind.Orb);
        yield return null;
        ClickButton(root.Q<Button>("expedition-find-supply"));
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.Contain("药瓶上限 +1"));
        ClickButton(root.Q<Button>("expedition-find-elite"));
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.Contain("紫色奖励"));
        PointTo(orb.Position);
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.StartWith("待领取的奖励"));
        ClickButton(root.Q<Button>("expedition-map-clear"));
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.Contain("左键标记"));
        ClickButton(root.Q<Button>("expedition-map-close"));
        var stage = typeof(NightExpedition).GetProperty(nameof(NightExpedition.Stage));
        stage.SetValue(run.Expedition, NightExpeditionStage.Closing);
        position.SetValue(run.Player, run.Expedition.Center + new NightPoint(run.Expedition.Radius + 120, 0));
        trial.Step();
        yield return null;
        Assert.That(root.Q<Label>("expedition-direction").text, Does.StartWith("返回安全区"));
        ClickButton(mapButton);
        yield return null;
        Assert.That(nextCircle.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var frames = typeof(NightExpedition).GetField("Frames", hidden);
        int duration = (int)typeof(NightExpedition).GetProperty("PhaseFrames", hidden).GetValue(run.Expedition);
        frames.SetValue(run.Expedition, (duration + 3) / 4);
        yield return null;
        Assert.That(nextCircle.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
        Assert.That(root.Q<Label>("expedition-direction").text, Does.StartWith("返回安全区"));
        stage.SetValue(run.Expedition, NightExpeditionStage.Respite);
        frames.SetValue(run.Expedition, 0);
        yield return null;
        Assert.That(nextCircle.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

        var elite = System.Linq.Enumerable.First(run.Expedition.Camps, site => site.Day == 1 && site.IsElite);
        foreach (var remaining in new[] { run.Expedition.Camps[1], elite })
            foreach (var enemy in remaining.Enemies)
                hp.SetValue(enemy, 0);
        trial.Step();
        ClickButton(root.Q<Button>("expedition-map-close"));
        yield return null;
        Assert.That(root.Q<Button>("expedition-rally"), Is.Null);
        trial.NextRound();
        Assert.That(run.Expedition.Stage, Is.EqualTo(NightExpeditionStage.Respite));
        yield return new ExitPlayMode();

        void PointTo(NightPoint point)
        {
            var grid = terrain.Grid;
            float scale = Mathf.Min(surface.worldBound.width / grid.Size.x, surface.worldBound.height / grid.Size.z);
            var focus = terrain.WorldToLogic(grid.Origin + grid.Size * .5f);
            var offset = point - focus;
            var click = surface.worldBound.center +
                new Vector2((float)offset.X, (float)offset.Y) * (scale / terrain.Config.LogicUnitsPerMeter);
            var mouse = new Event { type = EventType.MouseDown, button = 0, mousePosition = click };
            using var pointer = PointerDownEvent.GetPooled(mouse);
            surface.SendEvent(pointer);
        }
    }

    [UnityTest]
    public IEnumerator ExpeditionChestsAndAnvilsLinkMapAndWeaponUpgrade()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginExpedition(1634);
        yield return null;
        yield return null;
        var run = trial.State;
        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        Assert.That(GameObject.Find("废墟断柱"), Is.Not.Null);
        Assert.That(GameObject.Find("锻造台"), Is.Not.Null);

        ClickButton(root.Q<Button>("expedition-map-toggle"));
        yield return null;
        var tileMap = root.Q<Image>("expedition-terrain-image");
        float originalWidth = tileMap.resolvedStyle.width;
        ClickButton(root.Q<Button>("expedition-zoom-in"));
        yield return null;
        Assert.That(tileMap.resolvedStyle.width, Is.GreaterThan(originalWidth * 1.8f));
        ClickButton(root.Q<Button>("expedition-zoom-out"));
        yield return null;
        Assert.That(tileMap.resolvedStyle.width, Is.EqualTo(originalWidth).Within(.5f));
        ClickButton(root.Q<Button>("expedition-find-chest"));
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.Contain("废墟宝箱").And.Contain("步行约"));
        ClickButton(root.Q<Button>("expedition-find-stone"));
        Assert.That(root.Q<Label>("expedition-map-status").text, Does.Contain("遗弃矿道").And.Contain("锻造石"));
        ClickButton(root.Q<Button>("expedition-map-close"));
        yield return null;

        var chest = System.Linq.Enumerable.First(run.Loot, item => item.Kind == NightLootKind.StoneChest);
        var anvil = System.Linq.Enumerable.First(run.Loot, item => item.Kind == NightLootKind.Anvil);
        var position = typeof(NightActor).GetProperty(nameof(NightActor.Position));
        position.SetValue(run.Player, anvil.Position);
        trial.Step();
        yield return null;
        ClickButton(root.Q<Button>("nearby-action"));
        yield return null;
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.Smithing));
        Assert.That(root.Q<Button>("confirm-smithing").enabledSelf, Is.False);
        trial.MenuAction(NightMenuAction.Back);

        position.SetValue(run.Player, chest.Position);
        trial.Step();
        yield return null;
        Assert.That(run.Phase, Is.EqualTo(NightPhase.Rest));
        Assert.That(root.Q<Label>("nearby-label").text, Is.EqualTo("遗弃矿道"));
        ClickButton(root.Q<Button>("nearby-action"));
        yield return null;
        Assert.That(chest.ChestOpened, Is.True);
        ClickButton(root.Q<Button>("nearby-action"));
        yield return null;
        Assert.That(run.SmithingStones, Is.EqualTo(1));
        Assert.That(System.Linq.Enumerable.Any(run.Loot, item => item.Kind == NightLootKind.SmithingStone), Is.False);

        var original = run.HeldWeapon;
        position.SetValue(run.Player, anvil.Position);
        trial.Step();
        yield return null;
        ClickButton(root.Q<Button>("nearby-action"));
        yield return null;
        var confirm = root.Q<Button>("confirm-smithing");
        Assert.That(confirm.enabledSelf, Is.True);
        ClickButton(confirm);
        Assert.That(run.HeldWeapon.Id, Is.EqualTo(original.Id));
        Assert.That(run.HeldWeapon.Kind, Is.EqualTo(original.Kind));
        Assert.That(run.HeldWeapon.Affixes, Is.EqualTo(original.Affixes));
        Assert.That(run.HeldWeapon.Tier, Is.EqualTo(NightTier.Blue));
        Assert.That(run.SmithingStones, Is.Zero);
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.None));

        var gaol = System.Linq.Enumerable.Single(run.Expedition.Camps, site => site.IsGaol);
        position.SetValue(run.Player, gaol.Position);
        trial.Step();
        trial.Interact();
        Assert.That(gaol.IsSealed, Is.True);
        Assert.That(run.Phase, Is.EqualTo(NightPhase.Rest));
        var keyChest = System.Linq.Enumerable.First(run.Loot, item => item.Kind == NightLootKind.TreasureChest);
        position.SetValue(run.Player, keyChest.Position);
        trial.Step();
        trial.Interact();
        Assert.That(keyChest.ChestOpened, Is.True);
        position.SetValue(run.Player, gaol.Position);
        trial.Step();
        trial.Interact();
        Assert.That(gaol.IsSealed, Is.False);
        Assert.That(run.Phase, Is.EqualTo(NightPhase.Fight));
        Assert.That(System.Linq.Enumerable.Single(run.Enemies).Name, Is.EqualTo("缚灯狱卒"));
        yield return new ExitPlayMode();
    }

    private static void OpenHallStation(NightCampHallController hall, string name)
    {
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var open = typeof(NightCampHallController).GetMethod("Open", flags);
        var station = System.Enum.Parse(open.GetParameters()[0].ParameterType, name);
        open.Invoke(hall, new[] { station });
    }

    [UnityTest]
    public IEnumerator NightTrial3DStartButtonOpensAnExpeditionOnTheActualTerrain()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        ClickButton(root.Q<Button>("start"));
        yield return null;
        yield return null;

        var expedition = trial.State.Expedition;
        Assert.That(expedition, Is.Not.Null);
        Assert.That(System.Linq.Enumerable.Count(expedition.Camps, camp => !camp.IsGaol), Is.EqualTo(18));
        Assert.That(trial.State.Phase, Is.EqualTo(NightPhase.Rest));
        Assert.That(root.Q("expedition-panel").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
        Assert.That(root.Q("expedition-map").resolvedStyle.height, Is.GreaterThan(30f));
        Assert.That(GameObject.Find("神明试炼祭坛"), Is.Not.Null);

        var firstCamp = expedition.Camps[0];
        var enemyView = GameObject.Find("营地敌人 1");
        Assert.That(enemyView, Is.Not.Null);
        Assert.That(trial.State.Enemies, Is.Empty);
        Assert.That(firstCamp.Enemies[0].Mode, Is.EqualTo(NightEnemyMode.Guard));
        Vector3 post = enemyView.transform.position;
        Assert.That(root.Q("expedition-wallet").ClassListContains("hidden"), Is.True);
        Assert.That(trial.State.Experience, Is.Zero);
        Assert.That(root.Q("dash-state").ClassListContains("hidden"), Is.True);
        ClickButton(root.Q<Button>("expedition-map-toggle"));
        yield return null;
        Assert.That(root.Q("expedition-map-overlay").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
        Assert.That(root.Q<Button>("expedition-find-god-0"), Is.Not.Null);
        Assert.That(root.Q<Button>("expedition-find-beacon").enabledSelf, Is.True);
        Assert.That(root.Q<Button>("expedition-find-chest").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        ClickButton(root.Q<Button>("expedition-map-toggle"));
        yield return null;

        var position = typeof(NightActor).GetProperty(nameof(NightActor.Position));
        position.SetValue(trial.State.Player, firstCamp.Position);
        trial.Step();
        yield return null;
        Assert.That(trial.State.Enemies.Count, Is.EqualTo(3));
        Assert.That(trial.State.Enemies[0], Is.SameAs(firstCamp.Enemies[0]));
        Assert.That(GameObject.Find("营地敌人 1"), Is.SameAs(enemyView));
        Assert.That(Vector3.Distance(enemyView.transform.position, post), Is.LessThan(.02f));
        Assert.That(GameObject.Find("营地敌人 3"), Is.Not.Null);

        var hp = typeof(NightActor).GetProperty(nameof(NightActor.Hp));
        hp.SetValue(firstCamp.Enemies[0], 0);
        trial.Step();
        yield return null;
        Assert.That(trial.State.Experience, Is.Zero);
        for (int i = 1; i < firstCamp.Enemies.Count; i++)
            hp.SetValue(firstCamp.Enemies[i], 0);
        trial.Step();
        yield return null;
        Assert.That(trial.State.Experience, Is.Zero);
        Assert.That(root.Q<Label>("nearby-detail").text, Does.Contain("选择一项赐福"));

        trial.Interact();
        yield return null;
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.Boon));
        Assert.That(root.Q<Button>("boon-choice-2"), Is.Not.Null);
        ClickButton(root.Q<Button>("boon-choice-0"));
        yield return null;
        Assert.That(trial.State.Boons.Revision, Is.EqualTo(1));
        Assert.That(trial.State.Level, Is.EqualTo(1));
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.None));
        yield return new ExitPlayMode();
    }
    [UnityTest]
    public IEnumerator JumpRaisesPlayerWithoutRaisingCameraInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginRun(1634);
        yield return null;
        yield return null;

        var player = Object.FindFirstObjectByType<NightPlayerController>().transform;
        var camera = Object.FindFirstObjectByType<NightCameraController>().transform;
        float startingPlayerHeight = player.position.y;
        float startingCameraHeight = camera.position.y;
        float highestPlayerHeight = startingPlayerHeight;
        float largestCameraChange = 0;

        trial.PushAction(NightInputAction.Jump);
        for (int frame = 0; frame < 26; frame++)
        {
            yield return null;
            highestPlayerHeight = Mathf.Max(highestPlayerHeight, player.position.y);
            largestCameraChange = Mathf.Max(largestCameraChange, Mathf.Abs(camera.position.y - startingCameraHeight));
            trial.Step();
        }

        Assert.That(highestPlayerHeight - startingPlayerHeight, Is.GreaterThan(.35f));
        Assert.That(largestCameraChange, Is.LessThan(.01f));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator StaffHeavyUpdatesBothHudMetersInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        Assert.IsTrue(trial.SelectRole(NightRole.SmokeMage));
        trial.BeginRun(1634);
        trial.CycleWeapon(0);
        trial.CycleWeapon(0);
        trial.PushAction(NightInputAction.Heavy);
        trial.Step();
        for (int i = 0; i < 3; i++)
            yield return null;
        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        Assert.That(root.Q("stamina-fill").style.scale.value.value.x, Is.EqualTo(36f / 54f).Within(.0001f));
        Assert.That(root.Q("fp-fill").style.scale.value.value.x, Is.EqualTo(72f / 80f).Within(.0001f));
        Assert.That(root.Q("hp-text"), Is.Null);
        Assert.That(root.Q("stamina-value"), Is.Null);
        Assert.That(root.Q("fp-value"), Is.Null);
        Assert.That(root.Q("combat-resources").ClassListContains("hidden"), Is.False);
        var healthTrack = root.Q("hp-track");
        var manaTrack = root.Q("fp-track");
        var staminaTrack = root.Q("stamina-track");
        Assert.That(healthTrack.resolvedStyle.width, Is.GreaterThan(staminaTrack.resolvedStyle.width));
        Assert.That(staminaTrack.resolvedStyle.width, Is.GreaterThan(manaTrack.resolvedStyle.width));
        Assert.That(healthTrack.resolvedStyle.height, Is.EqualTo(manaTrack.resolvedStyle.height).Within(.01f));
        Assert.That(healthTrack.resolvedStyle.height, Is.EqualTo(staminaTrack.resolvedStyle.height).Within(.01f));
        Assert.That(root.Q<Label>("player-level").text, Is.EqualTo("1"));
        Assert.That(root.Q("level-badge").worldBound.xMax, Is.LessThan(healthTrack.worldBound.xMin));
        Assert.That(healthTrack.worldBound.xMin, Is.EqualTo(manaTrack.worldBound.xMin).Within(1f));
        Assert.That(root.Q("pockets").worldBound.yMin, Is.GreaterThanOrEqualTo(staminaTrack.worldBound.yMax));
        Assert.That(root.Q("player-hud").Contains(root.Q("round-title")), Is.True);
        Assert.That(root.Q("equipment-hud").Contains(root.Q("open-bag")), Is.True);
        Assert.That(root.Q("equipment-hud").Contains(root.Q("held-name")), Is.True);
        Assert.That(root.Q("held-tier").style.backgroundImage.value.texture, Is.Not.Null);
        var equippedSlot = root.Q($"slot-{trial.State.Held}");
        Assert.That(equippedSlot.style.backgroundImage.value.texture, Is.SameAs(root.Q("held-tier").style.backgroundImage.value.texture));
        Assert.That(equippedSlot.ClassListContains("active"), Is.True);
        float centerX = root.Q("ability-hud").worldBound.center.x;
        Assert.That(root.Q("skill-meter").worldBound.center.x, Is.LessThan(centerX));
        Assert.That(root.Q("art-meter").worldBound.center.x, Is.GreaterThan(centerX));
        foreach (string name in new[] { "skill-orb", "art-orb" })
        {
            var orb = root.Q(name);
            Assert.That(orb.resolvedStyle.width, Is.EqualTo(orb.resolvedStyle.height).Within(.01f));
            Assert.That(orb.resolvedStyle.width, Is.GreaterThan(40));
        }

        float fullTrackWidth = healthTrack.resolvedStyle.width;
        int hp = trial.State.Player.Hp;
        typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(trial.State.Player, hp / 2);
        yield return null;
        yield return null;
        Assert.That(healthTrack.resolvedStyle.width, Is.EqualTo(fullTrackWidth).Within(.01f));
        Assert.That(root.Q("hp-fill").style.scale.value.value.x, Is.EqualTo(.5f).Within(.0001f));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator BagTabsShowExactResourcesAndKeepTheBucklerOutOfPause()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        Assert.That(trial.SelectRole(NightRole.Knight), Is.True);
        trial.BeginRun(1634);
        typeof(NightActor).GetProperty(nameof(NightActor.Hp)).SetValue(trial.State.Enemy, 0);
        trial.Step();
        trial.TogglePause();
        yield return null;
        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        foreach (var button in root.Q("dialog-content").Query<Button>().ToList())
            Assert.That(button.text, Does.Not.Contain("小圆盾"));

        trial.MenuAction(NightMenuAction.ToggleBuckler);
        Assert.That(trial.State.Offhand, Is.EqualTo(NightOffhand.Buckler));
        trial.OpenBag();
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.Pause));
        trial.MenuAction(NightMenuAction.Continue);
        trial.OpenBag();
        yield return null;
        yield return null;
        Assert.That(root.Q<Button>("bag-buckler"), Is.Not.Null);
        ClickButton(root.Q<Button>("bag-status-tab"));
        yield return null;
        Assert.That(root.Q<Label>("status-hp").text, Is.EqualTo($"{trial.State.Player.Hp} / {trial.State.Player.Hp}"));
        Assert.That(root.Q<Label>("status-fp").text, Is.EqualTo($"{trial.State.Player.Fp} / {trial.State.Player.Fp}"));
        Assert.That(root.Q<Label>("status-stamina").text,
            Is.EqualTo($"{trial.State.Player.Stamina} / {trial.State.Player.Stamina}"));
        Assert.That(root.Q<Button>("bag-buckler"), Is.Null);

        ClickButton(root.Q<Button>("bag-equipment-tab"));
        yield return null;
        trial.MenuAction(NightMenuAction.ToggleBuckler);
        yield return null;
        Assert.That(trial.State.Offhand, Is.EqualTo(NightOffhand.None));
        Assert.That(root.Q<Button>("bag-buckler").text, Is.EqualTo("装备小圆盾"));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PauseOffersContinueEndGameAndWorkingSettings()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginRun(1634);
        trial.TogglePause();
        yield return null;
        yield return null;

        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        var dialog = root.Q("dialog-content");
        var buttons = dialog.Query<Button>().ToList();
        Assert.That(buttons.ConvertAll(button => button.text), Is.EqualTo(new[] { "继续游戏", "结束游戏", "设置" }));
        ClickButton(buttons[2]);
        yield return null;
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.Settings));
        var sound = dialog.Q<Button>("settings-sound");
        string original = sound.text;
        ClickButton(sound);
        yield return null;
        Assert.That(sound.text, Is.Not.EqualTo(original));
        trial.MenuAction(NightMenuAction.Back);
        yield return null;

        ClickButton(dialog.Query<Button>().ToList().Find(button => button.text == "结束游戏"));
        yield return null;
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.EndRun));
        Assert.That(trial.State.Phase, Is.EqualTo(NightPhase.Fight));
        ClickButton(dialog.Query<Button>().ToList().Find(button => button.text == "确认结束"));
        yield return null;
        Assert.That(trial.State.Phase, Is.EqualTo(NightPhase.Title));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator KnightShowsItsOwnModelWithBucklerAndAbilityLabelsInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        yield return null;
        Assert.That(GameObject.Find("Rounded helmet"), Is.Not.Null);
        Assert.That(GameObject.Find("Knight hinged visor"), Is.Null);
        Assert.That(trial.SelectRole(NightRole.Knight), Is.True);
        trial.BeginRun(1634);
        yield return null;
        yield return null;

        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        Assert.That(root.Q<Label>("player-name").text, Is.EqualTo("骑士"));
        Assert.That(root.Q<Label>("skill-name").text, Is.EqualTo("钩索"));
        Assert.That(root.Q<Label>("art-name").text, Is.EqualTo("火焰爆轰"));
        Assert.That(root.Q<Label>("last-stand-status").text, Is.EqualTo("护命就绪"));
        Assert.That(GameObject.Find("Rounded helmet"), Is.Null);
        var knight = GameObject.Find("骑士 · 低模").transform;
        Assert.That(knight.Find("Body/Hips/Chest/Hood/Knight hinged visor").GetComponent<MeshFilter>().sharedMesh, Is.Not.Null);
        var shield = knight.Find("Body/Left arm end/小圆盾");
        Assert.That(shield.gameObject.activeInHierarchy, Is.True);
        trial.ToggleBuckler();
        yield return null;
        yield return null;
        Assert.That(shield.gameObject.activeInHierarchy, Is.False);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator GameplayButtonsStayUnfocusedInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginRun(1634);
        yield return null;
        yield return null;

        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        var panel = root.panel;
        foreach (string name in new[] { "sound", "pause", "help-toggle", "open-bag", "next-round", "nearby-action", "start" })
        {
            var button = root.Q<Button>(name);
            Assert.That(button, Is.Not.Null, name);
            Assert.That(button.focusable, Is.False, name);
        }

        var roleButtons = root.Query<Button>(className: "role-option").ToList();
        Assert.That(roleButtons, Is.Not.Empty);
        foreach (var button in roleButtons)
            Assert.That(button.focusable, Is.False, button.name);

        var focus = panel.focusController;
        Assert.That(focus.focusedElement, Is.Null);
        foreach (var direction in new[] { NavigationMoveEvent.Direction.Up, NavigationMoveEvent.Direction.Down,
                     NavigationMoveEvent.Direction.Left, NavigationMoveEvent.Direction.Right })
        {
            using var move = NavigationMoveEvent.GetPooled(direction);
            move.target = panel.visualTree;
            panel.visualTree.SendEvent(move);
            Assert.That(move.isImmediatePropagationStopped, Is.True, direction.ToString());
            Assert.That(focus.focusedElement, Is.Null, direction.ToString());
        }

        var sound = root.Q<Button>("sound");
        string previousSoundLabel = sound.text;
        ClickButton(sound);
        Assert.That(sound.text, Is.Not.EqualTo(previousSoundLabel));
        Assert.That(focus.focusedElement, Is.Null);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PauseAndHelpRestoreUnfocusedGameplayInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        trial.BeginRun(1634);
        yield return null;
        yield return null;

        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        var focus = root.panel.focusController;
        ClickButton(root.Q<Button>("pause"));
        yield return null;
        yield return null;

        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.Pause));
        var pauseFocus = focus.focusedElement as Button;
        Assert.That(pauseFocus, Is.Not.Null);
        Assert.That(root.Q("dialog-content").Contains(pauseFocus), Is.True);
        using (var move = NavigationMoveEvent.GetPooled(NavigationMoveEvent.Direction.Down))
        {
            move.target = pauseFocus;
            pauseFocus.SendEvent(move);
        }
        Assert.That(focus.focusedElement, Is.SameAs(pauseFocus));

        trial.MenuAction(NightMenuAction.Continue);
        yield return null;
        Assert.That(trial.MenuKind, Is.EqualTo(NightMenuKind.None));
        Assert.That(focus.focusedElement, Is.Null);

        var helpToggle = root.Q<Button>("help-toggle");
        var helpClose = root.Q<Button>("help-close");
        Assert.That(helpClose, Is.Not.Null);
        foreach (var key in new[] { KeyCode.Return, KeyCode.Space })
        {
            ClickButton(helpToggle);
            yield return null;
            Assert.That(trial.HelpOpen, Is.True);
            Assert.That(focus.focusedElement, Is.SameAs(helpClose));

            using (var keyDown = KeyDownEvent.GetPooled('\0', key, EventModifiers.None))
            {
                keyDown.target = helpClose;
                helpClose.SendEvent(keyDown);
            }
            if (key == KeyCode.Return)
            {
                using var submit = NavigationSubmitEvent.GetPooled();
                submit.target = helpClose;
                helpClose.SendEvent(submit);
            }
            Assert.That(trial.HelpOpen, Is.False, key.ToString());
            Assert.That(focus.focusedElement, Is.Null, key.ToString());
            yield return null;
        }
        yield return new ExitPlayMode();
    }

    private static void ClickButton(Button button)
    {
        Assert.That(button, Is.Not.Null);
        var mouseEvent = new Event
        {
            type = EventType.MouseDown,
            button = (int)MouseButton.LeftMouse,
            clickCount = 1,
            mousePosition = button.worldBound.center
        };

        using (var down = PointerDownEvent.GetPooled(mouseEvent))
            button.SendEvent(down);

        mouseEvent.type = EventType.MouseUp;
        using (var up = PointerUpEvent.GetPooled(mouseEvent))
            button.SendEvent(up);
    }

    [UnityTest]
    public IEnumerator HunterStartsWithAContinuousCurvedSaberInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        Assert.That(trial.State.Role, Is.EqualTo(NightRole.Hunter));
        trial.BeginRun(1634);
        yield return null;

        Assert.That(trial.State.HeldWeapon.Kind, Is.EqualTo(NightWeaponKind.Blade));
        var hunter = GameObject.Find("猎人 · 低模").transform;
        var saber = hunter.Find("Body/Weapon socket/猎行刀");
        Assert.That(saber.gameObject.activeInHierarchy, Is.True);
        var mesh = saber.Find("Saber blade").GetComponent<MeshFilter>().sharedMesh;
        Assert.That(mesh.bounds.size.y, Is.GreaterThan(.85f));
        Assert.That(mesh.bounds.max.x, Is.GreaterThan(.20f));
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator BardIsSelectableAndCarriesTheLuteWhenSwitchingWeaponsInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        yield return null;

        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        Assert.That(root.Q<Button>("role-Bard"), Is.Not.Null);
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        Assert.That(trial.SelectRole(NightRole.Bard), Is.True);
        yield return null;
        var bard = GameObject.Find("吟游诗人 · 低模").transform;
        var chest = bard.Find("Body/Hips/Chest");
        Assert.That(chest.Find("Bard mustard shoulder cape").GetComponent<MeshFilter>().sharedMesh, Is.Not.Null);
        var lute = chest.Find("尤克里里");
        Assert.That(lute.gameObject.activeInHierarchy, Is.True);
        Assert.That(lute.localPosition.z, Is.GreaterThan(0f));
        Assert.That(bard.Find("Body/Weapon socket/引烟杖").gameObject.activeInHierarchy, Is.False);

        trial.BeginRun(1634);
        yield return null;
        yield return null;
        Assert.That(root.Q<Label>("player-name").text, Is.EqualTo("吟游诗人"));
        Assert.That(root.Q<Label>("held-name").text, Does.StartWith("尤克里里"));
        Assert.That(trial.State.HeldWeapon.Kind, Is.EqualTo(NightWeaponKind.Instrument));
        var fretHand = bard.Find("Body/Left arm end");
        Assert.That(lute.InverseTransformPoint(fretHand.position).y, Is.EqualTo(.264f).Within(.02f));

        trial.CycleWeapon(0);
        yield return null;
        Assert.That(lute.parent, Is.EqualTo(chest));
        Assert.That(lute.localPosition.z, Is.LessThan(0f));
        Assert.That(trial.State.HeldWeapon.Kind, Is.Not.EqualTo(NightWeaponKind.Instrument));

        trial.CycleWeapon(1);
        yield return null;
        Assert.That(lute.localPosition.z, Is.GreaterThan(0f));
        trial.ToggleBuckler();
        yield return null;
        Assert.That(lute.parent, Is.EqualTo(bard.Find("Body/Weapon socket")));
        Assert.That(bard.Find("Body/Left arm end/小圆盾").gameObject.activeInHierarchy, Is.True);
        yield return new ExitPlayMode();
    }
}
