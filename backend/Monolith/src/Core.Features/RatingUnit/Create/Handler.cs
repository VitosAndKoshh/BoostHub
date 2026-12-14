using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.RatingUnit;

namespace Core.Features.RatingUnit.Create;

public sealed class Handler
{
    private readonly IRatingUnitRepository _ratingUnitRepository;
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IRatingUnitRepository ratingUnitRepository, IUnitOfWork unitOfWork)
    {
        _ratingUnitRepository = ratingUnitRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var ratingUnit = RatingUnitEntity.Create(command.Name);
        await _ratingUnitRepository.AddAsync(ratingUnit, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}