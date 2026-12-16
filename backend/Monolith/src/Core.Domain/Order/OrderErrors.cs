using Core.Abstractions.Errors;

namespace Core.Domain.Order;

public static class OrderErrors
{
    public static Error InvalidOfferId =>
        new(OrderCodes.InvalidOfferId, ErrorType.Validation, "The offer ID is invalid");

    public static Error InvalidCustomerId =>
        new(OrderCodes.InvalidCustomerId, ErrorType.Validation, "The customer ID is invalid");

    public static Error InvalidBoosterId =>
        new(OrderCodes.InvalidBoosterId, ErrorType.Validation, "The booster ID is invalid");

    public static Error InvalidAgreedPrice =>
        new(OrderCodes.InvalidAgreedPrice, ErrorType.Validation, "The agreed price is invalid");

    public static Error InvalidMaxCompletionDuration =>
        new(
            OrderCodes.InvalidMaxCompletionDuration,
            ErrorType.Validation,
            "The maximum completion duration is invalid");

    public static Error InvalidStatusTransition =>
        new(OrderCodes.InvalidStatusTransition, ErrorType.Conflict, "The order status transition is not allowed");
    
    public static Error NotFound =>
        new(OrderCodes.NotFound, ErrorType.NotFound, "The order was not found");
    
    public static Error NotOrderBooster =>
        new(OrderCodes.NotOrderBooster, ErrorType.Conflict, "The order does not belong to the booster");
    
    public static Error NotOrderCustomer =>
        new(OrderCodes.NotOrderCustomer, ErrorType.Conflict, "The order does not belong to the customer");

    public static Error DisputeNotFound =>
        new(
            OrderCodes.DisputeNotFound,
            ErrorType.NotFound,
            "The order dispute was not found");

    public static Error InvalidOrderId =>
        new(
            OrderCodes.InvalidOrderId,
            ErrorType.Validation,
            "The order ID is invalid");

    public static Error InvalidInitiatedByAccountId =>
        new(
            OrderCodes.InvalidInitiatedByAccountId,
            ErrorType.Validation,
            "The initiating account ID is invalid");

    public static Error InvalidReason =>
        new(
            OrderCodes.InvalidReason,
            ErrorType.Validation,
            "The dispute reason is required");

    public static Error InvalidAdminAccountId =>
        new(
            OrderCodes.InvalidAdminAccountId,
            ErrorType.Validation,
            "The admin account ID is invalid");

    public static Error InvalidResolution =>
        new(
            OrderCodes.InvalidResolution,
            ErrorType.Validation,
            "The dispute resolution is invalid");

    public static Error AlreadyResolved =>
        new(
            OrderCodes.AlreadyResolved,
            ErrorType.Conflict,
            "The dispute has already been resolved");
    
    public static Error ConfirmationNotFound =>
        new(
            OrderCodes.ConfirmationNotFound,
            ErrorType.NotFound,
            "The order confirmation was not found");
    
    public static Error BoosterAlreadyConfirmed =>
        new(
            OrderCodes.BoosterAlreadyConfirmed,
            ErrorType.Conflict,
            "The booster has already confirmed order completion");

    public static Error CustomerAlreadyConfirmed =>
        new(
            OrderCodes.CustomerAlreadyConfirmed,
            ErrorType.Conflict,
            "The customer has already confirmed order completion");
}
