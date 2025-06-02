using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace checkers
{
    public class MoveRecord
    {
        public Square From { get; }
        public Square To { get; }
        public List<(Square square, Piece piece)> CapturedPieces { get; }
        public bool WasKingBeforeMove { get; }

        public MoveRecord(Square from, Square to, List<(Square, Piece)> captured, bool wasKing)
        {
            From = from;
            To = to;
            CapturedPieces = captured;
            WasKingBeforeMove = wasKing;
        }
    }
}
