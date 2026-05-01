namespace AccessibilityPlacesApp.Forms;

partial class UserDashboardForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblWelcome;
    private GroupBox groupProfile;
    private GroupBox groupSearch;
    private GroupBox groupFavorites;
    private FlowLayoutPanel flowPlaces;
    private TextBox txtProfileName;
    private TextBox txtProfileAge;
    private TextBox txtProfileAddress;
    private ComboBox cmbProfileDisability;
    private ComboBox cmbProfileGender;
    private TextBox txtProfileUsername;
    private TextBox txtProfilePassword;
    private Button btnSaveProfile;
    private TextBox txtSearchName;
    private TextBox txtSearchAddress;
    private ComboBox cmbSearchCategory;
    private ComboBox cmbFeatureFilter;
    private Button btnSearch;
    private Button btnApplyMatch;
    private Button btnLogout;
    private ListBox lstFavorites;
    private Button btnRemoveFavorite;
    private Label lblFavoriteCount;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblWelcome = new Label();
        groupProfile = new GroupBox();
        btnSaveProfile = new Button();
        txtProfilePassword = new TextBox();
        txtProfileUsername = new TextBox();
        cmbProfileGender = new ComboBox();
        cmbProfileDisability = new ComboBox();
        txtProfileAddress = new TextBox();
        txtProfileAge = new TextBox();
        txtProfileName = new TextBox();
        groupSearch = new GroupBox();
        btnApplyMatch = new Button();
        btnSearch = new Button();
        cmbFeatureFilter = new ComboBox();
        cmbSearchCategory = new ComboBox();
        txtSearchAddress = new TextBox();
        txtSearchName = new TextBox();
        flowPlaces = new FlowLayoutPanel();
        btnLogout = new Button();
        groupFavorites = new GroupBox();
        lblFavoriteCount = new Label();
        btnRemoveFavorite = new Button();
        lstFavorites = new ListBox();
        groupProfile.SuspendLayout();
        groupSearch.SuspendLayout();
        groupFavorites.SuspendLayout();
        SuspendLayout();
        // 
        // lblWelcome
        // 
        lblWelcome.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.FromArgb(15, 76, 117);
        lblWelcome.Location = new Point(29, 24);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(843, 55);
        lblWelcome.TabIndex = 0;
        lblWelcome.Text = "Welcome";
        // 
        // groupProfile
        // 
        groupProfile.Controls.Add(btnSaveProfile);
        groupProfile.Controls.Add(txtProfilePassword);
        groupProfile.Controls.Add(txtProfileUsername);
        groupProfile.Controls.Add(cmbProfileGender);
        groupProfile.Controls.Add(cmbProfileDisability);
        groupProfile.Controls.Add(txtProfileAddress);
        groupProfile.Controls.Add(txtProfileAge);
        groupProfile.Controls.Add(txtProfileName);
        groupProfile.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        groupProfile.Location = new Point(29, 96);
        groupProfile.Margin = new Padding(3, 4, 3, 4);
        groupProfile.Name = "groupProfile";
        groupProfile.Padding = new Padding(3, 4, 3, 4);
        groupProfile.Size = new Size(1069, 176);
        groupProfile.TabIndex = 1;
        groupProfile.TabStop = false;
        groupProfile.Text = "My Profile";
        // 
        // btnSaveProfile
        // 
        btnSaveProfile.Location = new Point(870, 112);
        btnSaveProfile.Margin = new Padding(3, 4, 3, 4);
        btnSaveProfile.Name = "btnSaveProfile";
        btnSaveProfile.Size = new Size(176, 43);
        btnSaveProfile.TabIndex = 7;
        btnSaveProfile.Text = "Save Profile";
        btnSaveProfile.UseVisualStyleBackColor = true;
        btnSaveProfile.Click += btnSaveProfile_Click;
        // 
        // txtProfilePassword
        // 
        txtProfilePassword.Location = new Point(665, 116);
        txtProfilePassword.Margin = new Padding(3, 4, 3, 4);
        txtProfilePassword.Name = "txtProfilePassword";
        txtProfilePassword.PasswordChar = '*';
        txtProfilePassword.PlaceholderText = "Password";
        txtProfilePassword.Size = new Size(186, 30);
        txtProfilePassword.TabIndex = 6;
        // 
        // txtProfileUsername
        // 
        txtProfileUsername.Location = new Point(477, 116);
        txtProfileUsername.Margin = new Padding(3, 4, 3, 4);
        txtProfileUsername.Name = "txtProfileUsername";
        txtProfileUsername.PlaceholderText = "Username";
        txtProfileUsername.Size = new Size(171, 30);
        txtProfileUsername.TabIndex = 5;
        // 
        // cmbProfileGender
        // 
        cmbProfileGender.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProfileGender.FormattingEnabled = true;
        cmbProfileGender.Location = new Point(290, 116);
        cmbProfileGender.Margin = new Padding(3, 4, 3, 4);
        cmbProfileGender.Name = "cmbProfileGender";
        cmbProfileGender.Size = new Size(165, 31);
        cmbProfileGender.TabIndex = 4;
        // 
        // cmbProfileDisability
        // 
        cmbProfileDisability.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProfileDisability.FormattingEnabled = true;
        cmbProfileDisability.Location = new Point(18, 116);
        cmbProfileDisability.Margin = new Padding(3, 4, 3, 4);
        cmbProfileDisability.Name = "cmbProfileDisability";
        cmbProfileDisability.Size = new Size(253, 31);
        cmbProfileDisability.TabIndex = 3;
        // 
        // txtProfileAddress
        // 
        txtProfileAddress.Location = new Point(477, 49);
        txtProfileAddress.Margin = new Padding(3, 4, 3, 4);
        txtProfileAddress.Name = "txtProfileAddress";
        txtProfileAddress.PlaceholderText = "Address";
        txtProfileAddress.Size = new Size(569, 30);
        txtProfileAddress.TabIndex = 2;
        // 
        // txtProfileAge
        // 
        txtProfileAge.Location = new Point(290, 49);
        txtProfileAge.Margin = new Padding(3, 4, 3, 4);
        txtProfileAge.Name = "txtProfileAge";
        txtProfileAge.PlaceholderText = "Age";
        txtProfileAge.Size = new Size(165, 30);
        txtProfileAge.TabIndex = 1;
        // 
        // txtProfileName
        // 
        txtProfileName.Location = new Point(18, 49);
        txtProfileName.Margin = new Padding(3, 4, 3, 4);
        txtProfileName.Name = "txtProfileName";
        txtProfileName.PlaceholderText = "Full name";
        txtProfileName.Size = new Size(253, 30);
        txtProfileName.TabIndex = 0;
        // 
        // groupSearch
        // 
        groupSearch.Controls.Add(btnApplyMatch);
        groupSearch.Controls.Add(btnSearch);
        groupSearch.Controls.Add(cmbFeatureFilter);
        groupSearch.Controls.Add(cmbSearchCategory);
        groupSearch.Controls.Add(txtSearchAddress);
        groupSearch.Controls.Add(txtSearchName);
        groupSearch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        groupSearch.Location = new Point(29, 293);
        groupSearch.Margin = new Padding(3, 4, 3, 4);
        groupSearch.Name = "groupSearch";
        groupSearch.Padding = new Padding(3, 4, 3, 4);
        groupSearch.Size = new Size(1069, 131);
        groupSearch.TabIndex = 2;
        groupSearch.TabStop = false;
        groupSearch.Text = "Search, Rate, and Save Favorites";
        // 
        // btnApplyMatch
        // 
        btnApplyMatch.Location = new Point(875, 71);
        btnApplyMatch.Margin = new Padding(3, 4, 3, 4);
        btnApplyMatch.Name = "btnApplyMatch";
        btnApplyMatch.Size = new Size(170, 41);
        btnApplyMatch.TabIndex = 5;
        btnApplyMatch.Text = "Match My Disability";
        btnApplyMatch.UseVisualStyleBackColor = true;
        btnApplyMatch.Click += btnApplyMatch_Click;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(875, 29);
        btnSearch.Margin = new Padding(3, 4, 3, 4);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(170, 36);
        btnSearch.TabIndex = 4;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        // 
        // cmbFeatureFilter
        // 
        cmbFeatureFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFeatureFilter.FormattingEnabled = true;
        cmbFeatureFilter.Location = new Point(613, 52);
        cmbFeatureFilter.Margin = new Padding(3, 4, 3, 4);
        cmbFeatureFilter.Name = "cmbFeatureFilter";
        cmbFeatureFilter.Size = new Size(243, 31);
        cmbFeatureFilter.TabIndex = 3;
        // 
        // cmbSearchCategory
        // 
        cmbSearchCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSearchCategory.FormattingEnabled = true;
        cmbSearchCategory.Location = new Point(406, 52);
        cmbSearchCategory.Margin = new Padding(3, 4, 3, 4);
        cmbSearchCategory.Name = "cmbSearchCategory";
        cmbSearchCategory.Size = new Size(185, 31);
        cmbSearchCategory.TabIndex = 2;
        // 
        // txtSearchAddress
        // 
        txtSearchAddress.Location = new Point(211, 52);
        txtSearchAddress.Margin = new Padding(3, 4, 3, 4);
        txtSearchAddress.Name = "txtSearchAddress";
        txtSearchAddress.PlaceholderText = "Address";
        txtSearchAddress.Size = new Size(172, 30);
        txtSearchAddress.TabIndex = 1;
        // 
        // txtSearchName
        // 
        txtSearchName.Location = new Point(18, 52);
        txtSearchName.Margin = new Padding(3, 4, 3, 4);
        txtSearchName.Name = "txtSearchName";
        txtSearchName.PlaceholderText = "Place name";
        txtSearchName.Size = new Size(172, 30);
        txtSearchName.TabIndex = 0;
        // 
        // flowPlaces
        // 
        flowPlaces.AutoScroll = true;
        flowPlaces.Location = new Point(29, 448);
        flowPlaces.Margin = new Padding(3, 4, 3, 4);
        flowPlaces.Name = "flowPlaces";
        flowPlaces.Size = new Size(1069, 448);
        flowPlaces.TabIndex = 3;
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(1277, 29);
        btnLogout.Margin = new Padding(3, 4, 3, 4);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(153, 47);
        btnLogout.TabIndex = 4;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // groupFavorites
        // 
        groupFavorites.Controls.Add(lblFavoriteCount);
        groupFavorites.Controls.Add(btnRemoveFavorite);
        groupFavorites.Controls.Add(lstFavorites);
        groupFavorites.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        groupFavorites.Location = new Point(1115, 96);
        groupFavorites.Margin = new Padding(3, 4, 3, 4);
        groupFavorites.Name = "groupFavorites";
        groupFavorites.Padding = new Padding(3, 4, 3, 4);
        groupFavorites.Size = new Size(314, 800);
        groupFavorites.TabIndex = 5;
        groupFavorites.TabStop = false;
        groupFavorites.Text = "My Favorite Places";
        // 
        // lblFavoriteCount
        // 
        lblFavoriteCount.ForeColor = Color.FromArgb(101, 112, 123);
        lblFavoriteCount.Location = new Point(23, 49);
        lblFavoriteCount.Name = "lblFavoriteCount";
        lblFavoriteCount.Size = new Size(263, 32);
        lblFavoriteCount.TabIndex = 2;
        lblFavoriteCount.Text = "0 favorite places";
        // 
        // btnRemoveFavorite
        // 
        btnRemoveFavorite.Location = new Point(23, 728);
        btnRemoveFavorite.Margin = new Padding(3, 4, 3, 4);
        btnRemoveFavorite.Name = "btnRemoveFavorite";
        btnRemoveFavorite.Size = new Size(263, 44);
        btnRemoveFavorite.TabIndex = 1;
        btnRemoveFavorite.Text = "Remove Selected Favorite";
        btnRemoveFavorite.UseVisualStyleBackColor = true;
        btnRemoveFavorite.Click += btnRemoveFavorite_Click;
        // 
        // lstFavorites
        // 
        lstFavorites.FormattingEnabled = true;
        lstFavorites.Location = new Point(23, 92);
        lstFavorites.Margin = new Padding(3, 4, 3, 4);
        lstFavorites.Name = "lstFavorites";
        lstFavorites.Size = new Size(262, 602);
        lstFavorites.TabIndex = 0;
        lstFavorites.Format += lstFavorites_Format;
        // 
        // UserDashboardForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1456, 925);
        Controls.Add(groupFavorites);
        Controls.Add(btnLogout);
        Controls.Add(flowPlaces);
        Controls.Add(groupSearch);
        Controls.Add(groupProfile);
        Controls.Add(lblWelcome);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        Name = "UserDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "User Dashboard";
        groupProfile.ResumeLayout(false);
        groupProfile.PerformLayout();
        groupSearch.ResumeLayout(false);
        groupSearch.PerformLayout();
        groupFavorites.ResumeLayout(false);
        ResumeLayout(false);
    }
}
