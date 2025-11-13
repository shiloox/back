using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

public interface IAmenityAccommodationTypeCommandService
{
    Task<AmenityAccommodationType> Handle(AssignAmenityToAccommodationTypeCommand command);
}
