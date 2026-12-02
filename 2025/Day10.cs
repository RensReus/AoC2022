using System.Numerics;

namespace AoC2025;

readonly record struct Button(int[] targetIndices, int id);

readonly record struct RestrictionIndex(Button[] Buttons, RestrictionType Type);

internal enum RestrictionType
{
    Min,
    Max,
    Exact
}


class MyFancyDict
{
    // leftButtons = rightButton + offset
    private Dictionary<int, IEnumerable<int>> LeftSingleToKeys = [];
    private Dictionary<int, IEnumerable<int>> RightToKey = [];
    private Dictionary<int, (int, int)> Actual = [];

    internal void AddOrUpdate(int leftButtons, (int rightButton, int newVal) value)
    {
        var leftButtonsText = string.Join(" + ", Indices(leftButtons).Select(i => (char)('a' + i)));
        var rightText = (char)('a' + Indices(value.rightButton).First());
        var offsetText = value.newVal.ToString();
        // if (RightToKey.TryGetValue(value.rightButton, out var existing))
        // {
        //     var existingText = string.Join(" + ", Indices(existing).Select(i => (char)('a' + i)));
        //     var existingValue = Actual[existing];
        //     var existingRight = (char)('a' + Indices(existingValue.Item1).First());
        //     var errorText = $"New: {leftButtonsText} = {rightText} + {offsetText}, Old: {existingText} = {existingRight} + {existingValue.Item2}";
        //     if (existing != leftButtons) throw new Exception(errorText);
        // }
        if (!RightToKey.ContainsKey(value.rightButton)) RightToKey[value.rightButton] = [];
        RightToKey[value.rightButton] = RightToKey[value.rightButton].Append(leftButtons);

        if (Actual.TryGetValue(leftButtons, out var v))
        {
            var existingRight = (char)('a' + Indices(v.Item1).First());

            var errorText = $"New: {leftButtonsText} = {rightText} + {offsetText}, Old: {leftButtonsText} = {existingRight} + {v.Item2}";
            // continue;
            if (v.Item1 != value.rightButton)
            {

            }
            //  throw new Exception(errorText);
        }

        Actual[leftButtons] = (value.rightButton, value.newVal);
        foreach (var b in Indices(leftButtons))
        {
            if (!LeftSingleToKeys.ContainsKey(b))
            {
                LeftSingleToKeys[b] = [];
            }
            LeftSingleToKeys[b] = LeftSingleToKeys[b].Append(leftButtons);
        }
    }

    internal IEnumerable<(int, (int, int))> All() => Actual.Select(kv => (kv.Key, kv.Value));

    private static IEnumerable<int> Indices(int mask)
    {
        for (; mask != 0; mask &= mask - 1)
            yield return BitOperations.TrailingZeroCount(mask);
    }
}

class Day10 : BaseDay
{
    // [Example(expected: 77777777, input: "[##..#.##..] (0,1,2,4,5,6,8,9) (3,5,6,7,8) (0,1,2,6,7,8,9) (2,8) (4,6,7,9) (0,1,2,5,6,8,9) (0,1,4,7,8,9) (2,4,5) (0,1,2,3,4,6,7,8) (1,2,4,5,6,9) {60,69,66,12,74,41,76,59,77,81}")]
    // [Example(expected: 66666, input: "[#..###.#] (0,2,3,6,7) (0,2,6,7) (0,1,4,6) (3,7) (2,3,5,7) (1,3,4) (2,4,6) {28,36,163,27,180,11,172,19}")]
    // [Example(expected: 33, input: "[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}\n[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}\n[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}")]
    [Example(expected: 222, input: "[#.#####.##] (3,4) (0,1,3,4,5,7,8,9) (1,2,3,4,5,6,7,9) (0,1,2,3,7) (0,1,2,3,5,7,8,9) (0,1,2,3,5,6,7,9) (0,1,3,4,6) (0,4,5,6,7,8,9) (1,3,4,9) (0,3,5,6,7,8) (1,2,3,4,7,8) {51,83,66,96,74,54,52,81,36,64}")]
    [Example(expected: 555, input: "[#.....####] (6) (5,7,8) (0,1,3,4,9) (0,2,4,5,6,9) (1,2,8) (0,4,5,7) (4,6) (0,2,3,7,8,9) (1,5,6,9) (0,2,3) (0,2,3,4,6,7,8,9) (3,4,8) {57,31,44,54,68,54,52,48,62,47}")]
    // [Puzzle(expected: 1111111)]
    public static int Part2(string input)
    {
        var lines = ReadLines(input).ToList();
        var ans = 0;

        foreach (var line in lines)
        {
            var (buttons, targets) = ParseLine2(line);
            var initalTargets = targets.ToList();

            var (clicks, _) = SlimOplossen(buttons, targets);

            var solved = targets.All(t => t == 0);
            if (solved)
            {
                ans += clicks;
                continue;
            }

            var (openRules, kettingRegels) = DetermineBruteForceRules(buttons, targets);
            (openRules, kettingRegels, var activeButtons) = BuildActiveButtons(buttons, kettingRegels, openRules);
            PrintRules(openRules, kettingRegels);
            var knownStates = new Dictionary<int[], int> { [targets] = clicks };
            var timeLimit = TimeSpan.FromSeconds(10);
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            BruteForce(buttons, targets, activeButtons, kettingRegels, openRules, clicks, knownStates, timeLimit, stopwatch);
        }

        return ans;
    }

