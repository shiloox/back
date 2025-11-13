using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.Amenities.Resources;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.Amenities.Transform;

public static class AmenityResourceAssembler
{
    public static AmenityResource ToResource(Amenity entity) =>
        new(entity.Id, entity.Name, entity.Description, entity.Active);
}
