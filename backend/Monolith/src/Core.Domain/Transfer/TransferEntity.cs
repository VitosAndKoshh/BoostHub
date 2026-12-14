using Core.Domain.Abstractions;

namespace Core.Domain.Transfer;

public sealed class TransferEntity : AggregateRootBase<Guid>
{
    // For EF Core
    private TransferEntity(){}
}