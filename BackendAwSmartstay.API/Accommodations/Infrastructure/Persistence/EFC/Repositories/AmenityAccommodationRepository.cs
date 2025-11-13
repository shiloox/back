using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

public class AmenityAccommodationRepository(AppDbContext context)
    : BaseRepository<AmenityAccommodation>(context), IAmenityAccommodationRepository
{
    public async Task<IEnumerable<AmenityAccommodation>> ListByAccommodationIdAsync(int accommodationId)
    {
        return await context.Set<AmenityAccommodation>()
            .Where(x => x.AccommodationId == accommodationId)
            .Include(x => x.Amenity)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int amenityId, int accommodationId)
    {
        return await context.Set<AmenityAccommodation>()
            .AnyAsync(x => x.AmenityId == amenityId && x.AccommodationId == accommodationId);
    }
}
