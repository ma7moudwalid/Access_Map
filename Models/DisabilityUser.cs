namespace AccessibilityPlacesApp.Models;

public sealed class DisabilityUser : UserAccount
{
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Address { get; set; } = string.Empty;
    public DisabilityType DisabilityType { get; set; }
    public GenderType Gender { get; set; }
    public List<Guid> FavoritePlaceOwnerIds { get; set; } = [];
    public override AccountType AccountType => AccountType.DisabilityUser;
}
