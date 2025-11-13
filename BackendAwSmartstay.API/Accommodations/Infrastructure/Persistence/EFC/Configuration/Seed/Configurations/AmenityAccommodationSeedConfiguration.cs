using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Constants;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;

public static class AmenityAccommodationSeedConfiguration
{
    public static void SeedAmenityAccommodations(this ModelBuilder builder)
    {
        builder.Entity<AmenityAccommodation>().HasData(
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraBoutiqueWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationSeedId.AuroraBoutiqueHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraBoutiquePool,
                (int)AmenitySeedId.HeatedPool, (int)AccommodationSeedId.AuroraBoutiqueHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraBoutiqueBreakfast,
                (int)AmenitySeedId.BreakfastBuffet, (int)AccommodationSeedId.AuroraBoutiqueHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.PacificaResortWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationSeedId.PacificaResortHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.PacificaResortPool,
                (int)AmenitySeedId.HeatedPool, (int)AccommodationSeedId.PacificaResortHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.PacificaResortBreakfast,
                (int)AmenitySeedId.BreakfastBuffet, (int)AccommodationSeedId.PacificaResortHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.PacificaResortOceanView,
                (int)AmenitySeedId.OceanView, (int)AccommodationSeedId.PacificaResortHotel),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.LunaCabinWifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationSeedId.LunaForestCabin),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.LunaCabinFireplace,
                (int)AmenitySeedId.Fireplace, (int)AccommodationSeedId.LunaForestCabin),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraSuite501Wifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationSeedId.AuroraSuite501),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraSuite501Breakfast,
                (int)AmenitySeedId.BreakfastBuffet, (int)AccommodationSeedId.AuroraSuite501),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraSuite501OceanView,
                (int)AmenitySeedId.OceanView, (int)AccommodationSeedId.AuroraSuite501),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraSuite502Wifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationSeedId.AuroraSuite502),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.AuroraSuite502Breakfast,
                (int)AmenitySeedId.BreakfastBuffet, (int)AccommodationSeedId.AuroraSuite502),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.PacificaRoom305Wifi,
                (int)AmenitySeedId.HighSpeedWifi, (int)AccommodationSeedId.PacificaRoom305),
            new AmenityAccommodation((int)AmenityAccommodationSeedId.PacificaRoom305OceanView,
                (int)AmenitySeedId.OceanView, (int)AccommodationSeedId.PacificaRoom305));
    }
}
