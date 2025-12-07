using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Domain.Constants
{
    public class SignalR
    {
        public static class SignalREvents
        {
            public const string GameCreated = "GameCreated";
            public const string MoveMade = "MoveMade";
            public const string GameStarted = "GameStarted";
        }
    }
}
