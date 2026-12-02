using System.Diagnostics;

namespace AdventOfCode2026.Solutions;

public abstract class Problem
{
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

    private static void DisplaySolution(int part, Func<int> solve)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"Solution {part}: {solve()}");
        stopwatch.Stop();
        Console.WriteLine($"Time taken: {stopwatch.ElapsedMilliseconds} ms");
    }

    public abstract int Solve1();
    public abstract int Solve2();

    protected IEnumerable<string> ReadAoCInput()
    {
        return File.ReadAllLines(Path.Combine("input", $"{GetType().Name}.txt"));
    }
}
