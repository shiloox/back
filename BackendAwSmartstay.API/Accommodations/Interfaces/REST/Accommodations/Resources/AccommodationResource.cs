namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations.Resources;

public record AccommodationResource(
    int Id,
    int HostId,
    string Name,
    string? Location,
    decimal BasePrice,
    string? ImageUrl,
    string? Description,
    string Status,
    int AccommodationTypeId,
    string AccommodationTypeName,
    int? AccommodationSubTypeId,
    string? AccommodationSubTypeName);
