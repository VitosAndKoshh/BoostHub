using Core.Domain.Errors.GameAccount;
using FluentValidation;

namespace Core.Features.GameAccount.Create;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.PlatformAccountId)
            .NotEmpty()
            .WithMessage("Invalid platform account id").WithErrorCode(GameAccountCodes.InvalidPlatformAccountId.Value);
        
        RuleFor(x => x.GameId)
            .NotEmpty()
            .WithMessage("Invalid game id").WithErrorCode(GameAccountCodes.InvalidGameId.Value);
    }
}