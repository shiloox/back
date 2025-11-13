namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AccommodationSubTypes.Resources;

public record AccommodationSubTypeResource(
    int Id,
    int AccommodationTypeId,
    string AccommodationTypeName,
    string Code,
    string Name,
    string? Description);
