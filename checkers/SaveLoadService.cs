using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace checkers
{
    public static class SaveLoadService
    {
        public static void SaveGame(Board board, string currentPlayer, string currentTurn)
        {
            using var db = new GameDbContext();

            var save = new SavedGame
            {
                BoardStateJson = JsonSerializer.Serialize(board),
                CurrentPlayer = currentPlayer,
                CurrentTurn = currentTurn,
                SavedAt = DateTime.Now
            };

            db.SavedGames.Add(save);
            db.SaveChanges();
        }

        public static (Board board, string currentPlayer, string currentTurn)? LoadLastGame()
        {
            using var db = new GameDbContext();

            var lastSave = db.SavedGames
                             .OrderByDescending(g => g.SavedAt)
                             .FirstOrDefault();

            if (lastSave == null) return null;

            var board = JsonSerializer.Deserialize<Board>(lastSave.BoardStateJson);
            return (board, lastSave.CurrentPlayer, lastSave.CurrentTurn);
        }
    }
}
