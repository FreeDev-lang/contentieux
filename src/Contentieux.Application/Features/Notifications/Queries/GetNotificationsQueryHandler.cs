using Contentieux.Application.Common.Models;
using Contentieux.Application.Features.Notifications.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Notifications.Queries;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, PaginatedResponse<NotificationDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetNotificationsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<PaginatedResponse<NotificationDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Notifications
            .Query()
            .AsNoTracking()
            .Include(n => n.Case)
            .Where(n => n.UserId == _currentUserService.UserId);

        if (request.UnreadOnly)
        {
            query = query.Where(n => !n.IsRead);
        }

        var orderedQuery = query.OrderByDescending(n => n.CreatedAt);

        var paginatedList = await PaginatedList<Notification>.CreateAsync(
            orderedQuery,
            request.Page,
            request.PageSize,
            cancellationToken);

        return new PaginatedResponse<NotificationDto>
        {
            Data = paginatedList.Items.Select(NotificationMapper.ToDto).ToList(),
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
