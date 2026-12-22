using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Solutions;

public partial class Day11 : Problem
{
    public override string Solve1() => RunProgram(2026).ToString();

    public override string Solve2()
    {
        List<Range> ranges = [new(2026, 2026)];

        int count = 0;

        foreach (string line in _input.Reverse())
        {
            Console.WriteLine($"{++count} / {_input.Length}. Processing line {line}, Range count: {ranges.Count}");

            List<Range> newRanges = [];

            Match ifConditionMatch = IfCondition().Match(line);
            Match addMatch = Add().Match(line);
            Match subtractMatch = Subtract().Match(line);

            bool hasCondition = ifConditionMatch.Success;
            bool isSmallerThan = false;
            long y = 0;

            if (hasCondition)
            {
                GroupCollection groups = ifConditionMatch.Groups;
                y = long.Parse(groups["Y"].Value);
                isSmallerThan = groups["SmallerOrGreater"].Value == "<";
            }

            long x = addMatch.Success
                ? long.Parse(addMatch.Groups["X"].Value)
                : subtractMatch.Success
                    ? long.Parse(subtractMatch.Groups["X"].Value)
                    : 0;

            foreach (Range range in ranges)
            {
                Range prior = range.Copy();

                if (addMatch.Success)
                {
                    prior.Add(-x);
                }
                else if (subtractMatch.Success)
                {
                    prior.Subtract(x);
                }

                if (!hasCondition)
                {
                    newRanges.Add(prior);
                    continue;
                }

                Range? unchanged = isSmallerThan ? range.WhereGreaterThan(y - 1) : range.WhereSmallerThan(y + 1);

                if (unchanged is not null)
                    newRanges.Add(unchanged);

                Range? transformed = isSmallerThan ? prior.WhereSmallerThan(y) : prior.WhereGreaterThan(y);

                if (transformed is not null)
                    newRanges.Add(transformed);
            }

            ranges = Range.Flatten(newRanges);
        }

        return ranges.Sum(r => r.Count).ToString();
    }

    private class Range
    {
        public long Start => _start;
        public long End => _end;

        private long _start;
        private long _end;

        public long Count => Math.Abs(_end - _start) + 1;

        public Range(long start, long end)
        {
            (_start, _end) = (start, end);
        }

        public override string ToString()
        {
            return $"{_start}-{_end}";
        }

        public Range Copy() => new(_start, _end);

        public static List<Range> Flatten(List<Range> ranges)
        {
            List<Range> result = [];

            var ordered = ranges.OrderBy(x => x._start).ToList();
            Range current = ordered.First();

            foreach (Range range in ordered.Skip(1))
            {
                if (range._start <= current._end + 1)
                {
                    current = new Range(current._start, Math.Max(current._end, range._end));
                }
                else
                {
                    result.Add(current);
                    current = range;
                }
            }

            result.Add(current);

            return result;
        }

        public Range? WhereSmallerThan(long than)
        {
            if (than <= _start)
                return null;

            return new Range(Math.Min(_start, than), Math.Min(_end, than - 1));
        }

        public Range? WhereGreaterThan(long than)
        {
            if (than >= _end)
                return null;

            return new Range(Math.Max(_start, than + 1), Math.Max(_end, than));
        }

        public void Add(long num)
        {
            _start += num;
            _end += num;
        }

        public void Subtract(long num)
        {
            var newEnd = Math.Max(num - _start, num - _end);
            var newStart = Math.Min(num - _start, num - _end);
            _end = newEnd;
            _start = newStart;
        }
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
