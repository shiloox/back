using System.Net.Mime;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes.Resources;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Define amenity availability per accommodation type/sub-type")]
public class AmenityAccommodationTypesController(
    IAmenityAccommodationTypeQueryService queryService,
    IAmenityAccommodationTypeCommandService commandService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromQuery] int accommodationTypeId, [FromQuery] int? accommodationSubTypeId = null)
    {
        if (accommodationTypeId == 0) return BadRequest(new { message = "accommodationTypeId is required." });

        var items = await queryService.Handle(new ListAmenityAccommodationTypesQuery(accommodationTypeId, accommodationSubTypeId));
        return Ok(items.Select(AmenityAccommodationTypeResourceAssembler.ToResource));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAmenityAccommodationTypeResource resource)
    {
        try
        {
            var mapping = await commandService.Handle(new AssignAmenityToAccommodationTypeCommand(
                resource.AmenityId,
                resource.AccommodationTypeId,
                resource.AccommodationSubTypeId));
            var result = AmenityAccommodationTypeResourceAssembler.ToResource(mapping);
            return CreatedAtAction(nameof(ListAsync),
                new { accommodationTypeId = result.AccommodationTypeId, accommodationSubTypeId = result.AccommodationSubTypeId }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
