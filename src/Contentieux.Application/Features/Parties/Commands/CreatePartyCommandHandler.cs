using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Parties.Commands;

public class CreatePartyCommandHandler : IRequestHandler<CreatePartyCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public CreatePartyCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreatePartyCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<PartyType>(request.PartyType, true, out var partyType))
        {
            throw new BadRequestException("Invalid party type.");
        }

        if (!string.IsNullOrWhiteSpace(request.Nin))
        {
            var ninExists = await _unitOfWork.Repository<Party>()
                .Query()
                .AnyAsync(p => p.Nin == request.Nin, cancellationToken);

            if (ninExists)
            {
                throw new BadRequestException("NIN already exists.");
            }
        }

        var now = DateTime.UtcNow;

        var party = new Party
        {
            PartyType = partyType,
            FullName = request.FullName,
            Nin = request.Nin,
            RcNumber = request.RcNumber,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            Notes = request.Notes,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<Party>().AddAsync(party);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "party", party.PartyId, $"Created party: {party.FullName}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return party.PartyId;
    }
}