    private static (MyFancyDict, Dictionary<int, int[]>, List<Button>) BuildActiveButtons(List<Button> buttons, Dictionary<int, int[]> kettingRegels, MyFancyDict openRules)
    {
        var activeButtons = new List<Button>(buttons);
        // vind alle wederzijdse entries in zeroes
        // verwijder dan 1 van de 2 uit activebuttons
        // alles uit kettingRegels van verwijderde komt bij de andere
        // vervang de verwijderde button door een andere in kettingRegels

        // deze niet
        // vervang de verwijderde button door een andere in openrules, als er dan rules zijn met 2xh, die kan ik niet opslaan, maar boeit ook niet want pas als er iets op 0 komt doe ik hier wat mee

        // sorteer active buttons zodat er zoveel mogelijk cascades zijn en grotere buttons eerst
        return (openRules, kettingRegels, activeButtons);
    }

    private static void PrintRules(MyFancyDict rules, Dictionary<int, int[]> kettingRegels)
    {
        Console.WriteLine("Rules:");
        foreach (var r in rules.All().OrderBy(r => r.Item2.Item2))
        {
            PrintFancyDictEntry(r);
        }
        Console.WriteLine("KettingRegels:");
        foreach (var z in kettingRegels)
        {
            Console.WriteLine($"{(char)(z.Key + 'a')} -> {string.Join(",", z.Value.Select(v => (char)(Indices(v).First() + 'a')).Distinct().OrderBy(v => v))}");
        }
    }

    private static void PrintFancyDictEntry((int, (int, int)) r)
    {
        var leftKeys = r.Item1;
        var buttonsEquation = string.Join(" + ", Indices(r.Item1).Select(i => (char)('a' + i)));
        var right = string.Join(" + ", Indices(r.Item2.Item1).Select(i => (char)('a' + i)));
        var offset = r.Item2.Item2;
        Console.WriteLine($"{buttonsEquation} = {right} + {offset}");
    }

    private static int BruteForce(
        List<Button> buttons, int[] targets, List<Button> activeButtons, Dictionary<int, int[]> kettingRegels, MyFancyDict openRules, int clicks, Dictionary<int[], int> knownStates,
        TimeSpan timeLimit, System.Diagnostics.Stopwatch stopwatch)
    {
        if (stopwatch.Elapsed > timeLimit) return -1;
        foreach (var b in activeButtons)
        {
            var output = ApplyButton(targets, b, clicks, knownStates, activeButtons);
            if (!output.valid) continue;
            if (output.complete) return clicks;

            // en nu ketting regels toepassen
            var kettingButtonsToApply = kettingRegels[b.id].ToList();
            while (kettingButtonsToApply.Count > 0)
            {
                // gewoon apply de kettingregel button
                var k = kettingButtonsToApply[0];
                kettingButtonsToApply.RemoveAt(0);
                output = ApplyButton(targets, buttons[k], clicks, knownStates, activeButtons);
                if (!output.valid) break;
                kettingButtonsToApply.AddRange(kettingRegels[k]);
            }
            if (output.complete) return clicks;

        }

        return -1;
    }

