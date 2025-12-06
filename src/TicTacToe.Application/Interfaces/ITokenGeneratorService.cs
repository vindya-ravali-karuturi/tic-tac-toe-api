using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Application.Interfaces
{
    public interface ITokenGeneratorService
    {
        string GenerateJwtToken(Domain.Entities.User user, IConfiguration config);
    }
}
