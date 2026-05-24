using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Correspondences.Commands;

public class CreateCorrespondenceCommandHandler : IRequestHandler<CreateCorrespondenceCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public CreateCorrespondenceCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateCorrespondenceCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<CorrespondenceDirection>(request.Direction, true, out var direction))
        {
            throw new BadRequestException("Invalid correspondence direction.");
        }

        if (!Enum.TryParse<DeliveryMethod>(request.DeliveryMethod, true, out var deliveryMethod))
        {
            throw new BadRequestException("Invalid delivery method.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        if (request.DocumentId.HasValue)
        {
            var document = await _unitOfWork.Repository<Document>()
                .Query()
                .FirstOrDefaultAsync(d => d.DocumentId == request.DocumentId.Value, cancellationToken);

            if (document is null)
            {
                throw new NotFoundException(nameof(Document), request.DocumentId.Value);
            }

            if (document.CaseId != request.CaseId)
            {
                throw new BadRequestException("Document does not belong to this case.");
            }
        }

        var correspondence = new Correspondence
        {
            CaseId = request.CaseId,
            Direction = direction,
            CorrespondenceDate = request.CorrespondenceDate,
            ReceivedDate = request.ReceivedDate,
            Subject = request.Subject,
            Sender = request.Sender,
            Recipient = request.Recipient,
            DeliveryMethod = deliveryMethod,
            TrackingNumber = request.TrackingNumber,
            ContentSummary = request.ContentSummary,
            DocumentId = request.DocumentId,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Repository<Correspondence>().AddAsync(correspondence);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "correspondence", correspondence.CorrespondenceId, $"Created correspondence: {correspondence.Subject}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return correspondence.CorrespondenceId;
    }
}
