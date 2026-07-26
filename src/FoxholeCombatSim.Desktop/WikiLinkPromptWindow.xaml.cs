using System.Windows;

namespace FoxholeCombatSim.Desktop;

public partial class WikiLinkPromptWindow : Window
{
    public WikiLinkPromptWindow(string itemName, Uri wikiUri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(itemName);
        ArgumentNullException.ThrowIfNull(wikiUri);

        InitializeComponent();
        DataContext = new WikiLinkPromptViewModel(
            itemName,
            wikiUri.AbsoluteUri);
    }

    private void OpenClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void CancelClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private sealed record WikiLinkPromptViewModel(
        string ItemName,
        string WikiAddress);
}
