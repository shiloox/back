using System.ComponentModel.DataAnnotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes.Resources;

public class CreateAmenityAccommodationTypeResource
{
    [Required]
    public int AmenityId { get; set; }

    [Required]
    public int AccommodationTypeId { get; set; }

    [Required]
    public int AccommodationSubTypeId { get; set; }
}
