using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Admin.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var usernameExists = await _unitOfWork.Repository<User>()
            .Query()
            .AnyAsync(u => u.Username == request.Username, cancellationToken);

        if (usernameExists)
        {
            throw new BadRequestException("Username already exists.");
        }

        var emailExists = await _unitOfWork.Repository<User>()
            .Query()
            .AnyAsync(u => u.Email == request.Email, cancellationToken);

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

        var now = DateTime.UtcNow;

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            RoleId = request.RoleId,
            DirectionId = request.DirectionId,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<User>().AddAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Create,
            nameof(User),
            user.UserId,
            $"User {user.Username} created.");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.UserId;
    }
}
