using Mapster;

namespace Core.Features.Auth.Register;

public class Mapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Result, Response>();
    }
}