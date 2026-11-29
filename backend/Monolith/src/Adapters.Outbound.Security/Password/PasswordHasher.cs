using Core.Abstractions.Results;
using Core.Application.Ports.Security;
using Core.Domain.Errors.User;

namespace Adapters.Outbound.Security.Password;

public class PasswordHasher : IPasswordHasher
{
    public ResultBase<string> HashPassword(string password)
    {
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        return hashedPassword;
    }

    public ResultBase VerifyHashedPassword(string password, string hashedPassword)
    {
        var result = BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        if (!result)
            return UserErrors.InvalidPasswordValidation;
        
        return ResultBase.Success();
    }
}
