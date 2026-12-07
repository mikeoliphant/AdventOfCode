using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode._2026
{
    internal class Day5 : Day
    {
        string[] instructions;

        Dictionary<(long, int), HashSet<long>> cache = new();

        HashSet<long> GetReachable(long currentNumber, int pressesLeft)
        {
            if (cache.ContainsKey((currentNumber, pressesLeft)))
            {
                return cache[(currentNumber, pressesLeft)];
            }

            HashSet<long> numbers = [0];

            foreach (var instruction in instructions)
            {
                long newNumber = 0;

                if (instruction == "oct")
                {
                    newNumber = int.Parse(Convert.ToString(currentNumber, 8));
                }
                else if (instruction == "bksp")
                {
                    if (currentNumber < 10)
                        newNumber = 0;
                    else
                        newNumber = int.Parse(currentNumber.ToString().SkipLast(1).ToArray());
                }
                else if (instruction.StartsWith('*'))
                {
                    newNumber = currentNumber * int.Parse(instruction.Skip(1).ToArray());
                }
                else if (instruction.StartsWith('/'))
                {
                    newNumber = currentNumber / int.Parse(instruction.Skip(1).ToArray());
                }
                else if (instruction.IndexOf('>') != -1)
                {
                    var split = instruction.Split("->");

                    newNumber = int.Parse(currentNumber.ToString().Replace(split[0], split[1]));
                }
                else
                {
                    newNumber = int.Parse(currentNumber.ToString() + instruction);
                }

                if (newNumber > 9999)
                    newNumber = currentNumber;
                else
                    numbers.Add(newNumber);

                if (pressesLeft > 1)
                {
                    numbers.UnionWith(GetReachable(newNumber, pressesLeft - 1));
                }
            }

            cache[(currentNumber, pressesLeft)] = numbers;

            return numbers;
        }

        public override long Compute()
        {
            instructions = File.ReadAllText(DataFile).Trim().Split(' ').Select(s => s.Substring(1, s.Length - 2)).ToArray();

            return GetReachable(0, 3).Sum();
        }

        public override long Compute2()
        {
            instructions = File.ReadAllText(DataFile).Trim().Split(' ').Select(s => s.Substring(1, s.Length - 2)).ToArray();

            long lastReachable = 0;
            int presses = 1;

            do
            {
                var reachable = GetReachable(0, presses);

                long numReachable = reachable.Count();

                if (numReachable == lastReachable)
                    return reachable.Sum();

                lastReachable = numReachable;

                presses++;
            }
            while (true);
        }
    }
}
