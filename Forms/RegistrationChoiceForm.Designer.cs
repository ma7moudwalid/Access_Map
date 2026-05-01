namespace AccessibilityPlacesApp.Forms;

partial class RegistrationChoiceForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblSubtitle;
    private Button btnUserRegister;
    private Button btnPlaceRegister;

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
        lblSubtitle = new Label();
        btnUserRegister = new Button();
        btnPlaceRegister = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 76, 117);
        lblTitle.Location = new Point(80, 35);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(500, 52);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Choose Registration Type";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Font = new Font("Segoe UI", 10.5F);
        lblSubtitle.ForeColor = Color.FromArgb(101, 112, 123);
        lblSubtitle.Location = new Point(87, 91);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(480, 46);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Create an account as a disability user or register a place owner profile.";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnUserRegister
        // 
        btnUserRegister.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        btnUserRegister.Location = new Point(110, 188);
        btnUserRegister.Name = "btnUserRegister";
        btnUserRegister.Size = new Size(200, 82);
        btnUserRegister.TabIndex = 2;
        btnUserRegister.Text = "Register as User";
        btnUserRegister.UseVisualStyleBackColor = true;
        btnUserRegister.Click += btnUserRegister_Click;
        // 
        // btnPlaceRegister
        // 
        btnPlaceRegister.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        btnPlaceRegister.Location = new Point(345, 188);
        btnPlaceRegister.Name = "btnPlaceRegister";
        btnPlaceRegister.Size = new Size(200, 82);
        btnPlaceRegister.TabIndex = 3;
        btnPlaceRegister.Text = "Register a Place";
        btnPlaceRegister.UseVisualStyleBackColor = true;
        btnPlaceRegister.Click += btnPlaceRegister_Click;
        // 
        // RegistrationChoiceForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(656, 364);
        Controls.Add(btnPlaceRegister);
        Controls.Add(btnUserRegister);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RegistrationChoiceForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Registration Choice";
        ResumeLayout(false);
    }
}
