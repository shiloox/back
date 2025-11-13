namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;

public record CreateAccommodationTypeCommand(string Code, string Name, string? Description);
