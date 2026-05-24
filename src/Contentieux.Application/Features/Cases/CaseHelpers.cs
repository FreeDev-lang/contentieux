using Contentieux.Application.Common;
using Contentieux.Application.Features.Cases.Dtos;
using Contentieux.Application.Features.Cases.Queries;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases;

internal static class CaseStatusTransitions
{
    private static readonly Dictionary<CaseStatus, CaseStatus[]> AllowedTransitions = new()
    {
        [CaseStatus.Ouverte] = [CaseStatus.En_Audience],
        [CaseStatus.En_Audience] = [CaseStatus.En_Audience, CaseStatus.Expertise, CaseStatus.Jugee],
        [CaseStatus.Expertise] = [CaseStatus.En_Audience],
        [CaseStatus.Jugee] = [CaseStatus.Appel, CaseStatus.Cloturee],
        [CaseStatus.Appel] = [CaseStatus.En_Audience, CaseStatus.Cloturee],
        [CaseStatus.Cloturee] = [CaseStatus.Archivee],
        [CaseStatus.Archivee] = []
    };

    public static bool IsTransitionAllowed(CaseStatus currentStatus, CaseStatus newStatus)
    {
        return AllowedTransitions.TryGetValue(currentStatus, out var allowed) &&
               allowed.Contains(newStatus);
    }
}

internal static class CaseQueryBuilder
{
    public static IQueryable<Case> ApplyFilters(
        IQueryable<Case> query,
        ICaseFilterParameters parameters,
        ICurrentUserService currentUserService)
    {
        var directionId = TenantAccess.GetDirectionFilter(currentUserService, parameters.DirectionId);

        if (directionId.HasValue)
        {
            query = query.Where(c => c.DirectionId == directionId.Value);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Status) &&
            Enum.TryParse<CaseStatus>(parameters.Status, true, out var status))
        {
            query = query.Where(c => c.Status == status);
        }

        if (parameters.CategoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == parameters.CategoryId.Value);
        }

        if (parameters.CourtId.HasValue)
        {
            query = query.Where(c => c.CourtId == parameters.CourtId.Value);
        }

        if (parameters.Year.HasValue)
        {
            query = query.Where(c => c.FilingDate.Year == parameters.Year.Value);
        }

        if (parameters.IntermediaryId.HasValue)
        {
            query = query.Where(c => c.CaseIntermediaries.Any(ci => ci.IntermediaryId == parameters.IntermediaryId.Value));
        }

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            query = query.Where(c =>
                c.ReferenceNumber.Contains(parameters.Search) ||
                c.Title.Contains(parameters.Search) ||
                c.CaseParties.Any(cp => cp.Party.FullName.Contains(parameters.Search)));
        }

        return query;
    }

    public static IQueryable<CaseListDto> ProjectToListDto(IQueryable<Case> query)
    {
        return query.Select(c => new CaseListDto
        {
            CaseId = c.CaseId,
            ReferenceNumber = c.ReferenceNumber,
            Title = c.Title,
            Status = c.Status.ToString(),
            CaseNature = c.CaseNature.ToString(),
            FilingDate = c.FilingDate,
            CategoryName = c.Category.CategoryName,
            CourtName = c.Court.CourtName,
            OurRole = c.OurRole.ToString(),
            DirectionName = c.Direction.DirectionName,
            FinancialStake = c.FinancialStake,
            CreatedAt = c.CreatedAt
        });
    }
}

internal static class CaseMapper
{
    public static CaseDetailDto ToDetailDto(Case caseEntity)
    {
        return new CaseDetailDto
        {
            CaseId = caseEntity.CaseId,
            ReferenceNumber = caseEntity.ReferenceNumber,
            Title = caseEntity.Title,
            Status = caseEntity.Status.ToString(),
            CaseNature = caseEntity.CaseNature.ToString(),
            FilingDate = caseEntity.FilingDate,
            CategoryName = caseEntity.Category.CategoryName,
            CourtName = caseEntity.Court.CourtName,
            OurRole = caseEntity.OurRole.ToString(),
            DirectionName = caseEntity.Direction.DirectionName,
            FinancialStake = caseEntity.FinancialStake,
            CreatedAt = caseEntity.CreatedAt,
            Description = caseEntity.Description,
            Notes = caseEntity.Notes,
            ParentCaseId = caseEntity.ParentCaseId,
            ParentCaseReference = caseEntity.ParentCase?.ReferenceNumber,
            AssignedToName = caseEntity.AssignedToUser?.FullName,
            CreatedByName = caseEntity.CreatedByUser.FullName,
            ClosedAt = caseEntity.ClosedAt,
            ArchivedAt = caseEntity.ArchivedAt,
            UpdatedAt = caseEntity.UpdatedAt,
            Parties = caseEntity.CaseParties.Select(cp => new CasePartyDto
            {
                CasePartyId = cp.CasePartyId,
                PartyId = cp.PartyId,
                FullName = cp.Party.FullName,
                PartyType = cp.Party.PartyType.ToString(),
                RoleInCase = cp.RoleInCase.ToString(),
                Nin = cp.Party.Nin,
                Notes = cp.Notes
            }).ToList(),
            Intermediaries = caseEntity.CaseIntermediaries.Select(ci => new CaseIntermediaryDto
            {
                CaseIntermediaryId = ci.CaseIntermediaryId,
                IntermediaryId = ci.IntermediaryId,
                FullName = ci.Intermediary.FullName,
                IntermediaryType = ci.Intermediary.IntermediaryType.ToString(),
                RoleInCase = ci.RoleInCase.ToString(),
                LicenseNumber = ci.Intermediary.LicenseNumber,
                AssignedDate = ci.AssignedDate,
                EndDate = ci.EndDate
            }).ToList()
        };
    }
}
