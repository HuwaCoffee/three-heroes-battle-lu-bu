using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private const double ParryHalfArc = Math.PI / 3;
        private const double GrappleHandHeight = 55;
        private const double HookHitRadius = 35;
        private int _grappleLandingJumpFramesLeft;
        private NightPoint _grappleLandingJumpVelocity;

        private bool BeginParry()
        {
            _input.Consume(NightInputAction.Parry);
            if (_run.Offhand != NightOffhand.Buckler || !Spend(_settings.ParryStamina, 0))
                return false;

            Player.Facing = Aim();
            Player.Action = new NightActionState
            {
                Kind = NightActionKind.Parry, Angle = Player.Facing,
                Duration = _settings.ParryStart + _settings.ParryFrames + Math.Max(_settings.ParryRecovery, _settings.ParryDeflectDelay + 4)
            };
            return true;
        }

        private bool TryParry(double incomingDirection, bool melee = false)
        {
            ref var action = ref Player.Action;
            if (action.Kind != NightActionKind.Parry ||
                action.Frame < _settings.ParryStart || action.Frame >= _settings.ParryStart + _settings.ParryFrames ||
                Math.Abs(AngleGap(incomingDirection, action.Angle)) > ParryHalfArc)
                return false;

            action.ParriedMelee |= melee;
            if (action.ParryContactFrame == 0)
            {
                action.ParryContactFrame = action.Frame;
                var contact = ShieldContact(action.Angle);
                _feedback.Burst(contact, 57, 0xe6f0ffff, 8, .38);
                _feedback.Ring(contact, 24, 0xd6eeffff, 3, 9);
                _feedback.Play(NightSound.Hard);
                _feedback.Kick(3, .025);
            }
            return true;
        }

        private NightPoint ShieldContact(double angle) =>
            Player.Position + NightPoint.Unit(angle) * 24 - NightPoint.Unit(angle + Math.PI / 2) * 11;

        private void ReleaseParry(NightActionState action)
        {
            var contact = ShieldContact(action.Angle);
            _feedback.Arc(contact, 80, action.Angle, 1.23, 0xffdab1ff, true, 14);
            _feedback.Burst(contact + NightPoint.Unit(action.Angle) * 20, 64, 0xffca86ff, 15, .92);
            _feedback.Play(NightSound.Slash);
            _feedback.Banner("弹反", 24);
            _feedback.Kick(6, .07);
            if (action.ParriedMelee && Enemy is { Hp: > 0, Mode: NightEnemyMode.Stagger } enemy)
            {
                var heading = NightPoint.Angle(Player.Position, enemy.Position);
                enemy.Reaction = new NightReaction(NightImpactKind.Finisher, heading, 12);
                enemy.Velocity = NightPoint.Unit(heading) * 6;
            }
        }

        private void DeflectBullet(ref NightBullet bullet, double incomingDirection)
        {
            var action = Player.Action;
            double offset = AngleGap(incomingDirection, action.Angle);
            double side = offset < 0 ? -1 : 1;
            bullet.Velocity = NightPoint.Unit(action.Angle + side * (.43 + Math.Abs(offset) * .32)) * 9;
            bullet.Ttl = 24;
            bullet.DeflectDelay = Math.Max(1, _settings.ParryDeflectDelay - (action.Frame - action.ParryContactFrame));
            bullet.Deflected = true;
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
            bool mouseAim = _input.PointerActive && _input.UseWorldPointer && _input.StickAim.Length <= .18;
            bool hooksEnemy = false;
            NightPoint target = default;
            if (_run.Phase == NightPhase.Fight && Enemy is { Hp: > 0 } enemy &&
                (!mouseAim || _input.WorldPointerHoveringEnemy || NightPoint.Distance(_input.Pointer, enemy.Position) <= HookHitRadius))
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
            double preferred = mouseAim
                ? NightPoint.Distance(from, _input.Pointer)
                : _settings.GrappleDefaultGroundRange;
            if (!hooksEnemy && (!ArenaSpace.TryGrappleGround(from, direction, _settings.GrappleMin, _settings.GrappleMax,
                    out target, preferred) || _run.Expedition is { Stage: NightExpeditionStage.FinalGate } shelter &&
                    NightPoint.Distance(target, shelter.ShelterCenter) > NightExpedition.ShelterRadius))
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
                HookEnemy = hooksEnemy, Windup = _settings.GrappleLaunchFrames,
                Duration = _settings.GrappleLaunchFrames + (int)Math.Ceiling(NightPoint.Distance(from, target) / _settings.GrappleHookSpeed)
            };
            return true;
        }

        private bool StepKnightAction(ref NightActionState action)
        {
            switch (action.Kind)
            {
                case NightActionKind.Parry:
                    if (action.Frame == _settings.ParryStart && action.ParryContactFrame == 0)
                        _feedback.Arc(Player.Position, 46, action.Angle, ParryHalfArc, 0xa9b8caff, false, _settings.ParryFrames);
                    if (action.ParryContactFrame > 0 && action.Frame == action.ParryContactFrame + _settings.ParryDeflectDelay)
                        ReleaseParry(action);
                    return false;
                case NightActionKind.Grapple:
                    if (action.Frame == action.Windup)
                    {
                        _feedback.Burst(Player.Position + NightPoint.Unit(action.Angle) * 20, 48, 0xdee9f0ff, 6, .59);
                        _feedback.Play(NightSound.Slash);
                    }
                    if (action.Frame >= action.Duration)
                        LatchGrapple(ref action);
                    return true;
                case NightActionKind.GrappleLatch:
                    if (action.Frame >= action.Duration)
                        PullGrapple(ref action);
                    return true;
                case NightActionKind.GrapplePull:
                    Player.Position = action.Start + (action.Target - action.Start) * action.GrappleTravelProgress;
                    if (action.Frame >= action.Duration)
                    {
                        _grappleLandingJumpVelocity = action.GrappleJumpVelocity;
                        _grappleLandingJumpFramesLeft = _settings.GrappleLandingJumpFrames;
                        _feedback.Burst(Player.Position, 6, 0xd1b8a0ff, 12, .56);
                        _feedback.Play(NightSound.Dodge);
                        action = default;
                    }
                    return true;
                case NightActionKind.BlastRecovery when action.Frame <= 9:
                    if (action.Frame == 1)
                        _feedback.Trail(Player);
                    Move(Player, NightPoint.Unit(action.Angle) * (-(10 - action.Frame) * action.RecoilScale));
                    return false;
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

        private bool TryCancelGrapple(NightActionState grapple)
        {
            var player = Player;
            if (_input.Has(NightInputAction.Jump))
            {
                player.Action = default;
                if (grapple.FlightHeight is { } jumpHeight)
                    BeginJump(player, grapple.GrappleJumpVelocity, jumpHeight, grapple.Start);
                else
                    BeginJump(player);
                return true;
            }

            var light = grapple.Kind == NightActionKind.GrapplePull ? NightActionKind.Slash : NightActionKind.Light1;
            bool cancelled = (_input.Has(NightInputAction.Dash) && TryBeginDash(_input.Move)) ||
                (_input.Has(NightInputAction.Heavy) && BeginAttack(NightActionKind.Heavy)) ||
                (_input.Has(NightInputAction.Light) && BeginAttack(light));
            if (!cancelled)
                return false;

            if (grapple.FlightHeight is { } height)
                player.Air = new NightAirMotion { Height = height, GrappleOrigin = grapple.Start };
            return true;
        }

        private void LatchGrapple(ref NightActionState action)
        {
            if (action.HookEnemy)
            {
                if (Enemy is not { Hp: > 0 } enemy || NightPoint.Distance(enemy.Position, action.Target) > HookHitRadius ||
                    !CanReachProjectileTarget(Player.Position, enemy.Position, action.StartHeight + GrappleHandHeight))
                {
                    _feedback.Burst(action.Target, 29, 0xc4cad1ff, 5, .44);
                    action = default;
                    return;
                }

                action.CanPullEnemy = enemy.Mode is not (NightEnemyMode.Intro or NightEnemyMode.Telegraph);
                var heading = NightPoint.Angle(Player.Position, enemy.Position);
                HitEnemy(_settings.GrappleDamage, _settings.GrapplePoise, heading, 2, 0, _run.Stats, false);
                action.Target = enemy.Position;
                action.TargetHeight = ArenaSpace.GroundHeight(enemy.Position);
            }

            action.Kind = NightActionKind.GrappleLatch;
            action.Frame = 0;
            action.Duration = _settings.GrappleBraceFrames;
            _feedback.Ring(action.Target, 31, 0xdbe9ebff, 3, 14);
            _feedback.Burst(action.Target, action.HookEnemy ? 46 : 12, 0xffdaa6ff, 11, .65);
            _feedback.Play(NightSound.Hard);
        }

        private void PullGrapple(ref NightActionState action)
        {
            _feedback.Play(NightSound.Dash);
            if (!action.HookEnemy)
            {
                action.Kind = NightActionKind.GrapplePull;
                action.Frame = 0;
                action.Duration = (int)Math.Ceiling(NightPoint.Distance(action.Start, action.Target) / _settings.GrappleTravelSpeed);
                _feedback.Ring(Player.Position, 35, 0xc1e1e8ff, 3, 12);
                _feedback.Burst(Player.Position, 10, 0xd1b8a0ff, 10, .7);
                return;
            }

            if (action.CanPullEnemy && Enemy is { Hp: > 0 } enemy &&
                enemy.Mode is not (NightEnemyMode.Intro or NightEnemyMode.Telegraph) &&
                CanReachProjectileTarget(Player.Position, enemy.Position, action.StartHeight + GrappleHandHeight))
            {
                double maxPull = Math.Max(0, NightPoint.Distance(Player.Position, enemy.Position) - 40);
                double pull = Math.Min(maxPull, _settings.GrapplePull / Math.Max(1, enemy.GrappleWeight));
                double heading = NightPoint.Angle(Player.Position, enemy.Position);
                // 敌人速度每步保留 72%，使总牵引距离贴近配置。
                enemy.Velocity = NightPoint.Unit(heading) * (-pull * (1 - .72));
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
            Effects.Traces.Add(new NightStrikeTrace(from, center, height, _run.Frame + 9, 0xffa869ff));
            _feedback.Ring(center, radius, 0xff743bff, 11, 27);
            _feedback.Ring(center, radius * .76, 0xffd56aff, 7, 19);
            _feedback.Burst(center, 55, 0xff843bff, 34, 1.7);
            _feedback.Play(NightSound.Fan);
            _feedback.Kick(11, .16);
            if (_run.Expedition == null)
                BlastHit(Enemy, from, center, height, radius, charge, action.Angle);
            else
                foreach (var enemy in _run.AttackTargets)
                    BlastHit(enemy, from, center, height, radius, charge, action.Angle);
            action = new NightActionState { Kind = NightActionKind.BlastRecovery, Angle = action.Angle,
                Duration = _settings.BlastRecovery, RecoilScale = 1.15 + charge * 1.15 };
        }

        private void BlastHit(NightEnemy enemy, NightPoint from, NightPoint center,
            double height, double radius, double charge, double angle)
        {
            if (enemy is not { Hp: > 0 } || NightPoint.Distance(center, enemy.Position) > radius ||
                Math.Abs(AngleGap(NightPoint.Angle(from, enemy.Position), angle)) >= Math.PI / 2 ||
                !CanReachProjectileTarget(from, enemy.Position, height))
                return;

            int damage = Round(_settings.BlastMinDamage + (_settings.BlastMaxDamage - _settings.BlastMinDamage) * charge);
            int poise = Round(_settings.BlastMinPoise + (_settings.BlastMaxPoise - _settings.BlastMinPoise) * charge);
            HitEnemy(damage, poise, angle, 6, 23, null, true, victim: enemy);
            if (charge >= 1 && enemy.Hp > 0)
            {
                enemy.Weakened = _settings.BlastWeakenFrames;
                _feedback.Banner("灼伤 · 攻击下降", 40);
            }
        }
    }
}
