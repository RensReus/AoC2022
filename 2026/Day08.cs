namespace AoC2026;

class Day08 : BaseDay
{
    [Example(expected: "dceacbed", input: "Seed: abcde\nPassword start: 60\nPassword length: 8")]
    [Puzzle(expected: "gngnvpfmrjnvgjpf")]
    public static string Part1(string input)
    {
        return FindPassword(input, 0);
    }

    [Example(expected: "edebcaac", input: "Seed: abcde\nPassword start: 60\nPassword length: 8")]
    [Puzzle(expected: "vmfpmrjnvpfgmrjn")]
    public static string Part2(string input)
    {
        return FindPassword(input, 100000000000000);
    }

    private static string FindPassword(string input, long offset)
    {
        var lines = ReadLines(input);
        var seed = lines[0].Split(": ")[1];
        var start = long.Parse(lines[1].Split(": ")[1]) + offset;
        var len = int.Parse(lines[2].Split(": ")[1]);

        var ans = "";
        for (long j = start - 1; j < start - 1 + len; j++)
        {
            var idx = FindSeedIndex(j, seed.Length);
            ans += seed[idx];
        }

        return ans;
    }

    private static int FindSeedIndex(long pos_string, int seedLength)
    {
        while (pos_string >= seedLength)
        {
            var pos_generated = pos_string - seedLength;

            var (a, b, c) = (1, 1, -2 * pos_generated - 1);
            var disc = b * b - 4 * a * c;
            var n = (-b + Math.Sqrt(disc)) / (2 * a);

            var block = (long)Math.Ceiling(n);
            var prevBlock = block - 1;

            var blockFirst_string = prevBlock * (prevBlock + 1) / 2 + seedLength;
            var pos_block = pos_string - blockFirst_string;

            var blockSourceFirst_string = block - 1;
            var blockSourceLast_string = blockSourceFirst_string + block - 1;

            pos_string = blockSourceLast_string - pos_block;
        }
        return (int)pos_string;
    }
}