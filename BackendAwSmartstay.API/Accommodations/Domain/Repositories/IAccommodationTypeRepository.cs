using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Domain.Repositories;

public interface IAccommodationTypeRepository : IBaseRepository<AccommodationType>
{
    Task<AccommodationType?> FindByCodeAsync(string code);
    Task<bool> ExistsByCodeAsync(string code);
}
