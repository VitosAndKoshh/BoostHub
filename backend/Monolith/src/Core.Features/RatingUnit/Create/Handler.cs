using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.RatingUnit;

namespace Core.Features.RatingUnit.Create;

public sealed class Handler
{
    private readonly IRatingUnitRepository _ratingUnitRepository;
    
    public Handler(IRatingUnitRepository ratingUnitRepository)
    {
        _ratingUnitRepository = ratingUnitRepository;
    }
    
    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var ratingUnit = RatingUnitEntity.Create(command.Name);
        await _ratingUnitRepository.AddAsync(ratingUnit, cancellationToken);
        return ResultBase.Success();
    }
}