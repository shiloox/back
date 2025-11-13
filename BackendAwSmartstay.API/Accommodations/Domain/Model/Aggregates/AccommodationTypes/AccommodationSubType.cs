using BackendAwSmartstay.API.Shared.Domain.Model.Entities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;

public class AccommodationSubType : BaseEntity
{
    public int AccommodationTypeId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }

    public AccommodationType? AccommodationType { get; private set; }

    private AccommodationSubType()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    public AccommodationSubType(int accommodationTypeId, string code, string name, string? description = null)
    {
        AccommodationTypeId = accommodationTypeId;
        Code = code.Trim().ToLower();
        Name = name.Trim();
        Description = description;
    }

    internal AccommodationSubType(int id, int accommodationTypeId, string code, string name, string? description = null)
        : this(accommodationTypeId, code, name, description)
    {
        Id = id;
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = name.Trim();
        Description = description;
    }
}
