namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;

public record UpdateAmenityCommand(int Id, string Name, string? Description, bool Active);
