using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using TicTacToe.Application.Context;

namespace TicTacToe.Application.User.Commands
{
    public record RegisterUserCommand(RegisterUserDto User) : IRequest<Unit>;

    public class RegisterUserCommandHandler(IEntityContext entityContext, IMapper mapper) : IRequestHandler<RegisterUserCommand, Unit>
    {
        public async Task<Unit> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user  = mapper.Map<Domain.Entities.User>(request.User);

            entityContext.Users.Add(user);
            await entityContext.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
