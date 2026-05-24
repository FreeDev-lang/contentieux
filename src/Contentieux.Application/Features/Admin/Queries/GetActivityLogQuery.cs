using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Admin.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetActivityLogQuery : IRequest<PaginatedResponse<ActivityLogDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int? UserId { get; set; }
    public string? Action { get; set; }
    public string? EntityType { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
