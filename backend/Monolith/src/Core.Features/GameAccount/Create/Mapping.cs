using Mapster;

namespace Core.Features.GameAccount.Create;

public sealed class Mapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Request, Command>();
    }
}