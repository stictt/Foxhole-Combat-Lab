using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.ViewModels;

namespace FoxholeCombatSim.Desktop;

public partial class WikiReferenceWindow : Window
{
    private bool _isAttackDialDragging;

    public WikiReferenceWindow()
    {
        InitializeComponent();
        DataContext = new WikiReferenceViewModel();
    }

    private void OpenSource(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: Uri uri })
        {
            return;
        }

        OpenWikiUri(uri);
    }

    private void CloseWindow(object sender, RoutedEventArgs e) => Close();

    private void AmmunitionGridMouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (GetDoubleClickedRow<WikiAmmunitionRow>(e) is { } row)
        {
            ShowWikiPrompt(row.Name, row.WikiUri);
            e.Handled = true;
        }
    }

    private void ResistanceGridMouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (GetDoubleClickedRow<WikiResistanceRow>(e) is { } row)
        {
            ShowWikiPrompt(row.DamageType, row.WikiUri);
            e.Handled = true;
        }
    }

    private void TankGridMouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (GetDoubleClickedRow<WikiTankRow>(e) is { } row)
        {
            ShowWikiPrompt(row.Name, row.WikiUri);
            e.Handled = true;
        }
    }

    private void TankGridSorting(
        object sender,
        DataGridSortingEventArgs e)
    {
        if (sender is not DataGrid grid ||
            e.Column.SortMemberPath != "WeaponRange")
        {
            return;
        }

        e.Handled = true;
        var direction = e.Column.SortDirection !=
                        ListSortDirection.Ascending
            ? ListSortDirection.Ascending
            : ListSortDirection.Descending;
        var propertyName = direction == ListSortDirection.Ascending
            ? nameof(WikiTankRow.MinimumWeaponRangeSortValue)
            : nameof(WikiTankRow.MaximumWeaponRangeSortValue);
        var view = CollectionViewSource.GetDefaultView(grid.ItemsSource);

        using (view.DeferRefresh())
        {
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(
                new SortDescription(propertyName, direction));
        }

        foreach (var column in grid.Columns)
        {
            column.SortDirection = null;
        }

        e.Column.SortDirection = direction;
    }

    private void ShowWikiPrompt(string itemName, Uri wikiUri)
    {
        var prompt = new WikiLinkPromptWindow(itemName, wikiUri)
        {
            Owner = this
        };
        if (prompt.ShowDialog() == true)
        {
            OpenWikiUri(wikiUri);
        }
    }

    private void OpenWikiUri(Uri wikiUri)
    {
        try
        {
            Process.Start(new ProcessStartInfo(wikiUri.AbsoluteUri)
            {
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                LocalizationService.Format(
                    "WikiExternalError",
                    exception.Message),
                LocalizationService.Get("WikiExternalErrorTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private static T? GetDoubleClickedRow<T>(MouseButtonEventArgs e)
        where T : class
    {
        var source = e.OriginalSource as DependencyObject;
        return FindVisualParent<DataGridRow>(source)?.Item as T;
    }

    private static T? FindVisualParent<T>(DependencyObject? child)
        where T : DependencyObject
    {
        var current = child;
        while (current is not null)
        {
            if (current is T match)
            {
                return match;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        return null;
    }

    private void AttackDialMouseDown(
        object sender,
        MouseButtonEventArgs e)
    {
        _isAttackDialDragging = true;
        AttackDirectionDial.CaptureMouse();
        UpdateAttackDirection(e.GetPosition(AttackDirectionDial));
        e.Handled = true;
    }

    private void AttackDialMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (!_isAttackDialDragging ||
            e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        UpdateAttackDirection(e.GetPosition(AttackDirectionDial));
        e.Handled = true;
    }

    private void AttackDialMouseUp(
        object sender,
        MouseButtonEventArgs e)
    {
        if (!_isAttackDialDragging)
        {
            return;
        }

        UpdateAttackDirection(e.GetPosition(AttackDirectionDial));
        _isAttackDialDragging = false;
        AttackDirectionDial.ReleaseMouseCapture();
        e.Handled = true;
    }

    private void UpdateAttackDirection(Point point)
    {
        if (DataContext is not WikiReferenceViewModel reference)
        {
            return;
        }

        var centreX = AttackDirectionDial.ActualWidth / 2;
        var centreY = AttackDirectionDial.ActualHeight / 2;
        var deltaX = point.X - centreX;
        var deltaY = point.Y - centreY;
        var angle = Math.Atan2(deltaX, -deltaY) * 180 / Math.PI;
        reference.Lab.AttackBearingDegrees = angle;
    }
}
