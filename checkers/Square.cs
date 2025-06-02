using System.Windows.Media;
using System.Windows.Shapes;

namespace checkers
{
    public class Square
    {
        public int Row { get; }
        public int Col { get; }
        public Rectangle Rectangle { get; }
        public Piece Piece { get; private set; }
        public bool IsHighlighted { get; private set; }

        public Square(int row, int col)
        {
            Row = row;
            Col = col;
            Rectangle = new Rectangle
            {
                Fill = (row + col) % 2 == 0 ? Brushes.BurlyWood : Brushes.SaddleBrown,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
        }

        public void PlacePiece(Piece piece)
        {
            Piece = piece;
            UpdateVisual();
        }

        public void RemovePiece()
        {
            Piece = null;
            UpdateVisual();
        }

        public void Highlight()
        {
            Rectangle.Stroke = Brushes.Yellow;
            Rectangle.StrokeThickness = 3;
            IsHighlighted = true;
        }

        public void Unhighlight()
        {
            Rectangle.Stroke = Brushes.Black;
            Rectangle.StrokeThickness = 1;
            IsHighlighted = false;
        }

        public void UpdateVisual()
        {
            if (Piece == null)
            {
                Rectangle.Fill = (Row + Col) % 2 == 0 ? Brushes.BurlyWood : Brushes.SaddleBrown;
                Rectangle.Stroke = Brushes.Black;
                Rectangle.StrokeThickness = 1;
            }
            else
            {
                if (Piece.Color == PieceColor.Black)
                    Rectangle.Fill = Brushes.Black;
                else
                    Rectangle.Fill = Brushes.White;

                if (Piece.IsKing)
                {
                    Rectangle.Stroke = Brushes.Gold;
                    Rectangle.StrokeThickness = 3;
                }
                else if (!IsHighlighted)
                {
                    Rectangle.Stroke = Brushes.Black;
                    Rectangle.StrokeThickness = 1;
                }
            }
        }
    }
}
