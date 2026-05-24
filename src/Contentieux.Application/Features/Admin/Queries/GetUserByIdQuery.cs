using Contentieux.Application.Features.Admin.Dtos;
using MediatR;

namespace Contentieux.Application.Features.Admin.Queries;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public int UserId { get; set; }
}
