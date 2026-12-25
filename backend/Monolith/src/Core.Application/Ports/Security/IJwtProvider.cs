using Core.Domain.Account;

namespace Core.Application.Ports.Security;

public interface IJwtProvider
{
    string Generate(Guid userId, IEnumerable<CommonAccountRole> roleNames);
}