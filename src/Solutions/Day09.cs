using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode2026.Solutions;

public class Day09 : Problem
{
    private readonly record struct GridLocation(int Row, int Column);

    private abstract record Trace(char Symbol, bool ConnectsRight, bool ConnectsLeft, bool ConnectsUp, bool ConnectsDown) : IEqualityComparer<Trace>
    {
        public bool Equals(Trace? x, Trace? y)
        {
            return x?.Symbol == y?.Symbol;
        }

        public int GetHashCode([DisallowNull] Trace obj)
        {
            return obj.GetHashCode();
        }
    };

    private abstract record PrintableTrace(char Symbol, bool ConnectsRight, bool ConnectsLeft, bool ConnectsUp, bool ConnectsDown, int BasePrintTime) : Trace(Symbol, ConnectsRight, ConnectsLeft, ConnectsUp, ConnectsDown);

    private record DamagedTrace() : Trace('.', ConnectsRight: true, ConnectsLeft: true, ConnectsUp: true, ConnectsDown: true);
    private record Obstruction() : Trace('#', ConnectsRight: false, ConnectsLeft: false, ConnectsUp: false, ConnectsDown: false);
    private record VerticalTrace() : PrintableTrace('|', ConnectsRight: false, ConnectsLeft: false, ConnectsUp: true, ConnectsDown: true, BasePrintTime: 2);
    private record HorizontalTrace() : PrintableTrace('-', ConnectsRight: true, ConnectsLeft: true, ConnectsUp: false, ConnectsDown: false, BasePrintTime: 3);
    private record TopLeftCornerShapedTrace() : PrintableTrace('F', ConnectsRight: true, ConnectsLeft: false, ConnectsUp: false, ConnectsDown: true, BasePrintTime: 5);
    private record TopRightCornerShapedTrace() : PrintableTrace('7', ConnectsRight: false, ConnectsLeft: true, ConnectsUp: false, ConnectsDown: true, BasePrintTime: 7);
    private record BottomLeftCornerShapedTrace() : PrintableTrace('L', ConnectsRight: true, ConnectsLeft: false, ConnectsUp: true, ConnectsDown: false, BasePrintTime: 11);
    private record BottomRightCornerShapedTrace() : PrintableTrace('J', ConnectsRight: false, ConnectsLeft: true, ConnectsUp: true, ConnectsDown: false, BasePrintTime: 13);

    private static readonly Dictionary<char, Trace> _d = new()
    {
        { '.', new DamagedTrace() },
        { '#', new Obstruction() },
        { '|', new VerticalTrace() },
        { '-', new HorizontalTrace() },
        { 'F', new TopLeftCornerShapedTrace() },
        { '7', new TopRightCornerShapedTrace() },
        { 'L', new BottomLeftCornerShapedTrace() },
        { 'J', new BottomRightCornerShapedTrace() },
    };

    private Dictionary<GridLocation, Trace> _grid = [];

    public Day09()
    {
        for (int row = 0; row < _input.Length; row++)
        {
            for (int col = 0; col < _input[row].Length; col++)
            {
                _grid.Add(new GridLocation(row, col), _d[_input[row][col]]);
            }
        }
    }

    public override string Solve1()
    {
        //var board = GetFilledBoard(_grid).Where(x => x.Value is PrintableTrace).Select(b => (Location: b.Key, Trace: (PrintableTrace)b.Value));
        return "";//CalculateBoardPrintTime(board).ToString();
    }

    public override string Solve2()
    {
        var a = GetFillBoard(GetFilledBoard(_grid)).Where(x => x.Value is PrintableTrace).Select(b => (Location: b.Key, Trace: (PrintableTrace)b.Value)); ;
        return CalculateBoardPrintTime(a).ToString();
    }

