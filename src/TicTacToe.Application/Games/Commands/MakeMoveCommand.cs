using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Context;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.Games.Contracts;
using TicTacToe.Application.Interfaces;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Commands
{
    public record MakeMoveCommand(MakeMoveDto Move, Guid GameId) : IRequest<GameDto>;

    public class MakeMoveCommandHandler(IEntityContext entityContext, IMapper mapper, IHubNotifier hubNotifier) : IRequestHandler<MakeMoveCommand, GameDto>
    {
        public async Task<GameDto> Handle(MakeMoveCommand request, CancellationToken cancellationToken)
        {
            var game = await entityContext.Game
            .Include(g => g.GamePlayers).ThenInclude(gp => gp.User)
            .Include(g => g.GameMoves)
            .FirstOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);

            if (game == null) throw new EntityNotFoundException(nameof(game), $"{request.GameId}");

            // additional validations
            ValidateMove(game, request);

            var move = new GameMove
            {
                GameId = request.GameId,
                UserId = request.Move.PlayerId,
                Position = request.Move.Position,
                Symbol = game.GamePlayers.First(p => p.UserId == request.Move.PlayerId).Symbol,
            };
            entityContext.GameMove.Add(move);
            await entityContext.SaveChangesAsync(cancellationToken);

            // Updating game moves table
            var board = new string[9];

            foreach (var m in game.GameMoves)
            {
                board[m.Position] = m.Symbol.ToString();
            }                

            // Check for winner
            var winnerSequence = CheckWinner(board);
            // if winner found, update game status and winner
            if (winnerSequence != null)
            {
                var symbol = board[winnerSequence[0]];
                game.WinnerUserId = game.GamePlayers.First(p => p.Symbol.ToString() == symbol).UserId;
                game.Status = GameStatus.Completed;
            }
            // Check for draw
            else if (board.All(p => p != null))
            {
                game.Status = GameStatus.Completed;
            }
            // No winner or draw, continue game
            else
            {
                var nextPlayer = game.GamePlayers.First(p => p.UserId != request.Move.PlayerId);
                game.CurrentTurnUserId = nextPlayer.UserId;
            }

            await entityContext.SaveChangesAsync(cancellationToken);

            var users = game.GamePlayers.Select(p => p.UserId.ToString()).ToArray();
            // Notify players about the move
            await hubNotifier.NotifyMove(users, winnerSequence);
            return mapper.Map<GameDto>(game);
        }

        private int[]? CheckWinner(string[] board)
        {
            int[][] winPatterns =
            {
                new[] {0,1,2},
                new[] {3,4,5},
                new[] {6,7,8},
                new[] {0,3,6},
                new[] {1,4,7},
                new[] {2,5,8},
                new[] {0,4,8},
                new[] {2,4,6}
            };

            foreach (var p in winPatterns)
            {
                var a = board[p[0]];
                var b = board[p[1]];
                var c = board[p[2]];
                if (!string.IsNullOrEmpty(a) && a == b && b == c)
                    return p;
            }
            return null;
        }

        private void ValidateMove(Game game, MakeMoveCommand request)
        {
            if (game.Status == GameStatus.Completed) throw new OperationInValidException("Game ended");
            if (game.CurrentTurnUserId != request.Move.PlayerId) throw new OperationInValidException("Not your turn");
            if (game.GameMoves.Any(m => m.Position == request.Move.Position)) throw new OperationInValidException("Position already taken");
        }
    }
}
