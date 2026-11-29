using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Errors.Order;
using Core.Domain.Errors.OrderConfirmation;
using Core.Features.Services;

namespace Core.Features.Order.ConfirmByBooster;

public sealed class Handler
{
    private readonly CurrentUserService _currentUserService;
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderConfirmationRepository _orderConfirmationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public Handler(
        CurrentUserService currentUserService,
        IOrderRepository orderRepository,
        IOrderConfirmationRepository orderConfirmationRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService;
        _orderRepository = orderRepository;
        _orderConfirmationRepository = orderConfirmationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultBase> Handle(
        Command command,
        CancellationToken cancellationToken)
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

        var orderConfirmation = await _orderConfirmationRepository
            .GetByOrderIdAsync(command.OrderId, cancellationToken);

        if (orderConfirmation is null)
            return OrderConfirmationErrors.NotFound;

        order.EnsureCanConfirmCompletion();

        orderConfirmation.ConfirmByBooster();

        if (orderConfirmation.IsConfirmed)
            order.Complete();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResultBase.Success();
    }
}
