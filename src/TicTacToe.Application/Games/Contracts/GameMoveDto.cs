using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Contracts
{
    public class GameMoveDto
    {
        public int Position { get; set; }
        public Guid GameId { get; set; }
        public Guid UserId { get; set; }
        public Symbol Symbol { get; set; }

    }
}
