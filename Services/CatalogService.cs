using AccessibilityPlacesApp.Models;

namespace AccessibilityPlacesApp.Services;

public static class CatalogService
{
    public static IReadOnlyList<DisabilityType> DisabilityTypes { get; } =
        Enum.GetValues<DisabilityType>();

    public static IReadOnlyList<GenderType> Genders { get; } =
        Enum.GetValues<GenderType>();

    public static IReadOnlyList<PlaceCategory> PlaceCategories { get; } =
        Enum.GetValues<PlaceCategory>();

    public static IReadOnlyList<AccessibilityFeature> AccessibilityFeatures { get; } =
        Enum.GetValues<AccessibilityFeature>();

    public static string ToDisplayText(this DisabilityType disabilityType) => disabilityType switch
    {
        DisabilityType.Visual => "Visual Impairment",
        DisabilityType.Hearing => "Hearing Impairment",
        DisabilityType.Mobility => "Mobility Impairment",
        DisabilityType.Speech => "Speech Impairment",
        DisabilityType.Cognitive => "Cognitive Disability",
        DisabilityType.Autism => "Autism Spectrum Support",
        DisabilityType.ElderlySupport => "Elderly Support",
        _ => disabilityType.ToString()
    };

    public static string ToDisplayText(this GenderType gender) => gender switch
    {
        GenderType.Male => "Male",
        GenderType.Female => "Female",
        _ => gender.ToString()
    };

    public static string ToDisplayText(this PlaceCategory category) => category switch
    {
        PlaceCategory.Restaurant => "Restaurant",
        PlaceCategory.Cafe => "Cafe",
        PlaceCategory.Bank => "Bank",
        PlaceCategory.Hospital => "Hospital",
        PlaceCategory.Gym => "Gym",
        PlaceCategory.Pharmacy => "Pharmacy",
        PlaceCategory.Supermarket => "Supermarket",
        PlaceCategory.Hotel => "Hotel",
        PlaceCategory.Library => "Library",
        PlaceCategory.Mall => "Mall",
        _ => category.ToString()
    };

    public static string ToDisplayText(this AccessibilityFeature feature) => feature switch
    {
        AccessibilityFeature.WheelchairAvailable => "Wheelchairs Available",
        AccessibilityFeature.WheelchairRamp => "Wheelchair Ramp",
        AccessibilityFeature.Elevator => "Elevator Access",
        AccessibilityFeature.WideEntrances => "Wide Entrances",
        AccessibilityFeature.AccessibleRestroom => "Accessible Restroom",
        AccessibilityFeature.AccessibleParking => "Accessible Parking",
        AccessibilityFeature.TactilePaths => "Tactile Paths",
        AccessibilityFeature.BrailleMenus => "Braille Menus / Signage",
        AccessibilityFeature.AudioGuidance => "Audio Guidance",
        AccessibilityFeature.SignLanguageSupport => "Sign Language Support",
        AccessibilityFeature.HearingLoop => "Hearing Loop",
        AccessibilityFeature.QuietArea => "Quiet Area",
        AccessibilityFeature.CompanionAssistance => "Companion Assistance",
        AccessibilityFeature.HomeService => "Home Service",
        AccessibilityFeature.PriorityQueue => "Priority Queue",
        AccessibilityFeature.LowerCounters => "Lower Counters",
        _ => feature.ToString()
    };
}
