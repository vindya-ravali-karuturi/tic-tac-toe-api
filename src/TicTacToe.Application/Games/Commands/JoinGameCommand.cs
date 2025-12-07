using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Context;
using TicTacToe.Application.Exceptions;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Commands
{
    public record JoinGameCommand(Guid UserId, Guid GameId) : IRequest<Unit>;

    public class JoinGameCommandHandler(IEntityContext entityContext) : IRequestHandler<JoinGameCommand, Unit>
    {
        public async Task<Unit> Handle(JoinGameCommand request, CancellationToken cancellationToken)
        {
            var game = await entityContext.Game.Include(g => g.GamePlayers).FirstOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);

            if (game == null || game.Status != GameStatus.WaitingForPlayers)
            {
                throw new EntityNotFoundException(nameof(Game), $"{request.GameId}");
            }

            var firstPlayer = game.GamePlayers.FirstOrDefault();
            if (firstPlayer != null && firstPlayer.UserId == request.UserId)
            {
                throw new InvalidOperationException("User is already a player in the game.");
            }
            
            var secondPlayerSymbol = firstPlayer != null && firstPlayer.Symbol == Symbol.X ? Symbol.O : Symbol.X;
            var newPlayer = new GamePlayer
            {
                GameId = game.Id,
                UserId = request.UserId,
                Symbol = secondPlayerSymbol
            };
            entityContext.GamePlayer.Add(newPlayer);
            await entityContext.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
