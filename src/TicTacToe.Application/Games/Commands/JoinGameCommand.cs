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
    public record JoinGameCommand(Guid UserId, Guid GameId) : IRequest<GameDto>;

    public class JoinGameCommandHandler(IEntityContext entityContext, IMapper mapper, IHubNotifier hubNotifier) : IRequestHandler<JoinGameCommand, GameDto>
    {
        public async Task<GameDto> Handle(JoinGameCommand request, CancellationToken cancellationToken)
        {
            var game = await entityContext.Game.Include(g => g.GamePlayers).FirstOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);

            // Validate game existence and status
            if (game == null || game.Status != GameStatus.WaitingForPlayers)
            {
                throw new EntityNotFoundException(nameof(Game), $"{request.GameId}");
            }
            
            var secondPlayerSymbol = await ValidateUserCanGame(game, request, cancellationToken);
            var newPlayer = new GamePlayer
            {
                GameId = game.Id,
                UserId = request.UserId,
                Symbol = secondPlayerSymbol
            };
            entityContext.GamePlayer.Add(newPlayer);
            game.Status = GameStatus.InProgress;
            await entityContext.SaveChangesAsync(cancellationToken);
            // Notify via hub that the game has started
            await hubNotifier.NotifyGameStarted(game.CreatedByUserId.ToString(), game.Id.ToString());
            return mapper.Map<GameDto>(game);
        }

        private async Task<Symbol> ValidateUserCanGame(Game game, JoinGameCommand request, CancellationToken cancellationToken)
        {
            var existingPlayer = game.GamePlayers.FirstOrDefault(gp => gp.UserId == request.UserId);

            // Check if the user is already a player in the game
            if (existingPlayer != null)
            {
                throw new OperationInValidException("User is already a player in the game.");
            }

            var currentUserGames = await entityContext.GamePlayer.Include(gp => gp.Game)
                    .Where(gp => gp.UserId == request.UserId && gp.Game.Status == GameStatus.InProgress)
                    .ToListAsync(cancellationToken);

            // Check if the user is already playing another game
            if (currentUserGames.Count > 0)
            {
                throw new OperationInValidException("User already playing another game");
            }

            var firstPlayer = game.GamePlayers.FirstOrDefault();

            // Check if the first player is playing another game
            if (firstPlayer != null)
            {
                var fetchUserGames = await entityContext.GamePlayer.Include(gp => gp.Game)
                    .Where(gp => gp.UserId == firstPlayer.UserId && gp.Game.Status == GameStatus.InProgress)
                    .ToListAsync(cancellationToken);
                if (fetchUserGames.Any())
                {
                    throw new OperationInValidException("User is already playing another game.");
                }
            }
            var secondPlayerSymbol = firstPlayer != null && firstPlayer.Symbol == Symbol.X ? Symbol.O : Symbol.X;
            return secondPlayerSymbol;
        }
    }
}
