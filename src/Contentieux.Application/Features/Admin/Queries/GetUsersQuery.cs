using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Admin.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetUsersQuery : IRequest<PaginatedResponse<UserDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int? DirectionId { get; set; }
    public int? RoleId { get; set; }
    public string? Search { get; set; }
}
