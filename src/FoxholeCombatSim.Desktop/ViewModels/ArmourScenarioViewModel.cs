using System.ComponentModel;
using System.Runtime.CompilerServices;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Desktop.Settings;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class ArmourScenarioViewModel : INotifyPropertyChanged
{
    private int _wardenArmourPercent;
    private int _colonialArmourPercent;

    public ArmourScenarioViewModel(
        int number,
        ArmourScenarioSettings settings,
        IReadOnlyList<int> armourOptions)
    {
        Number = number;
        ArmourOptions = armourOptions;
        _wardenArmourPercent = settings.WardenArmourPercent;
        _colonialArmourPercent = settings.ColonialArmourPercent;
    }

    public int Number { get; }

    public string NumberLabel => $"#{Number}";

    public IReadOnlyList<int> ArmourOptions { get; }

    public int WardenArmourPercent
    {
        get => _wardenArmourPercent;
        set
        {
            if (SetField(ref _wardenArmourPercent, value))
            {
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public int ColonialArmourPercent
    {
        get => _colonialArmourPercent;
        set
        {
            if (SetField(ref _colonialArmourPercent, value))
            {
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public string Name => LocalizationService.FormatArmourScenario(
        WardenArmourPercent,
        ColonialArmourPercent);

    public ArmourScenarioSettings ToSettings() =>
        new(WardenArmourPercent, ColonialArmourPercent);

    public void RefreshLocalization() => OnPropertyChanged(nameof(Name));

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetField<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
