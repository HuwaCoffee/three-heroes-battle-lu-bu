using System;
using System.Collections.Generic;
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
        private NightHadesReferencePreview _referencePreview;
        private bool _checkedReferencePreview;
        private MaterialPropertyBlock _spriteProperties;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal bool IsReady => terrain && visualRenderer && pilgrimSurface && shadowTransform;
        internal Vector3 GrappleHand => _model.LeftHandWorld;
        internal Vector3 GroundPosition { get; private set; }

        internal bool TryPointAtWorld(Camera camera, IReadOnlyList<NightEnemyController> enemies, Vector2 screenPosition,
            out NightPoint aim, out bool hoveringEnemy)
        {
            aim = default;
            hoveringEnemy = false;
            if (!camera.pixelRect.Contains(screenPosition))
                return false;

            Ray ray = camera.ScreenPointToRay(screenPosition);
            if (!terrain.TryRaycastGround(ray, out Vector3 target))
                return false;

            float nearest = Vector3.Distance(ray.origin, target);
            foreach (var enemy in enemies)
            {
                if (!enemy.TryPointedAt(ray, nearest, out float distance))
                    continue;
                nearest = distance;
                hoveringEnemy = true;
                target = enemy.transform.position;
            }
            aim = terrain.WorldToLogic(target);
            return true;
        }

        internal void Sync(NightRun run, NightTrialSettings settings, NightTerrainArenaSpace arena, float clock,
            NightActorSpriteLibrary actorArt)
        {
            if (_model == null || _model.Role != run.Role)
            {
                _model?.Dispose();
                _model = new NightPilgrimModel(transform, pilgrimSurface, run.Role);
                visualRenderer.enabled = false;
            }

            var player = run.Player;
            bool title = run.Phase == NightPhase.Title;
            GroundPosition = terrain.LogicToWorld(title ? arena.PlayerSpawn : player.Position);
            NightGroundVisuals.PlaceShadow(shadowTransform, terrain, GroundPosition);
            transform.position = player.FlightHeight is { } height
                ? terrain.ProjectileToWorld(player.Position, height)
                : GroundPosition;

            double angle = title ? NightPoint.Angle(arena.PlayerSpawn, arena.EnemySpawn) : player.Facing;
            if (player.ActionKind == NightActionKind.Art)
                angle = player.Action.Angle;
            var facing = new Vector3((float)Math.Cos(angle), 0f, -(float)Math.Sin(angle));
            var pose = _motion.Sample(run, settings, GroundPosition, facing, transform.lossyScale.x, clock,
                transform.position.y - GroundPosition.y);
            var weapon = player.Action.Weapon ?? run.HeldWeapon;
            float? strum = null;
            bool concert = player.ActionKind == NightActionKind.BardConcert;
            if (concert || weapon.IsTravelLute && player.ActionKind is NightActionKind.None or NightActionKind.Light1 or
                NightActionKind.Light2 or NightActionKind.Light3 or NightActionKind.Slash or NightActionKind.RoleCast)
            {
                float time = title ? clock : run.Frame / (float)NightGeometry.StepsPerSecond;
                float speed = player.ActionKind == NightActionKind.None ? 8f : 18f;
                strum = Mathf.Sin(time * speed) * .044f;
            }
            bool vanished = player.ActionKind == NightActionKind.RogueShadow && player.ActionFrame is >= 3 and < 9;
            Sprite sprite = null;
            if (actorArt && player.Hp > 0 && (title || weapon.Kind == NightRoster.StartingWeapon(run.Role)))
            {
                float elapsed = title ? clock : run.Frame / (float)NightGeometry.StepsPerSecond;
                if (!_checkedReferencePreview && gameObject.scene.name == "NightTrial3DArtPreview")
                {
                    _checkedReferencePreview = true;
                    _referencePreview = NightHadesReferencePreview.Open();
                }
                int referenceTick = title ? Mathf.FloorToInt(clock * NightGeometry.StepsPerSecond) : run.Frame;
                sprite = _referencePreview?.Sample(run, angle, referenceTick);
                if (!sprite)
                    sprite = NightHeroSprites.Sample(actorArt, run, settings, angle, elapsed);
            }
            bool showModel = !vanished && !sprite;
            _model.SetVisible(showModel);
            if (shadowTransform.gameObject.activeSelf != showModel)
                shadowTransform.gameObject.SetActive(showModel);
            if (actorArt)
            {
                visualRenderer.enabled = !vanished && sprite;
                if (sprite)
                {
                    visualRenderer.sprite = sprite;
                    visualRenderer.transform.localScale = Vector3.one;
                    NightGroundVisuals.Flash(visualRenderer, ref _spriteProperties, player.Flash / 11f);
                }
            }
            _model.Apply(pose, facing, player.Flash / 11f, player.Hp <= 0, weapon, run.Offhand, strum, concert);
        }

        private void OnDestroy()
        {
            _referencePreview?.Dispose();
            _model?.Dispose();
        }
    }
}
