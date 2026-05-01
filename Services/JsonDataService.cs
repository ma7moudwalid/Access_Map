using System.Text.Json;
using System.Text.Json.Serialization;
using AccessibilityPlacesApp.Models;

namespace AccessibilityPlacesApp.Services;

public sealed class JsonDataService
{
    private readonly string _dataFilePath;
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonDataService()
    {
        var projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
        var dataDirectory = Path.Combine(projectRoot, "Data");
        Directory.CreateDirectory(dataDirectory);
        _dataFilePath = Path.Combine(dataDirectory, "app-data.json");
    }

    public AppData Load()
    {
        if (!File.Exists(_dataFilePath))
        {
            var seedData = CreateSeedData();
            Save(seedData);
            return seedData;
        }

        var json = File.ReadAllText(_dataFilePath);
        var data = JsonSerializer.Deserialize<AppData>(json, _serializerOptions);
        return data ?? new AppData();
    }

    public void Save(AppData data)
    {
        var json = JsonSerializer.Serialize(data, _serializerOptions);
        File.WriteAllText(_dataFilePath, json);
    }

    private static AppData CreateSeedData()
    {
        return new AppData
        {
            DisabilityUsers =
            [
                new DisabilityUser
                {
                    FullName = "test",
                    Age = 27,
                    Address = "Nasr City, Cairo",
                    DisabilityType = DisabilityType.Mobility,
                    Gender = GenderType.Female,
                    Username = "user",
                    Password = "1234",
                    FavoritePlaceOwnerIds = []
                }
            ],
            PlaceOwners =
            [
                new PlaceOwner
                {
                    OwnerName = "Karim Hassan",
                    Username = "place",
                    Password = "1234",
                    Place = new PlaceProfile
                    {
                        PlaceName = "Sunrise Bistro",
                        Address = "Heliopolis, Cairo",
                        Category = PlaceCategory.Restaurant,
                        Description = "Modern restaurant with multiple accessibility services.",
                        Features =
                        [
                            AccessibilityFeature.WheelchairRamp,
                            AccessibilityFeature.WheelchairAvailable,
                            AccessibilityFeature.AccessibleRestroom,
                            AccessibilityFeature.AccessibleParking,
                            AccessibilityFeature.PriorityQueue,
                            AccessibilityFeature.LowerCounters
                        ]
                    }
                },
                new PlaceOwner
                {
                    OwnerName = "Salma Fathy",
                    Username = "bright_cafe",
                    Password = "1234",
                    Place = new PlaceProfile
                    {
                        PlaceName = "Bright Cafe",
                        Address = "Zamalek, Cairo",
                        Category = PlaceCategory.Cafe,
                        Description = "Inclusive cafe with guidance services and quiet spaces.",
                        Features =
                        [
                            AccessibilityFeature.AudioGuidance,
                            AccessibilityFeature.TactilePaths,
                            AccessibilityFeature.BrailleMenus,
                            AccessibilityFeature.QuietArea,
                            AccessibilityFeature.CompanionAssistance
                        ]
                    }
                }
            ],
            Reviews = []
        };
    }
}
