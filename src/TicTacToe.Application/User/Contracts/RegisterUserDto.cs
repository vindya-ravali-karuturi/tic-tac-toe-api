using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Application.User
{
    public class RegisterUserDto : LoginUserDto
    {
        public string Username { get; set; }
    }
}
