using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace checkers
{
    public class SavedGame
    {
        public int Id { get; set; }
        public string BoardStateJson { get; set; }
        public string CurrentTurn { get; set; }
        public string CurrentPlayer { get; set; }
        public int w_c { get; set; } 
        public int b_c { get; set; }
        public DateTime SavedAt { get; set; }
    }
}