    private static List<Button> UpdateActiveButtons(List<Button> activeButtons, List<int> newZeroTargets)
    {
        if (newZeroTargets.Count == 0) return activeButtons;
        return activeButtons.Where(b => !newZeroTargets.Any(z => b.targetIndices.Contains(z))).ToList();
    }

    private static (int[] targets, int[] newZeroes, List<Button> newActive, bool valid, bool complete) ApplyButton(int[] targets, Button b, int clicks, Dictionary<int[], int> knownStates, List<Button> activeButtons)
    {
        var newTargets = (int[])targets.Clone();
        var newZeroTargets = new List<int>();
        foreach (var t in b.targetIndices)
        {
            newTargets[t]--;
            if (newTargets[t] == 0) newZeroTargets.Add(t);
        }

        var newClicks = clicks + 1;

        if (newTargets.All(v => v == 0)) return (newTargets, newZeroTargets.ToArray(), activeButtons, true, true);
        if (knownStates.TryGetValue(newTargets, out var knownClicks) && knownClicks <= newClicks) return ([], [], [], false, false);
        var newActiveButtons = UpdateActiveButtons(activeButtons, newZeroTargets); // TODO herbepaling restrictions?
        // TODO update MyFancyDict en en return extra kettingregels indien nodig, ook bij de nieuwe ketting regels opletten of het nog tot circulaire opties leidt

        if (newActiveButtons.Count == 0) return ([], [], [], false, false);
        knownStates[newTargets] = newClicks;
        return (newTargets, newZeroTargets.ToArray(), newActiveButtons, true, false);

    }

    private static (MyFancyDict, Dictionary<int, int[]>) DetermineBruteForceRules(List<Button> buttons, int[] targets)
    {
        var restrictions = ConvertToRestrictions(buttons, targets);
        return DetermineBruteForceRules2(restrictions);
    }

    private static (MyFancyDict, Dictionary<int, int[]>) DetermineBruteForceRules2(Dictionary<int, (int Clicks, RestrictionType Type)> restrictions)
    {
        // misschien moet ik dit mergen met de determine requirements logica
        var rules = new MyFancyDict();
        var zeroes = new Dictionary<int, int[]>();

        foreach (var r1 in restrictions)
        {
            foreach (var r2 in restrictions)
            {
                if (r1.Key == r2.Key) continue;
                var intersect = r1.Key & r2.Key;

                if (int.PopCount(r1.Key - intersect) is 1 or 2)
                {
                    var rightButton = r1.Key & ~r2.Key;
                    var newVal = r2.Value.Clicks - r1.Value.Clicks;
                    var leftButtons = r2.Key & ~intersect;
                    if (newVal == 0 && int.PopCount(rightButton) == 1)
                    {
                        var leftButtonsArray = Indices(leftButtons);
                        foreach (var leftButton in leftButtonsArray)
                        {
                            zeroes[leftButton] = zeroes.GetValueOrDefault(leftButton, []).Append(rightButton).Distinct().ToArray();
                        }
                    }
                    else
                    {
                        ExtraPrint(rightButton, leftButtons, newVal, r1, r2);
                        rules.AddOrUpdate(leftButtons, (rightButton, newVal));
                    }
                }
            }
        }

        return (rules, zeroes);
    }

    private static void ExtraPrint(int rightButton, int leftButtons, int newVal, KeyValuePair<int, (int Clicks, RestrictionType Type)> r1, KeyValuePair<int, (int Clicks, RestrictionType Type)> r2)
    {
        var rightText = string.Join(" + ", Indices(rightButton).Select(i => (char)('a' + i)));
        var leftText = string.Join(" + ", Indices(leftButtons).Select(i => (char)('a' + i)));

        if (rightText is "g + h" or "d + e" or "i + j" && newVal <= 0)
        {
            Console.WriteLine(newVal + " Special case: " + rightText);
            // dit zijn eigenlijk gewoon nieuwe min restricties
            // bv g + h moet minimaal 6 zijn maar omdat ik weet dat die gelijk zijn zijn die dus beide min 3

            PrintFancyDictEntry((leftButtons, (rightButton, newVal)));
            Console.WriteLine("Source");
            PrintExactRestriction(r1);
            PrintExactRestriction(r2);

        }
    }

