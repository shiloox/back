using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

public class AccommodationTypeRepository(AppDbContext context)
    : BaseRepository<AccommodationType>(context), IAccommodationTypeRepository
{
    public async Task<AccommodationType?> FindByCodeAsync(string code)
    {
        return await context.Set<AccommodationType>()
            .Include(x => x.SubTypes)
            .FirstOrDefaultAsync(x => x.Code == code);
    }

    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await context.Set<AccommodationType>()
            .AnyAsync(x => x.Code == code);
    }

    public override async Task<IEnumerable<AccommodationType>> ListAsync()
    {
        return await context.Set<AccommodationType>()
            .Include(x => x.SubTypes)
            .AsNoTracking()
            .ToListAsync();
    }
}
