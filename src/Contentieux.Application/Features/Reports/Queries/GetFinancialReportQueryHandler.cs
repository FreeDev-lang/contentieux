using Contentieux.Application.Common;
using Contentieux.Application.Features.Reports.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Reports.Queries;

public class GetFinancialReportQueryHandler : IRequestHandler<GetFinancialReportQuery, FinancialReportDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetFinancialReportQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<FinancialReportDto> Handle(GetFinancialReportQuery request, CancellationToken cancellationToken)
    {
        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, request.DirectionId);

        var judgmentsQuery = _unitOfWork.Repository<Judgment>()
            .Query()
            .AsNoTracking()
            .Include(j => j.Case)
            .AsQueryable();

        if (directionId.HasValue)
        {
            judgmentsQuery = judgmentsQuery.Where(j => j.Case.DirectionId == directionId.Value);
        }

        if (request.DateFrom.HasValue)
        {
            judgmentsQuery = judgmentsQuery.Where(j => j.JudgmentDate >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            judgmentsQuery = judgmentsQuery.Where(j => j.JudgmentDate <= request.DateTo.Value);
        }

        var judgments = await judgmentsQuery.ToListAsync(cancellationToken);

        var invoicesQuery = _unitOfWork.Repository<Invoice>()
            .Query()
            .AsNoTracking()
            .Include(i => i.Case)
            .Include(i => i.Intermediary)
            .Where(i => i.Status != InvoiceStatus.Rejetee);

        if (directionId.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(i => i.Case.DirectionId == directionId.Value);
        }

        if (request.DateFrom.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            invoicesQuery = invoicesQuery.Where(i => i.InvoiceDate <= request.DateTo.Value);
        }

        var invoices = await invoicesQuery.ToListAsync(cancellationToken);

        var caseIntermediaries = await _unitOfWork.Repository<CaseIntermediary>()
            .Query()
            .AsNoTracking()
            .Include(ci => ci.Case)
                .ThenInclude(c => c.Judgment)
            .Where(ci => !directionId.HasValue || ci.Case.DirectionId == directionId.Value)
            .ToListAsync(cancellationToken);

        var intermediaryIds = invoices.Select(i => i.IntermediaryId)
            .Union(caseIntermediaries.Select(ci => ci.IntermediaryId))
            .Distinct()
            .ToList();

        var intermediaries = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .AsNoTracking()
            .Where(i => intermediaryIds.Contains(i.IntermediaryId))
            .ToListAsync(cancellationToken);

        var byIntermediary = intermediaries.Select(intermediary =>
        {
            var intermediaryInvoices = invoices.Where(i => i.IntermediaryId == intermediary.IntermediaryId).ToList();
            var relatedCases = caseIntermediaries
                .Where(ci => ci.IntermediaryId == intermediary.IntermediaryId)
                .Select(ci => ci.Case)
                .DistinctBy(c => c.CaseId)
                .ToList();

            var judgedCases = relatedCases.Where(c => c.Judgment is not null).ToList();
            var favorableCount = judgedCases.Count(c => c.Judgment!.Result == JudgmentResult.Favorable);

            return new IntermediaryFinancialDto
            {
                IntermediaryId = intermediary.IntermediaryId,
                FullName = intermediary.FullName,
                IntermediaryType = intermediary.IntermediaryType.ToString(),
                TotalInvoiced = intermediaryInvoices.Sum(i => i.AmountTtc),
                TotalPaid = intermediaryInvoices
                    .Where(i => i.Status == InvoiceStatus.Payee)
                    .Sum(i => i.AmountTtc),
                CaseCount = relatedCases.Count,
                WinRate = judgedCases.Count == 0
                    ? null
                    : Math.Round((decimal)favorableCount / judgedCases.Count * 100, 2)
            };
        })
        .OrderByDescending(i => i.TotalInvoiced)
        .Take(1000)
        .ToList();

        return new FinancialReportDto
        {
            TotalCondemnationsReceived = judgments
                .Where(j => j.FinancialImpactType == FinancialImpactType.Reception)
                .Sum(j => j.Amount),
            TotalCondemnationsPaid = judgments
                .Where(j => j.FinancialImpactType == FinancialImpactType.Paiement)
                .Sum(j => j.Amount),
            TotalHonoraires = invoices
                .Where(i => i.InvoiceType == InvoiceType.Honoraires && i.Status == InvoiceStatus.Payee)
                .Sum(i => i.AmountTtc),
            ByIntermediary = byIntermediary
        };
    }
}
