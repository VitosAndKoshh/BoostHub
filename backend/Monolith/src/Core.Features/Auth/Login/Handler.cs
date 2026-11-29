using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Application.Ports.Security;
using Core.Domain.Errors.User;
using Core.Features.Auth.Services;
using Microsoft.Extensions.Logging;

namespace Core.Features.Auth.Login;

public sealed class Handler
{
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly UserService _userService;
    private readonly IJwtProvider _jwtProvider;
    private readonly ILogger<Handler> _logger;
    
    public Handler(
        IRoleRepository roleRepository,
        IPasswordHasher passwordHasher,
        UserService userService,
        IJwtProvider jwtProvider,
        ILogger<Handler> logger)
    {
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
        _userService = userService;
        _jwtProvider = jwtProvider;
        _logger = logger;   
    }

    public async Task<ResultBase<Result>> Handle(Command command, CancellationToken cancellationToken)
    {
        var userResult = await _userService.GetUserByEmailAsync(command.Email, cancellationToken);
        if (userResult.IsFailure)
            return UserErrors.NotFound;
        var user = userResult.Value!;
        
        var verifyPasswordResult = _passwordHasher.VerifyHashedPassword(command.Password, user.PasswordHash);
        if (verifyPasswordResult.IsFailure)
        {
            _logger.LogWarning("Password verification failed. UserId: {UserId}", user.Id);
            return verifyPasswordResult.Error!;
        }
        
        var roleNames = await _roleRepository.GetByUserIdAsync(user.Id, cancellationToken);
        if (!roleNames.Any())
        {
            _logger.LogWarning("Roles not found. UserId: {UserId}", user.Id);
            return UserErrors.InvalidRole;
        }

        var token = _jwtProvider.Generate(user.Id, roleNames);
        return new Result(token);
    }
}
