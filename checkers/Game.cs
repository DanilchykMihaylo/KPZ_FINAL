using System.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;

namespace checkers
{
    public class Game
    {
        private readonly Grid boardGrid;
        private readonly Board board;
        private readonly MoveHandler moveHandler;
        public MoveHandler MoveHandler => moveHandler;

        private readonly Button newGameButton;
        private readonly Button undo;
        private readonly Label bw;
        private readonly Label ww;
        private readonly Button regame;

        private readonly Label w_cLabel;
        private readonly Label b_cLabel;

        private int w_cValue = 0;
        private int b_cValue = 0;

        public string CurrentPlayer { get; set; }
        public Board Board => board;
        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;

        public int w_c
        {
            get => w_cValue;
            set
            {
                w_cValue = value;
                w_cLabel.Content = w_cValue.ToString();
            }
        }

        public int b_c
        {
            get => b_cValue;
            set
            {
                b_cValue = value;
                b_cLabel.Content = b_cValue.ToString();
            }
        }

        private Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();

        public Game(Grid grid, Button newGameButton, Button undo, Button regame,
                    Label ww, Label bw, Label w_cLabel, Label b_cLabel)
        {
            boardGrid = grid;
            board = new Board();
            CurrentPlayer = "White";
            moveHandler = new MoveHandler(board, this, UpdateCaptureCounter);

            this.newGameButton = newGameButton;
            this.undo = undo;
            this.regame = regame;
            this.ww = ww;
            this.bw = bw;

            this.w_cLabel = w_cLabel;
            this.b_cLabel = b_cLabel;

            w_c = 0;
            b_c = 0;
        }

        public void UpdateCaptureCounter(PieceColor color)
        {
            if (color == PieceColor.White)
                w_c++;
            else
                b_c++;
        }

        public void RecordMove(MoveRecord move) => moveHistory.Push(move);

        public bool CanUndo() => moveHistory.Count > 0;

        public void UndoMove()
        {
            if (moveHistory.Count == 0) return;

            var lastMove = moveHistory.Pop();

            lastMove.From.PlacePiece(lastMove.To.Piece);
            lastMove.To.RemovePiece();

            if (!lastMove.WasDamaBeforeMove && lastMove.From.Piece.IsDama)
                lastMove.From.Piece.IsDama = false;

            foreach (var (square, piece) in lastMove.CapturedPieces)
                square.PlacePiece(piece);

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
                    boardGrid.Children.Add(square.Canvas);
                    Grid.SetRow(square.Canvas, row);
                    Grid.SetColumn(square.Canvas, col);

                    var piece = board.GetInitialPiece(row, col);
                    if (piece != null)
                        square.PlacePiece(piece);

                    square.Canvas.MouseLeftButtonDown += (s, e) =>
                    {
                        moveHandler.HandleClick(square);
                    };
                }
            }
        }

        public void LoadBoard(Board newBoard)
        {
            for (int r = 0; r < Board.Size; r++)
            {
                for (int c = 0; c < Board.Size; c++)
                {
                    var sqThis = Board.GetSquare(r, c);
                    var sqNew = newBoard.GetSquare(r, c);

                    if (sqThis == null)
                        throw new Exception($"sqThis is null at {r},{c}");
                    if (sqNew == null)
                        throw new Exception($"sqNew is null at {r},{c}");

                    if (sqNew.Piece != null)
                        sqThis.PlacePiece(sqNew.Piece);
                    else
                        sqThis.RemovePiece();

                    if (sqNew.Pidsvichena)
                        sqThis.Pidsvitka();
                    else
                        sqThis.ZnyatyPidsvitku();
                }
            }
        }

        public bool HasValidMoves(PieceColor color)
        {
            foreach (var square in board.Squares)
            {
                if (square.Piece != null && square.Piece.Color == color)
                {
                    var moves = moveHandler.GetValidMoves(square);
                    if (moves.Count > 0)
                        return true;
                }
            }
            return false;
        }

        public void SetTurnFromString(string color)
        {
            if (color == "White")
            {
                CurrentTurn = PieceColor.White;
                CurrentPlayer = "White";
            }
            else if (color == "Black")
            {
                CurrentTurn = PieceColor.Black;
                CurrentPlayer = "Black";
            }
        }

        public void ResetCaptureCounters()
        {
            w_c = 0;
            b_c = 0;
        }

        public void CheckForWin()
        {
            bool whiteHasPieces = board.Squares.Any(s => s.Piece != null && s.Piece.Color == PieceColor.White);
            bool blackHasPieces = board.Squares.Any(s => s.Piece != null && s.Piece.Color == PieceColor.Black);

            bool whiteHasMoves = HasValidMoves(PieceColor.White);
            bool blackHasMoves = HasValidMoves(PieceColor.Black);

            if (!whiteHasPieces)
            {
                bw.Visibility = Visibility.Visible;
                EndGame();
            }
            else if (!blackHasPieces)
            {
                ww.Visibility = Visibility.Visible;
                EndGame();
            }
        }

        private void EndGame()
        {
            newGameButton.Visibility = Visibility.Visible;
            boardGrid.IsEnabled = false;
            newGameButton.IsEnabled = true;
            undo.IsEnabled = false;
            regame.IsEnabled = false;
        }

        public event Action<PieceColor> TurnChanged;

        public void SwitchTurn()
        {
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            CurrentPlayer = CurrentTurn == PieceColor.White ? "White" : "Black";
            CheckForWin();
            TurnChanged?.Invoke(CurrentTurn);
        }
    }
}
