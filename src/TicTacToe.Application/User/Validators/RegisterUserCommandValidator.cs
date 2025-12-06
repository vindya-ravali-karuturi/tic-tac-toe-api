using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Application.Context;
using TicTacToe.Application.User.Commands;

namespace TicTacToe.Application.User.Validators
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        private readonly IEntityContext _context;
        public RegisterUserCommandValidator(IEntityContext entityContext)
        {
            _context = entityContext;

            RuleFor(command => command.User.Email)
                .MustAsync(CheckEmailExists).WithMessage("Email already exists.");

            RuleFor(command => command.User.FirstName)
                .NotEmpty().WithMessage("FirstName is required.");

            RuleFor(command => command.User.LastName)
                .NotEmpty().WithMessage("LastName is required.");

            RuleFor(command => new LoginUserCommand(new LoginUserDto() { Email = command.User.Email, Password = command.User.Password })).SetValidator(new LoginUserCommandValidator());
        }

        private async Task<bool> CheckEmailExists(string email, CancellationToken ct)
        {
            return !await _context.Users.AnyAsync(u => u.Email == email, ct);
        }
    }
}
