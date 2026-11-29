namespace Core.Features.GamePlatform.Get;

public sealed record Projection(
    Guid Id,
    string Name,
    string Code
);