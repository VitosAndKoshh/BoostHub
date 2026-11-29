using Core.Domain.Errors.Booster;
using FluentValidation;

namespace Core.Features.Booster.Create;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.DiscordNickname)
            .NotEmpty()
            .WithMessage("Invalid discord nickname")
            .WithErrorCode(BoosterCodes.InvalidDiscordNickname.Value);
    }
}
