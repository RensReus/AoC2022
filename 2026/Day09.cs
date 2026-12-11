namespace AoC2026;

class Day09 : BaseDay
{
    private static readonly char[] OpenRightChars = ['.', '-', 'F', 'L'];
    private static readonly char[] OpenLeftChars = ['.', '-', '7', 'J'];
    private static readonly char[] OpenTopChars = ['.', '|', 'L', 'J'];
    private static readonly char[] OpenBottomChars = ['.', '|', 'F', '7'];
    private static readonly char[] AllTraces = ['|', '-', 'F', '7', 'L', 'J'];

    [Example(expected: 290521, input: "...#..\n......\nF...F.\nL..7..\n......\n...#..")]
    [Example(expected: 50104, input: "F-7\n|#|\nL-J")]
    [Example(expected: 1853455, input: "..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........")]
    [Puzzle(expected: 7991196083)]
    public static long Part1(string input)
    {
        return CalculateCost(input, false);
    }

    [Example(expected: 662985, input: "...#..\n......\nF...F.\nL..7..\n......\n...#..")]
    [Example(expected: 2663193, input: "..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........")]
    [Puzzle(expected: 8684207471)]
    public static long Part2(string input)
    {
        return CalculateCost(input, true);
    }

    private static long CalculateCost(string input, bool part2)
    {
        var inputLines = ReadLines(input);
        var rowCount = inputLines.Count;
        var colCount = inputLines[0].Length;
        var (grid, open) = BuildGrid(inputLines);
        Dictionary<(int, int), (int, int)> connections = part2 ? GetConnections(grid) : [];
        PlacePossibilities(grid, rowCount, colCount, open, part2, connections);
        return CalculateCost(grid, rowCount, colCount);
    }

    private static long CalculateCost(Dictionary<(int, int), char[]> grid, int rowCount, int colCount)
    {
        var costs = new Dictionary<char, long> { { '|', 2 }, { '-', 3 }, { 'F', 5 }, { '7', 7 }, { 'L', 11 }, { 'J', 13 } };
        long totalCost = 0;
        for (long row = 0; row < rowCount; row++)
        {
            for (long col = 0; col < colCount; col++)
            {
                var costMulti = col * 1000 + row + 1;
                var chars = grid[((int)row, (int)col)];
                if (chars.Length == 1 && costs.TryGetValue(chars.Single(), out long charCost))
                {
                    totalCost += charCost * costMulti;
                }
            }
        }
        return totalCost;
    }

    private static void PlacePossibilities(Dictionary<(int, int), char[]> grid, int rowCount, int colCount, int open, bool part2, Dictionary<(int row, int col), (int row, int col)> connections)
    {
        var updated = true;
        while (updated)
        {
            updated = false;
            // misschien hier een toEval gebruiken om alleen te checken wat nodig is
            for (int row = 0; row < rowCount; row++)
            {
                for (int col = 0; col < colCount; col++)
                {
                    var currTraces = grid[(row, col)];
                    if (currTraces.Length != 1)
                    {
                        var updatedTraces = new List<char>();
                        foreach (var trace in currTraces)
                        {
                            if (!WouldLeadToInvalidState(grid, row, col, trace, rowCount, colCount, part2, connections, open))
                            {
                                updatedTraces.Add(trace);
                            }
                        }

                        grid[(row, col)] = updatedTraces.ToArray();
                        if (updatedTraces.Count < currTraces.Length)
                        {
                            updated = true;
                        }
                        if (updatedTraces.Count == 1)
                        {
                            open--;
                            var _ = UpdateConnections(grid, row, col, connections);
                        }
                    }
                }
            }
        }
    }

    private static List<((int, int), (int, int))> UpdateConnections(Dictionary<(int, int), char[]> grid, int row, int col, Dictionary<(int row, int col), (int row, int col)> connections)
    {
        var neighbours = GetNeighboursBasedOnChar(grid, row, col);
        var n1 = neighbours[0];
        var n2 = neighbours[1];
        var removedConnections = new List<((int, int), (int, int))>();

        if (!connections.ContainsKey(n1) && !connections.ContainsKey(n2))
        {
            connections[(row, col)] = (row, col);
        }

        if (!connections.ContainsKey(n1) && connections.TryGetValue(n2, out (int row, int col) otherEnd))
        {
            connections.Remove(n2);
            removedConnections.Add((n2, otherEnd));
            connections[(row, col)] = otherEnd;
            connections[otherEnd] = (row, col);
        }

        if (!connections.ContainsKey(n2) && connections.TryGetValue(n1, out (int row, int col) otherEnd2))
        {
            connections.Remove(n1);
            removedConnections.Add((n1, otherEnd2));
            connections[(row, col)] = otherEnd2;
            connections[otherEnd2] = (row, col);
        }

        if (connections.TryGetValue(n1, out (int row, int col) firstEnd) && connections.TryGetValue(n2, out (int row, int col) secondEnd))
        {
            connections.Remove(n1);
            connections.Remove(n2);
            removedConnections.Add((n1, firstEnd));
            removedConnections.Add((n2, secondEnd));
            connections[firstEnd] = secondEnd;
            connections[secondEnd] = firstEnd;
        }
        return removedConnections;
    }

