using Core.Abstractions.Results;

namespace Core.Application.Ports.Security;

public interface IPasswordHasher
{
    ResultBase<string> HashPassword(string password);
    ResultBase VerifyHashedPassword(string password, string hashedPassword);
}