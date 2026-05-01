using AccessibilityPlacesApp.Models;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class ReviewDialogForm : Form
{
    public ReviewDialogForm(string placeName, PlaceReview? existingReview = null)
    {
        InitializeComponent();
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnSaveReview);
        lblPlaceName.Text = placeName;
        LoadRatings();

        if (existingReview is not null)
        {
            cmbRating.SelectedItem = existingReview.Rating;
            txtComment.Text = existingReview.Comment;
        }
        else
        {
            cmbRating.SelectedItem = 5;
        }
    }

    public int SelectedRating => cmbRating.SelectedItem is int rating ? rating : 5;

    public string ReviewComment => txtComment.Text.Trim();

    private void LoadRatings()
    {
        cmbRating.Items.Clear();
        for (var rating = 1; rating <= 5; rating++)
        {
            cmbRating.Items.Add(rating);
        }

        cmbRating.Format += (_, args) =>
        {
            if (args.ListItem is int stars)
            {
                args.Value = $"{new string('★', stars)} ({stars})";
            }
        };
    }

    private void btnSaveReview_Click(object sender, EventArgs e)
    {
        if (cmbRating.SelectedItem is not int)
        {
            MessageBox.Show("Please select a rating from 1 to 5 stars.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
