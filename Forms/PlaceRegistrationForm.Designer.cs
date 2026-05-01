namespace AccessibilityPlacesApp.Forms;

partial class PlaceRegistrationForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private TextBox txtOwnerName;
    private TextBox txtPlaceName;
    private TextBox txtAddress;
    private ComboBox cmbCategory;
    private CheckedListBox clbFeatures;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnRegister;
    private TextBox txtDescription;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label6;
    private Label label7;
    private Label label8;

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
        lblTitle = new Label();
        txtOwnerName = new TextBox();
        txtPlaceName = new TextBox();
        txtAddress = new TextBox();
        cmbCategory = new ComboBox();
        clbFeatures = new CheckedListBox();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnRegister = new Button();
        txtDescription = new TextBox();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        label8 = new Label();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 76, 117);
        lblTitle.Location = new Point(219, 17);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(390, 35);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Place Registration";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // txtOwnerName
        // 
        txtOwnerName.Location = new Point(34, 88);
        txtOwnerName.Name = "txtOwnerName";
        txtOwnerName.Size = new Size(233, 23);
        txtOwnerName.TabIndex = 1;
        // 
        // txtPlaceName
        // 
        txtPlaceName.Location = new Point(302, 88);
        txtPlaceName.Name = "txtPlaceName";
        txtPlaceName.Size = new Size(233, 23);
        txtPlaceName.TabIndex = 2;
        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(570, 88);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(233, 23);
        txtAddress.TabIndex = 3;
        // 
        // cmbCategory
        // 
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(34, 151);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(233, 23);
        cmbCategory.TabIndex = 4;
        // 
        // clbFeatures
        // 
        clbFeatures.CheckOnClick = true;
        clbFeatures.FormattingEnabled = true;
        clbFeatures.Location = new Point(302, 151);
        clbFeatures.Name = "clbFeatures";
        clbFeatures.Size = new Size(501, 130);
        clbFeatures.TabIndex = 5;
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(34, 322);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(233, 23);
        txtUsername.TabIndex = 6;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(302, 322);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(233, 23);
        txtPassword.TabIndex = 7;
        // 
        // btnRegister
        // 
        btnRegister.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnRegister.Location = new Point(580, 389);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(223, 43);
        btnRegister.TabIndex = 9;
        btnRegister.Text = "Create Place Account";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(34, 389);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(501, 74);
        txtDescription.TabIndex = 8;
        // 
        // labels
        // 
        label1.AutoSize = true;
        label1.Location = new Point(34, 70);
        label1.Text = "Owner name";
        label2.AutoSize = true;
        label2.Location = new Point(302, 70);
        label2.Text = "Place name";
        label3.AutoSize = true;
        label3.Location = new Point(570, 70);
        label3.Text = "Address";
        label4.AutoSize = true;
        label4.Location = new Point(34, 133);
        label4.Text = "Category";
        label5.AutoSize = true;
        label5.Location = new Point(302, 133);
        label5.Text = "Accessibility features";
        label6.AutoSize = true;
        label6.Location = new Point(34, 304);
        label6.Text = "Username";
        label7.AutoSize = true;
        label7.Location = new Point(302, 304);
        label7.Text = "Password";
        label8.AutoSize = true;
        label8.Location = new Point(34, 371);
        label8.Text = "Description";
        // 
        // PlaceRegistrationForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(838, 488);
        Controls.Add(label8);
        Controls.Add(label7);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(txtDescription);
        Controls.Add(btnRegister);
        Controls.Add(txtPassword);
        Controls.Add(txtUsername);
        Controls.Add(clbFeatures);
        Controls.Add(cmbCategory);
        Controls.Add(txtAddress);
        Controls.Add(txtPlaceName);
        Controls.Add(txtOwnerName);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PlaceRegistrationForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Register Place";
        ResumeLayout(false);
        PerformLayout();
    }
}
