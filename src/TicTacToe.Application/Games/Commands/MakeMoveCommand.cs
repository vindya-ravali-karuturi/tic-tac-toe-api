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
            if (game.Status == GameStatus.Completed) throw new InvalidOperationException("Game ended");
            if (game.CurrentTurnUserId != request.Move.PlayerId) throw new InvalidOperationException("Not your turn");
            if (game.GameMoves.Any(m => m.Position == request.Move.Position)) throw new InvalidOperationException("Position already taken");


            var move = new GameMove
            {
                GameId = request.GameId,
                UserId = request.Move.PlayerId,
                Position = request.Move.Position,
                Symbol = game.GamePlayers.First(p => p.UserId == request.Move.PlayerId).Symbol,
            };
            entityContext.GameMove.Add(move);
            await entityContext.SaveChangesAsync(cancellationToken);

            // Build board state
            var board = new string[9];

            foreach (var m in game.GameMoves)
                board[m.Position] = m.Symbol.ToString();

            // Check winner
            var winnerSymbol = CheckWinner(board);
            if (winnerSymbol != null)
            {
                game.WinnerUserId = game.GamePlayers.First(p => p.Symbol.ToString() == winnerSymbol).UserId;
                game.Status = GameStatus.Completed;
            }
            else if (board.All(p => p != null))
            {
                game.Status = GameStatus.Completed;
            }
            else
            {
                // Switch turn
                var nextPlayer = game.GamePlayers.First(p => p.UserId != request.Move.PlayerId);
                game.CurrentTurnUserId = nextPlayer.UserId;
            }

            await entityContext.SaveChangesAsync(cancellationToken);

            var users = game.GamePlayers.Select(p => p.UserId.ToString()).ToArray();
            await hubNotifier.NotifyMove(users);
            return mapper.Map<GameDto>(game);
        }

        private string? CheckWinner(string[] board)
        {
            int[,] winPatterns = new int[,]
            {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
            };

            for (int i = 0; i < winPatterns.GetLength(0); i++)
            {
                var a = winPatterns[i, 0];
                var b = winPatterns[i, 1];
                var c = winPatterns[i, 2];
                if (!string.IsNullOrEmpty(board[a]) && board[a] == board[b] && board[b] == board[c])
                    return board[a];
            }
            return null;
        }
    }
}
