using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.Games.Contracts
{
    public class GameSearchDto
    {
        public List<GameStatus> statuses { get; set; } = new List<GameStatus>();
    }
}
