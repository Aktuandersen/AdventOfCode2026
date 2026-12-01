namespace AdventOfCode2026.Solutions;

public class Day1 : Problem
{
    private readonly IEnumerable<int> _ids;

    public Day1()
    {
        _ids = File.ReadAllLines("input/day1.txt").Select(int.Parse);
    }

    public override int Solve1() => GetTop3Ordered(orderByDescending: true);

    public override int Solve2() => GetTop3Ordered(orderByDescending: false);

    private int GetTop3Ordered(bool orderByDescending)
    {
        var groupedIds = _ids.GroupBy(id => id)
            .Select(group => new { Id = group.Key, Count = group.Count() });

        if (orderByDescending)
            groupedIds = groupedIds.OrderByDescending(x => x.Count);
        else
            groupedIds = groupedIds.OrderBy(x => x.Count);

        return groupedIds.Take(3).Aggregate(1, (current, next) => current *= next.Id);
    }
}
