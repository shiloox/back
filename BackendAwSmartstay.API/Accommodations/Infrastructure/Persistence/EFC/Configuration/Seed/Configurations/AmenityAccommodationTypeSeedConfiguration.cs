using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Constants;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;

public static class AmenityAccommodationTypeSeedConfiguration
{
    public static void SeedAmenityAccommodationTypes(this ModelBuilder builder)
    {
        builder.Entity<AmenityAccommodationType>().HasData(
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.AuroraBoutiqueWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationTypeSeedId.Hotel,
                (int)AccommodationSubTypeSeedId.BoutiqueHotel),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.PacificaResortPool,
                (int)AmenitySeedId.HeatedPool, (int)AccommodationTypeSeedId.Hotel,
                (int)AccommodationSubTypeSeedId.ResortHotel),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.AuroraBoutiqueBreakfast,
                (int)AmenitySeedId.BreakfastBuffet, (int)AccommodationTypeSeedId.Hotel,
                (int)AccommodationSubTypeSeedId.BoutiqueHotel),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.PacificaResortBreakfast,
                (int)AmenitySeedId.BreakfastBuffet, (int)AccommodationTypeSeedId.Hotel,
                (int)AccommodationSubTypeSeedId.ResortHotel),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.PacificaResortOceanView,
                (int)AmenitySeedId.OceanView, (int)AccommodationTypeSeedId.Hotel,
                (int)AccommodationSubTypeSeedId.ResortHotel),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.LunaCabinFireplace,
                (int)AmenitySeedId.Fireplace, (int)AccommodationTypeSeedId.Cabin,
                (int)AccommodationSubTypeSeedId.ForestCabin),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.LunaCabinWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationTypeSeedId.Cabin,
                (int)AccommodationSubTypeSeedId.ForestCabin),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.StandardRoomWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationTypeSeedId.Room,
                (int)AccommodationSubTypeSeedId.StandardRoom),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.DeluxeRoomWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationTypeSeedId.Room,
                (int)AccommodationSubTypeSeedId.DeluxeRoom),
            new AmenityAccommodationType((int)AmenityAccommodationTypeSeedId.DeluxeRoomOceanView,
                (int)AmenitySeedId.OceanView, (int)AccommodationTypeSeedId.Room,
                (int)AccommodationSubTypeSeedId.DeluxeRoom));
    }
}
