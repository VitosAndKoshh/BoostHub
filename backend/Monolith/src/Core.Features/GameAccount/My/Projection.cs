namespace Core.Features.GameAccount.My;

public sealed record Projection(
    Guid Id,
    Guid GameId,
    string GameName,
    int RatingValue,
    string RatingUnit);