    private static int ButtonsMask(IEnumerable<Button> buttons) => buttons.Aggregate(0, (acc, b) => acc | (1 << b.id));

    private static Button ButtonFromMask(IEnumerable<Button> buttons, int key)
    {
        return buttons.First(b => (1 << b.id) == key);
    }

    public static IEnumerable<int> Indices(int mask)
    {
        for (; mask != 0; mask &= mask - 1)
            yield return BitOperations.TrailingZeroCount(mask);
    }

    private static (int clicks, bool valid) SlimOplossen(List<Button> buttons, int[] targets)
    {
        var clicks = 0;
        var initialTargets = targets.ToList();
        var restrictions = new Dictionary<int, (int Clicks, RestrictionType Type)>();
        while (true)
        {
            restrictions = ConvertToRestrictions(buttons, targets);
            clicks += ApplySingleRestrictions(restrictions, ref targets, ref buttons);

            if (targets.Any(t => t < 0)) { return (-1, false); }

            if (targets.SequenceEqual(initialTargets))
            {
                PrintExactRestrictions(restrictions, targets);
                return (clicks, true);
            }

            initialTargets = targets.ToList();
        }
    }

    private static void PrintExactRestrictions(IEnumerable<KeyValuePair<int, (int Clicks, RestrictionType Type)>> enumerable, int[] targets)
    {
        Console.WriteLine("Targets: " + string.Join(", ", targets));
        foreach (var kvp in enumerable.OrderBy(k => k.Value.Clicks).ThenBy(k => int.PopCount(k.Key)))
        {
            PrintExactRestriction(kvp);
        }
    }

    private static void PrintExactRestriction(KeyValuePair<int, (int Clicks, RestrictionType Type)> kvp)
    {
        var buttonsEquation = string.Join(" + ", Indices(kvp.Key).Select(i => (char)('a' + i)));
        Console.WriteLine($"{kvp.Value.Clicks} = {buttonsEquation}");
    }

    private static int ApplySingleRestrictions(Dictionary<int, (int Clicks, RestrictionType Type)> restrictions, ref int[] targets, ref List<Button> buttons)
    {
        var clicks = 0;
        // find all restrictions that have only one button associated with them
        var singleButtonRestrictions = restrictions.Where(kvp => int.PopCount(kvp.Key) == 1).ToList();
        foreach (var kvp in singleButtonRestrictions)
        {
            var button = ButtonFromMask(buttons, kvp.Key);
            var restriction = kvp.Value;

            foreach (var targetIndex in button.targetIndices)
            {
                targets[targetIndex] -= restriction.Clicks;
            }
            clicks += restriction.Clicks;

            if (kvp.Value.Type is RestrictionType.Exact)
            {
                buttons.Remove(button);
            }
        }
        return clicks;
    }

    private static Dictionary<int, (int Clicks, RestrictionType Type)> ConvertToRestrictions(List<Button> buttons, int[] targets)
    {
        var restrictions = new Dictionary<int, (int Clicks, RestrictionType Type)>();
        // 
        foreach (var (targetValue, targetIndex) in targets.Select((t, i) => (t, i)))
        {
            if (targetValue == 0) continue;
            var key = ButtonsMask(buttons.Where(b => b.targetIndices.Contains(targetIndex)));
            restrictions[key] = (targetValue, RestrictionType.Exact);
        }

        AddExtraExactRestrictions(restrictions);
        AddMinRestrictions(restrictions);

        return restrictions;
    }

