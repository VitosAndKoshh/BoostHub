using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.OrderDispute;

public sealed class OrderDisputeCodes
{
    public static readonly ErrorCode NotFound =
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
}