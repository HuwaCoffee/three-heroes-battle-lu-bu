using System;
using System.Collections.Generic;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    public enum NightExpeditionStage { Daylight, Closing, Respite, FinalClosing, NightBoss, FinalGate, FinalBoss }

    public sealed class NightCamp
    {
        public int Day { get; }
        public NightPoint Position { get; }
        public bool IsVillage { get; }
        public bool IsGaol { get; }
        public bool IsSealed { get; internal set; }
        public bool IsElite { get; }
        public string Name { get; }
        public bool Cleared { get; internal set; }
        public NightBoonGod God { get; internal set; }
        public bool GodRevealed { get; internal set; }
        internal NightBoonReward BoonReward;
        public IReadOnlyList<NightEnemy> Enemies { get; }
        internal int Rank { get; }
        internal readonly List<NightEnemy> Members = new();
        internal bool Engaged;
        internal bool Attacked;

        internal NightCamp(int day, NightPoint position, int rank, bool gaol = false)
        {
            Day = day;
            Position = position;
            Rank = Math.Min(rank, 5);
            IsGaol = IsSealed = gaol;
            IsVillage = !gaol && rank % 3 == 0;
            IsElite = gaol || rank is 4 or 8;
            Name = gaol ? "缚灯牢" : rank switch
            {
                4 => day == 1 ? "断旗岗" : "铁卫营",
                8 => day == 1 ? "望火哨" : "暮潮哨",
                _ => IsVillage ? "废村" : "荒野群落"
            };
            Enemies = Members.AsReadOnly();
        }

        internal bool PresentOn(int day) => IsGaol || Day == day;
    }

    public sealed class NightExpedition
    {
        public const int MaxLevel = 15;
        internal const int CampsPerDay = 9;
        internal const int RouteStride = 140;
        private readonly NightTrialSettings _settings;
        private readonly NightPoint[] _nightCenters;
        private readonly NightPoint[] _dayStarts;
        private readonly NightPoint?[] _supplySites = new NightPoint?[2];

        internal uint Seed { get; }
        public IReadOnlyList<NightCamp> Camps { get; }
        internal NightCamp Gaol { get; }
        public IReadOnlyList<NightPoint> Shrines { get; }
        internal IReadOnlyList<NightLoot> Landmarks { get; }
        internal IReadOnlyList<NightPoint> RouteNodes { get; }
        public NightPoint Gate { get; }
        public NightPoint ShelterCenter { get; }
        internal const double ShelterRadius = 218;
        internal const int ShelterStonePrice = 210;
        public NightPoint? SupplySite => _supplySites[Day - 1];
        public NightPoint NightCenter => _nightCenters[Day - 1];
        public NightPoint Center => Stage switch
        {
            NightExpeditionStage.Daylight => DayOrigin,
            NightExpeditionStage.Closing => Lerp(DayOrigin, MiddleCenter, Progress),
            NightExpeditionStage.Respite => MiddleCenter,
            NightExpeditionStage.FinalClosing => Lerp(MiddleCenter, NightCenter, Progress),
            _ => NightCenter
        };
        public double Radius => Stage switch
        {
            NightExpeditionStage.Daylight => StartRadius,
            NightExpeditionStage.Closing => StartRadius + (MiddleRadius - StartRadius) * Progress,
            NightExpeditionStage.Respite => MiddleRadius,
            NightExpeditionStage.FinalClosing => MiddleRadius + (InnerRadius - MiddleRadius) * Progress,
            _ => InnerRadius
        };
        public NightPoint TargetCenter => Stage is NightExpeditionStage.Daylight or NightExpeditionStage.Closing
            ? MiddleCenter : NightCenter;
        public double TargetRadius => Stage is NightExpeditionStage.Daylight or NightExpeditionStage.Closing
            ? MiddleRadius : InnerRadius;
        public int Day { get; internal set; } = 1;
        public NightExpeditionStage Stage { get; internal set; }
        public int SecondsLeft => Math.Max(0, (PhaseFrames - Frames + StepsPerSecond - 1) / StepsPerSecond);
        public int DaySecondsElapsed => DayFrames / StepsPerSecond;
        public NightTarget Target { get; }
        public bool UsesBoons { get; }

        internal double StartRadius => _settings.ExpeditionOuterRadius;
        private double MiddleRadius => .53 * StartRadius + .47 * InnerRadius;
        private double InnerRadius => _settings.ExpeditionInnerRadius;
        private NightPoint DayOrigin => _dayStarts[Day - 1];
        private NightPoint MiddleCenter => Lerp(DayOrigin, NightCenter, .46);
        private double Progress => PhaseFrames == 0 ? 1 : Math.Clamp((double)Frames / PhaseFrames, 0, 1);
        internal int PhaseFrames => Stage switch
        {
            NightExpeditionStage.Daylight => _settings.ExpeditionDaylightFrames,
            NightExpeditionStage.Closing => _settings.ExpeditionClosingFrames,
            NightExpeditionStage.Respite => _settings.ExpeditionRespiteFrames,
            NightExpeditionStage.FinalClosing => _settings.ExpeditionFinalClosingFrames,
            _ => 0
        };
        internal bool Exploring => Stage is NightExpeditionStage.Daylight or NightExpeditionStage.Closing
            or NightExpeditionStage.Respite or NightExpeditionStage.FinalClosing;
        internal bool ShowsNextCircle =>
            (Stage is NightExpeditionStage.Closing or NightExpeditionStage.FinalClosing) && Progress >= .25;
        internal bool StormActive => Stage is NightExpeditionStage.Closing or NightExpeditionStage.Respite
            or NightExpeditionStage.FinalClosing or NightExpeditionStage.NightBoss;
        internal NightPoint Origin => _dayStarts[0];
        internal NightPoint Checkpoint;
        internal int Frames;
        internal int DayFrames;
        internal int Exposure;

        internal NightExpedition(uint seed, INightArenaSpace arena, NightTrialSettings settings, NightTarget target,
            bool usesBoons = false)
        {
            _settings = settings;
            Seed = seed;
            Target = target;
            UsesBoons = usesBoons;
            var random = new NightRandom(seed ^ 0x9e3779b9u ^ (uint)target * 0x85ebca6bu);
            var origin = arena.PlayerSpawn;
            var reachable = FindReachable(origin, arena);
            RouteNodes = reachable.AsReadOnly();
            double maxShift = Math.Min(1500, (StartRadius - InnerRadius) * .75);
            var clearings = reachable.FindAll(point => IsClearing(arena, point));
            if (clearings.Count == 0)
                clearings = reachable;
            var firstNight = PickPoint(clearings, random, origin, Math.Min(700, maxShift), maxShift);
            var secondNight = PickPoint(clearings, random, firstNight, Math.Min(700, maxShift), maxShift);
            _dayStarts = new[] { origin, firstNight };
            _nightCenters = new[] { firstNight, secondNight };
            Checkpoint = origin;

            var camps = new List<NightCamp>(2 * CampsPerDay);
            for (int day = 1; day <= 2; day++)
            {
                var start = _dayStarts[day - 1];
                var end = _nightCenters[day - 1];
                for (int rank = 0; rank < CampsPerDay; rank++)
                {
                    var anchor = rank <= 3 ? start : Lerp(start, end, .50 + (rank - 4) * .10);
                    double min = rank == 0 ? 250 : rank <= 3 ? 480 : 590;
                    double max = rank == 0 ? 470 : rank <= 3 ? 1150 : 1780;
                    var candidates = reachable.FindAll(point => NightPoint.Distance(point, start) < StartRadius * .92 &&
                        NightPoint.Distance(point, end) >= 225 &&
                        ClearOfCamps(camps, point, 330) && NightPoint.Distance(point, start) >= 210);
                    if (candidates.Count == 0)
                        break;
                    camps.Add(new NightCamp(day, PickPoint(candidates, random, anchor, min, max), rank));
                }
            }
            if (usesBoons)
            {
                Camps = camps.AsReadOnly();
                Shrines = Array.Empty<NightPoint>();
                ShelterCenter = PickPoint(clearings, random, secondNight, 440, 700);
                Gate = arena.ResolveMove(ShelterCenter, new NightPoint(0, -160));
                Landmarks = MakeBoonLandmarks(camps, reachable, random).AsReadOnly();
                return;
            }

            var prisonSites = clearings.FindAll(point => ClearOfCamps(camps, point, 385) &&
                NightPoint.Distance(point, origin) > 830 && NightPoint.Distance(point, firstNight) > 360 &&
                NightPoint.Distance(point, secondNight) > 455 && NightPoint.Distance(point, origin) < StartRadius * .75);
            Gaol = prisonSites.Count == 0 ? null : new NightCamp(1, PickPoint(prisonSites,
                new NightRandom(seed ^ 0x7ad5cf7bu), Lerp(origin, firstNight, .55), 900, 1730), 5, gaol: true);
            if (Gaol != null)
                camps.Add(Gaol);
            Camps = camps.AsReadOnly();

            var shrines = new List<NightPoint> { origin };
            foreach (int dayIndex in new[] { 0, 1 })
            {
                var candidates = reachable.FindAll(point => ClearOfCamps(camps, point, 225)
                    && FarFromShrines(shrines, point) && NightPoint.Distance(point, _dayStarts[dayIndex]) < StartRadius * .88);
                AddShrineNear(Lerp(_dayStarts[dayIndex], _nightCenters[dayIndex], .46), candidates);
                AddShrineNear(_nightCenters[dayIndex], candidates);
            }
            Shrines = shrines.AsReadOnly();
            ShelterCenter = PickPoint(clearings, random, secondNight, 440, 700);
            var entrance = new NightPoint(0, -160);
            Gate = arena.ResolveMove(ShelterCenter, entrance);

            for (int day = 0; day < _dayStarts.Length; day++)
            {
                var start = _dayStarts[day];
                var anchor = Lerp(start, _nightCenters[day], .45);
                var candidates = reachable.FindAll(point => NightPoint.Distance(point, start) < StartRadius * .68 &&
                    NightPoint.Distance(point, start) > 710 &&
                    ClearOfCamps(camps, point, 245) && FarFromShrines(shrines, point) &&
                    (_supplySites[0] is not { } first || NightPoint.Distance(first, point) >= 420));
                if (candidates.Count > 0)
                    _supplySites[day] = PickPoint(candidates, random, anchor, 450, 1100);
            }

            var landmarks = new List<NightLoot>();
            for (int day = 0; day < _dayStarts.Length; day++)
            {
                var start = _dayStarts[day];
                var approach = Lerp(start, _nightCenters[day], .52);
                AddLandmark(NightLootKind.TreasureChest, start, start, 520, 990, NightTier.Gray,
                    containsKey: day == 0 && Gaol != null);
                AddLandmark(NightLootKind.TreasureChest, start, approach, 850, 1380, NightTier.Blue);
                AddLandmark(NightLootKind.StoneChest, start, approach, 670, 1130);
                AddLandmark(NightLootKind.Anvil, start, approach, 285, 770);
            }
            Landmarks = landmarks.AsReadOnly();

            void AddLandmark(NightLootKind kind, NightPoint start, NightPoint anchor, double min, double max,
                NightTier tier = NightTier.Gray, bool containsKey = false)
            {
                var candidates = reachable.FindAll(point =>
                {
                    double distance = NightPoint.Distance(point, start);
                    return distance > 385 && distance < StartRadius * .72 && ClearOfCamps(camps, point, 275) &&
                        FarFromShrines(shrines, point) && NightPoint.Distance(point, Gate) > 255 &&
                        Array.TrueForAll(_supplySites, supply => !supply.HasValue || NightPoint.Distance(supply.Value, point) > 260) &&
                        landmarks.TrueForAll(site => NightPoint.Distance(site.Position, point) > 310);
                });
                if (candidates.Count > 0)
                    landmarks.Add(new NightLoot(kind, PickPoint(candidates, random, anchor, min, max), tier)
                    {
                        ContainsGaolKey = containsKey
                    });
            }

            void AddShrineNear(NightPoint center, List<NightPoint> candidates)
            {
                var separated = candidates.FindAll(point => FarFromShrines(shrines, point));
                if (separated.Count > 0)
                    shrines.Add(PickPoint(separated, random, center, 60, 310));
            }
        }

        private List<NightLoot> MakeBoonLandmarks(List<NightCamp> camps, List<NightPoint> reachable, NightRandom random)
        {
            var landmarks = new List<NightLoot>();
            for (int day = 1; day <= 2; day++)
            {
                var start = _dayStarts[day - 1];
                var end = _nightCenters[day - 1];
                int godOffset = (int)(random.Next() * NightBoonCatalog.GodCount);
                int index = 0;
                foreach (var camp in camps)
                {
                    if (camp.Day != day)
                        continue;
                    camp.God = (NightBoonGod)((godOffset + index) % NightBoonCatalog.GodCount);
                    camp.GodRevealed = index is 0 or 2 or 4 or 7;
                    index++;
                }

                for (int i = 0; i < 3; i++)
                {
                    var anchor = Lerp(start, end, .18 + i * .32) + new NightPoint(i % 2 == 0 ? 510 : -510, 0);
                    var candidates = reachable.FindAll(point => NightPoint.Distance(point, start) < StartRadius * .85 &&
                        NightPoint.Distance(point, start) > 200 && ClearOfCamps(camps, point, 220) &&
                        landmarks.TrueForAll(site => site.BeaconDay != day || NightPoint.Distance(site.Position, point) > 565));
                    if (candidates.Count > 0)
                        landmarks.Add(new NightLoot(NightLootKind.Beacon, PickPoint(candidates, random, anchor, 0, 1000))
                        {
                            BeaconDay = day
                        });
                }
            }
            return landmarks;
        }

        public int ExperienceToNextLevel(int level) => _settings.ExpeditionLevelCost(level);

        internal bool IsOutside(NightPoint point) => StormActive && NightPoint.Distance(point, Center) > Radius;

        internal NightPoint LimitToShelter(NightPoint point)
        {
            var offset = point - ShelterCenter;
            return offset.Length <= ShelterRadius ? point : ShelterCenter + offset * (ShelterRadius / offset.Length);
        }

        private static bool FarFromShrines(List<NightPoint> shrines, NightPoint point)
        {
            foreach (var shrine in shrines)
                if (NightPoint.Distance(shrine, point) < 450)
                    return false;
            return true;
        }

        private static bool ClearOfCamps(List<NightCamp> camps, NightPoint point, double distance)
        {
            foreach (var camp in camps)
                if (NightPoint.Distance(camp.Position, point) < distance)
                    return false;
            return true;
        }

        private static bool IsClearing(INightArenaSpace arena, NightPoint point)
        {
            double height = arena.GroundHeight(point);
            for (int i = 0; i < 6; i++)
            {
                var offset = NightPoint.Unit(i * Math.PI / 3) * 185;
                var at = point + offset;
                if (NightPoint.Distance(arena.ResolveMove(point, offset), at) > 3 ||
                    Math.Abs(arena.GroundHeight(at) - height) > 54)
                    return false;
            }
            return true;
        }

        private static NightPoint Lerp(NightPoint from, NightPoint to, double progress) => from + (to - from) * progress;

        private static NightPoint PickPoint(List<NightPoint> points, NightRandom random,
            NightPoint center, double min, double max)
        {
            var matching = points.FindAll(point =>
            {
                double distance = NightPoint.Distance(center, point);
                return distance >= min && distance <= max;
            });
            if (matching.Count != 0)
                return matching[(int)(random.Next() * matching.Count)];

            var closest = center;
            double gap = double.PositiveInfinity;
            foreach (var point in points)
            {
                double difference = Math.Abs(NightPoint.Distance(center, point) - (min + max) * .5);
                if (difference < gap)
                {
                    closest = point;
                    gap = difference;
                }
            }
            return closest;
        }

        private static List<NightPoint> FindReachable(NightPoint origin, INightArenaSpace arena)
        {
            const int extent = 26;
            var reachable = new List<NightPoint>();
            var visited = new HashSet<(int X, int Y)> { (0, 0) };
            var queue = new Queue<(int X, int Y)>();
            queue.Enqueue((0, 0));
            (int X, int Y)[] edges = { (1, 0), (-1, 0), (0, 1), (0, -1) };
            while (queue.Count != 0)
            {
                var cell = queue.Dequeue();
                var from = origin + new NightPoint(cell.X * RouteStride, cell.Y * RouteStride);
                reachable.Add(from);
                foreach (var edge in edges)
                {
                    var next = (X: cell.X + edge.X, Y: cell.Y + edge.Y);
                    if (Math.Abs(next.X) > extent || Math.Abs(next.Y) > extent || visited.Contains(next))
                        continue;
                    var delta = new NightPoint(edge.X * RouteStride, edge.Y * RouteStride);
                    if (NightPoint.Distance(arena.ResolveMove(from, delta), from + delta) > 3)
                        continue;
                    visited.Add(next);
                    queue.Enqueue(next);
                }
            }
            return reachable;
        }
    }
}
