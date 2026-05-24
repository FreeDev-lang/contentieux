using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Templates.Commands;

public class UpdateTemplateCommandHandler : IRequestHandler<UpdateTemplateCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public UpdateTemplateCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(UpdateTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await _unitOfWork.Repository<Template>()
            .Query()
            .FirstOrDefaultAsync(t => t.TemplateId == request.TemplateId, cancellationToken);

        if (template is null)
        {
            throw new NotFoundException(nameof(Template), request.TemplateId);
        }

        var oldValues = new
        {
            template.TemplateName,
            template.Content,
            template.Placeholders,
            template.IsActive
        };

        template.TemplateName = request.TemplateName;
        template.Content = request.Content;
        template.Placeholders = request.Placeholders;
        template.IsActive = request.IsActive;
        template.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Template>().UpdateAsync(template);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Template),
            template.TemplateId,
            $"Template {template.TemplateName} updated.",
            oldValues,
            new
            {
                template.TemplateName,
                template.Content,
                template.Placeholders,
                template.IsActive
            });
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
