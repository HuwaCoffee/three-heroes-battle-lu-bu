using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        internal const int TrapRadius = 47;
        internal const int FieldRadius = 110;
        private const int TrapLimit = 4;
        private const double TrapReach = 275;
        private readonly static double[] BarrageOffsets = { 0, -.33, .30, -.19, .16, 0 };

        private NightRoleEffects Effects => _run.RoleEffects;

        private NightPoint GroundAim(double reach, double fallback)
        {
            double angle = Aim(false);
            var start = Player.Position;
            bool pointer = _input.PointerActive && _input.StickAim.Length <= .18;
            var wish = pointer ? _input.Pointer : start + NightPoint.Unit(angle) * fallback;
            double distance = NightPoint.Distance(start, wish);
            var point = distance <= reach ? wish : start + (wish - start) * (reach / distance);
            return ArenaSpace.ClampDropPosition(point);
        }

        private NightElement EquippedElement => NightRoster.IsStaff(_run.HeldWeapon.Kind)
            ? _run.HeldWeapon.Element : NightElement.Neutral;

        private bool BeginRoleSkill()
        {
            _input.Consume(NightInputAction.Skill);
            var player = Player;
            double angle = Aim();
            NightActionState action;
            switch (_run.Role)
            {
                case NightRole.Rogue:
                    if (Enemy is not { Hp: > 0 } enemy || NightPoint.Distance(enemy.Position, player.Position) > 325)
                    {
                        _feedback.Toast("影袭需要近处目标");
                        return false;
                    }
                    var back = ShadowLanding(enemy);
                    var desired = enemy.Position - NightPoint.Unit(enemy.Facing) * 58;
                    if (NightPoint.Distance(back, desired) > 26 ||
                        !ArenaSpace.IsProjectilePathClear(player.Position, back, ArenaSpace.GroundHeight(player.Position) + 42))
                    {
                        _feedback.Toast("阴影路径受阻");
                        return false;
                    }
                    action = new NightActionState { Kind = NightActionKind.RogueShadow, Angle = angle, Duration = 22,
                        Start = player.Position, Target = back };
                    break;

                case NightRole.Bard:
                    action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = angle, Duration = 17 };
                    break;

                case NightRole.SmokeMage:
                    action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = angle, Duration = 20,
                        Target = GroundAim(315, 180), Element = EquippedElement };
                    break;

                default:
                    action = new NightActionState { Kind = NightActionKind.HunterRush, Angle = angle, Duration = 14,
                        Start = player.Position };
                    break;
            }

            if (!Spend(0, _run.Attributes.Balance.skillFp))
                return false;
            player.Moving = false;
            player.Action = action;
            player.Facing = angle;
            player.SkillCooldown = _settings.SkillCooldown;
            _feedback.Play(_run.Role == NightRole.Hunter ? NightSound.Dash : NightSound.Art);
            if (_run.Role == NightRole.Rogue)
                _feedback.Burst(player.Position, 40, 0x9d88bcff, 11, .52);
            return true;
        }

        private NightPoint ShadowLanding(NightEnemy enemy) =>
            ArenaSpace.ClampDropPosition(enemy.Position - NightPoint.Unit(enemy.Facing) * 58);

        private bool BeginRoleArt()
        {
            _input.Consume(NightInputAction.Art);
            if (_run.Role == NightRole.Hunter)
                return PlaceHunterTrap();
            if (Player.Energy < NightRun.MaxEnergy)
                return false;

            var player = Player;
            double angle = Aim();
            NightActionState action;
            switch (_run.Role)
            {
                case NightRole.Bard:
                    action = new NightActionState { Kind = NightActionKind.BardConcert, Angle = angle, Duration = _settings.ConcertFrames };
                    _feedback.Ring(player.Position, _settings.ConcertRadius, 0xf9cc85ff, 4, 22);
                    break;
                case NightRole.Rogue:
                    action = new NightActionState { Kind = NightActionKind.RogueBarrage, Angle = angle, Duration = 52,
                        Target = GroundAim(315, 165), StartHeight = ArenaSpace.GroundHeight(player.Position) };
                    player.Air = default;
                    break;
                default:
                    action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = angle, Duration = 24,
                        Target = GroundAim(280, 95), Element = EquippedElement, FollowUp = true };
                    break;
            }
            player.Facing = angle;
            player.Action = action;
            player.Moving = false;
            player.Energy = 0;
            _feedback.Play(NightSound.Art);
            return true;
        }

        private bool PlaceHunterTrap()
        {
            int now = _run.Frame;
            bool active = Effects.TrapWindowUntil > now;
            if (active ? now < Effects.NextTrap || Effects.TrapsLeft <= 0 : Player.Energy < NightRun.MaxEnergy)
                return false;
            var point = GroundAim(TrapReach, 0);
            foreach (var trap in Effects.Traps)
            {
                if (trap.Expires > now && NightPoint.Distance(point, trap.Position) < TrapRadius)
                {
                    _feedback.Toast("陷阱之间需要留出距离");
                    return false;
                }
            }
            if (!active)
            {
                Player.Energy = 0;
                Effects.TrapWindowUntil = now + _settings.HunterTrapWindow;
                Effects.TrapsLeft = TrapLimit;
            }
            Effects.TrapsLeft--;
            Effects.NextTrap = now + _settings.HunterTrapInterval;
            Effects.Traps.Add(new NightTrap(point, now + 12, now + _settings.HunterTrapLife));
            Player.Moving = false;
            Player.Action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = Aim(), Duration = 14, Hit = true };
            _feedback.Burst(point, 8, 0xcab17aff, 7, .6);
            _feedback.Play(NightSound.Swap);
            return true;
        }

        private void StepRoleAction(ref NightActionState action)
        {
            switch (action.Kind)
            {
                case NightActionKind.RoleCast when action.Frame == 9 && !action.Hit:
                    if (_run.Role == NightRole.Bard)
                    {
                        Effects.BardBoostUntil = _run.Frame + _settings.BardBoostFrames;
                        _feedback.Ring(Player.Position, 96, 0xe6bd7dff, 4, 28);
                    }
                    else if (action.FollowUp)
                    {
                        var element = action.Element;
                        Effects.Summon = new NightSummon
                        {
                            Position = action.Target, Element = element, Hp = _settings.SlimeHp,
                            MaxHealth = _settings.SlimeHp, Until = _run.Frame + _settings.ElementalSummonFrames,
                            NextPulse = _run.Frame + 24
                        };
                        _feedback.Burst(action.Target, 25, ElementColor(element), 17, .7);
                    }
                    else
                    {
                        Effects.Field = new NightField { Position = action.Target, Element = action.Element,
                            Until = _run.Frame + _settings.MageFieldFrames, NextPulse = _run.Frame };
                        _feedback.Ring(action.Target, FieldRadius, ElementColor(action.Element), 5, 22);
                    }
                    break;

                case NightActionKind.BardConcert when action.Frame % 22 == 1:
                    _feedback.Ring(Player.Position, _settings.AudienceRadius, 0xf8d59bff, 4, 18);
                    break;

                case NightActionKind.RogueShadow when action.Frame == 9:
                    if (Enemy is not { Hp: > 0 } victim)
                        break;
                    var landing = ShadowLanding(victim);
                    if (NightPoint.Distance(landing, victim.Position - NightPoint.Unit(victim.Facing) * 58) > 26 ||
                        !ArenaSpace.IsProjectilePathClear(Player.Position, landing, ArenaSpace.GroundHeight(Player.Position) + 42))
                        break;
                    Player.Position = landing;
                    Player.Facing = action.Angle = NightPoint.Angle(landing, victim.Position);
                    _feedback.Burst(landing, 44, 0xb2a0dcff, 12, .55);
                    HitEnemy(Round(23 * _settings.RogueBackDamage), Round(13 * _settings.RogueBackPoise), action.Angle, 3, 8, null, false);
                    break;

                case NightActionKind.RogueBarrage:
                    int volley = (action.Frame - 7) / 7;
                    if (action.Frame >= 7 && (action.Frame - 7) % 7 == 0 && volley < BarrageOffsets.Length)
                    {
                        var area = action.Target;
                        var side = NightPoint.Unit(action.Angle + Math.PI / 2);
                        var point = area + side * (100 * BarrageOffsets[volley]);
                        double height = (Player.FlightHeight ?? action.StartHeight) + 45;
                        for (int i = -1; i <= 1; i++)
                        {
                            var landingPoint = point + side * (23 * i) - NightPoint.Unit(action.Angle) * (i * i * 12);
                            Effects.Traces.Add(new NightStrikeTrace(Player.Position, landingPoint, height,
                                _run.Frame + 7, 0xd5c9edff));
                        }
                        _feedback.Ring(point, 78, 0xc1afe7ff, 3, 11);
                        _feedback.Burst(point, 38, 0xddd5f3ff, 8, .66);
                        if (Enemy is { Hp: > 0 } target && AbilityHits(point, target, 93))
                            HitEnemy(13, 6, action.Angle, 0, 0, null, false);
                    }
                    break;

                case NightActionKind.HunterRush:
                    var from = Player.Position;
                    Move(Player, NightPoint.Unit(action.Angle) * 17);
                    if (action.Frame % 2 == 0)
                        _feedback.Trail(Player);
                    if (!action.Hit && Enemy is { Hp: > 0 } exposed &&
                        PointSegmentDistance(exposed.Position, from, Player.Position) <= 48 &&
                        Math.Abs(ArenaSpace.GroundHeight(from) - ArenaSpace.GroundHeight(exposed.Position)) < 60)
                    {
                        action.Hit = true;
                        MarkEnemy(exposed);
                    }
                    break;
            }
        }

        private void MarkEnemy(NightEnemy enemy)
        {
            Effects.MarkUntil = _run.Frame + _settings.HunterMarkFrames;
            _feedback.Number(enemy, "破绽", 0xffb36fff, true);
            _feedback.Ring(enemy.Position, 68, 0xffb36fff, 4, 16);
        }

        private static double PointSegmentDistance(NightPoint point, NightPoint from, NightPoint to)
        {
            var direction = to - from;
            var offset = point - from;
            double lengthSquared = direction.X * direction.X + direction.Y * direction.Y;
            if (lengthSquared < .001)
                return offset.Length;
            double t = Math.Clamp((offset.X * direction.X + offset.Y * direction.Y) / lengthSquared, 0, 1);
            return (offset - direction * t).Length;
        }

        internal void StepRoleEffects()
        {
            int now = _run.Frame;
            if (_run.Role == NightRole.SmokeMage && now >= Effects.NextManaPulse)
            {
                if (Effects.NextManaPulse > 0)
                    Player.Fp = Math.Min(_run.Attributes.MaxFp, Player.Fp + 1);
                Effects.NextManaPulse = now + _settings.MageManaPulseFrames;
            }

            ref var field = ref Effects.Field;
            if (field.Until > now && field.NextPulse <= now)
            {
                field.NextPulse = now + 30;
                _feedback.Ring(field.Position, FieldRadius, ElementColor(field.Element), 3, 16);
                if (Enemy is { Hp: > 0 } target && AbilityHits(field.Position, target, FieldRadius))
                    HitEnemy(field.Element == NightElement.Fire ? 9 : 7, 0,
                        NightPoint.Angle(field.Position, target.Position), 0, 0, null, false, damageOnly: true);
            }

            if (Effects.Summon is { } summon)
            {
                if (summon.Hp <= 0 || summon.Until <= now)
                {
                    _feedback.Burst(summon.Position, 20, ElementColor(summon.Element), 12, .54);
                    Effects.Summon = null;
                }
                else if (summon.Element == NightElement.Fire && summon.NextPulse <= now &&
                    Enemy is { Hp: > 0 } target && AbilityHits(summon.Position, target, 330))
                {
                    summon.NextPulse = now + 45;
                    var direction = NightPoint.Unit(NightPoint.Angle(summon.Position, target.Position));
                    Effects.Bolts.Add(new NightMagicBolt
                    {
                        Position = summon.Position, Direction = direction, Distance = 330,
                        Height = ArenaSpace.GroundHeight(summon.Position) + 38,
                        Element = summon.Element, CompanionDamage = 8
                    });
                    _feedback.Burst(summon.Position, 44, ElementColor(summon.Element), 5, .48);
                }
            }

            var traps = Effects.Traps;
            for (int i = traps.Count - 1; i >= 0; i--)
            {
                var trap = traps[i];
                if (trap.Expires <= now)
                {
                    traps.RemoveAt(i);
                    continue;
                }
                if (now < trap.ArmedAt || Enemy is not { Hp: > 0 } prey || !AbilityHits(trap.Position, prey, TrapRadius))
                    continue;

                traps.RemoveAt(i);
                bool marked = Effects.MarkUntil > now;
                HitEnemy(16, 8, NightPoint.Angle(trap.Position, prey.Position), 3, 0, null, false);
                if (marked)
                {
                    Effects.MarkUntil = 0;
                    Effects.EnemyRootUntil = now + _settings.HunterTrapRootFrames;
                    _feedback.Number(prey, "困缚", 0xffc584ff, true);
                }
                else
                    MarkEnemy(prey);
                _feedback.Burst(trap.Position, 12, 0xffc584ff, 14, 1);
                _feedback.Play(NightSound.Hard);
            }
            var traces = Effects.Traces;
            for (int i = traces.Count - 1; i >= 0; i--)
                if (traces[i].Until <= now)
                    traces.RemoveAt(i);
            StepMagicBolts();
        }

        private bool AbilityHits(NightPoint from, NightEnemy target, double range) =>
            NightPoint.Distance(from, target.Position) <= range &&
            CanReachProjectileTarget(from, target.Position, ArenaSpace.GroundHeight(from) + 38);

        private bool StepCrowdControl(NightEnemy enemy)
        {
            if (Effects.EnemyRootUntil > _run.Frame)
            {
                AimAsAudience(enemy, enemy.Facing);
                return true;
            }
            if (Player.ActionKind != NightActionKind.BardConcert ||
                !AbilityHits(Player.Position, enemy, _settings.ConcertRadius) ||
                enemy.Mode is NightEnemyMode.Intro or NightEnemyMode.Broken)
                return false;

            double direction = NightPoint.Angle(enemy.Position, Player.Position);
            AimAsAudience(enemy, direction);
            double gap = NightPoint.Distance(enemy.Position, Player.Position) - _settings.AudienceRadius;
            if (gap > 0)
            {
                Move(enemy, NightPoint.Unit(direction) * Math.Min(3.2, gap));
                enemy.Moving = true;
            }
            return true;
        }

        private static void AimAsAudience(NightEnemy enemy, double direction)
        {
            if (enemy.Mode != NightEnemyMode.Broken)
            {
                enemy.Mode = NightEnemyMode.Seek;
                enemy.Frame = 0;
            }
            enemy.Intent = NightEnemyIntent.None;
            enemy.Facing = direction;
            enemy.Velocity = default;
        }

        private NightSummon ActiveDecoy(NightEnemy enemy) => Effects.Summon is
            { Element: NightElement.Neutral, Hp: > 0 } summon && AbilityHits(summon.Position, enemy, 335) ? summon : null;

        private double EnemyMoveSpeed(NightEnemy enemy) =>
            Effects.Summon is { Element: NightElement.Poison, Hp: > 0 } summon &&
            AbilityHits(summon.Position, enemy, 88) ? 1.10 : 2.35;

        private void HitDecoy(NightSummon summon, int damage)
        {
            summon.Hp = Math.Max(0, summon.Hp - damage);
            _feedback.Number(summon, $"-{damage}", 0xd4e7faff);
            _feedback.Burst(summon.Position, 32, 0xd4e7faff, 5, .50);
        }

        internal static uint ElementColor(NightElement element) => element switch
        {
            NightElement.Fire => 0xffa260ff,
            NightElement.Poison => 0xa0d881ff,
            NightElement.Smoke => 0xc0afdfff,
            _ => 0xb9e3ffff
        };

        private void StepMagicBolts()
        {
            var bolts = Effects.Bolts;
            int remaining = 0;
            for (int i = 0; i < bolts.Count; i++)
            {
                var bolt = bolts[i];
                double step = Math.Min(bolt.Distance, 18);
                var end = bolt.Position + bolt.Direction * step;
                if (!ArenaSpace.IsBulletInside(end) || !ArenaSpace.IsProjectilePathClear(bolt.Position, end, bolt.Height))
                    continue;
                if (Enemy is { Hp: > 0 } enemy && PointSegmentDistance(enemy.Position, bolt.Position, end) <= 27 &&
                    CanReachProjectileTarget(bolt.Position, enemy.Position, bolt.Height))
                {
                    if (bolt.CompanionDamage > 0)
                        HitEnemy(bolt.CompanionDamage, 2, Math.Atan2(bolt.Direction.Y, bolt.Direction.X), 0, 0, null, false);
                    else
                        ResolveWeaponHit(enemy, bolt.Attack, bolt.Spec);
                    _feedback.Burst(end, 35, ElementColor(bolt.Element), 6, .53);
                    continue;
                }
                bolt.Position = end;
                bolt.Distance -= step;
                if (bolt.Distance > 0)
                    bolts[remaining++] = bolt;
            }
            if (remaining < bolts.Count)
                bolts.RemoveRange(remaining, bolts.Count - remaining);
        }
    }
}
