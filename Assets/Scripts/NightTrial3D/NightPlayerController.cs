using System;
using QFramework;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightPlayerController : MonoBehaviour, IController
    {
        [SerializeField] private NightTerrainController terrain;
        [SerializeField] private SpriteRenderer visualRenderer;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform shadowTransform;
        [SerializeField] private Light accentLight;

        private MaterialPropertyBlock _paperProperties;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal bool IsReady => terrain && visualRenderer && visualRoot && shadowTransform && accentLight;

        internal bool TryPointAtWorld(Camera camera, NightEnemyController enemy, Vector2 screenPosition,
            out NightPoint aim, out bool hoveringEnemy)
        {
            aim = default;
            hoveringEnemy = false;
            if (!camera.pixelRect.Contains(screenPosition))
                return false;

            Ray ray = camera.ScreenPointToRay(screenPosition);
            if (!terrain.TryRaycastGround(ray, out Vector3 target))
                return false;

            hoveringEnemy = enemy.IsPointedAt(ray, Vector3.Distance(ray.origin, target));
            aim = terrain.WorldToLogic(target);
            return true;
        }

        internal void Sync(NightRun run, NightTrialSettings settings, NightTerrainArenaSpace arena, float clock)
        {
            var player = run.Player;
            bool title = run.Phase == NightPhase.Title;
            transform.position = terrain.LogicToWorld(title ? arena.PlayerSpawn : player.Position);
            NightGroundVisuals.PlaceShadow(shadowTransform, terrain, transform.position);

            double facing = title ? NightPoint.Angle(arena.PlayerSpawn, arena.EnemySpawn) : player.Facing;
            float side = Math.Cos(facing) >= 0 ? 1f : -1f;
            visualRenderer.flipX = side < 0f;
            bool walking = !title && player.Moving && player.ActionKind == NightActionKind.None;
            float stride = walking ? Mathf.Sin(run.Frame * .39f) : Mathf.Sin(clock * 2.4f) * .24f;
            float lift = Mathf.Abs(stride) * (walking ? .115f : .09f);
            float lean = stride * (walking ? 4f : 2f);
            float shift = 0f, height = 1f, width = 1f;
            if (player.ActionKind == NightActionKind.Dash)
            {
                float pose = Mathf.Clamp01((settings.DashDuration - player.ActionFrame + 2f) / 10f);
                height -= .22f * pose;
                width += .14f * pose;
                shift += .25f * pose;
                lean -= 18f * pose;
            }
            else if (settings.Attack(player.ActionKind) is { } attack)
            {
                float windup = Mathf.Clamp01(player.ActionFrame / (float)Mathf.Max(1, player.Action.Windup));
                float release = Mathf.Clamp01((player.ActionFrame - player.Action.Windup - 1f) / (attack.Active + 9f));
                float swing = player.ActionFrame <= player.Action.Windup ? -.23f * windup : .75f * (1f - release);
                shift += .36f * swing;
                lean -= 17f * swing;
            }
            else if (player.ActionKind is NightActionKind.Art or NightActionKind.Skill)
            {
                shift += .13f;
                lean -= 9f;
            }

            float hurt = player.Flash / 11f;
            if (player.Hp <= 0)
            {
                height = .35f;
                width = 1.18f;
                lean = 24f * side;
            }
            visualRoot.localPosition = new Vector3((shift - hurt * .18f) * side, lift + hurt * Mathf.Sin(clock * 59f) * .065f, 0f);
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, lean * side + hurt * 11f * side);
            visualRoot.localScale = new Vector3(width, height, 1f);
            visualRenderer.color = new Color(1f, .97f, .90f, player.Hp > 0 ? 1f : .45f);
            NightGroundVisuals.Flash(visualRenderer, ref _paperProperties, Mathf.Clamp01(hurt * 1.4f));
            accentLight.transform.position = visualRoot.TransformPoint(new Vector3(-.43f * side, .70f, -.11f));
            accentLight.intensity = player.Hp > 0 ? 1.8f + .15f * Mathf.Sin(clock * 4.5f) + player.Fire * .42f : .25f;
        }

        private void OnDisable()
        {
            if (visualRenderer)
                visualRenderer.SetPropertyBlock(null);
        }
    }
}
