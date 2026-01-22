using System;
using System.Collections.Generic;

namespace HexagonalGridApp.Models
{
    public class HexGrid
    {
        public int Rows { get; }
        public int Columns { get; }
        public HexCell[,] Cells { get; }

        public HexGrid(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            Cells = new HexCell[rows, columns];

            InitializeGrid();
        }

        private void InitializeGrid()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    Cells[row, column] = new HexCell(row, column);
                }
            }
        }

        public void GenerateMines(int mineCount)
        {
            var random = new Random();
            int minesPlaced = 0;

            while (minesPlaced < mineCount)
            {
                int row = random.Next(0, Rows);
                int column = random.Next(0, Columns);

                if (!Cells[row, column].IsMine)
                {
                    Cells[row, column].IsMine = true;
                    minesPlaced++;
                    foreach (var neighbor in GetNeighbors(row, column))
                    {
                        neighbor.AdjacentMines++;
                    }
                }
            }
        }

        public List<HexCell> GetNeighbors(int row, int column)
        {
            var neighbors = new List<HexCell>();
            int[][] offsets = column % 2 == 0
                ? new int[][] { new[] { -1, -1 }, new[] { -1, 0 }, new[] { 0, -1 }, new[] { 0, 1 }, new[] { 1, 0 }, new[] { -1, 1 } }
                : new int[][] { new[] { -1, 0 }, new[] { 1, -1 }, new[] { 0, -1 }, new[] { 0, 1 }, new[] { 1, 1 }, new[] { 1, 0 } };

            foreach (var offset in offsets)
            {
                int newRow = row + offset[0];
                int newColumn = column + offset[1];
                if (newRow >= 0 && newRow < Rows && newColumn >= 0 && newColumn < Columns)
                {
                    neighbors.Add(Cells[newRow, newColumn]);
                }
            }
            return neighbors;
        }
    }
}
