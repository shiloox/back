using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Accommodations.Domain.Model.ValueObjects;
using BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Constants;
using Microsoft.EntityFrameworkCore;

namespace BackendAwSmartstay.API.Accommodations.Infrastructure.Persistence.EFC.Configuration.Seed.Configurations;

public static class AccommodationSeedConfiguration
{
    public static void SeedAccommodations(this ModelBuilder builder)
    {
        builder.Entity<Accommodation>().HasData(
            new Accommodation((int)AccommodationSeedId.AuroraBoutiqueHotel,
                hostId: 100,
                name: "Aurora Boutique Hotel",
                location: "Lima Downtown",
                basePrice: 250.00m,
                imageUrl: "https://smartstay.local/img/aurora.jpg",
                description: "Boutique city hotel with curated design.",
                status: AccommodationStatuses.Available,
                accommodationTypeId: (int)AccommodationTypeSeedId.Hotel,
                accommodationSubTypeId: (int)AccommodationSubTypeSeedId.BoutiqueHotel),
            new Accommodation((int)AccommodationSeedId.PacificaResortHotel,
                hostId: 101,
                name: "Pacifica Resort Hotel",
                location: "Máncora Beach",
                basePrice: 320.00m,
                imageUrl: "https://smartstay.local/img/pacifica.jpg",
                description: "Resort with private beach access.",
                status: AccommodationStatuses.Available,
                accommodationTypeId: (int)AccommodationTypeSeedId.Hotel,
                accommodationSubTypeId: (int)AccommodationSubTypeSeedId.ResortHotel),
            new Accommodation((int)AccommodationSeedId.LunaForestCabin,
                hostId: 102,
                name: "Luna Forest Cabin",
                location: "Oxapampa Forest",
                basePrice: 180.00m,
                imageUrl: "https://smartstay.local/img/luna-cabin.jpg",
                description: "Secluded wooden cabin with panoramic views.",
                status: AccommodationStatuses.Available,
                accommodationTypeId: (int)AccommodationTypeSeedId.Cabin,
                accommodationSubTypeId: (int)AccommodationSubTypeSeedId.ForestCabin),
            new Accommodation((int)AccommodationSeedId.AuroraSuite501,
                hostId: 100,
                name: "Aurora Suite 501",
                location: "Aurora Boutique Hotel - Floor 5",
                basePrice: 190.00m,
                imageUrl: "https://smartstay.local/img/aurora-suite501.jpg",
                description: "Deluxe suite with king bed and workspace.",
                status: AccommodationStatuses.Available,
                accommodationTypeId: (int)AccommodationTypeSeedId.Room,
                accommodationSubTypeId: (int)AccommodationSubTypeSeedId.DeluxeRoom),
            new Accommodation((int)AccommodationSeedId.AuroraSuite502,
                hostId: 100,
                name: "Aurora Suite 502",
                location: "Aurora Boutique Hotel - Floor 5",
                basePrice: 185.00m,
                imageUrl: "https://smartstay.local/img/aurora-suite502.jpg",
                description: "Deluxe suite with lounge area.",
                status: AccommodationStatuses.Available,
                accommodationTypeId: (int)AccommodationTypeSeedId.Room,
                accommodationSubTypeId: (int)AccommodationSubTypeSeedId.DeluxeRoom),
            new Accommodation((int)AccommodationSeedId.PacificaRoom305,
                hostId: 101,
                name: "Pacifica Room 305",
                location: "Pacifica Resort Hotel - Tower B",
                basePrice: 160.00m,
                imageUrl: "https://smartstay.local/img/pacifica-room305.jpg",
                description: "Standard queen room with ocean view.",
                status: AccommodationStatuses.Available,
                accommodationTypeId: (int)AccommodationTypeSeedId.Room,
                accommodationSubTypeId: (int)AccommodationSubTypeSeedId.StandardRoom));
    }
}
