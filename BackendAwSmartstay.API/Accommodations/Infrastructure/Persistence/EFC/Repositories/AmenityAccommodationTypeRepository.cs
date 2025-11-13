using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Domain.Repositories;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using BackendAwSmartstay.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Repositories;

public class AmenityAccommodationTypeRepository(AppDbContext context)
    : BaseRepository<AmenityAccommodationType>(context), IAmenityAccommodationTypeRepository
{
    public async Task<IEnumerable<AmenityAccommodationType>> ListByTypeAsync(int accommodationTypeId, int? accommodationSubTypeId)
    {
        var query = context.Set<AmenityAccommodationType>()
            .Include(x => x.Amenity)
            .Where(x => x.AccommodationTypeId == accommodationTypeId);

        if (accommodationSubTypeId.HasValue)
            query = query.Where(x => x.AccommodationSubTypeId == accommodationSubTypeId);

        return await query.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int amenityId, int accommodationTypeId, int accommodationSubTypeId)
    {
        return await context.Set<AmenityAccommodationType>()
            .AnyAsync(x => x.AmenityId == amenityId &&
                           x.AccommodationTypeId == accommodationTypeId &&
                           x.AccommodationSubTypeId == accommodationSubTypeId);
    }
}
