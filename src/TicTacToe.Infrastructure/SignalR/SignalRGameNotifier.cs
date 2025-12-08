using Microsoft.AspNetCore.SignalR;
using TicTacToe.Application.Interfaces;


namespace TicTacToe.Infrastructure.SignalR
{
    public class SignalRGameNotifier : IHubNotifier
    {
        private readonly IHubContext<GameHub> _hubContext;

        // HubContext is injected here, in Infrastructure layer
        public SignalRGameNotifier(IHubContext<GameHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task NotifyGameCreated()
        {
            // Call the Hub to notify clients
            return _hubContext.Clients.All.SendAsync(TicTacToe.Domain.Constants.SignalR.SignalREvents.GameCreated);
        }

        public Task NotifyMove(string[] guids, int[]? winner)
        {
            return _hubContext.Clients.Users(guids).SendAsync(TicTacToe.Domain.Constants.SignalR.SignalREvents.MoveMade, winner);
        }

        public Task NotifyGameStarted(string guid, string gameId)
        {
            return _hubContext.Clients.User(guid).SendAsync(TicTacToe.Domain.Constants.SignalR.SignalREvents.GameStarted, gameId);
        }
    }
}
