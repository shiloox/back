using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.AmenityAccommodationTypes;

public class AmenityAccommodationTypeQueryService(IAmenityAccommodationTypeRepository mappingRepository)
    : IAmenityAccommodationTypeQueryService
{
    public async Task<IEnumerable<AmenityAccommodationType>> Handle(ListAmenityAccommodationTypesQuery query)
    {
        return await mappingRepository.ListByTypeAsync(query.AccommodationTypeId, query.AccommodationSubTypeId);
    }
}
