using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode._2026
{
    internal class Day2 : Day
    {
        static char[] ColorPattern = "roygbv".ToArray();

        long GetDist(char[] program)
        {
            long patPos = 0;

            foreach (char color in program)
            {
                patPos++;

                while (ColorPattern[patPos % ColorPattern.Length] != color)
                {
                    patPos++;
                }
            }

            return patPos;
        }

        public override long Compute()
        {
            char[] program = File.ReadAllText(DataFile).Trim().ToArray();

            return GetDist(program); ;
        }

        long GetDist(char color, int startPos)
        {
            int patPos = startPos + 1;

            while (ColorPattern[patPos % ColorPattern.Length] != color)
            {
                patPos++;
            }

            return patPos - startPos;
        }

        public override long Compute2()
        {
            List<char> program = File.ReadAllText(DataFile).Trim().ToList();

            int patPos = 0;

            List<char> bestProgram = new();

            while (program.Count() > 0)
            {
                var left = program.Distinct();

                char max = left.Select(c => (c, GetDist(c, patPos))).OrderByDescending(g => g.Item2).FirstOrDefault().c;

                bestProgram.Add(max);
                program.RemoveAt(program.IndexOf(max));
            }

            return GetDist(bestProgram.ToArray());
        }
    }
}
