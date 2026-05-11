using System.Text.Json.Serialization;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace checkers
{
    public class Square
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public Piece Piece { get; set; }
        public bool Pidsvichena { get; set; }  

        [JsonIgnore]
        public Canvas Canvas { get; set; }

        public Piece Piece1
        {
            get => default;
            set
            {
            }
        }

        private Rectangle backgroundRect;
        private Ellipse pieceEllipse;

        public Square() { }

        public Square(int row, int col)
        {
            Row = row;
            Col = col;
            Canvas = CreateCanvas();
            render();
        }

        private Canvas CreateCanvas()
        {
            var canvas = new Canvas
            {
                Width = 80,
                Height = 80
            };

            backgroundRect = new Rectangle
            {
                Width = 80,
                Height = 80,
                Fill = (Row + Col) % 2 == 0 ? Brushes.BurlyWood : Brushes.SaddleBrown,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

            canvas.Children.Add(backgroundRect);
            return canvas;
        }

        public void PlacePiece(Piece piece)
        {
            Piece = piece;
            render();
        }

        public void RemovePiece()
        {
            Piece = null;
            render();
        }

        public void Pidsvitka()
        {
            backgroundRect.Stroke = Brushes.Yellow;
            backgroundRect.StrokeThickness = 3;
            Pidsvichena = true;
        }

        public void ZnyatyPidsvitku()
        {
            backgroundRect.Stroke = Brushes.Black;
            backgroundRect.StrokeThickness = 1;
            Pidsvichena = false;
        }

        public void render()
        {
            if (Canvas == null)
                Canvas = CreateCanvas();

            backgroundRect.Fill = (Row + Col) % 2 == 0 ? Brushes.BurlyWood : Brushes.SaddleBrown;

            if (pieceEllipse != null)
                Canvas.Children.Remove(pieceEllipse);

            if (Piece != null)
            {
                Brush fillColor = Piece.Color == PieceColor.Black ? Brushes.Black : Piece.IsDama ? Brushes.Silver : Brushes.White;

                pieceEllipse = new Ellipse
                {
                    Width = 50,
                    Height = 50,
                    Fill = fillColor,
                    Stroke = Piece.IsDama ? Brushes.Gold : Brushes.Black,
                    StrokeThickness = Piece.IsDama ? 4 : 2
                };

                Canvas.SetLeft(pieceEllipse, 15);
                Canvas.SetTop(pieceEllipse, 15);
                Canvas.Children.Add(pieceEllipse);
            }
        }
    }
}
