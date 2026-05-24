using Contentieux.Application.Features.Search.Dtos;
using Contentieux.Application.Features.Search.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/search")]
[Authorize]
public class SearchController : ApiController
{
    [HttpGet]
    public async Task<ActionResult<GlobalSearchResultDto>> Search([FromQuery] string q)
    {
        var result = await Mediator.Send(new GetGlobalSearchQuery { Q = q });
        return Ok(result);
    }
}
