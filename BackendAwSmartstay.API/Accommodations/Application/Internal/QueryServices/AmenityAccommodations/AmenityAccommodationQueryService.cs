using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AmenityAccommodations;

public class AmenityAccommodationQueryService(IAmenityAccommodationRepository amenityAccommodationRepository)
    : IAmenityAccommodationQueryService
{
    public async Task<IEnumerable<AmenityAccommodation>> Handle(ListAmenitiesByAccommodationQuery query)
    {
        return await amenityAccommodationRepository.ListByAccommodationIdAsync(query.AccommodationId);
    }
}
