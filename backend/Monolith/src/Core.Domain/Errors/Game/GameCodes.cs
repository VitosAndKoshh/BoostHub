using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.Game;

public sealed class GameCodes
{
    public static readonly ErrorCode InvalidCode = new ("game.invalid-code");
    public static readonly ErrorCode InvalidName = new ("game.invalid-name");
    public static readonly ErrorCode InvalidUnit = new ("game.invalid-unit");
    public static readonly ErrorCode AlreadyExists = new ("game.already-exists");
    public static readonly ErrorCode NotFound = new ("game.not-found");   
}
