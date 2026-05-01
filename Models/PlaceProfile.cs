namespace AccessibilityPlacesApp.Models;

public sealed class PlaceProfile
{
    public string PlaceName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public PlaceCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<AccessibilityFeature> Features { get; set; } = [];
}
