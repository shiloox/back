using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Model.Queries.Amenities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Services.Amenities;

public interface IAmenityQueryService
{
    Task<IEnumerable<Amenity>> Handle(ListAmenitiesQuery query);
    Task<Amenity?> Handle(GetAmenityByIdQuery query);
}
