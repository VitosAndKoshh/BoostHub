namespace Core.Domain.Order;

public enum OrderStatus
{
    AwaitingPayment,
    InProgress,
    Disputed,
    Completed,
    Cancelled
}
