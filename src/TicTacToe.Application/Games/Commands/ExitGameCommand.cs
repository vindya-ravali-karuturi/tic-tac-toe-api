using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.Application.Context;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.Interfaces;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Commands
{
    public record ExitGameCommand(Guid GameId, Guid UserId) : IRequest<bool>;

    public class ExitGameCommandHandler(IEntityContext entityContext, IHubNotifier hubNotifier) : IRequestHandler<ExitGameCommand, bool>
    {
        public async Task<bool> Handle(ExitGameCommand request, CancellationToken cancellationToken)
        {
            var game = await entityContext.Game.Include(g => g.GamePlayers).FirstOrDefaultAsync(g => g.Id == request.GameId, cancellationToken);

            // Validate game existence
            if (game == null)
            {
                throw new EntityNotFoundException(nameof(game), request.GameId.ToString());
            }

            // Validate player existence in the game
            var player = game.GamePlayers.FirstOrDefault(gp => gp.UserId == request.UserId);
            if (player == null)
            {
                throw new EntityNotFoundException("Player not found in the game", request.UserId.ToString());
            }

            // Set the opponent as the winner
            var opponent = game.GamePlayers.FirstOrDefault(gp => gp.UserId != request.UserId);
            game.WinnerUserId = opponent != null ? opponent.UserId : null;
            game.Status = GameStatus.Completed;
            await entityContext.SaveChangesAsync(cancellationToken);

            var users = game.GamePlayers.Select(p => p.UserId).Select(g => g.ToString()).ToArray();

            await hubNotifier.NotifyMove(users, null);
            return await Task.FromResult(true);
        }
    }

}
