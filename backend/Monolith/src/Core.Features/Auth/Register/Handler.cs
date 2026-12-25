using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Application.Ports.Security;
using Core.Domain.Account;
using Core.Domain.Customer;
using Core.Domain.User;
using Core.Domain.ValueObjects;
using Core.Domain.Wallet;
using Microsoft.Extensions.Logging;

namespace Core.Features.Auth.Register;

public sealed class Handler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    private readonly ILogger<Handler> _logger;
    public Handler(IUserRepository userRepository,
        IRoleRepository roleRepository,
        IAccountRepository accountRepository,
        ICustomerRepository customerRepository,
        IWalletRepository walletRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider,
        ILogger<Handler> logger)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _accountRepository = accountRepository;
        _customerRepository = customerRepository;
        _walletRepository = walletRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _logger = logger;   
    }
    
    public async Task<ResultBase<Result>> Handle(Command command, CancellationToken cancellationToken)
    {
        var alreadyExists = await _userRepository.IsEmailExistsAsync(command.Email, cancellationToken);
        if (alreadyExists)
        {
            _logger.LogWarning(
                "Registration failed because a user with email {Email} already exists.",
                command.Email);
            return UserErrors.AlreadyExists;
        }
        
        const CommonAccountRole roleName = CommonAccountRole.Customer;
        var role = await _roleRepository.GetByNameAsync(roleName, cancellationToken);
        if (role is null)
        {
            _logger.LogWarning("Role not found. Name: {Name}", roleName);
            return UserErrors.InvalidRole;
        }
        
        var hashedPasswordResult = _passwordHasher.HashPassword(command.Password);
        if (hashedPasswordResult.IsFailure)
            return hashedPasswordResult.Error!;

        var hashedPassword = hashedPasswordResult.Value!;
        
        var user = UserEntity.Create(command.Email, hashedPassword);
        user.AddRole(role.Id);
        
        var account = AccountEntity.Create();
        var accountIdentity = AccountIdentityEntity.Create(
            account.Id,
            IdentityProvider.Local,
            user.Id.ToString());
        account.AddIdentity(accountIdentity);
        
        var customer = CustomerEntity.Create(account.Id, Nickname.Create("Empty"));
        var wallet = WalletEntity.Create(account.Id);

        await _userRepository.AddAsync(user, cancellationToken);
        await _accountRepository.AddAsync(account, cancellationToken);
        await _customerRepository.AddAsync(customer, cancellationToken);
        await _walletRepository.AddAsync(wallet, cancellationToken);

        var token = _jwtProvider.Generate(user.Id, [role.Name]);
        var result = new Result(token);
        return result;
    }
}
