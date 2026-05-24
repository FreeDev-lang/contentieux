using Contentieux.Application.Features.Contracts.Dtos;
using Contentieux.Domain.Entities;

namespace Contentieux.Application.Features.Contracts;

internal static class ContractMapper
{
    public static ContractDto ToDto(Contract contract)
    {
        return new ContractDto
        {
            ContractId = contract.ContractId,
            IntermediaryId = contract.IntermediaryId,
            IntermediaryName = contract.Intermediary.FullName,
            ContractNumber = contract.ContractNumber,
            ContractType = contract.ContractType.ToString(),
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            FeeType = contract.FeeType.ToString(),
            FeeAmount = contract.FeeAmount,
            Description = contract.Description,
            DocumentId = contract.DocumentId,
            IsActive = contract.IsActive,
            CreatedByName = contract.CreatedByUser.FullName,
            CreatedAt = contract.CreatedAt
        };
    }
}
