namespace AccessibilityPlacesApp.Models;

public sealed class AppData
{
    public List<DisabilityUser> DisabilityUsers { get; set; } = [];
    public List<PlaceOwner> PlaceOwners { get; set; } = [];
    public List<PlaceReview> Reviews { get; set; } = [];
}
