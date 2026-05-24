using Contentieux.Application.Features.ReferenceData.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, List<RoleLookupDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRolesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<RoleLookupDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<Role>()
            .Query()
            .AsNoTracking()
            .OrderBy(r => r.DisplayName)
            .Select(r => new RoleLookupDto
            {
                Id = r.RoleId,
                Name = r.RoleName,
                DisplayName = r.DisplayName
            })
            .ToListAsync(cancellationToken);
    }
}
