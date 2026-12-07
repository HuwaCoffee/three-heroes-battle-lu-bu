using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private void ChargeGodGauge(int amount)
        {
            if (_run.BoonExpedition)
                _run.GodGauge = Math.Min(NightRun.MaxGodGauge, _run.GodGauge + amount);
        }

        private void ApplyWeaponBoons(NightEnemy enemy, NightActionState action)
        {
            if (!_run.BoonExpedition || enemy.Hp <= 0)
                return;

            var slot = action.Kind == NightActionKind.Heavy ? NightBoonSlot.Special : NightBoonSlot.Attack;
            if (_run.Boons[slot] is { } weapon)
                HitWithBoon(weapon, enemy, action.Angle);

            if (action.Kind != NightActionKind.Slash || enemy.Hp <= 0)
                return;
            if (_run.Boons[NightBoonSlot.Dash] is { } dash && NightBoonCatalog.AppliesToDashStrike(dash.God))
                HitWithBoon(dash, enemy, action.Angle);
            if (_run.Boons.HasDuo(1))
                HitWithBoon(new NightBoon(NightBoonGod.Thunder, NightBoonSlot.Dash, 2), enemy, action.Angle);
        }

        private void ApplyBoonDash(double angle)
        {
            if (!_run.BoonExpedition || _run.Boons[NightBoonSlot.Dash] is not { } boon ||
                NightBoonCatalog.AppliesToDashStrike(boon.God))
                return;
            foreach (var enemy in _run.AttackTargets)
                if (CanHitWithBoon(Player.Position, enemy, 112))
                    HitWithBoon(boon, enemy, angle);
        }

        private bool TryBoonCast(double angle)
        {
            if (!_run.BoonExpedition || _run.Phase != NightPhase.Fight ||
                !_run.Boons[NightBoonSlot.Cast].HasValue || !Spend(0, 2))
                return false;

            _input.Consume(NightInputAction.Skill);
            Player.SkillCooldown = 90;
            FireBoonCast(angle);
            return true;
        }

        private void FireBoonCast(double angle)
        {
            if (!_run.BoonExpedition || _run.Boons[NightBoonSlot.Cast] is not { } boon)
                return;
            Effects.Bolts.Add(new NightMagicBolt
            {
                Position = Player.Position,
                Height = (Player.FlightHeight ?? ArenaSpace.GroundHeight(Player.Position)) + NightBullet.LaunchHeight,
                Direction = NightPoint.Unit(angle),
                Distance = 460,
                CastBoon = boon,
                CompanionDamage = 16,
                Element = boon.God == NightBoonGod.Ember ? NightElement.Fire : NightElement.Neutral
            });
            _feedback.Ring(Player.Position, 42, (uint)NightBoonCatalog.GodColor(boon.God), 3, 12);
        }

        private bool TryBoonCall()
        {
            _input.Consume(NightInputAction.GodCall);
            if (!_run.BoonExpedition || _run.Boons[NightBoonSlot.Call] is not { } boon || _run.GodGauge < 25)
                return false;

            bool greater = _run.GodGauge == NightRun.MaxGodGauge;
            int radius = greater ? 270 : 180;
            bool hit = false;
            foreach (var enemy in _run.AttackTargets)
            {
                if (!CanHitWithBoon(Player.Position, enemy, radius))
                    continue;
                int bonusPoise = _run.Boons.HasDuo(3) ? 26 : 0;
                HitWithBoon(boon, enemy, NightPoint.Angle(Player.Position, enemy.Position),
                    damage: greater ? 57 : 23, extraPoise: bonusPoise);
                hit = true;
            }
            if (!hit)
                return false;
            _run.GodGauge -= greater ? NightRun.MaxGodGauge : 25;
            _feedback.Ring(Player.Position, radius, (uint)NightBoonCatalog.GodColor(boon.God), 5, 25);
            _feedback.Play(NightSound.Art);
            return true;
        }

        private bool CanHitWithBoon(NightPoint origin, NightEnemy enemy, double reach) =>
            enemy.Hp > 0 && NightPoint.Distance(origin, enemy.Position) <= reach &&
            CanReachProjectileTarget(origin, enemy.Position, ArenaSpace.GroundHeight(origin) + NightBullet.LaunchHeight);

        private void HitWithBoon(NightBoon boon, NightEnemy enemy, double angle, int damage = 0, int extraPoise = 0)
        {
            int power = NightBoonCatalog.Power(boon);
            int poise = extraPoise;
            int knock = 0;
            uint color = (uint)NightBoonCatalog.GodColor(boon.God);
            switch (boon.God)
            {
                case NightBoonGod.Thunder:
                    damage += power;
                    foreach (var adjacent in _run.AttackTargets)
                        if (adjacent != enemy && CanHitWithBoon(enemy.Position, adjacent, 135))
                        {
                            HitEnemy(power / 2, 0, angle, 0, 0, null, false, damageOnly: true, victim: adjacent);
                            _feedback.Ring(adjacent.Position, 35, color, 2, 11);
                            break;
                        }
                    break;
                case NightBoonGod.Wind:
                    damage += power;
                    knock = 20 + 3 * boon.Rank;
                    break;
                case NightBoonGod.Ember:
                    enemy.BoonBurnFrames = 90;
                    enemy.BoonBurnDamage = power / 3;
                    break;
                case NightBoonGod.Frost:
                    damage += power;
                    enemy.BoonChill = 95;
                    break;
                case NightBoonGod.Stone:
                    damage += power;
                    poise += 10 + 4 * boon.Rank;
                    break;
                default:
                    damage += enemy.Mode == NightEnemyMode.Broken ? power * 2 : power;
                    break;
            }
            if (damage > 0 || poise > 0 || knock > 0)
                HitEnemy(Math.Max(1, damage), poise, angle, 0, knock, null, true, damageOnly: poise == 0 && knock == 0, victim: enemy);
            _feedback.Ring(enemy.Position, 42, color, 2, 12);
        }

        private void StepBoonStatus(NightEnemy enemy)
        {
            enemy.BoonChill = TickDown(enemy.BoonChill);
            if (enemy.BoonBurnFrames == 0)
                return;
            if (--enemy.BoonBurnFrames % 30 == 0)
                HitEnemy(enemy.BoonBurnDamage, 0, 0, 0, 0, null, false, damageOnly: true, victim: enemy);
        }
    }
}
