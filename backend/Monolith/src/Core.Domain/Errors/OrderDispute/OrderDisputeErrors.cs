using Core.Abstractions.Errors;

namespace Core.Domain.Errors.OrderDispute;

public static class OrderDisputeErrors
{
    public static Error NotFound =>
        new(
            OrderDisputeCodes.NotFound,
            ErrorType.NotFound,
            "Order dispute was not found");

    public static Error InvalidOrderId =>
        new(
            OrderDisputeCodes.InvalidOrderId,
            ErrorType.Validation,
            "Invalid order ID");

    public static Error InvalidInitiatedByAccountId =>
        new(
            OrderDisputeCodes.InvalidInitiatedByAccountId,
            ErrorType.Validation,
            "Invalid initiating account ID");

    public static Error InvalidReason =>
        new(
            OrderDisputeCodes.InvalidReason,
            ErrorType.Validation,
            "Dispute reason is required");

    public static Error InvalidAdminAccountId =>
        new(
            OrderDisputeCodes.InvalidAdminAccountId,
            ErrorType.Validation,
            "Invalid admin account ID");

    public static Error InvalidResolution =>
        new(
            OrderDisputeCodes.InvalidResolution,
            ErrorType.Validation,
            "Invalid dispute resolution");

    public static Error AlreadyResolved =>
        new(
            OrderDisputeCodes.AlreadyResolved,
            ErrorType.Conflict,
            "Dispute has already been resolved");
}