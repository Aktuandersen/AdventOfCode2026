using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions;

public partial class Day05 : Problem
{
    private readonly IEnumerable<string> _buttons;

    public Day05()
    {
        _buttons = File.ReadAllText(GetInputPath()).Split(' ').Select(s => s[1..^1]);
    }

    public override int Solve1()
    {
        List<int> results = [0];

        foreach (string button in _buttons)
        {
            results.Add(Apply(0, button));
            foreach (string button2 in _buttons)
            {
                results.Add(Apply(Apply(0, button), button2));
                foreach (string button3 in _buttons)
                {
                    results.Add(Apply(Apply(Apply(0, button), button2), button3));
                }
            }
        }

        var a = results.Distinct().ToList();

        return results.Distinct().Sum();
    }

    public override int Solve2()
    {
        return 0;
    }

    private static int Next()
    {
        Regex singleDigit = Add();

        return 0;
    }

    private static int Apply(int number, string operation)
    {
        if (number.ToString().Length > 1 && operation == "bksp")
            Console.WriteLine();

        return operation switch
        {
            string _ when Add().IsMatch(operation) => int.Parse(number.ToString() + Add().Match(operation).Groups[1].Value),
            string _ when Multiply().IsMatch(operation) => number * int.Parse(Multiply().Match(operation).Groups[1].Value),
            string _ when Divide().IsMatch(operation) => number / int.Parse(Divide().Match(operation).Groups[1].Value),
            string _ when Replace().IsMatch(operation) => int.Parse(number.ToString().Replace(Replace().Match(operation).Groups[1].Value, Replace().Match(operation).Groups[2].Value)),
            "oct" => int.Parse(Convert.ToString(number, 8)),
            "bksp" => number.ToString().Length == 1 ? 0 : int.Parse(number.ToString()[..^1]),
            _ => number
        };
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
