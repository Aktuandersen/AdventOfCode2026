namespace AdventOfCode2026.Solutions;

public class Day01 : Problem
{
    private readonly IEnumerable<int> _ids;

    public Day01()
    {
        _ids = File.ReadAllLines(GetInputPath()).Select(int.Parse);
    }

    public override string Solve1() => CalculateTop3Product(takeFirst: true).ToString();

    public override string Solve2() => CalculateTop3Product(takeFirst: false).ToString();

    private int CalculateTop3Product(bool takeFirst)
    {
        var groupedIds = _ids.GroupBy(id => id)
            .Select(group => new { Id = group.Key, Count = group.Count() })
            .OrderByDescending(x => x.Count);

        return (takeFirst ? groupedIds.Take(3) : groupedIds.TakeLast(3))
            .Aggregate(1, (current, next) => current *= next.Id);
    }
}
