using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions;

public partial class Day07 : Problem
{
    private readonly record struct Coordinates(int X, int Y)
    {
        public override string ToString() => $"{X},{Y}";
    };
    private readonly Dictionary<string, Coordinates> _cache = [];
    private readonly ILookup<string, string> _locationToInstructions;

    public Day07()
    {
        _locationToInstructions = Enumerable.Concat(_input, ExtractExtraInstructions(_input)).ToLookup(l => l.Split(' ')[0]);
    }

    public static IEnumerable<string> ExtractExtraInstructions(string[] instructions)
    {
        Dictionary<char, char> reverseSign = new()
        {
            { '+', '-' },
            { '-', '+' },
        };

        List<string> extractedInstructions = [];

        foreach (string instruction in instructions)
        {
            Match distanceFromMatch = DistanceFrom().Match(instruction);

            if (distanceFromMatch.Success)
            {
                GroupCollection groups = distanceFromMatch.Groups;

                string x = groups[4].Value;
                string y = groups[1].Value;

                string xCoordinate = groups[2].Value;
                string yCoordinate = groups[3].Value;

                string newInstruction = $"{x} is {reverseSign[xCoordinate[0]]}{xCoordinate[1..]},{reverseSign[yCoordinate[0]]}{yCoordinate[1..]} from {y}";

                extractedInstructions.Add(newInstruction);
            }

            Match betweenMatch = Between().Match(instruction);

            if (betweenMatch.Success)
            {
                GroupCollection groups = betweenMatch.Groups;

                string z = groups[1].Value;

                string x = groups[2].Value;
                string y = groups[3].Value;

                string newInstruction1 = $"{x} is an outer point of middle {z} and {y}";
                string newInstruction2 = $"{y} is an outer point of middle {z} and {x}";

                extractedInstructions.Add(newInstruction1);
                extractedInstructions.Add(newInstruction2);
            }
        }

        return extractedInstructions.Distinct();
    }

    public override string Solve1()
    {
        return "";//GetCoordinates("SHOVEL").ToString();
    }

    public override string Solve2()
    {
        return GetCoordinates2("X").ToString();
    }

    private Coordinates GetCoordinates2(string location)
    {
        foreach (var instruction in _locationToInstructions)
        {
            if (instruction.SingleOrDefault(i => At().IsMatch(i)) is string atInstruction)
            {
                GroupCollection groups = At().Match(atInstruction).Groups;
                Coordinates coordinates = new(int.Parse(groups[2].Value), int.Parse(groups[3].Value));
                _cache.Add(instruction.Key, coordinates);
            }
        }

        HashSet<string> unfoundLocations = [.. _locationToInstructions.Select(i => i.Key).Except(_cache.Keys)];

        while (!_cache.ContainsKey(location))
        {
            // Distance from
            foreach (string unfoundLocation in unfoundLocations)
            {
                IEnumerable<string> distanceFromInstructions = _locationToInstructions[unfoundLocation].Where(i => DistanceFrom().IsMatch(i));

                foreach (string distanceFromInstruction in distanceFromInstructions)
                {
                    GroupCollection groups = DistanceFrom().Match(distanceFromInstruction).Groups;
                    string distanceFrom = groups[4].Value;

                    if (_cache.TryGetValue(distanceFrom, out Coordinates fromCoordinates))
                    {
                        int xCoordinate = fromCoordinates.X + int.Parse(groups[2].Value);
                        int yCoordinate = fromCoordinates.Y + int.Parse(groups[3].Value);

                        Coordinates coordinates = new(xCoordinate, yCoordinate);
                        _cache.Add(unfoundLocation, coordinates);
                        unfoundLocations.Remove(unfoundLocation);
                    }
                }
            }

            // Between
            foreach (string unfoundLocation in unfoundLocations)
            {
                IEnumerable<string> betweenInstructions = _locationToInstructions[unfoundLocation].Where(i => Between().IsMatch(i));

                foreach (string betweenInstruction in betweenInstructions)
                {
                    GroupCollection groups = Between().Match(betweenInstruction).Groups;

                    if (_cache.TryGetValue(groups[2].Value, out Coordinates from) && _cache.TryGetValue(groups[3].Value, out Coordinates to))
                    {
                        int xCoordinate = (from.X + to.X) / 2;
                        int yCoordinate = (from.Y + to.Y) / 2;

                        Coordinates coordinates = new(xCoordinate, yCoordinate);
                        _cache.Add(unfoundLocation, coordinates);
                        unfoundLocations.Remove(unfoundLocation);
                    }
                }
            }

            //Outer point
            foreach (string unfoundLocation in unfoundLocations)
            {
                IEnumerable<string> outerPointInstructions = _locationToInstructions[unfoundLocation].Where(i => OuterPoint().IsMatch(i));

                foreach (string outerPointInstruction in outerPointInstructions)
                {
                    GroupCollection groups = OuterPoint().Match(outerPointInstruction).Groups;

                    if (_cache.TryGetValue(groups[2].Value, out Coordinates middle) && _cache.TryGetValue(groups[3].Value, out Coordinates otherOuter))
                    {
                        int xCoordinate = middle.X * 2 - otherOuter.X;
                        int yCoordinate = middle.Y * 2 - otherOuter.Y;

                        Coordinates coordinates = new(xCoordinate, yCoordinate);
                        _cache.TryAdd(unfoundLocation, coordinates);
                        unfoundLocations.Remove(unfoundLocation);
                    }
                }
            }

            Console.WriteLine(_cache.Count);
        }

        return _cache[location];
    }

