using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Application.Interfaces
{
    public interface IHubNotifier
    {
        Task NotifyGameCreated();
    }
}
