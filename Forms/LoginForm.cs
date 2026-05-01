using AccessibilityPlacesApp.Models;
using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class LoginForm : Form
{
    private readonly AppService _appService;

    public LoginForm(AppService appService)
    {
        _appService = appService;
        InitializeComponent();
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnLogin);
    }

    public UserAccount? AuthenticatedAccount { get; private set; }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        var account = _appService.Login(txtUsername.Text.Trim(), txtPassword.Text);

        if (account is null)
        {
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        AuthenticatedAccount = account;
        MessageBox.Show("Logged in successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
