using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;

namespace Core.Application.Wolverine.Actions;

public static class SaveChangesAction
{
    public static async Task ExecuteAsync(
        ResultBase result,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (result.IsFailure)
            return;

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}