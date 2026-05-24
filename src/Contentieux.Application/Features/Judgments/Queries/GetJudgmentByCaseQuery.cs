using Contentieux.Application.Features.Judgments.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Judgments.Queries;

public class GetJudgmentByCaseQuery : IRequest<JudgmentDto?>
{
    public int CaseId { get; set; }
}
