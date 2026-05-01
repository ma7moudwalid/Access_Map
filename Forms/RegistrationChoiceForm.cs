using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class RegistrationChoiceForm : Form
{
    private readonly AppService _appService;

    public RegistrationChoiceForm(AppService appService)
    {
        _appService = appService;
        InitializeComponent();
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnUserRegister);
        Theme.StyleSecondaryButton(btnPlaceRegister);
    }

    private void btnUserRegister_Click(object sender, EventArgs e)
    {
        using var form = new UserRegistrationForm(_appService);
        form.ShowDialog(this);
    }

    private void btnPlaceRegister_Click(object sender, EventArgs e)
    {
        using var form = new PlaceRegistrationForm(_appService);
        form.ShowDialog(this);
    }
}
