using QFramework;
using UnityEngine;

namespace NightTrial.World3D
{
    [RequireComponent(typeof(Camera))]
    public sealed class NightCameraController : MonoBehaviour, IController
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private Vector3 followOffset = new(0f, 15f, -13f);
        [SerializeField] private Vector3 titleFramingOffset = new(-4.5f, .75f, 0f);
        [SerializeField, Min(0f)] private float followResponse = 8f;
        [SerializeField, Min(0f)] private float leadDistance = 1.45f;
        [SerializeField, Min(0f)] private float shakeMetersPerUnit = .032f;

        private Vector3 _focus;
        private bool _hasFocus;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal Camera ViewCamera => viewCamera;

        internal void Follow(NightRun run, NightFeedback feedback, Vector3 playerGround, Vector3 enemy, bool snap, float deltaTime, float clock)
        {
            Vector3 desired;
            if (run.Phase == NightPhase.Title)
                desired = (playerGround + enemy) * .5f + titleFramingOffset;
            else
            {
                var aim = NightPoint.Unit(run.Player.Facing);
                var lead = new Vector3((float)aim.X, 0f, (float)-aim.Y) * leadDistance;
                if (run.Enemy is { Hp: > 0 })
                {
                    var towardEnemy = enemy - playerGround;
                    towardEnemy.y = 0f;
                    lead = Vector3.Lerp(lead, Vector3.ClampMagnitude(towardEnemy * .4f, leadDistance), .45f);
                }
                desired = playerGround + Vector3.up * .55f + lead;
            }

            _focus = snap || !_hasFocus ? desired : Vector3.Lerp(_focus, desired, 1f - Mathf.Exp(-followResponse * deltaTime));
            _hasFocus = true;
            Quaternion rotation = followOffset.sqrMagnitude > .01f ? Quaternion.LookRotation(-followOffset) : transform.rotation;
            Vector3 shake = new Vector3(Mathf.PerlinNoise(clock * 31f, 13f) - .5f,
                Mathf.PerlinNoise(23f, clock * 35f) - .5f, 0f);
            Vector3 at = _focus + followOffset + rotation * (shake * (2f * (float)feedback.Shake * shakeMetersPerUnit));
            transform.SetPositionAndRotation(at, rotation);
        }
    }
}
