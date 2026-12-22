using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions;

public partial class Day11 : Problem
{
    public override string Solve1() => RunProgram(2026).ToString();

    public override string Solve2()
    {
        long start = 2026;
        long start2 = 2026;
        HashSet<long> nums = [2026];
        int count = 0;
        int length = _input.Length;
        foreach (string line in _input.Reverse())
        {
            Console.WriteLine(line);
            start = Running(start, line);
            start2 = RunningNoIfOnlyAdd(start2, line);
            Console.WriteLine(start);
            //Console.WriteLine(start2);
            nums = GetAccumulatorsProcessedToTargets(line, nums);
            Console.WriteLine(nums.Count);
            Console.WriteLine(string.Join(",", nums.Order()));
            count++;
            //Console.WriteLine($"{count} / {length}");
            Console.WriteLine();
            //if (count > 15)
            //    break;
        }
        return nums.Count.ToString();
    }

    private static long Running(long start, string line)
    {
        Match ifConditinoMatch = IfCondition().Match(line);
        GroupCollection groups = ifConditinoMatch.Groups;
        bool isSmallerThan = ifConditinoMatch.Success && groups["SmallerOrGreater"].Value == "<";
        long y = ifConditinoMatch.Success ? long.Parse(groups["Y"].Value) : 0;

        Match subtractMatch = Subtract().Match(line);
        Match addMatch = Add().Match(line);

        bool ifConditionSatisfied = true;

        if (ifConditinoMatch.Success)
        {
            ifConditionSatisfied = isSmallerThan ? start < y : start > y;
        }

        if (ifConditionSatisfied)
        {
            if (subtractMatch.Success)
            {
                return long.Parse(subtractMatch.Groups["X"].Value) - start;
            }

            if (addMatch.Success)
            {
                return start - long.Parse(addMatch.Groups["X"].Value);
            }
        }


        return start;
    }

    private static long RunningNoIfOnlyAdd(long start, string line)
    {
        Match subtractMatch = Subtract().Match(line);
        Match addMatch = Add().Match(line);

        if (subtractMatch.Success)
        {
            return long.Parse(subtractMatch.Groups["X"].Value) - start;
        }

        if (addMatch.Success)
        {
            return start - long.Parse(addMatch.Groups["X"].Value);
        }

        return start;
    }

    private static HashSet<long> GetAccumulatorsProcessedToTargets(string line, HashSet<long> targets)
    {
        HashSet<long> result = [];

        Match ifConditinoMatch = IfCondition().Match(line);

        //if (!ifConditinoMatch.Success)
        //    return targets;

        GroupCollection groups = ifConditinoMatch.Groups;
        bool isSmallerThan = ifConditinoMatch.Success && groups["SmallerOrGreater"].Value == "<";
        long y = ifConditinoMatch.Success ? long.Parse(groups["Y"].Value) : 0;

        Match subtractMatch = Subtract().Match(line);
        Match addMatch = Add().Match(line);

        foreach (long target in targets)
        {
            bool ifConditionSatisfied = true;

            if (ifConditinoMatch.Success)
            {
                ifConditionSatisfied = isSmallerThan ? target < y : target > y;
            }

            if (!ifConditionSatisfied)
                result.Add(target);


            if (subtractMatch.Success)
            {
                long candidate = long.Parse(subtractMatch.Groups["X"].Value) - target;
                if (ifConditinoMatch.Success)
                {
                    bool ifConditionSatisfied2 = isSmallerThan ? candidate < y : candidate > y;

                    if (ifConditionSatisfied2)
                        result.Add(candidate);
                }
                else
                {
                    result.Add(candidate);
                }
            }


            if (addMatch.Success)
            {
                long candidate = target - long.Parse(addMatch.Groups["X"].Value);
                if (ifConditinoMatch.Success)
                {

                    bool ifConditionSatisfied2 = isSmallerThan ? candidate < y : candidate > y;

                    if (ifConditionSatisfied2)
                        result.Add(candidate);
                }
                else
                {
                    result.Add(candidate);
                }
            }
        }

        return result;
    }

    private long RunProgram(long initialAccumulator)
    {
        long accumulator = initialAccumulator;
        foreach (string line in _input)
        {
            accumulator = ProccessLine(line, accumulator);
        }
        return accumulator;
    }

    private static long ProccessLine(string line, long accumulator)
    {
        bool ifConditionSatisfied = true;

        Match ifConditinoMatch = IfCondition().Match(line);
        if (ifConditinoMatch.Success)
        {
            GroupCollection groups = ifConditinoMatch.Groups;
            bool isSmallerThan = groups["SmallerOrGreater"].Value == "<";
            long y = long.Parse(groups["Y"].Value);

            ifConditionSatisfied = isSmallerThan ? accumulator < y : accumulator > y;
        }

        if (!ifConditionSatisfied)
            return accumulator;

        Match addMatch = Add().Match(line);
        if (addMatch.Success)
        {
            return accumulator + long.Parse(addMatch.Groups["X"].Value);
        }

        Match subtractMatch = Subtract().Match(line);
        if (subtractMatch.Success)
        {
            return long.Parse(subtractMatch.Groups["X"].Value) - accumulator;
        }

        throw new UnreachableException();
    }

    [GeneratedRegex("^acc = acc \\+ (?<X>\\-{0,1}\\d+).*$")]
    private static partial Regex Add();

    [GeneratedRegex("acc = (?<X>\\-{0,1}\\d+) \\- acc.*$")]
    private static partial Regex Subtract();

    [GeneratedRegex("^.*if acc (?<SmallerOrGreater><|>) (?<Y>\\-{0,1}\\d+)$")]
    private static partial Regex IfCondition();


}
