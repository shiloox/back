using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.Accommodations;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.Accommodations;

public interface IAccommodationCommandService
{
    Task<Accommodation> Handle(CreateAccommodationCommand command);
}
