namespace AoC2026;

class Day01 : BaseDay
{
    [Example(expected: 186276, input: "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76")]
    [Puzzle(expected: 392977760)]
    public static int Part1(string input)
    {
        return ReadLines(input)
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .Aggregate(1, (result, value) => result * value.Key);
    }

    [Example(expected: 193050, input: "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76")]
    [Puzzle(expected: 93999312)]
    public static int Part2(string input)
    {
        return ReadLines(input)
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3)
            .Aggregate(1, (result, value) => result * value.Key);
    }
}