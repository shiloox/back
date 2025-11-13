using System.Net.Mime;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.Amenities.Resources;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.Amenities.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.Amenities;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Manage amenities catalog")]
public class AmenitiesController(
    IAmenityQueryService queryService,
    IAmenityCommandService commandService) : ControllerBase
{
    [HttpGet]
    [SwaggerOperation(Summary = "List amenities")]
    public async Task<IActionResult> ListAsync([FromQuery] bool activeOnly = false)
    {
        var items = await queryService.Handle(new ListAmenitiesQuery(activeOnly));

        return Ok(items.Select(AmenityResourceAssembler.ToResource));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var amenity = await queryService.Handle(new GetAmenityByIdQuery(id));
        return amenity is null ? NotFound() : Ok(AmenityResourceAssembler.ToResource(amenity));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAmenityResource resource)
    {
        try
        {
            var amenity = await commandService.Handle(new CreateAmenityCommand(resource.Name, resource.Description, resource.Active));
            var result = AmenityResourceAssembler.ToResource(amenity);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateAmenityResource resource)
    {
        try
        {
            var amenity = await commandService.Handle(new UpdateAmenityCommand(id, resource.Name, resource.Description, resource.Active));
            return Ok(AmenityResourceAssembler.ToResource(amenity));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        try
        {
            await commandService.Handle(new DeleteAmenityCommand(id));
            return Ok(new { message = $"Amenity {id} deleted." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
