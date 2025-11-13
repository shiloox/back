using System.Net.Mime;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationTypes.Resources;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationTypes.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationTypes;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Manage accommodation type catalog")]
public class AccommodationTypesController(
    IAccommodationTypeQueryService queryService,
    IAccommodationTypeCommandService commandService) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(Summary = "List accommodation types", Description = "Returns every accommodation type.")]
    [ProducesResponseType(typeof(IEnumerable<AccommodationTypeResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAsync()
    {
        var items = await queryService.Handle(new ListAccommodationTypesQuery());
        return Ok(items.Select(AccommodationTypeResourceAssembler.ToResource));
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "Get accommodation type by id")]
    [ProducesResponseType(typeof(AccommodationTypeResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var type = await queryService.Handle(new GetAccommodationTypeByIdQuery(id));
        return type is null ? NotFound() : Ok(AccommodationTypeResourceAssembler.ToResource(type));
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create accommodation type")]
    [ProducesResponseType(typeof(AccommodationTypeResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAccommodationTypeResource resource)
    {
        try
        {
            var type = await commandService.Handle(new CreateAccommodationTypeCommand(resource.Code, resource.Name, resource.Description));
            var result = AccommodationTypeResourceAssembler.ToResource(type);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
