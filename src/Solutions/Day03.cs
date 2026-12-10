namespace AdventOfCode2026.Solutions;

public class Day03 : Problem
{
    private static readonly char _tree = '#';
    private readonly HashSet<TreeLocation> _treeLocations;

    public Day03()
    {
        string[] grid = File.ReadAllLines(GetInputPath());
        _treeLocations = [.. GetTreeLocations(grid)];
    }

    public override string Solve1() => GetTotalSquareCount(includeRotated: false).ToString();

    public override string Solve2() => GetTotalSquareCount(includeRotated: true).ToString();

    private int GetTotalSquareCount(bool includeRotated) => _treeLocations.Aggregate(0, (squareCount, tree) => squareCount += GetSquareCountForSingleTree(tree, includeRotated));

    private int GetSquareCountForSingleTree(TreeLocation upperLeftCorner, bool includeRotated)
    {
        IEnumerable<TreeLocation> upperRightCorners = _treeLocations
            .Where(tree => includeRotated ? tree.Row >= upperLeftCorner.Row : tree.Row == upperLeftCorner.Row)
            .Where(tree => tree.Column > upperLeftCorner.Column);

        return upperRightCorners.Aggregate(0, (squareCount, upperRightCorner) =>
        {
            int verticalLength = upperRightCorner.Row - upperLeftCorner.Row;
            int horizontalLength = upperRightCorner.Column - upperLeftCorner.Column;

            TreeLocation lowerLeftCorner = new(upperLeftCorner.Row + horizontalLength, upperLeftCorner.Column - verticalLength);
            TreeLocation lowerRightCorner = new(upperRightCorner.Row + horizontalLength, upperRightCorner.Column - verticalLength);

            if (_treeLocations.Contains(lowerLeftCorner) && _treeLocations.Contains(lowerRightCorner))
                squareCount++;

            return squareCount;
        });
    }

    private static IEnumerable<TreeLocation> GetTreeLocations(string[] grid)
    {
        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == _tree)
                    yield return new TreeLocation(i, j);
            }
        }
    }

    private readonly record struct TreeLocation(int Row, int Column);
}
