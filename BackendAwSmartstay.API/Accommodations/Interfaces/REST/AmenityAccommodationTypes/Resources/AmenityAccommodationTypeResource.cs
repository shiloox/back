namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodationTypes.Resources;

public record AmenityAccommodationTypeResource(
    int Id,
    int AmenityId,
    string AmenityName,
    int AccommodationTypeId,
    string AccommodationTypeName,
    int AccommodationSubTypeId,
    string AccommodationSubTypeName);
