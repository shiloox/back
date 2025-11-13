using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Constants;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;

public static class AccommodationSubTypeSeedConfiguration
{
    public static void SeedAccommodationSubTypes(this ModelBuilder builder)
    {
        builder.Entity<AccommodationSubType>().HasData(
            new AccommodationSubType((int)AccommodationSubTypeSeedId.BoutiqueHotel,
                (int)AccommodationTypeSeedId.Hotel, "boutique", "Boutique Hotel", "Small curated experience"),
            new AccommodationSubType((int)AccommodationSubTypeSeedId.ResortHotel,
                (int)AccommodationTypeSeedId.Hotel, "resort", "Resort Hotel", "Beachfront resort"),
            new AccommodationSubType((int)AccommodationSubTypeSeedId.ForestCabin,
                (int)AccommodationTypeSeedId.Cabin, "forest-cabin", "Forest Cabin", "Cabin surrounded by forest"),
            new AccommodationSubType((int)AccommodationSubTypeSeedId.StandardRoom,
                (int)AccommodationTypeSeedId.Room, "standard-room", "Standard Room", "Queen bed room"),
            new AccommodationSubType((int)AccommodationSubTypeSeedId.DeluxeRoom,
                (int)AccommodationTypeSeedId.Room, "deluxe-room", "Deluxe Room", "King bed suite"));
    }
}
