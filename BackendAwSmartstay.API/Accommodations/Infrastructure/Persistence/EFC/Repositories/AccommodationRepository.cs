using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

public class AccommodationRepository(AppDbContext context)
    : BaseRepository<Accommodation>(context), IAccommodationRepository
{
    public override async Task<IEnumerable<Accommodation>> ListAsync()
    {
        return await context.Set<Accommodation>()
            .Include(x => x.AccommodationType)
            .Include(x => x.AccommodationSubType)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Accommodation>> ListByHostIdAsync(int hostId)
    {
        return await context.Set<Accommodation>()
            .Where(x => x.HostId == hostId)
            .Include(x => x.AccommodationType)
            .Include(x => x.AccommodationSubType)
            .AsNoTracking()
            .ToListAsync();
    }

    public override async Task<Accommodation?> FindByIdAsync(int id)
    {
        return await context.Set<Accommodation>()
            .Include(x => x.AccommodationType)
            .Include(x => x.AccommodationSubType)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
