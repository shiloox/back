using BackendAwSmartstay.API.Shared.Domain.Model.Entities;

namespace BackendAwSmartstay.API.Accommodations.Domain.Model.Aggregates.Amenities;

public class Amenity : BaseEntity
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public bool Active { get; private set; }

    private Amenity()
    {
        Name = string.Empty;
    }

    public Amenity(string name, string? description, bool active)
    {
        Name = name.Trim();
        Description = description;
        Active = active;
    }

    internal Amenity(int id, string name, string? description, bool active)
        : this(name, description, active)
    {
        Id = id;
    }

    public void UpdateDetails(string name, string? description, bool active)
    {
        Name = name.Trim();
        Description = description;
        Active = active;
    }
}
