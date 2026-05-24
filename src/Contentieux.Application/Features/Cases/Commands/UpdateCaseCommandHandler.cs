using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class UpdateCaseCommandHandler : IRequestHandler<UpdateCaseCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public UpdateCaseCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(UpdateCaseCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<OurRole>(request.OurRole, true, out var ourRole))
        {
            throw new BadRequestException("Invalid our role.");
        }

        var caseEntity = await _unitOfWork.Cases
            .Query()
            .FirstOrDefaultAsync(c => c.CaseId == request.CaseId, cancellationToken);

        if (caseEntity is null)
        {
            throw new NotFoundException(nameof(Case), request.CaseId);
        }

        TenantAccess.EnsureCanAccessCase(_currentUserService, caseEntity.DirectionId);

        var oldValues = new
        {
            caseEntity.Title,
            caseEntity.Description,
            caseEntity.CategoryId,
            caseEntity.CourtId,
            OurRole = caseEntity.OurRole.ToString(),
            caseEntity.FinancialStake,
            caseEntity.Notes,
            caseEntity.AssignedTo
        };

        caseEntity.Title = request.Title;
        caseEntity.Description = request.Description;
        caseEntity.CategoryId = request.CategoryId;
        caseEntity.CourtId = request.CourtId;
        caseEntity.OurRole = ourRole;
        caseEntity.FinancialStake = request.FinancialStake;
        caseEntity.Notes = request.Notes;
        caseEntity.AssignedTo = request.AssignedTo;
        caseEntity.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Cases.UpdateAsync(caseEntity);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(Case),
            caseEntity.CaseId,
            $"Case {caseEntity.ReferenceNumber} updated.",
            oldValues,
            new
            {
                caseEntity.Title,
                caseEntity.Description,
                caseEntity.CategoryId,
                caseEntity.CourtId,
                OurRole = caseEntity.OurRole.ToString(),
                caseEntity.FinancialStake,
                caseEntity.Notes,
                caseEntity.AssignedTo
            });
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
