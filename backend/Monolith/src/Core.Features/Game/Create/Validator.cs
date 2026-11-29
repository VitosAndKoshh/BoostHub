using Core.Domain.Errors.Game;
using FluentValidation;

namespace Core.Features.Game.Create;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Invalid game name").WithErrorCode(GameCodes.InvalidName.Value);

        RuleFor(x => x.UnitId)
            .NotNull().WithMessage("Invalid unit Id").WithErrorCode(GameCodes.InvalidUnit.Value);
    }
}