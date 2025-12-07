using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TicTacToe.Application.User.Contracts;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Contracts
{
    public class GameDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid CurrentTurnUserId { get; set; }
        public Guid? WinnerUserId { get; set; }
        public GameStatus Status { get; set; }
        public Symbol Symbol { get; set; }

        public UserDto? CreatedByUser { get; set; }
        public List<GamePlayerDto> GamePlayers { get; set; } = new List<GamePlayerDto>();
        public List<GameMoveDto> GameMoves { get; set; } = new List<GameMoveDto>();
    }
}
