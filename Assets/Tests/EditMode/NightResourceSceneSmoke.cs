using System.Collections;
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
