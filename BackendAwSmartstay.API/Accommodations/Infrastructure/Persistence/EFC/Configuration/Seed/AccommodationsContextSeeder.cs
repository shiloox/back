using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed;

public static class AccommodationsContextSeeder
{
    public static void SeedAccommodationsContext(this ModelBuilder builder)
    {
        builder.SeedAccommodationTypes();
        builder.SeedAccommodationSubTypes();
        builder.SeedAmenities();
        builder.SeedAccommodations();
        builder.SeedAmenityAccommodationTypes();
        builder.SeedAmenityAccommodations();
    }
}