    private static bool WouldLeadToInvalidState(Dictionary<(int, int), char[]> grid, int row, int col, char trace, int rowCount, int colCount, bool part2,
        Dictionary<(int row, int col), (int row, int col)> connections, int open)
    {
        if (row == 1 && col == 2)
        {

        }
        var original = grid[(row, col)];
        grid[(row, col)] = [trace];
        open--;

        var charNeighbours = GetNeighboursBasedOnChar(grid, row, col);
        if (connections.TryGetValue(charNeighbours[0], out var other) && other == charNeighbours[1] && open > 0)
        {
            grid[(row, col)] = original;
            return true;
        }
        var removed = UpdateConnections(grid, row, col, connections);

        var valid = true;
        var neighbours = GetNeighbourCoords(row, col, rowCount, colCount);
        foreach (var (r, c) in neighbours)
        {
            if (!grid.ContainsKey((r, c)))
            {
                if (!ValidNeighbours((row, col, trace), (r, c, '#')))
                {
                    valid = false;
                    break;
                }
                continue;
            }

            char[] options = grid[(r, c)];
            var reduced = options.Where(x => ValidNeighbours((row, col, trace), (r, c, x)));
            if (!reduced.Any())
            {
                valid = false;
                break;
            }

            if (reduced.Count() == 1 && options.Length > 1 && part2 && WouldLeadToInvalidState(grid, r, c, reduced.Single(), rowCount, colCount, part2, connections, open))
            {
                valid = false;
                break;
            }
        }

        grid[(row, col)] = original;

        foreach (var (a, b) in removed)
        {
            connections[a] = b;
            connections[b] = a;
        }
        connections.Remove((row, col));
        return !valid;
    }

    private static bool ValidNeighbours((int row, int col, char trace) source, (int row, int col, char trace) neighbour)
    {
        if (source.row + 1 == neighbour.row) return OpenBottomChars.Contains(source.trace) == OpenTopChars.Contains(neighbour.trace);
        if (source.row - 1 == neighbour.row) return OpenTopChars.Contains(source.trace) == OpenBottomChars.Contains(neighbour.trace);
        if (source.col + 1 == neighbour.col) return OpenRightChars.Contains(source.trace) == OpenLeftChars.Contains(neighbour.trace);
        if (source.col - 1 == neighbour.col) return OpenLeftChars.Contains(source.trace) == OpenRightChars.Contains(neighbour.trace);
        throw new Exception("Non cartesian Neighbour");
    }

    private static bool CanPlace2((char[] top, char[] bottom, char[] left, char[] right) neighbours, bool topShouldBeOpen, bool bottomShouldBeOpen, bool leftShouldBeOpen, bool rightShouldBeOpen)
    {
        var (top, bottom, left, right) = neighbours;
        return ValidNeighbour2(top, topShouldBeOpen, OpenBottomChars) &&
               ValidNeighbour2(bottom, bottomShouldBeOpen, OpenTopChars) &&
               ValidNeighbour2(left, leftShouldBeOpen, OpenRightChars) &&
               ValidNeighbour2(right, rightShouldBeOpen, OpenLeftChars);
    }

    private static bool ValidNeighbour2(char[] neighbourPossibilities, bool shouldBeOpen, char[] openChars)
    {
        return shouldBeOpen == openChars.Intersect(neighbourPossibilities).Any();
    }

    private static (int, int)[] GetNeighbourCoords(int row, int col, int rowCount, int colCount)
    {
        return [(row - 1, col), (row + 1, col), (row, col - 1), (row, col + 1)];
    }

