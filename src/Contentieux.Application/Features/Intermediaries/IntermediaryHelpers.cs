using Contentieux.Application.Features.Intermediaries.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;

namespace Contentieux.Application.Features.Intermediaries;

internal static class IntermediaryMapper
{
    public static IntermediaryDto ToDto(Intermediary intermediary, int caseCount, decimal totalInvoiced)
    {
        return new IntermediaryDto
        {
            IntermediaryId = intermediary.IntermediaryId,
            IntermediaryType = intermediary.IntermediaryType.ToString(),
            FullName = intermediary.FullName,
            LicenseNumber = intermediary.LicenseNumber,
            Speciality = intermediary.Speciality,
            BarAssociation = intermediary.BarAssociation,
            Address = intermediary.Address,
            Phone = intermediary.Phone,
            Email = intermediary.Email,
            BankAccount = intermediary.BankAccount,
            IsActive = intermediary.IsActive,
            Notes = intermediary.Notes,
            CaseCount = caseCount,
            TotalInvoiced = totalInvoiced
        };
    }

    public static IntermediaryDetailDto ToDetailDto(
        Intermediary intermediary,
        int caseCount,
        decimal totalInvoiced,
        IEnumerable<IntermediaryCaseBriefDto> cases,
        IEnumerable<IntermediaryInvoiceSummaryDto> invoices)
    {
        var dto = ToDto(intermediary, caseCount, totalInvoiced);

        return new IntermediaryDetailDto
        {
            IntermediaryId = dto.IntermediaryId,
            IntermediaryType = dto.IntermediaryType,
            FullName = dto.FullName,
            LicenseNumber = dto.LicenseNumber,
            Speciality = dto.Speciality,
            BarAssociation = dto.BarAssociation,
            Address = dto.Address,
            Phone = dto.Phone,
            Email = dto.Email,
            BankAccount = dto.BankAccount,
            IsActive = dto.IsActive,
            Notes = dto.Notes,
            CaseCount = dto.CaseCount,
            TotalInvoiced = dto.TotalInvoiced,
            Cases = cases.ToList(),
            Invoices = invoices.ToList()
        };
    }

    public static decimal CalculateTotalInvoiced(IEnumerable<Invoice> invoices)
    {
        return invoices
            .Where(i => i.Status != InvoiceStatus.Rejetee)
            .Sum(i => i.AmountTtc);
    }
}
