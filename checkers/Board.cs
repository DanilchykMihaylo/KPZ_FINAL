namespace checkers
{
    public class Board
    {
        public const int Size = 8;
        private readonly Square[,] squares = new Square[Size, Size];

        public Square GetSquare(int row, int col)
        {
            if (row < 0 || col < 0 || row >= Size || col >= Size)
                return null;
            return squares[row, col];
        }

        public void PlaceSquare(Square square)
        {
            squares[square.Row, square.Col] = square;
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
    }
}
