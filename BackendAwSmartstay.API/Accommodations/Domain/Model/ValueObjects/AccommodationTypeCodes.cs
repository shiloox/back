namespace BackendAwSmartstay.API.Accommodations.Domain.Model.ValueObjects;

public static class AccommodationTypeCodes
{
    public const string Room = "room";
    public const string House = "house";
    public const string Cabin = "cabin";
    public const string Hotel = "hotel";

    public static bool IsKnown(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        var normalized = code.Trim().ToLower();
        return normalized is Room or House or Cabin or Hotel;
    }
}
