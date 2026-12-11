using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private const double WalkSpeed = 4.25;
        private const double MoveThreshold = .1;
        private const int PerfectEnergyInterval = 360;
        private const int HitEnergyInterval = 120;
        private const double SweepHalfArc = 1.36;

        private readonly NightRun _run;
        private readonly NightTrialSettings _settings;
        private readonly NightInputBuffer _input;
        private readonly NightFeedback _feedback;

        private NightPlayer Player => _run.Player;
        private NightEnemy Enemy => _run.Enemy;
        private bool LightRequested => _run.UsesReferenceWeapons ? _input.Has(NightInputAction.Light) : _input.Light;
        internal INightArenaSpace ArenaSpace { private get; set; }

        internal NightCombat(NightRun run, NightTrialSettings settings, NightInputBuffer input, NightFeedback feedback,
            INightArenaSpace arenaSpace)
        {
            _run = run;
            _settings = settings;
            _input = input;
            _feedback = feedback;
            ArenaSpace = arenaSpace;
        }

        internal void PrepareRound()
        {
            var player = Player;
            bool classic = ArenaSpace == DefaultNightArenaSpace.Instance;
            player.Position = ArenaSpace.PlayerSpawn;
            var enemySpawn = ArenaSpace.EnemySpawn;
            player.Facing = classic ? -.25 : NightPoint.Angle(player.Position, enemySpawn);
            player.Action = default;
            player.Air = default;
            _grappleLandingJumpFramesLeft = 0;
            player.Moving = false;
            player.BowDashUntil = -1;
            ResetReferenceMelee();
            player.Fire = player.DashCooldown = player.SkillCooldown = player.SkillBuff = player.Immune = player.Flash = 0;
            player.LastEnergy = player.LastPerfect = -1000;
            _run.FirstPerfectUsed = _run.FirstRefundUsed = _run.FirstRestUsed = false;
            if (_run.Stats.Charge)
                AddEnergy(40);
            var enemy = new NightEnemy { Position = enemySpawn, GrappleWeight = _settings.BossGrappleWeight };
            if (!classic)
                enemy.Facing = NightPoint.Angle(enemy.Position, player.Position);
            _run.Enemy = enemy;
        }

        private bool Spend(int stamina, int fp)
        {
            if (!_run.RosterEnabled || _run.Phase != NightPhase.Fight)
                return true;
            var p = Player;
            if (p.Stamina < stamina || p.Fp < fp)
            {
                if (p.Stamina < stamina) p.StaminaWarning = 12;
                if (p.Fp < fp) p.FpWarning = 12;
                return false;
            }
            p.Stamina -= stamina;
            p.Fp -= fp;
            if (stamina > 0)
            {
                p.RegenDelay = _run.Attributes.Balance.regenDelay;
                p.RegenFraction = 0;
            }
            return true;
        }

        private void RecoverResources(NightPlayer p)
        {
            p.StaminaWarning = TickDown(p.StaminaWarning);
            p.FpWarning = TickDown(p.FpWarning);
            if (p.RegenDelay > 0)
                p.RegenDelay--;
            else if (p.ActionKind == NightActionKind.None && p.Stamina < _run.Attributes.MaxStamina)
            {
                p.RegenFraction += _run.Attributes.Balance.stPerSecond;
                p.Stamina = Math.Min(_run.Attributes.MaxStamina, p.Stamina + p.RegenFraction / 60);
                p.RegenFraction %= 60;
            }
        }

        internal void StepPlayer(bool frozen)
        {
            var player = Player;
            player.DashCooldown = TickDown(player.DashCooldown);
            player.SkillCooldown = TickDown(player.SkillCooldown);
            player.SkillBuff = TickDown(player.SkillBuff);
            player.Immune = TickDown(player.Immune);
            player.Flash = TickDown(player.Flash);
            if (frozen || player.Hp <= 0)
                return;

            NightPoint? landingJumpVelocity = _grappleLandingJumpFramesLeft > 0 ? _grappleLandingJumpVelocity : null;
            _grappleLandingJumpFramesLeft = TickDown(_grappleLandingJumpFramesLeft);
            RecoverResources(player);
            StepAirMotion(player);
            if (_run.ReferenceWeaponsPreview)
                StepReferenceMeleeClock();
            if (player.Action.ReferenceMelee && StepReferenceMelee(player, ref player.Action))
                return;
            if (player.Action.End)
            {
                player.Action = default;
                if (LightRequested && BeginAttack(NightActionKind.Slash))
                    return;
            }
            else if (player.ActionKind != NightActionKind.None)
            {
                StepPlayerAction(player);
                return;
            }

            if (_input.Has(NightInputAction.GodCall) && TryBoonCall())
                return;

            var movement = _input.Move;
            player.Moving = movement.Length > MoveThreshold &&
                (!_run.UsesReferenceMelee || _meleeTick >= _swordMoveLockedUntil);
            if (_input.Has(NightInputAction.Jump) && !player.Air.Height.HasValue)
            {
                BeginJump(player, landingJumpVelocity);
                return;
            }
            if (_input.Has(NightInputAction.Dash) && TryBeginDash(movement))
                return;

            if (_input.Has(NightInputAction.Parry) && BeginParry())
                return;
            if (_input.Has(NightInputAction.Skill) && player.SkillCooldown == 0)
            {
                double aim = Aim();
                bool used = _run.Role == NightRole.Knight
                    ? !player.Air.Height.HasValue && BeginGrapple()
                    : _run.RosterEnabled && BeginRoleSkill();
                if (used)
                {
                    FireBoonCast(aim);
                    return;
                }
                if (TryBoonCast(aim))
                    return;
            }

            if (_run.Phase == NightPhase.Fight)
            {
                if (!_run.RosterEnabled && _input.Has(NightInputAction.Skill) && player.SkillCooldown == 0 &&
                    Spend(0, _run.Attributes.Balance.skillFp))
                {
                    BeginSkill(movement);
                    return;
                }
                if (_run.RosterEnabled && _run.Role != NightRole.Knight &&
                    !player.Air.Height.HasValue && _input.Has(NightInputAction.Art) && BeginRoleArt())
                    return;
                if ((!_run.RosterEnabled || _run.Role == NightRole.Knight) &&
                    _input.Has(NightInputAction.Art) && player.Energy >= NightRun.MaxEnergy)
                {
                    if (_run.Role == NightRole.Knight)
                    {
                        BeginBlast();
                        return;
                    }
                    player.Action = new NightActionState { Kind = NightActionKind.Art, Angle = Aim(), Duration = _settings.ArtDuration };
                    player.Energy = 0;
                    _input.Consume(NightInputAction.Art);
                    _feedback.Play(NightSound.Art);
                    _feedback.Ring(player.Position, 108, 0xffb86cff, 4, 34);
                    return;
                }
            }

            if (_input.Has(NightInputAction.Drink) && player.Medicine > 0 && player.Hp < _run.Stats.Hp)
            {
                player.Action = new NightActionState { Kind = NightActionKind.Drink, Duration = _settings.DrinkDuration };
                _input.Consume(NightInputAction.Drink);
            }
            else if (_input.Has(NightInputAction.Heavy) && BeginAttack(NightActionKind.Heavy))
                return;
            else if (LightRequested && BeginAttack(NightActionKind.Light1))
                return;
            else if (player.Moving)
            {
                if (player.Air.HorizontalVelocity.Length <= MoveThreshold)
                    Move(player, movement * (WalkSpeed * (_run.Role == NightRole.Bard ? _settings.BardWalkScale : 1)));
                player.Facing = _input.PointerActive && _run.Phase == NightPhase.Fight ? Aim() : Direction(movement);
            }
        }

        private void StepPlayerAction(NightPlayer player)
        {
            ref var action = ref player.Action;
            if (_run.UsesReferenceBow && StepReferenceBow(player, ref action))
                return;
            if ((action.Kind is NightActionKind.Grapple or NightActionKind.GrappleLatch or NightActionKind.GrapplePull) &&
                TryCancelGrapple(action))
                return;
            if (action.Kind == NightActionKind.BardConcert && action.Frame >= 12 &&
                _input.Has(NightInputAction.Dash) && TryBeginDash(_input.Move))
                return;

            var attack = _settings.Attack(action.Kind, action.Weapon?.Kind ?? NightWeaponKind.Greatsword);
            if (attack != null)
            {
                StepWeapon(player, ref action, attack);
                return;
            }

            action.Frame++;
            if (StepKnightAction(ref action))
                return;
            StepRoleAction(ref action);
            if (action.Kind == NightActionKind.Dash)
            {
                double speed = action.Frame <= 10 ? 12.5 - action.Frame * .36 : 4.8;
                Move(player, NightPoint.Unit(action.Angle) * speed);
                if (action.Frame <= 12 && action.Frame % 2 == 0)
                    _feedback.Trail(player);
                action.End = action.Frame >= _settings.DashDuration;
                if (_run.UsesReferenceWeapons)
                {
                    if (LightRequested)
                        BeginAttack(NightActionKind.Slash);
                    return;
                }
                action.FollowUp |= _input.Light;
                if (action.Frame >= _settings.DashSlashStart && action.FollowUp)
                {
                    int guard = Math.Max(0, _settings.DashGuardEnd - action.Frame);
                    if (BeginAttack(NightActionKind.Slash))
                        player.Action.DashGuard = guard;
                }
                return;
            }

            if (action.Kind == NightActionKind.Skill && action.Frame <= 9)
                Move(player, NightPoint.Unit(action.Angle) * 9);
            if (action.Kind == NightActionKind.Art)
            {
                if (action.Frame == _settings.ArtFirstSlash)
                    ArtStrike(player, ref action, -.20);
                if (action.Frame == _settings.ArtSecondSlash)
                    ArtStrike(player, ref action, .20);
            }
            if (action.Kind == NightActionKind.Drink && action.Frame == action.Duration)
            {
                player.Medicine--;
                Heal(_run.Stats.Hp * (_settings.DrinkHpPercent / 100.0));
                _feedback.Play(NightSound.Heal);
            }
            if (action.Frame >= action.Duration)
                player.Action = default;
        }

        private void BeginSkill(NightPoint movement)
        {
            var player = Player;
            double angle = movement.Length > MoveThreshold ? Direction(movement) : Aim();
            player.Action = new NightActionState { Kind = NightActionKind.Skill, Angle = angle, Duration = _settings.SkillDuration };
            player.Facing = angle;
            player.SkillCooldown = _settings.SkillCooldown;
            player.SkillBuff = _settings.SkillHeavyBuff;
            _input.Consume(NightInputAction.Skill);
            _feedback.Play(NightSound.Dash);
            _feedback.Ring(player.Position, 72, 0xe59f68ff, 3, 22);
        }

        private bool TryBeginDash(NightPoint movement)
        {
            var player = Player;
            if (player.DashCooldown != 0 || !Spend(_run.Attributes.Balance.dashSt, 0))
                return false;

            double angle = movement.Length > MoveThreshold ? Direction(movement) : Aim(false);
            player.Facing = angle;
            player.Action = new NightActionState { Kind = NightActionKind.Dash, Angle = angle, FollowUp = _input.Light };
            player.DashCooldown = _run.Stats.Dash;
            if (_run.UsesReferenceBow)
                player.BowDashUntil = _run.Frame + BowDashWindow;
            if (_run.UsesReferenceMelee)
                OpenReferenceMeleeDashWindow();
            _input.Consume(NightInputAction.Dash);
            _feedback.Play(NightSound.Dash);
            _feedback.Ring(player.Position, 34, 0x9ad6cdff, 2, 12);
            ApplyBoonDash(angle);
            return true;
        }

        private bool BeginAttack(NightActionKind kind)
        {
            var player = Player;
            var weapon = _run.HeldWeapon;
            if (kind is NightActionKind.Light1 or NightActionKind.Light2 or NightActionKind.Light3 or NightActionKind.Slash)
            {
                if (_run.UsesReferenceBow)
                    return BeginReferenceBow(player, weapon, _run.Frame <= player.BowDashUntil);
                if (_run.UsesReferenceMelee)
                    return BeginReferenceMelee(player, weapon);
            }
            _run.Attributes.AttackCost(weapon.Kind, kind, out int stamina, out int fp);
            if (!Spend(stamina, fp))
                return false;
            int windup = _settings.Attack(kind, weapon.Kind).Timing(_run.RosterEnabled).Windup;
            if (kind == NightActionKind.Heavy && player.SkillBuff > 0)
            {
                windup = Math.Max(8, windup - 4);
                player.SkillBuff = 0;
            }

            player.Facing = Aim();
            player.Action = new NightActionState
            {
                Kind = kind, Windup = windup, Angle = player.Facing, DashGuard = -1, Stats = _run.Stats, Weapon = weapon,
                StaffReverse = player.NextStaffReverse
            };
            _input.Consume(kind == NightActionKind.Heavy ? NightInputAction.Heavy : NightInputAction.Light);
            player.Moving = false;
            return true;
        }

        private void StepWeapon(NightPlayer player, ref NightActionState action, NightAttackSpec attack)
        {
            action.Frame++;
            int recovery = action.Frame - (action.Windup + attack.Active);
            if (_input.Has(NightInputAction.Dash) && (action.Frame <= attack.WindupCancel || recovery >= attack.Dodge) &&
                TryBeginDash(_input.Move))
                return;

            bool windingUp = action.Frame <= action.Windup;
            if (windingUp || recovery >= attack.Release)
            {
                var move = _input.Move;
                double speed = windingUp ? attack.Steer * WalkSpeed : 3.06;
                if (move.Length > MoveThreshold && speed > 0)
                    Move(player, move * speed);
            }
            if (windingUp && action.Frame >= action.Windup - 3)
            {
                action.Angle += Math.Clamp(AngleGap(Aim(), action.Angle), -.32, .32) * .65;
                player.Facing = action.Angle;
            }
            if (action.Frame == action.Windup + 1)
                ReleaseWeapon(player, ref action, attack);
            if (!windingUp && recovery <= 0)
            {
                if (!NightRoster.IsStaff(action.Weapon.Kind))
                    ActiveWeapon(player, ref action, attack);
                else if (action.Fire)
                    ClearWeaponBullets(player.Position, action, FireSweepSpec(action, attack));
            }
            var timing = attack.Timing(_run.RosterEnabled);
            if (timing.Chain > 0 && recovery >= timing.Chain && LightRequested)
            {
                if (BeginAttack(action.Kind switch
                {
                    NightActionKind.Light1 => NightActionKind.Light2,
                    NightActionKind.Light2 => NightActionKind.Light3,
                    _ => NightActionKind.Light1
                }))
                    return;
            }
            if (recovery >= timing.Recovery)
                player.Action = default;
        }

        private void ReleaseWeapon(NightPlayer player, ref NightActionState action, NightAttackSpec attack)
        {
            bool heavy = action.Kind == NightActionKind.Heavy;
            bool slash = action.Kind == NightActionKind.Slash;
            if (NightRoster.IsStaff(action.Weapon.Kind))
                player.NextStaffReverse = !action.StaffReverse;
            action.Fire = heavy && player.Fire > 0;
            if (action.Fire)
            {
                player.Fire--;
                var sweep = FireSweepSpec(action, attack);
                _feedback.Arc(player.Position, sweep.Reach + 30, action.Angle,
                    ClearHalfArc(sweep, action.Stats), 0xff9e58ff, true, 18);
                if (action.Stats.Refund && !_run.FirstRefundUsed)
                {
                    _run.FirstRefundUsed = true;
                    player.Fire = Math.Min(NightRun.MaxFire, player.Fire + 1);
                }
            }
            if (action.Weapon.Kind == NightWeaponKind.SmokeStaff)
            {
                _run.SmokeShots.Add(new NightSmokeShot
                {
                    Position = player.Position,
                    Height = (player.FlightHeight ?? ArenaSpace.GroundHeight(player.Position)) + NightSmokeShot.LaunchHeight,
                    Attack = action, Spec = attack, Smoke = _settings.Smoke(action.Kind)
                });
                _feedback.Ring(player.Position, heavy ? 53 : 30, 0xc0afdfff, 2, 14);
            }
            else if (action.Weapon.Kind == NightWeaponKind.PlainStaff)
            {
                Effects.Bolts.Add(new NightMagicBolt
                {
                    Position = player.Position, Direction = NightPoint.Unit(action.Angle),
                    Height = (player.FlightHeight ?? ArenaSpace.GroundHeight(player.Position)) + 42,
                    Distance = heavy ? _settings.StaffBoltHeavyReach : attack.Reach + _settings.StaffBoltLightExtraReach,
                    Attack = action, Spec = attack, Element = action.Weapon.Element
                });
                _feedback.Ring(player.Position, 30, ElementColor(action.Weapon.Element), 2, 12);
            }
            else if (action.Weapon.IsTravelLute && !heavy)
            {
                _feedback.Ring(player.Position, attack.Reach, 0xf5d39cff, 5, 16);
                _feedback.Ring(player.Position, attack.Reach * .67, 0xffecb9ff, 2, 11);
            }
            else
                _feedback.Arc(player.Position, attack.Reach, action.Angle, attack.HalfArc,
                    heavy ? 0xffd18affu : slash ? 0xc5e9dfffu : 0xffe4a5ffu, heavy);
            _feedback.Play(heavy ? NightSound.Heavy : slash ? NightSound.Slash : NightSound.Light);
        }

        private NightAttackSpec FireSweepSpec(NightActionState action, NightAttackSpec attack) =>
            NightRoster.IsStaff(action.Weapon.Kind) ? _settings.Attack(NightActionKind.Heavy) : attack;

        private void ClearWeaponBullets(NightPoint position, NightActionState action, NightAttackSpec sweep) =>
            ClearBullets(position, sweep.Reach + 29, action.Angle, ClearHalfArc(sweep, action.Stats));

        internal void StepSmokeShots()
        {
            var shots = _run.SmokeShots;
            var enemy = Enemy;
            int remaining = 0;
            for (int i = 0; i < shots.Count; i++)
            {
                var shot = shots[i];
                double previousDrift = shot.Drift;
                shot.Age++;

                var direction = NightPoint.Unit(shot.Attack.Angle);
                double step = (shot.Drift - previousDrift) * shot.Spec.Reach;
                var end = shot.Position + direction * step;
                if (!ArenaSpace.IsBulletInside(end))
                {
                    end = shot.Position;
                    step = 0;
                }
                if (!ArenaSpace.IsProjectilePathClear(shot.Position, end, shot.Height))
                    continue;

                if (!shot.Hit)
                {
                    if (_run.Expedition != null)
                    {
                        foreach (var target in _run.AttackTargets)
                            if (SmokeHits(shot, direction, step, target))
                            {
                                ResolveSmokeHit(ref shot, target);
                                break;
                            }
                    }
                    else if (SmokeHits(shot, direction, step, enemy))
                        ResolveSmokeHit(ref shot, enemy);
                }

                shot.Position = end;
                if (shot.Age < shot.Smoke.Lifetime)
                    shots[remaining++] = shot;
            }
            if (remaining < shots.Count)
                shots.RemoveRange(remaining, shots.Count - remaining);
        }

        private bool SmokeHits(NightSmokeShot shot, NightPoint direction, double step, NightEnemy enemy)
        {
            if (enemy is not { Hp: > 0 })
                return false;
            var offset = enemy.Position - shot.Position;
            double nearest = Math.Clamp(offset.X * direction.X + offset.Y * direction.Y, 0, step);
            return (offset - direction * nearest).Length <= shot.Radius &&
                CanReachProjectileTarget(shot.Position + direction * nearest, enemy.Position, shot.Height);
        }

        private void ResolveSmokeHit(ref NightSmokeShot shot, NightEnemy enemy)
        {
            ResolveWeaponHit(enemy, shot.Attack, shot.Spec, shot.Density);
            _feedback.Ring(enemy.Position, 46, 0xc0afdfff, 3, 16);
            shot.Hit = true;
        }

        private void ActiveWeapon(NightPlayer player, ref NightActionState action, NightAttackSpec attack)
        {
            var enemy = Enemy is { Hp: > 0 } ? Enemy : null;
            double approach = enemy == null ? double.PositiveInfinity : NightPoint.Distance(player.Position, enemy.Position);
            bool toward = enemy != null && approach > 1 &&
                          Math.Abs(AngleGap(NightPoint.Angle(player.Position, enemy.Position), action.Angle)) < .56;
            double step = Math.Min((double)attack.Lunge / attack.Active, toward ? Math.Max(0, approach - 38) : double.PositiveInfinity);
            Move(player, NightPoint.Unit(action.Angle) * step);
            if (action.Fire)
                ClearWeaponBullets(player.Position, action, attack);
            if (action.Hit)
                return;
            if (_run.Expedition != null)
            {
                foreach (var target in _run.AttackTargets)
                {
                    if (target.Hp <= 0 || !SectorHit(player.Position, target.Position, attack.Reach, action.Angle, attack.HalfArc) ||
                        !CanReachProjectileTarget(player.Position, target.Position,
                            (player.FlightHeight ?? ArenaSpace.GroundHeight(player.Position)) + 32))
                        continue;
                    action.Hit = true;
                    ResolveWeaponHit(target, action, attack);
                }
                return;
            }
            if (enemy == null || !SectorHit(player.Position, enemy.Position, attack.Reach, action.Angle, attack.HalfArc))
                return;
            if (_run.RosterEnabled && !CanReachProjectileTarget(player.Position, enemy.Position,
                (player.FlightHeight ?? ArenaSpace.GroundHeight(player.Position)) + 32))
                return;

            action.Hit = true;
            ResolveWeaponHit(enemy, action, attack);
        }

        private void ResolveWeaponHit(NightEnemy enemy, NightActionState action, NightAttackSpec attack, double damageScale = 1)
        {
            var stats = action.Stats;
            bool heavy = action.Kind == NightActionKind.Heavy;
            bool ordinaryLight = action.Kind is NightActionKind.Light1 or NightActionKind.Light2 or NightActionKind.Light3;
            int multiplier = heavy ? stats.Flame + stats.Ignite : ordinaryLight ? stats.Edge : 0;
            if (stats.Punish && enemy.Mode == NightEnemyMode.Broken)
                multiplier += 35;
            double scaling = _run.Attributes.WeaponPower(action.Weapon.Kind);
            double poiseScale = stats.Shear;
            if (_run.Role == NightRole.Rogue &&
                Math.Abs(AngleGap(NightPoint.Angle(enemy.Position, Player.Position), enemy.Facing)) > 2.10)
            {
                scaling *= _settings.RogueBackDamage;
                poiseScale *= _settings.RogueBackPoise;
            }
            if (_run.Role == NightRole.Bard && action.Weapon.IsTravelLute && Effects.BardBoostUntil > _run.Frame)
                scaling *= _settings.BardBoostPower;
            int damage = Round(attack.Damage * NightEquipment.TierPower(action.Weapon.Tier) * scaling *
                (1 + multiplier / 100.0) * damageScale);
            int poise = attack.Poise + (action.Kind == NightActionKind.Slash ? stats.Step : 0) + (action.Fire ? 20 : 0);
            int finalPoise = Round(poise * poiseScale);
            if (_run.BoonExpedition && heavy && _run.Boons.HasDuo(2) && enemy.BoonChill > 0)
                finalPoise += 18;
            HitEnemy(damage, finalPoise, action.Angle, attack.EnemyHitstop, attack.Knockback, stats, heavy, victim: enemy);
            ApplyWeaponBoons(enemy, action);
        }

        private void ArtStrike(NightPlayer player, ref NightActionState action, double offset)
        {
            const int reach = 326;
            double direction = action.Angle + offset;
            _feedback.Arc(player.Position, reach, direction, .16, 0xffc274ff, true, 24);
            ClearBullets(player.Position, reach, direction, .22);
            if (!action.Hit && Enemy is { Hp: > 0 } && SectorHit(player.Position, Enemy.Position, reach, direction, .25))
            {
                action.Hit = true;
                HitEnemy(90, 28, direction, 5, 27, null, true);
            }

            var ray = NightPoint.Unit(direction);
            for (int i = 1; i <= 7; i++)
                _feedback.Burst(player.Position + ray * (i * 42), 7, 0xffc367ff, 6);
            _feedback.Kick(8, .08);
        }

        internal void StepEnemy(bool frozen) => StepEnemy(Enemy, frozen);

        internal void StepEnemy(NightEnemy enemy, bool frozen)
        {
            if (enemy == null || enemy.Hp <= 0 || frozen)
                return;
            if (enemy.HitStop > 0)
            {
                enemy.HitStop--;
                return;
            }

            enemy.Flash = TickDown(enemy.Flash);
            enemy.Weakened = TickDown(enemy.Weakened);
            enemy.Moving = false;
            if (enemy.Reaction.Left > 0)
                enemy.Reaction.Left--;
            enemy.StaggerLock = TickDown(enemy.StaggerLock);
            enemy.Frame++;
            StepBoonStatus(enemy);
            if (enemy.Hp <= 0 || StepCrowdControl(enemy))
                return;
            if (enemy.Velocity.X != 0 || enemy.Velocity.Y != 0)
            {
                Move(enemy, enemy.Velocity);
                enemy.Velocity *= .72;
                if (enemy.Velocity.Length < .15)
                    enemy.Velocity = default;
            }

            var player = Player;
            var targetPoint = ActiveDecoy(enemy)?.Position ?? player.Position;
            double distance = NightPoint.Distance(enemy.Position, targetPoint);
            switch (enemy.Mode)
            {
                case NightEnemyMode.Intro:
                    if (enemy.Frame >= _settings.Intro)
                        Seek(enemy);
                    break;
                case NightEnemyMode.Broken:
                    if (enemy.Frame >= _settings.BreakDuration)
                    {
                        enemy.Poise = enemy.PoiseLimit;
                        Seek(enemy);
                    }
                    break;
                case NightEnemyMode.Stagger:
                    if (enemy.Frame >= _settings.StaggerDuration)
                        Seek(enemy);
                    break;
                case NightEnemyMode.Recover:
                    int recover = enemy.Intent switch
                    {
                        NightEnemyIntent.Sweep => _settings.SweepRecovery,
                        NightEnemyIntent.Shockwave => _settings.ExpeditionShockwaveRecovery,
                        _ => _settings.FanRecovery
                    };
                    if (enemy.Frame >= recover)
                        Seek(enemy);
                    break;
                case NightEnemyMode.Telegraph:
                    if (!StepTelegraph(enemy))
                        return;
                    break;
                case NightEnemyMode.Seek:
                    enemy.Facing = NightPoint.Angle(enemy.Position, targetPoint);
                    bool inMelee = distance < enemy.SweepReach - (enemy.IsMinion ? 2 : 4);
                    bool wantsShockwave = enemy.ShockwavePulses > 0 && enemy.AttacksStarted % 2 == 0 &&
                        distance <= enemy.ShockwaveReach + 15;
                    bool attack = wantsShockwave ? enemy.Frame >= 14 : (enemy.Frame >= 9 && inMelee) ||
                        (enemy.UsesFan && ((enemy.Frame >= 33 && distance < 555) || enemy.Frame >= 80));
                    if (attack)
                    {
                        enemy.Mode = NightEnemyMode.Telegraph;
                        enemy.Intent = wantsShockwave ? NightEnemyIntent.Shockwave :
                            (inMelee ? NightEnemyIntent.Sweep : NightEnemyIntent.Fan);
                        enemy.PendingShockwaves = wantsShockwave ? enemy.ShockwavePulses : 0;
                        enemy.AttacksStarted++;
                        enemy.Frame = 0;
                        _feedback.Play(NightSound.Warn);
                    }
                    else if (distance > (enemy.IsMinion ? 62 : 96))
                    {
                        Move(enemy, NightPoint.Unit(enemy.Facing) * EnemyMoveSpeed(enemy) * (enemy.IsMinion ? 1.16 : 1) *
                            (enemy.BoonChill > 0 ? .60 : 1));
                        enemy.Moving = true;
                    }
                    break;
            }

            distance = NightPoint.Distance(enemy.Position, player.Position);
            if (distance < 37 && player.Hp > 0 && player.ActionKind is not
                (NightActionKind.Dash or NightActionKind.Skill or NightActionKind.Grapple or NightActionKind.GrappleLatch or
                    NightActionKind.GrapplePull or NightActionKind.HunterRush or NightActionKind.RogueShadow))
                Move(player, NightPoint.Unit(NightPoint.Angle(enemy.Position, player.Position)) * ((37 - distance) * .58));
        }

        private bool StepTelegraph(NightEnemy enemy)
        {
            if (enemy.Frame < enemy.Windup(_settings))
                return false;

            if (enemy.Intent == NightEnemyIntent.Shockwave)
            {
                EmitShockwave(enemy);
                if (--enemy.PendingShockwaves > 0)
                {
                    enemy.Frame = 0;
                    _feedback.Play(NightSound.Warn);
                    return true;
                }
            }
            else if (enemy.Intent == NightEnemyIntent.Sweep)
            {
                double reach = enemy.SweepReach;
                int damage = Round(24 * enemy.DamageScale);
                _feedback.Arc(enemy.Position, reach, enemy.Facing, SweepHalfArc, 0xff915eff, true, 16);
                _feedback.Play(NightSound.Heavy);
                if (ActiveDecoy(enemy) is { } decoy && SectorHit(enemy.Position, decoy.Position, reach, enemy.Facing, SweepHalfArc))
                    HitDecoy(decoy, damage);
                if (SectorHit(enemy.Position, Player.Position, reach, enemy.Facing, SweepHalfArc) &&
                    (_run.Expedition == null || CanReachProjectileTarget(enemy.Position, Player.Position,
                        ArenaSpace.GroundHeight(enemy.Position) + 32, Player.FlightHeight)))
                {
                    if (TryParry(NightPoint.Angle(Player.Position, enemy.Position), melee: true))
                    {
                        ParryEnemy(enemy);
                        return true;
                    }
                    HitPlayer(damage, enemy.Facing, enemy);
                }
            }
            else
            {
                double height = ArenaSpace.GroundHeight(enemy.Position) + NightBullet.LaunchHeight;
                int sideCount = enemy.CurrentFanProjectiles / 2;
                for (int i = -sideCount; i <= sideCount; i++)
                {
                    var ray = NightPoint.Unit(enemy.Facing + i * .25);
                    var muzzle = enemy.Position + ray * 38;
                    if (ArenaSpace.IsBulletInside(muzzle) && ArenaSpace.IsProjectilePathClear(enemy.Position, muzzle, height))
                        _run.Bullets.Add(new NightBullet(muzzle, ray * 5.1, height, enemy));
                }
                _feedback.Play(NightSound.Fan);
                _feedback.Kick(2);
            }
            enemy.Mode = NightEnemyMode.Recover;
            enemy.Frame = 0;
            return true;
        }

        private void EmitShockwave(NightEnemy enemy)
        {
            double reach = enemy.ShockwaveReach;
            double ground = ArenaSpace.GroundHeight(Player.Position);
            int damage = Round(_settings.ExpeditionShockwaveDamage * enemy.DamageScale);
            _feedback.Ring(enemy.Position, reach, 0xffa75fff, 8, 23);
            _feedback.Play(NightSound.Heavy);
            _feedback.Kick(3.4);
            if (ActiveDecoy(enemy) is { } decoy && NightPoint.Distance(enemy.Position, decoy.Position) <= reach)
                HitDecoy(decoy, damage);
            if (NightPoint.Distance(enemy.Position, Player.Position) > reach ||
                Player.FlightHeight is double height && height > ground + 32)
                return;
            if (CanReachProjectileTarget(enemy.Position, Player.Position, ArenaSpace.GroundHeight(enemy.Position) + 32))
                HitPlayer(damage, NightPoint.Angle(enemy.Position, Player.Position), enemy);
        }

        internal void StepBullets(bool playerFrozen)
        {
            var bullets = _run.Bullets;
            int remaining = 0;
            for (int i = 0; i < bullets.Count; i++)
            {
                var bullet = bullets[i];
                if (bullet.DeflectDelay > 0 && (playerFrozen || --bullet.DeflectDelay > 0))
                {
                    bullets[remaining++] = bullet;
                    continue;
                }
                var next = bullet.Position + bullet.Velocity;
                if (!ArenaSpace.IsBulletInside(next) || !ArenaSpace.IsProjectilePathClear(bullet.Position, next, bullet.Height))
                    continue;

                bullet.Position = next;
                bullet.Ttl--;
                if (!bullet.Deflected && NightPoint.Distance(Player.Position, next) < 24 &&
                    CanReachProjectileTarget(next, Player.Position, bullet.Height, Player.FlightHeight))
                {
                    double angle = Direction(bullet.Velocity);
                    if (TryParry(angle + Math.PI))
                    {
                        DeflectBullet(ref bullet, angle + Math.PI);
                        bullets[remaining++] = bullet;
                    }
                    else
                        HitPlayer(Round(15 * (bullet.Source?.DamageScale ?? 1)), angle, bullet.Source);
                }
                else if (!bullet.Deflected && Effects.Summon is { Element: NightElement.Neutral, Hp: > 0 } decoy &&
                    NightPoint.Distance(decoy.Position, next) < 25 && CanReachProjectileTarget(next, decoy.Position, bullet.Height))
                    HitDecoy(decoy, Round(15 * (bullet.Source?.DamageScale ?? 1)));
                else if (bullet.Ttl > 0)
                    bullets[remaining++] = bullet;
            }
            bullets.RemoveRange(remaining, bullets.Count - remaining);
        }

        private void ClearBullets(NightPoint from, double reach, double angle, double halfArc)
        {
            var bullets = _run.Bullets;
            int remaining = 0;
            for (int i = 0; i < bullets.Count; i++)
            {
                var bullet = bullets[i];
                if (SectorHit(from, bullet.Position, reach, angle, halfArc) &&
                    CanReachProjectileTarget(bullet.Position, from, bullet.Height))
                    _feedback.Burst(bullet.Position, 19, 0xffd27bff, 5, .65);
                else
                    bullets[remaining++] = bullet;
            }
            bullets.RemoveRange(remaining, bullets.Count - remaining);
        }

        private bool CanReachProjectileTarget(NightPoint from, NightPoint target, double height, double? targetHeight = null)
        {
            const double torsoHeight = 90;
            double heightAboveFeet = height - (targetHeight ?? ArenaSpace.GroundHeight(target));
            return heightAboveFeet > 0 && heightAboveFeet <= torsoHeight &&
                ArenaSpace.IsProjectilePathClear(from, target, height);
        }

        internal void ApplyStormDamage(int damage)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (_run.DebugImmortal)
                return;
