using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Domain.Repositories;

public interface IAmenityRepository : IBaseRepository<Amenity>
{
    Task<IEnumerable<Amenity>> ListActiveAsync();
    Task<bool> ExistsByNameAsync(string name);
}
