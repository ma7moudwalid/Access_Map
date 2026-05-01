namespace AccessibilityPlacesApp.Forms;

partial class WelcomeForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel heroPanel;
    private Label lblTitle;
    private Label lblSubtitle;
    private Button btnLogin;
    private Button btnRegister;
    private Label lblHint;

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
        heroPanel = new Panel();
        lblHint = new Label();
        btnRegister = new Button();
        btnLogin = new Button();
        lblSubtitle = new Label();
        lblTitle = new Label();
        heroPanel.SuspendLayout();
        SuspendLayout();
        // 
        // heroPanel
        // 
        heroPanel.BackColor = Color.White;
        heroPanel.Controls.Add(lblHint);
        heroPanel.Controls.Add(btnRegister);
        heroPanel.Controls.Add(btnLogin);
        heroPanel.Controls.Add(lblSubtitle);
        heroPanel.Controls.Add(lblTitle);
        heroPanel.Location = new Point(166, 85);
        heroPanel.Margin = new Padding(3, 4, 3, 4);
        heroPanel.Name = "heroPanel";
        heroPanel.Size = new Size(789, 552);
        heroPanel.TabIndex = 0;
        // 
        // lblHint
        // 
        lblHint.Font = new Font("Segoe UI", 10F);
        lblHint.ForeColor = Color.FromArgb(101, 112, 123);
        lblHint.Location = new Point(88, 429);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(600, 59);
        lblHint.TabIndex = 4;
        lblHint.Text = "Sample logins: user / 1234  or  place / 1234";
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnRegister
        // 
        btnRegister.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnRegister.Location = new Point(402, 323);
        btnRegister.Margin = new Padding(3, 4, 3, 4);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(206, 69);
        btnRegister.TabIndex = 3;
        btnRegister.Text = "Register";
        btnRegister.UseVisualStyleBackColor = true;
        btnRegister.Click += btnRegister_Click;
        // 
        // btnLogin
        // 
        btnLogin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnLogin.Location = new Point(182, 323);
        btnLogin.Margin = new Padding(3, 4, 3, 4);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(206, 69);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Font = new Font("Segoe UI", 11F);
        lblSubtitle.ForeColor = Color.FromArgb(101, 112, 123);
        lblSubtitle.Location = new Point(109, 177);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(571, 93);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Discover and manage accessible places with a friendly modern experience for people with disabilities and inclusive business owners.";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 76, 117);
        lblTitle.Location = new Point(109, 64);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(571, 81);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Access Map";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // WelcomeForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 736);
        Controls.Add(heroPanel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        Name = "WelcomeForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Accessibility Places Hub";
        heroPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
