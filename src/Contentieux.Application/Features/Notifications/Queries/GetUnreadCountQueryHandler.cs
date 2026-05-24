using Contentieux.Application.Features.Notifications.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;

namespace Contentieux.Application.Features.Notifications.Queries;

public class GetUnreadCountQueryHandler : IRequestHandler<GetUnreadCountQuery, UnreadCountDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUnreadCountQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<UnreadCountDto> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
    {
        var count = await _unitOfWork.Notifications.GetUnreadCountAsync(_currentUserService.UserId);

        return new UnreadCountDto { Count = count };
    }
}
