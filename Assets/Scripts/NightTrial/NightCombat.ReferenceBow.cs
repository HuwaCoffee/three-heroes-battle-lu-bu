using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        // Hades build 11706, PlayerWeapons.xml: BowWeapon and BowWeaponDash.
        private const int BowDashWindow = 18;
        private const int BowMinimumCharge = 8;
        private const int BowPerfectWindow = 9;
        private const int BowAbortCooldown = 2;
        private const int BowArrowSpeed = 3000;
        private const double BowArrowHalfWidth = 24;

        private bool LightRequested => _run.UsesReferenceBow ? _input.Has(NightInputAction.Light) : _input.Light;

        private bool BeginReferenceBow(NightPlayer player, NightWeapon weapon, bool dashShot)
        {
            // Clear the shot window as soon as it is used. A cancelled shot needs a new press.
            player.BowDashUntil = -1;
            player.Facing = Aim();
            player.Moving = false;
            player.Action = new NightActionState
            {
                Kind = NightActionKind.BowCharge,
                Duration = dashShot ? 24 : 36,
                Angle = player.Facing,
                Stats = _run.Stats,
                Weapon = weapon,
                BowDash = dashShot
            };
            _input.Consume(NightInputAction.Light);
            return true;
        }

        private bool StepReferenceBow(NightPlayer player, ref NightActionState action)
        {
            switch (action.Kind)
            {
                case NightActionKind.BowCharge:
                    StepBowCharge(player, ref action);
                    return true;
                case NightActionKind.BowRelease:
                    action.Frame++;
                    if (action.Frame >= (action.Perfect ? 12 : 6) && _input.Has(NightInputAction.Dash) &&
                        TryBeginDash(_input.Move))
                        return true;
                    if (action.Frame >= action.Duration)
                        player.Action = default;
                    return true;
                case NightActionKind.BowCancel:
                    action.Frame++;
                    if (_input.Has(NightInputAction.Dash) && TryBeginDash(_input.Move))
                        return true;
                    if (action.Frame >= action.Duration)
                        player.Action = default;
                    return true;
                default:
                    return false;
            }
        }

        private void StepBowCharge(NightPlayer player, ref NightActionState action)
        {
            action.Frame++;
            if (_input.Has(NightInputAction.Dash) && TryBeginDash(_input.Move))
                return;

            if (_input.BowHeld)
            {
                action.Angle = player.Facing = Aim();
                Move(player, _input.Move * (WalkSpeed * (action.BowDash ? .5 : .1)));
                if (action.Frame == action.Duration)
                    _feedback.Ring(player.Position, 48, 0xffe1a2ff, 2, BowPerfectWindow);
                return;
            }

            if (_input.BowReleased && action.Frame >= BowMinimumCharge)
            {
                action.Angle = player.Facing = Aim();
                FireReferenceArrow(player, ref action);
            }
            else
            {
                action.Kind = NightActionKind.BowCancel;
                action.Frame = 0;
                action.Duration = BowAbortCooldown;
            }
        }

        private void FireReferenceArrow(NightPlayer player, ref NightActionState action)
        {
            double charge = Math.Min(1, action.Frame / (double)action.Duration);
            bool perfect = action.Frame >= action.Duration && action.Frame < action.Duration + BowPerfectWindow;
            bool dashShot = action.BowDash;
            var direction = NightPoint.Unit(action.Angle);
            var height = (player.FlightHeight ?? ArenaSpace.GroundHeight(player.Position)) + 70;
            var muzzle = player.Position + direction * 50;
            action.Perfect = perfect;
            action.Kind = NightActionKind.BowRelease;
            action.Frame = 0;
            action.Duration = perfect ? 24 : 18;

            // Save the attack kind with the projectile so the existing Attack and Dash boons resolve on contact.
            var attack = action;
            attack.Kind = dashShot ? NightActionKind.Slash : NightActionKind.Light1;
            if (ArenaSpace.IsBulletInside(muzzle) && ArenaSpace.IsProjectilePathClear(player.Position, muzzle, height))
            {
                Effects.Bolts.Add(new NightMagicBolt
                {
                    Position = muzzle,
                    Direction = direction,
                    Height = height,
                    Distance = 60 * (1 + 13 * charge),
                    Attack = attack,
                    BowDamage = Round(10 * (1 + 2 * charge) * (perfect ? 1.34 : 1)),
                    BowLaunchFrame = _run.Frame
                });
            }
            if (dashShot)
                Move(player, direction * (-300.0 / StepsPerSecond));
            _feedback.Play(dashShot ? NightSound.Slash : NightSound.Light);
        }

        private static double BowStep(NightMagicBolt bolt) =>
            (BowArrowSpeed / (double)StepsPerSecond) * (bolt.Attack.Perfect ? 1.3 : 1);

        private bool BowHits(NightMagicBolt bolt, NightPoint end, NightEnemy enemy)
        {
            var offset = enemy.Position - bolt.Position;
            double along = offset.X * bolt.Direction.X + offset.Y * bolt.Direction.Y;
            double side = Math.Abs(offset.X * bolt.Direction.Y - offset.Y * bolt.Direction.X);
            double length = NightPoint.Distance(bolt.Position, end);
            if (side > BowArrowHalfWidth || along < -BowArrowHalfWidth || along > length + BowArrowHalfWidth)
                return false;

            var contact = bolt.Position + bolt.Direction * Math.Clamp(along - BowArrowHalfWidth, 0, length);
            return ArenaSpace.IsBulletInside(contact) &&
                ArenaSpace.IsProjectilePathClear(bolt.Position, contact, bolt.Height) &&
                CanReachProjectileTarget(contact, enemy.Position, bolt.Height);
        }

        private void HitWithReferenceArrow(NightMagicBolt bolt, NightEnemy enemy)
        {
            var attack = bolt.Attack;
            HitEnemy(bolt.BowDamage, 0, attack.Angle, attack.Perfect ? StepsPerSecond / 2 : 0,
                0, attack.Stats, false, victim: enemy);
            ApplyWeaponBoons(enemy, attack);
        }
    }
}
