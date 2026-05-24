using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;

namespace Contentieux.Application.Features.Templates.Commands;

public class CreateTemplateCommandHandler : IRequestHandler<CreateTemplateCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public CreateTemplateCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateTemplateCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<TemplateCategory>(request.TemplateCategory, true, out var templateCategory))
        {
            throw new BadRequestException("Invalid template category.");
        }

        var now = DateTime.UtcNow;

        var template = new Template
        {
            TemplateName = request.TemplateName,
            TemplateCategory = templateCategory,
            Content = request.Content,
            Placeholders = request.Placeholders,
            IsActive = true,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<Template>().AddAsync(template);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(Template),
            template.TemplateId,
            $"Template {template.TemplateName} created.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return template.TemplateId;
    }
}
