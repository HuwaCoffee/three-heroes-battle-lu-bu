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
}
