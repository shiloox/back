using System.Net.Mime;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Accommodations;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations.Resources;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Manage accommodations inventory")]
public class AccommodationsController(
    IAccommodationQueryService queryService,
    IAccommodationCommandService commandService) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(Summary = "List accommodations", Description = "Returns every accommodation or filters by host id.")]
    public async Task<IActionResult> ListAsync([FromQuery] int? hostId = null)
    {
        var items = await queryService.Handle(new ListAccommodationsQuery(hostId));

        return Ok(items.Select(AccommodationResourceAssembler.ToResource));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AccommodationResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var accommodation = await queryService.Handle(new GetAccommodationByIdQuery(id));
        return accommodation is null ? NotFound() : Ok(AccommodationResourceAssembler.ToResource(accommodation));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AccommodationResource), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAccommodationResource resource)
    {
        try
        {
            var accommodation = await commandService.Handle(new CreateAccommodationCommand(
                resource.HostId,
                resource.Name,
                resource.Location,
                resource.BasePrice,
                resource.ImageUrl,
                resource.Description,
                resource.Status,
                resource.AccommodationTypeId,
                resource.AccommodationSubTypeId));

            var result = AccommodationResourceAssembler.ToResource(accommodation);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
