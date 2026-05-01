namespace AccessibilityPlacesApp.Models;

public abstract class UserAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public abstract AccountType AccountType { get; }
}
