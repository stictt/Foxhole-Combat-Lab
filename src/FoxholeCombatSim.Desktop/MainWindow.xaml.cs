using System.ComponentModel;
using System.Windows;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.ViewModels;
using Microsoft.Win32;

namespace FoxholeCombatSim.Desktop;

public partial class MainWindow : Window
{
    private MainWindowViewModel ViewModel { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = ViewModel;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        ViewModel.SaveSettings();
        base.OnClosing(e);
    }

    private void OpenWiki(object sender, RoutedEventArgs e)
    {
        var wiki = new WikiReferenceWindow
        {
            Owner = this
        };
        wiki.ShowDialog();
    }

    private async void RunSimulation(object sender, RoutedEventArgs e)
    {
        try
        {
            await ViewModel.RunAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                LocalizationService.Get("ErrorRunTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void ExportCsv(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = LocalizationService.Get("SaveDialogTitle"),
            Filter = LocalizationService.Get("CsvFilter"),
            DefaultExt = ".csv",
            AddExtension = true,
            FileName = "foxhole-simulation.csv"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            ViewModel.Export(dialog.FileName);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                LocalizationService.Get("ErrorExportTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void RunMassSimulation(object sender, RoutedEventArgs e)
    {
        try
        {
            await ViewModel.RunMassAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                LocalizationService.Get("ErrorRunTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void ExportMassCsv(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = LocalizationService.Get("SaveDialogTitle"),
            Filter = LocalizationService.Get("CsvFilter"),
            DefaultExt = ".csv",
            AddExtension = true,
            FileName = "foxhole-mass-comparison.csv"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            ViewModel.ExportMass(dialog.FileName);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                LocalizationService.Get("ErrorExportTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
