using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.Order;
using Core.Features.Services;

namespace Core.Features.Order.DisputeByCustomer;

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
        var customerResult = await _currentUserService
            .GetActiveCustomerAsync(cancellationToken);

        if (customerResult.IsFailure)
            return customerResult.Error!;

        var customer = customerResult.Value!;

        var order = await _orderRepository
            .GetByIdAsync(command.OrderId, cancellationToken);

        if (order is null)
            return OrderErrors.NotFound;

        if (order.CustomerId != customer.Id)
            return OrderErrors.NotOrderCustomer;

        order.RaiseDispute();

        var dispute = OrderDisputeEntity.Create(
            order.Id,
            customer.Id,
            command.Reason);

        await _orderDisputingRepository.AddAsync(dispute, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}