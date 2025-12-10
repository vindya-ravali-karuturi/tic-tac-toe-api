using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using TicTacToe.Application.Context;
using TicTacToe.Application.Games.Contracts;
using TicTacToe.Application.Interfaces;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Commands
{
    public record CreateGameCommand(GameDto game) : IRequest<GameDto>;

    public class CreateGameCommandHandler(IMapper mapper, IEntityContext entityContext, IHubNotifier hubNotifier) : IRequestHandler<CreateGameCommand, GameDto>
    {
        public async Task<GameDto> Handle(CreateGameCommand request, CancellationToken cancellationToken)
        {
            var game = mapper.Map<Game>(request.game);
            
            // add game
            entityContext.Game.Add(game);

            // add game player for the creator
            var gamePlayer = new GamePlayer
            {
                GameId = game.Id,
                UserId = game.CreatedByUserId,
                Symbol = request.game.Symbol
            };

            entityContext.GamePlayer.Add(gamePlayer);

            await entityContext.SaveChangesAsync(cancellationToken);

           await hubNotifier.NotifyGameCreated();

            return mapper.Map<GameDto>(game);
        }
    }

}
