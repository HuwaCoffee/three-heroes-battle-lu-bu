using System;
using System.Collections.Generic;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private const int MeleeDashWindow = 24;
        private const int ShieldReloadTicks = 24;
        private int _meleeTick;
        private int _meleeDashUntil = -1;
        private int _swordChainUntil;
        private NightActionKind _nextSwordSwing;
        private int _swordMoveLockedUntil;
        private int _shieldReadyAt;
        private bool _shieldWaitingForRelease;
        private List<ReferenceMeleeHit> _meleeHits;

        private enum ReferenceStrike { Sword1, Sword2, Sword3, SwordDash, Shield, ShieldDash }

        private sealed class ReferenceMeleeHit
        {
            internal ReferenceStrike Strike;
            internal NightActionState Attack;
            internal NightPoint Origin;
            internal int FiredAt;
            internal double Height;
            internal readonly HashSet<NightEnemy> Victims = new();
        }

        // Hades build 11706, Content/Game/Weapons/PlayerWeapons.xml. All timings are 60 Hz ticks.
        private static (int Windup, int DashCancel, int AttackUnlock, int Recovery, int HitDelay, int HitTicks,
            int Height, int Lunge) ReferenceTiming(ReferenceStrike strike) => strike switch
        {
            ReferenceStrike.Sword1     => ( 4,  3, 11, 12, 0,  4, 70,   0),
            ReferenceStrike.Sword2     => (10,  3, 14, 14, 2,  2, 79,   0),
            ReferenceStrike.Sword3     => (18, 16, 16, 36, 2, 30, 30, 600),
            ReferenceStrike.SwordDash  => ( 0,  9,  9, 18, 2, 30, 30, 400),
            ReferenceStrike.Shield     => ( 0, 10, 10, 25, 1,  1, 32,   0),
            ReferenceStrike.ShieldDash => ( 0, 10, 10, 25, 1,  1, 32, 400),
            _ => throw new ArgumentOutOfRangeException(nameof(strike))
        };

        private static ReferenceStrike MeleeStrike(NightActionKind kind, NightWeaponKind weapon) => kind switch
        {
            NightActionKind.Light2 => ReferenceStrike.Sword2,
            NightActionKind.Light3 => ReferenceStrike.Sword3,
            NightActionKind.Slash when weapon == NightWeaponKind.Blade => ReferenceStrike.ShieldDash,
            NightActionKind.Slash => ReferenceStrike.SwordDash,
            _ when weapon == NightWeaponKind.Blade => ReferenceStrike.Shield,
            _ => ReferenceStrike.Sword1
        };

        private void ResetReferenceMelee()
        {
            _meleeTick = _swordChainUntil = _shieldReadyAt = _swordMoveLockedUntil = 0;
            _meleeDashUntil = -1;
            _nextSwordSwing = NightActionKind.None;
            _shieldWaitingForRelease = false;
            _meleeHits?.Clear();
        }

        private void StepReferenceMeleeClock()
        {
            _meleeTick++;
            if (_shieldWaitingForRelease && (_input.ReferenceLightReleased || !_input.ReferenceLightHeld))
            {
                _shieldWaitingForRelease = false;
                _shieldReadyAt = _meleeTick + ShieldReloadTicks;
            }
        }

        private void OpenReferenceMeleeDashWindow()
        {
            _meleeDashUntil = _meleeTick + MeleeDashWindow;
            _nextSwordSwing = NightActionKind.None;
            _swordMoveLockedUntil = 0;
        }

        private bool BeginReferenceMelee(NightPlayer player, NightWeapon weapon)
        {
            bool shield = weapon.Kind == NightWeaponKind.Blade;
            bool dashStrike = _meleeTick <= _meleeDashUntil;
            _input.Consume(NightInputAction.Light);
            if (shield && !dashStrike && (_shieldWaitingForRelease || _meleeTick < _shieldReadyAt))
                return false;

            var kind = NightActionKind.Light1;
            if (dashStrike)
                kind = NightActionKind.Slash;
            else if (!shield && _nextSwordSwing != NightActionKind.None && _meleeTick <= _swordChainUntil)
                kind = _nextSwordSwing;

            _meleeDashUntil = -1;
            _nextSwordSwing = NightActionKind.None;
            var strike = MeleeStrike(kind, weapon.Kind);
            double angle = Aim();
            player.Action = new NightActionState
            {
                Kind = kind, Windup = ReferenceTiming(strike).Windup, Angle = angle, DashGuard = -1,
                Stats = _run.Stats, Weapon = weapon, ReferenceMelee = true
            };
            player.Facing = angle;
            player.Moving = false;
            if (player.Action.Windup == 0)
                FireReferenceMelee(player, ref player.Action, strike);
            return true;
        }

        private bool StepReferenceMelee(NightPlayer player, ref NightActionState action)
        {
            var strike = MeleeStrike(action.Kind, action.Weapon.Kind);
            var timing = ReferenceTiming(strike);
            int firedFor = ++action.Frame - action.Windup;
            if ((firedFor < 0 || firedFor >= timing.DashCancel) &&
                _input.Has(NightInputAction.Dash) && TryBeginDash(_input.Move))
                return true;

            if (firedFor < timing.AttackUnlock)
                _input.Consume(NightInputAction.Light);
            else if (LightRequested && BeginReferenceMelee(player, action.Weapon))
                return true;

            if (firedFor >= timing.Recovery)
            {
                player.Action = default;
                return false;
            }
            if (firedFor <= 0)
                player.Facing = action.Angle = Aim();
            if (firedFor == 0)
                FireReferenceMelee(player, ref action, strike);

            double speed = strike switch
            {
                ReferenceStrike.Sword1 => .35,
                ReferenceStrike.Shield or ReferenceStrike.ShieldDash => .1,
                _ => 0
            };
            if (_meleeTick >= _swordMoveLockedUntil && speed > 0 && _input.Move.Length > MoveThreshold)
                Move(player, _input.Move * (WalkSpeed * speed));
            return true;
        }

        private void FireReferenceMelee(NightPlayer player, ref NightActionState action, ReferenceStrike strike)
        {
            action.Fire = true;
            switch (strike)
            {
                case ReferenceStrike.Sword1:
                    _nextSwordSwing = NightActionKind.Light2;
                    _swordChainUntil = _meleeTick + 25; // 0.425 seconds, last eligible tick.
                    break;
                case ReferenceStrike.Sword2:
                    _nextSwordSwing = NightActionKind.Light3;
                    _swordChainUntil = _meleeTick + 21;
                    break;
                case ReferenceStrike.Shield:
                case ReferenceStrike.ShieldDash:
                    _shieldWaitingForRelease = _input.ReferenceLightHeld;
                    _shieldReadyAt = _meleeTick + ShieldReloadTicks;
                    break;
            }

            var timing = ReferenceTiming(strike);
            if (strike is ReferenceStrike.Sword3 or ReferenceStrike.SwordDash)
                _swordMoveLockedUntil = _meleeTick + timing.Recovery;
            if (timing.Lunge != 0)
                Move(player, NightPoint.Unit(action.Angle) * (timing.Lunge / (double)StepsPerSecond));
            (_meleeHits ??= new List<ReferenceMeleeHit>()).Add(new ReferenceMeleeHit
            {
                Strike = strike, Attack = action, Origin = player.Position, FiredAt = _meleeTick,
                Height = (player.FlightHeight ?? ArenaSpace.GroundHeight(player.Position)) + timing.Height
            });
            _feedback.Play(action.Kind == NightActionKind.Slash ? NightSound.Slash : NightSound.Light);
        }

        private void StepReferenceMeleeHits()
        {
            if (_meleeHits == null)
                return;
            for (int i = 0; i < _meleeHits.Count;)
            {
                var hit = _meleeHits[i];
                var timing = ReferenceTiming(hit.Strike);
                int age = _meleeTick - hit.FiredAt - timing.HitDelay;
                if (age >= timing.HitTicks)
                {
                    _meleeHits.RemoveAt(i);
                    continue;
                }
                i++;
                if (age < 0)
                    continue;

                bool attached = hit.Strike is ReferenceStrike.Sword3 or ReferenceStrike.SwordDash;
                var origin = attached ? Player.Position : hit.Origin;
                double height = attached ? (Player.FlightHeight ?? ArenaSpace.GroundHeight(origin)) + timing.Height : hit.Height;
                if (_run.Expedition == null)
                    TryReferenceMeleeHit(hit, Enemy, origin, height, age);
                else
                    foreach (var target in _run.AttackTargets)
                        TryReferenceMeleeHit(hit, target, origin, height, age);
            }
        }

        private void TryReferenceMeleeHit(ReferenceMeleeHit hit, NightEnemy enemy, NightPoint origin, double height, int age)
        {
            if (enemy == null || enemy.Hp <= 0 || hit.Victims.Contains(enemy) ||
                !ReferenceMeleeContains(hit.Strike, enemy.Position - origin, hit.Attack.Angle, age) ||
                !CanReachProjectileTarget(origin, enemy.Position, height))
                return;

            hit.Victims.Add(enemy);
            bool shield = hit.Strike is ReferenceStrike.Shield or ReferenceStrike.ShieldDash;
            int velocity = shield ? 2500 : hit.Strike == ReferenceStrike.Sword3 ? 3000 : 0;
            // HitEnemy applies a quarter of its knockback argument as velocity per tick.
            HitEnemy(shield ? 20 : 10, 0, hit.Attack.Angle, StepsPerSecond / 2,
                Round(velocity * 4.0 / StepsPerSecond), hit.Attack.Stats, false, victim: enemy);
            ApplyWeaponBoons(enemy, hit.Attack);
        }

        private static bool ReferenceMeleeContains(ReferenceStrike strike, NightPoint offset, double angle, int age)
        {
            if (strike == ReferenceStrike.Sword1)
            {
                // Sweep the rotating triangle through the angles crossed this tick (2700 degrees/second).
                double start = (-75 + age * 45) * Math.PI / 180;
                double end = Math.Min(90, -75 + (age + 1) * 45) * Math.PI / 180;
                angle += Math.Clamp(AngleGap(Math.Atan2(offset.Y, offset.X), angle), start, end);
            }
            var forward = NightPoint.Unit(angle);
            double x = offset.X * forward.X + offset.Y * forward.Y;
            double y = Math.Abs(offset.Y * forward.X - offset.X * forward.Y);
            switch (strike)
            {
                case ReferenceStrike.Sword1:
                    return x >= 0 && x <= 260 && y <= x * (100.0 / 260);
                case ReferenceStrike.Sword2:
                    x -= 170;
                    return x >= -180 && x <= 150 && y <= Math.Min(80, x + 180);
                case ReferenceStrike.Sword3:
                    return x >= 120 && x <= 360 && y <= 70;
                case ReferenceStrike.SwordDash:
                    return x >= 0 && x <= 240 && y <= 70;
                default:
                    x = (x - 151) / 160;
                    y /= 112;
                    return x * x + y * y <= 1;
            }
        }
    }
}
