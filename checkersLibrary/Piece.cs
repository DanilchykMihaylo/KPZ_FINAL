using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace checkersLibrary
{
    public class Piece
    {
        public PieceColor Color { get; }

        public Piece(PieceColor color)
        {
            Color = color;
        }
    }

    public enum PieceColor
    {
        Black,
        White
    }
}
