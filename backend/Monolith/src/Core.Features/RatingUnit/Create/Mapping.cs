using Mapster;

namespace Core.Features.RatingUnit.Create;

public class Mapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Request, Command>();
    }
}