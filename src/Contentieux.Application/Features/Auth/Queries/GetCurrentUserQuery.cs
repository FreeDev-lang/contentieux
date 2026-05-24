using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Auth.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Auth.Queries;

public class GetCurrentUserQuery : IRequest<UserInfoDto>
{
}

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserInfoDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentUserQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<UserInfoDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId == 0)
        {
            throw new ForbiddenException("User is not authenticated.");
        }

        var user = await _unitOfWork.Repository<User>()
            .Query()
            .Include(u => u.Role)
            .Include(u => u.Direction)
            .FirstOrDefaultAsync(u => u.UserId == _currentUserService.UserId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException(nameof(User), _currentUserService.UserId);
        }

        return AuthMapper.ToUserInfoDto(user);
    }
}
