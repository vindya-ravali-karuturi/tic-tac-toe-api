using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicTacToe.Application.Games.Commands;

namespace TicTacToe.Application.Games.Validators
{
    public class CreateGameCommandValidator : AbstractValidator<CreateGameCommand>
    {
        public CreateGameCommandValidator()
        {
            RuleFor(x => x.game).NotNull();
            RuleFor(x => x.game.Name)
                .NotEmpty().WithMessage("Game name is required.")
                .MaximumLength(100).WithMessage("Game name must not exceed 100 characters.");
            RuleFor(x => x.game.CreatedByUserId)
                .NotEqual(Guid.Empty).WithMessage("CreatedByUserId must be a valid GUID.");
            RuleFor(x => x.game.CurrentTurnUserId)
                .NotEqual(Guid.Empty).WithMessage("CurrentTurnUserId must be a valid GUID.");
        }
    }
}
