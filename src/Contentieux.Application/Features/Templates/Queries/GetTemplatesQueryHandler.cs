using Contentieux.Application.Features.Templates.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Templates.Queries;

public class GetTemplatesQueryHandler : IRequestHandler<GetTemplatesQuery, List<TemplateDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTemplatesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<TemplateDto>> Handle(GetTemplatesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<Template>()
            .Query()
            .AsNoTracking()
            .Include(t => t.CreatedByUser)
            .AsQueryable();

        if (request.ActiveOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(request.Category) &&
            Enum.TryParse<TemplateCategory>(request.Category, true, out var category))
        {
            query = query.Where(t => t.TemplateCategory == category);
        }

        var templates = await query
            .OrderBy(t => t.TemplateName)
            .ToListAsync(cancellationToken);

        return templates.Select(TemplateMapper.ToDto).ToList();
    }
}
