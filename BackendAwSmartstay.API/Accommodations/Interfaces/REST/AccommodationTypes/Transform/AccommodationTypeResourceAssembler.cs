using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationTypes.Resources;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationTypes.Transform;

public static class AccommodationTypeResourceAssembler
{
    public static AccommodationTypeResource ToResource(AccommodationType entity) =>
        new(entity.Id, entity.Code, entity.Name, entity.Description);
}
