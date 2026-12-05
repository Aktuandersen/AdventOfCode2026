using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions;

public partial class Day05 : Problem
{
    private readonly IEnumerable<string> _buttons;

    private readonly IEnumerable<Func<string, string>> _buttonOperations;

    public Day05()
    {
        _buttons = File.ReadAllText(GetInputPath()).Split(' ').Select(s => s[1..^1]);
    }

    public override int Solve1() => GetSumOfUniquePossibleDisplays(maxDepth: 3);

    public override int Solve2() => GetSumOfUniquePossibleDisplays(int.MaxValue);


    private int GetSumOfUniquePossibleDisplays(int maxDepth)
    {
        HashSet<string> results = ["0"];
        HashSet<string> displaysToCheck = ["0"];
        int depth = 0;

        while (displaysToCheck.Count > 0 && depth < maxDepth)
        {
            IEnumerable<string> nexLevelDisplays = [.. ApplyEachButtonOnceToEveryDisplay(displaysToCheck)];
            displaysToCheck = [.. nexLevelDisplays.Except(results)];
            results.UnionWith(nexLevelDisplays);
            depth++;
        }

        return results.Sum(int.Parse);
    }

    private IEnumerable<string> ApplyEachButtonOnceToEveryDisplay(IEnumerable<string> displays)
    {
        foreach (string display in displays)
        {
            foreach (string button in _buttons)
            {
                yield return Apply(display, button);
            }
        }
    }

    private static string Apply(string display, string operation)
    {
        string result = operation switch
        {
            string _ when Add().IsMatch(operation) => display + Add().Match(operation).Groups[1].Value,
            string _ when Multiply().IsMatch(operation) => (int.Parse(display) * int.Parse(Multiply().Match(operation).Groups[1].Value)).ToString(),
            string _ when Divide().IsMatch(operation) => (int.Parse(display) / int.Parse(Divide().Match(operation).Groups[1].Value)).ToString(),
            string _ when Replace().IsMatch(operation) => (int.Parse(display.Replace(Replace().Match(operation).Groups[1].Value, Replace().Match(operation).Groups[2].Value))).ToString(),
            "oct" => Convert.ToString(int.Parse(display), 8),
            "bksp" => display.Length == 1 ? "0" : display.ToString()[..^1],
            _ => display
        };

        return result.Length <= 4 ? result : display;
    }

    [GeneratedRegex("^(\\d+)$")]
    private static partial Regex Add();

    [GeneratedRegex("^\\*(\\d+)$")]
    private static partial Regex Multiply();

    [GeneratedRegex("^/(\\d+)$")]
    private static partial Regex Divide();

    [GeneratedRegex("^(\\d{1})->(\\d{1})$")]
    private static partial Regex Replace();
}

file class Append : Button
{
    private readonly char _digit;
    public Append(char digit)
    {
        _digit = digit;
    }

    private protected override string ApplyImpl(string display) => display + _digit;
}

file class Multiply : Button
{
    private readonly int _factor;
    public Multiply(int factor)
    {
        _factor = factor;
    }

    private protected override string ApplyImpl(string display) => (int.Parse(display) * _factor).ToString();
}

file abstract class Button
{
    private static readonly int _maxDisplayLength = 4;

    public string Apply(string display)
    {
        string resultingDisplay = ApplyImpl(display);
        return resultingDisplay.Length <= _maxDisplayLength ? resultingDisplay : display;
    }

    private protected abstract string ApplyImpl(string display);
};
