using AccessibilityPlacesApp.Models;
using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class UserRegistrationForm : Form
{
    private readonly AppService _appService;

    public UserRegistrationForm(AppService appService)
    {
        _appService = appService;
        InitializeComponent();
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnRegister);
        LoadChoices();
    }

    private void LoadChoices()
    {
        cmbDisabilityType.DataSource = CatalogService.DisabilityTypes.ToList();
        cmbGender.DataSource = CatalogService.Genders.ToList();
        cmbDisabilityType.Format += (_, e) => e.Value = ((DisabilityType)e.ListItem!).ToDisplayText();
        cmbGender.Format += (_, e) => e.Value = ((GenderType)e.ListItem!).ToDisplayText();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtAge.Text, out var age) || age <= 0)
        {
            MessageBox.Show("Please enter a valid age.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var user = new DisabilityUser
            {
                FullName = txtFullName.Text.Trim(),
                Age = age,
                Address = txtAddress.Text.Trim(),
                DisabilityType = cmbDisabilityType.SelectedItem is DisabilityType disabilityType
                    ? disabilityType
                    : throw new InvalidOperationException("Please select a disability type."),
                Gender = cmbGender.SelectedItem is GenderType gender
                    ? gender
                    : throw new InvalidOperationException("Please select a gender."),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            ValidateRequiredFields(user.FullName, user.Address, user.Username, user.Password);
            _appService.RegisterUser(user);
            MessageBox.Show("Registration completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void ValidateRequiredFields(params string[] values)
    {
        if (values.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException("Please fill in all required fields.");
        }
    }

  
}
