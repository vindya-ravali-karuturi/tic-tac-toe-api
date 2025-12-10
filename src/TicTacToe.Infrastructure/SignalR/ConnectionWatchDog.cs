using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicTacToe.Application.User.Commands;

namespace TicTacToe.Infrastructure.SignalR
{
    // Watchdog service to monitor user connections and handle disconnections
    public class ConnectionWatchdog(IServiceProvider serviceProvider) : BackgroundService
    {

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;

                foreach (var kvp in GameHub.LastSeen)
                {
                    var userId = kvp.Key;
                    var lastSeen = kvp.Value;

                    if (now - lastSeen > TimeSpan.FromMinutes(1))
                    {
                        // declare opponent as game winner if user is in a game
                        using var scope = serviceProvider.CreateScope();
                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                        await mediator.Send(new LogoutUserCommand(userId, false));

                        GameHub.LastSeen.TryRemove(userId, out _);
                    }
                }

                await Task.Delay(5000, stoppingToken);
            }
        }
    }

}
