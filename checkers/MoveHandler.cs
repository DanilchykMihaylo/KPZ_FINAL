using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Media;
using System.Windows.Shapes;

namespace checkers
{
    public class MoveHandler
    {
        private readonly Board board;
        private readonly Game game;
        private readonly Action<PieceColor> updateCaptureCounter;
        private Square selectedSquare;
        private List<Square> highlightedSquares = new();

        public MoveHandler(Board board, Game game, Action<PieceColor> updateCaptureCounter)
        {
            this.board = board;
            this.game = game;
            this.updateCaptureCounter = updateCaptureCounter;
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
                    ZdiisnytyKhid(selectedSquare, clickedSquare);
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
            PidsvitytyHody(moves);
        }

        private void DeselectAll()
        {
            if (selectedSquare != null)
                UnhighlightSquare(selectedSquare);

            foreach (var sq in highlightedSquares)
                sq.ZnyatyPidsvitku();

            highlightedSquares.Clear();
            selectedSquare = null;
        }

        private void HighlightSquare(Square square)
        {
            if (square.Piece != null && square.Canvas != null)
            {
                var ellipse = square.Canvas.Children.OfType<Ellipse>().FirstOrDefault();
                if (ellipse != null)
                {
                    ellipse.Stroke = Brushes.Red;
                    ellipse.StrokeThickness = 3;
                }
            }
            else if (square.Canvas != null)
            {
                square.Canvas.Background = Brushes.LightYellow;
            }
        }

        private void UnhighlightSquare(Square square)
        {
            square.render();
        }

        private void PidsvitytyHody(List<Square> squares)
        {
            foreach (var sq in squares)
            {
                sq.Pidsvitka();
                highlightedSquares.Add(sq);
            }
        }

        public List<Square> GetValidMoves(Square from)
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

            if (from.Piece.IsDama)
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
            if (from.Piece == null) return moves;

            if (from.Piece.IsDama)
                moves.AddRange(GetCaptureMovesForDama(from, new List<Square>(), new HashSet<Square>()));
            else
                moves.AddRange(GetCaptureMovesForRegular(from, new List<Square>(), new HashSet<Square>()));

            return moves;
        }

        private List<MoveInfo> GetCaptureMovesForRegular(Square from, List<Square> capturedSoFar, HashSet<Square> visited)
        {
            var moves = new List<MoveInfo>();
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

                    if (from.Piece != null &&
     midSquare != null && midSquare.Piece != null &&
     landingSquare != null && landingSquare.Piece == null &&
     midSquare.Piece.Color != from.Piece.Color &&
     !capturedSoFar.Contains(midSquare) &&
     !visited.Contains(landingSquare))
                    {
                        var newCaptured = new List<Square>(capturedSoFar) { midSquare };
                        var newVisited = new HashSet<Square>(visited) { landingSquare };
                        var further = GetCaptureMovesForRegular(landingSquare, newCaptured, newVisited);

                        if (further.Count > 0)
                            moves.AddRange(further);
                        else
                            moves.Add(new MoveInfo { From = from, To = landingSquare, Captured = newCaptured });
                    }
                }
            }

            return moves;
        }

        private List<MoveInfo> GetCaptureMovesForDama(Square from, List<Square> capturedSoFar, HashSet<Square> visited)
        {
            var moves = new List<MoveInfo>();
            if (from == null || from.Piece == null) return moves;  

            int[] directions = { -1, 1 };
            foreach (int dr in directions)
            {
                foreach (int dc in directions)
                {
                    moves.AddRange(FindDamaCapturesInDirection(from, dr, dc, capturedSoFar, visited));
                }
            }
            return moves;
        }

        private List<MoveInfo> FindDamaCapturesInDirection(Square from, int dr, int dc, List<Square> capturedSoFar, HashSet<Square> visited)
        {
            var moves = new List<MoveInfo>();
            int r = from.Row + dr;
            int c = from.Col + dc;

            Square enemyPiece = null; 

            while (true)
            {
                var sq = board.GetSquare(r, c);
                if (sq == null) break;

                if (sq.Piece == null)
                {
                    if (enemyPiece != null)
                    {
                        if (!visited.Contains(sq))
                        {
                            var newCaptured = new List<Square>(capturedSoFar) { enemyPiece };
                            var newVisited = new HashSet<Square>(visited) { sq };

                            var furtherMoves = GetCaptureMovesForDama(sq, newCaptured, newVisited);
                            if (furtherMoves.Count > 0)
                                moves.AddRange(furtherMoves);
                            else
                                moves.Add(new MoveInfo { From = from, To = sq, Captured = newCaptured });
                        }
                    }
                }
                else
                {
                  
                    if (sq.Piece.Color == from.Piece.Color)
                    {
                        break;
                    }
                    else
                    {
                        if (enemyPiece == null)
                        {
                            enemyPiece = sq; 
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                r += dr;
                c += dc;
            }

            return moves;
        }

        private void ZdiisnytyKhid(Square from, Square to)
        {
            var forcedCaptures = GetAllForcedCaptures();
            bool wasDamaBeforeMove = from.Piece.IsDama;
            List<(Square, Piece)> capturedPieces = new();
            var moveInfo = forcedCaptures.FirstOrDefault(m => m.From == from && m.To == to);

            if (moveInfo.From != null)
            {
                foreach (var captured in moveInfo.Captured)
                {
                    if (captured.Piece != null)
                    {
                        capturedPieces.Add((captured, captured.Piece));
                        updateCaptureCounter?.Invoke(captured.Piece.Color); 
                    }
                    captured.RemovePiece();
                }

                to.PlacePiece(from.Piece);
                from.RemovePiece();
                TryPromoteToDama(to);
                game.RecordMove(new MoveRecord(from, to, capturedPieces, wasDamaBeforeMove));

                var furtherCaptures = GetCaptureMoves(to);
                if (furtherCaptures.Count > 0)
                {
                    SelectSquare(to);
                }
                else
                {
                    game.SwitchTurn();
                    game.CheckForWin();
                }
            }
            else
            {
                to.PlacePiece(from.Piece);
                from.RemovePiece();
                TryPromoteToDama(to);
                game.RecordMove(new MoveRecord(from, to, capturedPieces, wasDamaBeforeMove));
                game.SwitchTurn();
                game.CheckForWin();
            }
        }

        private void TryPromoteToDama(Square square)
        {
            if (square.Piece == null || square.Piece.IsDama) return;

            if (square.Piece.Color == PieceColor.White && square.Row == 0)
                square.Piece.IsDama = true;
            else if (square.Piece.Color == PieceColor.Black && square.Row == game.Board.Size - 1)
                square.Piece.IsDama = true;

            square.render();
        }

        public List<Square> GetCapturedSquaresForMove(Square from, Square to)
        {
            var captured = new List<Square>();
            if (from.Piece == null) return captured;

            int dr = Math.Sign(to.Row - from.Row);
            int dc = Math.Sign(to.Col - from.Col);
            int r = from.Row + dr;
            int c = from.Col + dc;

            while (r != to.Row && c != to.Col)
            {
                var mid = board.GetSquare(r, c);
                if (mid.Piece != null && mid.Piece.Color != from.Piece.Color)
                    captured.Add(mid);

                r += dr;
                c += dc;
            }

            return captured;
        }
    }
}
