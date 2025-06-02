using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;

namespace checkers
{
    public class MoveHandler
    {
        private readonly Board board;
        private readonly Game game;

        private Square selectedSquare;
        private List<Square> highlightedSquares = new();

        public MoveHandler(Board board, Game game)
        {
            this.board = board;
            this.game = game;
        }

        public void HandleClick(Square clickedSquare)
        {
            if (selectedSquare == null)
            {
                if (clickedSquare.Piece != null && clickedSquare.Piece.Color == game.CurrentTurn)
                {
                    var forcedCaptures = GetAllForcedCaptures();

                    if (forcedCaptures.Count > 0)
                    {
                        if (!forcedCaptures.Any(m => m.From == clickedSquare))
                            return;
                    }

                    SelectSquare(clickedSquare);
                }
            }
            else
            {
                if (clickedSquare == selectedSquare)
                {
                    DeselectAll();
                    return;
                }

                if (highlightedSquares.Contains(clickedSquare))
                {
                    ExecuteMove(selectedSquare, clickedSquare);
                    DeselectAll();
                }
                else
                {
                    if (clickedSquare.Piece != null && clickedSquare.Piece.Color == game.CurrentTurn)
                    {
                        DeselectAll();
                        SelectSquare(clickedSquare);
                    }
                    else
                    {
                        DeselectAll();
                    }
                }
            }
        }

        private void SelectSquare(Square square)
        {
            selectedSquare = square;
            HighlightSquare(square);

            var moves = GetValidMoves(square);
            HighlightMoves(moves);
        }

        private void DeselectAll()
        {
            if (selectedSquare != null)
                UnhighlightSquare(selectedSquare);

            foreach (var sq in highlightedSquares)
                sq.Unhighlight();

            highlightedSquares.Clear();
            selectedSquare = null;
        }

        private void HighlightSquare(Square square)
        {
            square.Rectangle.Stroke = Brushes.Red;
            square.Rectangle.StrokeThickness = 3;
        }

        private void UnhighlightSquare(Square square)
        {
            square.UpdateVisual();
        }

        private void HighlightMoves(List<Square> squares)
        {
            foreach (var sq in squares)
            {
                sq.Highlight();
                highlightedSquares.Add(sq);
            }
        }

        private List<Square> GetValidMoves(Square from)
        {
            var forcedCaptures = GetAllForcedCaptures();

            if (forcedCaptures.Count > 0)
            {
                var maxCapture = forcedCaptures.Max(m => m.Captured.Count);

                var bestMoves = forcedCaptures
                    .Where(m => m.From == from && m.Captured.Count == maxCapture)
                    .ToList();
                return bestMoves.Select(m => m.To).ToList();
            }
            else
            {
                return GetNormalMoves(from);
            }
        }

        private List<Square> GetNormalMoves(Square from)
        {
            var moves = new List<Square>();

            if (from.Piece == null)
                return moves;

            if (from.Piece.IsKing)
            {
                int[] directions = { -1, 1 };

                foreach (var rowDir in directions)
                {
                    foreach (var colDir in directions)
                    {
                        int r = from.Row + rowDir;
                        int c = from.Col + colDir;

                        while (board.GetSquare(r, c) != null && board.GetSquare(r, c).Piece == null)
                        {
                            moves.Add(board.GetSquare(r, c));
                            r += rowDir;
                            c += colDir;
                        }
                    }
                }
            }
            else
            {
                int forwardDir = from.Piece.Color == PieceColor.White ? -1 : 1;

                int[] colDirs = { -1, 1 };

                foreach (var colDir in colDirs)
                {
                    var target = board.GetSquare(from.Row + forwardDir, from.Col + colDir);
                    if (target != null && target.Piece == null)
                        moves.Add(target);
                }
            }

            return moves;
        }

        private struct MoveInfo
        {
            public Square From;
            public Square To;
            public List<Square> Captured;
        }

        private List<MoveInfo> GetAllForcedCaptures()
        {
            var forced = new List<MoveInfo>();

            for (int r = 0; r < game.Board.Size; r++)
            {
                for (int c = 0; c < game.Board.Size; c++)
                {
                    var sq = board.GetSquare(r, c);
                    if (sq.Piece != null && sq.Piece.Color == game.CurrentTurn)
                    {
                        var captures = GetCaptureMoves(sq);
                        forced.AddRange(captures);
                    }
                }
            }

            if (forced.Count > 0)
            {
                int maxCaptured = forced.Max(m => m.Captured.Count);
                forced = forced.Where(m => m.Captured.Count == maxCaptured).ToList();
            }

            return forced;
        }

        private List<MoveInfo> GetCaptureMoves(Square from)
        {
            var moves = new List<MoveInfo>();

            if (from.Piece == null)
                return moves;

            if (from.Piece.IsKing)
            {
                moves.AddRange(GetCaptureMovesForKing(from, new List<Square>(), new HashSet<Square>()));
            }
            else
            {
                moves.AddRange(GetCaptureMovesForRegular(from, new List<Square>(), new HashSet<Square>()));
            }

            return moves;
        }

