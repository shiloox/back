using BackendAwSmartstay.API.Shared.Domain.Model.Entities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.AccommodationTypes;

public class AccommodationType : BaseEntity
{
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public ICollection<AccommodationSubType> SubTypes { get; private set; } = new List<AccommodationSubType>();

    private AccommodationType()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    public AccommodationType(string code, string name, string? description = null)
    {
        Code = code.Trim().ToLower();
        Name = name.Trim();
        Description = description;
    }

    internal AccommodationType(int id, string code, string name, string? description = null)
        : this(code, name, description)
    {
        Id = id;
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = name.Trim();
        Description = description;
    }
}
