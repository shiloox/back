using System.ComponentModel.DataAnnotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations.Resources;

public class CreateAmenityAccommodationResource
{
    [Required]
    public int AmenityId { get; set; }

    [Required]
    public int AccommodationId { get; set; }
}
