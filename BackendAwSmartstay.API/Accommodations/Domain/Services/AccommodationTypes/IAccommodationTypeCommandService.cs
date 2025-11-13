using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Commands.AccommodationTypes;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;

public interface IAccommodationTypeCommandService
{
    Task<AccommodationType> Handle(CreateAccommodationTypeCommand command);
}
