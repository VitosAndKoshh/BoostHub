namespace Core.Features.Booster.Create;

public sealed class Mapping
{
    public static Command ToCommand(Request request)
        => new(request.Nickname, request.DiscordNickname);
}
