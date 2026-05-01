namespace AccessibilityPlacesApp.Forms;

partial class OwnerDashboardForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblWelcome;
    private TextBox txtOwnerName;
    private TextBox txtPlaceName;
    private TextBox txtAddress;
    private TextBox txtDescription;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private ComboBox cmbCategory;
    private CheckedListBox clbFeatures;
    private Button btnSavePlace;
    private Button btnLogout;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label6;
    private Label label7;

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
        txtOwnerName = new TextBox();
        txtPlaceName = new TextBox();
        txtAddress = new TextBox();
        txtDescription = new TextBox();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        cmbCategory = new ComboBox();
        clbFeatures = new CheckedListBox();
        btnSavePlace = new Button();
        btnLogout = new Button();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        SuspendLayout();
        // 
        // lblWelcome
        // 
        lblWelcome.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.FromArgb(15, 76, 117);
        lblWelcome.Location = new Point(33, 24);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(643, 57);
        lblWelcome.TabIndex = 0;
        lblWelcome.Text = "Welcome";
        // 
        // txtOwnerName
        // 
        txtOwnerName.Location = new Point(39, 140);
        txtOwnerName.Margin = new Padding(3, 4, 3, 4);
        txtOwnerName.Name = "txtOwnerName";
        txtOwnerName.Size = new Size(257, 27);
        txtOwnerName.TabIndex = 1;
        // 
        // txtPlaceName
        // 
        txtPlaceName.Location = new Point(328, 140);
        txtPlaceName.Margin = new Padding(3, 4, 3, 4);
        txtPlaceName.Name = "txtPlaceName";
        txtPlaceName.Size = new Size(257, 27);
        txtPlaceName.TabIndex = 2;
        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(617, 140);
        txtAddress.Margin = new Padding(3, 4, 3, 4);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(257, 27);
        txtAddress.TabIndex = 3;
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(39, 320);
        txtDescription.Margin = new Padding(3, 4, 3, 4);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(546, 103);
        txtDescription.TabIndex = 4;
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(39, 496);
        txtUsername.Margin = new Padding(3, 4, 3, 4);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(257, 27);
        txtUsername.TabIndex = 5;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(328, 496);
        txtPassword.Margin = new Padding(3, 4, 3, 4);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(257, 27);
        txtPassword.TabIndex = 6;
        // 
        // cmbCategory
        // 
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(39, 227);
        cmbCategory.Margin = new Padding(3, 4, 3, 4);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(257, 28);
        cmbCategory.TabIndex = 7;
        // 
        // clbFeatures
        // 
        clbFeatures.CheckOnClick = true;
        clbFeatures.FormattingEnabled = true;
        clbFeatures.Location = new Point(617, 227);
        clbFeatures.Margin = new Padding(3, 4, 3, 4);
        clbFeatures.Name = "clbFeatures";
        clbFeatures.Size = new Size(257, 312);
        clbFeatures.TabIndex = 8;
        // 
        // btnSavePlace
        // 
        btnSavePlace.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnSavePlace.Location = new Point(328, 584);
        btnSavePlace.Margin = new Padding(3, 4, 3, 4);
        btnSavePlace.Name = "btnSavePlace";
        btnSavePlace.Size = new Size(257, 51);
        btnSavePlace.TabIndex = 9;
        btnSavePlace.Text = "Update Place Profile";
        btnSavePlace.UseVisualStyleBackColor = true;
        btnSavePlace.Click += btnSavePlace_Click;
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(721, 29);
        btnLogout.Margin = new Padding(3, 4, 3, 4);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(153, 47);
        btnLogout.TabIndex = 10;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(39, 116);
        label1.Name = "label1";
        label1.Size = new Size(93, 20);
        label1.TabIndex = 6;
        label1.Text = "Owner name";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(328, 116);
        label2.Name = "label2";
        label2.Size = new Size(85, 20);
        label2.TabIndex = 5;
        label2.Text = "Place name";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(617, 116);
        label3.Name = "label3";
        label3.Size = new Size(62, 20);
        label3.TabIndex = 4;
        label3.Text = "Address";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(39, 203);
        label4.Name = "label4";
        label4.Size = new Size(69, 20);
        label4.TabIndex = 3;
        label4.Text = "Category";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(617, 203);
        label5.Name = "label5";
        label5.Size = new Size(147, 20);
        label5.TabIndex = 2;
        label5.Text = "Accessibility features";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(39, 296);
        label6.Name = "label6";
        label6.Size = new Size(85, 20);
        label6.TabIndex = 1;
        label6.Text = "Description";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Location = new Point(39, 472);
        label7.Name = "label7";
        label7.Size = new Size(150, 20);
        label7.TabIndex = 0;
        label7.Text = "Username / Password";
        // 
        // OwnerDashboardForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(917, 671);
        Controls.Add(label7);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(btnLogout);
        Controls.Add(btnSavePlace);
        Controls.Add(clbFeatures);
        Controls.Add(cmbCategory);
        Controls.Add(txtPassword);
        Controls.Add(txtUsername);
        Controls.Add(txtDescription);
        Controls.Add(txtAddress);
        Controls.Add(txtPlaceName);
        Controls.Add(txtOwnerName);
        Controls.Add(lblWelcome);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        Name = "OwnerDashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Place Owner Dashboard";
        ResumeLayout(false);
        PerformLayout();
    }
}
