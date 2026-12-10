using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions;

public partial class Day05 : Problem
{
    private static readonly int _maxDisplayLength = 4;
    private static readonly string _startingDisplay = "0";
    private readonly IEnumerable<Func<string, string>> _buttonOperations;

    public Day05()
    {
        _buttonOperations = File.ReadAllText(GetInputPath())
            .Split(' ')
            .Select(s => s[1..^1])
            .Select(InputToButtonOperation);
    }

    public override string Solve1() => GetSumOfUniquePossibleDisplays(maxDepth: 3).ToString();

    public override string Solve2() => GetSumOfUniquePossibleDisplays(int.MaxValue).ToString();


    private int GetSumOfUniquePossibleDisplays(int maxDepth)
    {
        HashSet<string> uniqueDisplays = [_startingDisplay];
        HashSet<string> displaysToCheck = [_startingDisplay];
        int depth = 0;

        while (displaysToCheck.Count > 0 && depth < maxDepth)
        {
            IEnumerable<string> nexLevelDisplays = [.. ApplyEachButtonOnceToEveryDisplay(displaysToCheck)];
            displaysToCheck = [.. nexLevelDisplays.Except(uniqueDisplays)];
            uniqueDisplays.UnionWith(nexLevelDisplays);
            depth++;
        }

        return uniqueDisplays.Sum(int.Parse);
    }

    private IEnumerable<string> ApplyEachButtonOnceToEveryDisplay(IEnumerable<string> displays)
    {
        foreach (string display in displays)
        {
            foreach (Func<string, string> buttonOperation in _buttonOperations)
            {
                yield return ApplyButtonOperation(display, buttonOperation);
            }
        }
    }

    private static string ApplyButtonOperation(string display, Func<string, string> buttonOperation)
    {
        string result = buttonOperation(display);
        return result.Length <= _maxDisplayLength ? result : display;
    }

    private static Func<string, string> InputToButtonOperation(string input)
    {
        if (Append().IsMatch(input))
        {
            string toAppend = Append().Match(input).Groups[1].Value;
            return (display) => display == _startingDisplay ? toAppend : display + toAppend;
        }

        if (Multiply().IsMatch(input))
        {
            int factor = int.Parse(Multiply().Match(input).Groups[1].Value);
            return (display) => (int.Parse(display) * factor).ToString();
        }

        if (Divide().IsMatch(input))
        {
            int denominator = int.Parse(Divide().Match(input).Groups[1].Value);
            return (display) => (int.Parse(display) / denominator).ToString();
        }

        if (Replace().IsMatch(input))
        {
            GroupCollection groups = Replace().Match(input).Groups;
            return (display) => display.Replace(groups[1].Value, groups[2].Value);
        }

        if (input == "oct")
            return (display) => Convert.ToString(int.Parse(display), 8);

        if (input == "bksp")
            return (display) => display.Length == 1 ? "0" : display[..^1];

        throw new UnreachableException();
    }

    [GeneratedRegex("^(\\d+)$")]
    private static partial Regex Append();

    [GeneratedRegex("^\\*(\\d+)$")]
    private static partial Regex Multiply();

    [GeneratedRegex("^/(\\d+)$")]
    private static partial Regex Divide();

    [GeneratedRegex("^(\\d{1})->(\\d{1})$")]
    private static partial Regex Replace();
}