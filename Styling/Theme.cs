using System.Drawing.Drawing2D;

namespace AccessibilityPlacesApp.Styling;

public static class Theme
{
    public static readonly Color Background = Color.FromArgb(245, 247, 250);
    public static readonly Color Surface = Color.White;
    public static readonly Color SurfaceAlt = Color.FromArgb(228, 236, 244);
    public static readonly Color Primary = Color.FromArgb(20, 112, 160);
    public static readonly Color PrimaryDark = Color.FromArgb(15, 76, 117);
    public static readonly Color Accent = Color.FromArgb(238, 155, 0);
    public static readonly Color Text = Color.FromArgb(33, 37, 41);
    public static readonly Color MutedText = Color.FromArgb(101, 112, 123);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 24F, FontStyle.Bold);
    public static readonly Font SubtitleFont = new("Segoe UI", 11F, FontStyle.Regular);
    public static readonly Font CardTitleFont = new("Segoe UI Semibold", 12F, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 10F, FontStyle.Regular);

    public static void StylePrimaryButton(Button button)
    {
        button.BackColor = Primary;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Cursor = Cursors.Hand;
    }

    public static void StyleSecondaryButton(Button button)
    {
        button.BackColor = SurfaceAlt;
        button.ForeColor = PrimaryDark;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Cursor = Cursors.Hand;
    }

    public static Panel BuildCard()
    {
        return new Panel
        {
            BackColor = Surface,
            Margin = new Padding(12),
            Padding = new Padding(18),
            Width = 320,
            Height = 320
        };
    }

    public static void AddRoundedRegion(Control control, int radius = 18)
    {
        using var path = new GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
        path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
        path.CloseFigure();
        control.Region = new Region(path);
    }
}
