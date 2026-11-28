using Core.Abstractions.Errors;

namespace Core.Domain.Errors.OrderConfirmation;

public static class OrderConfirmationErrors
{
    public static Error NotFound =>
        new(
            OrderConfirmationCodes.NotFound,
            ErrorType.NotFound,
            "Order confirmation was not found");

    public static Error InvalidOrderId =>
        new(
            OrderConfirmationCodes.InvalidOrderId,
            ErrorType.Validation,
            "Invalid order ID");

    public static Error BoosterAlreadyConfirmed =>
        new(
            OrderConfirmationCodes.BoosterAlreadyConfirmed,
            ErrorType.Conflict,
            "Booster has already confirmed order completion");

    public static Error CustomerAlreadyConfirmed =>
        new(
            OrderConfirmationCodes.CustomerAlreadyConfirmed,
            ErrorType.Conflict,
            "Customer has already confirmed order completion");
}