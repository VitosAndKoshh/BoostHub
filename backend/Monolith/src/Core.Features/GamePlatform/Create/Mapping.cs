namespace Core.Features.GamePlatform.Create;

public static class Mapping
{
    public static Command ToCommand(Request request)
        => new(request.Platform);
}