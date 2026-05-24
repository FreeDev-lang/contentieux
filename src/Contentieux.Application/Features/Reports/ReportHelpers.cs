using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;

namespace Contentieux.Application.Features.Reports;

internal static class ReportFilters
{
    public static readonly CaseStatus[] ClosedStatuses =
    [
        CaseStatus.Cloturee,
        CaseStatus.Archivee
    ];

    public static readonly InvoiceStatus[] PendingInvoiceStatuses =
    [
        InvoiceStatus.Soumise,
        InvoiceStatus.Validee
    ];

    public static IQueryable<Case> ApplyDirectionFilter(IQueryable<Case> query, int? directionId)
    {
        if (directionId.HasValue)
        {
            query = query.Where(c => c.DirectionId == directionId.Value);
        }

        return query;
    }
}
