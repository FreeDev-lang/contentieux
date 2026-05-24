using Contentieux.Application.Common;
using Contentieux.Application.Features.Deadlines.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;

namespace Contentieux.Application.Features.Deadlines.Queries;

public class GetActiveDeadlinesQueryHandler : IRequestHandler<GetActiveDeadlinesQuery, List<DeadlineDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetActiveDeadlinesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<List<DeadlineDto>> Handle(GetActiveDeadlinesQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, null);
        var today = DateTime.UtcNow.Date;

        var deadlines = await _unitOfWork.Deadlines.GetActiveDeadlinesAsync(directionId);

        return deadlines.Select(d => DeadlineMapper.ToDto(d, today)).ToList();
    }
}
