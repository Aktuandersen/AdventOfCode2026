using System.Diagnostics;

namespace AdventOfCode2026.Solutions;

public abstract class Problem
{
    private protected string[] _input;

    public Problem()
    {
        string inputPath = Path.Combine("input", $"{GetType().Name}.txt");
        _input = File.ReadAllLines(inputPath);
    }

    public void DisplaySolutions()
    {
        Console.WriteLine(GetType().Name);
        Console.WriteLine(new string('-', 25));

        DisplaySolution(1, Solve1);

        Console.WriteLine(Environment.NewLine);

        DisplaySolution(2, Solve2);

        Console.WriteLine(new string('-', 25));
        Console.WriteLine(Environment.NewLine);
    }

    private static void DisplaySolution(int part, Func<string> solve)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"Solution {part}: {solve()}");
        stopwatch.Stop();
        Console.WriteLine($"Time taken: {stopwatch.ElapsedMilliseconds} ms");
    }

    public abstract string Solve1();
    public abstract string Solve2();
}
