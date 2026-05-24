using Contentieux.Application.Features.Cases.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Cases.Queries;

public class GetCaseByIdQuery : IRequest<CaseDetailDto>
{
    public int CaseId { get; set; }
}