    private static Dictionary<GridLocation, Trace> GetFillBoard(Dictionary<GridLocation, Trace> initialBoard)
    {
        Dictionary<GridLocation, Trace> filledBoard = initialBoard;

        while (filledBoard.Any(x => x.Value is DamagedTrace))
        {
            var toCheck = filledBoard.Where(t => t.Value is DamagedTrace).Select(x => x.Key).ToList();

            foreach (GridLocation location in filledBoard.Where(t => t.Value is DamagedTrace).Select(x => x.Key).ToList())
            {
                if (GetSurroundingTiles(filledBoard, location).Count(x => x.Item2 is DamagedTrace) > 2)
                {
                    Console.WriteLine($"Found damaged trace with more than two damages traces next to it at {location}");
                    continue;
                }


                Trace? trace = TryGetTrace(filledBoard, location);

                if (trace is not null)
                {
                    Console.WriteLine($"Found trace {trace} at {location}");
                    filledBoard[location] = trace;
                }

                //PrintBoard(filledBoard);

                //Console.WriteLine();
            }

            PrintBoard(filledBoard);

            Console.WriteLine();
        }

        PrintBoard(filledBoard);

        return filledBoard;
    }

    private static Trace? TryGetTrace(Dictionary<GridLocation, Trace> board, GridLocation location)
    {
        PrintableTrace[] printableTraces = [.. _d.Values.OfType<PrintableTrace>()];
        IEnumerable<(GridLocation, Trace)> surroundingTiles = GetSurroundingTiles(board, location);

        List<Trace> candidates = [];
        foreach (Trace candidate in printableTraces)
        {
            var connectingTiles = surroundingTiles.Where(t => CanConnect((location, candidate), t)).ToList();
            var breakingTiles = surroundingTiles.Where(t => BreaksConnection((location, candidate), t)).ToList();

            if (connectingTiles.Count == 2 && breakingTiles.Count == 0)
            {
                var newBoard = board.ToDictionary();
                newBoard[location] = candidate;

                bool isLastTrace = board.Count(x => x.Value is DamagedTrace) == 1;

                if (isLastTrace)
                {
                    candidates.Add(candidate);
                    break;
                }

                bool createsClosedLoop = IsClosedLoop(newBoard, (location, candidate));

                if (!createsClosedLoop)
                    candidates.Add(candidate);
            }
        }

        if (candidates.Count == 0)
        {
            return null;
        }

        if (candidates.Count == 1)
        {
            return candidates.Single();
        }

        if (candidates.Count > 1)
        {
            List<Trace> nextCandidates = [];
            foreach (var candidate in candidates)
            {
                var newBoard = board.ToDictionary();
                newBoard[location] = candidate;

                (GridLocation, Trace) connectingTile = GetSurroundingTiles(newBoard, location)
                    .Where(x => CanConnect((location, candidate), x))
                    .Single(x => x.Item2 is DamagedTrace);

                Trace? nextTrace = TryGetTrace(newBoard, connectingTile.Item1);

                if (nextTrace is not null)
                    nextCandidates.Add(candidate);
            }

            if (nextCandidates.Count == 1)
            {
                return nextCandidates.Single();
            }

            if (nextCandidates.Count != 1)
            {
                return null;
            }
        }

        throw new Exception();
    }

    private static bool IsClosedLoop(Dictionary<GridLocation, Trace> board, (GridLocation, Trace) startingTile)
    {
        (GridLocation, Trace)? currentLocation = startingTile;
        GridLocation? lastLocation = startingTile.Item1;

        while (true)
        {
            (GridLocation, Trace)? nextLocation = TryGetConnectingTile(currentLocation!.Value, lastLocation.Value, board);

            if (nextLocation is null)
                return true;

            if (nextLocation.Value.Item2 is DamagedTrace)
                return false;

            if (nextLocation == startingTile)
                return true;

            lastLocation = currentLocation.Value.Item1;
            currentLocation = nextLocation;
        }
    }


