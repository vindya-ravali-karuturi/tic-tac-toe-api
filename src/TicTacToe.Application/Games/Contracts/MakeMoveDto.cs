using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Application.Games.Contracts
{
    public class MakeMoveDto
    {
        public int Position { get; set; }
        public Guid PlayerId { get; set; }
    }
}
