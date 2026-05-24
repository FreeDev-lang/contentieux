using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Repositories;

public class CaseRepository : Repository<Case>, ICaseRepository
{
    public CaseRepository(ContentieuxDbContext context)
        : base(context)
    {
    }

    public async Task<Case?> GetByIdWithDetailsAsync(int caseId)
    {
        return await DbSet
            .Include(c => c.Direction)
            .Include(c => c.Category)
            .Include(c => c.Court)
            .Include(c => c.ParentCase)
            .Include(c => c.AssignedToUser)
            .Include(c => c.CaseParties)
                .ThenInclude(cp => cp.Party)
            .Include(c => c.CaseIntermediaries)
                .ThenInclude(ci => ci.Intermediary)
            .Include(c => c.Judgment)
            .Include(c => c.CreatedByUser)
            .FirstOrDefaultAsync(c => c.CaseId == caseId);
    }

    public async Task<bool> ReferenceExistsAsync(string referenceNumber, int courtId, int year, int? excludeCaseId = null)
    {
        var query = DbSet.Where(c =>
            c.ReferenceNumber == referenceNumber &&
            c.CourtId == courtId &&
            c.FilingDate.Year == year);

        if (excludeCaseId.HasValue)
        {
            query = query.Where(c => c.CaseId != excludeCaseId.Value);
        }

        return await query.AnyAsync();
    }

    public IQueryable<Case> GetFilteredCases(int? directionId, CaseStatus? status, int? categoryId, int? courtId, int? year, string? search)
    {
        var query = DbSet.AsQueryable();

        if (directionId.HasValue)
        {
            query = query.Where(c => c.DirectionId == directionId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(c => c.CategoryId == categoryId.Value);
        }

        if (courtId.HasValue)
        {
            query = query.Where(c => c.CourtId == courtId.Value);
        }

        if (year.HasValue)
        {
            query = query.Where(c => c.FilingDate.Year == year.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c =>
                c.ReferenceNumber.Contains(search) ||
                c.Title.Contains(search));
        }

        return query;
    }
}
