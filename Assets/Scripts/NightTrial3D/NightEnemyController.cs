using System;
using QFramework;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightEnemyController : MonoBehaviour, IController
    {
        [SerializeField] private NightTerrainController terrain;
        [SerializeField] private SpriteRenderer visualRenderer;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform shadowTransform;
        [SerializeField] private CapsuleCollider aimCollider;
        [SerializeField] private LineRenderer breakRing;

        private MaterialPropertyBlock _paperProperties;
        private bool _livingEnemy;
        private NightEnemy _artEnemy;
        private int? _artDeathFrame;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal bool IsReady => terrain && visualRenderer && visualRoot && shadowTransform && aimCollider && breakRing;

        internal bool TryPointedAt(Ray ray, float groundDistance, out float contactDistance)
        {
            contactDistance = 0;
            if (!_livingEnemy || !gameObject.activeInHierarchy)
                return false;

            // 用最新的场景位置做检测，即使物理系统还没有同步移动后的碰撞体。
            var localBounds = new Bounds(aimCollider.center,
                new Vector3(2f * aimCollider.radius, aimCollider.height, 2f * aimCollider.radius));
            var localRay = new Ray(aimCollider.transform.InverseTransformPoint(ray.origin),
                aimCollider.transform.InverseTransformVector(ray.direction));
            if (!localBounds.IntersectRay(localRay, out float distance))
                return false;

            var contact = aimCollider.transform.TransformPoint(localRay.GetPoint(distance));
            contactDistance = Vector3.Distance(ray.origin, contact);
            return contactDistance <= groundDistance;
        }

        internal void Sync(NightRun run, NightEnemy enemy, NightTrialSettings settings, NightTerrainArenaSpace arena,
            float clock, NightActorSpriteLibrary actorArt)
        {
            float size = enemy is { IsElite: true } ? .87f : enemy is { IsMinion: true } ? .63f :
                run.Expedition?.Stage == NightExpeditionStage.FinalBoss ? 1.22f : 1f;
            transform.localScale = Vector3.one * (size * terrain.Config.CombatScale);
            bool title = run.Phase == NightPhase.Title;
            _livingEnemy = enemy is { Hp: > 0 } && !title;
            aimCollider.enabled = _livingEnemy;
            transform.position = terrain.LogicToWorld(title || enemy == null ? arena.EnemySpawn : enemy.Position);
            NightGroundVisuals.PlaceShadow(shadowTransform, terrain, transform.position);

            double facing = title || enemy == null ? NightPoint.Angle(arena.EnemySpawn, arena.PlayerSpawn) : enemy.Facing;
            float side = Math.Cos(facing) >= 0 ? 1f : -1f;
            bool broken = enemy is { Mode: NightEnemyMode.Broken, Hp: > 0 };
            bool dead = enemy is { Hp: <= 0 };
            bool walking = enemy is { Moving: true, Mode: NightEnemyMode.Seek or NightEnemyMode.Guard };
            float idle = walking ? Mathf.Sin(run.Frame * .28f) : Mathf.Sin(clock * 1.8f) * .35f;
            float warn = enemy is { Mode: NightEnemyMode.Telegraph }
                ? Mathf.Clamp01(enemy.Frame / (float)enemy.Windup(settings))
                : 0f;
            float recoil = enemy != null && enemy.Reaction.Length > 0 ? enemy.Reaction.Left / (float)enemy.Reaction.Length : 0f;
            float flash = Mathf.Clamp01((enemy?.Flash ?? 0) / 6f);
            var baseTint = enemy is { IsElite: true } ? new Color(1f, .76f, .55f) :
                enemy is { IsMinion: true } ? new Color(.84f, .91f, .72f)
                : run.Expedition?.Stage == NightExpeditionStage.FinalBoss ? new Color(.84f, .71f, 1f) : new Color(.94f, .90f, .88f);
            if (!actorArt || !DrawSprite(actorArt, run, enemy, settings, facing, clock, walking, warn, recoil))
            {
                visualRenderer.flipX = side < 0f;
                float recoilSide = enemy != null && Math.Cos(enemy.Reaction.Angle) < 0 ? -1f : 1f;
                float height = dead ? .30f : broken ? .69f : 1f + warn * .075f;
                float lean = dead ? 28f : broken ? -21f : idle * 2.8f + warn * 13f;
                visualRoot.localPosition = new Vector3(recoilSide * recoil * .2f - side * warn * .12f,
                    Mathf.Abs(idle) * (walking ? .15f : .10f) + flash * Mathf.Sin(clock * 67f) * .055f, 0f);
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, lean * side - recoilSide * recoil * 14f);
                visualRoot.localScale = new Vector3(dead ? 1.17f : 1f, height, 1f);
                var tint = Color.Lerp(baseTint, new Color(1f, .48f, .34f), warn * .83f);
                tint.a = dead ? .48f : 1f;
                visualRenderer.color = tint;
            }
            NightGroundVisuals.Flash(visualRenderer, ref _paperProperties, flash);

            breakRing.enabled = broken;
            if (broken)
            {
                float pulse = .5f + .5f * Mathf.Sin(clock * 9f);
                var gold = new Color(1f, .71f, .29f, .55f + pulse * .40f);
                breakRing.startColor = breakRing.endColor = gold;
                float radius = (1.18f + pulse * .09f) * terrain.Config.CombatScale;
                NightGroundVisuals.PlaceRing(breakRing, terrain, transform.position, radius);
            }
        }

        private bool DrawSprite(NightActorSpriteLibrary library, NightRun run, NightEnemy enemy, NightTrialSettings settings,
            double facing, float clock, bool walking, float warn, float recoil)
        {
            if (_artEnemy != enemy || enemy is not { Hp: <= 0 })
            {
                _artEnemy = enemy;
                _artDeathFrame = null;
            }

            string appearance = enemy switch
            {
                { IsFinalBoss: true } when run.Expedition?.Target == NightTarget.TideWarden => "hydra",
                { IsElite: true } => "thug",
                { IsMinion: true, UsesFan: true } => "caster",
                { IsMinion: true } => "skeleton",
                _ => "fury"
            };
            float elapsed = run.Phase == NightPhase.Title ? clock : run.Frame / (float)NightGeometry.StepsPerSecond;
            bool ranged = enemy?.Intent == NightEnemyIntent.Fan && appearance is "fury" or "hydra";
            Sprite sprite = null;
            float opacity = 1f;
            switch (enemy?.Mode)
            {
                case NightEnemyMode.Telegraph:
                    sprite = library.Sample(appearance + (ranged ? "-ranged-charge" : "-charge"), facing, warn);
                    break;
                case NightEnemyMode.Recover:
                    int recovery = enemy.Intent switch
                    {
                        NightEnemyIntent.Sweep => settings.SweepRecovery,
                        NightEnemyIntent.Shockwave => settings.ExpeditionShockwaveRecovery,
                        _ => settings.FanRecovery
                    };
                    sprite = library.Sample(appearance + (ranged ? "-ranged-fire" : "-fire"), facing,
                        enemy.Frame / (float)Mathf.Max(1, recovery - 1));
                    break;
                case NightEnemyMode.Stagger or NightEnemyMode.Broken:
                    sprite = library.Sample(appearance + "-hit", facing, 1f - recoil);
                    break;
                default:
                    if (walking)
                        sprite = library.Sample(appearance + "-move", facing, elapsed);
                    break;
            }
            if (enemy is { Hp: <= 0 })
            {
                _artDeathFrame ??= run.Frame;
                float progress = Mathf.Clamp01((run.Frame - _artDeathFrame.Value) / 48f);
                sprite = library.Sample(appearance + "-dead", facing, progress);
                if (!sprite)
                {
                    sprite = library.Sample(appearance + "-hit", facing, progress);
                    opacity = 1f - progress * .75f;
                }
            }
            if (!sprite)
                sprite = library.Sample(appearance + "-idle", facing, elapsed);
            if (!sprite)
                return false;

            visualRenderer.sprite = sprite;
            visualRenderer.flipX = false;
            visualRenderer.transform.localScale = Vector3.one;
            visualRenderer.color = Color.Lerp(Color.white, new Color(1f, .62f, .53f), warn * .6f);
            var tint = visualRenderer.color;
            tint.a = opacity;
            visualRenderer.color = tint;
            visualRoot.localPosition = Vector3.zero;
            visualRoot.localRotation = Quaternion.identity;
            visualRoot.localScale = Vector3.one;
            return true;
        }

        private void OnDisable()
        {
            _livingEnemy = false;
            if (visualRenderer)
                visualRenderer.SetPropertyBlock(null);
            if (breakRing)
                breakRing.enabled = false;
        }
    }
}
