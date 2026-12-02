using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightBrazierProp : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer flame;
        [SerializeField] private Light flameLight;
        [SerializeField, Range(0f, 6.2832f)] private float phase;

        private Vector3 _restScale;
        private float _restIntensity;

        private void Awake()
        {
            if (!flame || !flameLight)
            {
                Debug.LogError("渡夜火盆缺少火焰 Sprite 或灯光引用。", this);
                enabled = false;
                return;
            }
            _restScale = flame.transform.localScale;
            _restIntensity = flameLight.intensity;
        }

        private void Update()
        {
            float time = Time.unscaledTime * 6f + phase;
            float flutter = Mathf.Sin(time) * .60f + Mathf.Sin(time * 2.19f) * .40f;
            flame.transform.localScale = Vector3.Scale(_restScale, new Vector3(1f - flutter * .06f, 1f + flutter * .12f, 1f));
            flame.transform.localRotation = Quaternion.Euler(0f, 0f, flutter * 6f);
            flameLight.intensity = _restIntensity * (1f + flutter * .18f);
        }

        private void OnDisable()
        {
            if (flame && flameLight && _restScale != default)
            {
                flame.transform.localScale = _restScale;
                flame.transform.localRotation = Quaternion.identity;
                flameLight.intensity = _restIntensity;
            }
        }
    }
}
