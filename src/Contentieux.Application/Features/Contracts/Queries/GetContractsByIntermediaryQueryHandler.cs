using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Contracts.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Contracts.Queries;

public class GetContractsByIntermediaryQueryHandler : IRequestHandler<GetContractsByIntermediaryQuery, List<ContractDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetContractsByIntermediaryQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ContractDto>> Handle(GetContractsByIntermediaryQuery request, CancellationToken cancellationToken)
    {
        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.IntermediaryId == request.IntermediaryId, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), request.IntermediaryId);
        }

        var contracts = await _unitOfWork.Repository<Contract>()
            .Query()
            .AsNoTracking()
            .Include(c => c.Intermediary)
            .Include(c => c.CreatedByUser)
            .Where(c => c.IntermediaryId == request.IntermediaryId)
            .OrderByDescending(c => c.StartDate)
            .ToListAsync(cancellationToken);

        return contracts.Select(ContractMapper.ToDto).ToList();
    }
}
