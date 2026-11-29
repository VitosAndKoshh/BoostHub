using Mapster;

namespace Core.Features.Offer.Create;

public sealed class Mapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Request, Command>();
    }
}