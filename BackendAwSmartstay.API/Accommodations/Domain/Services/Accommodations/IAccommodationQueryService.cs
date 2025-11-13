using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Accommodations;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.Accommodations;

public interface IAccommodationQueryService
{
    Task<IEnumerable<Accommodation>> Handle(ListAccommodationsQuery query);
    Task<Accommodation?> Handle(GetAccommodationByIdQuery query);
}
