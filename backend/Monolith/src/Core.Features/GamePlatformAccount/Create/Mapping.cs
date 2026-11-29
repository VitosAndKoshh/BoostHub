namespace Core.Features.GamePlatformAccount.Create;

public static class Mapping
{
    public static Command ToCommand(Request request)
        => new(request.GamePlatformId, request.PlatformAccountId);
}