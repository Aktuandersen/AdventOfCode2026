using System.Collections.Immutable;

namespace AdventOfCode2026.Solutions;

public class Day06 : Problem
{
    private record Connection(int Light, int[] Connections)
    {
        public static Connection FromString(string input)
        {
            string[] split = input.Split('-');

            int light = int.Parse(split[0]);
            int[] connections = [.. split[1].Split(',').Select(int.Parse)];

            return new Connection(light, connections);
        }
    };

    private readonly Connection[] _connections;

    public Day06()
    {
        _connections = [.. File.ReadAllLines(GetInputPath()).Select(Connection.FromString)];
    }

    public override string Solve1()
    {
        Dictionary<int, HashSet<int>> lightToConnections = _connections.SelectMany(c => c.Connections)
            .Concat(_connections.Select(x => x.Light))
            .Distinct()
            .ToDictionary(l => l, l => GetConnections(l).ToHashSet());

        HashSet<int> lightPool = [.. lightToConnections.Keys];

        int gridSideLength = lightToConnections.Count(l => l.Value.Count == 3) / 4 + 2;
        int[,] grid = new int[gridSideLength, gridSideLength];

        // Add top row
        int topLeftLight = lightToConnections.First(l => l.Value.Count == 2).Key;

        grid[0, 0] = topLeftLight;
        lightPool.Remove(topLeftLight);


        for (int col = 1; col < gridSideLength - 1; col++)
        {
            int leftLight = grid[0, col - 1];
            int edgeLight = lightToConnections[leftLight].First(con => lightToConnections[con].Count == 3 && lightPool.Contains(con));
            grid[0, col] = edgeLight;
            lightPool.Remove(edgeLight);
        }

        int leftLight2 = grid[0, gridSideLength - 2];
        int topRightCorner = lightToConnections[leftLight2].Single(con => lightToConnections[con].Count == 2 && lightPool.Contains(con));
        grid[0, gridSideLength - 1] = topRightCorner;
        lightPool.Remove(topRightCorner);

        // Add middle rows
        for (int row = 1; row < gridSideLength - 1; row++)
        {
            int lightAbove = grid[row - 1, 0];
            int edgeLight = lightToConnections[lightAbove].First(con => lightToConnections[con].Count == 3 && lightPool.Contains(con));
            grid[row, 0] = edgeLight;
            lightPool.Remove(edgeLight);

            for (int col = 1; col < gridSideLength - 1; col++)
            {
                int lightAbove2 = grid[row - 1, col];
                int leftLight = grid[row, col - 1];
                int light = lightToConnections[leftLight].First(con => lightToConnections[con].Count == 4 && lightToConnections[con].Contains(lightAbove2) && lightPool.Contains(con));
                grid[row, col] = light;
                lightPool.Remove(light);
            }

            int leftLight3 = grid[row, gridSideLength - 2];
            int edgeLight2 = lightToConnections[leftLight3].First(con => lightToConnections[con].Count == 3 && lightPool.Contains(con));
            grid[row, gridSideLength - 1] = edgeLight2;
            lightPool.Remove(edgeLight2);
        }

        // Add last row
        int lightAbove3 = grid[gridSideLength - 2, 0];
        int cornerLight = lightToConnections[lightAbove3].First(con => lightToConnections[con].Count == 2 && lightPool.Contains(con));
        grid[gridSideLength - 1, 0] = cornerLight;
        lightPool.Remove(cornerLight);

        for (int col = 1; col < gridSideLength - 1; col++)
        {
            int leftLight = grid[gridSideLength - 1, col - 1];
            int edgeLight = lightToConnections[leftLight].First(con => lightToConnections[con].Count == 3 && lightPool.Contains(con));
            grid[gridSideLength - 1, col] = edgeLight;
            lightPool.Remove(edgeLight);
        }

        int lastCorner = lightToConnections.Single(l => l.Value.Count == 2 && lightPool.Contains(l.Key)).Key;
        grid[gridSideLength - 1, gridSideLength - 1] = cornerLight;
        lightPool.Remove(cornerLight);

        //for (int i = 0; i < 41; i++)
        //{
        //    Console.WriteLine();
        //    for (int j = 0; j < 41; j++)
        //    {
        //        string s = grid[i, j].ToString();
        //        Console.Write(s.PadRight(5));
        //    }
        //}

        int centerIndex = (gridSideLength - 1) / 2;

        return grid[centerIndex, centerIndex].ToString();
    }

    public override string Solve2()
    {
        return "";
    }

    private IEnumerable<int> GetConnections(int light)
    {
        IEnumerable<int> initialConnections = _connections.SingleOrDefault(c => c.Light == light)?.Connections ?? [];
        IEnumerable<int> fromOtherConnections = _connections.Where(c => c.Connections.Contains(light)).Select(x => x.Light);

        return Enumerable.Concat(initialConnections, fromOtherConnections).Distinct();
    }
}
