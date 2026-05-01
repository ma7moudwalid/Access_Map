namespace AccessibilityPlacesApp.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label label1;
    private Label label2;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;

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
        label1 = new Label();
        label2 = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 76, 117);
        lblTitle.Location = new Point(83, 28);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(285, 36);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Login";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(44, 99);
        label1.Name = "label1";
        label1.Size = new Size(60, 15);
        label1.TabIndex = 1;
        label1.Text = "Username";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(44, 160);
        label2.Name = "label2";
        label2.Size = new Size(57, 15);
        label2.TabIndex = 2;
        label2.Text = "Password";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(44, 117);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(363, 23);
        txtUsername.TabIndex = 3;
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(44, 178);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(363, 23);
        txtPassword.TabIndex = 4;
        // 
        // btnLogin
        // 
        btnLogin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnLogin.Location = new Point(133, 241);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(180, 43);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(452, 329);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(txtUsername);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Login";
        ResumeLayout(false);
        PerformLayout();
    }
}
