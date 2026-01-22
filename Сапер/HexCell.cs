using System;

namespace HexagonalGridApp.Models
{
    public class HexCell
    {
        public int Row { get; }
        public int Column { get; }
        public bool IsMine { get; set; }
        public bool IsOpened { get; set; }
        public bool IsFlagged { get; set; }
        public int AdjacentMines { get; set; }

        public HexCell(int row, int column)
        {
            Row = row;
            Column = column;
            IsMine = false;
            IsOpened = false;
            IsFlagged = false;
            AdjacentMines = 0;
        }
    }
}
