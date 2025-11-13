using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations.Resources;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations.Transform;

public static class AmenityAccommodationResourceAssembler
{
    public static AmenityAccommodationResource ToResource(AmenityAccommodation entity)
    {
        return new AmenityAccommodationResource(
            entity.Id,
            entity.AmenityId,
            entity.Amenity?.Name ?? string.Empty,
            entity.AccommodationId,
            entity.Accommodation?.Name ?? string.Empty);
    }
}
