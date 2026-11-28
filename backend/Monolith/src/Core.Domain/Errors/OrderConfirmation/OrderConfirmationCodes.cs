using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.OrderConfirmation;

public sealed class OrderConfirmationCodes
{
    public static readonly ErrorCode NotFound =
        new("order-confirmation.not-found");

    public static readonly ErrorCode InvalidOrderId =
        new("order-confirmation.invalid-order-id");

    public static readonly ErrorCode BoosterAlreadyConfirmed =
        new("order-confirmation.booster-already-confirmed");

    public static readonly ErrorCode CustomerAlreadyConfirmed =
        new("order-confirmation.customer-already-confirmed");
}