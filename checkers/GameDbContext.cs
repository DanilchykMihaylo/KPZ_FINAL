using Microsoft.EntityFrameworkCore;

namespace checkers
{
    public class GameDbContext : DbContext
    {
        public DbSet<SavedGame> SavedGames { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=CheckersGame.db");
        }
    }
}
