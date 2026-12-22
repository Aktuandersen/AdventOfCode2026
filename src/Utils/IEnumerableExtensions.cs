namespace AdventOfCode2026.Utils;

public static class IEnumerableExtensions
{
    extension(IEnumerable<int> enumerable)
    {
        public int Product() => enumerable.Aggregate(1, (next, current) => current *= next);
    }

    extension(IEnumerable<long> enumerable)
    {
        public long Product() => enumerable.Aggregate((long)1, (next, current) => current *= next);
    }
}
