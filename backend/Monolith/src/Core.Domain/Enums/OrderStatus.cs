namespace Core.Domain.Enums;

public enum OrderStatus
{
    AwaitingPayment,
    InProgress,
    Disputed,
    Completed,
    Cancelled
}
