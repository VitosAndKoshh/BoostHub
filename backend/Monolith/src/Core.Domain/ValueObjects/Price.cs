using Core.Abstractions.Errors;
using Core.Abstractions.Primitives;
using Core.Domain.Abstractions;

namespace Core.Domain.ValueObjects;

public sealed class Price : ValueObjectBase
{
    // For EF Core
    private Price() { }

    private Price(decimal amount)
    {
        Amount = amount;
    }

    public decimal Amount { get; }

    public static Price Create(decimal amount)
    {
        if (amount < 0)
            throw new DomainException(PriceErrors.NegativeAmount);

        return new Price(amount);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
    }
}

public sealed class PriceCodes
{
    public static readonly ErrorCode NegativeAmount = new("price.negative-amount");
}

public static class PriceErrors
{
    public static Error NegativeAmount =>
        new(PriceCodes.NegativeAmount, ErrorType.Validation, "Price cannot be negative");
}
