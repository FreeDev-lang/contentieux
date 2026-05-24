using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Parties.Commands;

public class UpdatePartyCommandHandler : IRequestHandler<UpdatePartyCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public UpdatePartyCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(UpdatePartyCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<PartyType>(request.PartyType, true, out var partyType))
        {
            throw new BadRequestException("Invalid party type.");
        }

        var party = await _unitOfWork.Repository<Party>()
            .Query()
            .FirstOrDefaultAsync(p => p.PartyId == request.PartyId, cancellationToken);

        if (party is null)
        {
            throw new NotFoundException(nameof(Party), request.PartyId);
        }

        if (!string.IsNullOrWhiteSpace(request.Nin))
        {
            var ninExists = await _unitOfWork.Repository<Party>()
                .Query()
                .AnyAsync(p => p.Nin == request.Nin && p.PartyId != request.PartyId, cancellationToken);

            if (ninExists)
            {
                throw new BadRequestException("NIN already exists.");
            }
        }

        party.PartyType = partyType;
        party.FullName = request.FullName;
        party.Nin = request.Nin;
        party.RcNumber = request.RcNumber;
        party.Address = request.Address;
        party.Phone = request.Phone;
        party.Email = request.Email;
        party.Notes = request.Notes;
        party.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<Party>().UpdateAsync(party);
        await _auditService.LogAsync(AuditAction.Update, "party", request.PartyId, $"Updated party: {party.FullName}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
