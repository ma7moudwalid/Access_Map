namespace AccessibilityPlacesApp.Forms;

partial class UserRegistrationForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private TextBox txtFullName;
    private TextBox txtAge;
    private TextBox txtAddress;
    private ComboBox cmbDisabilityType;
    private ComboBox cmbGender;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnRegister;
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
        lblTitle = new Label();
        txtFullName = new TextBox();
        txtAge = new TextBox();
        txtAddress = new TextBox();
        cmbDisabilityType = new ComboBox();
        cmbGender = new ComboBox();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnRegister = new Button();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 76, 117);
        lblTitle.Location = new Point(123, 25);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(422, 52);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "User Registration";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // txtFullName
        // 
        txtFullName.Location = new Point(49, 131);
        txtFullName.Margin = new Padding(3, 4, 3, 4);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(255, 27);
        txtFullName.TabIndex = 1;
        // 
        // txtAge
        // 
        txtAge.Location = new Point(354, 131);
        txtAge.Margin = new Padding(3, 4, 3, 4);
        txtAge.Name = "txtAge";
        txtAge.Size = new Size(255, 27);
        txtAge.TabIndex = 2;
        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(49, 216);
        txtAddress.Margin = new Padding(3, 4, 3, 4);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(561, 27);
        txtAddress.TabIndex = 3;
        // 
        // cmbDisabilityType
        // 
        cmbDisabilityType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDisabilityType.FormattingEnabled = true;
        cmbDisabilityType.Location = new Point(49, 300);
        cmbDisabilityType.Margin = new Padding(3, 4, 3, 4);
        cmbDisabilityType.Name = "cmbDisabilityType";
        cmbDisabilityType.Size = new Size(255, 28);
        cmbDisabilityType.TabIndex = 4;
        // 
        // cmbGender
        // 
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGender.FormattingEnabled = true;
        cmbGender.Location = new Point(354, 300);
        cmbGender.Margin = new Padding(3, 4, 3, 4);
        cmbGender.Name = "cmbGender";
        cmbGender.Size = new Size(255, 28);
        cmbGender.TabIndex = 5;
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(49, 383);
        txtUsername.Margin = new Padding(3, 4, 3, 4);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(255, 27);
        txtUsername.TabIndex = 6;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(354, 383);
        txtPassword.Margin = new Padding(3, 4, 3, 4);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(255, 27);
        txtPassword.TabIndex = 7;
        // 
        // btnRegister
        // 
        btnRegister.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnRegister.Location = new Point(215, 468);
        btnRegister.Margin = new Padding(3, 4, 3, 4);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(218, 56);
        btnRegister.TabIndex = 8;
        btnRegister.Text = "Create Account";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(49, 107);
        label1.Name = "label1";
        label1.Size = new Size(73, 20);
        label1.TabIndex = 9;
        label1.Text = "Full name";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(354, 107);
        label2.Name = "label2";
        label2.Size = new Size(36, 20);
        label2.TabIndex = 10;
        label2.Text = "Age";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(49, 192);
        label3.Name = "label3";
        label3.Size = new Size(62, 20);
        label3.TabIndex = 11;
        label3.Text = "Address";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(49, 276);
        label4.Name = "label4";
        label4.Size = new Size(104, 20);
        label4.TabIndex = 12;
        label4.Text = "Disability type";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(354, 276);
        label5.Name = "label5";
        label5.Size = new Size(57, 20);
        label5.TabIndex = 13;
        label5.Text = "Gender";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(49, 359);
        label6.Name = "label6";
        label6.Size = new Size(75, 20);
        label6.TabIndex = 14;
        label6.Text = "Username";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Location = new Point(354, 359);
        label7.Name = "label7";
        label7.Size = new Size(70, 20);
        label7.TabIndex = 15;
        label7.Text = "Password";
        // 
        // UserRegistrationForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(665, 569);
        Controls.Add(label7);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(btnRegister);
        Controls.Add(txtPassword);
        Controls.Add(txtUsername);
        Controls.Add(cmbGender);
        Controls.Add(cmbDisabilityType);
        Controls.Add(txtAddress);
        Controls.Add(txtAge);
        Controls.Add(txtFullName);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UserRegistrationForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Register User";
        ResumeLayout(false);
        PerformLayout();
    }
}
