using BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;
using BackendAwSmartstay.API.Accommodations.Domain.Model.ValueObjects;
using BackendAwSmartstay.API.Shared.Domain.Model.Entities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Accommodations;

public class Accommodation : BaseEntity
{
    public int HostId { get; private set; }
    public string Name { get; private set; }
    public string? Location { get; private set; }
    public decimal BasePrice { get; private set; }
    public string? ImageUrl { get; private set; }
    public string? Description { get; private set; }
    public string Status { get; private set; } = AccommodationStatuses.Available;
    public int AccommodationTypeId { get; private set; }
    public int? AccommodationSubTypeId { get; private set; }

    public AccommodationType? AccommodationType { get; private set; }
    public AccommodationSubType? AccommodationSubType { get; private set; }

    private Accommodation()
    {
        Name = string.Empty;
    }

    public Accommodation(
        int hostId,
        string name,
        string? location,
        decimal basePrice,
        string? imageUrl,
        string? description,
        string status,
        int accommodationTypeId,
        int? accommodationSubTypeId = null)
    {
        HostId = hostId;
        Name = name.Trim();
        Location = location;
        BasePrice = basePrice;
        ImageUrl = imageUrl;
        Description = description;
        SetStatus(status);
        AccommodationTypeId = accommodationTypeId;
        AccommodationSubTypeId = accommodationSubTypeId;
    }

    internal Accommodation(
        int id,
        int hostId,
        string name,
        string? location,
        decimal basePrice,
        string? imageUrl,
        string? description,
        string status,
        int accommodationTypeId,
        int? accommodationSubTypeId = null)
        : this(hostId, name, location, basePrice, imageUrl, description, status, accommodationTypeId,
            accommodationSubTypeId)
    {
        Id = id;
    }

    public void UpdateDetails(
        string name,
        string? location,
        decimal basePrice,
        string? imageUrl,
        string? description,
        string status,
        int accommodationTypeId,
        int? accommodationSubTypeId)
    {
        Name = name.Trim();
        Location = location;
        BasePrice = basePrice;
        ImageUrl = imageUrl;
        Description = description;
        SetStatus(status);
        AccommodationTypeId = accommodationTypeId;
        AccommodationSubTypeId = accommodationSubTypeId;
    }

    public void SetStatus(string status)
    {
        if (!AccommodationStatuses.IsValid(status))
            throw new InvalidOperationException($"Status '{status}' is not valid for accommodations.");
        Status = status;
    }
}
