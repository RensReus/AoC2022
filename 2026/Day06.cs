namespace AoC2026;

class Day06 : BaseDay
{
    [Example(expected: 6, input: "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3")]
    [Puzzle(expected: 1562)]
    public static int Part1(string input)
    {
        var lines = ReadLines(input).Select(ParseConnection);
        var connections = BuildConnectionsDict(lines);

        return FindCenter(connections);
    }

    private static int FindCenter(Dictionary<int, HashSet<int>> connections)
    {
        var prev = connections.First(x => x.Value.Count == 2);
        var gridSize = (int)Math.Sqrt(connections.Count);
        var center = gridSize / 2;

        for (var i = 0; i < center; i++)
        {
            var prevConn = prev.Value;
            var nextKey = connections[prevConn.First()].Intersect(connections[prevConn.Last()]).Single(key => key != prev.Key);
            var nextValues = connections[nextKey].Except(prev.Value).ToHashSet();
            prev = new KeyValuePair<int, HashSet<int>>(nextKey, nextValues);
        }

        return prev.Key;
    }

    private static (int, int)[] ParseConnection(string line)
    {
        var source = int.Parse(line.Split('-')[0]);
        var targets = line.Split('-')[1].Split(',').Select(int.Parse);
        var list = new List<(int, int)>();
        foreach (var target in targets)
        {
            list.Add((source, target));
        }
        return list.ToArray();
    }

    private static Dictionary<int, HashSet<int>> BuildConnectionsDict(IEnumerable<(int, int)[]> lines)
    {
        var dict = new Dictionary<int, HashSet<int>>();
        foreach (var line in lines)
        {
            foreach (var (src, tgt) in line)
            {
                if (!dict.ContainsKey(src)) dict[src] = [];
                dict[src].Add(tgt);
                if (!dict.ContainsKey(tgt)) dict[tgt] = [];
                dict[tgt].Add(src);
            }
        }
        return dict;
    }

    [Example(expected: "12,22", input: "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3")]
    [Puzzle(expected: "33,38")]
    public static string Part2(string input)
    {
        var lines = ReadLines(input).Select(ParseConnection);
        var connections = BuildConnectionsDict(lines);

        var (fixedPoints, target) = GetFixedPoints(input.Length < 100);
        var grid = BuildGrid(connections);

        return FindCoords(grid, fixedPoints, target);
    }

