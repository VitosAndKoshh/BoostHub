using Core.Abstractions.Primitives;

namespace Core.Domain.Order;

public sealed class OrderCodes
{
    public static readonly ErrorCode InvalidOfferId = new("order.invalid-offer-id");
    public static readonly ErrorCode InvalidCustomerId = new("order.invalid-customer-id");
    public static readonly ErrorCode InvalidBoosterId = new("order.invalid-booster-id");
    public static readonly ErrorCode InvalidAgreedPrice = new("order.invalid-agreed-price");
    public static readonly ErrorCode InvalidMaxCompletionDuration = new("order.invalid-max-completion-duration");
    public static readonly ErrorCode InvalidStatusTransition = new("order.invalid-status-transition");
    public static readonly ErrorCode NotOrderBooster = new("order.not-order-booster");
    public static readonly ErrorCode NotOrderCustomer = new("order.not-order-customer");
    public static readonly ErrorCode NotFound = new("order.not-found");
    public static readonly ErrorCode NotFoundConfirmation = new("order.not-found-confirmation"); 
    
    public static readonly ErrorCode DisputeNotFound =
        new("order-dispute.not-found");

    public static readonly ErrorCode InvalidOrderId =
        new("order-dispute.invalid-order-id");

    public static readonly ErrorCode InvalidInitiatedByAccountId =
        new("order-dispute.invalid-initiated-by-account-id");

    public static readonly ErrorCode InvalidReason =
        new("order-dispute.invalid-reason");

    public static readonly ErrorCode InvalidAdminAccountId =
        new("order-dispute.invalid-admin-account-id");

    public static readonly ErrorCode InvalidResolution =
        new("order-dispute.invalid-resolution");

    public static readonly ErrorCode AlreadyResolved =
        new("order-dispute.already-resolved");
    
    public static readonly ErrorCode ConfirmationNotFound =
        new("order-confirmation.not-found");

    public static readonly ErrorCode BoosterAlreadyConfirmed =
        new("order-confirmation.booster-already-confirmed");

    public static readonly ErrorCode CustomerAlreadyConfirmed =
        new("order-confirmation.customer-already-confirmed");
}
