using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
