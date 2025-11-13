using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Application.Internal.QueryServices.Amenities;

public class AmenityQueryService(IAmenityRepository amenityRepository) : IAmenityQueryService
{
    public async Task<IEnumerable<Amenity>> Handle(ListAmenitiesQuery query)
    {
        return query.ActiveOnly
            ? await amenityRepository.ListActiveAsync()
            : await amenityRepository.ListAsync();
    }

    public async Task<Amenity?> Handle(GetAmenityByIdQuery query)
    {
        return await amenityRepository.FindByIdAsync(query.Id);
    }
}
