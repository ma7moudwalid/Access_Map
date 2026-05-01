using AccessibilityPlacesApp.Models;
using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class OwnerDashboardForm : Form
{
    private readonly AppService _appService;
    private readonly PlaceOwner _owner;

    public OwnerDashboardForm(AppService appService, PlaceOwner owner)
    {
        _appService = appService;
        _owner = owner;
        InitializeComponent();
        ApplyTheme();
        LoadChoices();
        LoadOwnerData();
    }

    private void ApplyTheme()
    {
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnSavePlace);
        Theme.StyleSecondaryButton(btnLogout);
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

    private void LoadOwnerData()
    {
        lblWelcome.Text = $"Welcome, {_owner.OwnerName}";
        txtOwnerName.Text = _owner.OwnerName;
        txtPlaceName.Text = _owner.Place.PlaceName;
        txtAddress.Text = _owner.Place.Address;
        txtDescription.Text = _owner.Place.Description;
        txtUsername.Text = _owner.Username;
        txtPassword.Text = _owner.Password;
        cmbCategory.SelectedItem = _owner.Place.Category;

        for (var i = 0; i < clbFeatures.Items.Count; i++)
        {
            if (clbFeatures.Items[i] is AccessibilityFeature feature)
            {
                clbFeatures.SetItemChecked(i, _owner.Place.Features.Contains(feature));
            }
        }
    }

    private void btnSavePlace_Click(object sender, EventArgs e)
    {
        _owner.OwnerName = txtOwnerName.Text.Trim();
        _owner.Username = txtUsername.Text.Trim();
        _owner.Password = txtPassword.Text;
        _owner.Place.PlaceName = txtPlaceName.Text.Trim();
        _owner.Place.Address = txtAddress.Text.Trim();
        _owner.Place.Description = txtDescription.Text.Trim();
        _owner.Place.Category = cmbCategory.SelectedItem is PlaceCategory category
            ? category
            : _owner.Place.Category;
        _owner.Place.Features = clbFeatures.CheckedItems.Cast<AccessibilityFeature>().ToList();
        _appService.UpdatePlaceOwner(_owner);
        lblWelcome.Text = $"Welcome, {_owner.OwnerName}";
        MessageBox.Show("Place profile updated successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLogout_Click(object sender, EventArgs e) => Close();
}
