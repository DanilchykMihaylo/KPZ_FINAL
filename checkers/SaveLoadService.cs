using System;
using System.Linq;
using System.Text.Json;

namespace checkers
{
    public static class SaveLoadService
    {
        public static void SaveGame(Board board, string currentPlayer, string currentTurn, int w_c, int b_c)
        {
            using var db = new GameDbContext();

            var save = new SavedGame
            {
                BoardStateJson = JsonSerializer.Serialize(board),
                CurrentPlayer = currentPlayer,
                CurrentTurn = currentTurn,
                SavedAt = DateTime.Now,
                w_c = w_c,
                b_c = b_c
            };

            db.SavedGames.Add(save);
            db.SaveChanges();
        }

        public static (Board board, string currentPlayer, string currentTurn, int w_c, int b_c)? LoadLastGame()
        {
            using var db = new GameDbContext();

            var lastSave = db.SavedGames
                             .OrderByDescending(g => g.SavedAt)
                             .FirstOrDefault();

            if (lastSave == null) return null;

            var board = JsonSerializer.Deserialize<Board>(lastSave.BoardStateJson);
            return (board, lastSave.CurrentPlayer, lastSave.CurrentTurn, lastSave.w_c, lastSave.b_c);
        }
    }
}