        private List<MoveInfo> GetCaptureMovesForRegular(Square from, List<Square> capturedSoFar, HashSet<Square> visited)
        {
            var moves = new List<MoveInfo>();

            if (from.Piece == null)
                return moves;
            int[] directionsRow = { -1, 1 };
            int[] directionsCol = { -1, 1 };

            foreach (var dr in directionsRow)
            {
                foreach (var dc in directionsCol)
                {
                    int r1 = from.Row + dr;
                    int c1 = from.Col + dc;
                    int r2 = from.Row + 2 * dr;
                    int c2 = from.Col + 2 * dc;

                    var midSquare = board.GetSquare(r1, c1);
                    var landingSquare = board.GetSquare(r2, c2);

                    if (landingSquare != null && landingSquare.Piece == null &&
                        midSquare != null && midSquare.Piece != null &&
                        midSquare.Piece.Color != from.Piece.Color &&
                        !capturedSoFar.Contains(midSquare) && !visited.Contains(landingSquare))
                    {
                        var newCaptured = new List<Square>(capturedSoFar) { midSquare };
                        var newVisited = new HashSet<Square>(visited) { landingSquare };

                        var furtherCaptures = GetCaptureMovesForRegular(landingSquare, newCaptured, newVisited);
                        if (furtherCaptures.Count > 0)
                        {
                            moves.AddRange(furtherCaptures);
                        }
                        else
                        {
                            moves.Add(new MoveInfo
                            {
                                From = from,
                                To = landingSquare,
                                Captured = newCaptured
                            });
                        }
                    }
                }
            }

            return moves;
        }

        private List<MoveInfo> GetCaptureMovesForKing(Square from, List<Square> capturedSoFar, HashSet<Square> visited)
        {
            var moves = new List<MoveInfo>();
            int[] directions = { -1, 1 };

            // Перевірка, що у from є фігура
            if (from?.Piece == null)
                return moves;

            foreach (var dr in directions)
            {
                foreach (var dc in directions)
                {
                    int r = from.Row + dr;
                    int c = from.Col + dc;
                    bool opponentFound = false;
                    Square opponentSquare = null;

                    while (true)
                    {
                        var sq = board.GetSquare(r, c);
                        if (sq == null)
                            break;

                        if (sq.Piece == null)
                        {
                            if (opponentFound)
                            {
                                if (!visited.Contains(sq))
                                {
                                    var newCaptured = new List<Square>(capturedSoFar) { opponentSquare };
                                    var newVisited = new HashSet<Square>(visited) { sq };

                                    var furtherCaptures = GetCaptureMovesForKing(sq, newCaptured, newVisited);
                                    if (furtherCaptures.Count > 0)
                                    {
                                        moves.AddRange(furtherCaptures);
                                    }
                                    else
                                    {
                                        moves.Add(new MoveInfo
                                        {
                                            From = from,
                                            To = sq,
                                            Captured = newCaptured
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Якщо фігура того самого кольору - переривання, ніяких перевірок на null — бо sq.Piece != null
                            if (sq.Piece.Color == from.Piece.Color)
                                break;

                            if (opponentFound)
                                break;

                            opponentFound = true;
                            opponentSquare = sq;
                        }
                        r += dr;
                        c += dc;
                    }
                }
            }

            return moves;
        }

        private void ExecuteMove(Square from, Square to)
        {
            var forcedCaptures = GetAllForcedCaptures();

            // Зберігаємо чи шашка була дамкою до ходу
            bool wasKingBeforeMove = from.Piece.IsKing;

            // Збираємо захоплені шашки
            List<(Square, Piece)> capturedPieces = new List<(Square, Piece)>();

            var moveInfo = forcedCaptures.FirstOrDefault(m => m.From == from && m.To == to);

            if (moveInfo.From != null)  // Хід з боєм
            {
                foreach (var capturedSquare in moveInfo.Captured)
                {
                    if (capturedSquare.Piece != null)
                        capturedPieces.Add((capturedSquare, capturedSquare.Piece));
                    capturedSquare.RemovePiece();
                }
                to.PlacePiece(from.Piece);
                from.RemovePiece();

                TryPromoteToKing(to);

                // Записуємо хід у історію
                game.RecordMove(new MoveRecord(from, to, capturedPieces, wasKingBeforeMove));

                var furtherCaptures = GetCaptureMoves(to);
                if (furtherCaptures.Count > 0)
                {
                    SelectSquare(to);
                }
                else
                {
                    game.SwitchTurn();
                }
            }
            else
            {
                // Звичайний хід без бою
                to.PlacePiece(from.Piece);
                from.RemovePiece();

                TryPromoteToKing(to);

                game.RecordMove(new MoveRecord(from, to, capturedPieces, wasKingBeforeMove));

                game.SwitchTurn();
            }
        }

        private void TryPromoteToKing(Square square)
        {
            if (square.Piece == null || square.Piece.IsKing)
                return;

            if (square.Piece.Color == PieceColor.White && square.Row == 0)
                square.Piece.IsKing = true;
            else if (square.Piece.Color == PieceColor.Black && square.Row == game.Board.Size - 1)
                square.Piece.IsKing = true;

            square.UpdateVisual();
        }
    }
}
