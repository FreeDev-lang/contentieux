using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Auth.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Contentieux.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IAuditService _auditService;
    private readonly IConfiguration _configuration;
    private const int LockoutThreshold = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan FailureWindow = TimeSpan.FromMinutes(15);

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        IAuditService auditService,
        IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _auditService = auditService;
        _configuration = configuration;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Repository<User>()
            .Query()
            .Include(u => u.Role)
            .Include(u => u.Direction)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive, cancellationToken);

        if (user is null)
        {
            throw new BadRequestException("Invalid username or password.");
        }

        var now = DateTime.UtcNow;

        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
        {
            var remaining = (user.LockoutEnd.Value - DateTime.UtcNow).Minutes;
            throw new BadRequestException($"Account locked. Try again in {remaining} minutes.");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            if (user.LastFailedLoginAt.HasValue && now - user.LastFailedLoginAt.Value > FailureWindow)
            {
                user.FailedLoginAttempts = 0;
            }

            user.FailedLoginAttempts++;
            user.LastFailedLoginAt = now;

            if (user.FailedLoginAttempts >= LockoutThreshold)
            {
                user.LockoutEnd = now.Add(LockoutDuration);
                user.FailedLoginAttempts = 0;
            }

            user.UpdatedAt = now;
            await _unitOfWork.Repository<User>().UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new BadRequestException("Invalid username or password.");
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;
        user.LastFailedLoginAt = null;

        var expiryMinutes = _configuration.GetValue("Jwt:ExpiryMinutes", 60);
        var refreshTokenExpiryDays = _configuration.GetValue("Jwt:RefreshTokenExpiryDays", 7);
        var expiresAt = now.AddMinutes(expiryMinutes);

        var accessToken = _jwtTokenService.GenerateAccessToken(user, user.Role.RoleName, user.Direction.IsCentral);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshTokenExpiryDays);
        user.LastLogin = now;
        user.UpdatedAt = now;

        await _unitOfWork.Repository<User>().UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(
            AuditAction.Login,
            nameof(User),
            user.UserId,
            $"User {user.Username} logged in.",
            saveImmediately: true);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = AuthMapper.ToUserInfoDto(user)
        };
    }
}
