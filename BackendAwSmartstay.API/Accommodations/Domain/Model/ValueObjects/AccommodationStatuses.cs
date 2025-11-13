namespace BackendAwSmartstay.API.Accommodations.Domain.Model.ValueObjects;

public static class AccommodationStatuses
{
    public const string Available = "available";
    public const string Occupied = "occupied";
    public const string Maintenance = "maintenance";

    private static readonly HashSet<string> AllowedStatuses =
    [
        Available,
        Occupied,
        Maintenance
    ];

    public static bool IsValid(string status) => !string.IsNullOrWhiteSpace(status) &&
                                                AllowedStatuses.Contains(status.Trim().ToLower());
}
