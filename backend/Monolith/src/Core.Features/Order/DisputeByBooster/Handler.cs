using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.Order;
using Core.Features.Services;

namespace Core.Features.Order.DisputeByBooster;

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
        var boosterResult = await _currentUserService
            .GetActiveBoosterAsync(cancellationToken);

        if (boosterResult.IsFailure)
            return boosterResult.Error!;

        var booster = boosterResult.Value!;

        var order = await _orderRepository
            .GetByIdAsync(command.OrderId, cancellationToken);

        if (order is null)
            return OrderErrors.NotFound;

        if (order.BoosterId != booster.Id)
            return OrderErrors.NotOrderBooster;

        order.RaiseDispute();

        var dispute = OrderDisputeEntity.Create(
            order.Id,
            booster.Id,
            command.Reason);

        await _orderDisputingRepository.AddAsync(dispute, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}
