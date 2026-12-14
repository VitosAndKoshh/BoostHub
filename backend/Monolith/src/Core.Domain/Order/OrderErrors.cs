using Core.Abstractions.Errors;

namespace Core.Domain.Order;

public static class OrderErrors
{
    public static Error InvalidOfferId =>
        new(OrderCodes.InvalidOfferId, ErrorType.Validation, "Invalid offer id");

    public static Error InvalidCustomerId =>
        new(OrderCodes.InvalidCustomerId, ErrorType.Validation, "Invalid customer id");

    public static Error InvalidBoosterId =>
        new(OrderCodes.InvalidBoosterId, ErrorType.Validation, "Invalid booster id");

    public static Error InvalidAgreedPrice =>
        new(OrderCodes.InvalidAgreedPrice, ErrorType.Validation, "Invalid agreed price");

    public static Error InvalidMaxCompletionDuration =>
        new(
            OrderCodes.InvalidMaxCompletionDuration,
            ErrorType.Validation,
            "Invalid maximum completion duration");

    public static Error InvalidStatusTransition =>
        new(OrderCodes.InvalidStatusTransition, ErrorType.Conflict, "Invalid order status transition");
    
    public static Error NotFound =>
        new(OrderCodes.NotFound, ErrorType.NotFound, "Order not found");
    
    public static Error NotOrderBooster =>
        new(OrderCodes.NotOrderBooster, ErrorType.Conflict, "Order is not a booster order");
    
    public static Error NotOrderCustomer =>
        new(OrderCodes.NotOrderCustomer, ErrorType.Conflict, "Order is not a customer order");

    public static Error NotFoundConfirmation =>
        new(OrderCodes.NotFoundConfirmation, ErrorType.NotFound, "Order confirmation not found");
    
    public static Error DisputeNotFound =>
        new(
            OrderCodes.DisputeNotFound,
            ErrorType.NotFound,
            "Order dispute was not found");

    public static Error InvalidOrderId =>
        new(
            OrderCodes.InvalidOrderId,
            ErrorType.Validation,
            "Invalid order ID");

    public static Error InvalidInitiatedByAccountId =>
        new(
            OrderCodes.InvalidInitiatedByAccountId,
            ErrorType.Validation,
            "Invalid initiating account ID");

    public static Error InvalidReason =>
        new(
            OrderCodes.InvalidReason,
            ErrorType.Validation,
            "Dispute reason is required");

    public static Error InvalidAdminAccountId =>
        new(
            OrderCodes.InvalidAdminAccountId,
            ErrorType.Validation,
            "Invalid admin account ID");

    public static Error InvalidResolution =>
        new(
            OrderCodes.InvalidResolution,
            ErrorType.Validation,
            "Invalid dispute resolution");

    public static Error AlreadyResolved =>
        new(
            OrderCodes.AlreadyResolved,
            ErrorType.Conflict,
            "Dispute has already been resolved");
    
    public static Error ConfirmationNotFound =>
        new(
            OrderCodes.ConfirmationNotFound,
            ErrorType.NotFound,
            "Order confirmation was not found");
    
    public static Error BoosterAlreadyConfirmed =>
        new(
            OrderCodes.BoosterAlreadyConfirmed,
            ErrorType.Conflict,
            "Booster has already confirmed order completion");

    public static Error CustomerAlreadyConfirmed =>
        new(
            OrderCodes.CustomerAlreadyConfirmed,
            ErrorType.Conflict,
            "Customer has already confirmed order completion");
}
