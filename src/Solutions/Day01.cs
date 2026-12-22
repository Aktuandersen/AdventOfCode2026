using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Solutions;

public class Day01 : Problem
{
    private readonly IEnumerable<int> _ids;

    public Day01()
    {
        _ids = _input.Select(int.Parse);
    }

    public override string Solve1() =>
        GetIdsOrderedByCount()
        .Take(3)
        .Select(x => x.Id)
        .Product()
        .ToString();

    public override string Solve2() =>
        GetIdsOrderedByCount()
        .TakeLast(3)
        .Select(x => x.Id)
        .Product()
        .ToString();

    private IEnumerable<(int Id, int Count)> GetIdsOrderedByCount() =>
        _ids.GroupBy(id => id)
            .Select(group => (Id: group.Key, Count: group.Count()))
            .OrderByDescending(x => x.Count);
}
