using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace checkers
{
   

    public static class GameStateSerializer
    {

        public static string SerializeBoard(Board board)
        {
            return JsonSerializer.Serialize(board);
        }
        public static Board DeserializeBoard(string json)
        {
            return JsonSerializer.Deserialize<Board>(json);
        }
    }
}
