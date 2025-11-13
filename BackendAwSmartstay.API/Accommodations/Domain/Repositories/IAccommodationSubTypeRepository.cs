using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Shared.Domain.Repositories;

namespace BackendAwSmartstay.API.Accommodations.Domain.Repositories;

public interface IAccommodationSubTypeRepository : IBaseRepository<AccommodationSubType>
{
    Task<IEnumerable<AccommodationSubType>> ListByTypeIdAsync(int accommodationTypeId);
    Task<bool> ExistsByCodeWithinTypeAsync(string code, int accommodationTypeId);
    Task<AccommodationSubType?> FindByCodeAsync(string code);
}
