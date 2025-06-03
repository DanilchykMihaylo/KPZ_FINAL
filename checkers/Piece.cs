namespace checkers
{
    public class Piece
    {
        public PieceColor Color { get; set; }
        public bool IsDama { get; set; }
        public Piece() { } 
        public Piece(PieceColor color)
        {
            Color = color;
        }
        public void MakeDama()
        {
            IsDama = true;
        }
    }
    public enum PieceColor
    {
        Black,
        White
    }
}