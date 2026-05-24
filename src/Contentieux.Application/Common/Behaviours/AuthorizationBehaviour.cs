using System.Reflection;
using Contentieux.Application.Common.Attributes;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Common.Behaviours;

public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public AuthorizationBehaviour(ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var permissionAttributes = request.GetType().GetCustomAttributes<RequirePermissionAttribute>().ToList();

        if (!permissionAttributes.Any())
            return await next();

        var userRoleId = await GetUserRoleIdAsync();

        var rolePermissions = await _unitOfWork.Repository<Contentieux.Domain.Entities.RolePermission>()
            .Query()
            .Where(rp => rp.RoleId == userRoleId)
            .Join(
                _unitOfWork.Repository<Contentieux.Domain.Entities.Permission>().Query(),
                rp => rp.PermissionId,
                p => p.PermissionId,
                (rp, p) => p.PermissionCode)
            .ToListAsync(cancellationToken);

        foreach (var attr in permissionAttributes)
        {
            if (!rolePermissions.Contains(attr.Permission))
                throw new ForbiddenException();
        }

        return await next();
    }

    private async Task<int> GetUserRoleIdAsync()
    {
        var user = await _unitOfWork.Repository<Contentieux.Domain.Entities.User>()
            .Query()
            .Where(u => u.UserId == _currentUser.UserId)
            .Select(u => u.RoleId)
            .FirstOrDefaultAsync();

        if (user == 0)
            throw new ForbiddenException();

        return user;
    }
}
