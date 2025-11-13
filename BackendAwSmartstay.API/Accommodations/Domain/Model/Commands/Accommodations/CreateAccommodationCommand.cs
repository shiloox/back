namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Accommodations;

public record CreateAccommodationCommand(
    int HostId,
    string Name,
    string? Location,
    decimal BasePrice,
    string? ImageUrl,
    string? Description,
    string Status,
    int AccommodationTypeId,
    int? AccommodationSubTypeId);
