using Mapster;

namespace Core.Features.Auth.Login;

public sealed class Mapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Result, Response>();
    }
}