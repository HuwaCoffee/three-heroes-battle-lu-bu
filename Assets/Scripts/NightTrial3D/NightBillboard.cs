using UnityEngine;

namespace NightTrial.World3D
{
    [DefaultExecutionOrder(100)]
    public sealed class NightBillboard : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private bool yawOnly = true;
        [SerializeField, Range(-30f, 30f)] private float backTilt = 13f;

        private void LateUpdate()
        {
            if (viewCamera)
                transform.rotation = FacingCamera(viewCamera, transform.position, yawOnly, backTilt);
        }

        internal static Quaternion FacingCamera(Camera camera, Vector3 position, bool yawOnly = true, float backTilt = 13f)
        {
            if (!yawOnly)
                return camera.transform.rotation;

            // Sprite 的正面朝本地 -Z，保持本地 X 与屏幕左右一致。
            Vector3 forward = position - camera.transform.position;
            forward.y = 0f;
            return forward.sqrMagnitude > .0001f
                ? Quaternion.LookRotation(forward) * Quaternion.Euler(backTilt, 0f, 0f)
                : Quaternion.Euler(backTilt, camera.transform.eulerAngles.y, 0f);
        }
    }

    internal static class NightGroundVisuals
    {
        private const int RingSegments = 40;
        private static readonly int _flash = Shader.PropertyToID("_Flash");

        internal static void PlaceShadow(Transform shadow, NightTerrainController terrain, Vector3 center)
        {
            Vector3 normal = terrain.Grid.SampleNormal(center.x, center.z);
            shadow.SetPositionAndRotation(center + normal * .035f,
                Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(90f, 0f, 0f));
        }

        internal static void PlaceRing(LineRenderer ring, NightTerrainController terrain, Vector3 center, float radius)
        {
            ring.positionCount = RingSegments;
            for (int i = 0; i < RingSegments; i++)
            {
                float angle = 2f * Mathf.PI * i / RingSegments;
                var point = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                ring.SetPosition(i, terrain.SnapToGround(point, .075f));
            }
        }

        internal static void Flash(SpriteRenderer sprite, ref MaterialPropertyBlock properties, float value)
        {
            properties ??= new MaterialPropertyBlock();
            sprite.GetPropertyBlock(properties);
            properties.SetFloat(_flash, value);
            sprite.SetPropertyBlock(properties);
        }
    }
}
