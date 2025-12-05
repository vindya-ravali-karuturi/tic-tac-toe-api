using MediatR;

namespace TicTacToe.Application.User.Commands
{
    public record RegisterUserCommand : IRequest<Unit>;

    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Unit>
    {
        public Task<Unit> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {

            return Task.FromResult(Unit.Value);
        }
    }
}
