using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;

namespace Contentieux.Domain.Interfaces;

public interface ICaseRepository : IRepository<Case>
{
    Task<Case?> GetByIdWithDetailsAsync(int caseId);
    Task<bool> ReferenceExistsAsync(string referenceNumber, int courtId, int year, int? excludeCaseId = null);
    IQueryable<Case> GetFilteredCases(int? directionId, CaseStatus? status, int? categoryId, int? courtId, int? year, string? search);
}
