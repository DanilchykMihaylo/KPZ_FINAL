namespace checkers
{
    public class Piece
    {
        public PieceColor Color { get; set; }
        public bool IsKing { get; set; }

        public Piece() { } 

        public Piece(PieceColor color)
        {
            Color = color;
        }

        public void MakeKing()
        {
            IsKing = true;
        }
    }

    public enum PieceColor
    {
        Black,
        White
    }
}