    private static void PrintGrid2(Dictionary<(int, int), char[]> grid, int rowCount, int colCount)
    {
        Console.WriteLine();
        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < colCount; c++)
            {
                if (grid.TryGetValue((r, c), out var chars))
                {
                    if (chars.Length == 1)
                        Console.Write(chars[0]);
                    else
                        Console.Write(chars.Length);
                }

            }
            Console.WriteLine();
        }
    }

    private static Dictionary<(int row, int col), (int row, int col)> GetConnections(Dictionary<(int row, int col), char[]> grid)
    {
        var visited = new HashSet<(int row, int col)>();
        var connections = new Dictionary<(int row, int col), (int row, int col)>();
        foreach (var kv in grid)
        {
            var row = kv.Key.row;
            var col = kv.Key.col;
            if (grid[(row, col)].Length == 1 && !visited.Contains((row, col)))
            {
                var (start, end, newVisited) = BuildConnectedLineFrom(grid, row, col);
                if (newVisited.Count == 0) continue;
                visited.UnionWith(newVisited);
                connections[start] = end;
                connections[end] = start;
            }
        }

        return connections;
    }

    private static ((int row, int col), (int row, int col), List<(int row, int col)> Visited) BuildConnectedLineFrom(Dictionary<(int row, int col), char[]> grid, int row, int col)
    {
        if (grid[(row, col)].Length != 1 || grid[(row, col)].Single() == '#') return ((row, col), (row, col), []);
        var visited = new List<(int row, int col)>();
        var start = (row, col);
        var end = (row, col);
        visited.Add(start);
        visited.Add(end);
        var neighbours = GetNeighboursBasedOnChar(grid, row, col);
        var next = neighbours[0];
        while (grid[(next.row, next.col)].Length == 1) // update end
        {
            visited.Add(next);
            var selected = GetNeighboursBasedOnChar(grid, next.row, next.col).Single(x => !visited.Contains(x));
            end = next;
            next = selected;
        }

        visited.Reverse();

        next = neighbours[1];
        while (grid[(next.row, next.col)].Length == 1) // update start
        {
            visited.Add(next);
            var selected = GetNeighboursBasedOnChar(grid, next.row, next.col).Single(x => !visited.Contains(x));
            start = next;
            next = selected;
        }

        return (start, end, visited);
    }

    private static List<(int row, int col)> GetNeighboursBasedOnChar(Dictionary<(int row, int col), char[]> grid, int row, int col)
    {
        return grid[(row, col)].Single() switch
        {
            '|' => [(row - 1, col), (row + 1, col)],
            '-' => [(row, col - 1), (row, col + 1)],
            'F' => [(row, col + 1), (row + 1, col)],
            '7' => [(row + 1, col), (row, col - 1)],
            'L' => [(row - 1, col), (row, col + 1)],
            'J' => [(row, col - 1), (row - 1, col)],
            _ => throw new Exception("Unknown char")
        };
    }


    private static (Dictionary<(int, int), char[]> grid, int open) BuildGrid(List<string> inputLines)
    {
        int rows = inputLines.Count;
        int cols = inputLines[0].Length;
        var grid = new Dictionary<(int, int), char[]>();
        var open = rows * cols;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (inputLines[row][col] == '.')
                {
                    grid[(row, col)] = AllTraces;
                }
                else
                {
                    grid[(row, col)] = [inputLines[row][col]];
                    open--;
                }
            }
        }

        return (grid, open);
    }

    private static List<char> RemoveInvalidLoopsMakers(Dictionary<(int, int), char[]> grid, int row, int col, List<char> possible, int open, Dictionary<(int row, int col), List<(int row, int col)>> connectedLines)
    {
        var reducedPossible = new List<char>();
        foreach (var p in possible)
        {
            var neighbours = GetNeighboursBasedOnChar(grid, row, col);
            var line1 = connectedLines.GetValueOrDefault(neighbours[0], null);
            var line2 = connectedLines.GetValueOrDefault(neighbours[1], null);
            if (line1 != null && line1 == line2 && open > 1)
                continue;
            reducedPossible.Add(p);
        }
        return reducedPossible;
    }

    private static bool CanPlaceBasic(Dictionary<(int, int), char[]> grid, int row, int col, char trace, int rowCount, int colCount)
    {
        var neighbours = GetSingleNeighbours(grid, row, col, rowCount, colCount);

        return trace switch
        {
            '|' => CanPlace(neighbours, topShouldBeOpen: true, bottomShouldBeOpen: true, leftShouldBeOpen: false, rightShouldBeOpen: false),
            '-' => CanPlace(neighbours, topShouldBeOpen: false, bottomShouldBeOpen: false, leftShouldBeOpen: true, rightShouldBeOpen: true),
            'F' => CanPlace(neighbours, topShouldBeOpen: false, bottomShouldBeOpen: true, leftShouldBeOpen: false, rightShouldBeOpen: true),
            '7' => CanPlace(neighbours, topShouldBeOpen: false, bottomShouldBeOpen: true, leftShouldBeOpen: true, rightShouldBeOpen: false),
            'L' => CanPlace(neighbours, topShouldBeOpen: true, bottomShouldBeOpen: false, leftShouldBeOpen: false, rightShouldBeOpen: true),
            'J' => CanPlace(neighbours, topShouldBeOpen: true, bottomShouldBeOpen: false, leftShouldBeOpen: true, rightShouldBeOpen: false),
            _ => throw new ArgumentException($"Invalid character: {trace}")
        };
    }

    private static bool CanPlaceBasicPossible(Dictionary<(int, int), char[]> grid, int row, int col, char trace, int rowCount, int colCount)
    {
        var neighbours = GetNeighbourPossiblities(grid, row, col, rowCount, colCount);

        return trace switch
        {
            '|' => CanPlace2(neighbours, topShouldBeOpen: true, bottomShouldBeOpen: true, leftShouldBeOpen: false, rightShouldBeOpen: false),
            '-' => CanPlace2(neighbours, topShouldBeOpen: false, bottomShouldBeOpen: false, leftShouldBeOpen: true, rightShouldBeOpen: true),
            'F' => CanPlace2(neighbours, topShouldBeOpen: false, bottomShouldBeOpen: true, leftShouldBeOpen: false, rightShouldBeOpen: true),
            '7' => CanPlace2(neighbours, topShouldBeOpen: false, bottomShouldBeOpen: true, leftShouldBeOpen: true, rightShouldBeOpen: false),
            'L' => CanPlace2(neighbours, topShouldBeOpen: true, bottomShouldBeOpen: false, leftShouldBeOpen: false, rightShouldBeOpen: true),
            'J' => CanPlace2(neighbours, topShouldBeOpen: true, bottomShouldBeOpen: false, leftShouldBeOpen: true, rightShouldBeOpen: false),
            _ => throw new ArgumentException($"Invalid character: {trace}")
        };
    }

    private static (char top, char bottom, char left, char right) GetSingleNeighbours(Dictionary<(int, int), char[]> grid, int row, int col, int rowCount, int colCount)
    {
        char top = row > 0 ? SelectSingleOrDot(grid[(row - 1, col)]) : '#';
        char bottom = row < rowCount - 1 ? SelectSingleOrDot(grid[(row + 1, col)]) : '#';
        char left = col > 0 ? SelectSingleOrDot(grid[(row, col - 1)]) : '#';
        char right = col < colCount - 1 ? SelectSingleOrDot(grid[(row, col + 1)]) : '#';
        return (top, bottom, left, right);
    }

    private static (char[] top, char[] bottom, char[] left, char[] right) GetNeighbourPossiblities(Dictionary<(int, int), char[]> grid, int row, int col, int rowCount, int colCount)
    {
        char[] top = row > 0 ? grid[(row - 1, col)] : ['#'];
        char[] bottom = row < rowCount - 1 ? grid[(row + 1, col)] : ['#'];
        char[] left = col > 0 ? grid[(row, col - 1)] : ['#'];
        char[] right = col < colCount - 1 ? grid[(row, col + 1)] : ['#'];
        return (top, bottom, left, right);
    }

    private static char SelectSingleOrDot(char[] arr) => arr.Length == 1 ? arr[0] : '.';

    private static bool CanPlace((char top, char bottom, char left, char right) neighbours, bool topShouldBeOpen, bool bottomShouldBeOpen, bool leftShouldBeOpen, bool rightShouldBeOpen)
    {
        var (top, bottom, left, right) = neighbours;
        return ValidNeighbour(top, topShouldBeOpen, OpenBottomChars) &&
               ValidNeighbour(bottom, bottomShouldBeOpen, OpenTopChars) &&
               ValidNeighbour(left, leftShouldBeOpen, OpenRightChars) &&
               ValidNeighbour(right, rightShouldBeOpen, OpenLeftChars);
    }

    private static bool ValidNeighbour(char neighbour, bool shouldBeOpen, char[] openChars)
    {
        return neighbour == '.' || (shouldBeOpen == openChars.Contains(neighbour));
    }
}