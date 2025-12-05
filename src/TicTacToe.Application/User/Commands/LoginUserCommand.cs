using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Application.User.Commands
{
    public record LoginUserCommand : IRequest<Unit>;
    
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Unit>
    {
        public Task<Unit> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Unit.Value);
        }
    }
}
