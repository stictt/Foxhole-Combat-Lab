using System.Windows;
using FoxholeCombatSim.Desktop.Localization;

namespace FoxholeCombatSim.Desktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        LocalizationService.ApplyLanguage("ru");
        new MainWindow().Show();
    }
}
