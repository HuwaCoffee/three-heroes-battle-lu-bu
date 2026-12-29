using UnityEngine;

// The prefab variant keeps the original skinned meshes for comparison and sword-tip lookup.
// This is local presentation only. All instances share the same in-session selection.
public sealed class OniAppearance : MonoBehaviour
{
    [SerializeField] private SkinnedMeshRenderer costume;
    [SerializeField] private SkinnedMeshRenderer[] originals;

    static bool _showOriginal;
    static int _lastToggle = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSelection()
    {
        _lastToggle = -1;
        _showOriginal = false;
    }

    void Awake() => SetMeshLevel(0);
    void OnEnable() => Apply();

    internal void SetMeshLevel(short level)
    {
        if (costume) costume.forceMeshLod = level;
    }

    void LateUpdate()
    {
        if (Time.frameCount != _lastToggle && Input.GetKeyDown(KeyCode.F10))
        {
            _lastToggle = Time.frameCount;
            _showOriginal = !_showOriginal;
        }
        if (costume.enabled == _showOriginal) Apply();
    }

    void Apply()
    {
        if (!costume) return;
        costume.enabled = !_showOriginal;
        foreach (var original in originals) original.enabled = _showOriginal;
    }
}