    private Coordinates GetCoordinates(string location)
    {
        Console.WriteLine(location);

        if (_cache.TryGetValue(location, out Coordinates cached))
            return cached;

        string instruction = _locationToInstructions[location].First();
        Coordinates? coordinates = null;
        if (At().IsMatch(instruction))
        {
            GroupCollection groups = At().Match(instruction).Groups;
            coordinates = new(int.Parse(groups[2].Value), int.Parse(groups[3].Value));
        }
        else if (DistanceFrom().IsMatch(instruction))
        {
            GroupCollection groups = DistanceFrom().Match(instruction).Groups;
            Coordinates from = GetCoordinates(groups[4].Value);
            int xCoordinate = from.X + int.Parse(groups[2].Value);
            int yCoordinate = from.Y + int.Parse(groups[3].Value);
            coordinates = new(xCoordinate, yCoordinate);
        }
        else if (Between().IsMatch(instruction))
        {
            GroupCollection groups = Between().Match(instruction).Groups;
            Coordinates from = GetCoordinates(groups[2].Value);
            Coordinates to = GetCoordinates(groups[3].Value);
            int xCoordinate = (from.X + to.X) / 2;
            int yCoordinate = (from.Y + to.Y) / 2;
            coordinates = new(xCoordinate, yCoordinate);
        }
        else if (OuterPoint().IsMatch(instruction))
        {
            GroupCollection groups = OuterPoint().Match(instruction).Groups;
            Coordinates middle = GetCoordinates(groups[2].Value);
            Coordinates otherOuter = GetCoordinates(groups[3].Value);
            int xCoordinate = middle.X * 2 - otherOuter.X;
            int yCoordinate = middle.Y * 2 - otherOuter.Y;
            coordinates = new(xCoordinate, yCoordinate);
        }

        if (coordinates is not null)
        {
            _cache.Add(location, coordinates.Value);
            return coordinates.Value;
        }

        throw new UnreachableException();
    }

    [GeneratedRegex("^(\\D+) is at (\\d+),(\\d+)$")]
    private static partial Regex At();

    [GeneratedRegex("^(\\D+) is ([+-]\\d+),([+-]\\d+) from (\\D+)$")]
    private static partial Regex DistanceFrom();

    [GeneratedRegex("^(\\D+) is between (\\D+) and (\\D+)$")]
    private static partial Regex Between();

    [GeneratedRegex("^(\\D+) is an outer point of middle (\\D+) and (\\D+)$")]
    private static partial Regex OuterPoint();
}
