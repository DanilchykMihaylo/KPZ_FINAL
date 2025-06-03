using System;
using System.Collections.Generic;
using System.Linq;

namespace checkers
{
    public class BotPlayer
    {
        private readonly Game game;
        private readonly MoveHandler moveHandler;
        private readonly Board board;
        private static readonly Random rng = new Random();

        public BotPlayer(Game game, MoveHandler moveHandler)
        {
            this.game = game;
            this.moveHandler = game.MoveHandler;
            this.board = game.Board;
        }

        public void MakeMove()
        {
            if (game.CurrentTurn != PieceColor.Black)
                return;

            var possibleMoves = OtrymatyMozhlyviHodi();
            if (possibleMoves.Count == 0)
                return;

            int maxCaptures = possibleMoves.Max(m => m.Captured.Count);
            var bestMoves = possibleMoves.Where(m => m.Captured.Count == maxCaptures).ToList();

            var bestMovesSorted = bestMoves.OrderByDescending(m => m.To.Row).ToList();

            double randomness = 0.2;
            (Square From, Square To, List<Square> Captured) selectedMove;
            if (rng.NextDouble() < randomness)
            {
                selectedMove = bestMoves[rng.Next(bestMoves.Count)];
            }
            else
            {
                selectedMove = bestMovesSorted.First();
            }

            moveHandler.HandleClick(selectedMove.From);
            moveHandler.HandleClick(selectedMove.To);
        }

        private List<(Square From, Square To, List<Square> Captured)> OtrymatyMozhlyviHodi()
        {
            var moves = new List<(Square, Square, List<Square>)>();

            for (int row = 0; row < board.Size; row++)
            {
                for (int col = 0; col < board.Size; col++)
                {
                    var square = board.GetSquare(row, col);
                    if (square.Piece != null && square.Piece.Color == PieceColor.Black)
                    {
                        var targets = moveHandler.GetValidMoves(square);
                        foreach (var target in targets)
                        {
                            var captured = moveHandler.GetCapturedSquaresForMove(square, target);
                            moves.Add((square, target, captured));
                        }
                    }
                }
            }

            return moves;
        }
    }
}
