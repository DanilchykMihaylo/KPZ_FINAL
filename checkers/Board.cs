using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace checkers
{
    public class Board
    {
        public int Size { get; set; } = 8;
        public List<Square> Squares { get; set; } = new List<Square>();

        public Square Square
        {
            get => default;
            set
            {
            }
        }

        public Square GetSquare(int row, int col)
        {
            return Squares.FirstOrDefault(s => s.Row == row && s.Col == col);
        }

        public void PlaceSquare(Square square)
        {
            var existing = GetSquare(square.Row, square.Col);
            if (existing != null)
                Squares.Remove(existing);

            Squares.Add(square);
        }

        public Piece GetInitialPiece(int row, int col)
        {
            bool isPlayableSquare = (row + col) % 2 == 1;
            if (!isPlayableSquare) return null;

            if (row < 3)
                return new Piece(PieceColor.Black);

            if (row > 4)
                return new Piece(PieceColor.White);

            return null;
        }

        public void RebuildVisuals(Grid boardGrid)
        {
            foreach (var square in Squares)
            {
                square.render();
                if (!boardGrid.Children.Contains(square.Canvas))
                    boardGrid.Children.Add(square.Canvas);

                Grid.SetRow(square.Canvas, square.Row);
                Grid.SetColumn(square.Canvas, square.Col);
            }
        }
    }
}
