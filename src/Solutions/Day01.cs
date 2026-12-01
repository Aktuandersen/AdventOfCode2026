namespace AdventOfCode2026.Solutions;

public class Day01 : Problem
{
    private readonly IEnumerable<int> _ids;

    public Day01()
    {
        _ids = File.ReadAllLines(Path.Combine("input", "Day01.txt")).Select(int.Parse);
    }

    public override int Solve1() => CalculateTop3Product(takeFirst: true);

    public override int Solve2() => CalculateTop3Product(takeFirst: false);

    private int CalculateTop3Product(bool takeFirst)
    {
        var groupedIds = _ids.GroupBy(id => id)
            .Select(group => new { Id = group.Key, Count = group.Count() })
            .OrderByDescending(x => x.Count);

        return (takeFirst ? groupedIds.Take(3) : groupedIds.TakeLast(3))
            .Aggregate(1, (current, next) => current *= next.Id);
    }
}
