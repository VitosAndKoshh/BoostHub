using Core.Domain.Account;
using FluentValidation;

namespace Core.Features.GamePlatformAccount.Create;

public sealed class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.PlatformAccountId)
            .NotEmpty()
            .WithMessage("Invalid platform account id").WithErrorCode(AccountCodes.InvalidAccountId.Value);
        
        RuleFor(x => x.GamePlatformId)
            .NotEmpty()
            .WithMessage("Invalid game platform id").WithErrorCode(AccountCodes.InvalidGamePlatformId.Value);
    }
}
