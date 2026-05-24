using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Commands;

public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public CreateCaseCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateCaseCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<CaseNature>(request.CaseNature, true, out var caseNature))
        {
            throw new BadRequestException("Invalid case nature.");
        }

        if (!Enum.TryParse<OurRole>(request.OurRole, true, out var ourRole))
        {
            throw new BadRequestException("Invalid our role.");
        }

        ValidateBusinessRules(request, caseNature);

        if (await _unitOfWork.Cases.ReferenceExistsAsync(
                request.ReferenceNumber,
                request.CourtId,
                request.FilingDate.Year,
                null))
        {
            throw new BadRequestException("Reference number already exists for this court and year.");
        }

        var now = DateTime.UtcNow;

        var caseEntity = new Case
        {
            ReferenceNumber = request.ReferenceNumber,
            Title = request.Title,
            Description = request.Description,
            CaseNature = caseNature,
            FilingDate = request.FilingDate,
            CategoryId = request.CategoryId,
            CourtId = request.CourtId,
            OurRole = ourRole,
            FinancialStake = request.FinancialStake,
            Notes = request.Notes,
            ParentCaseId = request.ParentCaseId,
            Status = CaseStatus.Ouverte,
            DirectionId = _currentUserService.DirectionId,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Cases.AddAsync(caseEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var partyRequest in request.Parties)
        {
            if (!Enum.TryParse<RoleInCase>(partyRequest.RoleInCase, true, out var roleInCase))
            {
                throw new BadRequestException($"Invalid role in case: {partyRequest.RoleInCase}.");
            }

            var partyId = await ResolvePartyIdAsync(partyRequest, now, cancellationToken);

            var caseParty = new CaseParty
            {
                CaseId = caseEntity.CaseId,
                PartyId = partyId,
                RoleInCase = roleInCase,
                CreatedAt = now
            };

            await _unitOfWork.Repository<CaseParty>().AddAsync(caseParty);
        }

        foreach (var intermediaryRequest in request.IntermediaryIds)
        {
            if (!Enum.TryParse<IntermediaryRole>(intermediaryRequest.RoleInCase, true, out var intermediaryRole))
            {
                throw new BadRequestException($"Invalid intermediary role: {intermediaryRequest.RoleInCase}.");
            }

            var intermediary = await _unitOfWork.Repository<Intermediary>()
                .Query()
                .FirstOrDefaultAsync(i => i.IntermediaryId == intermediaryRequest.IntermediaryId && i.IsActive, cancellationToken);

            if (intermediary is null)
            {
                throw new NotFoundException(nameof(Intermediary), intermediaryRequest.IntermediaryId);
            }

            var caseIntermediary = new CaseIntermediary
            {
                CaseId = caseEntity.CaseId,
                IntermediaryId = intermediaryRequest.IntermediaryId,
                RoleInCase = intermediaryRole,
                AssignedDate = now,
                CreatedAt = now
            };

            await _unitOfWork.Repository<CaseIntermediary>().AddAsync(caseIntermediary);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(Case),
            caseEntity.CaseId,
            $"Case {caseEntity.ReferenceNumber} created.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return caseEntity.CaseId;
    }

    private static void ValidateBusinessRules(CreateCaseCommand request, CaseNature caseNature)
    {
        var partyRoles = request.Parties
            .Select(p => Enum.TryParse<RoleInCase>(p.RoleInCase, true, out var role) ? role : (RoleInCase?)null)
            .Where(r => r.HasValue)
            .Select(r => r!.Value)
            .ToList();

        if (!partyRoles.Contains(RoleInCase.Demandeur) || !partyRoles.Contains(RoleInCase.Defendeur))
        {
            throw new BadRequestException("Case must have at least one demandeur and one defendeur.");
        }

        var hasLawyer = request.IntermediaryIds.Any(i =>
            Enum.TryParse<IntermediaryRole>(i.RoleInCase, true, out var role) &&
            role is IntermediaryRole.AvocatPrincipal or IntermediaryRole.AvocatAdverse);

        if (!hasLawyer)
        {
            throw new BadRequestException("Case must have at least one avocat.");
        }

        if (caseNature == CaseNature.Appel && !request.ParentCaseId.HasValue)
        {
            throw new BadRequestException("An appeal case must reference a parent case.");
        }
    }

    private async Task<int> ResolvePartyIdAsync(
        Dtos.CreateCasePartyRequest partyRequest,
        DateTime now,
        CancellationToken cancellationToken)
    {
        if (partyRequest.PartyId.HasValue)
        {
            var existingParty = await _unitOfWork.Repository<Party>()
                .GetByIdAsync(partyRequest.PartyId.Value);

            if (existingParty is null)
            {
                throw new NotFoundException(nameof(Party), partyRequest.PartyId.Value);
            }

            return existingParty.PartyId;
        }

        if (string.IsNullOrWhiteSpace(partyRequest.FullName) ||
            !Enum.TryParse<PartyType>(partyRequest.PartyType, true, out var partyType))
        {
            throw new BadRequestException("New party requires full name and valid party type.");
        }

        var party = new Party
        {
            FullName = partyRequest.FullName,
            PartyType = partyType,
            Nin = partyRequest.Nin,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<Party>().AddAsync(party);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return party.PartyId;
    }
}
