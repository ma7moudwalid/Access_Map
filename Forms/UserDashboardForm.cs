using AccessibilityPlacesApp.Models;
using AccessibilityPlacesApp.Services;
using AccessibilityPlacesApp.Styling;

namespace AccessibilityPlacesApp.Forms;

public partial class UserDashboardForm : Form
{
    private readonly AppService _appService;
    private readonly DisabilityUser _currentUser;
    private List<PlaceOwner> _currentResults = [];

    public UserDashboardForm(AppService appService, DisabilityUser currentUser)
    {
        _appService = appService;
        _currentUser = currentUser;
        InitializeComponent();
        ApplyTheme();
        LoadChoices();
        LoadProfile();
        RefreshFavorites();
        RenderResults(_appService.SearchPlaces(string.Empty, string.Empty, null, null, null));
    }

    private void ApplyTheme()
    {
        BackColor = Theme.Background;
        Theme.StylePrimaryButton(btnSearch);
        Theme.StyleSecondaryButton(btnApplyMatch);
        Theme.StyleSecondaryButton(btnSaveProfile);
        Theme.StyleSecondaryButton(btnLogout);
        Theme.StyleSecondaryButton(btnRemoveFavorite);
    }

    private void LoadChoices()
    {
        cmbProfileDisability.DataSource = CatalogService.DisabilityTypes.ToList();
        cmbProfileGender.DataSource = CatalogService.Genders.ToList();
        cmbSearchCategory.Items.Add("All Categories");
        cmbFeatureFilter.Items.Add("Any Feature");

        foreach (var category in CatalogService.PlaceCategories)
        {
            cmbSearchCategory.Items.Add(category);
        }

        foreach (var feature in CatalogService.AccessibilityFeatures)
        {
            cmbFeatureFilter.Items.Add(feature);
        }

        cmbSearchCategory.SelectedIndex = 0;
        cmbFeatureFilter.SelectedIndex = 0;
        cmbProfileDisability.Format += (_, e) => e.Value = ((DisabilityType)e.ListItem!).ToDisplayText();
        cmbProfileGender.Format += (_, e) => e.Value = ((GenderType)e.ListItem!).ToDisplayText();
        cmbSearchCategory.Format += (_, e) =>
            e.Value = e.ListItem is PlaceCategory category ? category.ToDisplayText() : "All Categories";
        cmbFeatureFilter.Format += (_, e) =>
            e.Value = e.ListItem is AccessibilityFeature feature ? feature.ToDisplayText() : "Any Feature";
    }

    private void LoadProfile()
    {
        lblWelcome.Text = $"Welcome, {_currentUser.FullName}";
        txtProfileName.Text = _currentUser.FullName;
        txtProfileAge.Text = _currentUser.Age.ToString();
        txtProfileAddress.Text = _currentUser.Address;
        txtProfileUsername.Text = _currentUser.Username;
        txtProfilePassword.Text = _currentUser.Password;
        cmbProfileDisability.SelectedItem = _currentUser.DisabilityType;
        cmbProfileGender.SelectedItem = _currentUser.Gender;
    }

    private void btnSearch_Click(object sender, EventArgs e) => RunSearch(false);

    private void btnApplyMatch_Click(object sender, EventArgs e) => RunSearch(true);

    private void RunSearch(bool matchDisability)
    {
        PlaceCategory? category = cmbSearchCategory.SelectedItem is PlaceCategory selectedCategory ? selectedCategory : null;
        AccessibilityFeature? feature = cmbFeatureFilter.SelectedItem is AccessibilityFeature selectedFeature ? selectedFeature : null;
        var places = _appService.SearchPlaces(
            txtSearchName.Text.Trim(),
            txtSearchAddress.Text.Trim(),
            category,
            feature,
            matchDisability ? _currentUser.DisabilityType : null);

        RenderResults(places);
    }

