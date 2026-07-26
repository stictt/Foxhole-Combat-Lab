using System.ComponentModel;
using System.Runtime.CompilerServices;
using FoxholeCombatSim.Desktop.Localization;

namespace FoxholeCombatSim.Desktop.ViewModels;

public class LocalizedChoiceOption : INotifyPropertyChanged
{
    public LocalizedChoiceOption(string code, string displayNameKey)
    {
        Code = code;
        DisplayNameKey = displayNameKey;
    }

    public string Code { get; }

    public string DisplayNameKey { get; }

    public string DisplayName => LocalizationService.Get(DisplayNameKey);

    public void RefreshLocalization() => OnPropertyChanged(nameof(DisplayName));

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
