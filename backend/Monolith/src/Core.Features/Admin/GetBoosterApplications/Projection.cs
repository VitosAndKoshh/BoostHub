using Core.Domain.Enums;

namespace Core.Features.Admin.GetBoosterApplications;

public sealed record Projection(
    Guid Id,
    BoosterApplicationStatus Status,
    string DisplayName,
    string DiscordNickname,
    DateTimeOffset CreatedAt
    );
