using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

public class AmenityRepository(AppDbContext context)
    : BaseRepository<Amenity>(context), IAmenityRepository
{
    public async Task<IEnumerable<Amenity>> ListActiveAsync()
    {
        return await context.Set<Amenity>()
            .Where(x => x.Active)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        var normalized = name.Trim().ToLower();
        return await context.Set<Amenity>()
            .AnyAsync(x => x.Name.ToLower() == normalized);
    }
}
