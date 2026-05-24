using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Admin.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PaginatedResponse<UserDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUsersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResponse<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<User>()
            .Query()
            .AsNoTracking()
            .Include(u => u.Role)
            .Include(u => u.Direction)
            .AsQueryable();

        if (request.DirectionId.HasValue)
        {
            query = query.Where(u => u.DirectionId == request.DirectionId.Value);
        }

        if (request.RoleId.HasValue)
        {
            query = query.Where(u => u.RoleId == request.RoleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(u =>
                u.Username.Contains(request.Search) ||
                u.Email.Contains(request.Search) ||
                u.FullName.Contains(request.Search));
        }

        var orderedQuery = query.OrderBy(u => u.FullName);

        var paginatedList = await PaginatedList<User>.CreateAsync(
            orderedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PaginatedResponse<UserDto>
        {
            Data = paginatedList.Items.Select(AdminMapper.ToUserDto).ToList(),
            Pagination = new Pagination
            {
                Page = paginatedList.Page,
                PageSize = paginatedList.PageSize,
                TotalItems = paginatedList.TotalItems,
                TotalPages = paginatedList.TotalPages
            }
        };
    }
}
