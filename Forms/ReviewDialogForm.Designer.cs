namespace AccessibilityPlacesApp.Forms;

partial class ReviewDialogForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblPlaceName;
    private Label label1;
    private Label label2;
    private ComboBox cmbRating;
    private TextBox txtComment;
    private Button btnSaveReview;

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
        lblPlaceName = new Label();
        label1 = new Label();
        label2 = new Label();
        cmbRating = new ComboBox();
        txtComment = new TextBox();
        btnSaveReview = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 76, 117);
        lblTitle.Location = new Point(52, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(340, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Rate This Place";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblPlaceName
        // 
        lblPlaceName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblPlaceName.Location = new Point(52, 57);
        lblPlaceName.Name = "lblPlaceName";
        lblPlaceName.Size = new Size(340, 28);
        lblPlaceName.TabIndex = 1;
        lblPlaceName.Text = "Place Name";
        lblPlaceName.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(40, 110);
        label1.Name = "label1";
        label1.Size = new Size(42, 15);
        label1.TabIndex = 2;
        label1.Text = "Rating";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(40, 169);
        label2.Name = "label2";
        label2.Size = new Size(62, 15);
        label2.TabIndex = 3;
        label2.Text = "Comment";
        // 
        // cmbRating
        // 
        cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRating.FormattingEnabled = true;
        cmbRating.Location = new Point(40, 128);
        cmbRating.Name = "cmbRating";
        cmbRating.Size = new Size(364, 23);
        cmbRating.TabIndex = 4;
        // 
        // txtComment
        // 
        txtComment.Location = new Point(40, 187);
        txtComment.Multiline = true;
        txtComment.Name = "txtComment";
        txtComment.Size = new Size(364, 104);
        txtComment.TabIndex = 5;
        // 
        // btnSaveReview
        // 
        btnSaveReview.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        btnSaveReview.Location = new Point(124, 315);
        btnSaveReview.Name = "btnSaveReview";
        btnSaveReview.Size = new Size(184, 40);
        btnSaveReview.TabIndex = 6;
        btnSaveReview.Text = "Save Review";
        btnSaveReview.UseVisualStyleBackColor = true;
        btnSaveReview.Click += btnSaveReview_Click;
        // 
        // ReviewDialogForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(444, 382);
        Controls.Add(btnSaveReview);
        Controls.Add(txtComment);
        Controls.Add(cmbRating);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(lblPlaceName);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReviewDialogForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Place Review";
        ResumeLayout(false);
        PerformLayout();
    }
}
