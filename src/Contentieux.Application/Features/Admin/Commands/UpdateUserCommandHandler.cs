using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Commands;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public UpdateUserCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Repository<User>()
            .Query()
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException(nameof(User), request.UserId);
        }

        var emailExists = await _unitOfWork.Repository<User>()
            .Query()
            .AnyAsync(u => u.Email == request.Email && u.UserId != request.UserId, cancellationToken);

        if (emailExists)
        {
            throw new BadRequestException("Email already exists.");
        }

        var role = await _unitOfWork.Repository<Role>()
            .GetByIdAsync(request.RoleId);

        if (role is null)
        {
            throw new NotFoundException(nameof(Role), request.RoleId);
        }

        var direction = await _unitOfWork.Repository<Direction>()
            .GetByIdAsync(request.DirectionId);

        if (direction is null)
        {
            throw new NotFoundException(nameof(Direction), request.DirectionId);
        }

        var oldValues = new
        {
            user.Email,
            user.FullName,
            user.RoleId,
            user.DirectionId,
            user.IsActive
        };

        user.Email = request.Email;
        user.FullName = request.FullName;
        user.RoleId = request.RoleId;
        user.DirectionId = request.DirectionId;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<User>().UpdateAsync(user);
        await _auditService.LogAsync(
            AuditAction.Update,
            nameof(User),
            user.UserId,
            $"User {user.Username} updated.",
            oldValues,
            new
            {
                user.Email,
                user.FullName,
                user.RoleId,
                user.DirectionId,
                user.IsActive
            });
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
