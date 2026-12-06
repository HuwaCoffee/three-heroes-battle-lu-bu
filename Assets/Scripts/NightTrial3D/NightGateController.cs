using QFramework;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightGateController : MonoBehaviour, IController
    {
        [SerializeField] private NightTerrainController terrain;
        [SerializeField] private SpriteRenderer sigil;
        [SerializeField] private Light gateLight;
        [SerializeField] private LineRenderer groundRing;

        private float _glow;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal bool IsReady => terrain && sigil && gateLight && groundRing;

        internal void Place(NightPoint gate)
        {
            transform.position = terrain.LogicToWorld(gate);
            NightGroundVisuals.PlaceRing(groundRing, terrain, transform.position, 1.5f * terrain.Config.CombatScale);
        }

        internal void Sync(NightRun run, float deltaTime, float clock)
        {
            bool available = run.Phase == NightPhase.Rest && (run.Expedition == null ? run.Claimed :
                run.Expedition.Stage == NightExpeditionStage.FinalGate);
            bool nearby = available && run.Nearby is { Kind: NightLootKind.Gate };
            _glow = Mathf.MoveTowards(_glow, nearby ? 1f : available ? .58f : 0f, deltaTime * 3f);
            float pulse = Mathf.Sin(clock * 4.5f) * .10f;
            sigil.color = Color.Lerp(new Color(.55f, .44f, .36f, .45f), new Color(1f, .84f, .51f), _glow);
            gateLight.intensity = .27f + _glow * (3.3f + pulse);
            groundRing.enabled = _glow > .02f;
            var ringColor = new Color(1f, .71f, .35f, _glow * (.72f + pulse));
            groundRing.startColor = groundRing.endColor = ringColor;
        }

        private void OnDisable()
        {
            _glow = 0f;
            if (groundRing)
                groundRing.enabled = false;
        }
    }
}
