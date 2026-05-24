using Contentieux.Application.Features.Auth.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Auth.Commands;

public class RefreshTokenCommand : IRequest<LoginResponse>
{
    public string RefreshToken { get; set; } = string.Empty;
}
