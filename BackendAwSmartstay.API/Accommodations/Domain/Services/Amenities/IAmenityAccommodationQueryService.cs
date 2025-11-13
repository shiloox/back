using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

public interface IAmenityAccommodationQueryService
{
    Task<IEnumerable<AmenityAccommodation>> Handle(ListAmenitiesByAccommodationQuery query);
}
