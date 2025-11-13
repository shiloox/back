using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Shared.Domain.Model.Entities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;

public class AmenityAccommodationType : BaseEntity
{
    public int AmenityId { get; private set; }
    public int AccommodationTypeId { get; private set; }
    public int AccommodationSubTypeId { get; private set; }

    public Amenity? Amenity { get; private set; }
    public AccommodationType? AccommodationType { get; private set; }
    public AccommodationSubType? AccommodationSubType { get; private set; }

    private AmenityAccommodationType()
    {
    }

    public AmenityAccommodationType(int amenityId, int accommodationTypeId, int accommodationSubTypeId)
    {
        AmenityId = amenityId;
        AccommodationTypeId = accommodationTypeId;
        AccommodationSubTypeId = accommodationSubTypeId;
    }

    internal AmenityAccommodationType(int id, int amenityId, int accommodationTypeId, int accommodationSubTypeId)
        : this(amenityId, accommodationTypeId, accommodationSubTypeId)
    {
        Id = id;
    }
}
