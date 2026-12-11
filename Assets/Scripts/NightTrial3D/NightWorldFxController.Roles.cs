using System;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed partial class NightWorldFxController
    {
        private Pool<MeshRenderer> _magicBolts;
        private Pool<Transform> _traps;
        private Transform _summon, _summonBody, _summonEyes, _summonArms;
        private MeshRenderer _summonSurface;
        private MaterialPropertyBlock _roleTint;

        private void CreateRoleVisuals()
        {
            _roleTint = new MaterialPropertyBlock();
            _magicBolts = new Pool<MeshRenderer>(() => RoleMesh("Magic projectile", _poolRoot.transform),
                renderer => renderer.gameObject);
            _traps = new Pool<Transform>(CreateTrap, trap => trap.gameObject);
        }

        private void DrawRoleEffects(NightRun run, NightTrialSettings settings)
        {
            var effects = run.RoleEffects;
            var player = run.Player;
            var action = player.Action;
            if (action.Kind is NightActionKind.Grapple or NightActionKind.GrappleLatch or NightActionKind.GrapplePull &&
                !action.HookEnemy)
                DrawRoleCircle(action.Target, 27, 0xd2e3ecff, .78f);
            if (action.Kind == NightActionKind.RoleCast && run.Role == NightRole.SmokeMage && action.Frame < action.Windup)
            {
                double radius = action.FollowUp ? (action.Element == NightElement.Poison ? settings.MagePoisonRadius : 35)
                    : settings.MageFieldRadius;
                DrawRoleCircle(action.Target, radius, NightCombat.ElementColor(action.Element), .75f);
            }
            if (action.Kind == NightActionKind.RogueShadow && action.Frame < action.Windup)
                DrawRoleCircle(action.Target, 26, 0xc1afe7ff, .74f);
            if (action.Kind == NightActionKind.RogueBarrage && action.Frame < 7)
                DrawRoleCircle(action.Target, settings.RogueBarrageRadius, 0xc1afe7ff, .8f);
            if (run.Player.ActionKind == NightActionKind.BardConcert)
            {
                DrawRoleCircle(run.Player.Position, settings.ConcertRadius, 0xe7b975ff, .38f);
                DrawRoleCircle(run.Player.Position, settings.AudienceRadius, 0xffdb9cff, .89f);
            }
            if (effects.BardBoostUntil > run.Frame)
                DrawRoleCircle(run.Player.Position, 37, 0xffd993ff, .77f);
            if (effects.Field.Until > run.Frame)
            {
                var field = effects.Field;
                uint color = NightCombat.ElementColor(field.Element);
                DrawRoleCircle(field.Position, settings.MageFieldRadius, color, .85f);
                DrawRoleCircle(field.Position, Math.Max(4, settings.MageFieldRadius - 19), color, .47f);
                for (int i = 0; i < 6; i++)
                {
                    double angle = i * Math.PI / 3 + run.Frame * .005;
                    _ground.Guide(field.Position + NightPoint.Unit(angle) * 55, angle + Math.PI * .5,
                        30, 2, Tint(color, .58f), .098f);
                }
            }
            if (run.Enemy is { Hp: > 0 } enemy)
            {
                if (effects.EnemyRootUntil > run.Frame)
                    DrawRoleCircle(enemy.Position, 53, 0xff975dff, .91f);
                else if (effects.MarkUntil > run.Frame)
                {
                    DrawRoleCircle(enemy.Position, 53, 0xffc974ff, .83f);
                    DrawRoleCircle(enemy.Position, 44, 0xffb36fff, .55f);
                }
            }

            _magicBolts.Begin();
            foreach (var bolt in effects.Bolts)
            {
                var mesh = _magicBolts.Take();
                var direction = new Vector3((float)bolt.Direction.X, 0f, -(float)bolt.Direction.Y);
                mesh.transform.SetPositionAndRotation(terrain.ProjectileToWorld(bolt.Position, bolt.Height), Quaternion.LookRotation(direction));
                float weight = bolt.Attack.Kind == NightActionKind.Heavy ? 1.55f : 1f;
                var size = bolt.BowDamage > 0 ? new Vector3(.065f, .065f, .76f) : new Vector3(.19f, .19f, .47f);
                uint color = bolt.BowDamage > 0 ? (bolt.Attack.Perfect ? 0xfff1beffu : 0xe2d2acffu)
                    : NightCombat.ElementColor(bolt.Element);
                mesh.transform.localScale = size * (_combatScale * weight);
                RoleTint(mesh, Tint(color) * 1.6f);
            }
            foreach (var trace in effects.Traces)
            {
                if (trace.Until <= run.Frame)
                    continue;
                var from = terrain.ProjectileToWorld(trace.From, trace.Height);
                var to = terrain.LogicToWorld(trace.To, .11f);
                var direction = to - from;
                if (direction.sqrMagnitude < .001f)
                    continue;
                var mesh = _magicBolts.Take();
                float fade = Mathf.Clamp01((trace.Until - run.Frame) / 7f);
                mesh.transform.SetPositionAndRotation(Vector3.Lerp(from, to, .72f), Quaternion.LookRotation(direction));
                float width = Mathf.Lerp(.028f, .073f, fade) * _combatScale;
                mesh.transform.localScale = new Vector3(width, width, direction.magnitude * (.21f + .22f * fade));
                RoleTint(mesh, Tint(trace.Color) * (1.10f + fade));
            }
            _magicBolts.End();

            _traps.Begin();
            foreach (var trap in effects.Traps)
            {
                Transform marker = _traps.Take();
                marker.position = terrain.LogicToWorld(trap.Position, .045f);
                marker.localScale = Vector3.one * _combatScale;
                DrawRoleCircle(trap.Position, settings.HunterTrapRadius, 0xf1b477ff, trap.ArmedAt > run.Frame ? .28f : .75f);
            }
            _traps.End();
            DrawSummon(run, settings);
        }

        private void DrawRoleCircle(NightPoint at, double radius, uint color, float opacity) =>
            _ground.Band(at, Math.Max(0, radius - 3), radius, 0, 2 * Math.PI, Tint(color, opacity * .30f), Tint(color, opacity), .094f);

        private void DrawSummon(NightRun run, NightTrialSettings settings)
        {
            var helper = run.RoleEffects.Summon;
            if (helper == null)
            {
                if (_summon)
                    _summon.gameObject.SetActive(false);
                return;
            }

            if (!_summon)
                CreateSummon();
            _summon.gameObject.SetActive(true);
            _summon.position = terrain.LogicToWorld(helper.Position);
            float life = Mathf.Clamp01((helper.Until - run.Frame) / 32f);
            _summon.localScale = Vector3.one * (_combatScale * (.24f + .76f * life));
            bool fire = helper.Element == NightElement.Fire;
            bool poison = helper.Element == NightElement.Poison;
            _summonArms.gameObject.SetActive(fire);
            _summonEyes.gameObject.SetActive(!poison);
            float breath = 1f + .08f * Mathf.Sin(run.Frame * .15f);
            _summonBody.localPosition = new Vector3(0f, fire ? .57f : poison ? .11f : .30f, 0f);
            _summonBody.localScale = fire ? new Vector3(.41f, .86f * breath, .41f)
                : poison ? new Vector3(1.2f, .17f, 1.03f)
                : new Vector3(.83f, .51f * breath, .68f);
            var shade = helper.Element == NightElement.Neutral
                ? new Color(.79f, .82f, .84f) : Tint(NightCombat.ElementColor(helper.Element));
            RoleTint(_summonSurface, shade);
            uint color = NightCombat.ElementColor(helper.Element);
            double angle = 2 * Math.PI * Math.Clamp((double)helper.Hp / helper.MaxHealth, 0, 1);
            _ground.Band(helper.Position, 33, 36, 0, angle, Tint(color, .37f), Tint(color, life), .105f);
            if (poison)
                DrawRoleCircle(helper.Position, settings.MagePoisonRadius, color, .48f);
        }

        private void CreateSummon()
        {
            _summon = new GameObject("Elemental companion").transform;
            _summon.SetParent(_poolRoot.transform, false);
            _summonSurface = RoleMesh("Faceted body", _summon);
            _summonBody = _summonSurface.transform;
            _summonEyes = new GameObject("Slime eyes").transform;
            _summonEyes.SetParent(_summon, false);
            _summonArms = new GameObject("Fire arms").transform;
            _summonArms.SetParent(_summon, false);
            for (int side = -1; side <= 1; side += 2)
            {
                var eye = RoleMesh("Eye", _summonEyes);
                eye.transform.localPosition = new Vector3(side * .14f, .34f, .29f);
                eye.transform.localScale = new Vector3(.10f, .10f, .07f);
                RoleTint(eye, new Color(.10f, .12f, .14f));

                var arm = RoleMesh("Fire arm", _summonArms);
                arm.transform.localPosition = new Vector3(side * .26f, .53f, 0f);
                arm.transform.localScale = new Vector3(.22f, .36f, .22f);
                RoleTint(arm, new Color(1.42f, .49f, .18f));
            }
        }

        private Transform CreateTrap()
        {
            var root = new GameObject("Hunter trap").transform;
            root.SetParent(_poolRoot.transform, false);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * .25f;
                var jaw = RoleMesh("Iron jaw", root);
                var jawTransform = jaw.transform;
                jawTransform.localPosition = new Vector3(Mathf.Sin(angle) * .39f, .09f, Mathf.Cos(angle) * .39f);
                jawTransform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                jawTransform.localScale = new Vector3(.32f, .22f, .16f);
                RoleTint(jaw, (i & 1) == 0 ? new Color(.61f, .45f, .30f) : new Color(.38f, .41f, .44f));
            }
            var plate = RoleMesh("Pressure plate", root);
            plate.transform.localPosition = Vector3.up * .06f;
            plate.transform.localScale = new Vector3(.34f, .10f, .34f);
            RoleTint(plate, new Color(.89f, .60f, .32f));
            return root;
        }

        private MeshRenderer RoleMesh(string name, Transform parent)
        {
            var node = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            node.transform.SetParent(parent, false);
            node.GetComponent<MeshFilter>().sharedMesh = bulletMesh;
            var renderer = node.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = bulletMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return renderer;
        }

        private void RoleTint(MeshRenderer mesh, Color color)
        {
            _roleTint.SetColor(BaseColor, color);
            mesh.SetPropertyBlock(_roleTint);
        }

        private void ReleaseRoleVisuals()
        {
            _magicBolts = null;
            _traps = null;
            _summon = _summonBody = _summonEyes = _summonArms = null;
            _summonSurface = null;
            _roleTint = null;
        }
    }
}
