using Contentieux.Application.Features.ReferenceData.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.ReferenceData.Queries;

public class GetCourtsQueryHandler : IRequestHandler<GetCourtsQuery, List<CourtLookupDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCourtsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<CourtLookupDto>> Handle(GetCourtsQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<Court>()
            .Query()
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CourtName)
            .Select(c => new CourtLookupDto
            {
                Id = c.CourtId,
                Name = c.CourtName,
                Type = c.CourtType.ToString(),
                City = c.City
            })
            .ToListAsync(cancellationToken);
    }
}
