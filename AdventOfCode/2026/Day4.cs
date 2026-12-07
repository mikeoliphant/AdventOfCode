using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode._2026
{
    internal class Day4 : Day
    {
        char[] colors = "roygbv".ToCharArray();

        IEnumerable<char[]> GetPermutations(char[] chars, int num)
        {
            foreach (char c in chars)
            {
                if (num == 1)
                {
                    yield return [c];
                }
                else
                {
                    foreach (var perm in GetPermutations(chars, num - 1))
                    {
                        yield return [c, .. perm];
                    }
                }
            }
                
        }

        bool Matches(char[] pat, char[] barcode)
        {
            for (int codePos = 0, patPos = 0; codePos < barcode.Length; codePos++, patPos = (patPos + 1) % pat.Length)
            {
                if ((barcode[codePos] != '?') && (pat[patPos] != barcode[codePos]))
                    return false;
            }

            return true;
        }

        int GetNumInstructions(char[] barCode)
        {
            for (int numInstructions = 1; numInstructions <= barCode.Length; numInstructions++)
            {
                foreach (var perm in GetPermutations(colors, numInstructions))
                {
                    if (Matches(perm, barCode))
                        return numInstructions;
                }
            }

            throw new InvalidOperationException();
        }

        public override long Compute()
        {
            var barCodes = File.ReadAllText(DataFile).Trim().SplitLines();

            long totInstructions = 0;

            foreach (var code in barCodes)
            {
                totInstructions += GetNumInstructions(code.ToCharArray());
            }

            return totInstructions;
        }

        bool CanMatch(char[] barcode, int numInstructions)
        {
            char[] pat = new char[numInstructions];
            Array.Fill(pat, '?');

            for (int codePos = 0, patPos = 0; codePos < barcode.Length; codePos++, patPos = (patPos + 1) % pat.Length)
            {
                if (barcode[codePos] == '?')
                    continue;

                if (pat[patPos] == '?')
                {
                    pat[patPos] = barcode[codePos];

                    continue;
                }

                if (pat[patPos] != barcode[codePos])
                    return false;
            }

            return true;
        }

        public override long Compute2()
        {
            var barCodes = File.ReadAllText(DataFile).Trim().SplitLines();

            var bigCode = string.Concat(barCodes);

            int numInstructions = 1;

            while (!CanMatch(bigCode.ToCharArray(), numInstructions))
            {
                numInstructions++;
            }

            return numInstructions;
        }
    }
}
