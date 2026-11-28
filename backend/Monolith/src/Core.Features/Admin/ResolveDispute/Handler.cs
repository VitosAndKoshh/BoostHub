using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Enums;
using Core.Domain.Errors.Order;
using Core.Domain.Errors.OrderDispute;
using Core.Features.Services;

namespace Core.Features.Admin.ResolveDispute;

public sealed class Handler
{
    private readonly CurrentUserService _currentUserService;
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderDisputingRepository _orderDisputingRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public Handler(
        CurrentUserService currentUserService,
        IOrderRepository orderRepository,
        IOrderDisputingRepository orderDisputingRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService;
        _orderRepository = orderRepository;
        _orderDisputingRepository = orderDisputingRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(command.Resolution))
            return OrderDisputeErrors.InvalidResolution;
        var accountResult = await _currentUserService.GetActiveAccountAsync(cancellationToken);
        if (accountResult.IsFailure)
            return accountResult.Error!;
        var account = accountResult.Value!;
        
        var order = await _orderRepository.GetByIdAsync(command.OrderId, cancellationToken);
        if (order is null)
            return OrderErrors.NotFound;
        
        var orderDispute = await _orderDisputingRepository.GetByOrderIdAsync(command.OrderId, cancellationToken);
        if (orderDispute is null)
            return OrderDisputeErrors.NotFound;

        switch (command.Resolution)
        {
            case DisputeResolution.CancelOrder:
                order.ResolveDisputeAsCancelled();
                orderDispute.Resolve(account.Id, DisputeResolution.CancelOrder);
                break;
            
            case DisputeResolution.CompleteOrder:
                order.ResolveDisputeAsCompleted();
                orderDispute.Resolve(account.Id, DisputeResolution.CompleteOrder);
                break;
        }
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}
