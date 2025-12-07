using TicTacToe.Application.User.Contracts;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Contracts
{
    public class GamePlayerDto
    {
        public Guid UserId { get; set; }
        public Guid GameId { get; set; }
        public Symbol Symbol { get; set; }
        public UserDto User { get; set; } = null!;
    }
}
