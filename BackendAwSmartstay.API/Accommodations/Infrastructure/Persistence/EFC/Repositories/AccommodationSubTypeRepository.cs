using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

public class AccommodationSubTypeRepository(AppDbContext context)
    : BaseRepository<AccommodationSubType>(context), IAccommodationSubTypeRepository
{
    public async Task<IEnumerable<AccommodationSubType>> ListByTypeIdAsync(int accommodationTypeId)
    {
        return await context.Set<AccommodationSubType>()
            .Where(x => x.AccommodationTypeId == accommodationTypeId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExistsByCodeWithinTypeAsync(string code, int accommodationTypeId)
    {
        return await context.Set<AccommodationSubType>()
            .AnyAsync(x => x.Code == code && x.AccommodationTypeId == accommodationTypeId);
    }

    public async Task<AccommodationSubType?> FindByCodeAsync(string code)
    {
        return await context.Set<AccommodationSubType>()
            .FirstOrDefaultAsync(x => x.Code == code);
    }
}
