using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode._2026
{
    internal class Day1 : Day
    {
        public override long Compute()
        {
            var ids = File.ReadLines(DataFile).ToInts();

            var counts = ids.GroupBy(n => n).Select(group => (group.Key, group.Count())).OrderByDescending(g => g.Item2);

            return counts.Take(3).Aggregate(1, (acc, val) => acc * val.Key);
        }

        public override long Compute2()
        {
            var ids = File.ReadLines(DataFile).ToInts();

            var counts = ids.GroupBy(n => n).Select(group => (group.Key, group.Count())).OrderBy(g => g.Item2);

            return counts.Take(3).Aggregate(1, (acc, val) => acc * val.Key);
        }
    }
}
