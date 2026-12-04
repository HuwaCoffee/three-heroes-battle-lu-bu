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
}
