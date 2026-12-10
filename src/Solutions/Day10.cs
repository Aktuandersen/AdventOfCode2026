namespace AdventOfCode2026.Solutions;

public class Day10 : Problem
{
    private static readonly char _robot = '@';
    private static readonly char _path = '.';
    private static readonly char _crystal = '#';
    private static readonly char _shelter = 'S';
    private readonly IEnumerable<Dictionary<(int Row, int Col), char>> _grids = [];
    public Day10()
    {
        string[] input = File.ReadAllLines(GetInputPath());
        _grids = GetGrids(input);
    }

    public override string Solve1() =>
        _grids
        .Select(g => (long)SolveGrid(g))
        .Aggregate((long)1, (num, result) => result *= num)
        .ToString();

    public override string Solve2()
    {
        return "";
    }

    private static int SolveGrid(Dictionary<(int Row, int Col), char> grid)
    {
        IEnumerable<(int Row, int Col)> robots = grid.Where(x => x.Value == _robot).Select(x => x.Key);

        return robots.Sum(robot => GetShortestDistanceToShelter(grid, from: robot, alreadyVisitedTiles: [robot]) ?? throw new NullReferenceException("No path lead to a shelter!"));
    }

    private static int? GetShortestDistanceToShelter(Dictionary<(int Row, int Col), char> grid, (int Row, int Col) from, HashSet<(int Row, int Col)> alreadyVisitedTiles)
    {
        if (grid[from] == _shelter)
            return 0;

        IEnumerable<(int Row, int Col)> nonVisitedConnectedTiles = GetNonVisitedConnectedTiles(grid, from, alreadyVisitedTiles);
        if (!nonVisitedConnectedTiles.Any())
            return null;

        return 1 + nonVisitedConnectedTiles.Min(tile => GetShortestDistanceToShelter(grid, from: tile, [.. alreadyVisitedTiles.Concat([tile])]));
    }

    private static IEnumerable<(int Row, int Col)> GetNonVisitedConnectedTiles(Dictionary<(int Row, int Col), char> grid, (int Row, int Col) tile, HashSet<(int Row, int Col)> alreadyVisitedTiles)
    {
        IEnumerable<(int HorizontalShift, int VerticalShift)> shifts = [
            (1, 0),
            (0, 1),
            (-1, 0),
            (0, -1)
        ];

        return shifts
            .Select(dir => (tile.Row + dir.HorizontalShift, tile.Col + dir.VerticalShift))
            .Where(tile => !alreadyVisitedTiles.Contains(tile) && grid[tile] != _crystal);
    }

    private static List<Dictionary<(int Row, int Col), char>> GetGrids(string[] input)
    {
        List<int> splitIndices = [.. Enumerable.Range(0, input.Length).Where(i => input[i] == "")];
        List<Dictionary<(int Row, int Col), char>> grids = [];

        for (int i = 0; i <= splitIndices.Count; i++)
        {
            string[] lines = i == 0 ? input[..splitIndices[i]] :
                i == splitIndices.Count ? input[(splitIndices[i - 1] + 1)..] :
                input[(splitIndices[i - 1] + 1)..splitIndices[i]];

            Dictionary<(int Row, int Col), char> grid = [];
            for (int row = 0; row < lines.Length; row++)
            {
                for (int col = 0; col < lines[0].Length; col++)
                {
                    grid.Add((row, col), lines[row][col]);
                }
            }

            grids.Add(grid);
        }

        return grids;
    }
}
