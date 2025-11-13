using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;
using BackendAwSmartstay.API.Shared.Domain.Model.Entities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;

public class AmenityAccommodation : BaseEntity
{
    public int AmenityId { get; private set; }
    public int AccommodationId { get; private set; }

    public Amenity? Amenity { get; private set; }
    public Accommodation? Accommodation { get; private set; }

    private AmenityAccommodation()
    {
    }

    public AmenityAccommodation(int amenityId, int accommodationId)
    {
        AmenityId = amenityId;
        AccommodationId = accommodationId;
    }

    internal AmenityAccommodation(int id, int amenityId, int accommodationId)
        : this(amenityId, accommodationId)
    {
        Id = id;
    }
}
