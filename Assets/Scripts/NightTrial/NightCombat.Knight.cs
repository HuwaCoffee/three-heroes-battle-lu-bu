using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private const double ParryHalfArc = Math.PI / 3;
        private const double GrappleHandHeight = 55;
        private const double HookHitRadius = 35;
        private const double HookSpeed = 48;
        private const double GrappleTravelSpeed = 22;

        private bool BeginParry()
        {
            _input.Consume(NightInputAction.Parry);
            if (_run.Offhand != NightOffhand.Buckler || !Spend(_settings.ParryStamina, 0))
                return false;

            Player.Facing = Aim();
            Player.Action = new NightActionState
            {
                Kind = NightActionKind.Parry, Angle = Player.Facing,
                Duration = _settings.ParryStart + _settings.ParryFrames + _settings.ParryRecovery
            };
            return true;
        }

        private bool TryParry(double incomingDirection)
        {
            var action = Player.Action;
            if (action.Kind != NightActionKind.Parry ||
                action.Frame < _settings.ParryStart || action.Frame >= _settings.ParryStart + _settings.ParryFrames ||
                Math.Abs(AngleGap(incomingDirection, action.Angle)) > ParryHalfArc)
                return false;

            _feedback.Arc(Player.Position, 64, action.Angle, ParryHalfArc, 0xb7e8ffff, true, 12);
            _feedback.Play(NightSound.Dodge);
            _feedback.Banner("弹反", 24);
            _feedback.Kick(3);
            return true;
        }

        private void ParryEnemy(NightEnemy enemy)
        {
            enemy.Poise = Math.Max(0, enemy.Poise - _settings.ParryPoise);
            enemy.Intent = NightEnemyIntent.None;
            if (enemy.Poise == 0)
            {
                BreakEnemy(enemy);
                return;
            }
            enemy.Mode = NightEnemyMode.Stagger;
            enemy.Frame = 0;
        }

        private bool TryLastStand(NightPlayer player, int damage)
        {
            if (_run.Role != NightRole.Knight || _run.LastStandUsed || damage < player.Hp)
                return false;

            _run.LastStandUsed = true;
            _run.DamageTaken += player.Hp - 1;
            player.Hp = 1;
            player.Immune = _settings.LastStandFrames;
            _feedback.Ring(player.Position, 78, 0xffe58fff, 4, 32);
            _feedback.Banner("护命 · 免疫伤害", 42);
            _feedback.Play(NightSound.Dodge);
            return true;
        }

        private bool BeginGrapple()
        {
            _input.Consume(NightInputAction.Skill);
            var from = Player.Position;
            double angle = Aim();
            var direction = NightPoint.Unit(angle);
            double startHeight = ArenaSpace.GroundHeight(from);
            bool hooksEnemy = false;
            NightPoint target = default;
            if (_run.Phase == NightPhase.Fight && Enemy is { Hp: > 0 } enemy)
            {
                double distance = NightPoint.Distance(from, enemy.Position);
                double gap = Math.Abs(AngleGap(NightPoint.Angle(from, enemy.Position), angle));
                if (distance <= _settings.GrappleMax && gap <= .13)
                {
                    if (distance < _settings.GrappleMin)
                    {
                        _feedback.Toast("目标太近");
                        return false;
                    }
                    hooksEnemy = CanReachProjectileTarget(from, enemy.Position, startHeight + GrappleHandHeight);
                    if (hooksEnemy)
                        target = enemy.Position;
                }
            }
            if (!hooksEnemy && !ArenaSpace.TryGrappleGround(from, direction, _settings.GrappleMin, _settings.GrappleMax, out target))
            {
                _feedback.Toast("钩索范围内没有可落脚地面");
                return false;
            }
            if (!Spend(0, _settings.GrappleFp))
                return false;

            Player.SkillCooldown = _settings.GrappleCooldown;
            Player.Facing = angle;
            Player.Action = new NightActionState
            {
                Kind = NightActionKind.Grapple, Angle = angle, Start = from, Target = target,
                StartHeight = startHeight, TargetHeight = ArenaSpace.GroundHeight(target),
                HookEnemy = hooksEnemy, Duration = (int)Math.Ceiling(NightPoint.Distance(from, target) / HookSpeed)
            };
            _feedback.Play(NightSound.Slash);
            return true;
        }

        private bool StepKnightAction(ref NightActionState action)
        {
            switch (action.Kind)
            {
                case NightActionKind.Parry:
                    if (action.Frame == _settings.ParryStart)
                        _feedback.Arc(Player.Position, 52, action.Angle, ParryHalfArc, 0xa9b8caff, false, _settings.ParryFrames);
                    return false;
                case NightActionKind.Grapple:
                    if (action.Frame >= action.Duration)
                        ResolveGrapple(ref action);
                    return true;
                case NightActionKind.GrapplePull:
                    double progress = Math.Min(1, (double)action.Frame / action.Duration);
                    Player.Position = action.Start + (action.Target - action.Start) * progress;
                    if (progress == 1)
                        action = default;
                    return true;
                case NightActionKind.BlastCharge:
                    AimBlast(ref action);
                    if (action.Frame >= _settings.BlastFullCharge ||
                        action.Frame >= _settings.BlastMinCharge && !_input.ArtHeld)
                        ReleaseBlast(ref action);
                    return true;
                default:
                    return false;
            }
        }

        private void ResolveGrapple(ref NightActionState action)
        {
            if (!action.HookEnemy)
            {
                action.Kind = NightActionKind.GrapplePull;
                action.Frame = 0;
                action.Duration = (int)Math.Ceiling(NightPoint.Distance(action.Start, action.Target) / GrappleTravelSpeed);
                _feedback.Ring(action.Target, 28, 0xccd8d6ff, 3, 12);
                return;
            }

            if (Enemy is { Hp: > 0 } enemy && NightPoint.Distance(enemy.Position, action.Target) <= HookHitRadius &&
                CanReachProjectileTarget(Player.Position, enemy.Position, action.StartHeight + GrappleHandHeight))
            {
                bool canPull = enemy.Mode is not (NightEnemyMode.Intro or NightEnemyMode.Telegraph);
                double angle = NightPoint.Angle(Player.Position, enemy.Position);
                HitEnemy(_settings.GrappleDamage, _settings.GrapplePoise, angle, 2, 0, _run.Stats, false);
                if (canPull && enemy.Hp > 0)
                {
                    double maxPull = Math.Max(0, NightPoint.Distance(Player.Position, enemy.Position) - 40);
                    double pull = Math.Min(maxPull, _settings.GrapplePull / Math.Max(1, enemy.GrappleWeight));
                    // 敌人速度每步保留 72%，使总牵引距离贴近配置。
                    enemy.Velocity = NightPoint.Unit(angle) * (-pull * (1 - .72));
                }
                _feedback.Ring(enemy.Position, 35, 0xccd8d6ff, 3, 15);
            }
            action = default;
        }

        private void BeginBlast()
        {
            _input.Consume(NightInputAction.Art);
            Player.Action = new NightActionState { Kind = NightActionKind.BlastCharge };
            AimBlast(ref Player.Action);
            _feedback.Play(NightSound.Heavy);
        }

        private void AimBlast(ref NightActionState action)
        {
            action.Angle = Player.Facing = Aim();
            var from = Player.Position;
            var direction = NightPoint.Unit(action.Angle);
            double height = ArenaSpace.GroundHeight(from) + GrappleHandHeight;
            action.Target = from;
            int steps = (int)Math.Ceiling(_settings.BlastCenter / 15.0);
            for (int i = 1; i <= steps; i++)
            {
                var next = from + direction * Math.Min(i * 15, _settings.BlastCenter);
                if (!ArenaSpace.IsBulletInside(next) || !ArenaSpace.IsProjectilePathClear(action.Target, next, height))
                    break;
                action.Target = next;
            }
        }

        private void ReleaseBlast(ref NightActionState action)
        {
            Player.Energy = 0;
            double charge = Math.Clamp((double)(action.Frame - _settings.BlastMinCharge) /
                (_settings.BlastFullCharge - _settings.BlastMinCharge), 0, 1);
            var from = Player.Position;
            var center = action.Target;
            double height = ArenaSpace.GroundHeight(from) + GrappleHandHeight;
            double radius = _settings.BlastRadius * (.72 + .28 * charge);
            _feedback.Ring(center, radius, 0xff743bff, 11, 27);
            _feedback.Ring(center, radius * .76, 0xffd56aff, 7, 19);
            _feedback.Burst(center, 55, 0xff843bff, 34, 1.7);
            _feedback.Play(NightSound.Fan);
            _feedback.Kick(11, .16);
            if (Enemy is { Hp: > 0 } enemy && NightPoint.Distance(center, enemy.Position) <= radius &&
                Math.Abs(AngleGap(NightPoint.Angle(from, enemy.Position), action.Angle)) < Math.PI / 2 &&
                CanReachProjectileTarget(from, enemy.Position, height))
            {
                int damage = Round(_settings.BlastMinDamage + (_settings.BlastMaxDamage - _settings.BlastMinDamage) * charge);
                int poise = Round(_settings.BlastMinPoise + (_settings.BlastMaxPoise - _settings.BlastMinPoise) * charge);
                HitEnemy(damage, poise, action.Angle, 6, 23, null, true);
                if (charge >= 1 && enemy.Hp > 0)
                {
                    enemy.Weakened = _settings.BlastWeakenFrames;
                    _feedback.Banner("灼伤 · 攻击下降", 40);
                }
            }
            action = new NightActionState { Kind = NightActionKind.BlastRecovery, Angle = action.Angle, Duration = _settings.BlastRecovery };
        }
    }
}
