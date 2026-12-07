namespace NightTrial
{
    public sealed partial class NightTrialSystem
    {
        private const int LocalBoonPlayer = 0;
        private const double BeaconRadius = 1020;
        private const double DiscoverRange = 260;

        private void BeginBoonDay()
        {
            var run = State;
            var expedition = run.Expedition;
            run.Drops.RemoveAll(drop => drop.Kind == NightLootKind.Beacon);
            foreach (var landmark in expedition.Landmarks)
                if (landmark.BeaconDay == expedition.Day)
                    run.Drops.Add(landmark);

            if (run.Role != NightRole.Hunter)
                return;
            int extra = 2;
            foreach (var camp in expedition.Camps)
            {
                if (camp.Day != expedition.Day || camp.GodRevealed)
                    continue;
                camp.GodRevealed = true;
                if (--extra == 0)
                    break;
            }
        }

        private void RevealNearbyFaction()
        {
            var run = State;
            foreach (var camp in run.Expedition.Camps)
                if (camp.Day == run.Expedition.Day && !camp.GodRevealed &&
                    NightPoint.Distance(run.Player.Position, camp.Position) <= DiscoverRange)
                    camp.GodRevealed = true;
        }

        private void RevealBeacon(NightLoot beacon)
        {
            if (beacon.ShrineUsed)
                return;
            beacon.ShrineUsed = true;
            int revealed = 0;
            foreach (var camp in State.Expedition.Camps)
            {
                if (camp.Day != State.Expedition.Day || camp.GodRevealed ||
                    NightPoint.Distance(beacon.Position, camp.Position) > BeaconRadius)
                    continue;
                camp.GodRevealed = true;
                revealed++;
            }
            Feedback.Play(NightSound.Pickup);
            Feedback.Toast(revealed > 0 ? $"信标点亮 · 揭示 {revealed} 处神明阵营" : "信标点亮 · 附近阵营已全部查明");
        }

        private NightBoonReward AddBoonReward(NightBoonGod god, NightPoint location, int rank)
        {
            var run = State;
            uint seed = unchecked(run.Expedition.Seed + (uint)run.NextId++ * 2246822519u);
            var reward = new NightBoonReward(god, location, rank, seed);
            run.Drops.Add(new NightLoot(NightLootKind.Boon, location, (NightTier)rank) { BoonReward = reward });
            return reward;
        }

        private void OpenBoonReward(NightLoot item)
        {
            var options = item.BoonReward.Open(LocalBoonPlayer, State.Player.Position, State.Boons);
            if (options.Length != 0)
                OpenMenu(new NightMenu(NightMenuKind.Boon) { Source = item, BoonChoices = options }, NightMenuAction.Option, 0);
        }

        private void ClaimBoon(NightMenu menu, int choice)
        {
            var run = State;
            if (!run.Drops.Contains(menu.Source) || !ReferenceEquals(FindNearby(), menu.Source) ||
                !menu.Source.BoonReward.TryClaim(LocalBoonPlayer, run.Player.Position, choice, run.Boons))
                return;

            Feedback.Play(NightSound.Pickup);
            Feedback.Toast($"获得赐福 · {menu.BoonChoices[choice].Name}");
            run.Nearby = FindNearby();
            CloseMenu();
        }

        private void RestAtFlame(NightLoot flame)
        {
            if (flame.ShrineUsed)
                return;
            flame.ShrineUsed = true;
            State.Player.Hp = State.Stats.Hp;
            State.Player.Medicine = State.MedicineCapacity;
            State.RefillResources();
            State.LastStandUsed = false;
            Feedback.Play(NightSound.Pickup);
            Feedback.Toast("归灯所 · 已完成补给");
        }
    }
}
