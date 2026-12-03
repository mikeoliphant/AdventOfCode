
using System;

namespace AdventOfCode._2025
{
    internal class Day10 : Day
    {
        public string PushButtons(string state, List<int> buttons)
        {
            char[] lights = state.ToCharArray();

            foreach (int button in buttons)
            {
                lights[button] = (lights[button] == '#') ? '.' : '#';
            }

            return new string(lights);
        }

        public override long Compute()
        {
            long tot = 0;

            foreach (string line in File.ReadLines(DataFile))
            {
                var match = Regex.Match(line, @"\[(.*)\](.*)\{(.*)\}");

                var pattern = match.Groups[1].Value;

                var buttonMatch = Regex.Matches(match.Groups[2].Value, @"\((.*?)\)");

                var buttons = buttonMatch.Select(m => m.Groups[1].Value.ToInts(',').ToList()).ToList();

                var search = new DijkstraSearch<string>(delegate (string state)
                {
                    return buttons.Select(b => PushButtons(state, b));
                });

                var result = search.GetShortestPath(new string('.', pattern.Length), pattern);

                tot += (long)result.Cost;
            }

            return tot;
        }

        EquatableArray<int> GetJoltage(EquatableArray<int> state, List<int> buttons)
        {
            var newState = new EquatableArray<int>(new int[state.Array.Length]);

            Array.Copy(state.Array, newState.Array, state.Array.Length);

            foreach (int button in buttons)
            {
                newState.Array[button]++;
            }

            return newState;
        }

        bool IsOver(EquatableArray<int> state, EquatableArray<int> max)
        {
            for (int i = 0; i < state.Array.Length; i++)
            {
                if (state.Array[i] > max.Array[i])
                    return true;
            }

            return false;
        }

        int GetMaxPresses(List<int> button, List<int> joltage)
        {
            return button.Select(b => joltage[b]).Min();
        }

        List<int> SubtractPresses(List<int> button, int numPresses, List<int> joltage)
        {
            var newJoltage = new List<int>(joltage);

            foreach (int b in button)
            {
                newJoltage[b] -= numPresses;
            }

            return newJoltage;
        }

        int GetJoltageReduction(List<int> button, int numPresses)
        {
            return button.Count * numPresses;
        }

        int GetMinPresses(List<List<int>> buttons, List<int> joltage)
        {
            if (buttons.Count == 0)
            {
                return joltage.Where(j => j != 0).Any() ? int.MaxValue : 0;
            }

            var sorted = buttons.OrderByDescending(b => GetJoltageReduction(b, GetMaxPresses(b, joltage))).ToList();

            var first = sorted[0];

            int maxPresses = GetMaxPresses(first, joltage);

            for (int numPresses = maxPresses; numPresses >= 0; numPresses--)
            {
                int presses = GetMinPresses(sorted.Skip(1).ToList(), SubtractPresses(first, numPresses, joltage));

                if (presses != int.MaxValue)
                {
                    return (presses + numPresses);
                }
            }

            return int.MaxValue;
        }

        public override long Compute2()
        {
            long tot = 0;

            foreach (string line in File.ReadLines(DataFile))
            {
                var match = Regex.Match(line, @"\[(.*)\](.*)\{(.*)\}");

                var buttonMatch = Regex.Matches(match.Groups[2].Value, @"\((.*?)\)");

                var buttons = buttonMatch.Select(m => m.Groups[1].Value.ToInts(',').ToList()).ToList();

                var joltage = match.Groups[3].Value.ToInts(',').ToList();

                int minPresses = GetMinPresses(buttons, joltage);

                Console.WriteLine(minPresses);

                tot += minPresses;
            }

            return tot;
        }
    }
}
