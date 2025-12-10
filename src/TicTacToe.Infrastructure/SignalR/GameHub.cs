using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;
using TicTacToe.Application.User.Commands;

namespace TicTacToe.Infrastructure.SignalR
{
    public class GameHub(IServiceProvider serviceProvider) : Hub
    {
        public static ConcurrentDictionary<string, DateTime> LastSeen = new ConcurrentDictionary<string, DateTime>();

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            LastSeen[userId] = DateTime.UtcNow;
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier!;

            using var scope = serviceProvider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            await mediator.Send(new LogoutUserCommand(userId, false));

            await base.OnDisconnectedAsync(exception);
        }

        public Task Heartbeat()
        {
            LastSeen[Context.UserIdentifier] = DateTime.UtcNow;
            return Task.CompletedTask;
        }
    }
}