    private static (GridLocation, Trace)? TryGetConnectingTile((GridLocation Location, Trace Trace) Tile, GridLocation FromLocation, Dictionary<GridLocation, Trace> board)
    {
        List<(GridLocation, Trace)> connectingTiles = GetSurroundingTiles(board, Tile.Location)
            .Where(x => x.Item1 != FromLocation)
            .Where(x => CanConnect(Tile, x))
            .ToList();

        if (connectingTiles.Count >= 1)
            return connectingTiles.First();

        if (connectingTiles.Count == 0)
            return null;

        throw new Exception();
    }

    //private static Dictionary<GridLocation, char> GetFullBoard(Dictionary<GridLocation, char> initialBoard)
    //{
    //    Dictionary<GridLocation, char> result = initialBoard;
    //
    //    while (result.Any(x => x.Value == _damagedTrace))
    //    {
    //        var root = result.First(x => x.Value == _damagedTrace);
    //
    //        result[root.Key] = GetTrace(result, root.Key) ?? throw new Exception();
    //
    //        PrintBoard(result);
    //    }
    //
    //
    //
    //    return result;
    //}

    //private static char? GetTrace(Dictionary<GridLocation, char> board, GridLocation location)
    //{
    //    Dictionary<GridLocation, char> surroundingTiles = GetSurroundingTiles(board, location);
    //
    //    List<char> candidates = [];
    //    foreach (char candidate in _traceToBasePrintTime.Keys)
    //    {
    //        List<GridLocation> connectingTiles = surroundingTiles.Where(t => CanConnect((location, candidate), (t.Key, t.Value))).Select(x => x.Key).ToList();
    //        List<GridLocation> breakingTiles = surroundingTiles.Where(t => BreaksConnection((location, candidate), (t.Key, t.Value))).Select(x => x.Key).ToList();
    //
    //
    //        if (connectingTiles.Count == 2 && !breakingTiles.Any())
    //        {
    //            if (board.Count(x => x.Value == _damagedTrace) == 1)
    //            {
    //                candidates.Add(candidate);
    //            }
    //
    //            var newBoard = board.ToDictionary();
    //            newBoard[location] = candidate;
    //            if (!IsClosedLoop(newBoard, location))
    //                candidates.Add(candidate);
    //        }
    //
    //    }
    //
    //    if (candidates.Count == 0)
    //        return null;
    //
    //    if (candidates.Count == 1)
    //        return candidates.Single();
    //
    //    foreach (var candidate in candidates)
    //    {
    //        var newBoard = board.ToDictionary();
    //        newBoard[location] = candidate;
    //        char? result = GetTrace(newBoard, surroundingTiles.First(x => x.Value == _damagedTrace && CanConnect((location, candidate), (x.Key, x.Value))).Key);
    //
    //        if (result is not null)
    //            return candidate;
    //    }
    //
    //    throw new Exception();
    //}
    //


    private static Dictionary<GridLocation, Trace> GetFilledBoard(Dictionary<GridLocation, Trace> initialBoard)
    {
        Dictionary<GridLocation, Trace> filledBoard = initialBoard;

        bool anyNewTraces = true;

        PrintableTrace[] printableTraces = [.. _d.Values.OfType<PrintableTrace>()];

        while (anyNewTraces)
        {
            anyNewTraces = false;
            foreach ((GridLocation location, Trace trace) in filledBoard.Where(t => t.Value is DamagedTrace))
            {
                IEnumerable<(GridLocation, Trace)> surroundingTiles = GetSurroundingTiles(filledBoard, location);

                List<Trace> candidates = [];
                foreach (Trace candidate in printableTraces)
                {
                    var connectingTiles = surroundingTiles.Where(t => CanConnect((location, candidate), t)).ToList();
                    var breakingTiles = surroundingTiles.Where(t => BreaksConnection((location, candidate), t)).ToList();

                    if (connectingTiles.Count == 2 && breakingTiles.Count == 0)
                        candidates.Add(candidate);
                }

                if (candidates.Count == 1)
                {
                    filledBoard[location] = candidates.Single();
                    anyNewTraces = true;
                }
            }
        }

        PrintBoard(filledBoard);

        return filledBoard;
    }

