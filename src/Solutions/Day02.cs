using System.Collections.Immutable;
using System.Text;

namespace AdventOfCode2026.Solutions;

public class Day02 : Problem
{
    private static readonly ImmutableDictionary<char, int> _waypointToDistanceToRed = new Dictionary<char, int>()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
    }.ToImmutableDictionary();
    private static readonly char _startingWaypoint = 'r';

    private readonly string _input;

    public Day02()
    {
        _input = File.ReadAllText(GetInputPath());
    }

    public override string Solve1() => CalculatePathDistance(_input).ToString();

    public override string Solve2()
    {
        char[] maxDistanceWaypointOrder = ['r', 'v', 'b', 'g', 'y', 'o'];

        StringBuilder orderedPathBuilder = new();
        foreach (char waypoint in maxDistanceWaypointOrder)
        {
            orderedPathBuilder.Append(waypoint, _input.Count(c => c == waypoint));
        }

        return CalculatePathDistance(orderedPathBuilder.ToString()).ToString();
    }

    private static int CalculatePathDistance(string path)
    {
        char currentWaypoint = _startingWaypoint;

        return path.Aggregate(0, (distanceTravelled, nextWaypoint) =>
        {
            distanceTravelled += CalculateWaypointDistance(currentWaypoint, nextWaypoint);
            currentWaypoint = nextWaypoint;
            return distanceTravelled;
        });
    }

    private static int CalculateWaypointDistance(char from, char to)
    {
        int fromDistance = _waypointToDistanceToRed[from];
        int toDistance = _waypointToDistanceToRed[to];

        if (toDistance > fromDistance)
            return toDistance - fromDistance;

        return 6 - (fromDistance - toDistance);
    }
}
