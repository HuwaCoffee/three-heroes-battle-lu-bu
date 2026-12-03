using System.Collections;
using NightTrial;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

public class NightResourceSceneSmoke
{
    [UnityTest]
    public IEnumerator StaffHeavyUpdatesBothHudMetersInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        Assert.IsTrue(trial.SelectRole(NightRole.SmokeMage));
        trial.BeginRun(1634);
        trial.PushAction(NightInputAction.Heavy);
        trial.Step();
        for (int i = 0; i < 3; i++)
            yield return null;
        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        Assert.That(root.Q<Label>("stamina-value").text, Is.EqualTo("36 / 54"));
        Assert.That(root.Q<Label>("fp-value").text, Is.EqualTo("72 / 80"));
        Assert.That(root.Q("combat-resources").ClassListContains("hidden"), Is.False);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator KnightShowsTheSharedModelWithBucklerAndAbilityLabelsInNightTrial3D()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/NightTrial3D.unity");
        yield return new EnterPlayMode();
        var trial = GameArchitecture.Interface.GetSystem<NightTrialSystem>();
        Assert.That(trial.SelectRole(NightRole.Knight), Is.True);
        trial.BeginRun(1634);
        yield return null;
        yield return null;

        var root = Object.FindFirstObjectByType<UIDocument>().rootVisualElement;
        Assert.That(root.Q<Label>("player-name").text, Is.EqualTo("骑士"));
        Assert.That(root.Q<Label>("skill-name").text, Is.EqualTo("钩索"));
        Assert.That(root.Q<Label>("art-name").text, Is.EqualTo("火焰爆轰"));
        Assert.That(root.Q<Label>("last-stand-status").text, Is.EqualTo("护命就绪"));
        Assert.That(GameObject.Find("Rounded helmet"), Is.Not.Null);
        Assert.That(GameObject.Find("小圆盾"), Is.Not.Null);
        trial.ToggleBuckler();
        yield return null;
        yield return null;
        Assert.That(GameObject.Find("小圆盾"), Is.Null);
        yield return new ExitPlayMode();
    }
}