    private static bool BreaksConnection((GridLocation Location, Trace Trace) Tile1, (GridLocation Location, Trace Trace) Tile2)
    {
        if (Tile2.Trace is DamagedTrace)
            return false;

        bool isToTheRight = Tile1.Location.Column < Tile2.Location.Column;
        if (isToTheRight)
            return (Tile1.Trace.ConnectsRight && !Tile2.Trace.ConnectsLeft) ||
                   (!Tile1.Trace.ConnectsRight && Tile2.Trace.ConnectsLeft);

        bool isToTheLeft = Tile1.Location.Column > Tile2.Location.Column;
        if (isToTheLeft)
            return (Tile1.Trace.ConnectsLeft && !Tile2.Trace.ConnectsRight) ||
                   (!Tile1.Trace.ConnectsLeft && Tile2.Trace.ConnectsRight);

        bool isAbove = Tile1.Location.Row > Tile2.Location.Row;
        if (isAbove)
            return (Tile1.Trace.ConnectsUp && !Tile2.Trace.ConnectsDown) ||
                   (!Tile1.Trace.ConnectsUp && Tile2.Trace.ConnectsDown);

        bool isBelow = Tile1.Location.Row < Tile2.Location.Row;
        if (isBelow)
            return (Tile1.Trace.ConnectsDown && !Tile2.Trace.ConnectsUp) ||
                   (!Tile1.Trace.ConnectsDown && Tile2.Trace.ConnectsUp);

        throw new Exception();

    }

    private static bool CanConnect((GridLocation Location, Trace Trace) Tile1, (GridLocation Location, Trace Trace) Tile2)
    {
        bool isToTheRight = Tile1.Location.Column < Tile2.Location.Column;
        if (isToTheRight)
            return Tile1.Trace.ConnectsRight && Tile2.Trace.ConnectsLeft;

        bool isToTheLeft = Tile1.Location.Column > Tile2.Location.Column;
        if (isToTheLeft)
            return Tile1.Trace.ConnectsLeft && Tile2.Trace.ConnectsRight;

        bool isAbove = Tile1.Location.Row > Tile2.Location.Row;
        if (isAbove)
            return Tile1.Trace.ConnectsUp && Tile2.Trace.ConnectsDown;

        bool isBelow = Tile1.Location.Row < Tile2.Location.Row;
        if (isBelow)
            return Tile1.Trace.ConnectsDown && Tile2.Trace.ConnectsUp;

        throw new Exception();

    }

    private static void PrintBoard(Dictionary<GridLocation, Trace> board)
    {
        foreach (int row in board.Keys.Select(x => x.Row).Distinct())
        {
            foreach (int col in board.Keys.Select(x => x.Column).Distinct())
            {
                Console.Write(board[new GridLocation(row, col)].Symbol);
            }

            Console.WriteLine();
        }
    }

    private static IEnumerable<(GridLocation, Trace)> GetSurroundingTiles(Dictionary<GridLocation, Trace> board, GridLocation location)
    {
        IEnumerable<(int RowShift, int ColShift)> shifts = [
            (0, 1),
            (1, 0),
            (0, -1),
            (-1, 0),
        ];

        IEnumerable<GridLocation> surroudingLocations = shifts.Select(s => new GridLocation(location.Row + s.RowShift, location.Column + s.ColShift));

        foreach (GridLocation surroudingLocation in surroudingLocations)
        {
            if (board.TryGetValue(surroudingLocation, out Trace? trace))
                yield return (surroudingLocation, trace);
        }
    }

    private static long CalculateBoardPrintTime(IEnumerable<(GridLocation Location, PrintableTrace Trace)> board) => board.Sum(x => CalculatePositionFactor(x.Location) * x.Trace.BasePrintTime);

    private static long CalculatePositionFactor(GridLocation gridLocation) => 1 + gridLocation.Row + 1_000 * gridLocation.Column;
}