    private void RenderResults(IEnumerable<PlaceOwner> places)
    {
        _currentResults = places.ToList();
        flowPlaces.Controls.Clear();
        var recommendedFeatures = AccessibilityRules.GetRecommendedFeatures(_currentUser.DisabilityType);

        foreach (var owner in _currentResults)
        {
            var averageRating = _appService.GetAverageRating(owner.Id);
            var reviewCount = _appService.GetReviewsForPlace(owner.Id).Count;
            var latestReview = _appService.GetReviewsForPlace(owner.Id).FirstOrDefault();
            var isFavorite = _appService.IsFavorite(_currentUser.Id, owner.Id);

            var card = Theme.BuildCard();
            var title = new Label
            {
                Text = owner.Place.PlaceName,
                Font = Theme.CardTitleFont,
                ForeColor = Theme.PrimaryDark,
                AutoSize = false,
                Width = 270,
                Height = 28
            };

            var info = new Label
            {
                Text = $"{owner.Place.Category.ToDisplayText()} | {owner.Place.Address}",
                ForeColor = Theme.MutedText,
                Location = new Point(18, 46),
                Width = 270,
                Height = 35
            };

            var ratingLabel = new Label
            {
                Text = averageRating > 0
                    ? $"Rating: {BuildStars((int)Math.Round(averageRating))}  {averageRating:F1}/5 ({reviewCount})"
                    : "Rating: No reviews yet",
                Location = new Point(18, 82),
                Width = 270,
                Height = 24,
                ForeColor = Theme.Accent,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            var description = new Label
            {
                Text = owner.Place.Description,
                Location = new Point(18, 110),
                Width = 270,
                Height = 40
            };

            var features = string.Join(", ", owner.Place.Features.Select(x => x.ToDisplayText()));
            var featureLabel = new Label
            {
                Text = $"Features: {features}",
                Location = new Point(18, 152),
                Width = 270,
                Height = 54
            };

            var match = owner.Place.Features.Any(recommendedFeatures.Contains)
                ? "Good match for your disability needs"
                : "General accessibility information";

            var badge = new Label
            {
                Text = match,
                Location = new Point(18, 208),
                Width = 270,
                Height = 22,
                ForeColor = Color.FromArgb(208, 132, 0)
            };

            var latestReviewLabel = new Label
            {
                Text = latestReview is null
                    ? "Latest review: Be the first to review this place."
                    : $"Latest review: {BuildStars((int)latestReview.Rating)} {latestReview.Comment}",
                Location = new Point(18, 232),
                Width = 270,
                Height = 34,
                ForeColor = Theme.MutedText
            };

            var btnFavorite = new Button
            {
                Text = isFavorite ? "Remove Favorite" : "Add Favorite",
                Location = new Point(18, 275),
                Size = new Size(122, 28)
            };
            Theme.StyleSecondaryButton(btnFavorite);
            btnFavorite.Click += (_, _) => ToggleFavorite(owner.Id);

            var btnReview = new Button
            {
                Text = "Rate & Comment",
                Location = new Point(166, 275),
                Size = new Size(122, 28)
            };
            Theme.StylePrimaryButton(btnReview);
            btnReview.Click += (_, _) => OpenReviewDialog(owner);

            card.Controls.Add(title);
            card.Controls.Add(info);
            card.Controls.Add(ratingLabel);
            card.Controls.Add(description);
            card.Controls.Add(featureLabel);
            card.Controls.Add(badge);
            card.Controls.Add(latestReviewLabel);
            card.Controls.Add(btnFavorite);
            card.Controls.Add(btnReview);
            flowPlaces.Controls.Add(card);
        }

        if (flowPlaces.Controls.Count == 0)
        {
            flowPlaces.Controls.Add(new Label
            {
                Text = "No places matched your search.",
                AutoSize = true,
                ForeColor = Theme.MutedText,
                Padding = new Padding(20)
            });
        }
    }

    private void ToggleFavorite(Guid placeOwnerId)
    {
        _appService.ToggleFavorite(_currentUser.Id, placeOwnerId);
        RefreshFavorites();
        RenderResults(_currentResults);
    }

    private void OpenReviewDialog(PlaceOwner owner)
    {
        using var reviewDialog = new ReviewDialogForm(
            owner.Place.PlaceName,
            _appService.GetReviewByUser(_currentUser.Id, owner.Id));

        if (reviewDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _appService.SaveReview(_currentUser.Id, owner.Id, reviewDialog.SelectedRating, reviewDialog.ReviewComment);
        RenderResults(_currentResults);
        RefreshFavorites();
        MessageBox.Show("Your review was saved successfully.", "Review Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void RefreshFavorites()
    {
        lstFavorites.DisplayMember = nameof(PlaceOwner.OwnerName);
        lstFavorites.Items.Clear();

        foreach (var favorite in _appService.GetFavoritePlaces(_currentUser.Id))
        {
            lstFavorites.Items.Add(favorite);
        }

        lblFavoriteCount.Text = $"{lstFavorites.Items.Count} favorite places";
    }

    private static string BuildStars(int rating)
    {
        rating = Math.Clamp(rating, 1, 5);
        return new string('★', rating) + new string('☆', 5 - rating);
    }

    private void btnRemoveFavorite_Click(object sender, EventArgs e)
    {
        if (lstFavorites.SelectedItem is not PlaceOwner favorite)
        {
            MessageBox.Show("Please select a place from your favorites list.", "Favorites", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _appService.RemoveFavorite(_currentUser.Id, favorite.Id);
        _currentUser.FavoritePlaceOwnerIds.Remove(favorite.Id);
        RefreshFavorites();
        RenderResults(_currentResults);
    }

    private void lstFavorites_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is PlaceOwner owner)
        {
            e.Value = $"{owner.Place.PlaceName} - {owner.Place.Category.ToDisplayText()}";
        }
    }

    private void btnSaveProfile_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtProfileAge.Text, out var age) || age <= 0)
        {
            MessageBox.Show("Please enter a valid age.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentUser.FullName = txtProfileName.Text.Trim();
        _currentUser.Age = age;
        _currentUser.Address = txtProfileAddress.Text.Trim();
        _currentUser.Username = txtProfileUsername.Text.Trim();
        _currentUser.Password = txtProfilePassword.Text;
        _currentUser.DisabilityType = cmbProfileDisability.SelectedItem is DisabilityType disabilityType
            ? disabilityType
            : _currentUser.DisabilityType;
        _currentUser.Gender = cmbProfileGender.SelectedItem is GenderType gender
            ? gender
            : _currentUser.Gender;

        _appService.UpdateUser(_currentUser);
        lblWelcome.Text = $"Welcome, {_currentUser.FullName}";
        MessageBox.Show("Profile updated successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLogout_Click(object sender, EventArgs e) => Close();
}
