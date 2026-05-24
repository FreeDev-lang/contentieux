using Contentieux.Application.Features.ReferenceData.Dtos;
using Contentieux.Application.Features.ReferenceData.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contentieux.API.Controllers;

[Route("api/v1/reference-data")]
[Authorize]
public class ReferenceDataController : ApiController
{
    [HttpGet("courts")]
    public async Task<ActionResult<List<CourtLookupDto>>> GetCourts()
    {
        var result = await Mediator.Send(new GetCourtsQuery());
        return Ok(result);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryLookupDto>>> GetCategories()
    {
        var result = await Mediator.Send(new GetCategoriesQuery());
        return Ok(result);
    }

    [HttpGet("roles")]
    public async Task<ActionResult<List<RoleLookupDto>>> GetRoles()
    {
        var result = await Mediator.Send(new GetRolesQuery());
        return Ok(result);
    }

    [HttpGet("directions")]
    public async Task<ActionResult<List<DirectionLookupDto>>> GetDirections()
    {
        var result = await Mediator.Send(new GetDirectionsLookupQuery());
        return Ok(result);
    }
}
