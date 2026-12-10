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
    private readonly Dictionary<string, List<string>> _locationToInstructionDict;

    public Day07()
    {
        _locationToInstructionDict = GetDict(File.ReadAllLines(GetInputPath()));
        _locationToInstructions = File.ReadAllLines(GetInputPath()).ToLookup(l => l.Split(' ')[0]);
    }

    private static Dictionary<string, List<string>> GetDict(string[] input)
    {
        Dictionary<string, List<string>> res = [];
        foreach (string line in input)
        {
            if (At().IsMatch(line))
            {
                GroupCollection groups = At().Match(line).Groups;
                if (res.ContainsKey(groups[1].Value))
                {
                    res[groups[1].Value].Add(line);
                }
                else
                {
                    res.Add(groups[1].Value, [line]);
                }
            }

            else if (DistanceFrom().IsMatch(line))
            {
                GroupCollection groups = DistanceFrom().Match(line).Groups;
                if (res.ContainsKey(groups[1].Value))
                {
                    res[groups[1].Value].Add(line);
                }
                else
                {
                    res.Add(groups[1].Value, [line]);
                }
                string newLine = $"{groups[4].Value} is {(-1 * int.Parse(groups[2].Value) is int x && x < 0 ? $"{x}" : $"+{x}")},{(-1 * int.Parse(groups[3].Value) is int y && y < 0 ? $"{y}" : $"+{y}")} from {groups[1].Value}";
                if (res.ContainsKey(groups[4].Value))
                {
                    res[groups[4].Value].Add(newLine);
                }
                else
                {
                    res.Add(groups[4].Value, [newLine]);
                }
            }
            else if (Between().IsMatch(line))
            {
                GroupCollection groups = Between().Match(line).Groups;

                if (res.ContainsKey(groups[1].Value))
                {
                    res[groups[1].Value].Add(line);
                }
                else
                {
                    res.Add(groups[1].Value, [line]);
                }

                string outerLine1 = $"{groups[2].Value} is an outer point of middle {groups[1].Value} and {groups[3].Value}";
                if (res.ContainsKey(groups[2].Value))
                {
                    res[groups[2].Value].Add(outerLine1);
                }
                else
                {
                    res.Add(groups[2].Value, [outerLine1]);
                }

                string outerLine2 = $"{groups[3].Value} is an outer point of middle {groups[1].Value} and {groups[2].Value}";
                if (res.ContainsKey(groups[3].Value))
                {
                    res[groups[3].Value].Add(outerLine2);
                }
                else
                {
                    res.Add(groups[3].Value, [outerLine2]);
                }
            }
        }

        return res;
    }

    public override string Solve1()
    {
        var a = _locationToInstructions.Count(x => x.Count() > 1);
        return GetCoordinates("SHOVEL").ToString();
    }

    public override string Solve2()
    {
        return "";
    }

    private Coordinates GetCoordinates(string location)
    {
        Console.WriteLine(location);

        if (_cache.TryGetValue(location, out Coordinates cached))
            return cached;

        string instruction = _locationToInstructionDict[location].SingleOrDefault(x => At().IsMatch(x)) ?? _locationToInstructionDict[location].First();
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
