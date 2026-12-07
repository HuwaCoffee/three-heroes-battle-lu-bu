using System;
using System.Collections.Generic;
using QFramework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace NightTrial.World3D
{
    public sealed partial class NightWorldFxController : MonoBehaviour, IController
    {
        private const int BulletTailPoints = 7;
        private const int BulletLifetimeSteps = 155;
        private const int RopePoints = 13;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly Vector3[] HookOutline =
        {
            new(-.14f, 0f, .03f), new(-.22f, 0f, -.16f), new(-.15f, 0f, -.21f),
            new(0f, 0f, .20f), new(.15f, 0f, -.21f), new(.22f, 0f, -.16f), new(.14f, 0f, .03f)
        };
        private const uint FireSweepColor = 0xff9e58ff;
        private static readonly uint[] _tierColors = { 0xc0b1a9ff, 0x83bfffff, 0xbc91fcff, 0xffd171ff };

        [SerializeField] private NightTerrainController terrain;
        [SerializeField] private Camera viewCamera;
        [SerializeField] private MeshFilter groundMeshFilter;
        [SerializeField] private MeshRenderer groundRenderer;
        [SerializeField] private Mesh bulletMesh;
        [SerializeField] private Material bulletMaterial;
        [SerializeField] private Material spriteMaterial;
        [SerializeField] private Sprite shadowSprite;
        [SerializeField] private Sprite orbSprite;
        [SerializeField] private Sprite weaponSprite;
        [SerializeField] private Sprite medicineSprite;
        [SerializeField] private Sprite sparkSprite;

        private readonly List<Label> _numbers = new();
        private VisualElement _labelLayer;
        private GameObject _poolRoot;
        private GroundEffects _ground;
        private Pool<BulletView> _bullets;
        private Pool<SpriteRenderer> _loot, _sparks, _smoke;
        private Texture2D _smokeTexture;
        private Sprite _smokeSprite;
        private LineRenderer _hookLine, _hookTip;
        private MaterialPropertyBlock _deflectedBulletTint;
        private float _combatScale;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;
        internal bool IsReady => terrain && viewCamera && groundMeshFilter && groundRenderer && groundRenderer.sharedMaterial &&
            bulletMesh && bulletMaterial && spriteMaterial && shadowSprite && orbSprite && weaponSprite && medicineSprite &&
            sparkSprite;

        internal void Attach(VisualElement labelLayer)
        {
            _labelLayer = labelLayer;
            _combatScale = terrain.Config.CombatScale;
            _poolRoot = new GameObject("Runtime Pools");
            _poolRoot.transform.SetParent(transform, false);
            _hookLine = CreateGrappleLine("Grapple rope", RopePoints, .055f, Tint(0xb8c4d1ff), true);
            _hookTip = CreateGrappleLine("Grappling hook", HookOutline.Length, .074f, Tint(0xe4f0ffff), false);
            _hookTip.transform.localScale = Vector3.one * _combatScale;
            _hookTip.SetPositions(HookOutline);
            _deflectedBulletTint = new MaterialPropertyBlock();
            _deflectedBulletTint.SetColor(BaseColor, new Color(.66f, 2.0f, 2.5f));
            _bullets = new Pool<BulletView>(CreateBullet, view => view.Root);
            _loot = new Pool<SpriteRenderer>(() => CreateSprite("Loot", _poolRoot.transform), sprite => sprite.gameObject);
            _sparks = new Pool<SpriteRenderer>(() => CreateSprite("Spark", _poolRoot.transform, sparkSprite), sprite => sprite.gameObject);
            CreateSmokeSprite();
            _smoke = new Pool<SpriteRenderer>(() => CreateSprite("Smoke", _poolRoot.transform, _smokeSprite), sprite => sprite.gameObject);
            _ground = new GroundEffects(terrain, groundMeshFilter.transform);
            CreateRoleVisuals();
            groundMeshFilter.sharedMesh = _ground.Mesh;
        }

        internal void Render(NightRun run, NightFeedback feedback, NightTrialSettings settings, float clock, Vector3 grappleHand)
        {
            if (_ground == null)
                return;
            _ground.Begin();
            DrawTelegraphs(run, settings);
            if (run.Expedition is { StormActive: true } expedition)
                _ground.Band(expedition.Center, expedition.Radius - 11, expedition.Radius + 26, 0, 2 * Math.PI,
                    Tint(0xa680e8ff, .9f), Tint(0x9c4ddfff, .08f), .075f);
            DrawGroundBursts(feedback);
            DrawBullets(run.Bullets);
            DrawSmoke(run);
            DrawGrapple(run, grappleHand);
            DrawRoleEffects(run, settings);
            DrawLoot(run, clock);
            DrawSparks(feedback);
            DrawTrails(feedback);
            DrawNumbers(feedback.Labels);
            _ground.Submit();
        }

        private void DrawTelegraphs(NightRun run, NightTrialSettings settings)
        {
            if (run.Expedition == null)
                DrawEnemyTelegraph(run.Enemy, settings);
            else
                foreach (var enemy in run.Enemies)
                    DrawEnemyTelegraph(enemy, settings);
            DrawPlayerTelegraph(run.Player, settings);
        }

        private void DrawEnemyTelegraph(NightEnemy target, NightTrialSettings settings)
        {
            if (target is { Hp: > 0, Mode: NightEnemyMode.Telegraph } enemy)
            {
                if (enemy.Intent == NightEnemyIntent.Shockwave)
                {
                    double reach = enemy.ShockwaveReach;
                    float charge = Mathf.Clamp01(enemy.Frame / (float)enemy.Windup(settings));
                    _ground.Band(enemy.Position, 0, reach, 0, 2 * Math.PI,
                        Tint(0xff7633ff, .05f), Tint(0xff7633ff, .12f), .08f);
                    _ground.Band(enemy.Position, reach - 6, reach, 0, 2 * Math.PI,
                        Tint(0xffbb6bff, .46f), Tint(0xffc875ff, .98f), .10f);
                    _ground.Band(enemy.Position, 0, reach * charge, 0, 2 * Math.PI,
                        Tint(0xff8c38ff, .12f), Tint(0xffb45fff, .26f), .115f);
                    return;
                }
                bool sweep = enemy.Intent == NightEnemyIntent.Sweep;
                double radius = sweep ? enemy.SweepReach : 250;
                double arc = sweep ? 1.36 : enemy.CurrentFanProjectiles / 2 * .25 + .04;
                float progress = Mathf.Clamp01(enemy.Frame / (float)enemy.Windup(settings));
                Color warning = Tint(0xf04c35ff, .13f + progress * .20f);
                Color edge = Tint(0xffa568ff, .75f + progress * .25f);
                _ground.Band(enemy.Position, 0, radius, enemy.Facing - arc, enemy.Facing + arc,
                    Tint(0xe64e36ff, .07f), warning, .07f);
                _ground.Band(enemy.Position, 0, radius * progress, enemy.Facing - arc, enemy.Facing + arc,
                    Tint(0xffa044ff, .1f), Tint(0xffa044ff, .31f), .083f);
                _ground.Band(enemy.Position, radius - 4, radius, enemy.Facing - arc, enemy.Facing + arc,
                    warning, edge, .095f);
                if (sweep)
                {
                    _ground.Guide(enemy.Position, enemy.Facing - arc, radius, 2.5, edge, .09f);
                    _ground.Guide(enemy.Position, enemy.Facing + arc, radius, 2.5, edge, .09f);
                }
                else
                {
                    int sides = enemy.CurrentFanProjectiles / 2;
                    for (int i = -sides; i <= sides; i++)
                        _ground.Guide(enemy.Position, enemy.Facing + i * .25, 205 + progress * 110, 2.5, edge, .10f);
                }
            }
        }

        private void DrawPlayerTelegraph(NightPlayer player, NightTrialSettings settings)
        {
            if (player.ActionKind == NightActionKind.BlastCharge)
            {
                var at = player.Action.Target;
                float charge = Mathf.InverseLerp(settings.BlastMinCharge, settings.BlastFullCharge, player.ActionFrame);
                double radius = settings.BlastRadius * (.72 + .28 * charge);
                _ground.Band(at, radius - 4, radius, 0, Math.PI * 2, Tint(0xff7949ff, .2f),
                    Tint(0xffa251ff, .34f + .62f * charge), .10f);
            }
            if (player.ActionKind != NightActionKind.Art || player.ActionFrame >= settings.ArtFirstSlash)
                return;

            float pulse = player.ActionFrame / (float)settings.ArtFirstSlash;
            for (int i = -1; i <= 1; i += 2)
            {
                double angle = player.Action.Angle + i * .20;
                _ground.Guide(player.Position, angle, 326, 8, Tint(0xe9a25eff, .38f), .09f);
                _ground.Guide(player.Position, angle, 326 * pulse, 3, Tint(0xffe4a0ff), .11f);
            }
        }

        private void DrawGroundBursts(NightFeedback feedback)
        {
            foreach (var arc in feedback.Arcs)
            {
                float fade = arc.Ttl / (float)arc.Life;
                bool fire = arc.Color == FireSweepColor;
                double edge = arc.Radius * (1 + (1 - fade) * (fire ? .16 : .045));
                double inner = edge * (fire ? .55 : arc.Thick ? .76 : .86);
                _ground.Band(arc.Position, inner, edge, arc.Start, arc.End,
                    Tint(arc.Color, 0), Tint(arc.Color, fade * .92f), .11f);
                _ground.Band(arc.Position, edge - (fire ? 8 : 3), edge, arc.Start, arc.End,
                    Tint(arc.Color, fade * .80f), Tint(0xffe6b8ff, fade), .128f);
            }

            foreach (var ring in feedback.Rings)
            {
                float fade = ring.Ttl / (float)ring.Life;
                double radius = ring.Radius * (1.05 - fade * .68);
                _ground.Band(ring.Position, Math.Max(0, radius - ring.Width * 2), radius, 0, Math.PI * 2,
                    Tint(ring.Color, 0), Tint(ring.Color, fade), .105f);
            }
        }

        private LineRenderer CreateGrappleLine(string name, int points, float width, Color color, bool worldSpace)
        {
            var root = new GameObject(name);
            root.transform.SetParent(_poolRoot.transform, false);
            var line = root.AddComponent<LineRenderer>();
            line.sharedMaterial = groundRenderer.sharedMaterial;
            line.useWorldSpace = worldSpace;
            line.positionCount = points;
            line.widthMultiplier = width * (worldSpace ? _combatScale : 1f);
            line.startColor = line.endColor = color;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.enabled = false;
            return line;
        }

        private void DrawGrapple(NightRun run, Vector3 hand)
        {
            var action = run.Player.Action;
            bool flyingHook = action.Kind == NightActionKind.Grapple && action.Frame >= action.Windup;
            bool attached = action.Kind is NightActionKind.GrappleLatch or NightActionKind.GrapplePull;
            _hookLine.enabled = _hookTip.enabled = flyingHook || attached;
            if (!flyingHook && !attached)
                return;

            var targetPoint = action.Target;
            double targetHeight = action.TargetHeight;
            if (attached && action.HookEnemy && run.Enemy is { Hp: > 0 } enemy)
            {
                targetPoint = enemy.Position;
                targetHeight = terrain.LogicToWorld(targetPoint).y * terrain.Config.LogicUnitsPerMeter;
            }
            var anchor = terrain.ProjectileToWorld(targetPoint, targetHeight + (action.HookEnemy ? 45 : 12));
            var tip = flyingHook ? Vector3.Lerp(hand, anchor, (float)action.GrappleShotProgress) : anchor;
            var bearing = anchor - hand;
            var flat = Vector3.ProjectOnPlane(bearing, Vector3.up);
            var side = Vector3.Cross(Vector3.up, flat.normalized);
            float progress = flyingHook ? (float)action.GrappleShotProgress : action.Frame / (float)action.Duration;
            float slack = flyingHook
                ? .26f * Mathf.Sin(Mathf.PI * progress)
                : action.Kind == NightActionKind.GrappleLatch
                    ? .32f * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.18f, .78f, progress))) : 0f;
            for (int i = 0; i < RopePoints; i++)
            {
                float t = i / (RopePoints - 1f);
                float wave = slack * Mathf.Sin(Mathf.PI * t) * _combatScale;
                _hookLine.SetPosition(i, Vector3.Lerp(hand, tip, t) + side * (wave * Mathf.Cos(t * 9f - progress * 11f)) -
                    Vector3.up * wave * .54f);
            }

            _hookLine.widthMultiplier = (slack < .03f ? .061f : .052f) * _combatScale;
            if (bearing.sqrMagnitude > .0001f)
                _hookTip.transform.rotation = Quaternion.LookRotation(bearing);
            _hookTip.transform.position = tip;
        }

        private void DrawBullets(List<NightBullet> bullets)
        {
            _bullets.Begin();
            foreach (var bullet in bullets)
            {
                BulletView view = _bullets.Take();
                Vector3 ground = terrain.LogicToWorld(bullet.Position);
                view.Head.transform.position = terrain.ProjectileToWorld(bullet.Position, bullet.Height);
                view.Head.SetPropertyBlock(bullet.Deflected ? _deflectedBulletTint : null);
                view.Tail.startColor = bullet.Deflected ? Tint(0xa4edffff, .95f) : Tint(0xffb358ff, .82f);
                view.Tail.endColor = bullet.Deflected ? Tint(0x58b8fbff, 0f) : Tint(0xf05c37ff, 0f);
                NightGroundVisuals.PlaceShadow(view.Shadow, terrain, ground);
                // 用弹道速度还原拖尾，弹丸列表压缩时也不会留下跨弹幕的连线。
                float length = Mathf.Min(10, (bullet.Deflected ? 24 : BulletLifetimeSteps) - bullet.Ttl);
                for (int i = 0; i < BulletTailPoints; i++)
                {
                    double offset = length * i / (BulletTailPoints - 1);
                    view.Tail.SetPosition(i, terrain.ProjectileToWorld(bullet.Position - bullet.Velocity * offset, bullet.Height));
                }
            }
            _bullets.End();
        }

        private void CreateSmokeSprite()
        {
            const int size = 48;
            _smokeTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Diffuse smoke",
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var point = new Vector2(x / (size - 1f) * 2f - 1f, y / (size - 1f) * 2f - 1f);
                    float noise = Mathf.PerlinNoise(point.x * 2.6f + 3f, point.y * 2.6f + .87f);
                    float edge = Mathf.Clamp01(1f - point.magnitude);
                    float density = Mathf.SmoothStep(0f, 1f, edge) * (.36f + noise * .64f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(density) * 255f));
                }
            }
            _smokeTexture.SetPixels32(pixels);
            _smokeTexture.Apply(false, true);
            _smokeSprite = Sprite.Create(_smokeTexture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }

        private void DrawSmoke(NightRun run)
        {
            _smoke.Begin();
            foreach (var shot in run.SmokeShots)
            {
                bool heavy = shot.Attack.Kind == NightActionKind.Heavy;
                int puffCount = heavy ? 9 : 5;
                float spread = (float)shot.Progress;
                float radius = Meters(shot.Radius);
                var center = terrain.ProjectileToWorld(shot.Position, shot.Height);
                for (int i = puffCount - 1; i >= 0; i--)
                {
                    var at = terrain.ProjectileToWorld(shot.PuffCenter(i), shot.Height);
                    if (i > 0 && !terrain.IsProjectilePathClear(center, at))
                        continue;

                    var sprite = _smoke.Take();
                    float shade = i == 0 ? .94f : heavy ? .55f : .68f;
                    sprite.color = Tint(i == 0 ? 0xe5dbfaff : 0xa797c9ff, (float)shot.Opacity * shade);
                    float size = radius * (i == 0 ? 2f : 1.15f + .12f * (i % 3));
                    sprite.transform.localScale = Vector3.one * size;
                    at.y += .07f * (i % 4) * _combatScale + radius * spread * .24f;
                    PlaceSprite(sprite, at, i * 37f + spread * 55f);
                }
            }
            _smoke.End();
        }

        private void DrawLoot(NightRun run, float clock)
        {
            _loot.Begin();
            foreach (NightLoot item in run.Loot)
            {
                if (item.BoonReward is { } reward && !reward.IsAvailable(0))
                    continue;
                if (item.IsChest || item.Kind is NightLootKind.Anvil or NightLootKind.Merchant or NightLootKind.GaolSeal)
                    continue;
                SpriteRenderer sprite = _loot.Take();
                sprite.sprite = item.Kind switch
                {
                    NightLootKind.Orb or NightLootKind.Shrine or NightLootKind.LostExperience or NightLootKind.Boon or NightLootKind.Beacon or NightLootKind.RestFlame => orbSprite,
                    NightLootKind.Supply => medicineSprite,
                    NightLootKind.Weapon => weaponSprite,
                    _ => medicineSprite
                };
                Color tint = item.Kind switch
                {
                    NightLootKind.Boon => Tint(NightBoonCatalog.GodColor(item.BoonReward.God)),
                    NightLootKind.Beacon => Tint(item.ShrineUsed ? 0x7491bdff : 0x8fe8e0ff),
                    NightLootKind.RestFlame => Tint(0xf4a460ff),
                    NightLootKind.Medicine => Tint(0xffa082ff),
                    NightLootKind.Shrine => Tint(0x8cddf1ff),
                    NightLootKind.Supply => Tint(0x9ceac0ff),
                    NightLootKind.SmithingStone => Tint(0xd0b5ffff),
                    NightLootKind.LostExperience => Tint(0xffc36eff),
                    _ => Tint(_tierColors[(int)item.Tier])
                };
                bool nearby = item == run.Nearby;
                float bob = Mathf.Sin(clock * 4f + (float)item.Position.X * .03f) * .08f;
                sprite.color = Color.Lerp(tint, Color.white, nearby ? .63f : .35f);
                sprite.transform.localScale = Vector3.one * (nearby ? .53f : .45f);
                PlaceSprite(sprite, item.Position, (item.Kind is NightLootKind.Orb or NightLootKind.Boon or NightLootKind.Beacon ? .72f : .44f) + bob);
                double radius = nearby ? 35 : 26;
                _ground.Band(item.Position, radius - 4, radius, 0, 2 * Math.PI, Tint(0x00000000),
                    Color.Lerp(tint, Tint(0xffe7aeff), nearby ? 1f : .15f), .085f);
            }
            _loot.End();
        }

        private void DrawSparks(NightFeedback feedback)
        {
            _sparks.Begin();
            foreach (var particle in feedback.Particles)
            {
                SpriteRenderer sprite = _sparks.Take();
                sprite.color = Tint(particle.Color, particle.Ttl / (float)particle.Life);
                sprite.transform.localScale = Vector3.one * ((.028f + (float)particle.Size * .027f) * _combatScale);
                PlaceSprite(sprite, particle.Position, Mathf.Max(.08f, Meters(particle.Height)), (float)particle.Rise * 11f);
            }
            foreach (var impact in feedback.Impacts)
            {
                SpriteRenderer sprite = _sparks.Take();
                float fade = impact.Ttl / (float)impact.Life;
                sprite.color = Tint(impact.Kind == NightImpactKind.Light ? 0xffe5aeff : 0xffb564ff, fade);
                sprite.transform.localScale = Vector3.one * ((.40f + (1f - fade) * .25f) * _combatScale);
                PlaceSprite(sprite, impact.Position, 1.03f * _combatScale, -(float)impact.Angle * Mathf.Rad2Deg);
            }
            _sparks.End();
        }

        private void DrawTrails(NightFeedback feedback)
        {
            foreach (var trail in feedback.Trails)
            {
                var side = NightPoint.Unit(trail.Facing + Math.PI / 2) * 10;
                double rear = trail.Facing + Math.PI;
                float opacity = trail.Ttl / 13f * .55f;
                _ground.Guide(trail.Position + side, rear, 31, 3, Tint(0x9be2ddff, opacity), .09f);
                _ground.Guide(trail.Position - side, rear, 24, 2.5, Tint(0x9be2ddff, opacity * .72f), .09f);
            }
        }

        private void DrawNumbers(List<NightLabel> effects)
        {
            var panel = _labelLayer?.panel;
            if (panel == null)
                return;

            while (_numbers.Count < effects.Count)
            {
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList("damage-number");
                label.style.position = Position.Absolute;
                label.style.width = 110;
                label.style.height = 36;
                label.style.unityTextOutlineWidth = 1.6f;
                _labelLayer.Add(label);
                _numbers.Add(label);
            }
            for (int i = 0; i < _numbers.Count; i++)
            {
                Label label = _numbers[i];
                if (i >= effects.Count)
                {
                    label.style.display = DisplayStyle.None;
                    continue;
                }

                var effect = effects[i];
                Vector3 screen = viewCamera.WorldToScreenPoint(terrain.LogicToWorld(effect.Position, Meters(effect.Height)));
                bool visible = screen.z > 0 && viewCamera.pixelRect.Contains(new Vector2(screen.x, screen.y));
                label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                if (!visible)
                    continue;

                Vector2 point = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screen.x, Screen.height - screen.y));
                label.style.left = point.x - 55;
                label.style.top = point.y - 18;
                label.style.fontSize = effect.Big ? 27 : 21;
                label.style.color = Tint(effect.Color);
                label.style.opacity = Mathf.Clamp01(effect.Ttl / 12f);
                if (label.text != effect.Text)
                    label.text = effect.Text;
            }
        }

        private BulletView CreateBullet()
        {
            var root = new GameObject("Flying Bullet");
            root.transform.SetParent(_poolRoot.transform, false);
            var head = new GameObject("Ember", typeof(MeshFilter), typeof(MeshRenderer));
            head.transform.SetParent(root.transform, false);
            head.transform.localScale = Vector3.one * (.23f * _combatScale);
            head.GetComponent<MeshFilter>().sharedMesh = bulletMesh;
            var headRenderer = head.GetComponent<MeshRenderer>();
            headRenderer.sharedMaterial = bulletMaterial;
            headRenderer.shadowCastingMode = ShadowCastingMode.Off;
            headRenderer.receiveShadows = false;

            var tail = root.AddComponent<LineRenderer>();
            tail.sharedMaterial = groundRenderer.sharedMaterial;
            tail.useWorldSpace = true;
            tail.shadowCastingMode = ShadowCastingMode.Off;
            tail.receiveShadows = false;
            tail.positionCount = BulletTailPoints;
            tail.startWidth = .18f * _combatScale;
            tail.endWidth = .025f * _combatScale;
            var shadow = CreateSprite("Shadow", root.transform, shadowSprite);
            shadow.transform.localScale = Vector3.one * (.27f * _combatScale);
            return new BulletView(root, headRenderer, tail, shadow.transform);
        }

        private SpriteRenderer CreateSprite(string objectName, Transform parent, Sprite sprite = null)
        {
            var instance = new GameObject(objectName, typeof(SpriteRenderer));
            instance.transform.SetParent(parent, false);
            var renderer = instance.GetComponent<SpriteRenderer>();
            renderer.sharedMaterial = spriteMaterial;
            renderer.sprite = sprite;
            return renderer;
        }

        private void PlaceSprite(SpriteRenderer sprite, NightPoint point, float altitude, float rotation = 0)
            => PlaceSprite(sprite, terrain.LogicToWorld(point, altitude), rotation);

        private void PlaceSprite(SpriteRenderer sprite, Vector3 at, float rotation)
        {
            var facing = NightBillboard.FacingCamera(viewCamera, at);
            sprite.transform.SetPositionAndRotation(at, facing * Quaternion.Euler(0f, 0f, rotation));
        }

        private float Meters(double units) => (float)(units / terrain.Config.LogicUnitsPerMeter);

        internal void Release()
        {
            if (_ground != null)
            {
                if (groundMeshFilter)
                    groundMeshFilter.sharedMesh = null;
                Destroy(_ground.Mesh);
                _ground = null;
            }
            if (_poolRoot)
            {
                _poolRoot.SetActive(false);
                Destroy(_poolRoot);
                _poolRoot = null;
            }
            _bullets = null;
            _hookLine = null;
            _hookTip = null;
            ReleaseRoleVisuals();
            _deflectedBulletTint = null;
            _loot = _sparks = _smoke = null;
            if (_smokeSprite)
                Destroy(_smokeSprite);
            if (_smokeTexture)
                Destroy(_smokeTexture);
            _smokeSprite = null;
            _smokeTexture = null;
            foreach (Label number in _numbers)
                number.RemoveFromHierarchy();
            _numbers.Clear();
            _labelLayer = null;
        }

        private void OnDisable() => Release();

        private static Color Tint(uint rgba, float opacity = 1f)
        {
            Color color = new Color32((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
            color.a *= opacity;
            return color;
        }

        private readonly struct BulletView
        {
            internal readonly GameObject Root;
            internal readonly MeshRenderer Head;
            internal readonly Transform Shadow;
            internal readonly LineRenderer Tail;

            internal BulletView(GameObject root, MeshRenderer head, LineRenderer tail, Transform shadow) =>
                (Root, Head, Tail, Shadow) = (root, head, tail, shadow);
        }

        private sealed class Pool<T>
        {
            private readonly List<(T value, GameObject gameObject)> _items = new();
            private readonly Func<T> _create;
            private readonly Func<T, GameObject> _getObject;
            private int _count, _lastCount;

            internal Pool(Func<T> create, Func<T, GameObject> getObject)
            {
                _create = create;
                _getObject = getObject;
            }

            internal void Begin() => _count = 0;

            internal T Take()
            {
                if (_count == _items.Count)
                {
                    T value = _create();
                    _items.Add((value, _getObject(value)));
                }
                var item = _items[_count++];
                if (!item.gameObject.activeSelf)
                    item.gameObject.SetActive(true);
                return item.value;
            }

            internal void End()
            {
                for (int i = _count; i < _lastCount; i++)
                    _items[i].gameObject.SetActive(false);
                _lastCount = _count;
            }
        }

        private sealed class GroundEffects
        {
            private const double SampleSpacingMeters = .45;
            private readonly NightTerrainController _terrain;
            private readonly Transform _meshTransform;
            private readonly List<Vector3> _vertices = new(1024);
            private readonly List<Color32> _colors = new(1024);
            private readonly List<int> _indices = new(4096);

            internal Mesh Mesh { get; } = new() { name = "Night Trial Ground Effects" };

            internal GroundEffects(NightTerrainController terrain, Transform meshTransform)
            {
                _terrain = terrain;
                _meshTransform = meshTransform;
                Mesh.MarkDynamic();
            }

            internal void Begin()
            {
                _vertices.Clear();
                _colors.Clear();
                _indices.Clear();
            }

            internal void Band(NightPoint at, double inner, double outer, double start, double end,
                Color innerColor, Color outerColor, float height)
            {
                if (outer <= inner)
                    return;

                int around = Math.Clamp(Segments((end - start) * outer), 6, 128);
                int across = Math.Clamp(Segments(outer - inner), 1, 24);
                int first = _vertices.Count;
                for (int column = 0; column <= around; column++)
                {
                    NightPoint ray = NightPoint.Unit(start + (end - start) * column / around);
                    for (int row = 0; row <= across; row++)
                    {
                        float t = row / (float)across;
                        Add(at + ray * (inner + (outer - inner) * t), Color.Lerp(innerColor, outerColor, t), height);
                        if (column > 0 && row > 0)
                            Quad(first + column * (across + 1) + row, across + 1);
                    }
                }
            }

            internal void Guide(NightPoint at, double angle, double length, double width, Color color, float height)
            {
                if (length <= 0)
                    return;

                NightPoint ray = NightPoint.Unit(angle);
                NightPoint side = NightPoint.Unit(angle + Math.PI / 2) * (width * .5);
                int steps = Math.Clamp(Segments(length), 1, 64);
                int first = _vertices.Count;
                for (int step = 0; step <= steps; step++)
                {
                    NightPoint center = at + ray * (length * step / steps);
                    Add(center - side, color, height);
                    Add(center + side, color, height);
                    if (step > 0)
                        Quad(first + step * 2 + 1, 2);
                }
            }

            private int Segments(double length) =>
                (int)Math.Ceiling(length / (_terrain.Config.LogicUnitsPerMeter * SampleSpacingMeters));

            private void Add(NightPoint point, Color color, float height)
            {
                _vertices.Add(_meshTransform.InverseTransformPoint(_terrain.LogicToWorld(point, height)));
                _colors.Add(color);
            }

            private void Quad(int corner, int stride)
            {
                _indices.Add(corner - stride - 1);
                _indices.Add(corner - stride);
                _indices.Add(corner);
                _indices.Add(corner - stride - 1);
                _indices.Add(corner);
                _indices.Add(corner - 1);
            }

            internal void Submit()
            {
                Mesh.Clear();
                Mesh.SetVertices(_vertices);
                Mesh.SetColors(_colors);
                Mesh.SetTriangles(_indices, 0);
            }
        }
    }
}
