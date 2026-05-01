namespace AccessibilityPlacesApp.Models;

public enum AccountType
{
    DisabilityUser,
    PlaceOwner
}

public enum GenderType
{
    Male,
    Female
}

public enum DisabilityType
{
    Visual,
    Hearing,
    Mobility,
    Speech,
    Cognitive,
    Autism,
    ElderlySupport
}

public enum PlaceCategory
{
    Restaurant,
    Cafe,
    Bank,
    Hospital,
    Gym,
    Pharmacy,
    Supermarket,
    Hotel,
    Library,
    Mall,
    Club,        
    University, 
    Cinema
}

public enum AccessibilityFeature
{
    WheelchairAvailable,
    WheelchairRamp,
    Elevator,
    WideEntrances,
    AccessibleRestroom,
    AccessibleParking,
    TactilePaths,
    BrailleMenus,
    AudioGuidance,
    SignLanguageSupport,
    HearingLoop,
    QuietArea,
    CompanionAssistance,
    HomeService,
    PriorityQueue,
    LowerCounters
}
