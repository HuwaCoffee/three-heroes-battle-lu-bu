using UnityEngine;

// Only renderers change. Existing bones, the bowstring and the hammer flight stay with SwordActor.
public sealed class TwilightAppearance : MonoBehaviour
{
    [SerializeField] private SkinnedMeshRenderer[] originals;
    [SerializeField] private SkinnedMeshRenderer costume;
    [SerializeField] private SkinnedMeshRenderer originalHammer;
    [SerializeField] private SkinnedMeshRenderer ravenHammer;
    static bool _showOriginal;
    static int _frame = -1;
    bool _flying;

    public SkinnedMeshRenderer HeldHammer => _showOriginal ? originalHammer : ravenHammer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSelection() { _showOriginal = false; _frame = -1; }
    void OnEnable() => Apply(_showOriginal);

    public void SetFlight(bool flying)
    {
        if (_flying == flying) return;
        _flying = flying;
        Apply(_showOriginal);
    }

    public void Apply(bool original)
    {
        if (!costume) return;
        costume.enabled = !original;
        foreach (var r in originals) r.enabled = original && (r != originalHammer || !_flying);
        if (ravenHammer) ravenHammer.enabled = !original && !_flying;
    }

    void LateUpdate()
    {
        if (_frame != Time.frameCount && Input.GetKeyDown(KeyCode.F10))
        {
            _frame = Time.frameCount;
            _showOriginal = !_showOriginal;
        }
        if (costume.enabled == _showOriginal) Apply(_showOriginal);
    }
}
