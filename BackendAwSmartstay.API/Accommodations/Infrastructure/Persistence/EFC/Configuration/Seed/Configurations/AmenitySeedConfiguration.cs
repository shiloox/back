using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Constants;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;

public static class AmenitySeedConfiguration
{
    public static void SeedAmenities(this ModelBuilder builder)
    {
        builder.Entity<Amenity>().HasData(
            new Amenity((int)AmenitySeedId.HighSpeedWifi, "High-speed Wi-Fi", "Unlimited fiber connection", true),
            new Amenity((int)AmenitySeedId.HeatedPool, "Heated Pool", "Outdoor heated pool", true),
            new Amenity((int)AmenitySeedId.BreakfastBuffet, "Breakfast Buffet", "Daily breakfast included", true),
            new Amenity((int)AmenitySeedId.Fireplace, "Fireplace", "Indoor natural fireplace", true),
            new Amenity((int)AmenitySeedId.OceanView, "Ocean View", "Premium ocean view", true));
    }
}