#endif
            if (Player.Hp <= 0 || Player.Immune > 0 || TryLastStand(Player, damage))
                return;

            Player.Hp = Math.Max(0, Player.Hp - damage);
            Player.Flash = 9;
            _run.DamageTaken += damage;
            _feedback.Number(Player, $"−{damage}", 0xdca6efff, true);
        }

        private void HitPlayer(int raw, double angle, NightEnemy source = null)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (_run.DebugImmortal)
                return;
#endif
            var player = Player;
            if (player.Hp <= 0)
                return;
            ref var action = ref player.Action;
            if (action.Kind == NightActionKind.Slash && action.DashGuard >= action.Frame)
                return;
            if (action.Kind == NightActionKind.Dash && action.Frame >= _settings.DashGuardStart && action.Frame <= _settings.DashGuardEnd)
            {
                if (action.Frame <= _settings.PerfectGuardEnd)
                    PerfectDodge(player, ref action);
                return;
            }
            if (player.Immune > 0)
                return;

            int damage = Round(raw * (1 - _run.Stats.Guard / 100.0));
            if ((source ?? Enemy) is { Weakened: > 0 })
                damage = Round(damage * (1 - _settings.BlastWeakenPercent / 100.0));
            if (TryLastStand(player, damage))
                return;
            _grappleLandingJumpFramesLeft = 0;
            if (action.Kind == NightActionKind.GrapplePull)
                PlacePlayerOnGround();
            player.Hp = Math.Max(0, player.Hp - damage);
            _run.DamageTaken += damage;
            player.Immune = 29;
            player.Flash = 11;
            Move(player, NightPoint.Unit(angle) * 19);
            player.Action = new NightActionState { Kind = NightActionKind.Hurt, Duration = 19 };
            _feedback.Number(player, "−" + damage, 0xff9181ff, true);
            _feedback.Burst(player.Position, 33, 0xf29474ff, 14);
            _feedback.Kick(9, .14);
            _feedback.Play(NightSound.Hurt);
        }

        private void PerfectDodge(NightPlayer player, ref NightActionState action)
        {
            if (action.Perfect)
                return;
            action.Perfect = true;
            player.Fire = Math.Min(NightRun.MaxFire, player.Fire + 1);
            if (!_run.FirstPerfectUsed)
            {
                _run.FirstPerfectUsed = true;
                Heal(_run.Stats.Hp * (.05 + _run.Stats.Renew / 100.0));
                if (_run.Stats.Focus)
                    AddEnergy(15);
            }
            if (_run.Frame - player.LastPerfect >= PerfectEnergyInterval)
            {
                player.LastPerfect = _run.Frame;
                AddEnergy(10);
                ChargeGodGauge(10);
            }
            _feedback.Banner("完美闪避 · 火种 +1", 38);
            _feedback.Burst(player.Position, 32, 0xffe29aff, 15, 1.05);
            _feedback.Ring(player.Position, 88, 0xffd980ff, 4, 19);
            _feedback.Kick(3, .10);
            _feedback.Play(NightSound.Dodge);
        }

        private void HitEnemy(int damage, int poise, double angle, int stop, int knock, NightStats? charge, bool heavy,
            bool damageOnly = false, NightEnemy victim = null)
        {
            var enemy = victim ?? Enemy;
            var player = Player;
            if (enemy == null || enemy.Hp <= 0)
                return;
            bool wasBroken = enemy.Mode == NightEnemyMode.Broken;
            if (Effects.MarkUntil > _run.Frame && (_run.Expedition == null || Effects.MarkTarget == enemy))
                damage = Round(damage * _settings.HunterMarkPower);
            if (enemy.GuardsFront && !heavy && !damageOnly &&
                Math.Abs(AngleGap(angle + Math.PI, enemy.Facing)) <= 1.18)
            {
                damage = Math.Max(1, Round(damage * _settings.FrontalLightDamage));
                poise = Round(poise * .65);
                stop = knock = 0;
            }
            enemy.Hp = Math.Max(0, enemy.Hp - damage);
            if (enemy.Camp is { Engaged: false } camp)
                camp.Attacked = true;
            _run.BestDamage = Math.Max(_run.BestDamage, damage);
            _feedback.Number(enemy, damage.ToString(), heavy ? 0xffcf7fffu : 0xfff0ceffu, heavy);
            if (charge.HasValue && _run.BoonExpedition && _run.Frame - _run.LastGodCharge >= 22)
            {
                _run.LastGodCharge = _run.Frame;
                ChargeGodGauge(8);
            }
            if (damageOnly)
                return;

            var impact = heavy ? NightImpactKind.Heavy : knock >= 20 ? NightImpactKind.Finisher : NightImpactKind.Light;
            int recoil = heavy ? 17 : impact == NightImpactKind.Finisher ? 13 : 9;
            enemy.Reaction = new NightReaction(impact, angle, recoil);
            enemy.Flash = heavy ? 8 : 5;
            var direction = NightPoint.Unit(angle);
            if (!enemy.Bracing)
                enemy.Velocity = direction * (knock * .25);
            if (!wasBroken)
                enemy.Poise = Math.Max(0, enemy.Poise - poise);

            var contact = enemy.Position - direction * 18;
            _feedback.Impact(contact, angle, impact, heavy ? 15 : 10);
            _feedback.Burst(contact, 61, heavy ? 0xffae6effu : 0xfff1baffu, heavy ? 23 : 10, heavy ? 1.3 : .87);
            if (heavy)
                _feedback.Ring(enemy.Position, 72, 0xffc18aff, 3, 15);
            _run.Stop = Math.Max(_run.Stop, heavy ? 2 : 1);
            StopEnemy(enemy, stop);
            _feedback.Kick(heavy ? 7 : 2.3, heavy ? .065 : 0);
            if (charge.HasValue && _run.Frame - player.LastEnergy >= HitEnergyInterval)
            {
                player.LastEnergy = _run.Frame;
                AddEnergy(3 + _run.Attributes.HitEnergyBonus + charge.Value.Spirit);
            }
            if (enemy.Hp > 0 && !wasBroken && enemy.Poise == 0)
            {
                BreakEnemy(enemy);
                return;
            }
            if (enemy.Hp > 0 && heavy && enemy.StaggerLock == 0 && enemy.Mode == NightEnemyMode.Telegraph && enemy.Frame < 18)
            {
                enemy.Mode = NightEnemyMode.Stagger;
                enemy.Intent = NightEnemyIntent.None;
                enemy.Frame = 0;
                enemy.StaggerLock = 105;
                _feedback.Banner("打断", 22);
            }
            _feedback.Play(heavy ? NightSound.Hard : NightSound.Hit);
        }

        private void StopEnemy(NightEnemy enemy, int frames)
        {
            if (_run.Expedition == null)
                _run.EnemyStop = Math.Max(_run.EnemyStop, frames);
            else
                enemy.HitStop = Math.Max(enemy.HitStop, frames);
        }

        private void BreakEnemy(NightEnemy enemy)
        {
            enemy.Mode = NightEnemyMode.Broken;
            enemy.Frame = 0;
            enemy.Moving = false;
            enemy.Poise = 0;
            enemy.Reaction = new NightReaction(NightImpactKind.Break, enemy.Reaction.Angle, 23);
            _run.Stop = Math.Max(_run.Stop, 3);
            StopEnemy(enemy, 8);
            _feedback.Ring(enemy.Position, 130, 0xffd17dff, 5, 25);
            _feedback.Ring(enemy.Position, 92, 0xff9770ff, 3, 21);
            _feedback.Burst(enemy.Position, 64, 0xfff0aaff, 32, 1.35);
            _feedback.Kick(10, .14);
            _feedback.Banner("破韧", 40);
            _feedback.Play(NightSound.Break);
            if (_run.Stats.Rest && !_run.FirstRestUsed)
            {
                _run.FirstRestUsed = true;
                Heal(10);
            }
        }

        private void Heal(double amount)
        {
            int actual = Math.Min(_run.Stats.Hp - Player.Hp, Round(amount));
            if (actual <= 0)
                return;
            Player.Hp += actual;
            _feedback.Number(Player, "+" + actual, 0xb9e4b5ff);
        }

        private void AddEnergy(int amount) => Player.Energy = Math.Min(NightRun.MaxEnergy, Player.Energy + amount);

        private double Aim(bool snapToEnemy = true)
        {
            var player = Player;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (snapToEnemy && _run.DebugAim && DebugAimTarget() is { } debugTarget)
                return NightPoint.Angle(player.Position, debugTarget.Position);
#endif
            var enemy = Enemy;
            bool livingEnemy = enemy is { Hp: > 0 };
            if (_input.StickAim.Length > .18)
                return Direction(_input.StickAim);
            if (_input.PointerActive)
            {
                if (snapToEnemy && livingEnemy && _run.Expedition == null && (_input.UseWorldPointer
                        ? _input.WorldPointerHoveringEnemy : PointsAtEnemy(_input.PointerOnStage, enemy)))
                    return NightPoint.Angle(player.Position, enemy.Position);
                if (NightPoint.Distance(_input.Pointer, player.Position) > (_input.UseWorldPointer ? 0 : 9))
                    return NightPoint.Angle(player.Position, _input.Pointer);
            }
            return livingEnemy ? NightPoint.Angle(player.Position, enemy.Position) : player.Facing;
        }

        private static void Seek(NightEnemy enemy)
        {
            enemy.Mode = NightEnemyMode.Seek;
            enemy.Frame = 0;
        }

        private void Move(NightActor actor, NightPoint amount)
        {
            if (actor is NightPlayer && _run.Expedition is { Stage: NightExpeditionStage.FinalGate } shelter)
                amount = shelter.LimitToShelter(actor.Position + amount) - actor.Position;
            if (actor is NightPlayer player && player.Air.GrappleOrigin.HasValue && player.Air.Height is { } height)
            {
                TryMoveInGrappleAir(player, amount, height);
                return;
            }
            if (actor is NightEnemy { IsMinion: false } &&
                _run.Expedition is { Stage: NightExpeditionStage.NightBoss } expedition)
            {
                double limit = expedition.Radius - 95;
                var offset = actor.Position + amount - expedition.Center;
                if (offset.Length > limit)
                    amount = expedition.Center + offset * (limit / offset.Length) - actor.Position;
            }
            actor.Position = ArenaSpace.ResolveMove(actor.Position, amount);
        }
        private static int TickDown(int value) => Math.Max(0, value - 1);
        private static double Direction(NightPoint movement) => Math.Atan2(movement.Y, movement.X);
        private static double ClearHalfArc(NightAttackSpec attack, NightStats stats) => attack.HalfArc * (stats.Wide ? 1.3 : 1);
    }
}
