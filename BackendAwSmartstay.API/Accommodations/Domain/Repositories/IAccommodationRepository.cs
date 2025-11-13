using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Domain.Repositories;

public interface IAccommodationRepository : IBaseRepository<Accommodation>
{
    Task<IEnumerable<Accommodation>> ListByHostIdAsync(int hostId);
}
