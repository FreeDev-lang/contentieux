using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Intermediaries.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Intermediaries.Queries;

public class GetIntermediaryByIdQueryHandler : IRequestHandler<GetIntermediaryByIdQuery, IntermediaryDetailDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetIntermediaryByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IntermediaryDetailDto> Handle(GetIntermediaryByIdQuery request, CancellationToken cancellationToken)
    {
        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .AsNoTracking()
            .Include(i => i.CaseIntermediaries)
                .ThenInclude(ci => ci.Case)
            .Include(i => i.Invoices)
            .FirstOrDefaultAsync(i => i.IntermediaryId == request.IntermediaryId, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), request.IntermediaryId);
        }

        var cases = intermediary.CaseIntermediaries
            .Select(ci => new IntermediaryCaseBriefDto
            {
                CaseId = ci.CaseId,
                ReferenceNumber = ci.Case.ReferenceNumber,
                Title = ci.Case.Title,
                Status = ci.Case.Status.ToString(),
                RoleInCase = ci.RoleInCase.ToString()
            })
            .OrderBy(c => c.ReferenceNumber)
            .ToList();

        var invoices = intermediary.Invoices
            .OrderByDescending(i => i.InvoiceDate)
            .Select(i => new IntermediaryInvoiceSummaryDto
            {
                InvoiceId = i.InvoiceId,
                InvoiceNumber = i.InvoiceNumber,
                InvoiceDate = i.InvoiceDate,
                AmountTtc = i.AmountTtc,
                Status = i.Status.ToString()
            })
            .ToList();

        var totalInvoiced = IntermediaryMapper.CalculateTotalInvoiced(intermediary.Invoices);

        return IntermediaryMapper.ToDetailDto(
            intermediary,
            intermediary.CaseIntermediaries.Count,
            totalInvoiced,
            cases,
            invoices);
    }
}
