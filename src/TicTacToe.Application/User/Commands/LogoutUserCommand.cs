using MediatR;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Context;
using TicTacToe.Application.Interfaces;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.User.Commands
{
    public record LogoutUserCommand(string UserId, bool logoutUser = true) : IRequest<bool>;

    public class LogoutUserCommandHandler(IEntityContext entityContext, IHubNotifier hubNotifier) : IRequestHandler<LogoutUserCommand, bool>
    {
        public async Task<bool> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
        {
            // Check for active game
            var gameId = await GetUserActiveGame(request.UserId);
            var selectedUser = await entityContext.Users.FirstOrDefaultAsync(u => u.Id.ToString() == request.UserId, cancellationToken);

            var users = Array.Empty<string>();

            // If active game found, set status to completed and set opponent as winner
            if (gameId != null)
            {
                var game = await entityContext.Game
                .Include(g => g.GamePlayers)
                .FirstOrDefaultAsync(g => g.Id == gameId);

                if (game != null && game.Status != GameStatus.Completed)
                {
                    game.Status = GameStatus.Completed;
                    game.WinnerUserId = GetWinner(game, request.UserId);

                    users = game.GamePlayers.Select(p => p.UserId).Select(g => g.ToString()).ToArray();
                }                
            }
            
            if (selectedUser != null && request.logoutUser == true)
            {
                selectedUser.IsLoggedIn = false;
            }
            await entityContext.SaveChangesAsync(cancellationToken);
            // Notify players about game exit
            await hubNotifier.NotifyMove(users, null);
            return true;
        }

        private async Task<Guid?> GetUserActiveGame(string userId)
        {
            var player = await entityContext.GamePlayer
                .Where(p => p.UserId.ToString() == userId && p.Game.Status == GameStatus.InProgress)
                .Select(p => p.GameId)
                .FirstOrDefaultAsync();

            return player;
        }

        private Guid? GetWinner(Game game, string leavingUserId)
        {
            var opponent = game.GamePlayers.FirstOrDefault(p => p.UserId.ToString() != leavingUserId);
            return opponent?.UserId;
        }
    }
}
