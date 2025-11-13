using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations.Resources;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations.Transform;

public static class AccommodationResourceAssembler
{
    public static AccommodationResource ToResource(Accommodation entity)
    {
        return new AccommodationResource(
            entity.Id,
            entity.HostId,
            entity.Name,
            entity.Location,
            entity.BasePrice,
            entity.ImageUrl,
            entity.Description,
            entity.Status,
            entity.AccommodationTypeId,
            entity.AccommodationType?.Name ?? string.Empty,
            entity.AccommodationSubTypeId,
            entity.AccommodationSubType?.Name);
    }
}
