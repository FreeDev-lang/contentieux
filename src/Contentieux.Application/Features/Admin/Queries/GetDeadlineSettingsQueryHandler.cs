using Contentieux.Application.Features.Admin.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetDeadlineSettingsQueryHandler : IRequestHandler<GetDeadlineSettingsQuery, List<DeadlineSettingDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDeadlineSettingsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DeadlineSettingDto>> Handle(GetDeadlineSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _unitOfWork.Repository<DeadlineSetting>()
            .Query()
            .AsNoTracking()
            .OrderBy(s => s.DeadlineType)
            .ToListAsync(cancellationToken);

        return settings.Select(AdminMapper.ToDeadlineSettingDto).ToList();
    }
}
