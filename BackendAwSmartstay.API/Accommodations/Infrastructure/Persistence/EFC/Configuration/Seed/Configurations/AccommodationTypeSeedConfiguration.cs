using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.ValueObjects;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Constants;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;

public static class AccommodationTypeSeedConfiguration
{
    public static void SeedAccommodationTypes(this ModelBuilder builder)
    {
        builder.Entity<AccommodationType>().HasData(
            new AccommodationType((int)AccommodationTypeSeedId.Hotel, AccommodationTypeCodes.Hotel, "Hotel",
                "Full service hotels"),
            new AccommodationType((int)AccommodationTypeSeedId.Cabin, AccommodationTypeCodes.Cabin, "Cabin",
                "Nature cabins"),
            new AccommodationType((int)AccommodationTypeSeedId.Room, AccommodationTypeCodes.Room, "Room",
                "Individual rooms inside hotels"));
    }
}
