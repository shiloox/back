using System.Net.Mime;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations.Resources;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Assign amenities to specific accommodations")]
public class AmenityAccommodationsController(
    IAmenityAccommodationQueryService queryService,
    IAmenityAccommodationCommandService commandService) : ControllerBase
{
    [HttpGet("{accommodationId:int}")]
    [SwaggerOperation(Summary = "List amenities for an accommodation")]
    public async Task<IActionResult> ListByAccommodationAsync(int accommodationId)
    {
        var items = await queryService.Handle(new ListAmenitiesByAccommodationQuery(accommodationId));
        return Ok(items.Select(AmenityAccommodationResourceAssembler.ToResource));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAmenityAccommodationResource resource)
    {
        try
        {
            var assignment = await commandService.Handle(new AssignAmenityToAccommodationCommand(resource.AmenityId, resource.AccommodationId));
            var result = AmenityAccommodationResourceAssembler.ToResource(assignment);
            return CreatedAtAction(nameof(ListByAccommodationAsync), new { accommodationId = resource.AccommodationId }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
