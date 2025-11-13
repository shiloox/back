namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;

public record CreateAmenityCommand(string Name, string? Description, bool Active);