    private static void AddMinRestrictions(Dictionary<int, (int Clicks, RestrictionType Type)> restrictions)
    {
        var minRestrictions = new Dictionary<int, (int Clicks, RestrictionType Type)>();
        foreach (var r in restrictions)
        {
            foreach (var r2 in restrictions)
            {
                if (r.Key == r2.Key) continue;
                var intersect = r.Key & r2.Key;

                if (int.PopCount(r.Key - intersect) == 1 && r.Value.Clicks - r2.Value.Clicks > 0)
                {
                    var newKey = r.Key & ~r2.Key;
                    var newVal = r.Value.Clicks - r2.Value.Clicks;
                    if (!minRestrictions.TryGetValue(newKey, out var existing) || (existing.Type == RestrictionType.Min && existing.Clicks < newVal))
                    {
                        minRestrictions[newKey] = (newVal, RestrictionType.Min);
                    }
                }
            }
        }
        foreach (var item in minRestrictions)
        {
            restrictions[item.Key] = item.Value;
        }
    }

    private static void AddExtraExactRestrictions(Dictionary<int, (int Clicks, RestrictionType Type)> restrictions)
    {
        var added = true;
        while (added)
        {
            var extraRestrictions = new Dictionary<int, (int Clicks, RestrictionType Type)>();
            foreach (var r1 in restrictions)
            {
                if (r1.Value.Type is RestrictionType.Exact)
                {
                    foreach (var r2 in restrictions)
                    {
                        if (IsSupersetOf(r1.Key, r2.Key))
                        {
                            var newRestrictionValue = r1.Value.Clicks - r2.Value.Clicks;
                            var newRestrictionKey = (int)(r1.Key ^ r2.Key);
                            if (newRestrictionValue <= 0)
                            {
                                throw new Exception($"negative value: {newRestrictionValue} for {newRestrictionKey}");
                            }
                            if (extraRestrictions.TryGetValue(newRestrictionKey, out var existingValue))
                            {
                                newRestrictionValue = Math.Max(existingValue.Clicks, newRestrictionValue);
                                extraRestrictions[newRestrictionKey] = (newRestrictionValue, RestrictionType.Exact);
                            }
                            else if (!restrictions.ContainsKey(newRestrictionKey))
                            {
                                extraRestrictions[newRestrictionKey] = (newRestrictionValue, RestrictionType.Exact);
                            }
                        }
                    }
                }
            }

            foreach (var r in extraRestrictions)
            {
                restrictions[r.Key] = r.Value;
            }

            added = extraRestrictions.Count > 0;
        }
    }

    private static bool IsSupersetOf(int set1, int set2)
    {
        return (set1 & set2) == set2 && set1 != set2;
    }

    // private static (int, Ints) ApplyButton(
    //     FullState state,
    //     Button button,
    //     int ans, Dictionary<Ints, int> knownStates, Dictionary<int, List<FullState>> nextStates, List<BruteForceRule> bruteForceRules)
    // {
    //     var newTargets = new Ints(state.Targets.Values.ToArray());
    //     foreach (var i in button.targetIndices)
    //     {
    //         newTargets.Values[i]--;
    //     }

    //     if (newTargets.Values.All(v => v == 0)) return (ans, newTargets);
    //     if (newTargets.Values.Any(v => v < 0)) continue;
    //     if (knownStates.TryGetValue(newTargets, out var existingPresses) && existingPresses <= ans) continue;

    //     // identify required additional presses for this state
    //     var requiredAdditionalPresses = GetRequiredAdditionalPresses(button, bruteForceRules);


    //     knownStates[newTargets] = ans;
    //     // var (_, valid) = SlimOplossen(buttons.Select(b => new Button(b.Id, b.targetIndices, b.printId)).ToList(), newState.Values.ToArray());
    //     // if (!valid)
    //     // {
    //     //     Console.WriteLine($"Invalid: {ans} {index}");
    //     // }
    //     nextStates.Add(newTargets);
    // }

    private static (List<Button> buttons, int[] targets) ParseLine2(string line)
    {
        var groups = Regex.Match(line, @"\[(.*)\] (.*) {(.*)}").Groups;

        var buttons = groups[2].Value.Split().Select((x, i) => new Button(x[1..^1].Split(',').Select(int.Parse).ToArray(), i)).ToList();

        var targets = groups[3].Value.Split(',').Select(int.Parse).ToArray();

        return (buttons, targets);
    }
}