    private static string FindCoords(int[,] grid, (int, (int, int))[] fixedPoints, int target)
    {
        var one = (0, 0);
        var two = (0, 0);
        var three = (0, 0);
        var targetCoords = (0, 0);
        for (var i = 0; i < grid.GetLength(0); i++)
        {
            for (var j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] == target) targetCoords = (i, j);
                if (grid[i, j] == 1) one = (i, j);
                if (grid[i, j] == 2) two = (i, j);
                if (grid[i, j] == 3) three = (i, j);
            }
        }
        var gridSize = grid.GetLength(0);

        for (var rot = 0; rot < 4; rot++)
        {
            for (var flip = 0; flip < 2; flip++)
            {
                var (result, valid) = ValidOrientation(one, two, three, fixedPoints, rot, flip == 1, gridSize, targetCoords);
                if (valid)
                {
                    return result;
                }
            }
        }

        return "fail";
    }

    private static (string, bool) ValidOrientation((int, int) one, (int, int) two, (int, int) three, (int, (int, int))[] fixedPoints, int rot, bool flip, int gridSize, (int, int) targetCoords)
    {
        var oneFixed = fixedPoints.First(x => x.Item1 == 1).Item2;
        var twoFixed = fixedPoints.First(x => x.Item1 == 2).Item2;
        var threeFixed = fixedPoints.First(x => x.Item1 == 3).Item2;

        one = FlipAndRotate(one, gridSize, rot, flip);
        two = FlipAndRotate(two, gridSize, rot, flip);
        three = FlipAndRotate(three, gridSize, rot, flip);
        targetCoords = FlipAndRotate(targetCoords, gridSize, rot, flip);

        var twoMinusOne = (two.Item1 - one.Item1, two.Item2 - one.Item2);
        var twoMinusOneFixed = (twoFixed.Item1 - oneFixed.Item1, twoFixed.Item2 - oneFixed.Item2);
        if (twoMinusOne != twoMinusOneFixed) return ("", false);

        var threeMinusOne = (three.Item1 - one.Item1, three.Item2 - one.Item2);
        var threeMinusOneFixed = (threeFixed.Item1 - oneFixed.Item1, threeFixed.Item2 - oneFixed.Item2);
        if (threeMinusOne != threeMinusOneFixed) return ("", false);

        var twoMinusThree = (two.Item1 - three.Item1, two.Item2 - three.Item2);
        var twoMinusThreeFixed = (twoFixed.Item1 - threeFixed.Item1, twoFixed.Item2 - threeFixed.Item2);
        if (twoMinusThree != twoMinusThreeFixed) return ("", false);

        var targetsMinusOne = (targetCoords.Item1 - one.Item1, targetCoords.Item2 - one.Item2);
        var shiftedTargets = (targetsMinusOne.Item1 + oneFixed.Item1, targetsMinusOne.Item2 + oneFixed.Item2);
        return ($"{shiftedTargets.Item1},{shiftedTargets.Item2}", true);
    }

    private static (int, int) FlipAndRotate((int, int) coords, int gridSize, int rot, bool flip)
    {
        if (flip) coords = (gridSize - 1 - coords.Item1, coords.Item2);
        return Rotate(coords, rot);
    }

    private static (int, int) Rotate((int, int) coords, int rot)
    {
        var x = coords.Item1;
        var y = coords.Item2;
        for (var i = 0; i < rot; i++)
            (x, y) = (y, -x);
        return (x, y);
    }

    private static ((int, (int, int))[] fixedPoints, int target) GetFixedPoints(bool isExample)
    {
        if (isExample)
        {
            var oneExample = (1, (11, 20));
            var twoExample = (2, (10, 22));
            var threeExample = (3, (12, 20));
            return (new[] { oneExample, twoExample, threeExample }, 7);
        }

        var one = (1, (47, 30));
        var two = (2, (29, 59));
        var three = (3, (56, 35));
        return (new[] { one, two, three }, 2026);
    }

    private static int[,] BuildGrid(Dictionary<int, HashSet<int>> connections)
    {
        var gridSize = (int)Math.Sqrt(connections.Count);
        var grid = new int[gridSize, gridSize];

        // Build startSquare
        var corner = connections.First(x => x.Value.Count == 2);
        grid[0, 0] = corner.Key;

        var diagonal = connections.First(x => x.Key != corner.Key && x.Value.Intersect(corner.Value).Count() == 2);
        connections[diagonal.Key] = connections[diagonal.Key].Except(corner.Value).ToHashSet();
        grid[1, 1] = diagonal.Key;

        var side1 = corner.Value.First();
        connections[side1].Remove(corner.Key);
        connections[side1].Remove(diagonal.Key);
        grid[0, 1] = side1;

        var side2 = corner.Value.Last();
        connections[side2].Remove(corner.Key);
        connections[side2].Remove(diagonal.Key);
        grid[1, 0] = side2;

        // build first two rows
        for (var col = 2; col < gridSize; col++)
        {
            var left = grid[0, col - 1];
            var row0Key = connections[left].Single();
            var row0Connections = connections[row0Key];
            grid[0, col] = row0Key;
            row0Connections.Remove(left);

            var leftDown = grid[1, col - 1];
            var row1Key = connections[leftDown].Intersect(row0Connections).Single();
            grid[1, col] = row1Key;
            row0Connections.Remove(row1Key);
            connections[row0Key] = row0Connections;
            connections[row1Key].Remove(row0Key);
            connections[row1Key].Remove(leftDown);
            connections[leftDown].Remove(row1Key);
        }

        // build remaining rows, kan alles zo?
        for (var row = 2; row < gridSize; row++)
        {
            for (var col = 0; col < gridSize; col++)
            {
                var above = grid[row - 1, col];
                var key = connections[above].Single();
                grid[row, col] = key;
                connections[key].Remove(above);
                if (col > 0)
                {
                    var left = grid[row, col - 1];
                    connections[key].Remove(left);
                    connections[left].Remove(key);
                }
            }
        }

        return grid;
    }
}