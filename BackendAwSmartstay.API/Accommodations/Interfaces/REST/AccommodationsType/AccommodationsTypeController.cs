using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationsType;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Accommodations Type Endpoints")]
public class AccommodationsTypeController
{
    
}