using System;
using System.Collections.Generic;

namespace NightTrial.World3D
{
    // Uses the same terrain movement and reachable grid as expedition placement.
    internal sealed class NightTerrainRoute
    {
        private const double LinkRange = NightExpedition.RouteStride * 1.8;
        private static readonly (int X, int Y)[] Offsets =
        {
            (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)
        };

        private readonly INightArenaSpace _arena;
        private readonly IReadOnlyList<NightPoint> _nodes;
        private readonly (int Index, double Length)[][] _links;
        private readonly double[] _distances;
        private readonly int[] _from;
        private readonly SortedSet<(double Distance, int Index)> _frontier = new();
        private readonly List<NightPoint> _reversePath = new();

        internal NightTerrainRoute(INightArenaSpace arena, IReadOnlyList<NightPoint> nodes)
        {
            _arena = arena;
            _nodes = nodes;
            _distances = new double[nodes.Count];
            _from = new int[nodes.Count];
            _links = new (int Index, double Length)[nodes.Count][];
            var byCell = new Dictionary<(int X, int Y), int>(nodes.Count);
            var origin = nodes[0];
            for (int i = 0; i < nodes.Count; i++)
                byCell.Add(Cell(nodes[i] - origin), i);
            for (int i = 0; i < nodes.Count; i++)
            {
                var cell = Cell(nodes[i] - origin);
                var links = new List<(int, double)>(8);
                foreach (var offset in Offsets)
                    if (byCell.TryGetValue((cell.X + offset.X, cell.Y + offset.Y), out int next) &&
                        IsClear(nodes[i], nodes[next]))
                        links.Add((next, NightPoint.Distance(nodes[i], nodes[next])));
                _links[i] = links.ToArray();
            }
        }

        internal void StartAt(NightPoint origin)
        {
            _frontier.Clear();
            for (int i = 0; i < _nodes.Count; i++)
            {
                double distance = NightPoint.Distance(origin, _nodes[i]);
                _from[i] = -1;
                _distances[i] = double.PositiveInfinity;
                if (distance > LinkRange || !IsClear(origin, _nodes[i]))
                    continue;
                _distances[i] = distance;
                _frontier.Add((distance, i));
            }
            while (_frontier.Count > 0)
            {
                var current = _frontier.Min;
                _frontier.Remove(current);
                foreach (var (next, length) in _links[current.Index])
                {
                    double distance = current.Distance + length;
                    if (distance >= _distances[next])
                        continue;
                    _frontier.Remove((_distances[next], next));
                    _distances[next] = distance;
                    _from[next] = current.Index;
                    _frontier.Add((distance, next));
                }
            }
        }

        internal double Measure(NightPoint from, NightPoint to)
        {
            if (IsClear(from, to))
                return NightPoint.Distance(from, to);
            FindExit(to, out double distance);
            return distance;
        }

        internal double Trace(NightPoint from, NightPoint to, List<NightPoint> route)
        {
            route.Clear();
            if (IsClear(from, to))
            {
                route.Add(to);
                return NightPoint.Distance(from, to);
            }
            int exit = FindExit(to, out double distance);
            if (exit < 0)
                return distance;
            _reversePath.Clear();
            _reversePath.Add(to);
            for (int i = exit; i >= 0; i = _from[i])
                _reversePath.Add(_nodes[i]);
            var previous = from;
            distance = 0;
            int end = _reversePath.Count - 1;
            while (end >= 0)
            {
                int next = 0;
                while (next < end && !IsClear(previous, _reversePath[next]))
                    next++;
                var point = _reversePath[next];
                distance += NightPoint.Distance(previous, point);
                route.Add(point);
                previous = point;
                end = next - 1;
            }
            return distance;
        }

        internal bool IsClear(NightPoint from, NightPoint to) =>
            NightPoint.Distance(_arena.ResolveMove(from, to - from), to) <= 3;

        private int FindExit(NightPoint to, out double distance)
        {
            distance = double.PositiveInfinity;
            int exit = -1;
            for (int i = 0; i < _nodes.Count; i++)
            {
                double length = NightPoint.Distance(_nodes[i], to);
                double candidate = _distances[i] + length;
                if (length > LinkRange || candidate >= distance || !IsClear(_nodes[i], to))
                    continue;
                exit = i;
                distance = candidate;
            }
            return exit;
        }

        private static (int X, int Y) Cell(NightPoint offset) =>
            ((int)Math.Round(offset.X / NightExpedition.RouteStride), (int)Math.Round(offset.Y / NightExpedition.RouteStride));
    }
}
