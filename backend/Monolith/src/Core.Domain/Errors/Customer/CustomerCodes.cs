using Core.Abstractions.Primitives;

namespace Core.Domain.Errors.Customer;

public sealed class CustomerCodes
{
    public static readonly ErrorCode InvalidAccountId = new ("customer.invalid-account-id");
    public static readonly ErrorCode InvalidStatusTransition = new ("customer.invalid-status-transition");
    public static readonly ErrorCode NotFound = new ("customer.not-found");
    public static readonly ErrorCode NotActive = new ("customer.not-active");
    public static readonly ErrorCode Deactivated = new ("customer.deactivated");
    public static readonly ErrorCode Suspended = new ("customer.suspended");
    public static readonly ErrorCode Banned = new ("customer.banned");
}
