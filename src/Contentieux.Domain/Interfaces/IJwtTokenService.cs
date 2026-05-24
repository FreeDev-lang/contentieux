using Contentieux.Domain.Entities;

namespace Contentieux.Domain.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user, string roleName, bool isCentral);
    string GenerateRefreshToken();
}
