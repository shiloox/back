using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

public interface IAmenityCommandService
{
    Task<Amenity> Handle(CreateAmenityCommand command);
    Task<Amenity> Handle(UpdateAmenityCommand command);
    Task Handle(DeleteAmenityCommand command);
}
