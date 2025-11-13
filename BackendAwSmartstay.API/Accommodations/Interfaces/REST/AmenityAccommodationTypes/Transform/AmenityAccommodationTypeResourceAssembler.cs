using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes.Resources;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes.Transform;

public static class AmenityAccommodationTypeResourceAssembler
{
    public static AmenityAccommodationTypeResource ToResource(AmenityAccommodationType entity)
    {
        return new AmenityAccommodationTypeResource(
            entity.Id,
            entity.AmenityId,
            entity.Amenity?.Name ?? string.Empty,
            entity.AccommodationTypeId,
            entity.AccommodationType?.Name ?? string.Empty,
            entity.AccommodationSubTypeId,
            entity.AccommodationSubType?.Name ?? string.Empty);
    }
}
