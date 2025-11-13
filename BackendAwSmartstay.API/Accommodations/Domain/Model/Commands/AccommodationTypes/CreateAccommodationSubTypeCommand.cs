namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;

public record CreateAccommodationSubTypeCommand(
    int AccommodationTypeId,
    string Code,
    string Name,
    string? Description);
