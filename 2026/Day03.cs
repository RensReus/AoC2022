namespace AoC2026;

class Day03 : BaseDay
{
    [Example(expected: 1, input: "#...#\n.....\n.....\n.....\n#...#")]
    [Example(expected: 2, input: "#...#\n.....\n..#.#\n.....\n#.#.#")]
    [Example(expected: 30, input: "#####\n#####\n#####\n#####\n#####")]
    [Example(expected: 1, input: "#.###\n.##.#\n##.##\n.#.#.\n.##.#")]
    [Puzzle(expected: 336)]
    public static int Part1(string input)
    {
        var lines = ReadLines(input);
        var ans = 0;
        for (var row = 0; row < lines.Count; row++)
        {
            for (var col = 0; col < lines[row].Length; col++)
            {
                if (lines[row][col] == '#') ans += CountSquares(col, row, lines);
            }
        }

        return ans;
    }

    public static int CountSquares(int col, int row, List<string> lines)
    {
        var squares = 0;
        var colMatches = lines[row].ToCharArray().Select((c, i) => (c, i)).Where(item => item.c == '#' && item.i > col).Select(item => item.i);
        var rowMatches = lines.Select(l => l[col]).Select((c, i) => (c, i)).Where(item => item.c == '#' && item.i > row).Select(item => item.i);
        foreach (var row1 in rowMatches)
        {
            foreach (var col1 in colMatches)
            {
                if (lines[row1][col1] == '#' && col1 - col == row1 - row)
                {
                    squares++;
                }
            }
        }

        return squares;
    }

    [Example(expected: 1, input: "#...#\n.....\n.....\n.....\n#...#")]
    [Example(expected: 1, input: ".#...\n....#\n.....\n#....\n...#.")]
    [Example(expected: 1, input: "..#..\n.....\n#...#\n.....\n..#..")]
    [Puzzle(expected: 1548)]
    public static int Part2(string input)
    {
        var lines = ReadLines(input);
        var ans = 0;
        for (var row = 0; row < lines.Count; row++)
        {
            for (var col = 0; col < lines[row].Length; col++)
            {
                if (lines[row][col] == '#') ans += CountRuiten(col, row, lines);
            }
        }

        return ans;
    }

    private static int CountRuiten(int col, int row, List<string> lines)
    {
        var ruiten = 0;
        var candidates = new List<(int, int)>();
        for (var r = row; r < lines.Count; r++)
            for (var c = col + 1; c < lines[r].Length; c++)
                if (lines[r][c] == '#') candidates.Add((c, r));

        foreach (var (c, r) in candidates)
        {
            var (deltaC, deltaR) = (c - col, r - row);
            // nog 2x transpose en stappen checken
            var third = (col: c - deltaR, row: r + deltaC);
            var fourth = (col: third.col - deltaC, row: third.row - deltaR);
            if (third.row < lines.Count && fourth.col >= 0 &&
                lines[fourth.row][fourth.col] == '#' && lines[third.row][third.col] == '#') ruiten++;
        }
        return ruiten;
    }
}