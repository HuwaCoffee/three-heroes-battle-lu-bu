using System;
using QFramework;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightPlayerController : MonoBehaviour, IController
    {
        [SerializeField] private NightTerrainController terrain;
        [SerializeField] private SpriteRenderer visualRenderer;
        [SerializeField] private Material pilgrimSurface;
        [SerializeField] private Transform shadowTransform;

        private readonly NightPilgrimMotion _motion = new();
        private NightPilgrimModel _model;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal bool IsReady => terrain && visualRenderer && pilgrimSurface && shadowTransform;
        internal Vector3 GrappleHand => _model.LeftHandWorld;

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
            if (_model == null || _model.Role != run.Role)
            {
                _model?.Dispose();
                _model = new NightPilgrimModel(transform, pilgrimSurface, run.Role);
                visualRenderer.enabled = false;
            }

            var player = run.Player;
            bool title = run.Phase == NightPhase.Title;
            transform.position = terrain.LogicToWorld(title ? arena.PlayerSpawn : player.Position);
            NightGroundVisuals.PlaceShadow(shadowTransform, terrain, transform.position);
            if (player.Action.FlightHeight is { } height)
                transform.position = terrain.ProjectileToWorld(player.Position, height);

            double angle = title ? NightPoint.Angle(arena.PlayerSpawn, arena.EnemySpawn) : player.Facing;
            if (player.ActionKind == NightActionKind.Art)
                angle = player.Action.Angle;
            var facing = new Vector3((float)Math.Cos(angle), 0f, -(float)Math.Sin(angle));
            var pose = _motion.Sample(run, settings, transform.position, facing, transform.lossyScale.x, clock);
            var weapon = player.Action.Weapon ?? run.HeldWeapon;
            _model.Apply(pose, facing, player.Flash / 11f, player.Hp <= 0, weapon.Kind, run.Offhand);
        }

        private void OnDestroy()
        {
            _model?.Dispose();
        }
    }
}
