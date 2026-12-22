using static AdventOfCode2026.Solutions.Graph;

namespace AdventOfCode2026.Solutions;

public class Day12 : Problem
{
    private readonly Dictionary<char, Graph> _mundaneGraphsNew = [];
    private readonly Dictionary<char, string[]> _recursives = [];

    public Day12()
    {
        for (int i = 0; i < 36; i++)
        {
            int startingIndex = 43 * i;
            char name = _input[startingIndex][6];
            string[] recursive = _input[(startingIndex + 2)..(startingIndex + 21)];
            string[] mundane = _input[(startingIndex + 22)..(startingIndex + 41)];

            _recursives.Add(name, recursive);

            _mundaneGraphsNew.Add(name, Graph.Create(mundane));
        }
    }

    public override string Solve1()
    {
        Console.WriteLine($"Initiating recursion");
        Dictionary<char, Graph> currentGraphs = _recursives.ToDictionary(kvp => kvp.Key, kvp => CreateGraph(kvp.Value, _mundaneGraphsNew));

        for (int i = 0; i < 8; i++)
        {
            Console.WriteLine($"Processing expansion {i}");
            Dictionary<char, Graph> nextGraphs = _recursives.ToDictionary(kvp => kvp.Key, kvp => CreateGraph(kvp.Value, currentGraphs));
            currentGraphs = nextGraphs;
            Console.WriteLine($"Value: {currentGraphs['T'].DoorToDoorDistances[(Door.West, Door.East)]}");
        }

        return currentGraphs['T'].DoorToDoorDistances[(Door.West, Door.East)].ToString();
    }

    public override string Solve2()
    {
        return "Merry Christmas!";
    }

    private static Graph CreateGraph(string[] resursiveGraph, Dictionary<char, Graph> graphs)
    {
        Dictionary<Node, List<(Node, long)>> graph = [];

        for (int row = 0; row < resursiveGraph.Length; row++)
        {
            for (int col = 0; col < resursiveGraph.Length; col++)
            {
                Node node = new(row, col);
                List<(Node, long)> edges = [];

                foreach (Node neighbour in GetNeighbours(node, resursiveGraph))
                {
                    var doorToDoorDistances = graphs[resursiveGraph[row][col]].DoorToDoorDistances;

                    Door toDoor = neighbour.Row - node.Row == 1 ? Door.South :
                        neighbour.Row - node.Row == -1 ? Door.North :
                        neighbour.Column - node.Column == 1 ? Door.East :
                        neighbour.Column - node.Column == -1 ? Door.West :
                        throw new Exception();

                    foreach (Door fromDoor in Enum.GetValues<Door>())
                    {
                        if (doorToDoorDistances.TryGetValue((fromDoor, toDoor), out long distance))
                        {
                            edges.Add((neighbour, distance));
                        }
                    }
                }

                graph.Add(node, edges);
            }
        }

        return new Graph(graph);
    }
}

public class Graph
{
    public readonly record struct Node(int Row, int Column);

    private protected static readonly Dictionary<Door, Node> _doorToNode = new()
    {
        {Door.North, new Node(0, 9)},
        {Door.East, new Node(9, 18)},
        {Door.South, new Node(18, 9)},
        {Door.West, new Node(9, 0) },
    };

    private protected readonly Dictionary<Node, List<(Node, long)>> _graph;

    public Dictionary<(Door, Door), long> DoorToDoorDistances;

    public Graph(Dictionary<Node, List<(Node, long)>> graph)
    {
        _graph = graph;
        DoorToDoorDistances = GetDoorToDoorDistances();
    }

    public static Graph Create(string[] mundaneGrid)
    {
        Dictionary<Node, List<(Node, long)>> graph = [];

        for (int row = 0; row < mundaneGrid.Length; row++)
        {
            for (int col = 0; col < mundaneGrid.Length; col++)
            {
                Node node = new(row, col);
                List<(Node, long)> edges = [.. GetNeighbours(node, mundaneGrid).Select(n => (n, 1))];

                graph.Add(node, edges);
            }
        }

        return new(graph);
    }

    private Dictionary<(Door, Door), long> GetDoorToDoorDistances()
    {
        Dictionary<(Door, Door), long> result = [];

        foreach (Door door1 in Enum.GetValues<Door>())
        {
            var distances = Dijkstra(_doorToNode[door1]);
            foreach (Door door2 in Enum.GetValues<Door>())
            {
                if (door1 == door2)
                    continue;

                if (distances[_doorToNode[door2]] == long.MaxValue)
                    continue;

                result.Add((door1, door2), distances[_doorToNode[door2]]);
            }
        }

        return result;
    }

    private Dictionary<Node, long> Dijkstra(Node start)
    {
        var distances = _graph.Keys.ToDictionary(node => node, _ => long.MaxValue);

        var queue = new PriorityQueue<Node, long>();

        distances[start] = 0;
        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();
            long currentDistance = distances[current];

            foreach ((Node neighbor, long distance) in _graph[current])
            {
                long newDistance = currentDistance + distance;

                if (newDistance < distances[neighbor])
                {
                    distances[neighbor] = newDistance;
                    queue.Enqueue(neighbor, newDistance);
                }
            }
        }

        return distances;
    }

    public static IEnumerable<Node> GetNeighbours(Node node, string[] input)
    {
        IEnumerable<(int RowShift, int ColumnShift)> shifts = [
            (1, 0),
            (0, 1),
            (-1, 0),
            (0, -1)
        ];

        foreach ((int RowShift, int ColumnShift) in shifts)
        {
            int row = node.Row + RowShift;
            int col = node.Column + ColumnShift;

            if (row < 0 || row > input.Length - 1 || col < 0 || col > input.Length - 1)
                continue;

            if (input[row][col] != '#')
                yield return new Node(row, col);
        }
    }
}

public enum Door
{
    North,
    East,
    South,
    West,
}
