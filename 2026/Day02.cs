namespace AoC2026;

class Day02 : BaseDay
{
    [Example(expected: 16, input: "obbvb")]
    [Example(expected: 11, input: "roygbv")]
    [Example(expected: 30, input: "vbgyor")]
    [Example(expected: 35, input: "vvvvvv")]
    [Puzzle(expected: 3880)]
    public static int Part1(string input)
    {
        const string colors = "roygbv";
        var program = ReadLines(input).Single();
        var pos = 'r';
        var ans = 0;
        foreach (var c in program)
        {
            if (pos == c) { ans += 6; continue; }
            ans += (colors.IndexOf(c) + 6 - colors.IndexOf(pos)) % 6;
            pos = c;
        }

        return ans;
    }

    [Example(expected: 32, input: "rybryb")]
    [Example(expected: 33, input: "vrvbvg")]
    [Example(expected: 55, input: "groovyyoyo")]
    [Example(expected: 103, input: "roygbvroygbvroygbv")]
    [Puzzle(expected: 6391)]
    public static int Part2(string input)
    {
        const string colors = "rvbgyo";
        var instructionCounts = ReadLines(input).Single().ToCharArray().GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        var ans = 0;
        var nextIndex = 0;

        foreach (var c in colors)
        {
            var next = colors[nextIndex];
            if (next == c)
            {
                ans += instructionCounts[next] * 6;
                instructionCounts.Remove(next);
            }
            var tussenStap = 6;
            while (!instructionCounts.ContainsKey(next))
            {
                nextIndex++;
                if (nextIndex >= colors.Length) return ans;
                next = colors[nextIndex];
                tussenStap--;
            }
            ans += tussenStap;
            instructionCounts[next]--;
        }
        return -1;
    }
}