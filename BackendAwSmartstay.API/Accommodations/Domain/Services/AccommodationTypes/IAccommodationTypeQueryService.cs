using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.AccommodationTypes;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;

public interface IAccommodationTypeQueryService
{
    Task<IEnumerable<AccommodationType>> Handle(ListAccommodationTypesQuery query);
    Task<AccommodationType?> Handle(GetAccommodationTypeByIdQuery query);
    Task<AccommodationType?> Handle(GetAccommodationTypeByCodeQuery query);
}
