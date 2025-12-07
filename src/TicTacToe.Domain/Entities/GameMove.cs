using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Domain.Entities
{
    public class GameMove : EntityWithGuid
    {
        public Guid GameId { get; set; }
        public Guid UserId { get; set; }
        public int Position { get; set; }
        public Symbol Symbol { get; set; }

        public Game Game { get; set; }
        public User User { get; set; }
    }
}
