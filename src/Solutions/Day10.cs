using AdventOfCode2026.Utils;
using System.Collections;
using System.Collections.Immutable;

namespace AdventOfCode2026.Solutions;

public class Day10 : Problem
{
    private readonly List<Grid> _grids = [];
    public Day10()
    {
        List<int> splitIndices = [.. Enumerable.Range(0, _input.Length).Where(i => _input[i] == "")];

        for (int i = 0; i <= splitIndices.Count; i++)
        {
            string[] lines = i == 0 ? _input[..splitIndices[i]] :
                i == splitIndices.Count ? _input[(splitIndices[i - 1] + 1)..] :
                _input[(splitIndices[i - 1] + 1)..splitIndices[i]];

            _grids.Add(new Grid(lines));
        }
    }

    public override string Solve1() =>
        _grids.Select(g => (long)g.GetMinimumInstructionCountByRobot()).Product().ToString();

    public override string Solve2() =>
        _grids.Select(g => (long)g.GetMinimumInstructionCountByBroadcast()).Product().ToString();
}

public class Grid
{
    public readonly record struct Location(int Row, int Column);

    private static readonly char _robot = '@';
    private static readonly char _path = '.';
    private static readonly char _crystal = '#';
    private static readonly char _shelter = 'S';

    private readonly Dictionary<Location, Dictionary<Location, int>> _shelterToLocationMinimumInstructionCount;

    private readonly Dictionary<Location, char> _grid = [];

    public Grid(string[] input)
    {
        for (int row = 0; row < input.Length; row++)
        {
            for (int col = 0; col < input[0].Length; col++)
            {
                Location location = new(row, col);

                _grid.Add(location, input[row][col]);
            }
        }

        _shelterToLocationMinimumInstructionCount = _grid
            .Where(x => x.Value == _shelter)
            .Select(x => x.Key)
            .ToDictionary(x => x, x => BFS(x));
    }

    private Dictionary<Location, int> BFS(Location location)
    {
        Dictionary<Location, int> distances = new()
        {
            { location, 0 },
        };
        Queue<Location> queue = new();

        queue.Enqueue(location);

        while (queue.Count > 0)
        {
            Location current = queue.Dequeue();

            foreach (Location neighbour in GetNeighbours(current))
            {
                int distance = distances[current] + 1;

                if (distances.TryGetValue(neighbour, out int existing))
                    continue;

                distances[neighbour] = distance;

                queue.Enqueue(neighbour);
            }
        }

        return distances;
    }

    public int GetMinimumInstructionCountByRobot()
    {
        IEnumerable<Location> robotLocations = _grid.Where(x => x.Value == _robot)
            .Select(x => x.Key)
            .OrderBy(x => x.Column);

        IEnumerable<Location> shelterLocations = _grid.Where(x => x.Value == _shelter)
            .Select(x => x.Key)
            .OrderBy(x => x.Column);

        return robotLocations.Zip(shelterLocations, (robot, shelter) => _shelterToLocationMinimumInstructionCount[shelter][robot]).Sum();
    }

    public int GetMinimumInstructionCountByBroadcast()
    {
        IEnumerable<Location> robotLocations = _grid.Where(x => x.Value == _robot)
            .Select(x => x.Key)
            .OrderBy(x => x.Column);

        IEnumerable<Location> shelterLocations = _grid.Where(x => x.Value == _shelter)
            .Select(x => x.Key)
            .OrderBy(x => x.Column);

        return AStar(new State(robotLocations), new State(shelterLocations));
    }

    private int AStar(State start, State target)
    {
        PriorityQueue<State, int> openSet = new();
        Dictionary<State, int> distances = new()
        {
            { start, 0 }
        };

        openSet.Enqueue(start, MaxDistance(start, target));

        while (openSet.Count > 0)
        {
            State current = openSet.Dequeue();

            if (current.Equals(target))
                return distances[current];

            foreach (State neighbour in GetNeighbourStates(current))
            {
                var newDistance = distances[current] + 1;

                if (distances.TryGetValue(neighbour, out int existing) && newDistance >= existing)
                    continue;

                distances[neighbour] = newDistance;

                var priority = newDistance + MaxDistance(neighbour, target);

                openSet.Enqueue(neighbour, priority);
            }
        }

        return int.MaxValue;
    }

    public int MaxDistance(State robots, State shelters) =>
        robots.Zip(shelters, (robot, shelter) => _shelterToLocationMinimumInstructionCount[shelter][robot]).Max();

    public IEnumerable<State> GetNeighbourStates(State robots)
    {
        IEnumerable<(int RowShift, int ColumnShift)> shifts = [
            (1, 0),
            (0, 1),
            (-1, 0),
            (0, -1)
        ];

        foreach ((int RowShift, int ColumnShift) in shifts)
        {
            List<Location> neighborLocations = [];
            foreach (Location robot in robots)
            {
                int row = robot.Row + RowShift;
                int col = robot.Column + ColumnShift;

                Location neighbour = new(row, col);

                if (_grid.TryGetValue(neighbour, out char tile) && tile != _crystal)
                {
                    neighborLocations.Add(neighbour);
                }
                else
                {
                    neighborLocations.Add(robot);
                }
            }

            yield return new State(neighborLocations);
        }
    }

    public IEnumerable<Location> GetNeighbours(Location location)
    {
        IEnumerable<(int RowShift, int ColumnShift)> shifts = [
            (1, 0),
            (0, 1),
            (-1, 0),
            (0, -1)
        ];

        foreach ((int RowShift, int ColumnShift) in shifts)
        {
            int row = location.Row + RowShift;
            int col = location.Column + ColumnShift;

            Location neighbour = new(row, col);

            if (_grid.TryGetValue(neighbour, out char tile) && tile != _crystal)
                yield return neighbour;
        }
    }

    public readonly struct State : IEquatable<State>, IEnumerable<Location>
    {
        private readonly ImmutableList<Location> _robots;
        public State(IEnumerable<Location> robots)
        {
            _robots = [.. robots];
        }

        public bool Equals(State other) => (_robots ?? []).SequenceEqual(other._robots ?? []);

        public override bool Equals(object? obj) => obj is State other && Equals(other);

        public override int GetHashCode() => (_robots ?? []).Aggregate(0, (hash, location) => hash ^ location.GetHashCode());

        public IEnumerator<Location> GetEnumerator() => _robots.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public static bool operator ==(State left, State right) => left.Equals(right);

        public static bool operator !=(State left, State right) => !left.Equals(right);
    }
}