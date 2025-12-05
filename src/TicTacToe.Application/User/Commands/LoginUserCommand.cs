using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.Application.Context;
using TicTacToe.Application.Exceptions;
using TicTacToe.Domain.Entities;

namespace TicTacToe.Application.User.Commands
{
    public record LoginUserCommand(LoginUserDto User) : IRequest<Unit>;
    
    public class LoginUserCommandHandler(IEntityContext entityContext) : IRequestHandler<LoginUserCommand, Unit>
    {
        public Task<Unit> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = entityContext.Users.FirstOrDefault(u => u.Username == request.User.Email);
            if(user == null)
            {
                throw new EntityNotFoundException(nameof(Domain.Entities.User), $"{request.User.Email}");
            }
            return Task.FromResult(Unit.Value);
        }
    }
}
