using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Templates.Queries;

public class GenerateDocumentFromTemplateQueryHandler : IRequestHandler<GenerateDocumentFromTemplateQuery, string>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GenerateDocumentFromTemplateQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<string> Handle(GenerateDocumentFromTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await _unitOfWork.Repository<Template>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TemplateId == request.TemplateId && t.IsActive, cancellationToken);

        if (template is null)
        {
            throw new NotFoundException(nameof(Template), request.TemplateId);
        }

        var caseEntity = await _unitOfWork.Cases.GetByIdWithDetailsAsync(request.CaseId);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        return TemplateGenerator.Generate(template, caseEntity);
    }
}
