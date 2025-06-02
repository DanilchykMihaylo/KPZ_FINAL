using System.Text.Json.Serialization;
using System.Windows.Media;
using System.Windows.Shapes;

namespace checkers
{
    public class Square
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public Piece Piece { get; set; }
        public bool IsHighlighted { get; set; }

        [JsonIgnore]
        public Rectangle Rectangle { get; set; }

        public Square() { } // Потрібен для серіалізації

        public Square(int row, int col)
        {
            Row = row;
            Col = col;
            Rectangle = CreateDefaultRectangle();
        }

        private Rectangle CreateDefaultRectangle()
        {
            return new Rectangle
            {
                Fill = (Row + Col) % 2 == 0 ? Brushes.BurlyWood : Brushes.SaddleBrown,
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
            if (Rectangle == null)
                Rectangle = CreateDefaultRectangle();

            if (Piece == null)
            {
                Rectangle.Fill = (Row + Col) % 2 == 0 ? Brushes.BurlyWood : Brushes.SaddleBrown;
                Rectangle.Stroke = Brushes.Black;
                Rectangle.StrokeThickness = 1;
            }
            else
            {
                Rectangle.Fill = Piece.Color == PieceColor.Black ? Brushes.Black : Brushes.White;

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