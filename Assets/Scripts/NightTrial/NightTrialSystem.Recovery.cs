using System;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    public sealed partial class NightTrialSystem
    {
        private NightLoot FindLostExperience()
        {
            if (State.Expedition == null)
                return null;
            foreach (var item in State.Loot)
                if (item.Kind == NightLootKind.LostExperience && NightPoint.Distance(item.Position, State.Player.Position) <= 76)
                    return item;
            return null;
        }

        private void ResolveExpeditionDefeat()
        {
            var run = State;
            var expedition = run.Expedition;
            run.Deaths++;
            if (expedition.Exploring)
            {
                ResolveFieldCamps();
                int lostExperience = run.BoonExpedition ? 0 : run.Experience;
                if (!run.BoonExpedition && run.Level > 1)
                {
                    run.Level--;
                    lostExperience += expedition.ExperienceToNextLevel(run.Level);
                    run.Attributes.ApplyLevel(_balance.roles[(int)run.Role], run.Role, run.Level);
                }
                run.Experience = 0;
                run.Drops.RemoveAll(item => item.Kind == NightLootKind.LostExperience);
                if (lostExperience > 0)
                {
                    var position = _arenaSpace.ClampDropPosition(run.Player.Position);
                    run.Drops.Add(new NightLoot(NightLootKind.LostExperience, position, experienceAmount: lostExperience));
                }

                foreach (var camp in expedition.Camps)
                {
                    camp.Engaged = camp.Attacked = false;
                    foreach (var enemy in camp.Members)
                    {
                        if (enemy.Hp <= 0)
                            continue;
                        enemy.Intent = NightEnemyIntent.None;
                        enemy.Mode = NightEnemyMode.Guard;
                        enemy.Reaction = default;
                        enemy.Velocity = default;
                    }
                }
                run.EncounterEnemies.Clear();
                run.Enemy = null;
                run.Phase = NightPhase.Rest;
                var checkpoint = FindSafeCheckpoint(expedition);
                RecoverPlayer(checkpoint);
                Feedback.Banner(lostExperience > 0 ? "重燃 · 可前往标记回收经验" : run.BoonExpedition ? "重燃 · 已回到安全处" : "重燃 · 返回巡灯台", 145);
                return;
            }

            if (!run.NightRevivalUsed && expedition.Stage is NightExpeditionStage.NightBoss or NightExpeditionStage.FinalBoss)
            {
                run.NightRevivalUsed = true;
                var point = expedition.IsOutside(run.Player.Position) ? expedition.NightCenter : run.Player.Position;
                RecoverPlayer(_arenaSpace.ClampDropPosition(point));
                Feedback.Banner("夜战重燃 · 本战唯一一次", 115);
                return;
            }

            RecordHallOutcome(won: false);
            FinishFight();
        }

        private NightPoint FindSafeCheckpoint(NightExpedition expedition)
        {
            var position = expedition.Checkpoint;
            if (!expedition.IsOutside(position))
                return position;

            var closest = expedition.NightCenter;
            double distance = double.PositiveInfinity;
            foreach (var item in State.Loot)
            {
                if (item.Kind != NightLootKind.Shrine || expedition.IsOutside(item.Position))
                    continue;
                double gap = NightPoint.Distance(State.Player.Position, item.Position);
                if (gap < distance)
                {
                    closest = item.Position;
                    distance = gap;
                }
            }
            return closest;
        }

        private void RecoverPlayer(NightPoint position)
        {
            var run = State;
            _combat.PlacePlayerOnGround();
            run.Player.Position = position;
            run.Player.Action = default;
            run.Player.Moving = false;
            run.Player.Fire = 0;
            run.Player.Immune = 150;
            run.Player.DashCooldown = 0;
            run.LastStandUsed = false;
            run.Bullets.Clear();
            run.SmokeShots.Clear();
            run.RoleEffects.Clear();
            run.Stop = run.EnemyStop = 0;
            run.Expedition.Exposure = 0;
            run.Nearby = null;
            RefreshEquipment();
            run.Player.Hp = run.Stats.Hp;
            run.RefillResources();
            ClearInput();
        }

        private void RecordHallOutcome(bool won)
        {
            var run = State;
            if (!run.HallCampaign || run.SettlementRecorded)
                return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (run.DebugUsed)
                return;
#endif

            var profile = NightHallProfile.Load();
            run.SettlementMarks = won ? 3 : 1;
            profile.marks += run.SettlementMarks;
            if (won)
                profile.victories++;
            profile.Save();
            run.SettlementRecorded = true;
        }
    }
}
