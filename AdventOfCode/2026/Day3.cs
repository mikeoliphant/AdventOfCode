using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualBasic.Logging;

namespace AdventOfCode._2026
{
    internal class Day3 : Day
    {
        long CountSquares(Grid<char> grid)
        {
            long numSquares = 0;

            foreach (var cell in grid.GetAll())
            {
                if (grid[cell] == '#')
                {
                    for (int i = cell.X + 1; i < grid.Width; i++)
                    {
                        if (grid.GetValue(i, cell.Y) == '#')
                        {
                            int size = i - cell.X;

                            if ((grid.GetValue(cell.X, cell.Y + size) == '#') && (grid.GetValue(i, cell.Y + size) == '#'))
                            {
                                numSquares++;
                            }
                        }
                    }
                }
            }

            return numSquares;
        }

        public override long Compute()
        {
            Grid<char> grid = new();

            grid.CreateDataFromRows(File.ReadLines(DataFile));

            return CountSquares(grid);
        }

        long CountRotSquares(Grid<char> grid)
        {
            long numSquares = 0;

            foreach (var cell in grid.GetAll())
            {
                if (grid[cell] == '#')
                {
                    for (int x = cell.X + 1; x < grid.Width; x++)
                    {
                        for (int y = cell.Y; y < grid.Height; y++)
                        {
                            if (grid.GetValue(x, y) == '#')
                            {
                                int dx = x - cell.X;
                                int dy = y - cell.Y;

                                IntVec2 pos = (x, y);  

                                int facing = IntVec2.GetFacing('v');

                                pos.AddFacing(facing, dx);
                                facing = LongVec2.TurnFacing(facing, 1);
                                pos.AddFacing(facing, dy);
                                
                                if (grid.GetValue(pos.X, pos.Y) == '#')
                                {
                                    pos.AddFacing(facing, dx);
                                    facing = LongVec2.TurnFacing(facing, 1);
                                    pos.AddFacing(facing, dy);

                                    if (grid.GetValue(pos.X, pos.Y) == '#')
                                    {
                                        numSquares++;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return numSquares;
        }


        public override long Compute2()
        {
            Grid<char> grid = new();

            grid.CreateDataFromRows(File.ReadLines(DataFile));

            return CountRotSquares(grid);
        }
    }
}
