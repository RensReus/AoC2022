
// namespace AoC2025;


// // readonly record struct Ints(int[] Values)
// // {
// //     public bool Equals(Ints other) => Values.SequenceEqual(other.Values);
// //     public int Length => Values.Length;
// //     public override int GetHashCode()
// //     {
// //         var hash = new HashCode();
// //         foreach (var value in Values) { hash.Add(value); }
// //         return hash.ToHashCode();
// //     }
// // }

// class Day10NewOld : BaseDay
// {
//     [Example(expected: 77777777, input: "[##..#.##..] (0,1,2,4,5,6,8,9) (3,5,6,7,8) (0,1,2,6,7,8,9) (2,8) (4,6,7,9) (0,1,2,5,6,8,9) (0,1,4,7,8,9) (2,4,5) (0,1,2,3,4,6,7,8) (1,2,4,5,6,9) {60,69,66,12,74,41,76,59,77,81}")]
//     [Puzzle(expected: 1111111)]
//     public static int Part2(string input)
//     {
//         var lines = ReadLines(input).ToList();
//         var ans = 0;

//         foreach (var line in lines)
//         {
//             var (buttons, targets) = ParseLine2(line);
//             foreach (var button in buttons)
//             {
//                 var max = targets.Where((t, i) => button.Contains(i)).Min();
//                 Console.WriteLine($"Button {string.Join(",", button)} Max: {max}");
//             }
//             // ans += FindLeastPresses(buttons, targets, []);
//         }

//         return ans;
//     }

//     private static int FindLeastPresses(Dictionary<int, Button> buttons, int[] targets, HashSet<(Ints buttons, int times)> restrictions)
//     {
//         (buttons, targets, restrictions, var isValid) = Simplify(buttons, targets, restrictions);
//         if (!isValid) return -1;

//         if (targets.All(t => t == 0))
//         {
//             return buttons.Values.Sum(b => b.TimesPressed);
//         }

//         // get buttons met maximum (en minimum) pak de grootste button en probeer alles van max tot min


//         return -1;
//     }

//     private static (Dictionary<int, Button>, int[], HashSet<(Ints buttons, int times)>, bool) Simplify(Dictionary<int, Button> buttons, int[] targets, HashSet<(Ints buttons, int times)> restrictions)
//     {
//         while (true)
//         {
//             restrictions = UpdateBasedOnTargets(buttons, targets, restrictions);

//             if (!ValidRestrictions(restrictions)) return (buttons, targets, restrictions, false); // is dit nodig?

//             if (restrictions.Any(r => r.buttons.Length == 1))
//             {
//                 (buttons, targets, restrictions) = ApplySingleButtonRestrictions(buttons, targets, restrictions);
//                 continue;
//             }

//             if (restrictions.Any(r => r.times == 0))
//             {
//                 (buttons, restrictions) = ApplyZeroTargetRestrictions(buttons, restrictions);
//                 continue;
//             }

//             // en hier het restriction speelt met zichzelf feest
//             // TODO morgen
//             break;
//         }

//         return (buttons, targets, restrictions, IsValid(buttons, targets, restrictions));
//     }

//     private static HashSet<(Ints, int)> UpdateBasedOnTargets(Dictionary<int, Button> buttons, int[] targets, HashSet<(Ints, int)> restrictions)
//     {
//         foreach (var target in targets)
//         {
//             var buttonKeys = buttons.Where(x => x.Value.Targets.Contains(target) && x.Value.Active).Select(x => x.Key).ToArray();
//             if (buttonKeys.Length == 0 && target == 0) continue;
//             restrictions.Add((new Ints(buttonKeys), target));
//         }
//         return restrictions;
//     }

//     private static (Dictionary<int, Button> buttons, int[] targets, HashSet<(Ints buttons, int times)> restrictions) ApplySingleButtonRestrictions(Dictionary<int, Button> buttons, int[] targets, HashSet<(Ints buttons, int times)> restrictions)
//     {
//         var restictionToApply = restrictions.First(r => r.buttons.Length == 1);
//         restrictions.Remove(restictionToApply);
//         var buttonToApplly = restictionToApply.buttons.Values.Single();
//         var timesToPress = restictionToApply.times;

//         buttons[buttonToApplly] = buttons[buttonToApplly] with { TimesPressed = buttons[buttonToApplly].TimesPressed + timesToPress, Active = false };

//         var targetsToUpdate = buttons[buttonToApplly].Targets;
//         foreach (var targetIndex in targetsToUpdate)
//         {
//             targets[targetIndex] -= timesToPress;
//         }

//         foreach (var restriction in restrictions)
//         {
//             if (restriction.buttons.Values.Contains(buttonToApplly))
//             {
//                 var reducedButtons = restriction.buttons.Values.Where(b => b != buttonToApplly).ToArray();
//                 var newTimes = restriction.times - timesToPress;
//                 restrictions.Remove(restriction);
//                 restrictions.Add((new Ints(reducedButtons), newTimes));
//             }
//         }

//         return (buttons, targets, restrictions);
//     }

//     private static (Dictionary<int, Button> buttons, HashSet<(Ints buttons, int times)> restrictions) ApplyZeroTargetRestrictions(Dictionary<int, Button> buttons, HashSet<(Ints buttons, int times)> restrictions)
//     {
//         var restictionToApply = restrictions.First(r => r.times == 0);
//         restrictions.Remove(restictionToApply);
//         var buttonsToApply = restictionToApply.buttons.Values;

//         foreach (var buttonToApplly in buttonsToApply)
//         {
//             buttons[buttonToApplly] = buttons[buttonToApplly] with { Active = false };

//         }

//         return (buttons, restrictions);
//     }

//     private static bool IsValid(Dictionary<int, Button> buttons, int[] targets, HashSet<(Ints buttons, int times)> restrictions)
//     {
//         foreach (var target in targets)
//         {
//             if (target < 0) return false;
//         }

//         if (buttons.Values.All(b => !b.Active))
//         {
//             if (targets.Any(t => t > 0)) return false;
//         }

//         return ValidRestrictions(restrictions);
//     }

//     private static bool ValidRestrictions(HashSet<(Ints, int)> restrictions)
//     {
//         foreach (var (buttonKeys, target) in restrictions)
//         {
//             if (target < 0) return false;
//             if (buttonKeys.Length == 0 && target > 0) return false;
//         }
//         var grouped = restrictions.GroupBy(x => x.Item1);
//         if (grouped.Any(g => g.Count() > 1)) return false;
//         return true;
//     }

//     private static (List<int[]> buttons, int[] targets) ParseLine2(string line)
//     {
//         var groups = Regex.Match(line, @"\[(.*)\] (.*) {(.*)}").Groups;

//         var buttons = groups[2].Value.Split().Select(x => x[1..^1].Split(',').Select(int.Parse).ToArray()).ToList();

//         var targets = groups[3].Value.Split(',').Select(int.Parse).ToArray();

//         return (buttons, targets);
//     }
// }