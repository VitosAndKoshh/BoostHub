using Core.Abstractions.Errors;
using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Application.Ports.Security;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Errors.Account;
using Core.Domain.Errors.Booster;
using Core.Domain.Errors.Customer;
using Microsoft.Extensions.Logging;

namespace Core.Features.Services;

public sealed class CurrentUserService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IBoosterRepository _boosterRepository;
    private readonly IUserContext _userContext;
    private readonly ILogger<CurrentUserService> _logger;

    public CurrentUserService(
        IAccountRepository accountRepository,
        ICustomerRepository customerRepository,
        IBoosterRepository boosterRepository,
        IUserContext userContext,
        ILogger<CurrentUserService> logger)
    {
        _accountRepository = accountRepository;
        _customerRepository = customerRepository;
        _boosterRepository = boosterRepository;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task<ResultBase<AccountEntity>> GetActiveAccountAsync(
        CancellationToken cancellationToken)
    {
        var userId = _userContext.GetRequiredUserId();
        var userIdString = userId.ToString();

        var account = await _accountRepository.GetByUserIdAsync(
            userIdString,
            cancellationToken);

        if (account is null)
        {
            _logger.LogWarning(
                "Account not found for UserId {UserId}",
                userId);

            return AccountErrors.NotFound;
        }

        var statusError = GetAccountStatusError(account.Status);

        if (statusError is not null)
        {
            _logger.LogWarning(
                "Account is not active. UserId: {UserId}, AccountId: {AccountId}, Status: {Status}",
                userId,
                account.Id,
                account.Status);

            return statusError;
        }

        return account;
    }

    public async Task<ResultBase<CustomerEntity>> GetActiveCustomerAsync(
        CancellationToken cancellationToken)
    {
        var accountResult = await GetActiveAccountAsync(cancellationToken);

        if (accountResult.IsFailure)
            return accountResult.Error!;

        var account = accountResult.Value!;

        var customer = await _customerRepository.GetByAccountIdAsync(
            account.Id,
            cancellationToken);

        if (customer is null)
        {
            _logger.LogWarning(
                "Customer not found for AccountId {AccountId}",
                account.Id);

            return CustomerErrors.NotFound;
        }

        var statusError = GetCustomerStatusError(customer.Status);

        if (statusError is not null)
        {
            _logger.LogWarning(
                "Customer is not active. AccountId: {AccountId}, CustomerId: {CustomerId}, Status: {Status}",
                account.Id,
                customer.Id,
                customer.Status);

            return statusError;
        }

        return customer;
    }

    public async Task<ResultBase<BoosterEntity>> GetActiveBoosterAsync(
        CancellationToken cancellationToken)
    {
        var accountResult = await GetActiveAccountAsync(cancellationToken);

        if (accountResult.IsFailure)
            return accountResult.Error!;

        var account = accountResult.Value!;

        var booster = await _boosterRepository.GetByAccountIdAsync(
            account.Id,
            cancellationToken);

        if (booster is null)
        {
            _logger.LogWarning(
                "Booster not found for AccountId {AccountId}",
                account.Id);

            return BoosterErrors.NotFound;
        }

        var statusError = GetBoosterStatusError(booster.Status);

        if (statusError is not null)
        {
            _logger.LogWarning(
                "Booster is not active. AccountId: {AccountId}, BoosterId: {BoosterId}, Status: {Status}",
                account.Id,
                booster.Id,
                booster.Status);

            return statusError;
        }

        return booster;
    }

    private static Error? GetAccountStatusError(EntityStatus status)
    {
        return status switch
        {
            EntityStatus.Active => null,
            EntityStatus.Banned => AccountErrors.Banned,
            EntityStatus.Deactivated => AccountErrors.Deactivated,
            EntityStatus.Suspended => AccountErrors.Suspended,
            _ => AccountErrors.NotActive
        };
    }

    private static Error? GetCustomerStatusError(EntityStatus status)
    {
        return status switch
        {
            EntityStatus.Active => null,
            EntityStatus.Banned => CustomerErrors.Banned,
            EntityStatus.Deactivated => CustomerErrors.Deactivated,
            EntityStatus.Suspended => CustomerErrors.Suspended,
            _ => CustomerErrors.NotActive
        };
    }

    private static Error? GetBoosterStatusError(EntityStatus status)
    {
        return status switch
        {
            EntityStatus.Active => null,
            EntityStatus.Banned => BoosterErrors.Banned,
            EntityStatus.Deactivated => BoosterErrors.Deactivated,
            EntityStatus.Suspended => BoosterErrors.Suspended,
            _ => BoosterErrors.NotActive
        };
    }
}