using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Domain.Repositories;

public interface IAmenityAccommodationRepository : IBaseRepository<AmenityAccommodation>
{
    Task<IEnumerable<AmenityAccommodation>> ListByAccommodationIdAsync(int accommodationId);
    Task<bool> ExistsAsync(int amenityId, int accommodationId);
}
