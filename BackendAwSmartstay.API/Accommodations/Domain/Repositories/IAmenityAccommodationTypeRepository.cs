using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Domain.Repositories;

public interface IAmenityAccommodationTypeRepository : IBaseRepository<AmenityAccommodationType>
{
    Task<IEnumerable<AmenityAccommodationType>> ListByTypeAsync(int accommodationTypeId, int? accommodationSubTypeId);
    Task<bool> ExistsAsync(int amenityId, int accommodationTypeId, int accommodationSubTypeId);
}
