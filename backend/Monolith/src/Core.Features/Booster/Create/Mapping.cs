using Mapster;

namespace Core.Features.Booster.Create;

public sealed class Mapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Result, Response>();
    }

    public static Command ToCommand(Request request)
        => new(request.Nickname, request.DiscordNickname);
}
