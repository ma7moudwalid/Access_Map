using AccessibilityPlacesApp.Models;
using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class PlaceRegistrationForm : Form
{
    private readonly AppService _appService;

    public PlaceRegistrationForm(AppService appService)
    {
        _appService = appService;
        InitializeComponent();
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnRegister);
        LoadChoices();
    }

    private void LoadChoices()
    {
        cmbCategory.DataSource = CatalogService.PlaceCategories.ToList();
        cmbCategory.Format += (_, e) => e.Value = ((PlaceCategory)e.ListItem!).ToDisplayText();

        foreach (var feature in CatalogService.AccessibilityFeatures)
        {
            clbFeatures.Items.Add(feature);
        }

        clbFeatures.Format += (_, e) => e.Value = ((AccessibilityFeature)e.ListItem!).ToDisplayText();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        try
        {
            var owner = new PlaceOwner
            {
                OwnerName = txtOwnerName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                Place = new PlaceProfile
                {
                    PlaceName = txtPlaceName.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    Category = cmbCategory.SelectedItem is PlaceCategory category
                        ? category
                        : throw new InvalidOperationException("Please select a category."),
                    Description = txtDescription.Text.Trim(),
                    Features = clbFeatures.CheckedItems.Cast<AccessibilityFeature>().ToList()
                }
            };

            ValidateRequiredFields(owner.OwnerName, owner.Username, owner.Password, owner.Place.PlaceName, owner.Place.Address, owner.Place.Description);
            _appService.RegisterPlaceOwner(owner);
            MessageBox.Show("Place registration completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
