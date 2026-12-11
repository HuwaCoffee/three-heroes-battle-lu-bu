using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private const int TrapLimit = 4;
        private const double GroundAimTolerance = 26;
        private const double ShadowBackstep = 58;
        private const int HunterRushFrames = 14;
        private static readonly double[] BarrageOffsets = { 0, -.33, .30, -.19, .16, 0 };

        private NightRoleEffects Effects => _run.RoleEffects;

        private bool TryGroundAim(double reach, double fallback, out NightPoint target)
        {
            double angle = Aim(false);
            var start = Player.Position;
            bool pointer = _input.PointerActive && _input.StickAim.Length <= .18;
            var wish = pointer ? _input.Pointer : start + NightPoint.Unit(angle) * fallback;
            double distance = NightPoint.Distance(start, wish);
            var point = distance <= reach ? wish : start + (wish - start) * (reach / distance);
            target = ArenaSpace.ClampDropPosition(point);
            double height = (Player.FlightHeight ?? ArenaSpace.GroundHeight(start)) + 50;
            if (ArenaSpace.IsBulletInside(target) && NightPoint.Distance(target, start) <= reach + .01 &&
                NightPoint.Distance(point, target) <= GroundAimTolerance &&
                ArenaSpace.IsProjectilePathClear(start, target, height))
                return true;

            _feedback.Toast("目标地面超出范围或被遮挡");
            return false;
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
                    if (_run.Phase != NightPhase.Fight || Enemy is not { Hp: > 0 } enemy ||
                        NightPoint.Distance(enemy.Position, player.Position) > _settings.RogueShadowReach)
                    {
                        _feedback.Toast("影袭需要近处目标");
                        return false;
                    }
                    if (!TryShadowLanding(enemy, out var back))
                    {
                        _feedback.Toast("阴影路径受阻");
                        return false;
                    }
                    action = new NightActionState { Kind = NightActionKind.RogueShadow, Angle = angle, Windup = 8, Duration = 18,
                        Start = player.Position, Target = back };
                    break;

                case NightRole.Bard:
                    action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = angle, Windup = 9, Duration = 17 };
                    break;

                case NightRole.SmokeMage:
                    if (!TryGroundAim(_settings.MageFieldReach, 180, out var field))
                        return false;
                    action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = angle, Windup = 9, Duration = 18,
                        Target = field, Element = EquippedElement };
                    break;

                default:
                    action = new NightActionState { Kind = NightActionKind.HunterRush, Angle = angle, Duration = HunterRushFrames,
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

        private bool TryShadowLanding(NightEnemy enemy, out NightPoint landing)
        {
            var from = Player.Position;
            var desired = enemy.Position - NightPoint.Unit(enemy.Facing) * ShadowBackstep;
            landing = ArenaSpace.ClampDropPosition(desired);
            return NightPoint.Distance(enemy.Position, from) <= _settings.RogueShadowReach &&
                NightPoint.Distance(landing, desired) <= GroundAimTolerance &&
                ArenaSpace.IsProjectilePathClear(from, landing, ArenaSpace.GroundHeight(from) + 42) &&
                AbilityHits(landing, enemy, ShadowBackstep + GroundAimTolerance);
        }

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
                    if (!TryGroundAim(_settings.RogueBarrageReach, 165, out var barrage))
                        return false;
                    action = new NightActionState { Kind = NightActionKind.RogueBarrage, Angle = angle, Duration = 52,
                        Target = barrage, StartHeight = ArenaSpace.GroundHeight(player.Position) };
                    player.Air = default;
                    break;
                default:
                    if (!TryGroundAim(_settings.MageSummonReach, 125, out var summon))
                        return false;
                    action = new NightActionState { Kind = NightActionKind.RoleCast, Angle = angle, Windup = 9, Duration = 22,
                        Target = summon, Element = EquippedElement, FollowUp = true };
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
            double fallback = _input.StickAim.Length > .18 ? 160 : 0;
            if (!TryGroundAim(_settings.HunterTrapReach, fallback, out var point))
                return false;
            foreach (var trap in Effects.Traps)
            {
                if (trap.Expires > now && NightPoint.Distance(point, trap.Position) < _settings.HunterTrapRadius)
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
                case NightActionKind.RoleCast when action.Frame == action.Windup && !action.Hit:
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
                        _feedback.Ring(action.Target, _settings.MageFieldRadius, ElementColor(action.Element), 5, 22);
                    }
                    break;

                case NightActionKind.BardConcert:
                    var movement = _input.Move;
                    Player.Moving = movement.Length > MoveThreshold;
                    if (Player.Moving)
                        Move(Player, movement * (WalkSpeed * _settings.BardWalkScale * _settings.ConcertWalkScale));
                    if (action.Frame % 22 == 1)
                        _feedback.Ring(Player.Position, _settings.AudienceRadius, 0xf8d59bff, 4, 18);
                    break;

                case NightActionKind.RogueShadow when action.Frame == action.Windup:
                    if (Enemy is not { Hp: > 0 } victim || !TryShadowLanding(victim, out var landing))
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
                        var side = NightPoint.Unit(action.Angle + Math.PI / 2);
                        var point = action.Target + side * (100 * BarrageOffsets[volley]);
                        double height = (Player.FlightHeight ?? action.StartHeight) + 45;
                        if (!ArenaSpace.IsBulletInside(point) || !ArenaSpace.IsProjectilePathClear(Player.Position, point, height))
                            break;
                        for (int i = -1; i <= 1; i++)
                        {
                            var landingPoint = point + side * (23 * i) - NightPoint.Unit(action.Angle) * (i * i * 12);
                            Effects.Traces.Add(new NightStrikeTrace(Player.Position, landingPoint, height,
                                _run.Frame + 7, 0xd5c9edff));
                        }
                        _feedback.Ring(point, _settings.RogueBarrageRadius, 0xc1afe7ff, 3, 11);
                        _feedback.Burst(point, 38, 0xddd5f3ff, 8, .66);
                        if (Enemy is { Hp: > 0 } target && AbilityHits(point, target, _settings.RogueBarrageRadius))
                            HitEnemy(13, 6, action.Angle, 0, 0, null, false);
                    }
                    break;

                case NightActionKind.HunterRush:
                    var from = Player.Position;
                    Move(Player, NightPoint.Unit(action.Angle) * ((double)_settings.HunterRushReach / HunterRushFrames));
                    if (action.Frame % 2 == 0)
                        _feedback.Trail(Player);
                    if (!action.Hit && Enemy is { Hp: > 0 } exposed &&
                        AbilityHits(ClosestPointOnSegment(exposed.Position, from, Player.Position), exposed, _settings.HunterRushRadius))
                    {
                        action.Hit = true;
                        MarkEnemy(exposed);
                    }
                    break;
            }
        }

        private void MarkEnemy(NightEnemy enemy)
        {
            Effects.MarkTarget = enemy;
            Effects.MarkUntil = _run.Frame + _settings.HunterMarkFrames;
            _feedback.Number(enemy, "破绽", 0xffb36fff, true);
            _feedback.Ring(enemy.Position, 68, 0xffb36fff, 4, 16);
        }

        private static NightPoint ClosestPointOnSegment(NightPoint point, NightPoint from, NightPoint to)
        {
            var direction = to - from;
            var offset = point - from;
            double lengthSquared = direction.X * direction.X + direction.Y * direction.Y;
            if (lengthSquared < .001)
                return from;
            double t = Math.Clamp((offset.X * direction.X + offset.Y * direction.Y) / lengthSquared, 0, 1);
            return from + direction * t;
        }

        internal void StepRoleEffects()
        {
            StepReferenceMeleeHits();
            int now = _run.Frame;
            if (_run.Phase == NightPhase.Fight && _run.Role == NightRole.SmokeMage && now >= Effects.NextManaPulse)
            {
                if (Effects.NextManaPulse > 0)
                    Player.Fp = Math.Min(_run.Attributes.MaxFp, Player.Fp + 1);
                Effects.NextManaPulse = now + _settings.MageManaPulseFrames;
            }

            ref var field = ref Effects.Field;
            if (field.Until > now && field.NextPulse <= now)
            {
                field.NextPulse = now + 30;
                _feedback.Ring(field.Position, _settings.MageFieldRadius, ElementColor(field.Element), 3, 16);
                if (Enemy is { Hp: > 0 } target && AbilityHits(field.Position, target, _settings.MageFieldRadius))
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
                if (now < trap.ArmedAt || Enemy is not { Hp: > 0 } prey || !AbilityHits(trap.Position, prey, _settings.HunterTrapRadius))
                    continue;

                traps.RemoveAt(i);
                bool marked = Effects.MarkUntil > now && (_run.Expedition == null || Effects.MarkTarget == prey);
                HitEnemy(16, 8, NightPoint.Angle(trap.Position, prey.Position), 3, 0, null, false);
                if (marked)
                {
                    Effects.MarkUntil = 0;
                    Effects.RootTarget = prey;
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
            if (Effects.EnemyRootUntil > _run.Frame && (_run.Expedition == null || Effects.RootTarget == enemy))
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
            AbilityHits(summon.Position, enemy, _settings.MagePoisonRadius) ? 1.10 : 2.35;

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
                bool bow = bolt.BowDamage > 0;
                if (bow && bolt.BowLaunchFrame == _run.Frame)
                {
                    bolts[remaining++] = bolt;
                    continue;
                }
                bool heavy = bolt.Attack.Kind == NightActionKind.Heavy;
                double speed = bow ? BowStep(bolt) : heavy ? _settings.StaffBoltHeavySpeed : 18;
                double step = Math.Min(bolt.Distance, speed);
                var end = bolt.Position + bolt.Direction * step;
                bool clear = ArenaSpace.IsBulletInside(end) &&
                    ArenaSpace.IsProjectilePathClear(bolt.Position, end, bolt.Height);
                if (!clear && !bow)
                    continue;
                var enemy = FindBoltTarget(bolt, end, heavy ? _settings.StaffBoltHeavyRadius : 27);
                if (enemy != null)
                {
                    if (bow)
                        HitWithReferenceArrow(bolt, enemy);
                    else if (bolt.CastBoon is { } boon)
                        HitWithBoon(boon, enemy, Math.Atan2(bolt.Direction.Y, bolt.Direction.X), damage: bolt.CompanionDamage);
                    else if (bolt.CompanionDamage > 0)
                        HitEnemy(bolt.CompanionDamage, 2, Math.Atan2(bolt.Direction.Y, bolt.Direction.X), 0, 0, null, false, victim: enemy);
                    else
                        ResolveWeaponHit(enemy, bolt.Attack, bolt.Spec);
                    if (!bow)
                        _feedback.Burst(end, 35, ElementColor(bolt.Element), 6, .53);
                    continue;
                }
                if (!clear)
                    continue;
                bolt.Position = end;
                bolt.Distance -= step;
                if (bolt.Distance > 0)
                    bolts[remaining++] = bolt;
            }
            if (remaining < bolts.Count)
                bolts.RemoveRange(remaining, bolts.Count - remaining);
        }

        private NightEnemy FindBoltTarget(NightMagicBolt bolt, NightPoint end, int radius)
        {
            if (_run.Expedition == null)
                return Enemy is { Hp: > 0 } enemy && BoltHits(bolt, end, enemy, radius) ? enemy : null;

            NightEnemy closest = null;
            double distance = double.PositiveInfinity;
            foreach (var enemy in _run.AttackTargets)
            {
                if (enemy.Hp <= 0 || !BoltHits(bolt, end, enemy, radius))
                    continue;
                var offset = enemy.Position - bolt.Position;
                double gap = bolt.BowDamage > 0 ? offset.X * bolt.Direction.X + offset.Y * bolt.Direction.Y : offset.Length;
                if (gap < distance)
                {
                    closest = enemy;
                    distance = gap;
                }
            }
            return closest;
        }

        private bool BoltHits(NightMagicBolt bolt, NightPoint end, NightEnemy enemy, int radius)
        {
            if (bolt.BowDamage > 0)
                return BowHits(bolt, end, enemy);
            var closest = ClosestPointOnSegment(enemy.Position, bolt.Position, end);
            return NightPoint.Distance(closest, enemy.Position) <= radius &&
                CanReachProjectileTarget(closest, enemy.Position, bolt.Height);
        }
    }
}
