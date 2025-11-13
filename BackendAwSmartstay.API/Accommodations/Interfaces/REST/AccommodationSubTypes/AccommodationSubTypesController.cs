using System.Net.Mime;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationSubTypes.Resources;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationSubTypes.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationSubTypes;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Manage accommodation sub types catalog")]
public class AccommodationSubTypesController(
    IAccommodationSubTypeQueryService queryService,
    IAccommodationSubTypeCommandService commandService) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(Summary = "List sub types", Description = "List all accommodation sub types or filter by type id.")]
    public async Task<IActionResult> ListAsync([FromQuery] int? accommodationTypeId = null)
    {
        var items = await queryService.Handle(new ListAccommodationSubTypesQuery(accommodationTypeId));

        return Ok(items.Select(AccommodationSubTypeResourceAssembler.ToResource));
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "Get sub type by id")]
    [ProducesResponseType(typeof(AccommodationSubTypeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var subType = await queryService.Handle(new GetAccommodationSubTypeByIdQuery(id));
        return subType is null ? NotFound() : Ok(AccommodationSubTypeResourceAssembler.ToResource(subType));
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create sub type")]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAccommodationSubTypeResource resource)
    {
        try
        {
            var subType = await commandService.Handle(new CreateAccommodationSubTypeCommand(
                resource.AccommodationTypeId,
                resource.Code,
                resource.Name,
                resource.Description));

            var result = AccommodationSubTypeResourceAssembler.ToResource(subType);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
