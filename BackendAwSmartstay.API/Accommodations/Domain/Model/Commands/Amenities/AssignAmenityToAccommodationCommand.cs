namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;

public record AssignAmenityToAccommodationCommand(int AmenityId, int AccommodationId);
