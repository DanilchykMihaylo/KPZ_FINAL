using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace checkers
{
    public class Board
    {
        public int Size { get; set; } = 8;
        public List<Square> Squares { get; set; } = new();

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
            if ((row + col) % 2 == 1)
            {
                if (row < 3) return new Piece(PieceColor.Black);
                if (row > 4) return new Piece(PieceColor.White);
            }
            return null;
        }

        public void RebuildVisuals(Grid boardGrid)
        {
            foreach (var square in Squares)
            {
                square.Rectangle = new Rectangle();
                square.UpdateVisual();
                boardGrid.Children.Add(square.Rectangle);
                Grid.SetRow(square.Rectangle, square.Row);
                Grid.SetColumn(square.Rectangle, square.Col);
            }
        }
    }
}
