using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Cases.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;

namespace Contentieux.Application.Features.Cases.Queries;

public class GetCaseByIdQueryHandler : IRequestHandler<GetCaseByIdQuery, CaseDetailDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCaseByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<CaseDetailDto> Handle(GetCaseByIdQuery request, CancellationToken cancellationToken)
    {
        var caseEntity = await _unitOfWork.Cases.GetByIdWithDetailsAsync(request.CaseId);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        return CaseMapper.ToDetailDto(caseEntity);
    }
}
