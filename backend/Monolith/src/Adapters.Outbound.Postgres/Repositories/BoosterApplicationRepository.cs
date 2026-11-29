
using Adapters.Outbound.Postgres.DbContext;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Outbound.Postgres.Repositories;

public sealed class BoosterApplicationRepository : IBoosterApplicationRepository
{
    private readonly AppDbContext _dbContext;

    public BoosterApplicationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> GetRejectedApplicationsCountAsync(
        Guid boosterId,
        CancellationToken cancellationToken)
        => await _dbContext.BoosterApplications
            .Where(x => x.BoosterId == boosterId)
            .CountAsync(cancellationToken);

    public async Task AddAsync(
        BoosterApplicationEntity application,
        CancellationToken cancellationToken)
        => await _dbContext.BoosterApplications
            .AddAsync(application, cancellationToken);

    public async Task<BoosterApplicationEntity?> GetByIdAsync(
        Guid applicationId,
        CancellationToken cancellationToken)
        => await _dbContext.BoosterApplications
            .FirstOrDefaultAsync(x => x.Id == applicationId, cancellationToken);

    public async Task<bool> HasActiveApplicationAsync(
        Guid boosterId,
        CancellationToken cancellationToken)
        => await _dbContext.BoosterApplications
            .AnyAsync(
                x => x.BoosterId == boosterId &&
                     x.Status == BoosterApplicationStatus.Approved,
                cancellationToken);

    public async Task<bool> PendingExistsAsync(
        Guid boosterId,
        CancellationToken cancellationToken)
        => await _dbContext.BoosterApplications
            .AnyAsync(
                x => x.BoosterId == boosterId &&
                     x.Status == BoosterApplicationStatus.Pending,
                cancellationToken);
}
