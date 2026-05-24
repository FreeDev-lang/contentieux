using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Auth.Dtos;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Contentieux.Application.Features.Auth.Commands;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, LoginResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IAuditService _auditService;
    private readonly IConfiguration _configuration;

    public RefreshTokenCommandHandler(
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

    public async Task<LoginResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Repository<User>()
            .Query()
            .Include(u => u.Role)
            .Include(u => u.Direction)
            .FirstOrDefaultAsync(
                u => u.RefreshToken == request.RefreshToken &&
                     u.IsActive,
                cancellationToken);

        if (user is null ||
            user.RefreshTokenExpiry is null ||
            user.RefreshTokenExpiry <= DateTime.UtcNow)
        {
            throw new ForbiddenException("Invalid or expired refresh token.");
        }

        var expiryMinutes = _configuration.GetValue("Jwt:ExpiryMinutes", 60);
        var refreshTokenExpiryDays = _configuration.GetValue("Jwt:RefreshTokenExpiryDays", 7);
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var accessToken = _jwtTokenService.GenerateAccessToken(user, user.Role.RoleName, user.Direction.IsCentral);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshTokenExpiryDays);
        user.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Repository<User>().UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Update, "user", user.UserId, "Token refreshed", saveImmediately: true);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = AuthMapper.ToUserInfoDto(user)
        };
    }
}
