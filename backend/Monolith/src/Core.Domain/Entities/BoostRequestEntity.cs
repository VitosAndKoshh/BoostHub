using Core.Domain.Enums;
using Core.Domain.Errors.BoostRequest;
using Core.Domain.Exceptions;
using Core.Domain.ValueObjects;

namespace Core.Domain.Entities;

public sealed class BoostRequestEntity : EntityBase<Guid>
{
    // For EF Core
    private BoostRequestEntity()
    {
        Price = null!;
        RatingRange = null!;
        Description = null!;
        MaxCompletionDuration = null!;
    }

    private BoostRequestEntity(
        Guid customerId,
        Guid gameId,
        Price price,
        RatingRange ratingRange,
        string description,
        MaxCompletionDuration maxCompletionDuration)
    {
        CustomerId = customerId;
        GameId = gameId;
        Price = price;
        RatingRange = ratingRange;
        Description = description;
        MaxCompletionDuration = maxCompletionDuration;
        RequestedAt = DateTimeOffset.UtcNow;
        Status = BoostRequestStatus.Open;
    }

    public Guid CustomerId { get; init; }
    public Guid GameId { get; init; }
    public Price Price { get; init; }
    public RatingRange RatingRange { get; init; }
    public string Description { get; init; }
    public MaxCompletionDuration MaxCompletionDuration { get; init; }
    public DateTimeOffset RequestedAt { get; init; }
    public BoostRequestStatus Status { get; private set; }

    public static BoostRequestEntity Create(
        Guid customerId,
        Guid gameId,
        RatingRange ratingRange,
        Price price,
        string description,
        MaxCompletionDuration maxCompletionDuration)
    {
        if (customerId == Guid.Empty)
            throw new DomainException(BoostRequestErrors.InvalidCustomerId);

        if (gameId == Guid.Empty)
            throw new DomainException(BoostRequestErrors.InvalidGameId);

        if (price is null)
            throw new DomainException(BoostRequestErrors.InvalidPrice);

        if (ratingRange is null)
            throw new DomainException(BoostRequestErrors.InvalidRatingRange);

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException(BoostRequestErrors.InvalidDescription);

        if (maxCompletionDuration is null)
            throw new DomainException(BoostRequestErrors.InvalidMaxCompletionDuration);

        return new BoostRequestEntity(
            customerId,
            gameId,
            price,
            ratingRange,
            description.Trim(),
            maxCompletionDuration);
    }

    public void Close()
    {
        EnsureOpen();
        Status = BoostRequestStatus.Closed;
    }

    public void Cancel()
    {
        EnsureOpen();
        Status = BoostRequestStatus.Cancelled;
    }

    private void EnsureOpen()
    {
        switch (Status)
        {
            case BoostRequestStatus.Open:
                return;

            case BoostRequestStatus.Closed:
                throw new DomainException(BoostRequestErrors.RequestAlreadyClosed);

            case BoostRequestStatus.Cancelled:
                throw new DomainException(BoostRequestErrors.RequestAlreadyCancelled);

            default:
                throw new DomainException(BoostRequestErrors.InvalidStatus);
        }
    }
}
