using System.Windows.Controls;

namespace checkers
{
    public class Game
    {
        private readonly Grid boardGrid;
        private readonly Board board;
        private readonly MoveHandler moveHandler;
        public Board Board => board;


        private Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();

        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;

        public Game(Grid grid)
        {
            boardGrid = grid;
            board = new Board();
            moveHandler = new MoveHandler(board, this);
        }
        public void RecordMove(MoveRecord move)
        {
            moveHistory.Push(move);
        }
        public bool CanUndo()
        {
            return moveHistory.Count > 0;
        }
        public void UndoMove()
        {
            if (moveHistory.Count == 0)
                return;

            var lastMove = moveHistory.Pop();

            lastMove.From.PlacePiece(lastMove.To.Piece);
            lastMove.To.RemovePiece();

            if (lastMove.WasKingBeforeMove == false && lastMove.From.Piece.IsKing)
            {
                lastMove.From.Piece.IsKing = false;
            }

            foreach (var (square, piece) in lastMove.CapturedPieces)
            {
                square.PlacePiece(piece);
            }

            SwitchTurn();
        }
        public void InitializeBoard()
        {
            boardGrid.Children.Clear();
            boardGrid.RowDefinitions.Clear();
            boardGrid.ColumnDefinitions.Clear();

            for (int i = 0; i < Board.Size; i++)
            {
                boardGrid.RowDefinitions.Add(new RowDefinition());
                boardGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int row = 0; row < Board.Size; row++)
            {
                for (int col = 0; col < Board.Size; col++)
                {
                    var square = new Square(row, col);
                    board.PlaceSquare(square);
                    boardGrid.Children.Add(square.Rectangle);
                    Grid.SetRow(square.Rectangle, row);
                    Grid.SetColumn(square.Rectangle, col);

                    var piece = board.GetInitialPiece(row, col);
                    if (piece != null)
                    {
                        square.PlacePiece(piece);
                    }

                    square.Rectangle.MouseLeftButtonDown += (s, e) =>
                    {
                        moveHandler.HandleClick(square);
                    };
                }
            }
        }

        public void SwitchTurn()
        {
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
        }
    }
}
