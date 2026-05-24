using MediatR;

namespace Contentieux.Application.Features.Contracts.Commands;

public class CreateContractCommand : IRequest<int>
{
    public int IntermediaryId { get; set; }
    public string ContractNumber { get; set; } = string.Empty;
    public string ContractType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string FeeType { get; set; } = string.Empty;
    public decimal? FeeAmount { get; set; }
    public string? Description { get; set; }
}
