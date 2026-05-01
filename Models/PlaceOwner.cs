namespace AccessibilityPlacesApp.Models;

public sealed class PlaceOwner : UserAccount
{
    public string OwnerName { get; set; } = string.Empty;
    public PlaceProfile Place { get; set; } = new();
    public override AccountType AccountType => AccountType.PlaceOwner;
}
