using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Invoices.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;

namespace Contentieux.Application.Features.Invoices;

internal static class InvoiceMapper
{
    public static InvoiceDto ToDto(Invoice invoice)
    {
        return new InvoiceDto
        {
            InvoiceId = invoice.InvoiceId,
            InvoiceNumber = invoice.InvoiceNumber,
            CaseId = invoice.CaseId,
            CaseReference = invoice.Case.ReferenceNumber,
            IntermediaryId = invoice.IntermediaryId,
            IntermediaryName = invoice.Intermediary.FullName,
            InvoiceDate = invoice.InvoiceDate,
            AmountHt = invoice.AmountHt,
            TaxAmount = invoice.TaxAmount,
            AmountTtc = invoice.AmountTtc,
            InvoiceType = invoice.InvoiceType.ToString(),
            Description = invoice.Description,
            Status = invoice.Status.ToString(),
            ValidatedByName = invoice.ValidatedByUser?.FullName,
            ValidatedAt = invoice.ValidatedAt,
            PaidAt = invoice.PaidAt,
            PaymentReference = invoice.PaymentReference,
            DocumentId = invoice.DocumentId,
            RejectionReason = invoice.RejectionReason,
            CreatedByName = invoice.CreatedByUser.FullName,
            CreatedAt = invoice.CreatedAt
        };
    }
}

internal static class InvoiceAccess
{
    public static void EnsureManagerRole(ICurrentUserService currentUserService)
    {
        var role = currentUserService.Role;

        if (!string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(role, "responsable", StringComparison.OrdinalIgnoreCase))
        {
            throw new ForbiddenException("Only responsable or admin can perform this action.");
        }
    }
}
