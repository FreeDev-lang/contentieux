using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Intermediaries.Commands;

public class UpdateIntermediaryCommandHandler : IRequestHandler<UpdateIntermediaryCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public UpdateIntermediaryCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(UpdateIntermediaryCommand request, CancellationToken cancellationToken)
    {
        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .FirstOrDefaultAsync(i => i.IntermediaryId == request.IntermediaryId, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), request.IntermediaryId);
        }

        intermediary.FullName = request.FullName;
        intermediary.Speciality = request.Speciality;
        intermediary.BarAssociation = request.BarAssociation;
        intermediary.Address = request.Address;
        intermediary.Phone = request.Phone;
        intermediary.Email = request.Email;
        intermediary.BankAccount = request.BankAccount;
        intermediary.Notes = request.Notes;
        intermediary.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Intermediary>().UpdateAsync(intermediary);
        await _auditService.LogAsync(AuditAction.Update, "intermediary", request.IntermediaryId, $"Updated intermediary: {intermediary.FullName}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
