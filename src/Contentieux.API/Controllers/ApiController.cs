using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class ApiController : ControllerBase
{
    protected IMediator Mediator =>
        HttpContext.RequestServices.GetRequiredService<IMediator>();
}
