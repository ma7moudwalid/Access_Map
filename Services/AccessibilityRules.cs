using AccessibilityPlacesApp.Models;

namespace AccessibilityPlacesApp.Services;

public static class AccessibilityRules
{
    public static IReadOnlyList<AccessibilityFeature> GetRecommendedFeatures(DisabilityType disabilityType) => disabilityType switch
    {
        DisabilityType.Visual => [AccessibilityFeature.TactilePaths, AccessibilityFeature.BrailleMenus, AccessibilityFeature.AudioGuidance, AccessibilityFeature.CompanionAssistance],
        DisabilityType.Hearing => [AccessibilityFeature.SignLanguageSupport, AccessibilityFeature.HearingLoop, AccessibilityFeature.PriorityQueue],
        DisabilityType.Mobility => [AccessibilityFeature.WheelchairAvailable, AccessibilityFeature.WheelchairRamp, AccessibilityFeature.Elevator, AccessibilityFeature.AccessibleRestroom, AccessibilityFeature.AccessibleParking, AccessibilityFeature.WideEntrances],
        DisabilityType.Speech => [AccessibilityFeature.PriorityQueue, AccessibilityFeature.CompanionAssistance, AccessibilityFeature.LowerCounters],
        DisabilityType.Cognitive => [AccessibilityFeature.QuietArea, AccessibilityFeature.PriorityQueue, AccessibilityFeature.CompanionAssistance],
        DisabilityType.Autism => [AccessibilityFeature.QuietArea, AccessibilityFeature.PriorityQueue, AccessibilityFeature.CompanionAssistance],
        DisabilityType.ElderlySupport => [AccessibilityFeature.Elevator, AccessibilityFeature.LowerCounters, AccessibilityFeature.PriorityQueue, AccessibilityFeature.HomeService],
        _ => []
    };
}
