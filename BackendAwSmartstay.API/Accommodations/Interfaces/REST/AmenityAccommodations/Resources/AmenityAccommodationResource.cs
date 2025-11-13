namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.AmenityAccommodations.Resources;

public record AmenityAccommodationResource(
    int Id,
    int AmenityId,
    string AmenityName,
    int AccommodationId,
    string AccommodationName);
