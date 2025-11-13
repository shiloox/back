namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;

public record AssignAmenityToAccommodationTypeCommand(int AmenityId, int AccommodationTypeId, int AccommodationSubTypeId);
