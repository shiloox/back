using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyAccommodationsConfiguration(this ModelBuilder builder)
    {
        builder.ApplyConfiguration(new AccommodationTypeConfiguration());
        builder.ApplyConfiguration(new AccommodationSubTypeConfiguration());
        builder.ApplyConfiguration(new AccommodationConfiguration());
        builder.ApplyConfiguration(new AmenityConfiguration());
        builder.ApplyConfiguration(new AmenityAccommodationTypeConfiguration());
        builder.ApplyConfiguration(new AmenityAccommodationConfiguration());
    }
}
