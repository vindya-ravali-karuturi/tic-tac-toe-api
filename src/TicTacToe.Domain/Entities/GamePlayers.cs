using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Domain.Entities
{
    public class GamePlayer : EntityWithGuid
    {
        public Guid UserId { get; set; }
        public Guid GameId { get; set; }
        public Symbol Symbol { get; set; }

        public Game Game { get; set; } = null!;
        public User User { get; set; } = null!;
    }

    public enum Symbol
    {
        X,
        O
    }
}
