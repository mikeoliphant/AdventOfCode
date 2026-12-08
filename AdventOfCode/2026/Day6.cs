using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AdventOfCode._2026
{
    internal class Day6 : Day
    {
        Graph<int> lightGraph = new();

        void ReadGraph(string dataFile)
        {
            foreach (var connection in File.ReadAllLines(dataFile))
            {
                string[] fromTo = connection.Split('-');

                int from = int.Parse(fromTo[0]);

                foreach (int to in fromTo[1].ToInts(','))
                {
                    lightGraph.ConnectBothWays(from, to);
                }
            }
        }

        public override long Compute()
        {
            ReadGraph(DataFile);

            var corners = lightGraph.Nodes.Where(n => lightGraph.GetConnectionsFrom(n).Count() == 2).ToList();

            if (corners.Count != 4)
                throw new InvalidOperationException();

            int upperLeft = corners[0]; // arbitrary upper left

            List<List<int>> paths = new();

            for (int i = 1; i < corners.Count; i++)
            {
                paths.Add(lightGraph.GetShortestPath(upperLeft, corners[i]));
            }

            paths = paths.OrderBy(p => p.Count()).ToList();

            int mid1 = paths[0][paths[0].Count / 2];

            var otherSide = lightGraph.GetShortestPath(paths[1].Last(), paths[2].Last());

            int mid2 = otherSide[otherSide.Count / 2];

            var midPath = lightGraph.GetShortestPath(mid1, mid2);

            return midPath[midPath.Count / 2];
        }

        IEnumerable<(int X, int Y)> FindPossiblePoints(Dictionary<int, (int X, int Y)> knownPoints, int toFind)
        {
            SparseGrid<char> grid = new();
            grid.DefaultValue = '.';

            foreach (var p in knownPoints)
            {
                grid[p.Value] = '#';

                var path = lightGraph.GetShortestPath(p.Key, toFind);

                int dist = path.Count - 1;

                for (int xDist = -dist; xDist <= dist; xDist++)
                {
                    int yDist = dist - Math.Abs(xDist);

                    for (int y = p.Value.Y - yDist; y <= p.Value.Y + yDist; y += yDist * 2)
                    {
                        var possiblePoint = (p.Value.X + xDist, y);

                        if (grid.GetValue(possiblePoint) == '.')
                            grid.SetValue(possiblePoint, '1');
                        else
                            grid.SetValue(possiblePoint, (char)(grid.GetValue(possiblePoint) + 1));

                        if (yDist == 0)
                            break;
                    }
                }
            }

            grid.PrintToConsole();

            return grid.FindValue((char)('0' + knownPoints.Count));
        }

        public override long Compute2()
        {
            ReadGraph(DataFile);

            //Dictionary<int, (int, int)> knownPoints = new()
            //{
            //    { 1, (11, 20) },
            //    { 2, (10, 22) },
            //    { 3, (12, 20) }
            //};

            //int toFind = 7;

            Dictionary<int, (int, int)> knownPoints = new()
            {
                { 1, (47, 30) },
                { 2, (29, 59) },
                { 3, (56, 35) }
            };

            int toFind = 2026;

            for (int toTry = 4; toTry <= lightGraph.Nodes.Max(); toTry++)
            {
                var possiblePoints = FindPossiblePoints(knownPoints, toTry);

                if (possiblePoints.Count() != 1)
                    continue;

                knownPoints[toTry] = possiblePoints.FirstOrDefault();

                possiblePoints = FindPossiblePoints(knownPoints, toFind);

                if (possiblePoints.Count() == 1)
                {
                    // Got it!

                    break;
                }
            }

            return 0;
        }
    }
}
