using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using HexagonalGridApp.Models;

namespace HexagonalGridApp
{
    internal class State
    {
        [Serializable]
        public class GameState
        {
            public int Rows { get; set; }
            public int Columns { get; set; }
            public int Mines { get; set; }
            public List<CellState> Cells { get; set; } = new List<CellState>();
            public TimeSpan ElapsedTime { get; set; }
        }

        [Serializable]
        public class CellState
        {
            public int Row { get; set; }
            public int Column { get; set; }
            public bool IsFlagged { get; set; }
            public bool IsMine { get; set; }
            public int AdjacentMines { get; set; }
        }
        public void SaveGameState(HexGrid grid)
        {
            var gameState = new GameState
            {
                Rows = grid.Rows,
                Columns = grid.Columns,
                //Mines = grid.Mines,
                //ElapsedTime = timer.UpdateTimer(), // Предполагается метод получения текущего времени
                Cells = GetCurrentCellStates(grid)
            };

            var json = JsonConvert.SerializeObject(gameState);
            File.WriteAllText("game_state.json", json);
        }
        public GameState LoadGameState()
        {
            if (!File.Exists("game_state.json"))
            {
                return null; // Если файла нет, вернем null
            }

            var json = File.ReadAllText("game_state.json");
            return JsonConvert.DeserializeObject<GameState>(json);
        }

        private List<CellState> GetCurrentCellStates(HexGrid grid)
        {
            var cellStates = new List<CellState>();
            foreach (var cell in grid.Cells)
            {
                cellStates.Add(new CellState
                {
                    Row = cell.Row,
                    Column = cell.Column,
                    IsFlagged = cell.IsFlagged,
                    IsMine = cell.IsMine,
                    AdjacentMines = cell.AdjacentMines
                });
            }
            return cellStates;
        }
    }
}
