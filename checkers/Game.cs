using System.Windows.Controls;

namespace checkers
{
    public class Game
    {
        private readonly Grid boardGrid;
        private readonly Board board;
        private readonly MoveHandler moveHandler;
        public string CurrentPlayer { get; set; }
        public Board Board => board;


        private Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();

        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;

        public Game(Grid grid)
        {
            boardGrid = grid;
            board = new Board();
            CurrentPlayer = "White";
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
        public void LoadBoard(Board newBoard)
        {
            // Копіюємо стани квадратів і фігур із newBoard в існуючу дошку
            for (int r = 0; r < Board.Size; r++)
                for (int c = 0; c < Board.Size; c++)
                {
                    var sqThis = Board.GetSquare(r, c);
                    var sqNew = newBoard.GetSquare(r, c);

                    if (sqNew.Piece != null)
                        sqThis.PlacePiece(sqNew.Piece);
                    else
                        sqThis.RemovePiece();

                    if (sqNew.IsHighlighted)
                        sqThis.Highlight();
                    else
                        sqThis.Unhighlight();
                }
        }
        public void SwitchTurn()
        {
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
        }
    }
}
