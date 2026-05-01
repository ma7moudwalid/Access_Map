using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class WelcomeForm : Form
{
    private readonly AppService _appService;

    public WelcomeForm(AppService appService)
    {
        _appService = appService;
        InitializeComponent();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnLogin);
        Theme.StyleSecondaryButton(btnRegister);
        Theme.AddRoundedRegion(heroPanel);
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        using var choiceForm = new RegistrationChoiceForm(_appService);
        choiceForm.ShowDialog(this);
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        using var loginForm = new LoginForm(_appService);
        if (loginForm.ShowDialog(this) != DialogResult.OK || loginForm.AuthenticatedAccount is null)
        {
            return;
        }

        Hide();

        Form dashboard = loginForm.AuthenticatedAccount switch
        {
            Models.DisabilityUser user => new UserDashboardForm(_appService, user),
            Models.PlaceOwner owner => new OwnerDashboardForm(_appService, owner),
            _ => throw new InvalidOperationException("Unsupported account type.")
        };

        dashboard.FormClosed += (_, _) => Show();
        dashboard.Show();
    }

   
}
