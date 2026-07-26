using System.ComponentModel;
using System.Runtime.CompilerServices;
using FoxholeCombatSim.Desktop.Localization;
using FoxholeCombatSim.Domain;

namespace FoxholeCombatSim.Desktop.ViewModels;

public sealed class WeaponSelectionViewModel : INotifyPropertyChanged
{
    private bool _isSelected = true;

    public WeaponSelectionViewModel(WeaponProfile weapon)
    {
        Weapon = weapon;
    }

    public WeaponProfile Weapon { get; }

    public string Name => Weapon.Name;

    public string Details =>
        $"{string.Join(" / ", Weapon.CompatibleAmmunition.Select(item => item.Name))}" +
        $" · {(Weapon.MinimumRangeMetres > 0
            ? $"{Weapon.MinimumRangeMetres:0.#}–{Weapon.MaximumRangeMetres:0.#}"
            : $"{Weapon.MaximumRangeMetres:0.#}")}" +
        $"{LocalizationService.Get("MetresSuffix")} · " +
        $"{LocalizationService.Get("Magazine")} {Weapon.MagazineCapacity}";

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
            {
                return;
            }

            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void RefreshLocalization() => OnPropertyChanged(nameof(Details));

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
