using MediatR;
using Microsoft.AspNetCore.SignalR;
using TicTacToe.Application.User.Commands;

namespace TicTacToe.Infrastructure.SignalR
{
    public class GameHub(IMediator mediator) : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            Console.WriteLine($"User connected: {userId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier!;
            await mediator.Send(new LogoutUserCommand(userId));
            await base.OnDisconnectedAsync(exception);
        }
    }
}
