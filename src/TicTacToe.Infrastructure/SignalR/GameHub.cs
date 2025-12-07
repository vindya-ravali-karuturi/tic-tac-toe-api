using Microsoft.AspNetCore.SignalR;

namespace TicTacToe.Infrastructure.SignalR
{
    public class GameHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier; // automatically mapped from "sub"
            Console.WriteLine($"User connected: {userId}");
            await base.OnConnectedAsync();
        }
    }
}
