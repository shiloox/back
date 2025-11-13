using System.ComponentModel.DataAnnotations;

namespace BackendAwSmartstay.API.Accommodations.Interfaces.REST.Accommodations.Resources;

public class CreateAccommodationResource
{
    [Required]
    public int HostId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Location { get; set; }

    [Range(0, double.MaxValue)]
    public decimal BasePrice { get; set; }

    [MaxLength(255)]
    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "available";

    [Required]
    public int AccommodationTypeId { get; set; }

    public int? AccommodationSubTypeId { get; set; }
}
