using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationSubTypes.Resources;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationSubTypes.Transform;

public static class AccommodationSubTypeResourceAssembler
{
    public static AccommodationSubTypeResource ToResource(AccommodationSubType entity)
    {
        return new AccommodationSubTypeResource(
            entity.Id,
            entity.AccommodationTypeId,
            entity.AccommodationType?.Name ?? string.Empty,
            entity.Code,
            entity.Name,
            entity.Description);
    }
}
