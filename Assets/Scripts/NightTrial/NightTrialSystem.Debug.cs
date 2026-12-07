#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;

namespace NightTrial
{
    internal enum NightDebugAction
    {
        Forward, FirstNight, SecondDay, SecondNight, FinalBattle, ClearEncounter,
        Level, MaxLevel, Experience, Refill, Art, Reward, Immortal, Aim, Defeat
    }

    public sealed partial class NightTrialSystem
    {
        internal bool DebugAvailable => InPlay && State.Expedition != null;
        internal NightEnemy DebugAimTarget => DebugAvailable && State.DebugAim ? _combat.DebugAimTarget() : null;

        internal bool RestartDebugExpedition(uint seed)
        {
            if (!DebugAvailable)
                return false;
            var run = State;
            BeginExpedition(seed, run.Expedition.Target, run.Attributes.Relic, run.HallCampaign, run.BoonExpedition);
            State.DebugUsed = true;
            return true;
        }

        internal void CloseDebugPause()
        {
            if (MenuKind == NightMenuKind.Pause)
                CloseMenu();
        }

        internal void SetDebugSpeed(int speed)
        {
            if (!DebugAvailable || speed is not (1 or 2 or 4 or 8) || State.DebugSpeed == speed)
                return;
            State.DebugUsed = true;
            State.DebugSpeed = speed;
        }

        internal void ApplyDebugAction(NightDebugAction action)
        {
            if (!DebugAvailable)
                return;
            int target = action switch
            {
                NightDebugAction.FirstNight => 4,
                NightDebugAction.SecondDay => 5,
                NightDebugAction.SecondNight => 9,
                NightDebugAction.FinalBattle => 11,
                _ => -1
            };
            if (target >= 0 && DebugStageIndex() >= target)
                return;

            var run = State;
            run.DebugUsed = true;
            if (target >= 0 || action == NightDebugAction.Forward)
            {
                CloseMenu();
                if (target < 0)
                    AdvanceDebugStage();
                else
                {
                    for (int stage = DebugStageIndex(); stage < target;)
                    {
                        AdvanceDebugStage();
                        int advanced = DebugStageIndex();
                        if (advanced <= stage)
                            break;
                        stage = advanced;
                    }
                }
                ClearInput();
                return;
            }

            switch (action)
            {
                case NightDebugAction.ClearEncounter: ClearDebugEncounter(); break;
                case NightDebugAction.Level when !run.BoonExpedition: SetDebugLevel(Math.Min(NightExpedition.MaxLevel, run.Level + 1)); break;
                case NightDebugAction.MaxLevel when !run.BoonExpedition: SetDebugLevel(NightExpedition.MaxLevel); break;
                case NightDebugAction.Experience when !run.BoonExpedition: AwardExperience(500); break;
                case NightDebugAction.Refill:
                    run.Player.Hp = run.Stats.Hp;
                    run.Player.Medicine = run.MedicineCapacity;
                    run.RefillResources();
                    break;
                case NightDebugAction.Art:
                    run.Player.Energy = NightRun.MaxEnergy;
                    run.GodGauge = NightRun.MaxGodGauge;
                    run.Player.SkillCooldown = 0;
                    break;
                case NightDebugAction.Reward when run.BoonExpedition:
                    AddBoonReward((NightBoonGod)(run.NextId % NightBoonCatalog.GodCount),
                        PlaceReachableDrop(run.Player.Position, new NightPoint(42, 0)), 2);
                    break;
                case NightDebugAction.Reward:
                    var options = NightEquipment.RollRewards(run, Settings, NightTier.Purple);
                    var position = PlaceReachableDrop(run.Player.Position, new NightPoint(42, 0));
                    run.Drops.Add(new NightLoot(NightLootKind.Orb, position, NightTier.Purple, options: options));
                    break;
                case NightDebugAction.Immortal: run.DebugImmortal = !run.DebugImmortal; break;
                case NightDebugAction.Aim: run.DebugAim = !run.DebugAim; break;
                case NightDebugAction.Defeat:
                    CloseMenu();
                    run.Player.Hp = 0;
                    ResolveExpeditionFight();
                    break;
            }
        }

        private void SetDebugLevel(int level)
        {
            var run = State;
            run.Level = level;
            run.Attributes.ApplyLevel(_balance.roles[(int)run.Role], run.Role, level);
            RefreshEquipment();
            run.RefillResources();
        }

        internal int DebugStageIndex()
        {
            var expedition = State.Expedition;
            if (!DebugAvailable)
                return 12;
            return expedition.Stage switch
            {
                NightExpeditionStage.Daylight => (expedition.Day - 1) * 5,
                NightExpeditionStage.Closing => (expedition.Day - 1) * 5 + 1,
                NightExpeditionStage.Respite => (expedition.Day - 1) * 5 + 2,
                NightExpeditionStage.FinalClosing => (expedition.Day - 1) * 5 + 3,
                NightExpeditionStage.NightBoss => (expedition.Day - 1) * 5 + 4,
                NightExpeditionStage.FinalGate => 10,
                _ => 11
            };
        }

        private void AdvanceDebugStage()
        {
            var run = State;
            var expedition = run.Expedition;
            if (expedition.Exploring)
            {
                if (expedition.Stage == NightExpeditionStage.FinalClosing)
                    PlaceDebugPlayer(expedition.NightCenter);
                expedition.DayFrames += Math.Max(0, expedition.PhaseFrames - expedition.Frames - 1);
                expedition.Frames = expedition.PhaseFrames - 1;
                AdvanceExpedition();
            }
            else if (expedition.Stage == NightExpeditionStage.FinalGate)
            {
                PlaceDebugPlayer(PlaceReachableDrop(expedition.Gate, new NightPoint(40, 110)));
                StartExpeditionBoss(final: true);
            }
            else
                ClearDebugEncounter();
        }

        private void PlaceDebugPlayer(NightPoint position)
        {
            var run = State;
            _combat.PlacePlayerOnGround();
            run.Player.Action = default;
            run.Player.Position = _arenaSpace.ClampDropPosition(position);
            run.Player.Moving = false;
            run.Nearby = null;
            run.Stop = run.EnemyStop = 0;
        }

        private void ClearDebugEncounter()
        {
            if (State.Expedition.Exploring || State.EncounterEnemies.Count == 0)
                return;
            foreach (var enemy in State.EncounterEnemies)
                enemy.Hp = 0;
            ResolveExpeditionFight();
        }
    }

    internal sealed partial class NightCombat
    {
        internal NightEnemy DebugAimTarget()
        {
            var position = Player.Position;
            double height = (Player.FlightHeight ?? ArenaSpace.GroundHeight(position)) + 38;
            double range = 490;
            NightEnemy target = null;
            foreach (var enemy in _run.AttackTargets)
            {
                double distance = NightPoint.Distance(position, enemy.Position);
                if (enemy.Hp <= 0 || distance >= range || !CanReachProjectileTarget(position, enemy.Position, height))
                    continue;
                range = distance;
                target = enemy;
            }
            return target;
        }
    }
}
#endif
