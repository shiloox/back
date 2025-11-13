using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.AccommodationTypes;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.AccommodationTypes;

public interface IAccommodationSubTypeQueryService
{
    Task<IEnumerable<AccommodationSubType>> Handle(ListAccommodationSubTypesQuery query);
    Task<AccommodationSubType?> Handle(GetAccommodationSubTypeByIdQuery query);
}
