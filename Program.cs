using AccessibilityPlacesApp.Forms;
using AccessibilityPlacesApp.Services;

namespace AccessibilityPlacesApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var appService = new AppService(new JsonDataService());
        Application.Run(new WelcomeForm(appService));
    }
}
